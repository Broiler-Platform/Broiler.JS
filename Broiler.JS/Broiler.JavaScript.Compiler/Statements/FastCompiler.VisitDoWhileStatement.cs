using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // In doWhile continue should precede the test.
    private BExpression DoWhile(Lib.Statement doWhileBody, Lib.Expression doWhileTest, string label)
    {
        var breakTarget = BExpression.Label();
        var continueTarget = BExpression.Label();
        var completionVar = BExpression.Variable(typeof(JSValue), "#cv");
        var outerCompletionVars = GetCompletionVariables();

        using var completion = completionScopes.Push(completionVar);
        using var s = scope.Top.Loop.Push(new LoopScope(breakTarget, continueTarget, false, label) { CompletionVariable = completionVar });
        // The body's statements track their own values; its compiled value is not one (see TrackCompletion).
        var body = VisitStatement(doWhileBody);
        var test = BExpression.Not(JSValueBuilder.BooleanValue(VisitExpression(doWhileTest)));
        var loop = BExpression.Loop(BExpression.Block(body, BExpression.Label(continueTarget), BExpression.IfThen(test, BExpression.Goto(breakTarget))), breakTarget, null);

        return BExpression.Block(
            new Sequence<BParameterExpression> { completionVar },
            BExpression.Assign(completionVar, JSUndefinedBuilder.Value),
            BExpression.TailCallTransparentTryFinally(loop, PropagateCompletion(completionVar, outerCompletionVars)),
            completionVar);
    }
}
