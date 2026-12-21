using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;


namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    protected override BExpression VisitBreakStatement(AstBreakStatement breakStatement)
    {
        if (TryLowerShared(breakStatement, out var lowered))
            return lowered;

        return Break(breakStatement.Label?.Name.Value);
    }

    // Row SC1 (commit 5a): the body of both paths, given the label's name, or null.
    private BExpression Break(string name)
    {
        if (name != null)
        {
            // Answer 174a: the library refuses an undefined label at the parse, so a label the loop scopes miss is the
            // compiler's error, not the program's.
            var target = LoopScope.Get(name);
            return target == null ? throw NoLabelFound(name) : BExpression.Break(target.Break);
        }

        // An unlabeled `break` leaves the innermost loop or switch, never an enclosing
        // labelled block: `while (…) L: { break; }` exits the while.
        var ls = LoopScope.GetUnlabeledBreak();
        if (ls.IsSwitch)
            return BExpression.Goto(ls.Break);

        return BExpression.Break(ls.Break);
    }
}
