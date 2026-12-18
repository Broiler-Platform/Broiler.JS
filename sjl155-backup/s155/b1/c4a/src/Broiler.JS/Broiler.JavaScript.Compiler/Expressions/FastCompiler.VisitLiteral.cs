
using Broiler.JavaScript.Ast.Misc;
using System;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitLiteral(AstLiteral literal)
    {
        // Row SC1 (commit 4; answers 132a and 165a): a node the join pairs is lowered from its shared-tree node.
        if (TryLowerShared(literal, out var shared)) return shared;

        switch (literal.TokenType)
        {
            case TokenTypes.True:
                return JSBooleanBuilder.True;

            case TokenTypes.False:
                return JSBooleanBuilder.False;

            case TokenTypes.String:
                return JSStringBuilder.New(BExpression.Constant(literal.StringValue));

            case TokenTypes.BigInt:
                return JSBigIntBuilder.New(literal.StringValue);

            case TokenTypes.Decimal:
                return JSDecimalBuilder.New(literal.StringValue);

            case TokenTypes.RegExLiteral:
                return JSRegExpBuilder.New(BExpression.Constant(literal.Regex.Pattern), BExpression.Constant(literal.Regex.Flags));
            
            case TokenTypes.Null:
                return JSNullBuilder.Value;
            
            case TokenTypes.Number:
                var n = literal.NumericValue;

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
}
