using System;
using System.Text;
using Broiler.ECMAScript;
using Broiler.ECMAScript.Numbers;
using Broiler.JavaScript.Ast;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 4d; answers 132a and 164a): array and object literals lowered from the shared library's
// tree.
partial class FastCompiler
{
    // ---- array literals ---------------------------------------------------------------------------------

    private BExpression LowerArray(Lib.ArrayLiteral array)
    {
        if (TryEncodeConstantArrayLiteral(array, out var template))
            return JSArrayBuilder.FromTemplate(template);

        var list = new Sequence<BElementInit>();
        foreach (var item in array.Elements)
        {
            if (item == null)
            {
                list.Add(BExpression.ElementInit(JSArrayBuilder._Add, [BExpression.Null]));
                continue;
            }

            if (item is Lib.SpreadElement spread)
            {
                list.Add(BExpression.ElementInit(JSArrayBuilder._AddRange, [VisitBridgedOf(spread.Argument)]));
                continue;
            }

            list.Add(BExpression.ElementInit(JSArrayBuilder._Add, [VisitBridgedOf(item)]));
        }

        return NewArray(list);
    }

    // The constant array's template from the library's tree, as TryEncodeConstantArrayLiteral makes it from the bridged
    // tree: an element in parentheses is the element, which the bridged tree marks and does not wrap.
    private static bool TryEncodeConstantArrayLiteral(Lib.ArrayLiteral array, out string encoded)
    {
        encoded = null;
        var builder = new StringBuilder();
        var elementCount = 0;
        if (!TryEncodeConstantArray(array, builder, ref elementCount)
            || elementCount < ConstantArrayTemplateThreshold)
        {
            return false;
        }

        encoded = builder.ToString();
        return true;
    }

    private static bool TryEncodeConstantArray(Lib.ArrayLiteral array, StringBuilder builder, ref int elementCount)
    {
        builder.Append('a');
        builder.Append(array.Elements.Count.ToString(System.Globalization.CultureInfo.InvariantCulture));
        builder.Append(':');

        foreach (var element in array.Elements)
        {
            elementCount++;
            if (!TryEncodeConstantElement(element, builder, ref elementCount))
                return false;
        }

        return true;
    }

    private static bool TryEncodeConstantElement(Lib.Expression element, StringBuilder builder, ref int elementCount)
    {
        // An elision: the length advances, no element is created.
        if (element == null)
        {
            builder.Append('h');
            return true;
        }

        switch (WithoutParentheses(element))
        {
            case Lib.ArrayLiteral nested:
                return TryEncodeConstantArray(nested, builder, ref elementCount);
            case Lib.StringLiteral @string:
                EncodeConstantString(@string.Value, builder);
                return true;
            case Lib.NumericLiteral number when (number.Flags & (Lib.NumericLiteralFlags.BigInt | Lib.NumericLiteralFlags.DecimalSuffix)) == 0:
                EncodeConstantNumber(number.Value, builder);
                return true;
            case Lib.BooleanLiteral boolean:
                builder.Append(boolean.Value ? 't' : 'f');
                return true;
            case Lib.NullLiteral:
                builder.Append('n');
                return true;
            default:
                return false;
        }
    }

    // ---- object literals --------------------------------------------------------------------------------

    /// <summary>What an object literal's entry is named by, where its name is no expression in brackets.</summary>
    private enum EntryKeyKind
    {
        Name,
        String,

        /// <summary>A number, not a BigInt and not a decimal.</summary>
        Number,
        BigInt,

        /// <summary>An expression in brackets.</summary>
        Computed,

        /// <summary>A name the lowering refuses, a decimal or a private name.</summary>
        Other,
    }

    /// <summary>
    /// An object literal's entry, a property or a spread, as its lowering reads it from either tree. The entry's bridged node
    /// is kept for what the functions' family still reads of it: a method's function and the names NamedEvaluation gives.
    /// </summary>
    private readonly struct EntryUse
    {
        /// <summary>The bridged entry: an <see cref="AstClassProperty"/> or an <see cref="AstSpreadElement"/>.</summary>
        internal readonly AstNode Bridged;

        internal readonly bool IsSpread;
        internal readonly AstPropertyKind Kind;

        /// <summary>The bridged node of the spread's argument, the value or a method's function; null for a shorthand.</summary>
        internal readonly AstExpression Value;

        /// <summary>A shorthand's name, which is its value too (commit 6a).</summary>
        internal readonly NameUse? Shorthand;

        internal readonly bool Computed;

        /// <summary>Whether the entry is <c>__proto__: value</c>, which sets the prototype (B.3.1).</summary>
        internal readonly bool IsProtoSetter;

        internal readonly EntryKeyKind KeyKind;
        internal readonly StringSpan Name;

        /// <summary>A string's value, and a BigInt's text.</summary>
        internal readonly string Text;

        internal readonly double Number;

        /// <summary>The bridged node of a key in brackets, or the bridged literal of a number.</summary>
        internal readonly AstExpression KeyNode;

        /// <summary>The library's literal of a number, where the entry is read from the library's tree.</summary>
        internal readonly Lib.NumericLiteral SharedNumber;

        /// <summary>Whether the key is a number that is an array index (<see cref="UInt"/>).</summary>
        internal readonly bool KeyIsUInt;

        internal readonly uint UInt;

        internal EntryUse(AstNode entry)
        {
            Bridged = entry;
            if (entry is AstSpreadElement spread)
            {
                IsSpread = true;
                Value = spread.Argument;
                return;
            }

            if (entry is not AstClassProperty property)
                return;

            Kind = property.Kind;
            Value = property.Init;
            Computed = property.Computed;
            IsProtoSetter = IsObjectLiteralProtoSetter(property);
            var key = property.Key;
            if (Computed)
            {
                KeyKind = EntryKeyKind.Computed;
                KeyNode = key;
                KeyIsUInt = key.IsUIntLiteral(out UInt);
                return;
            }

            switch (key)
            {
                case AstIdentifier { Type: FastNodeType.Identifier } id:
                    KeyKind = EntryKeyKind.Name;
                    Name = id.Name;
                    if (ReferenceEquals(property.Init, id))
                    {
                        Shorthand = id;
                        Value = null;
                    }

                    break;
                case AstLiteral { Type: FastNodeType.Literal, TokenType: TokenTypes.String } @string:
                    KeyKind = EntryKeyKind.String;
                    Text = @string.StringValue;
                    break;
                case AstLiteral { Type: FastNodeType.Literal, TokenType: TokenTypes.Number } number:
                    KeyKind = EntryKeyKind.Number;
                    Number = number.NumericValue;
                    KeyNode = number;
                    KeyIsUInt = number.IsUIntLiteral(out UInt);
                    break;
                case AstLiteral { Type: FastNodeType.Literal, TokenType: TokenTypes.BigInt } bigInt:
                    KeyKind = EntryKeyKind.BigInt;
                    Text = bigInt.StringValue;
                    break;
                default:
                    KeyKind = EntryKeyKind.Other;
                    break;
            }
        }

        internal EntryUse(FastCompiler compiler, Lib.SyntaxNode entry, AstNode bridged)
        {
            Bridged = bridged;
            if (entry is Lib.SpreadElement spread)
            {
                IsSpread = true;
                Value = compiler.PartnerOf(spread.Argument);
                return;
            }

            var definition = (Lib.PropertyDefinition)entry;
            Kind = definition.PropertyKind switch
            {
                Lib.PropertyKind.Init or Lib.PropertyKind.Shorthand => AstPropertyKind.Data,
                Lib.PropertyKind.Get => AstPropertyKind.Get,
                Lib.PropertyKind.Set => AstPropertyKind.Set,
                _ => AstPropertyKind.Method,
            };

            // A value is an expression of its own, a shorthand's is its name, and a method's or an accessor's is its function,
            // which the join keeps by the function's own node (commit 6a).
            Value = definition.PropertyKind switch
            {
                Lib.PropertyKind.Init => compiler.PartnerOf(definition.Value),
                Lib.PropertyKind.Shorthand => null,
                _ => compiler.PartnerOf(((Lib.FunctionExpression)definition.Value).Function),
            };

            IsProtoSetter = definition.PropertyKind == Lib.PropertyKind.Init
                && definition.Key is Lib.IdentifierName { Name: "__proto__" } or Lib.StringLiteral { Value: "__proto__" };

            switch (definition.Key)
            {
                case Lib.ComputedPropertyName computed:
                    Computed = true;
                    KeyKind = EntryKeyKind.Computed;
                    KeyNode = compiler.PartnerOf(computed.Expression);
                    KeyIsUInt = IsUIntNumber(WithoutParentheses(computed.Expression), out UInt);
                    break;
                case Lib.IdentifierName name:
                    // The bridged entry's name is the source's own text where the name is one of the seven contextual
                    // keywords the old scanner marked, written without an escape, and the name's own string otherwise; the
                    // key is the same, and the constant the tree holds for it is the bridged tree's.
                    KeyKind = EntryKeyKind.Name;
                    Name = !name.IsEscaped && IsMarkedContextualKeyword(name.Name) ? compiler.Written(name) : name.Name;
                    if (definition.PropertyKind == Lib.PropertyKind.Shorthand)
                        Shorthand = new NameUse(name.Span.Offset, Name);
                    break;
                case Lib.StringLiteral @string:
                    KeyKind = EntryKeyKind.String;
                    Text = @string.Value;
                    break;
                case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.BigInt) != 0:
                    KeyKind = EntryKeyKind.BigInt;
                    Text = compiler.Written(number).Value;
                    break;
                case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.DecimalSuffix) == 0:
                    KeyKind = EntryKeyKind.Number;
                    Number = number.Value;
                    SharedNumber = number;
                    KeyIsUInt = IsUIntNumber(number, out UInt);
                    break;
                default:
                    KeyKind = EntryKeyKind.Other;
                    break;
            }
        }
    }

    private static bool IsMarkedContextualKeyword(string name)
        => name is "get" or "set" or "of" or "constructor" or "from" or "as" or "accessor";

    // Whether a key is a number that is an array index, 0 to 2**32-2, as IsUIntLiteral answers for the bridged tree.
    private static bool IsUIntNumber(Lib.Expression node, out uint value)
    {
        value = 0;
        if (node is not Lib.NumericLiteral number
            || (number.Flags & (Lib.NumericLiteralFlags.BigInt | Lib.NumericLiteralFlags.DecimalSuffix)) != 0)
        {
            return false;
        }

        var n = number.Value;
        if (n == 0)
            return true;

        if (n > 0 && n < uint.MaxValue && n % 1 == 0)
        {
            value = (uint)n;
            return true;
        }

        return false;
    }

    // The name a method's or an accessor's key gives its function, `get` or `set` before it where that is given; null for a key
    // in brackets, whose value names it at run time (as GetPropertyFunctionName answers for a class's element).
    private static string EntryFunctionName(in EntryUse entry, string prefix)
    {
        var name = entry.KeyKind switch
        {
            EntryKeyKind.Name => entry.Name.Value,
            EntryKeyKind.String => entry.Text,
            EntryKeyKind.Number => NumberText.ToString(entry.Number),
            EntryKeyKind.BigInt => BigIntText.ToString(BigIntLiteralValue(entry.Text), 10, null),
            _ => null,
        };

        return name == null ? null : prefix + " " + name;
    }

    // The key of an entry that is not in brackets, as GetLiteralPropertyKey makes a literal's.
    private BExpression EntryKey(in EntryUse entry)
    {
        switch (entry.KeyKind)
        {
            case EntryKeyKind.Name:
                return KeyOfName(entry.Name);
            case EntryKeyKind.String:
                if (NumberParser.TryGetArrayIndex(entry.Text, out var index))
                    return BExpression.Constant(index);

                return KeyOfName(entry.Text);
            case EntryKeyKind.Number:
                // An array index is an integer in [0, 2**32-1); 4294967295 names the ordinary string property (NumberPropertyKey).
                if (entry.KeyIsUInt)
                    return BExpression.Constant(entry.UInt);

                // A name is no expression of the join, so a number's literal is lowered from the library's node itself.
                return entry.SharedNumber != null ? LowerLiteral(entry.SharedNumber) : VisitLiteral((AstLiteral)entry.KeyNode);
            case EntryKeyKind.BigInt:
                return BigIntPropertyKey(entry.Text);
            default:
                throw new NotSupportedException();
        }
    }

    private BExpression LowerObject(Lib.ObjectLiteral @object, AstExpression bridged)
    {
        var literal = (AstObjectLiteral)bridged;
        var entries = new EntryUse[@object.Properties.Count];
        var items = literal.Properties.GetFastEnumerator();
        for (var i = 0; i < entries.Length; i++)
        {
            items.MoveNext(out var item);
            entries[i] = new EntryUse(this, @object.Properties[i], item);
            if (SharedJoin.IsChecking)
                CheckSame(entries[i], new EntryUse(item), @object.Properties[i]);
        }

        return ObjectLiteral(entries, literal);
    }

    // In the join's check mode, every fact the lowering reads of a library entry is compared with the bridged entry's.
    private static void CheckSame(in EntryUse shared, in EntryUse expected, Lib.SyntaxNode node)
    {
        if (shared.IsSpread != expected.IsSpread
            || !ReferenceEquals(shared.Value, expected.Value)
            || shared.Shorthand.HasValue != expected.Shorthand.HasValue
            || shared.Shorthand is { } shorthand && (shorthand.Offset != expected.Shorthand.Value.Offset || !SameName(shorthand.Name, expected.Shorthand.Value.Name))
            || shared.Kind != expected.Kind
            || shared.Computed != expected.Computed
            || shared.IsProtoSetter != expected.IsProtoSetter
            || shared.KeyKind != expected.KeyKind
            || shared.Computed && !ReferenceEquals(shared.KeyNode, expected.KeyNode)
            || !SameName(shared.Name, expected.Name)
            || !string.Equals(shared.Text, expected.Text, StringComparison.Ordinal)
            || !shared.Number.Equals(expected.Number)
            || shared.KeyIsUInt != expected.KeyIsUInt
            || shared.UInt != expected.UInt)
        {
            throw new InvalidOperationException(
                "The object literal's entry at " + node.Span.Offset + " reads differently from the shared tree.");
        }
    }
}
