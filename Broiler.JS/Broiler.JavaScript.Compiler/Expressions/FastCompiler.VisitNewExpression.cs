using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitNewExpression(AstNewExpression newExpression)
    {
        if (TryLowerShared(newExpression, out var lowered))
            return lowered;

        return NewInstance(newExpression.Callee, new ArgumentsUse(newExpression.Arguments));
    }

    // Row SC1 (commit 4c): `new` from either tree (ArgumentsUse).
    private BExpression NewInstance(AstExpression callee, in ArgumentsUse arguments)
    {
        var constructor = VisitExpression(callee);
        var args = ArgumentList(null, arguments);

        return JSValueBuilder.CreateInstance(constructor, args);
    }
}
