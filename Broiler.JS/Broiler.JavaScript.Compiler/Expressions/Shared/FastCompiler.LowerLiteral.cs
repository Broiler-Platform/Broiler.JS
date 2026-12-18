using System;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 4a; answers 132a and 164a): literals and untagged templates lowered from the shared
// library's tree.
partial class FastCompiler
{
    private static BExpression LowerLiteral(Lib.Expression literal) => literal switch
    {
        Lib.NullLiteral => JSNullBuilder.Value,
        Lib.BooleanLiteral boolean => boolean.Value ? JSBooleanBuilder.True : JSBooleanBuilder.False,
        Lib.StringLiteral @string => JSStringBuilder.New(BExpression.Constant(@string.Value)),
        Lib.RegularExpressionLiteral regex => JSRegExpBuilder.New(BExpression.Constant(regex.Pattern), BExpression.Constant(regex.Flags)),
        // A BigInt's and a decimal's value is computed from the literal as written, its suffix included.
        Lib.NumericLiteral { Flags: var flags } number when (flags & Lib.NumericLiteralFlags.BigInt) != 0 => JSBigIntBuilder.New(number.Text),
        Lib.NumericLiteral { Flags: var flags } number when (flags & Lib.NumericLiteralFlags.DecimalSuffix) != 0 => JSDecimalBuilder.New(number.Text),
        Lib.NumericLiteral number => NumberLiteral(number.Value),
        _ => throw new NotImplementedException(),
    };

    // Whether every piece of text has a cooked value. The library refuses an untagged template where one has none, so a
    // template without is left to the bridged visitor, which throws for it.
    private static bool IsCooked(Lib.TemplateLiteral template)
    {
        foreach (var piece in template.Quasis)
        {
            if (piece.Cooked == null)
                return false;
        }

        return true;
    }

    private BExpression LowerTemplate(Lib.TemplateLiteral template)
    {
        var items = new Sequence<BExpression>(template.Quasis.Count + template.Expressions.Count);
        var size = 0;
        for (var i = 0; i < template.Quasis.Count; i++)
        {
            AddText(template.Quasis[i].Cooked);
            if (i >= template.Expressions.Count)
                break;

            var substitution = WithoutParentheses(template.Expressions[i]);
            if (TextOfLiteralSubstitution(substitution) is { } text)
                AddText(text);
            else
                items.Add(TemplateSubstitution(VisitBridgedOf(substitution)));
        }

        return JSTemplateStringBuilder.New(items, size);

        void AddText(string text)
        {
            size += text.Length;
            items.Add(BExpression.Constant(text));
        }
    }

    // A literal substitution is joined to the template's text as it is written, not as the string of its value: `${0x10}`
    // gives "0x10" where the specification gives "16", and `${/a/g}` gives "a". The bridged visitor does so, its tree holding
    // a substituted literal and a piece of text as the same node; it is kept here because this commit changes no answer.
    private string TextOfLiteralSubstitution(Lib.Expression substitution) => substitution switch
    {
        Lib.StringLiteral @string => @string.Value,
        Lib.RegularExpressionLiteral regex => regex.Pattern,
        Lib.NullLiteral or Lib.BooleanLiteral or Lib.NumericLiteral => Written(substitution).Value,
        _ => null,
    };
}
