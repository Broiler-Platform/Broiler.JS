using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commits 5c and 5d; answers 132a, 164a and 171a): the `for`, `for`-`in` and `for`-`of` loops,
// lowered from the shared library's tree. A loop with fresh variables for each iteration goes on to its plan
// (FastCompiler.LowerLexicalFor.cs, commit 9g).
partial class FastCompiler
{
    // A head that declares let, const, using or await using bindings.
    private static bool IsLexicalHead(Lib.SyntaxNode head)
        => head is Lib.VariableDeclaration { DeclarationKind: not Lib.DeclarationKind.Var };

    private BExpression LowerFor(Lib.ForStatement statement, string label)
    {
        if (loopPlans.TryGetValue(statement, out var plan))
            return LowerLetLoop(statement, plan, label);

        if (TryLowerUsingLoop(statement, out var usingLoop))
            return usingLoop;

        var update = statement.Update == null ? null : WithoutParentheses(statement.Update);
        return For(() => statement.Init is Lib.Statement declaration ? Visit(declaration) : Visit((Lib.Expression)statement.Init), IsLexicalHead(statement.Init),
            statement.Test, update == null ? null : () => UpdateOf(update), update is Lib.AssignmentExpression, () => Visit(statement.Body), label);
    }

    private BExpression LowerForIn(Lib.ForInStatement statement, string label)
        => loopPlans.TryGetValue(statement, out var plan)
            ? ForIn(CarrierHead((Lib.VariableDeclaration)statement.Left, plan), statement.Right, () => LowerIterationOf(statement.Body, (Lib.VariableDeclaration)statement.Left, plan), DeadNamesOf(plan), label)
            : ForIn(HeadOf(statement.Left), statement.Right, () => Visit(statement.Body), null, label);

    private BExpression LowerForOf(Lib.ForOfStatement statement, string label)
        => loopPlans.TryGetValue(statement, out var plan)
            ? ForOf(CarrierHead((Lib.VariableDeclaration)statement.Left, plan), statement.Right, () => LowerIterationOf(statement.Body, (Lib.VariableDeclaration)statement.Left, plan), statement.IsAwait, DeadNamesOf(plan), label)
            : ForOf(HeadOf(statement.Left), statement.Right, () => Visit(statement.Body), statement.IsAwait, null, label);

    // The head's names, which the expression a for-in or for-of runs over cannot read.
    private static Sequence<StringSpan> DeadNamesOf(LoopPlan plan)
    {
        var names = new Sequence<StringSpan>(plan.Names.Length);
        foreach (var name in plan.Names)
            names.Add(name);
        return names;
    }

    // The head of a for-in or for-of that declares a `var`, or nothing.
    private HeadUse HeadOf(Lib.SyntaxNode left)
        => left is Lib.VariableDeclaration declaration
            ? new HeadUse(PatternOf(declaration.Declarations[0].Target, isBinding: true), true, declaration.Declarations[0].Initializer)
            : new HeadUse(PatternOf(left), false, null);
}
