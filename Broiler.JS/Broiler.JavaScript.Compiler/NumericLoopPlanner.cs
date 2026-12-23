using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// Recognizes one deliberately narrow counted-reduction shape for the Phase 5
/// speculative numeric tier. Any uncertainty leaves the ordinary compiler path intact.
/// </summary>
/// <remarks>
/// This is the compile-time half of the <b>restart contract</b>
/// (docs/performance-roadmap.md item 4-3a). A plan produced here is consumed by
/// <see cref="NumericLoopPlan.Compile"/>, whose bailout is <em>restart</em> — re-enter the
/// unoptimized function with the original arguments — and restart is only sound under three
/// conditions. The third one is this class's to enforce; see <c>RejectsSuspendableBodies</c>
/// below.
/// </remarks>
internal static class NumericLoopPlanner
{
    // Row SC1 (milestone SJL-15.5, commit 3d): the function's generator and async kinds are the model's facts, which the
    // caller passes, in place of the tree's flags.
    public static NumericLoopPlan TryCreate(in NumericSource source, bool isGenerator, bool isAsync)
    {
        // RESTART CONTRACT, condition 3: never speculate on a suspendable body.
        //
        // The bailout re-enters the function from the top. A generator or async body may
        // already have yielded, so re-entering it would re-run every effect before the
        // suspension point — and unlike the other two conditions, that is not something the
        // guard placement can fix. It is a property of the function, so it is refused here.
        //
        // This was already true before 4-3a, but only INCIDENTALLY: the EnableTiering call in
        // FastCompiler.CreateFunction sits inside the ordinary-function `else` branch, while
        // generators and async functions take earlier branches. Nothing said so, and hoisting
        // that call out of the branch — an ordinary-looking refactor — would have silently
        // started tiering them, replacing a delegate that returns a generator object with one
        // that returns a number. Stated and enforced at the decision point instead, so the
        // property survives the branch structure changing.
        if (isGenerator || isAsync)
            return null;

        var shape = source.Node is Lib.FunctionNode function ? ShapeOf(function) : null;
        if (shape == null)
            return null;

        var (parameters, (accumulatorName, accumulatorInitial), (inductionName, inductionInitial), test, update, reduction, returned) = shape;
        if (returned.Kind != NumericUseKind.Name || returned.Name != accumulatorName
            || accumulatorName == inductionName
            || test.Kind != NumericUseKind.Binary
            || !IsName(test.Left, inductionName)
            || test.Right.Kind != NumericUseKind.Name
            || test.Right.Name == accumulatorName
            || test.Right.Name == inductionName
            || !parameters.TryGetValue(test.Right.Name, out var limitArgumentIndex)
            || !TryGetComparison(test.Operator, out var comparison)
            || !TryGetStep(update, inductionName, out var step)
            || !TryGetReduction(reduction, accumulatorName, inductionName, out var scale, out var offset))
        {
            return null;
        }

        if ((comparison is NumericLoopComparison.LessThan or NumericLoopComparison.LessThanOrEqual && step < 0)
            || (comparison is NumericLoopComparison.GreaterThan or NumericLoopComparison.GreaterThanOrEqual && step > 0))
        {
            return null;
        }

        return new NumericLoopPlan(
            limitArgumentIndex,
            accumulatorInitial,
            inductionInitial,
            step,
            comparison,
            scale,
            offset);
    }

    // What the planner asks of a function: parameters that are plain names, then `var a = <number>; for (var i = <number>; test;
    // update) reduction; return x;`. Null for any other function.
    private sealed record Shape(Dictionary<string, int> Parameters, (string Name, double Value) Accumulator, (string Name, double Value) Induction,
        NumericUse Test, NumericUse Update, NumericUse Reduction, NumericUse Returned);

    private static Shape ShapeOf(Lib.FunctionNode function)
    {
        if (function.ExpressionBody != null)
            return null;

        var parameters = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var parameter in function.Parameters)
        {
            if (parameter is not Lib.BindingIdentifier identifier || !parameters.TryAdd(identifier.Name, parameters.Count))
                return null;
        }

        // A loop whose head declares a `let` is made with temporaries beside its variable, so it is not this shape.
        var statements = Kept(function.Body);
        if (statements.Count != 3
            || !TryGetSingleNumericDeclaration(statements[0], out var accumulator)
            || statements[1] is not Lib.ForStatement { Init: Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Var } head } loop
            || !TryGetSingleNumericDeclaration(head, out var induction)
            || statements[2] is not Lib.ReturnStatement { Argument: { } returned })
        {
            return null;
        }

        var inner = loop.Body;
        if (inner is Lib.BlockStatement block)
        {
            var only = Kept(block.Body);
            if (only.Count != 1)
                return null;
            inner = only[0];
        }

        return inner is Lib.ExpressionStatement { Expression: var reduction }
            ? new Shape(parameters, accumulator, induction, NumericUse.Of(loop.Test), NumericUse.Of(loop.Update), NumericUse.Of(reduction), NumericUse.Of(returned))
            : null;
    }

    // A list's statements but for those the lowering makes nothing of.
    private static List<Lib.Statement> Kept(IReadOnlyList<Lib.Statement> statements)
    {
        var kept = new List<Lib.Statement>(statements.Count);
        foreach (var statement in statements)
        {
            if (!FastCompiler.IsElidable(statement))
                kept.Add(statement);
        }

        return kept;
    }

    private static bool TryGetSingleNumericDeclaration(Lib.Statement statement, out (string Name, double Value) declared)
    {
        declared = default;
        if (statement is not Lib.VariableDeclaration { DeclarationKind: Lib.DeclarationKind.Var or Lib.DeclarationKind.Let, Declarations: { Count: 1 } declarations }
            || declarations[0].Target is not Lib.BindingIdentifier identifier
            || !TryGetNumber(NumericUse.Of(declarations[0].Initializer), out var value))
        {
            return false;
        }

        declared = (identifier.Name, value);
        return true;
    }

    private static bool IsName(NumericUse use, string name) => use.Kind == NumericUseKind.Name && use.Name == name;

    private static bool TryGetComparison(TokenTypes token, out NumericLoopComparison comparison)
    {
        comparison = token switch
        {
            TokenTypes.Less => NumericLoopComparison.LessThan,
            TokenTypes.LessOrEqual => NumericLoopComparison.LessThanOrEqual,
            TokenTypes.Greater => NumericLoopComparison.GreaterThan,
            TokenTypes.GreaterOrEqual => NumericLoopComparison.GreaterThanOrEqual,
            _ => default,
        };
        return token is TokenTypes.Less or TokenTypes.LessOrEqual or TokenTypes.Greater or TokenTypes.GreaterOrEqual;
    }

    private static bool TryGetStep(NumericUse update, string inductionName, out double step)
    {
        step = default;
        if (update.Kind == NumericUseKind.Unary && IsName(update.Operand, inductionName))
        {
            step = update.UnaryOperator switch
            {
                UnaryOperator.Increment => 1,
                UnaryOperator.Decrement => -1,
                _ => 0,
            };
            return step != 0;
        }

        if (update.Kind == NumericUseKind.Binary && IsName(update.Left, inductionName) && TryGetNumber(update.Right, out var amount))
        {
            step = update.Operator switch
            {
                TokenTypes.AssignAdd => amount,
                TokenTypes.AssignSubtract => -amount,
                _ => 0,
            };
            return step != 0 && !double.IsNaN(step);
        }

        return false;
    }

    private static bool TryGetReduction(NumericUse reduction, string accumulatorName, string inductionName, out double scale, out double offset)
    {
        scale = default;
        offset = default;
        return reduction is { Kind: NumericUseKind.Binary, Operator: TokenTypes.AssignAdd }
            && IsName(reduction.Left, accumulatorName)
            && TryGetAffineTerm(reduction.Right, inductionName, out scale, out offset);
    }

    private static bool TryGetAffineTerm(NumericUse expression, string inductionName, out double scale, out double offset)
    {
        if (IsName(expression, inductionName))
        {
            scale = 1;
            offset = 0;
            return true;
        }
        if (TryGetNumber(expression, out var constant))
        {
            scale = 0;
            offset = constant;
            return true;
        }
        if (expression.Kind != NumericUseKind.Binary)
        {
            scale = offset = default;
            return false;
        }

        var leftIsInduction = IsName(expression.Left, inductionName);
        var rightIsInduction = IsName(expression.Right, inductionName);
        var leftIsNumber = TryGetNumber(expression.Left, out var leftNumber);
        var rightIsNumber = TryGetNumber(expression.Right, out var rightNumber);

        if (expression.Operator == TokenTypes.Plus)
        {
            if (leftIsInduction && rightIsNumber)
            {
                scale = 1;
                offset = rightNumber;
                return true;
            }
            if (leftIsNumber && rightIsInduction)
            {
                scale = 1;
                offset = leftNumber;
                return true;
            }
        }
        else if (expression.Operator == TokenTypes.Minus)
        {
            if (leftIsInduction && rightIsNumber)
            {
                scale = 1;
                offset = -rightNumber;
                return true;
            }
            if (leftIsNumber && rightIsInduction)
            {
                scale = -1;
                offset = leftNumber;
                return true;
            }
        }
        else if (expression.Operator == TokenTypes.Multiply)
        {
            if (leftIsInduction && rightIsNumber)
            {
                scale = rightNumber;
                offset = 0;
                return true;
            }
            if (leftIsNumber && rightIsInduction)
            {
                scale = leftNumber;
                offset = 0;
                return true;
            }
        }

        scale = offset = default;
        return false;
    }

    private static bool TryGetNumber(NumericUse expression, out double value)
    {
        value = expression.Kind == NumericUseKind.Number ? expression.Number : default;
        return expression.Kind == NumericUseKind.Number;
    }
}
