using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 5a; answers 132a, 164a and 171a): the statements lowered from the shared library's tree.
partial class FastCompiler
{
    private BExpression LowerExpressionStatement(Lib.ExpressionStatement statement)
    {
        // A function or class declaration is a statement of its own kind in the library's tree, so an expression
        // statement here always completes with its value, and never declares a function an Annex B copy-out reads.
        var expression = WithoutParentheses(statement.Expression);
        return TrackCompletion(StatementExpression(expression, expression is Lib.AssignmentExpression));
    }

    // An empty statement where a statement stands alone, the body of a loop or a label: an expression statement of
    // nothing, which tracks no completion.
    private BExpression LowerEmptyStatement()
    {
        discardAssignmentResult = false;
        return TrackCompletion(BExpression.Empty);
    }

    private BExpression LowerIf(Lib.IfStatement statement)
        => If(Visit(statement.Test), () => VisitClause(statement.Consequent), statement.Alternate == null ? null : () => VisitClause(statement.Alternate));

    // Annex B.3.4: a function declaration as a clause is in a block of its own. Where its name is a parameter of the function around
    // it, it is lowered as a declaration in such a block.
    private BExpression VisitClause(Lib.Statement clause)
    {
        if (clause is not Lib.FunctionDeclaration declaration)
            return Visit(clause);

        if (scope.Top.Function is not { } function || !ParameterNamesContain(function, Written(declaration.Function.Name)))
            return VisitRuntimeFunctionDeclaration(declaration.Function, implicitBlockScoped: true);

        return Block(false, new Sequence<ListItem>(1) { ItemOf(clause) }, BlockDeclarationsAt(clause.Span.Offset), EmptyNames, FunctionNamesOf([clause]), [clause]);
    }

    private BExpression LowerLabelled(Lib.LabelledStatement statement)
    {
        if (TryLowerUsingLoop(statement, out var usingLoop))
            return usingLoop;

        var label = statement.Label.Name;
        return statement.Body is Lib.ForStatement or Lib.ForOfStatement or Lib.ForInStatement or Lib.WhileStatement or Lib.DoWhileStatement
            ? Visit(statement.Body, label)
            : Labeled(statement.Body, label, PrefixesLoop(statement));
    }
}
