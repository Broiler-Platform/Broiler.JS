using System;
using System.Collections.Generic;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// The compiler's typed walk over the shared library's tree (milestone SJL-15.5, commit 3a; rows RS2 and FF5, answer 74a:
/// "a typed walk from ParseResult.Tree inside the compiler folder"): every node, in source order, read through the public
/// child properties of its type, reporting each <c>Identifier</c> (an IdentifierReference), each <c>BindingIdentifier</c> and
/// each <c>FunctionDeclaration</c> to its caller. It keeps nothing: the caller reads the semantic model's answers at the
/// nodes it is given and keeps only compact facts (<c>FastCompiler.MapResolutions</c>).
/// </summary>
/// <remarks>
/// The tree has no public child list, so the walk is a switch over the node types. Its exhaustiveness is guarded without a
/// test: <see cref="Handled"/> names the kind each case handles, and the static constructor compares it with every member
/// of <c>SyntaxKind</c>, so a kind the walk does not handle throws at the first compile, never as a silently skipped
/// subtree; a node of a type no case names throws where it is met.
/// </remarks>
internal static class SharedTreeWalk
{
    // The SyntaxKind each case of Visit handles (one per node type of the tree).
    private static readonly Lib.SyntaxKind[] Handled =
    [
        Lib.SyntaxKind.Program, Lib.SyntaxKind.Identifier, Lib.SyntaxKind.BindingIdentifier, Lib.SyntaxKind.IdentifierName,
        Lib.SyntaxKind.PrivateIdentifier, Lib.SyntaxKind.ThisExpression, Lib.SyntaxKind.SuperExpression, Lib.SyntaxKind.NullLiteral,
        Lib.SyntaxKind.BooleanLiteral, Lib.SyntaxKind.NumericLiteral, Lib.SyntaxKind.StringLiteral, Lib.SyntaxKind.RegularExpressionLiteral,
        Lib.SyntaxKind.TemplateLiteral, Lib.SyntaxKind.TemplateElement, Lib.SyntaxKind.TaggedTemplateExpression, Lib.SyntaxKind.ArrayLiteral,
        Lib.SyntaxKind.ObjectLiteral, Lib.SyntaxKind.PropertyDefinition, Lib.SyntaxKind.ComputedPropertyName, Lib.SyntaxKind.SpreadElement,
        Lib.SyntaxKind.ParenthesizedExpression, Lib.SyntaxKind.FunctionExpression, Lib.SyntaxKind.ArrowFunctionExpression,
        Lib.SyntaxKind.ClassExpression, Lib.SyntaxKind.MemberExpression, Lib.SyntaxKind.CallExpression, Lib.SyntaxKind.ChainExpression,
        Lib.SyntaxKind.NewExpression, Lib.SyntaxKind.MetaProperty, Lib.SyntaxKind.ImportCall, Lib.SyntaxKind.UpdateExpression,
        Lib.SyntaxKind.UnaryExpression, Lib.SyntaxKind.AwaitExpression, Lib.SyntaxKind.BinaryExpression, Lib.SyntaxKind.LogicalExpression,
        Lib.SyntaxKind.PrivateInExpression, Lib.SyntaxKind.ConditionalExpression, Lib.SyntaxKind.AssignmentExpression,
        Lib.SyntaxKind.SequenceExpression, Lib.SyntaxKind.YieldExpression, Lib.SyntaxKind.Decorator, Lib.SyntaxKind.ArrayPattern,
        Lib.SyntaxKind.ObjectPattern, Lib.SyntaxKind.PatternProperty, Lib.SyntaxKind.AssignmentPattern, Lib.SyntaxKind.RestElement,
        Lib.SyntaxKind.TargetPattern, Lib.SyntaxKind.Function, Lib.SyntaxKind.Class, Lib.SyntaxKind.MethodDefinition,
        Lib.SyntaxKind.FieldDefinition, Lib.SyntaxKind.StaticBlock, Lib.SyntaxKind.BlockStatement, Lib.SyntaxKind.VariableDeclaration,
        Lib.SyntaxKind.VariableDeclarator, Lib.SyntaxKind.EmptyStatement, Lib.SyntaxKind.ExpressionStatement, Lib.SyntaxKind.IfStatement,
        Lib.SyntaxKind.DoWhileStatement, Lib.SyntaxKind.WhileStatement, Lib.SyntaxKind.ForStatement, Lib.SyntaxKind.ForInStatement,
        Lib.SyntaxKind.ForOfStatement, Lib.SyntaxKind.ContinueStatement, Lib.SyntaxKind.BreakStatement, Lib.SyntaxKind.ReturnStatement,
        Lib.SyntaxKind.WithStatement, Lib.SyntaxKind.SwitchStatement, Lib.SyntaxKind.SwitchCase, Lib.SyntaxKind.LabelledStatement,
        Lib.SyntaxKind.ThrowStatement, Lib.SyntaxKind.TryStatement, Lib.SyntaxKind.CatchClause, Lib.SyntaxKind.DebuggerStatement,
        Lib.SyntaxKind.FunctionDeclaration, Lib.SyntaxKind.ClassDeclaration, Lib.SyntaxKind.ImportDeclaration,
        Lib.SyntaxKind.ImportSpecifier, Lib.SyntaxKind.ImportAttribute, Lib.SyntaxKind.ExportNamedDeclaration,
        Lib.SyntaxKind.ExportDefaultDeclaration, Lib.SyntaxKind.ExportAllDeclaration, Lib.SyntaxKind.ExportSpecifier,
    ];

    static SharedTreeWalk()
    {
        var handled = new HashSet<Lib.SyntaxKind>(Handled);
        foreach (var kind in Enum.GetValues<Lib.SyntaxKind>())
        {
            if (!handled.Contains(kind))
                throw new InvalidOperationException("The compiler's walk over the shared tree handles no node of the kind " + Enum.GetName(kind) + ": a kind the walk does not know would drop its subtree's answers.");
        }
    }

    /// <summary>
    /// Walks <paramref name="program"/> and every node under it, in source order, calling <paramref name="reference"/> for
    /// each IdentifierReference, <paramref name="binding"/> for each BindingIdentifier and <paramref name="declaration"/>
    /// for each FunctionDeclaration statement (before the nodes it holds).
    /// </summary>
    internal static void Visit(Lib.ProgramNode program, Action<Lib.Identifier> reference, Action<Lib.BindingIdentifier> binding, Action<Lib.FunctionDeclaration> declaration)
        => new Walker(reference, binding, declaration).Visit(program);

    private sealed class Walker(Action<Lib.Identifier> reference, Action<Lib.BindingIdentifier> binding, Action<Lib.FunctionDeclaration> declaration) : Visitor
    {
        internal override void Visit(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case Lib.Identifier identifier:
                    reference(identifier);
                    return;
                case Lib.BindingIdentifier bindingIdentifier:
                    binding(bindingIdentifier);
                    return;
                case Lib.FunctionDeclaration functionDeclaration:
                    declaration(functionDeclaration);
                    break;
            }

            base.Visit(node);
        }
    }

    /// <summary>
    /// A walk over every node under one, in source order, whose <see cref="Visit"/> steps into a node's children: the base of
    /// the walk above and, from commit 6d, of the lowering's scans over the shared tree, each of which overrides it for the
    /// nodes it asks about.
    /// </summary>
    internal abstract class Visitor
    {
        protected void VisitAll<T>(IReadOnlyList<T> nodes) where T : Lib.SyntaxNode
        {
            if (nodes == null)
                return;

            for (var i = 0; i < nodes.Count; i++)
                Visit(nodes[i]);
        }

        internal virtual void Visit(Lib.SyntaxNode node)
        {
            switch (node)
            {
                case null:
                    return;

                // Names and leaves.
                case Lib.Identifier _:
                case Lib.BindingIdentifier _:
                case Lib.IdentifierName _:
                case Lib.PrivateIdentifier _:
                case Lib.ThisExpression _:
                case Lib.SuperExpression _:
                case Lib.NullLiteral _:
                case Lib.BooleanLiteral _:
                case Lib.NumericLiteral _:
                case Lib.StringLiteral _:
                case Lib.RegularExpressionLiteral _:
                case Lib.TemplateElement _:
                case Lib.EmptyStatement _:
                case Lib.DebuggerStatement _:
                    return;

                // The program, functions and classes.
                case Lib.ProgramNode program:
                    VisitAll(program.Parameters);
                    VisitAll(program.Body);
                    return;
                case Lib.FunctionNode function:
                    Visit(function.Name);
                    VisitAll(function.Parameters);
                    VisitAll(function.Body);
                    Visit(function.ExpressionBody);
                    return;
                case Lib.FunctionExpression functionExpression:
                    Visit(functionExpression.Function);
                    return;
                case Lib.ArrowFunctionExpression arrow:
                    Visit(arrow.Function);
                    return;
                case Lib.ClassNode @class:
                    VisitAll(@class.Decorators);
                    Visit(@class.Name);
                    Visit(@class.Heritage);
                    VisitAll(@class.Elements);
                    return;
                case Lib.ClassExpression classExpression:
                    Visit(classExpression.Class);
                    return;
                case Lib.MethodDefinition method:
                    VisitAll(method.Decorators);
                    Visit(method.Key);
                    Visit(method.Function);
                    return;
                case Lib.FieldDefinition field:
                    VisitAll(field.Decorators);
                    Visit(field.Key);
                    Visit(field.Value);
                    return;
                case Lib.StaticBlock staticBlock:
                    VisitAll(staticBlock.Body);
                    return;
                case Lib.Decorator decorator:
                    Visit(decorator.Expression);
                    return;

                // Expressions.
                case Lib.TemplateLiteral template:
                    VisitAll(template.Quasis);
                    VisitAll(template.Expressions);
                    return;
                case Lib.TaggedTemplateExpression tagged:
                    Visit(tagged.Tag);
                    Visit(tagged.Quasi);
                    return;
                case Lib.ArrayLiteral array:
                    VisitAll(array.Elements);
                    return;
                case Lib.ObjectLiteral @object:
                    VisitAll(@object.Properties);
                    return;
                case Lib.PropertyDefinition property:
                    Visit(property.Key);
                    Visit(property.Value);
                    return;
                case Lib.ComputedPropertyName computed:
                    Visit(computed.Expression);
                    return;
                case Lib.SpreadElement spread:
                    Visit(spread.Argument);
                    return;
                case Lib.ParenthesizedExpression parenthesized:
                    Visit(parenthesized.Expression);
                    return;
                case Lib.MemberExpression member:
                    Visit(member.Object);
                    Visit(member.Property);
                    return;
                case Lib.CallExpression call:
                    Visit(call.Callee);
                    VisitAll(call.Arguments);
                    return;
                case Lib.ChainExpression chain:
                    Visit(chain.Expression);
                    return;
                case Lib.NewExpression @new:
                    Visit(@new.Callee);
                    VisitAll(@new.Arguments);
                    return;
                case Lib.MetaProperty meta:
                    Visit(meta.Meta);
                    Visit(meta.Property);
                    return;
                case Lib.ImportCall importCall:
                    Visit(importCall.Source);
                    Visit(importCall.Options);
                    return;
                case Lib.UpdateExpression update:
                    Visit(update.Operand);
                    return;
                case Lib.UnaryExpression unary:
                    Visit(unary.Operand);
                    return;
                case Lib.AwaitExpression @await:
                    Visit(@await.Argument);
                    return;
                case Lib.BinaryExpression binary:
                    Visit(binary.Left);
                    Visit(binary.Right);
                    return;
                case Lib.LogicalExpression logical:
                    Visit(logical.Left);
                    Visit(logical.Right);
                    return;
                case Lib.PrivateInExpression privateIn:
                    Visit(privateIn.Name);
                    Visit(privateIn.Right);
                    return;
                case Lib.ConditionalExpression conditional:
                    Visit(conditional.Test);
                    Visit(conditional.Consequent);
                    Visit(conditional.Alternate);
                    return;
                case Lib.AssignmentExpression assignment:
                    Visit(assignment.Target);
                    Visit(assignment.Value);
                    return;
                case Lib.SequenceExpression sequence:
                    VisitAll(sequence.Expressions);
                    return;
                case Lib.YieldExpression yieldExpression:
                    Visit(yieldExpression.Argument);
                    return;

                // Patterns.
                case Lib.ArrayPattern arrayPattern:
                    VisitAll(arrayPattern.Elements);
                    return;
                case Lib.ObjectPattern objectPattern:
                    VisitAll(objectPattern.Properties);
                    return;
                case Lib.PatternProperty patternProperty:
                    Visit(patternProperty.Key);
                    Visit(patternProperty.Value);
                    return;
                case Lib.AssignmentPattern assignmentPattern:
                    Visit(assignmentPattern.Target);
                    Visit(assignmentPattern.Initializer);
                    return;
                case Lib.RestElement rest:
                    Visit(rest.Argument);
                    return;
                case Lib.TargetPattern target:
                    Visit(target.Target);
                    return;

                // Statements.
                case Lib.BlockStatement block:
                    VisitAll(block.Body);
                    return;
                case Lib.VariableDeclaration variables:
                    VisitAll(variables.Declarations);
                    return;
                case Lib.VariableDeclarator declarator:
                    Visit(declarator.Target);
                    Visit(declarator.Initializer);
                    return;
                case Lib.ExpressionStatement expressionStatement:
                    Visit(expressionStatement.Expression);
                    return;
                case Lib.IfStatement @if:
                    Visit(@if.Test);
                    Visit(@if.Consequent);
                    Visit(@if.Alternate);
                    return;
                case Lib.DoWhileStatement doWhile:
                    Visit(doWhile.Body);
                    Visit(doWhile.Test);
                    return;
                case Lib.WhileStatement @while:
                    Visit(@while.Test);
                    Visit(@while.Body);
                    return;
                case Lib.ForStatement @for:
                    Visit(@for.Init);
                    Visit(@for.Test);
                    Visit(@for.Update);
                    Visit(@for.Body);
                    return;
                case Lib.ForInStatement forIn:
                    Visit(forIn.Left);
                    Visit(forIn.Right);
                    Visit(forIn.Body);
                    return;
                case Lib.ForOfStatement forOf:
                    Visit(forOf.Left);
                    Visit(forOf.Right);
                    Visit(forOf.Body);
                    return;
                case Lib.ContinueStatement @continue:
                    Visit(@continue.Label);
                    return;
                case Lib.BreakStatement @break:
                    Visit(@break.Label);
                    return;
                case Lib.ReturnStatement @return:
                    Visit(@return.Argument);
                    return;
                case Lib.WithStatement withStatement:
                    Visit(withStatement.Object);
                    Visit(withStatement.Body);
                    return;
                case Lib.SwitchStatement @switch:
                    Visit(@switch.Discriminant);
                    VisitAll(@switch.Cases);
                    return;
                case Lib.SwitchCase @case:
                    Visit(@case.Test);
                    VisitAll(@case.Consequent);
                    return;
                case Lib.LabelledStatement labelled:
                    Visit(labelled.Label);
                    Visit(labelled.Body);
                    return;
                case Lib.ThrowStatement @throw:
                    Visit(@throw.Argument);
                    return;
                case Lib.TryStatement @try:
                    Visit(@try.Block);
                    Visit(@try.Handler);
                    Visit(@try.Finalizer);
                    return;
                case Lib.CatchClause @catch:
                    Visit(@catch.Parameter);
                    Visit(@catch.Body);
                    return;
                case Lib.FunctionDeclaration functionDeclaration:
                    Visit(functionDeclaration.Function);
                    return;
                case Lib.ClassDeclaration classDeclaration:
                    Visit(classDeclaration.Class);
                    return;

                // Modules.
                case Lib.ImportDeclaration import:
                    Visit(import.DefaultBinding);
                    Visit(import.NamespaceBinding);
                    VisitAll(import.NamedImports);
                    Visit(import.Source);
                    VisitAll(import.Attributes);
                    return;
                case Lib.ImportSpecifier importSpecifier:
                    Visit(importSpecifier.Imported);
                    Visit(importSpecifier.Local);
                    return;
                case Lib.ImportAttribute importAttribute:
                    Visit(importAttribute.Key);
                    Visit(importAttribute.Value);
                    return;
                case Lib.ExportNamedDeclaration exportNamed:
                    Visit(exportNamed.Declaration);
                    VisitAll(exportNamed.Specifiers);
                    Visit(exportNamed.Source);
                    VisitAll(exportNamed.Attributes);
                    return;
                case Lib.ExportDefaultDeclaration exportDefault:
                    Visit(exportDefault.Declaration);
                    return;
                case Lib.ExportAllDeclaration exportAll:
                    Visit(exportAll.Exported);
                    Visit(exportAll.Source);
                    VisitAll(exportAll.Attributes);
                    return;
                case Lib.ExportSpecifier exportSpecifier:
                    Visit(exportSpecifier.Local);
                    Visit(exportSpecifier.Exported);
                    return;

                default:
                    throw new InvalidOperationException("The compiler's walk over the shared tree met a node of a type it does not handle (" + Enum.GetName(node.Kind) + ").");
            }
        }
    }
}
