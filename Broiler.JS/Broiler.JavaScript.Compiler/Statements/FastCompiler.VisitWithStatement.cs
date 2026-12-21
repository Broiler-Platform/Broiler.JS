using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;
using System;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitWithStatement(AstWithStatement withStatement)
    {
        if (TryLowerShared(withStatement, out var lowered))
            return lowered;

        return With(withStatement.Object, withStatement.Body);
    }

    // Row SC1 (commit 5a): the body of both paths, given the statement's children as bridged nodes.
    private BExpression With(AstExpression withObject, AstStatement withBody)
    {
        var completionVar = BExpression.Variable(typeof(JSValue), "#cv");
        var outerCompletionVars = GetCompletionVariables();
        using var completion = completionScopes.Push(completionVar);
        withBoundaries.Push(scope.Top);
        BExpression body;
        try
        {
            // The body's statements track their own values; its compiled value is not one (see TrackCompletion).
            body = Visit(withBody) ?? BExpression.Empty;
        }
        finally
        {
            withBoundaries.Pop();
        }

        var withScope = BExpression.Parameter(typeof(IDisposable), "#withScope");
        return BExpression.Block(
            new Sequence<BParameterExpression> { withScope, completionVar },
            BExpression.Assign(completionVar, JSUndefinedBuilder.Value),
            BExpression.Assign(withScope, JSContextBuilder.PushWithScope(VisitExpression(withObject))),
            BExpression.TryFinally(
                BExpression.TryFinally(body, BExpression.Call(withScope, DisposeMethod)),
                PropagateCompletion(completionVar, outerCompletionVars)),
            completionVar);
    }
}
