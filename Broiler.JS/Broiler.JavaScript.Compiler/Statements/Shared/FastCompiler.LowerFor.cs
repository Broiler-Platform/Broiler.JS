using System;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 5c; answers 132a, 164a and 171a): the `for`, `for`-`in` and `for`-`of` loops, lowered
// from the shared library's tree. Each reads its head's kind, its update's kind and whether it awaits from the library's node,
// and enters each part through its bridged node. A loop with fresh variables for each iteration goes on to its plan
// (FastCompiler.LowerLexicalFor.cs, commit 9g).
partial class FastCompiler
{
    private BExpression LowerFor(Lib.ForStatement statement, AstForStatement bridged, string label)
    {
        if (loopPlans.TryGetValue(statement, out var plan))
            return LowerLetLoop(statement, bridged, plan, label);

        if (TryLowerUsingLoop(statement, bridged, out var usingLoop))
            return usingLoop;

        var init = HeadPartnerOf(statement.Init);
        var test = statement.Test == null ? null : PartnerOf(statement.Test);
        var update = statement.Update == null ? null : WithoutParentheses(statement.Update);
        var updateIsAssignment = update is Lib.AssignmentExpression;
        var body = StatementPartnerOf(statement.Body);
        if (SharedJoin.IsChecking)
        {
            CheckSameChild(init, bridged.Init);
            CheckSameChild(test, bridged.Test);
            CheckSameChild(update == null ? null : PartnerOf(update), bridged.Update);
            CheckSameChild(body, bridged.Body);
            var bridgedIsAssignment = bridged.Update is AstBinaryExpression assignment
                && assignment.Operator > TokenTypes.BeginAssignTokens
                && assignment.Operator < TokenTypes.EndAssignTokens;
            var bridgedIsCounter = bridged.Update is AstUnaryExpression { Operator: UnaryOperator.Increment or UnaryOperator.Decrement };
            if (updateIsAssignment != bridgedIsAssignment || update is Lib.UpdateExpression != bridgedIsCounter
                || SharedJoin.IsLexicalHead(statement.Init) != bridged.Init is AstVariableDeclaration { Kind: FastVariableKind.Let or FastVariableKind.Const })
            {
                throw Differs(statement);
            }
        }

        return For(() => Visit(init), SharedJoin.IsLexicalHead(statement.Init), test, update == null ? null : () => UpdateOf(update), updateIsAssignment, () => VisitStatement(body), label);
    }

    private BExpression LowerForIn(Lib.ForInStatement statement, AstForInStatement bridged, string label)
    {
        var head = HeadPartnerOf(statement.Left);
        var target = PartnerOf(statement.Right);
        var body = StatementPartnerOf(statement.Body);
        if (SharedJoin.IsChecking)
            CheckSameLoop(statement, head, target, body, bridged.Init, bridged.Target, bridged.Body, bridged.HeadTdzNames);

        if (loopPlans.TryGetValue(statement, out var plan))
        {
            var declaration = (AstVariableDeclaration)head;
            return ForIn(CarrierHead(declaration, plan), true, target, () => LowerIterationOf(statement.Body, body, declaration, plan), DeadNamesOf(plan), label);
        }

        return ForIn(head, statement.Left is Lib.VariableDeclaration, target, () => VisitStatement(body), null, label, HeadPatternOf(statement.Left, head));
    }

    private BExpression LowerForOf(Lib.ForOfStatement statement, AstForOfStatement bridged, string label)
    {
        var head = HeadPartnerOf(statement.Left);
        var target = PartnerOf(statement.Right);
        var body = StatementPartnerOf(statement.Body);
        if (SharedJoin.IsChecking)
        {
            CheckSameLoop(statement, head, target, body, bridged.Init, bridged.Target, bridged.Body, bridged.HeadTdzNames);
            if (statement.IsAwait != bridged.IsAwait)
                throw Differs(statement);
        }

        if (loopPlans.TryGetValue(statement, out var plan))
        {
            var declaration = (AstVariableDeclaration)head;
            return ForOf(CarrierHead(declaration, plan), true, target, () => LowerIterationOf(statement.Body, body, declaration, plan), statement.IsAwait, DeadNamesOf(plan), label);
        }

        return ForOf(head, statement.Left is Lib.VariableDeclaration, target, () => VisitStatement(body), statement.IsAwait, null, label, HeadPatternOf(statement.Left, head));
    }

    // The head's names, which the expression a for-in or for-of runs over cannot read.
    private static Sequence<StringSpan> DeadNamesOf(LoopPlan plan)
    {
        var names = new Sequence<StringSpan>(plan.Names.Length);
        foreach (var name in plan.Names)
            names.Add(name);
        return names;
    }

    // Row SC1 (commit 5d; answer 177a): the pattern a for-in or for-of head assigns each value to, of the library's tree: its
    // one declarator's target, or the head itself; null where a declaration has more than one declarator, which the loop
    // lowers otherwise.
    private PatternUse? HeadPatternOf(Lib.SyntaxNode left, AstNode head)
    {
        if (left is Lib.VariableDeclaration declaration)
        {
            if (declaration.Declarations.Count != 1)
                return null;

            var target = PatternOf(declaration.Declarations[0].Target);
            if (SharedJoin.IsChecking)
                CheckSamePattern(target, PatternOf(((AstVariableDeclaration)head).Declarators[0].Identifier));
            return target;
        }

        var pattern = PatternOf(left);
        if (SharedJoin.IsChecking)
            CheckSamePattern(pattern, PatternOf(head is AstExpression { Type: not FastNodeType.CallExpression } expression ? expression.ToPattern() : (AstExpression)head));
        return pattern;
    }

    // The bridged node of a loop's head: a `var` declaration, an expression, or an assignment target, which is the
    // expression it names or a pattern.
    private AstNode HeadPartnerOf(Lib.SyntaxNode head) => head switch
    {
        null => null,
        Lib.VariableDeclaration declaration => StatementPartnerOf(declaration),
        Lib.TargetPattern target => PartnerOf(target.Target),
        Lib.ArrayPattern or Lib.ObjectPattern => PatternPartnerOf((Lib.Pattern)head),
        Lib.Expression expression => PartnerOf(expression),
        _ => throw new InvalidOperationException("No head of a loop of the kind " + head.Kind + "."),
    };

    // In the join's check mode: a for-in or for-of loop's parts are the bridged loop's, and the bridge gave it no names of
    // a dead zone, which only the for-loop pass gives a loop whose head declares lexical bindings.
    private static void CheckSameLoop(Lib.Statement statement, AstNode head, AstExpression target, AstStatement body,
        AstNode bridgedHead, AstExpression bridgedTarget, AstStatement bridgedBody, IFastEnumerable<StringSpan> headTdzNames)
    {
        CheckSameChild(head, bridgedHead);
        CheckSameChild(target, bridgedTarget);
        CheckSameChild(body, bridgedBody);
        if (headTdzNames != null || (bridgedHead.Type == FastNodeType.VariableDeclaration) != (head is AstVariableDeclaration))
            throw Differs(statement);
    }
}
