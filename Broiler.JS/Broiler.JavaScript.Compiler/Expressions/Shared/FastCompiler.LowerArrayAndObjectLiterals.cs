using System;
using System.Text;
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
                list.Add(BExpression.ElementInit(JSArrayBuilder._AddRange, [Visit(spread.Argument)]));
                continue;
            }

            list.Add(BExpression.ElementInit(JSArrayBuilder._Add, [Visit(item)]));
        }

        return NewArray(list);
    }

    // The constant array's template: an element in parentheses is the element.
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

    /// <summary>What an object literal's entry or a class's element is named by, where its name is no expression in brackets.</summary>
    private enum EntryKeyKind
    {
        Name,

        /// <summary>A class element's private name, <c>#x</c>.</summary>
        Private,
        String,

        /// <summary>A number, not a BigInt and not a decimal.</summary>
        Number,
        BigInt,

        /// <summary>An expression in brackets.</summary>
        Computed,

        /// <summary>A name the lowering refuses, a decimal.</summary>
        Other,
    }

    /// <summary>An object literal's entry, a property or a spread, as its lowering reads it.</summary>
    private readonly struct EntryUse
    {
        internal readonly bool IsSpread;
        internal readonly AstPropertyKind Kind;

        /// <summary>The spread's argument or the value; null for a shorthand, a method and an accessor.</summary>
        internal readonly Lib.Expression Value;

        /// <summary>A method's or an accessor's function, or null.</summary>
        internal readonly Lib.FunctionNode Function;

        /// <summary>A shorthand's name, which is its value too (commit 6a).</summary>
        internal readonly NameUse? Shorthand;

        /// <summary>Whether the entry is <c>__proto__: value</c>, which sets the prototype (B.3.1).</summary>
        internal readonly bool IsProtoSetter;

        internal readonly PropertyKeyUse Key;

        internal bool Computed => Key.Computed;

        internal EntryUse(FastCompiler compiler, Lib.SyntaxNode entry)
        {
            if (entry is Lib.SpreadElement spread)
            {
                IsSpread = true;
                Value = spread.Argument;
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

            if (definition.PropertyKind == Lib.PropertyKind.Init)
                Value = definition.Value;
            else if (definition.PropertyKind != Lib.PropertyKind.Shorthand)
                Function = ((Lib.FunctionExpression)definition.Value).Function;

            IsProtoSetter = definition.PropertyKind == Lib.PropertyKind.Init
                && definition.Key is Lib.IdentifierName { Name: "__proto__" } or Lib.StringLiteral { Value: "__proto__" };

            Key = new PropertyKeyUse(compiler, definition.Key);
            if (definition.PropertyKind == Lib.PropertyKind.Shorthand)
                Shorthand = new NameUse(definition.Key.Span.Offset, Key.Name);
        }
    }

    private static bool IsMarkedContextualKeyword(string name)
        => name is "get" or "set" or "of" or "constructor" or "from" or "as" or "accessor";

    // Whether a key is a number that is an array index, 0 to 2**32-2.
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

    // The key of an entry or a class's element that is not in brackets.
    private BExpression PropertyKey(in PropertyKeyUse key)
    {
        switch (key.Kind)
        {
            case EntryKeyKind.Name:
                return KeyOfName(key.Name);
            case EntryKeyKind.Private:
                return KeyOfPrivateName(key.Name);
            case EntryKeyKind.String:
                if (NumberParser.TryGetArrayIndex(key.Text, out var index))
                    return BExpression.Constant(index);

                return KeyOfName(key.Text);
            case EntryKeyKind.Number:
                // An array index is an integer in [0, 2**32-1); 4294967295 names the ordinary string property (NumberPropertyKey).
                if (key.IsUInt)
                    return BExpression.Constant(key.UInt);

                return LowerLiteral(key.SharedNumber);
            case EntryKeyKind.BigInt:
                return BigIntPropertyKey(key.Text);
            default:
                throw new NotSupportedException();
        }
    }

    private BExpression LowerObject(Lib.ObjectLiteral @object)
    {
        var entries = new EntryUse[@object.Properties.Count];
        for (var i = 0; i < entries.Length; i++)
            entries[i] = new EntryUse(this, @object.Properties[i]);

        return ObjectLiteral(entries, SuperScan.Finds(@object));
    }
}
