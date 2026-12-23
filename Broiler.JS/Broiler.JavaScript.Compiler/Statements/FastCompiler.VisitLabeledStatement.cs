using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // A label on any statement but a loop, given the body, the label's name and whether the label is an outer label of a loop's label set.
    private BExpression Labeled(Lib.Statement labeledBody, string label, bool prefixesLoop)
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
    private static bool PrefixesLoop(Lib.LabelledStatement statement)
    {
        if (statement.Body is not Lib.LabelledStatement nested)
            return false;

        while (nested.Body is Lib.LabelledStatement inner)
            nested = inner;

        return nested.Body is Lib.ForStatement or Lib.ForOfStatement or Lib.ForInStatement or Lib.WhileStatement or Lib.DoWhileStatement;
    }
}
