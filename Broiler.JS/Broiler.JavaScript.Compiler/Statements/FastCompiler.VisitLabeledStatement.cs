using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitLabeledStatement(AstLabeledStatement labeledStatement)
    {
        if (TryLowerShared(labeledStatement, out var lowered))
            return lowered;

        var label = LabelName(labeledStatement);
        switch (labeledStatement.Body.Type)
        {
            case FastNodeType.ForStatement:
                return VisitForStatement(labeledStatement.Body as AstForStatement, label);

            case FastNodeType.ForOfStatement:
                return VisitForOfStatement(labeledStatement.Body as AstForOfStatement, label);

            case FastNodeType.ForInStatement:
                return VisitForInStatement(labeledStatement.Body as AstForInStatement, label);

            case FastNodeType.WhileStatement:
                return VisitWhileStatement(labeledStatement.Body as AstWhileStatement, label);

            case FastNodeType.DoWhileStatement:
                return VisitDoWhileStatement(labeledStatement.Body as AstDoWhileStatement, label);

            default:
                return Labeled(labeledStatement.Body, label, PrefixesLoop(labeledStatement));
        }
    }

    // A label's name, with its escapes cooked, as a `break` or `continue` names it (answer 175a). The label's source text
    // was read until commit 5a, so `a\u0062: { break ab; }` was refused with "No label found for ab".
    private static string LabelName(AstLabeledStatement labeledStatement)
        => labeledStatement.Label.CookedText ?? labeledStatement.Label.Span.Value;

    // Row SC1 (commit 5a): the body of both paths for a label on any statement but a loop, given the body as a bridged
    // node, the label's name and whether the label is an outer label of a loop's label set.
    private BExpression Labeled(AstStatement labeledBody, string label, bool prefixesLoop)
    {
        var breakTarget = BExpression.Label();

        // A LabelledStatement completes with its item's completion, an empty one
        // included: unlike if, the loops, switch, try and with it applies no
        // UpdateEmpty(…, undefined), and a `break` to its own label only turns the
        // break into a normal completion carrying the break's value. Both values are
        // in the enclosing completion variables already when the body ends or breaks
        // (its statements track themselves, and a nested statement that completes
        // with undefined propagates that on its way out), so the body is emitted
        // plainly, with no completion variable of its own. One reset to undefined
        // and propagated outwards made `1; L: {}` and `1; L: var x = 2;` complete
        // with undefined, not 1.
        //
        // That also keeps a generator free of the try/finally wrapper the variable
        // needed: a generator's rewritten try region whose `finally` is SKIPPED by a
        // `break <label>` out of the body leaves a stale region on the generator's
        // try-region stack and corrupts the pending-completion unwinding of an
        // enclosing finally.
        using var s = scope.Top.Loop.Push(new LoopScope(breakTarget, null, false, label) { IsLabelOnly = true, PrefixesLoop = prefixesLoop });
        return BExpression.Block(
            VisitStatement(labeledBody),
            BExpression.Label(breakTarget),
            JSUndefinedBuilder.Value);
    }

    // True when the label is an outer label of a loop's label set (`L` in `L: M: while`):
    // its body is a chain of labels that ends at an IterationStatement. `continue L` then
    // continues that loop (LoopScope.GetContinue), while `break L` still leaves the whole
    // labelled statement through this label's own break target.
    private static bool PrefixesLoop(AstLabeledStatement labeledStatement)
    {
        if (labeledStatement.Body is not AstLabeledStatement nested)
            return false;

        while (nested.Body is AstLabeledStatement inner)
            nested = inner;

        return nested.Body.Type is FastNodeType.ForStatement
            or FastNodeType.ForOfStatement
            or FastNodeType.ForInStatement
            or FastNodeType.WhileStatement
            or FastNodeType.DoWhileStatement;
    }
}
