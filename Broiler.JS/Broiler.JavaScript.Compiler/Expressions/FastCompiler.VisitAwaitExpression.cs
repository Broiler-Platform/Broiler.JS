using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.ExpressionCompiler.Expressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitAwaitExpression(AstAwaitExpression node)
    {
        if (TryLowerShared(node, out var lowered))
            return lowered;

        var target = VisitExpression(node.Argument);
        return BExpression.Await(target);
    }
}
