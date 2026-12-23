using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    private static BExpression NumberLiteral(double n)
    {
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
}
