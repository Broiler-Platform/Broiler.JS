using System;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 5a; answers 132a, 164a and 171a): the statements lowered from the shared library's
// tree. Each reads its kind, its label and its flags from the library's node, and enters each child through the child's
// bridged node, as the expressions do, so that one stack guard serves both paths. The body is the bridged visitor's, given
// the children, so it is written once.
partial class FastCompiler
{
    private BExpression LowerExpressionStatement(Lib.ExpressionStatement statement)
    {
        // A function or class declaration is a statement of its own kind in the library's tree, so an expression
        // statement here always completes with its value, and never declares a function an Annex B copy-out reads.
        var expression = WithoutParentheses(statement.Expression);
        return TrackCompletion(StatementExpression(PartnerOf(expression), expression is Lib.AssignmentExpression));
    }

    // An empty statement where a statement stands alone, the body of a loop or a label: an expression statement of
    // nothing, which tracks no completion.
    private BExpression LowerEmptyStatement()
    {
        discardAssignmentResult = false;
        return TrackCompletion(BExpression.Empty);
    }

    private BExpression LowerIf(Lib.IfStatement statement, AstIfStatement bridged)
        => If(PartnerOf(statement.Test), ClauseOf(statement.Consequent, bridged.True), statement.Alternate == null ? null : ClauseOf(statement.Alternate, bridged.False));

    // A clause that is a function declaration is the functions' (commit 6): it is read as the bridge holds it, which may be
    // a block the bridge made for it (Annex B.3.4) with no node in the library's tree.
    private AstStatement ClauseOf(Lib.Statement clause, AstStatement bridgedClause)
        => clause is Lib.FunctionDeclaration ? bridgedClause : StatementPartnerOf(clause);

    private BExpression LowerLabelled(Lib.LabelledStatement statement)
    {
        var label = statement.Label.Name;
        var body = StatementPartnerOf(statement.Body);
        return statement.Body switch
        {
            Lib.ForStatement => VisitForStatement((AstForStatement)body, label),
            Lib.ForOfStatement => VisitForOfStatement((AstForOfStatement)body, label),
            Lib.ForInStatement => VisitForInStatement((AstForInStatement)body, label),
            Lib.WhileStatement => VisitWhileStatement((AstWhileStatement)body, label),
            Lib.DoWhileStatement => VisitDoWhileStatement((AstDoWhileStatement)body, label),
            _ => Labeled(body, label, PrefixesLoop(statement)),
        };
    }

    // As PrefixesLoop of the bridged node: whether the label's body is a chain of labels that ends at a loop.
    private static bool PrefixesLoop(Lib.LabelledStatement statement)
    {
        if (statement.Body is not Lib.LabelledStatement nested)
            return false;

        while (nested.Body is Lib.LabelledStatement inner)
            nested = inner;

        return nested.Body is Lib.ForStatement or Lib.ForOfStatement or Lib.ForInStatement or Lib.WhileStatement or Lib.DoWhileStatement;
    }

    // The bridged node of a child statement. A statement the for-loop pass rebuilds is a new node, in no pair, so a
    // statement this reaches is one the pass kept, and its children are as the bridge built them.
    private AstStatement StatementPartnerOf(Lib.Statement node)
        => (AstStatement)sharedJoin.BridgedOf(node)
            ?? throw new InvalidOperationException("The join holds a statement and not its child of the kind " + node.Kind + ".");

    // In the join's check mode: the children and the facts read from the library's node are the bridged node's.
    private void CheckSameStatement(Lib.Statement node, AstStatement bridged)
    {
        switch (node)
        {
            case Lib.ExpressionStatement statement:
            {
                var expressionStatement = (AstExpressionStatement)bridged;
                var expression = WithoutParentheses(statement.Expression);
                CheckSameChild(PartnerOf(expression), expressionStatement.Expression);
                var isAssignment = expressionStatement.Expression is AstBinaryExpression assignment
                    && assignment.Operator > TokenTypes.BeginAssignTokens
                    && assignment.Operator < TokenTypes.EndAssignTokens;
                if (isAssignment != expression is Lib.AssignmentExpression
                    || expressionStatement.Expression is AstFunctionExpression { IsStatement: true } or AstClassExpression { IsDeclaration: true })
                {
                    throw Differs(node);
                }

                return;
            }

            case Lib.EmptyStatement:
                if (bridged is not AstExpressionStatement { Expression: AstEmptyExpression })
                    throw Differs(node);
                return;
            case Lib.IfStatement statement:
            {
                var ifStatement = (AstIfStatement)bridged;
                CheckSameChild(PartnerOf(statement.Test), ifStatement.Test);
                CheckSameClause(statement.Consequent, ifStatement.True);
                if ((statement.Alternate == null) != (ifStatement.False == null))
                    throw Differs(node);
                if (statement.Alternate != null)
                    CheckSameClause(statement.Alternate, ifStatement.False);
                return;
            }

            case Lib.WhileStatement statement:
                CheckSameChild(PartnerOf(statement.Test), ((AstWhileStatement)bridged).Test);
                CheckSameChild(StatementPartnerOf(statement.Body), ((AstWhileStatement)bridged).Body);
                return;
            case Lib.DoWhileStatement statement:
                CheckSameChild(PartnerOf(statement.Test), ((AstDoWhileStatement)bridged).Test);
                CheckSameChild(StatementPartnerOf(statement.Body), ((AstDoWhileStatement)bridged).Body);
                return;
            case Lib.ReturnStatement statement:
                CheckSameChild(statement.Argument == null ? null : PartnerOf(statement.Argument), ((AstReturnStatement)bridged).Argument);
                return;
            case Lib.ThrowStatement statement:
                CheckSameChild(PartnerOf(statement.Argument), ((AstThrowStatement)bridged).Argument);
                return;
            case Lib.WithStatement statement:
                CheckSameChild(PartnerOf(statement.Object), ((AstWithStatement)bridged).Object);
                CheckSameChild(StatementPartnerOf(statement.Body), ((AstWithStatement)bridged).Body);
                return;
            case Lib.LabelledStatement statement:
            {
                var labeled = (AstLabeledStatement)bridged;
                CheckSameChild(StatementPartnerOf(statement.Body), labeled.Body);
                if (statement.Label.Name != LabelName(labeled) || PrefixesLoop(statement) != PrefixesLoop(labeled))
                    throw Differs(node);
                return;
            }

            case Lib.BreakStatement statement:
                if (statement.Label?.Name != ((AstBreakStatement)bridged).Label?.Name.Value)
                    throw Differs(node);
                return;
            case Lib.ContinueStatement statement:
                if (statement.Label?.Name != ((AstContinueStatement)bridged).Label?.Name.Value)
                    throw Differs(node);
                return;
        }
    }

    private void CheckSameClause(Lib.Statement clause, AstStatement bridgedClause)
    {
        if (clause is not Lib.FunctionDeclaration)
            CheckSameChild(StatementPartnerOf(clause), bridgedClause);
    }

    private static void CheckSameChild(AstNode partner, AstNode child)
    {
        if (!ReferenceEquals(partner, child))
            throw new InvalidOperationException("A statement lowered from the shared tree meets a child its bridged node does not hold.");
    }

    private static InvalidOperationException Differs(Lib.Statement node)
        => new("The statement at " + node.Span.Offset + " is lowered from facts its bridged node does not hold.");
}
