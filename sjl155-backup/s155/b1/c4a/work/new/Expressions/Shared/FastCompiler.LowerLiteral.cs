using System;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // Row SC1 (milestone SJL-15.5, commit 4; answers 132a, 164a and 165a): a literal lowered from the shared tree's node,
    // as the bridged lowering (VisitLiteral) lowers the token the bridge builds from it: null and the booleans; a number
    // from its value; a BigInt or a decimal from its text as written, which the bridge's token spans; a string from its
    // value; a regular expression from its body and flags.
    private BExpression LowerLiteral(Lib.Expression literal)
    {
        switch (literal)
        {
            case Lib.BooleanLiteral boolean:
                return boolean.Value ? JSBooleanBuilder.True : JSBooleanBuilder.False;

            case Lib.StringLiteral @string:
                return JSStringBuilder.New(BExpression.Constant(@string.Value));

            case Lib.NumericLiteral bigInt when (bigInt.Flags & Lib.NumericLiteralFlags.BigInt) != 0:
                return JSBigIntBuilder.New(sharedJoin.TextOf(bigInt));

            case Lib.NumericLiteral @decimal when (@decimal.Flags & Lib.NumericLiteralFlags.DecimalSuffix) != 0:
                return JSDecimalBuilder.New(sharedJoin.TextOf(@decimal));

            case Lib.RegularExpressionLiteral regex:
                return JSRegExpBuilder.New(BExpression.Constant(regex.Pattern), BExpression.Constant(regex.Flags));

            case Lib.NullLiteral:
                return JSNullBuilder.Value;

            case Lib.NumericLiteral number:
                var n = number.Value;

                if (double.IsNaN(n))
                    return JSNumberBuilder.NaN;

                if (n == 1)
                    return JSNumberBuilder.One;

                if (n == 2)
                    return JSNumberBuilder.Two;

                if (n == 0 && n != -0)
                    return JSNumberBuilder.Zero;

                return JSNumberBuilder.NewLiteral(n);
        }

        throw new NotImplementedException();
    }

    // Row SC1 (commit 4; answers 132a, 164a and 165a): an untagged template lowered from the shared tree's node, as the
    // bridged lowering (VisitTemplateExpression) lowers the pieces the bridge builds: each piece's cooked text, and a
    // piece with none refused as there, at its token (the shared library refuses such a template first); each
    // substitution entered through its partner and read as a string, but for a literal, which the bridged lowering
    // takes as its token's text. That test reads the substitution as the bridged tree has it, its parentheses dropped.
    private BExpression LowerTemplate(Lib.TemplateLiteral template)
    {
        var quasis = template.Quasis;
        var expressions = template.Expressions;
        var items = new Sequence<BExpression>(quasis.Count + expressions.Count);
        int size = 0;

        for (var i = 0; i < quasis.Count; i++)
        {
            var piece = quasis[i];
            if (piece.Cooked == null)
                throw new FastParseException(PartnerOf(piece).Start, "Invalid escape sequence in template literal");

            size += piece.Cooked.Length;
            items.Add(BExpression.Constant(piece.Cooked));

            if (i >= expressions.Count)
                continue;

            var expression = expressions[i];
            if (BridgedView(expression) is { Class: FastNodeType.Literal, Inner: var literal })
            {
                var text = BridgedLiteralText(literal);
                size += text.Length;
                items.Add(BExpression.Constant(text));
            }
            else
            {
                var substitution = Visit(PartnerOf(Unwrap(expression)));
                items.Add(JSStringBuilder.New(BExpression.Property(substitution, TemplateSubstitutionStringValueProperty)));
            }
        }

        return JSTemplateStringBuilder.New(items, size);
    }

    // Row SC1 (commit 4; answer 165a): the text the bridge's token gives a literal (AstLiteral.StringValue): a string's
    // value, a regular expression's body, any other literal's text as written.
    private string BridgedLiteralText(Lib.Expression literal) => literal switch
    {
        Lib.StringLiteral @string => @string.Value,
        Lib.RegularExpressionLiteral regex => regex.Pattern,
        _ => sharedJoin.TextOf(literal),
    };

    // Row SC1 (commit 4; answers 132a and 165a): `new.target` lowered from the shared tree's node, as the bridged
    // lowering (VisitMeta) lowers it, its refusal outside an ordinary function kept at its token; `import.meta` keeps
    // the bridged lowering.
    private BExpression LowerNewTarget(Lib.MetaProperty meta)
    {
        if (!isDirectEvalCompilation && !inMemberInitializer && !EnclosedByOrdinaryFunction(scope.Top))
            throw new FastParseException(PartnerOf(meta).Start, "new.target expression is not allowed here");

        if (scope.Top.NewTargetExpression != null)
            return scope.Top.NewTargetExpression;

        return isDirectEvalCompilation ? JSContextBuilder.DirectEvalNewTarget : JSContextBuilder.NewTarget();
    }
}
