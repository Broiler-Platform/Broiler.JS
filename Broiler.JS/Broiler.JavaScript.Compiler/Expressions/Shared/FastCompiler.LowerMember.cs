using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 4c; answers 132a and 164a): member accesses lowered from the shared library's tree,
// and the facts of a member that its read, a method call and a tag take from either tree.
partial class FastCompiler
{
    /// <summary>What a member's key is, as its read, a method call and a tag tell the kinds apart.</summary>
    private enum KeyKind
    {
        /// <summary>A name after a dot.</summary>
        Name,

        /// <summary>A private name after a dot; its text keeps the <c>#</c>.</summary>
        PrivateName,

        /// <summary>A name, or <c>this</c>, in brackets.</summary>
        ComputedName,
        True,
        False,
        String,

        /// <summary>A number, not a BigInt and not a decimal.</summary>
        Number,

        /// <summary>A BigInt; its text is the literal's.</summary>
        BigInt,

        /// <summary><c>null</c>, a regular expression or a decimal, which are evaluated and made a key at run time.</summary>
        OtherLiteral,

        /// <summary>Any other expression in brackets.</summary>
        Other,
    }

    /// <summary>A member's key.</summary>
    private readonly struct KeyUse(KeyKind kind, AstExpression node, in StringSpan name, string text, double number)
    {
        internal readonly KeyKind Kind = kind;

        /// <summary>The bridged node of a key in brackets, by which it is entered. Null for a name after a dot.</summary>
        internal readonly AstExpression Node = node;

        /// <summary>The name, where the key is one.</summary>
        internal readonly StringSpan Name = name;

        /// <summary>A string's value, the text of <c>true</c> and <c>false</c>, and a BigInt's.</summary>
        internal readonly string Text = text;

        internal readonly double Number = number;

        /// <summary>The key's text for a site's description (NullishAccess): a name or a string, else nothing.</summary>
        internal StringSpan PropertyText => Kind switch
        {
            KeyKind.Name or KeyKind.PrivateName or KeyKind.ComputedName => Name,
            KeyKind.String => Text,
            _ => default,
        };
    }

    /// <summary>
    /// A member access, as its read, a method call and a tag lower it. They read the member's facts from here, so they
    /// take one from either tree and have one body each.
    /// </summary>
    private readonly struct MemberUse(
        AstMemberExpression bridged,
        Lib.MemberExpression shared,
        AstExpression @object,
        bool isSuper,
        bool computed,
        bool coalesce,
        bool inOptionalChain,
        KeyUse key)
    {
        /// <summary>The bridged node, where the member is read from the bridged tree.</summary>
        internal readonly AstMemberExpression Bridged = bridged;

        /// <summary>The library's node, where the member is read from the library's tree.</summary>
        internal readonly Lib.MemberExpression Shared = shared;

        /// <summary>The bridged node of the object, by which it is entered.</summary>
        internal readonly AstExpression Object = @object;

        internal readonly bool IsSuper = isSuper;
        internal readonly bool Computed = computed;

        /// <summary>Whether the access is written with <c>?.</c>.</summary>
        internal readonly bool Coalesce = coalesce;

        /// <summary>Whether a link at or before this one is written with <c>?.</c>, with no parentheses between.</summary>
        internal readonly bool InOptionalChain = inOptionalChain;

        internal readonly KeyUse Key = key;

        public static implicit operator MemberUse(AstMemberExpression member) => new(
            member,
            null,
            member.Object,
            member.Object?.Type == FastNodeType.Super,
            member.Computed,
            member.Coalesce,
            member.InOptionalChain,
            KeyOf(member));
    }

    private static KeyUse KeyOf(AstMemberExpression member)
    {
        var property = member.Property;
        switch (property.Type)
        {
            case FastNodeType.Identifier:
                var id = (AstIdentifier)property;
                if (member.Computed)
                    return new KeyUse(KeyKind.ComputedName, id, id.Name, null, 0);

                var isPrivate = id.Name.Length > 0 && id.Name.Value[0] == '#';
                return new KeyUse(isPrivate ? KeyKind.PrivateName : KeyKind.Name, id, id.Name, null, 0);

            case FastNodeType.Literal:
                var literal = (AstLiteral)property;
                return literal.TokenType switch
                {
                    TokenTypes.True => new KeyUse(KeyKind.True, literal, default, literal.StringValue, 0),
                    TokenTypes.False => new KeyUse(KeyKind.False, literal, default, literal.StringValue, 0),
                    TokenTypes.String => new KeyUse(KeyKind.String, literal, default, literal.StringValue, 0),
                    TokenTypes.Number => new KeyUse(KeyKind.Number, literal, default, null, literal.NumericValue),
                    TokenTypes.BigInt => new KeyUse(KeyKind.BigInt, literal, default, literal.StringValue, 0),
                    _ => new KeyUse(KeyKind.OtherLiteral, literal, default, null, 0),
                };

            default:
                return new KeyUse(KeyKind.Other, property, default, null, 0);
        }
    }

    private MemberUse MemberOf(Lib.MemberExpression member) => new(
        null,
        member,
        PartnerOf(member.Object),
        member.Object is Lib.SuperExpression,
        member.IsComputed,
        member.IsOptional,
        InOptionalChain(member),
        KeyOf(member));

    private KeyUse KeyOf(Lib.MemberExpression member)
    {
        switch (member.Property)
        {
            case Lib.IdentifierName name:
                return new KeyUse(KeyKind.Name, null, name.Name, null, 0);
            case Lib.PrivateIdentifier @private:
                return new KeyUse(KeyKind.PrivateName, null, @private.Name, null, 0);
        }

        var key = WithoutParentheses((Lib.Expression)member.Property);
        var node = PartnerOf(key);
        switch (key)
        {
            case Lib.Identifier or Lib.ThisExpression:
                TryGetNameUse(key, out var name);
                return new KeyUse(KeyKind.ComputedName, node, name.Name, null, 0);
            case Lib.BooleanLiteral boolean:
                return boolean.Value
                    ? new KeyUse(KeyKind.True, node, default, "true", 0)
                    : new KeyUse(KeyKind.False, node, default, "false", 0);
            case Lib.StringLiteral @string:
                return new KeyUse(KeyKind.String, node, default, @string.Value, 0);
            case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.BigInt) != 0:
                return new KeyUse(KeyKind.BigInt, node, default, Written(number).Value, 0);
            case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.DecimalSuffix) == 0:
                return new KeyUse(KeyKind.Number, node, default, null, number.Value);
            case Lib.NumericLiteral or Lib.NullLiteral or Lib.RegularExpressionLiteral:
                return new KeyUse(KeyKind.OtherLiteral, node, default, null, 0);
            default:
                return new KeyUse(KeyKind.Other, node, default, null, 0);
        }
    }

    private BExpression LowerMember(Lib.MemberExpression member, AstExpression bridged)
    {
        var use = MemberOf(member);
        if (SharedJoin.IsChecking)
            CheckSame(use, (AstMemberExpression)bridged);

        return Member(use);
    }

    // ---- whether a link is in an optional chain -------------------------------------------------------

    // Each link's answer, so that a chain is walked once however many of its links are lowered.
    private Dictionary<Lib.Expression, bool> optionalChainLinks;
    private readonly List<Lib.Expression> chainSpine = [];

    /// <summary>
    /// Whether a member, call or tagged template is in an optional chain: whether it or a link before it is written with
    /// <c>?.</c>, with no parentheses between them. A tagged template is never written so, and passes its tag's answer on.
    /// </summary>
    private bool InOptionalChain(Lib.Expression link)
    {
        optionalChainLinks ??= new Dictionary<Lib.Expression, bool>(ReferenceEqualityComparer.Instance);
        var answer = false;
        for (var node = link; node is Lib.MemberExpression or Lib.CallExpression or Lib.TaggedTemplateExpression; node = Before(node))
        {
            if (optionalChainLinks.TryGetValue(node, out answer))
                break;

            chainSpine.Add(node);
        }

        for (var i = chainSpine.Count - 1; i >= 0; i--)
        {
            var node = chainSpine[i];
            answer |= node is Lib.MemberExpression { IsOptional: true } or Lib.CallExpression { IsOptional: true };
            optionalChainLinks[node] = answer;
        }

        chainSpine.Clear();
        return answer;

        static Lib.Expression Before(Lib.Expression node) => node switch
        {
            Lib.MemberExpression member => member.Object,
            Lib.CallExpression call => call.Callee,
            _ => ((Lib.TaggedTemplateExpression)node).Tag,
        };
    }

    // ---- the source text of an access, for a site's description ---------------------------------------

    /// <summary>
    /// The access as it was written, <c>config.server.tls</c>, from the start of its spine of members and calls to the end of
    /// its name; nothing for a key in brackets, or where the spine passes through parentheses (NullishAccess).
    /// </summary>
    /// <remarks>
    /// The spine stops at anything that is no member and no call, so a tagged template begins it at its template, and a
    /// private name ends it after its <c>#</c>, where the bridged tree's tokens put them.
    /// </remarks>
    private StringSpan AccessCodeOf(in MemberUse member)
    {
        if (member.Shared is not { } shared)
            return member.Bridged.AccessCode();

        if (shared.IsComputed)
            return default;

        Lib.Expression node = shared;
        while (true)
        {
            var next = node switch
            {
                Lib.MemberExpression link => link.Object,
                Lib.CallExpression call => call.Callee,
                _ => null,
            };

            if (next == null)
                break;

            if (next is Lib.ParenthesizedExpression)
                return default;

            node = next;
        }

        var start = node switch
        {
            Lib.TaggedTemplateExpression tagged => tagged.Quasi.Quasis[0].Span.Offset,
            Lib.TemplateLiteral template => template.Quasis[0].Span.Offset,
            _ => node.Span.Offset,
        };

        var end = shared.Property is Lib.PrivateIdentifier @private
            ? @private.Span.Offset + 1
            : shared.Property.Span.Offset + shared.Property.Span.Length;

        var length = end - start;
        return length <= 0 ? default : new StringSpan(sourceText, start, length);
    }

    // ---- the key of a method call and of a tag ----------------------------------------------------------

    /// <summary>The key a method call or a tag reads its function by, evaluated where it is not a constant.</summary>
    private BExpression MethodKey(in MemberUse member, out bool isPrivate)
    {
        var key = member.Key;
        isPrivate = key.Kind == KeyKind.PrivateName;
        switch (key.Kind)
        {
            case KeyKind.Name:
                return KeyOfName(key.Name);
            case KeyKind.PrivateName:
                return KeyOfPrivateName(key.Name);
            case KeyKind.ComputedName:
                return VisitExpression(key.Node);
            case KeyKind.String:
                return KeyOfName(key.Text);
            case KeyKind.Number:
                return NumberPropertyKey(key.Number, (AstLiteral)key.Node);
            case KeyKind.True or KeyKind.False or KeyKind.BigInt or KeyKind.OtherLiteral:
                // null / bigint / regexp / etc. literal key: evaluate the literal and coerce it to a property key at
                // runtime (mirrors the member read's path).
                return VisitLiteral((AstLiteral)key.Node);
            default:
                return key.Node is AstMemberExpression keyMember ? VisitMemberExpression(keyMember) : Visit(key.Node);
        }
    }

    /// <summary>The key a number names: an array index as itself, any other number evaluated and made a key at run time.</summary>
    private BExpression NumberPropertyKey(double value, AstLiteral literal)
    {
        // An array index is an integer in [0, 2**32-1); 4294967295 (uint.MaxValue) is
        // NOT one and names the ordinary string property "4294967295" (matching
        // TryGetArrayIndex and the member-read path). Folding it to a uint key would
        // store it at the element table's reserved sentinel slot and silently drop it.
        if (value == 0 || (value > 0 && value < uint.MaxValue && value % 1 == 0))
            return BExpression.Constant((uint)value);

        return VisitLiteral(literal);
    }

    // ---- the check mode's comparison ------------------------------------------------------------------

    // Whether two names are the same and held the same way: a name the tree keys by is a constant over the source's text, or
    // a string of its own, and the lowered tree holds whichever it is given.
    private static bool SameName(in StringSpan name, in StringSpan expected)
        => string.Equals(name.Value, expected.Value, StringComparison.Ordinal)
            && name.Offset == expected.Offset
            && name.Length == expected.Length;

    // In the join's check mode, every fact the lowering reads of a library member is compared with the bridged node's, so
    // that a run shows they agree, the site descriptions included, which the lowered tree does not print.
    private void CheckSame(in MemberUse shared, AstMemberExpression bridged)
    {
        MemberUse expected = bridged;
        var key = shared.Key;
        var expectedKey = expected.Key;
        var named = key.Kind is KeyKind.Name or KeyKind.PrivateName;
        if (!ReferenceEquals(shared.Object, expected.Object)
            || shared.IsSuper != expected.IsSuper
            || shared.Computed != expected.Computed
            || shared.Coalesce != expected.Coalesce
            || shared.InOptionalChain != expected.InOptionalChain
            || key.Kind != expectedKey.Kind
            || !named && !ReferenceEquals(key.Node, expectedKey.Node)
            || !SameName(key.Name, expectedKey.Name)
            || !string.Equals(key.Text, expectedKey.Text, StringComparison.Ordinal)
            || !key.Number.Equals(expectedKey.Number)
            || !string.Equals(AccessCodeOf(shared).Value, AccessCodeOf(expected).Value, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "The member at " + shared.Shared.Span.Offset + " reads differently from the shared tree: " + bridged + ".");
        }
    }
}
