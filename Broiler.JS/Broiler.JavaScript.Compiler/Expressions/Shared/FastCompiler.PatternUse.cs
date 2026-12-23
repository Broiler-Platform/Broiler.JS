using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 5d; answers 132a, 177a and 181a): the destructuring patterns of the shared library's tree.
partial class FastCompiler
{
    private enum PatternKind
    {
        /// <summary>A name the value is bound or assigned to.</summary>
        Name,

        /// <summary>A member the value is assigned to.</summary>
        Member,

        Object,
        Array,

        /// <summary>A target with a default: <c>target = value</c>.</summary>
        Default,

        /// <summary>A rest element: <c>...target</c>.</summary>
        Rest,

        /// <summary>An elision of an array pattern.</summary>
        Hole,

        /// <summary>Anything else, which the engine refuses.</summary>
        Other,
    }

    /// <summary>A destructuring pattern, or a target in one, as the destructuring engine (CreateAssignment) reads it.</summary>
    private readonly struct PatternUse
    {
        internal PatternUse(PatternKind kind, Lib.SyntaxNode node, NameUse name = default, bool isBinding = false)
        {
            Kind = kind;
            Node = node;
            Name = name;
            IsBinding = isBinding;
        }

        internal PatternKind Kind { get; }

        /// <summary>The library's node; null for a hole and for a name a loop's plan makes.</summary>
        internal Lib.SyntaxNode Node { get; }

        /// <summary>The name, where the pattern is one.</summary>
        internal NameUse Name { get; }

        /// <summary>Whether the pattern declares its names, a parameter's among them; false for an assignment's, and for
        /// an arrow's parameters, which are read as an expression first.</summary>
        internal bool IsBinding { get; }

        /// <summary>A name a loop's plan makes.</summary>
        internal static PatternUse Named(NameUse name) => new(PatternKind.Name, null, name);
    }

    // One entry of an object pattern: a rest, whose target is Value; or a key, whether it is in brackets, its target and its
    // default.
    private readonly record struct PropertyUse(bool IsRest, Lib.SyntaxNode Key, bool Computed, PatternUse Value, Lib.Expression Init);

    // A pattern of the library's tree: a binding pattern, a cover's conversion, or an assignment target (an expression in a
    // `for` head, or a TargetPattern's).
    private PatternUse PatternOf(Lib.SyntaxNode node, bool isBinding = false)
    {
        if (node is Lib.TargetPattern target)
            node = target.Target;
        if (node is Lib.Expression expression)
            node = WithoutParentheses(expression);

        switch (node)
        {
            case null:
                return new PatternUse(PatternKind.Hole, null);
            case Lib.BindingIdentifier identifier:
                return new PatternUse(PatternKind.Name, node, BindingNameOf(identifier));
            case Lib.Identifier or Lib.ThisExpression:
                TryGetNameUse(node, out var name);
                return new PatternUse(PatternKind.Name, node, name);
            case Lib.MemberExpression:
                return new PatternUse(PatternKind.Member, node);
            case Lib.ObjectPattern:
                return new PatternUse(PatternKind.Object, node, isBinding: isBinding);
            case Lib.ArrayPattern:
                return new PatternUse(PatternKind.Array, node, isBinding: isBinding);
            case Lib.AssignmentPattern:
                return new PatternUse(PatternKind.Default, node, isBinding: isBinding);
            case Lib.RestElement:
                return new PatternUse(PatternKind.Rest, node, isBinding: isBinding);
            default:
                return new PatternUse(PatternKind.Other, node);
        }
    }

    private MemberUse MemberOf(in PatternUse pattern) => MemberOf((Lib.MemberExpression)pattern.Node);

    // The target of a default or a rest.
    private PatternUse PatternTargetOf(in PatternUse pattern)
        => PatternOf(pattern.Node is Lib.AssignmentPattern assignment ? assignment.Target : ((Lib.RestElement)pattern.Node).Argument, pattern.IsBinding);

    // A default's value.
    private static Lib.Expression DefaultValueOf(in PatternUse pattern) => ((Lib.AssignmentPattern)pattern.Node).Initializer;

    // An array pattern's elements, holes included.
    private Sequence<PatternUse> ElementsOf(in PatternUse pattern)
    {
        var elements = new Sequence<PatternUse>();
        foreach (var element in ((Lib.ArrayPattern)pattern.Node).Elements)
            elements.Add(PatternOf(element, pattern.IsBinding));

        return elements;
    }

    // An object pattern's entries.
    private Sequence<PropertyUse> PropertiesOf(in PatternUse pattern)
    {
        var properties = new Sequence<PropertyUse>();
        foreach (var property in ((Lib.ObjectPattern)pattern.Node).Properties)
        {
            if (property is Lib.RestElement rest)
            {
                properties.Add(new PropertyUse(true, null, false, PatternOf(rest.Argument, pattern.IsBinding), null));
                continue;
            }

            var entry = (Lib.PatternProperty)property;
            var computed = entry.Key as Lib.ComputedPropertyName;
            var key = computed != null ? WithoutParentheses(computed.Expression) : entry.Key;
            var (value, init) = entry.Value is Lib.AssignmentPattern assignment
                ? (assignment.Target, assignment.Initializer)
                : (entry.Value, null);
            properties.Add(new PropertyUse(false, key, computed != null, PatternOf(value, pattern.IsBinding), init));
        }

        return properties;
    }
}
