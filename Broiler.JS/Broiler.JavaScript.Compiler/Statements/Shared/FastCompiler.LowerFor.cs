using System;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 5c; answers 132a, 164a and 171a): the `for`, `for`-`in` and `for`-`of` loops whose
// head the for-loop pass leaves as the bridge built it, lowered from the shared library's tree: a head with no
// declaration, a `var` declaration, an expression or an assignment target. Each reads its head's kind, its update's kind
// and whether it awaits from the library's node, and enters each part through its bridged node. A head's declaration or
// pattern is the destructuring engine's, which still reads the bridged one (answer 177a, until 5d). A loop whose head
// declares lexical bindings is rewritten by the pass and lowered from the bridged tree until 5d ports the pass.
partial class FastCompiler
{
    private BExpression LowerFor(Lib.ForStatement statement, AstForStatement bridged, string label)
    {
        var init = HeadPartnerOf(statement.Init);
        var test = statement.Test == null ? null : PartnerOf(statement.Test);
        var update = statement.Update == null ? null : WithoutParentheses(statement.Update);
        var updatePartner = update == null ? null : PartnerOf(update);
        var updateIsAssignment = update is Lib.AssignmentExpression;
        var counter = update is Lib.UpdateExpression counterUpdate ? new CounterUpdate(null, counterUpdate) : null;
        var body = StatementPartnerOf(statement.Body);
        if (SharedJoin.IsChecking)
        {
            CheckSameChild(init, bridged.Init);
            CheckSameChild(test, bridged.Test);
            CheckSameChild(updatePartner, bridged.Update);
            CheckSameChild(body, bridged.Body);
            var bridgedIsAssignment = bridged.Update is AstBinaryExpression assignment
                && assignment.Operator > TokenTypes.BeginAssignTokens
                && assignment.Operator < TokenTypes.EndAssignTokens;
            var bridgedIsCounter = bridged.Update is AstUnaryExpression { Operator: UnaryOperator.Increment or UnaryOperator.Decrement };
            if (updateIsAssignment != bridgedIsAssignment || (counter != null) != bridgedIsCounter
                || bridged.Init is AstVariableDeclaration { Kind: FastVariableKind.Let or FastVariableKind.Const })
            {
                throw Differs(statement);
            }
        }

        return For(init, false, test, updatePartner, updateIsAssignment, counter, body, label);
    }

    private BExpression LowerForIn(Lib.ForInStatement statement, AstForInStatement bridged, string label)
    {
        var head = HeadPartnerOf(statement.Left);
        var target = PartnerOf(statement.Right);
        var body = StatementPartnerOf(statement.Body);
        if (SharedJoin.IsChecking)
            CheckSameLoop(statement, head, target, body, bridged.Init, bridged.Target, bridged.Body, bridged.HeadTdzNames);

        return ForIn(head, statement.Left is Lib.VariableDeclaration, target, body, null, label, HeadPatternOf(statement.Left, head));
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

        return ForOf(head, statement.Left is Lib.VariableDeclaration, target, body, statement.IsAwait, null, label, HeadPatternOf(statement.Left, head));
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
