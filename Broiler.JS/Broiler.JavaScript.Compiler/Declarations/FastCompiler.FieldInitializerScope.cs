using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// Whether the instance field initializers of a class with a written constructor must run in a function of their own,
    /// compiled in the class's scope, in place of being compiled into the constructor where they are installed.
    /// </summary>
    /// <remarks>
    /// An initializer is a method of its own whose scope is the class's (ECMA-262 15.7.10, ClassFieldDefinitionEvaluation): it
    /// sees none of the constructor's parameters and variables, nor those of an arrow or a block around a <c>super()</c> that
    /// installs it. Compiled into the constructor, it is compiled in the scope of the place that installs it, so it can do so
    /// only where it names none of them. Over-approximation is safe and costs a call per object: the constructor's names are
    /// every name it binds anywhere, the initializers' every name they mention, and a direct eval in an initializer can name
    /// anything.
    /// </remarks>
    // Row SC1 (commit 6d): a constructor and fields the join pairs are scanned in the library's tree.
    private bool InitializersNeedTheirOwnScope(in ElementUse constructor, IFastEnumerable<AstClassProperty> memberInits)
    {
        if (constructor.Shared is Lib.MethodDefinition { Function: var shared })
        {
            var initializers = new List<Lib.Expression>();
            var paired = true;
            var en = memberInits.GetFastEnumerator();
            while (en.MoveNext(out var member))
            {
                if (ElementUseOf(member).Shared is not Lib.FieldDefinition field)
                    paired = false;
                else if (field.Value != null)
                    initializers.Add(field.Value);
            }

            if (paired)
            {
                var needed = InitializersNeedTheirOwnScope(shared, initializers);
                if (SharedJoin.IsChecking && !needed && InitializersNeedTheirOwnScope(constructor.Function, memberInits))
                    throw new InvalidOperationException("The scan of the shared tree misses a name of the field initializers of the class whose constructor is at " + shared.Span.Offset + ".");

                return needed;
            }
        }

        return InitializersNeedTheirOwnScope(constructor.Function, memberInits);
    }

    private static bool InitializersNeedTheirOwnScope(AstFunctionExpression constructor, IFastEnumerable<AstClassProperty> memberInits)
    {
        var mentioned = new HashSet<string>(StringComparer.Ordinal);
        var scanner = new NestedFunctionScanner(mentioned);
        var any = false;
        var members = memberInits.GetFastEnumerator();
        while (members.MoveNext(out var member))
        {
            if (member.Init == null)
                continue;

            any = true;
            scanner.Visit(member.Init);
        }

        if (!any)
            return false;

        if (scanner.Dynamic)
            return true;

        var bound = new BindingNameCollector();
        bound.Visit(constructor);
        return bound.Names.Overlaps(mentioned);
    }

    /// <summary>
    /// Collects every name a function binds anywhere in it: its own name and parameters, and in its body, in blocks, arrows and
    /// nested functions alike, every declared variable, function, class and catch parameter. A name in a binding pattern's
    /// default or computed key counts as bound too, which only makes the set larger.
    /// </summary>
    private sealed class BindingNameCollector : AstReduce
    {
        private bool binding;

        public HashSet<string> Names { get; } = new(StringComparer.Ordinal);

        private void Bind(AstNode node)
        {
            if (node == null)
                return;

            var previous = binding;
            binding = true;
            Visit(node);
            binding = previous;
        }

        protected override AstNode VisitIdentifier(AstIdentifier identifier)
        {
            if (binding && identifier.Name.Value is { } name)
                Names.Add(name);
            return identifier;
        }

        protected override VariableDeclarator VisitVariableDeclarator(VariableDeclarator declarator)
        {
            Bind(declarator.Identifier);
            if (declarator.Init != null)
                Visit(declarator.Init);
            return declarator;
        }

        protected override ObjectProperty VisitObjectProperty(ObjectProperty property)
        {
            if (property.Key != null)
                Visit(property.Key);
            if (property.Value != null)
                Visit(property.Value);
            if (property.Init != null)
                Visit(property.Init);
            return property;
        }

        protected override Case VisitCase(Case @case)
        {
            if (@case.Test != null)
                Visit(@case.Test);
            var statements = @case.Statements.GetFastEnumerator();
            while (statements.MoveNext(out var statement))
                Visit(statement);
            return @case;
        }

        protected override AstNode VisitFunctionExpression(AstFunctionExpression functionExpression)
        {
            Bind(functionExpression.Id);
            return base.VisitFunctionExpression(functionExpression);
        }

        protected override AstNode VisitClassStatement(AstClassExpression classStatement)
        {
            Bind(classStatement.Identifier);
            return base.VisitClassStatement(classStatement);
        }

        protected override AstNode VisitTryStatement(AstTryStatement tryStatement)
        {
            Bind(tryStatement.CatchParam);
            return base.VisitTryStatement(tryStatement);
        }
    }
}
