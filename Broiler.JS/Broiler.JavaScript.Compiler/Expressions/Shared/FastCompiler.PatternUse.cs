using System;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Patterns;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 5d; answers 132a, 177a and 181a): a destructuring pattern in either tree, as the
// destructuring engine (CreateAssignment) reads it. The engine has one body, which reads a pattern's kind and its parts from
// here. A pattern of the library's tree gives its structure from the library's nodes and its leaves through the join: a name
// from the library's node, a member target, a key and a default by their bridged nodes, by which the engine enters them.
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

    private readonly struct PatternUse
    {
        private PatternUse(PatternKind kind, AstExpression bridged, Lib.SyntaxNode shared, NameUse name, string inferenceName, bool isAssignDefault)
        {
            Kind = kind;
            Bridged = bridged;
            Shared = shared;
            Name = name;
            InferenceName = inferenceName;
            IsAssignDefault = isAssignDefault;
        }

        internal PatternKind Kind { get; }

        /// <summary>
        /// The bridged node, where the pattern is read from the bridged tree; for a pattern of the library's tree, the bridged
        /// node of a member target, null otherwise.
        /// </summary>
        internal AstExpression Bridged { get; }

        /// <summary>The library's node, where the pattern is read from the library's tree.</summary>
        internal Lib.SyntaxNode Shared { get; }

        /// <summary>The name, where the pattern is one.</summary>
        internal NameUse Name { get; }

        /// <summary>The name NamedEvaluation gives a default's anonymous function: the name's, or a carrier's source name.</summary>
        internal string InferenceName { get; }

        /// <summary>Whether a default is written with <c>=</c>, which ResolveVarTarget sees through.</summary>
        internal bool IsAssignDefault { get; }

        /// <summary>The bridged member target, where the pattern is one.</summary>
        internal AstMemberExpression Member => (AstMemberExpression)Bridged;

        internal static PatternUse Of(PatternKind kind, AstExpression bridged, Lib.SyntaxNode shared, NameUse name = default, string inferenceName = null, bool isAssignDefault = false)
            => new(kind, bridged, shared, name, inferenceName, isAssignDefault);
    }

    // One entry of an object pattern: a rest, whose target is Value; or a key, whether it is computed, its target and its
    // default. The key and the default are bridged nodes.
    private readonly record struct PropertyUse(bool IsRest, AstExpression Key, bool Computed, PatternUse Value, AstExpression Init);

    // A bridged pattern, as the engine read the bridged node.
    private static PatternUse PatternOf(AstExpression node) => node.Type switch
    {
        FastNodeType.Identifier => PatternUse.Of(PatternKind.Name, node, null, (AstIdentifier)node, ((AstIdentifier)node).InferenceName),
        FastNodeType.MemberExpression => PatternUse.Of(PatternKind.Member, node, null),
        FastNodeType.ObjectPattern => PatternUse.Of(PatternKind.Object, node, null),
        FastNodeType.ArrayPattern => PatternUse.Of(PatternKind.Array, node, null),
        FastNodeType.BinaryExpression => PatternUse.Of(PatternKind.Default, node, null, isAssignDefault: ((AstBinaryExpression)node).Operator == TokenTypes.Assign),
        FastNodeType.SpreadElement => PatternUse.Of(PatternKind.Rest, node, null),
        FastNodeType.EmptyExpression => PatternUse.Of(PatternKind.Hole, node, null),
        _ => PatternUse.Of(PatternKind.Other, node, null),
    };

    // A pattern of the library's tree: a binding pattern, a cover's conversion, or an assignment target (an expression in a
    // `for` head, or a TargetPattern's).
    private PatternUse PatternOf(Lib.SyntaxNode node)
    {
        if (node is Lib.TargetPattern target)
            node = target.Target;
        if (node is Lib.Expression expression)
            node = WithoutParentheses(expression);

        switch (node)
        {
            case null:
                return PatternUse.Of(PatternKind.Hole, null, null);
            case Lib.BindingIdentifier identifier:
            {
                var name = BindingNameOf(identifier);
                return PatternUse.Of(PatternKind.Name, null, node, name, name.Name.Value);
            }

            case Lib.Identifier or Lib.ThisExpression:
            {
                TryGetNameUse(node, out var name);
                return PatternUse.Of(PatternKind.Name, null, node, name, name.Name.Value);
            }

            case Lib.MemberExpression:
                return PatternUse.Of(PatternKind.Member, PartnerOf(node), node);
            case Lib.ObjectPattern:
                return PatternUse.Of(PatternKind.Object, null, node);
            case Lib.ArrayPattern:
                return PatternUse.Of(PatternKind.Array, null, node);
            case Lib.AssignmentPattern:
                return PatternUse.Of(PatternKind.Default, null, node, isAssignDefault: true);
            case Lib.RestElement:
                return PatternUse.Of(PatternKind.Rest, null, node);
            default:
                return PatternUse.Of(PatternKind.Other, node is Lib.Expression ? PartnerOf(node) : null, node);
        }
    }

    // The target of a default or a rest.
    private PatternUse PatternTargetOf(in PatternUse pattern) => pattern.Shared switch
    {
        Lib.AssignmentPattern assignment => PatternOf(assignment.Target),
        Lib.RestElement rest => PatternOf(rest.Argument),
        _ => pattern.Kind == PatternKind.Default
            ? PatternOf(((AstBinaryExpression)pattern.Bridged).Left)
            : PatternOf(((AstSpreadElement)pattern.Bridged).Argument),
    };

    // A default's value, as the bridged node by which it is entered.
    private AstExpression DefaultValueOf(in PatternUse pattern)
        => pattern.Shared is Lib.AssignmentPattern assignment ? PartnerOf(assignment.Initializer) : ((AstBinaryExpression)pattern.Bridged).Right;

    // An array pattern's elements, holes included.
    private Sequence<PatternUse> ElementsOf(in PatternUse pattern)
    {
        var elements = new Sequence<PatternUse>();
        if (pattern.Shared is Lib.ArrayPattern array)
        {
            foreach (var element in array.Elements)
                elements.Add(PatternOf(element));

            return elements;
        }

        var en = ((AstArrayPattern)pattern.Bridged).Elements.GetFastEnumerator();
        while (en.MoveNext(out var element))
            elements.Add(PatternOf(element));

        return elements;
    }

    // An object pattern's entries. The bridged tree holds a binding pattern's rest as a spread in the entry's key, and a
    // cover's as the entry's value; both are a rest of the same target here.
    private Sequence<PropertyUse> PropertiesOf(in PatternUse pattern)
    {
        var properties = new Sequence<PropertyUse>();
        if (pattern.Shared is Lib.ObjectPattern @object)
        {
            foreach (var property in @object.Properties)
            {
                if (property is Lib.RestElement rest)
                {
                    properties.Add(new PropertyUse(true, null, false, PatternOf(rest.Argument), null));
                    continue;
                }

                var entry = (Lib.PatternProperty)property;
                var computed = entry.Key is Lib.ComputedPropertyName;
                var key = entry.Key is Lib.ComputedPropertyName name ? PartnerOf(name.Expression) : (AstExpression)sharedJoin.BridgedOf(entry.Key)
                    ?? throw new InvalidOperationException("The join holds an object pattern and not its key of the kind " + entry.Key.Kind + ".");
                var (value, init) = entry.Value is Lib.AssignmentPattern assignment
                    ? (assignment.Target, PartnerOf(assignment.Initializer))
                    : (entry.Value, null);
                properties.Add(new PropertyUse(false, key, computed, PatternOf(value), init));
            }

            return properties;
        }

        var en = ((AstObjectPattern)pattern.Bridged).Properties.GetFastEnumerator();
        while (en.MoveNext(out var property))
        {
            if (property.Spread || property.Key == null)
                properties.Add(new PropertyUse(true, null, false, PatternOf(property.Value), null));
            else if (property.Key.Type == FastNodeType.SpreadElement)
                properties.Add(new PropertyUse(true, null, false, PatternOf(((AstSpreadElement)property.Key).Argument), null));
            else
                properties.Add(new PropertyUse(false, property.Key, property.Computed, PatternOf(property.Value), property.Init));
        }

        return properties;
    }

    // Row SC1 (commit 5d): a pattern of the library's tree for the engine, given its bridged node, against which the join's
    // check mode compares it.
    private PatternUse SharedPatternOf(Lib.SyntaxNode node, AstExpression bridged)
    {
        var pattern = PatternOf(node);
        if (SharedJoin.IsChecking)
            CheckSamePattern(pattern, PatternOf(bridged));

        return pattern;
    }

    // In the join's check mode: a pattern read from the library's tree is the bridged pattern, part by part: its kind, its
    // name, its member target, each element, each entry's key, kind and default.
    private void CheckSamePattern(in PatternUse shared, in PatternUse bridged)
    {
        var same = shared.Kind == bridged.Kind
            || (shared.Kind == PatternKind.Hole && bridged.Kind == PatternKind.Hole);
        if (same && shared.Kind == PatternKind.Name)
            same = shared.Name.Offset == bridged.Name.Offset && shared.Name.Name.Equals(bridged.Name.Name) && shared.InferenceName == bridged.InferenceName;
        if (same && shared.Kind == PatternKind.Member)
            same = ReferenceEquals(shared.Bridged, bridged.Bridged);
        if (!same)
            throw new InvalidOperationException("A pattern read from the shared tree differs from its bridged pattern (" + shared.Kind + ", " + bridged.Kind + ").");

        switch (shared.Kind)
        {
            case PatternKind.Default:
                CheckSamePattern(PatternTargetOf(shared), PatternTargetOf(bridged));
                CheckSameChild(DefaultValueOf(shared), DefaultValueOf(bridged));
                return;
            case PatternKind.Rest:
                CheckSamePattern(PatternTargetOf(shared), PatternTargetOf(bridged));
                return;
            case PatternKind.Array:
            {
                var elements = ElementsOf(shared);
                var others = ElementsOf(bridged);
                if (elements.Count != others.Count)
                    throw new InvalidOperationException("An array pattern read from the shared tree differs in length from its bridged pattern.");
                for (var i = 0; i < elements.Count; i++)
                    CheckSamePattern(elements[i], others[i]);
                return;
            }

            case PatternKind.Object:
            {
                var properties = PropertiesOf(shared);
                var others = PropertiesOf(bridged);
                if (properties.Count != others.Count)
                    throw new InvalidOperationException("An object pattern read from the shared tree differs in length from its bridged pattern.");
                for (var i = 0; i < properties.Count; i++)
                {
                    var (one, other) = (properties[i], others[i]);
                    if (one.IsRest != other.IsRest || one.Computed != other.Computed)
                        throw new InvalidOperationException("An object pattern's entry read from the shared tree differs from its bridged entry.");
                    CheckSameChild(one.Key, other.Key);
                    CheckSameChild(one.Init, other.Init);
                    CheckSamePattern(one.Value, other.Value);
                }

                return;
            }
        }
    }
}
