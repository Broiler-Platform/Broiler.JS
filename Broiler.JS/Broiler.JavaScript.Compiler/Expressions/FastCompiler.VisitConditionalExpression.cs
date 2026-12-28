using System;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // The test `typeof operand === "type"` makes of its operand, or null where it is compared as any other value is: for an
    // operator that is no equality and for a string that names no type tested here.
    private static Func<BExpression, BExpression> TypeofTest(string type, TokenTypes @operator)
    {
        var isNegated = @operator is TokenTypes.NotEqual or TokenTypes.StrictlyNotEqual;
        if (!isNegated && @operator is not (TokenTypes.Equal or TokenTypes.StrictlyEqual))
            return null;

        Func<BExpression, BExpression> test = type switch
        {
            "number" => JSValueBuilder.IsNumber,
            "string" => JSValueBuilder.IsString,
            "function" => JSValueBuilder.IsTypeofFunction,
            "object" => JSValueBuilder.IsObjectType,
            "symbol" => JSValueBuilder.IsSymbol,
            "undefined" => JSValueBuilder.IsTypeofUndefined,
            _ => null,
        };
        return test == null || !isNegated ? test : operand => BExpression.Not(test(operand));
    }
}
