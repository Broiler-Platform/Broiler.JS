using System;

using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.LinqExpressions.Utils;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // An if statement, given its test, compiled, and what lowers each clause; ifFalse is null for none.
    private BExpression If(BExpression ifTest, Func<BExpression> ifTrue, Func<BExpression> ifFalse)
    {
        var test = JSValueBuilder.BooleanValue(ifTest);

        // Row SC1 (commit 3d): the function's generator kind is the model's fact its scope holds.
        if (scope.Top.IsGeneratorFunction)
        {
            var generatorTrueCase = ifTrue().ToJSValue();
            var generatorFalseCase = ifFalse == null ? JSUndefinedBuilder.Value : ifFalse().ToJSValue();

            return BExpression.Condition(test, generatorTrueCase, generatorFalseCase);
        }

        var completionVar = BExpression.Variable(typeof(JSValue), "#cv");
        var outerCompletionVars = GetCompletionVariables();
        using var completion = completionScopes.Push(completionVar);
        // The branches' statements track their own values into `#cv`, which starts as undefined:
        // that is UpdateEmpty(stmtCompletion, undefined), so a branch that completes empty — `{}`,
        // a declaration, an Annex B FunctionDeclaration — leaves the if undefined. ToJSValue only
        // gives the Condition's arms one type; their compiled values are not completion values
        // (see TrackCompletion) and are discarded.
        var trueCase = ifTrue().ToJSValue();

        BExpression result;
        if (ifFalse != null)
        {
            result = BExpression.Condition(test, trueCase, ifFalse().ToJSValue());
        }
        else
        {
            result = BExpression.Condition(test, trueCase, JSUndefinedBuilder.Value);
        }

        return BExpression.Block(
            new Sequence<BParameterExpression> { completionVar },
            BExpression.Assign(completionVar, JSUndefinedBuilder.Value),
            BExpression.TailCallTransparentTryFinally(result, PropagateCompletion(completionVar, outerCompletionVars)),
            completionVar);
    }
}
