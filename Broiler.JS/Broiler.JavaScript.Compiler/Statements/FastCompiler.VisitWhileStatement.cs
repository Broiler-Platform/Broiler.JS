using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitWhileStatement(AstWhileStatement whileStatement, string label = null)
    {
        if (TryLowerShared(whileStatement, out var lowered, label))
            return lowered;

        return While(whileStatement.Test, whileStatement.Body, label);
    }

    // Row SC1 (commit 5a): the body of both paths, given the loop's children as bridged nodes.
    private BExpression While(AstExpression whileTest, AstStatement whileBody, string label)
    {
        var breakTarget = BExpression.Label();
        var continueTarget = BExpression.Label();
        var completionVar = BExpression.Variable(typeof(JSValue), "#cv");
        var outerCompletionVars = GetCompletionVariables();

        using var completion = completionScopes.Push(completionVar);
        using var s = scope.Top.Loop.Push(new LoopScope(breakTarget, continueTarget, false, label) { CompletionVariable = completionVar });
        // The body's statements track their own values; its compiled value is not one (see TrackCompletion).
        var body = Visit(whileBody);
        var test = BExpression.Not(JSValueBuilder.BooleanValue(Visit(whileTest)));
        var loop = BExpression.Loop(BExpression.Block(BExpression.IfThen(test, BExpression.Goto(breakTarget)), body), breakTarget, continueTarget);

        return BExpression.Block(
            new Sequence<BParameterExpression> { completionVar },
            BExpression.Assign(completionVar, JSUndefinedBuilder.Value),
            BExpression.TailCallTransparentTryFinally(loop, PropagateCompletion(completionVar, outerCompletionVars)),
            completionVar);
    }
}
