using System.Collections.Generic;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 4c; answers 132a and 164a): member accesses lowered from the shared library's tree,
// and the facts of a member that its read, a method call and a tag take.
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
    private readonly struct KeyUse(KeyKind kind, Lib.Expression node, in StringSpan name, string text, double number)
    {
        internal readonly KeyKind Kind = kind;

        /// <summary>A key in brackets; null for a name after a dot.</summary>
        internal readonly Lib.Expression Node = node;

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
    /// A member access, as its read, a method call, a tag, an assignment and a <c>delete</c> lower it.
    /// </summary>
    private readonly struct MemberUse(Lib.MemberExpression node, bool inOptionalChain, KeyUse key)
    {
        internal readonly Lib.MemberExpression Node = node;

        internal Lib.Expression Object => Node.Object;

        internal bool IsSuper => Node.Object is Lib.SuperExpression;

        internal bool Computed => Node.IsComputed;

        /// <summary>Whether the access is written with <c>?.</c>.</summary>
        internal bool Coalesce => Node.IsOptional;

        /// <summary>Whether a link at or before this one is written with <c>?.</c>, with no parentheses between.</summary>
        internal readonly bool InOptionalChain = inOptionalChain;

        internal readonly KeyUse Key = key;
    }

    private MemberUse MemberOf(Lib.MemberExpression member) => new(member, InOptionalChain(member), KeyOf(member));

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
        switch (key)
        {
            case Lib.Identifier or Lib.ThisExpression:
                TryGetNameUse(key, out var name);
                return new KeyUse(KeyKind.ComputedName, key, name.Name, null, 0);
            case Lib.BooleanLiteral boolean:
                return boolean.Value
                    ? new KeyUse(KeyKind.True, key, default, "true", 0)
                    : new KeyUse(KeyKind.False, key, default, "false", 0);
            case Lib.StringLiteral @string:
                return new KeyUse(KeyKind.String, key, default, @string.Value, 0);
            case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.BigInt) != 0:
                return new KeyUse(KeyKind.BigInt, key, default, Written(number).Value, 0);
            case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.DecimalSuffix) == 0:
                return new KeyUse(KeyKind.Number, key, default, null, number.Value);
            case Lib.NumericLiteral or Lib.NullLiteral or Lib.RegularExpressionLiteral:
                return new KeyUse(KeyKind.OtherLiteral, key, default, null, 0);
            default:
                return new KeyUse(KeyKind.Other, key, default, null, 0);
        }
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
    /// private name ends it after its <c>#</c>.
    /// </remarks>
    private StringSpan AccessCodeOf(in MemberUse member)
    {
        var shared = member.Node;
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
                return NumberPropertyKey(key.Number, key.Node);
            case KeyKind.True or KeyKind.False or KeyKind.BigInt or KeyKind.OtherLiteral:
                // null / bigint / regexp / etc. literal key: evaluate the literal and coerce it to a property key at
                // runtime (mirrors the member read's path).
                return LowerLiteral(key.Node);
            default:
                return Visit(key.Node);
        }
    }

    /// <summary>The key a number names: an array index as itself, any other number evaluated and made a key at run time.</summary>
    private BExpression NumberPropertyKey(double value, Lib.Expression literal)
    {
        // An array index is an integer in [0, 2**32-1); 4294967295 (uint.MaxValue) is
        // NOT one and names the ordinary string property "4294967295" (matching
        // TryGetArrayIndex and the member-read path). Folding it to a uint key would
        // store it at the element table's reserved sentinel slot and silently drop it.
        if (value == 0 || (value > 0 && value < uint.MaxValue && value % 1 == 0))
            return BExpression.Constant((uint)value);

        return LowerLiteral(literal);
    }

}
