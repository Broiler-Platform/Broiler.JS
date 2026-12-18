using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private static readonly System.Reflection.PropertyInfo TemplateSubstitutionStringValueProperty =
        typeof(JSValue).GetProperty(nameof(JSValue.StringValue));

    protected override BExpression VisitTemplateExpression(AstTemplateExpression templateExpression)
    {
        if (TryLowerShared(templateExpression, out var lowered))
            return lowered;

        var items = new Sequence<BExpression>(templateExpression.Parts.Count);
        var e = templateExpression.Parts.GetFastEnumerator();
        int size = 0;

        while (e.MoveNext(out var item))
        {
            if (item is AstLiteral l)
            {
                // An invalid escape sequence is allowed only in a tagged template
                // (where its cooked value is undefined). In a normal template
                // literal it is an early SyntaxError.
                if (l.Start.CookedInvalid)
                    throw new FastParseException(l.Start, "Invalid escape sequence in template literal");

                if (TemplateTextOf(l) is { } text)
                {
                    size += text.Length;
                    items.Add(BExpression.Constant(text));
                    continue;
                }
            }

            items.Add(TemplateSubstitution(VisitExpression(item)));
        }

        return JSTemplateStringBuilder.New(items, size);
    }

    // The text a literal gives a template without being evaluated, or null where it must be. The bridged tree holds a piece of
    // the template's text and a substituted literal as the same node. A piece, a string, `null` and a boolean are their text;
    // a number, a BigInt, a decimal and a regular expression are not: `${0x10}` is "16" and `${/a/g}` is "/a/g".
    internal static string TemplateTextOf(AstLiteral part) => part.TokenType switch
    {
        TokenTypes.TemplatePart => part.Start.CookedText,
        TokenTypes.TemplateEnd or TokenTypes.String or TokenTypes.Null or TokenTypes.True or TokenTypes.False => part.StringValue,
        _ => null,
    };

    // §13.2.8.6 TemplateLiteral evaluation coerces each substitution with ToString — which throws a TypeError for a Symbol
    // and converts an object through its toString with the "string" hint. Read the substitution's StringValue (the spec
    // ToString) here rather than letting the lenient CLR ToString of the runtime template builder stringify a Symbol
    // (test262 sm/object/toPrimitive: `` `${Symbol()}` `` must throw).
    private static BExpression TemplateSubstitution(BExpression substitution)
        => JSStringBuilder.New(BExpression.Property(substitution, TemplateSubstitutionStringValueProperty));
}
