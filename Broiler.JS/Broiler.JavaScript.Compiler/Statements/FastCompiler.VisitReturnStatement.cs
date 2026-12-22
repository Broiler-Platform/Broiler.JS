
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // `return expr` in an async generator awaits its operand before completing (ReturnStatement
    // evaluation: "If GetGeneratorKind() is async, set exprValue to ? Await(exprValue)"), so the
    // generator completes with the settled value and a rejection is thrown at the `return`. A bare
    // `return` does not await.
    protected override BExpression VisitReturnStatement(AstReturnStatement returnStatement)
    {
        if (TryLowerShared(returnStatement, out var lowered))
            return lowered;

        return Return(returnStatement.Argument);
    }

    // Row SC1 (commit 5a): the body of both paths, given the argument as a bridged node, which the numeric tier reads.
    private BExpression Return(AstExpression argument)
    {
        if (argument == null)
            return BExpression.Return(scope.Top.ReturnLabel, JSUndefinedBuilder.Value);

        var value = VisitConsumedBy(UseOf(argument), Runtime.NumberBoxingConversionSite.GuardedTreeRootIntoReturn);
        // Row SC1 (commit 3d): the function's kinds are the model's facts its scope holds.
        if (scope.Top is { IsAsyncFunction: true, IsGeneratorFunction: true })
            value = BExpression.Await(value);

        return BExpression.Return(scope.Top.ReturnLabel, value);
    }
}
