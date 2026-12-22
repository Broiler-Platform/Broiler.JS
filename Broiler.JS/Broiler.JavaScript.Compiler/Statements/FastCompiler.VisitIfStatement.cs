
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.LinqExpressions.Utils;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitIfStatement(AstIfStatement ifStatement)
    {
        if (TryLowerShared(ifStatement, out var lowered))
            return lowered;

        return If(ifStatement.Test, ifStatement.True, ifStatement.False);
    }

    // Row SC1 (commit 5a): the body of both paths, given the statement's children as bridged nodes. A clause that is a
    // function declaration is the bridged clause, which may be a block the bridge made for it (Annex B.3.4).
    private BExpression If(AstExpression ifTest, AstStatement ifTrue, AstStatement ifFalse)
    {
        var test = JSValueBuilder.BooleanValue(VisitExpression(ifTest));

        // Row SC1 (commit 3d): the function's generator kind is the model's fact its scope holds.
        if (scope.Top.IsGeneratorFunction)
        {
            var generatorTrueCase = IsIfClauseFunctionDeclaration(ifTrue, out var generatorTrueFunctionDeclaration)
                ? VisitRuntimeFunctionDeclaration(generatorTrueFunctionDeclaration, implicitBlockScoped: true).ToJSValue()
                : VisitStatement(ifTrue).ToJSValue();
            var generatorFalseCase = ifFalse == null
                ? JSUndefinedBuilder.Value
                : IsIfClauseFunctionDeclaration(ifFalse, out var generatorFalseFunctionDeclaration)
                    ? VisitRuntimeFunctionDeclaration(generatorFalseFunctionDeclaration, implicitBlockScoped: true).ToJSValue()
                    : VisitStatement(ifFalse).ToJSValue();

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
        var trueCase = IsIfClauseFunctionDeclaration(ifTrue, out var trueFunctionDeclaration)
            ? VisitRuntimeFunctionDeclaration(trueFunctionDeclaration, implicitBlockScoped: true).ToJSValue()
            : VisitStatement(ifTrue).ToJSValue();

        BExpression result;
        if (ifFalse != null)
        {
            var elseCase = IsIfClauseFunctionDeclaration(ifFalse, out var falseFunctionDeclaration)
                ? VisitRuntimeFunctionDeclaration(falseFunctionDeclaration, implicitBlockScoped: true).ToJSValue()
                : VisitStatement(ifFalse).ToJSValue();
            result = BExpression.Condition(test, trueCase, elseCase);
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

    // Row AB1 (commit 3e; answer 141a): whether an if clause is a function declaration is the model's answer
    // (Declaration.IsIfClauseFunction, kept for each clause's function by the offset of its node), so a parenthesised
    // function expression as a clause is an expression statement. The tree's own flag, which the parser bridge sets for a
    // FunctionDeclaration clause alone, is cross-checked: a clause the tree holds as a declaration that the model's set
    // does not hold throws, as a miss of the per-function facts map does.
    private bool IsIfClauseFunctionDeclaration(AstStatement clause, out AstFunctionExpression function)
    {
        if (clause is AstExpressionStatement { Expression: AstFunctionExpression candidate })
        {
            var isIfClauseFunction = ifClauseFunctionOffsets != null && ifClauseFunctionOffsets.Contains(candidate.Start.Span.Offset);
            if (candidate.IsStatement && !isIfClauseFunction)
                throw new System.InvalidOperationException("An if clause the tree holds as a function declaration is not one the semantic model calls an if clause's function: the if clauses' functions are keyed by the offset of the function's node.");

            if (isIfClauseFunction)
            {
                function = candidate;
                return true;
            }
        }

        function = null;
        return false;
    }
}
