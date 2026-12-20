using System;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitConditionalExpression(AstConditionalExpression conditionalExpression)
    {
        if (TryLowerShared(conditionalExpression, out var lowered))
            return lowered;

        // The operand of `typeof` must resolve a bare identifier without throwing when it
        // is undeclared (`typeof undeclared` is "undefined", not a ReferenceError). Mirror
        // the ordinary typeof path (VisitUnaryExpression) so the `typeof x === "..."`
        // ternary-test optimization below preserves that semantics.
        BExpression TypeofOperand(AstExpression target)
            => target is AstIdentifier id
                ? VisitIdentifier(id, false)
                : VisitExpression(target);

        BExpression EvaluateTest(AstExpression exp)
        {
            if (exp.IsUnaryExpression(out var u) && u.Operator == UnaryOperator.Negate)
            {
                var eu = VisitExpression(u.Argument);
                var e1 = JSValueBuilder.BooleanValue(eu);
                var e2 = BExpression.Not(e1);
                return e2;
            }

            if (exp.IsBinaryExpression(out var b) && b.Left.IsUnaryExpression(out u) && u.Operator == UnaryOperator.@typeof && b.Right.IsStringLiteral(out var value))
            {
                if (TypeofTest(value, b.Operator) is { } typeofTest)
                    return typeofTest(TypeofOperand(u.Argument));
            }

            return JSValueBuilder.BooleanValue(VisitExpression(exp));
        }

        var test = EvaluateTest(conditionalExpression.Test);
        var @true = VisitExpression(conditionalExpression.True);
        var @false = VisitExpression(conditionalExpression.False);

        return BExpression.Condition(test, @true, @false, typeof(JSValue));
    }

    // The test `typeof operand === "type"` makes of its operand, or null where it is compared as any other value is: for an
    // operator that is no equality and for a string that names no type tested here.
    private static Func<BExpression, BExpression> TypeofTest(string type, TokenTypes @operator)
    {
        var isNegated = @operator is TokenTypes.NotEqual or TokenTypes.StrictlyNotEqual;
        if (!isNegated && @operator is not (TokenTypes.Equal or TokenTypes.StrictlyEqual))
            return null;

        if (type == "undefined")
        {
            return isNegated
                ? operand => BExpression.NotEqual(operand, JSUndefinedBuilder.Value)
                : operand => BExpression.Equal(operand, JSUndefinedBuilder.Value);
        }

        Func<BExpression, BExpression> test = type switch
        {
            "number" => JSValueBuilder.IsNumber,
            "string" => JSValueBuilder.IsString,
            "function" => JSValueBuilder.IsFunction,
            "object" => JSValueBuilder.IsObjectType,
            "symbol" => JSValueBuilder.IsSymbol,
            _ => null,
        };
        return test == null || !isNegated ? test : operand => BExpression.Not(test(operand));
    }
}
