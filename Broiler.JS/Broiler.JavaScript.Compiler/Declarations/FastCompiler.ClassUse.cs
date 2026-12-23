using System;
using System.Collections.Generic;
using Broiler.ECMAScript.Numbers;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 6b; answers 132a, 164a and 183a): a class and its elements as CreateClass and InitMembers
// read them.
partial class FastCompiler
{
    /// <summary>The name of an object literal's entry or of a class's element, as its lowering reads it.</summary>
    private readonly struct PropertyKeyUse
    {
        internal readonly EntryKeyKind Kind;
        internal readonly StringSpan Name;

        /// <summary>A string's value, and a BigInt's text.</summary>
        internal readonly string Text;

        internal readonly double Number;

        /// <summary>A key in brackets; null for any other.</summary>
        internal readonly Lib.Expression Node;

        /// <summary>The literal of a number.</summary>
        internal readonly Lib.NumericLiteral SharedNumber;

        /// <summary>Whether the key is a number that is an array index (<see cref="UInt"/>).</summary>
        internal readonly bool IsUInt;

        internal readonly uint UInt;

        internal bool Computed => Kind == EntryKeyKind.Computed;

        internal PropertyKeyUse(FastCompiler compiler, Lib.SyntaxNode key)
        {
            switch (key)
            {
                case Lib.ComputedPropertyName computed:
                    Kind = EntryKeyKind.Computed;
                    Node = WithoutParentheses(computed.Expression);
                    IsUInt = IsUIntNumber(Node, out UInt);
                    break;
                case Lib.IdentifierName name:
                    // One of the seven contextual keywords, written without an escape, is a span of the source's own text, and any
                    // other name a string of its own. The key is the same; the constant the tree holds for it is not.
                    Kind = EntryKeyKind.Name;
                    Name = !name.IsEscaped && IsMarkedContextualKeyword(name.Name) ? compiler.Written(name) : name.Name;
                    break;
                case Lib.PrivateIdentifier @private:
                    Kind = EntryKeyKind.Private;
                    Name = @private.Name;
                    break;
                case Lib.StringLiteral @string:
                    Kind = EntryKeyKind.String;
                    Text = @string.Value;
                    break;
                case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.BigInt) != 0:
                    Kind = EntryKeyKind.BigInt;
                    Text = compiler.Written(number).Value;
                    break;
                case Lib.NumericLiteral number when (number.Flags & Lib.NumericLiteralFlags.DecimalSuffix) == 0:
                    Kind = EntryKeyKind.Number;
                    Number = number.Value;
                    SharedNumber = number;
                    IsUInt = IsUIntNumber(number, out UInt);
                    break;
                default:
                    Kind = EntryKeyKind.Other;
                    break;
            }
        }

        // The name the key gives a function, a private name with its `#`, with `get` or `set` before it where that is given; null
        // for a key in brackets, whose value names it at run time.
        internal string FunctionName(string prefix = null)
        {
            var name = Kind switch
            {
                EntryKeyKind.Name or EntryKeyKind.Private => Name.Value,
                EntryKeyKind.String => Text,
                EntryKeyKind.Number => NumberText.ToString(Number),
                EntryKeyKind.BigInt => BigIntText.ToString(BigIntLiteralValue(Text), 10, null),
                _ => null,
            };

            return name == null || prefix == null ? name : prefix + " " + name;
        }
    }

    /// <summary>One element of a class: a method, an accessor, the constructor, a field or a static block.</summary>
    private readonly struct ElementUse(AstClassProperty scopeElement, Lib.SyntaxNode node, AstPropertyKind kind, bool isStatic, bool isAutoAccessor,
        in PropertyKeyUse key, Lib.Expression value, Lib.SyntaxNode function, int start, int end)
    {
        /// <summary>The bridged element, by which the class's scopes hold a field and its key (until commit 10c); null for a static block.</summary>
        internal readonly AstClassProperty ScopeElement = scopeElement;

        internal readonly Lib.SyntaxNode Node = node;

        /// <summary><c>Init</c> for a static block, <c>Data</c> for a field.</summary>
        internal readonly AstPropertyKind Kind = kind;

        internal readonly bool IsStatic = isStatic;

        internal readonly bool IsAutoAccessor = isAutoAccessor;

        internal readonly PropertyKeyUse Key = key;

        /// <summary>A field's initializer, or null.</summary>
        internal readonly Lib.Expression Value = value;

        /// <summary>A method's function, or the static block; null for a field.</summary>
        internal readonly Lib.SyntaxNode Function = function;

        /// <summary>The element's extent in the source, its decorators left out.</summary>
        internal readonly int Start = start;

        internal readonly int End = end;

        internal bool Computed => Key.Computed;

        internal bool IsPrivate => Key.Kind == EntryKeyKind.Private;
    }

    private readonly struct ClassUse(bool isDeclaration, NameUse? name, Lib.Expression heritage, Sequence<ElementUse> elements,
        in StringSpan code, int line, int column)
    {
        internal readonly bool IsDeclaration = isDeclaration;

        internal readonly NameUse? Name = name;

        /// <summary>The superclass, or null.</summary>
        internal readonly Lib.Expression Heritage = heritage;

        internal readonly Sequence<ElementUse> Elements = elements;

        /// <summary>The class's source text, its decorators left out, which <c>toString</c> answers.</summary>
        internal readonly StringSpan Code = code;

        internal readonly int Line = line;

        internal readonly int Column = column;
    }

    private ClassUse ClassUseOf(Lib.ClassNode @class, bool isDeclaration)
    {
        var elements = new Sequence<ElementUse>(@class.Elements.Count);
        foreach (var element in @class.Elements)
            elements.Add(ElementUseOf(element));

        var (start, line, column) = StartOf(@class.Span, @class.Decorators);
        return new ClassUse(isDeclaration, @class.Name == null ? null : BindingNameOf(@class.Name), @class.Heritage, elements,
            new StringSpan(sourceText, start, EndOf(@class) - start), line, column);
    }

    private ElementUse ElementUseOf(Lib.SyntaxNode element)
    {
        var scopeElement = sharedJoin.BridgedOf(element) as AstClassProperty;
        return element switch
        {
            Lib.MethodDefinition method => new ElementUse(scopeElement, method, KindOf(method), method.IsStatic, false, new PropertyKeyUse(this, method.Key),
                null, method.Function, StartOf(method.Span, method.Decorators).Offset, EndOf(method.Function)),
            Lib.FieldDefinition field => new ElementUse(scopeElement, field, AstPropertyKind.Data, field.IsStatic, field.IsAccessor, new PropertyKeyUse(this, field.Key),
                field.Value, null, StartOf(field.Span, field.Decorators).Offset, EndOf(field.Value ?? field.Key)),
            Lib.StaticBlock block => new ElementUse(scopeElement, block, AstPropertyKind.Init, true, false, default, null, block, block.Span.Offset, EndOf(block)),
            _ => throw NotLowered(element, "Not an element of a class"),
        };
    }

    // A method's kind. The library names no constructor: it is the method that is not static whose name, a name or a string and
    // not in brackets, is `constructor`.
    private static AstPropertyKind KindOf(Lib.MethodDefinition method) => method.MethodKind switch
    {
        Lib.MethodKind.Get => AstPropertyKind.Get,
        Lib.MethodKind.Set => AstPropertyKind.Set,
        _ => !method.IsStatic && method.Key is Lib.IdentifierName { Name: "constructor" } or Lib.StringLiteral { Value: "constructor" }
            ? AstPropertyKind.Constructor
            : AstPropertyKind.Method,
    };

    private static int EndOf(Lib.SyntaxNode node) => node.Span.Offset + node.Span.Length;

    // Where a class or an element begins: at its first token after its last decorator, which no node of the library's tree
    // starts at. The lines are counted as the library counts them (ECMA-262 clause 12.3, CR LF as one).
    private (int Offset, int Line, int Column) StartOf(in Lib.SourceSpan span, IReadOnlyList<Lib.Decorator> decorators)
    {
        if (decorators.Count == 0)
            return (span.Offset, span.Line, span.Column);

        var last = decorators[^1];
        var offset = SkipTrivia(EndOf(last));
        var (line, column) = (last.Span.Line, last.Span.Column);
        for (var i = last.Span.Offset; i < offset; i++)
        {
            if (IsLineTerminator(sourceText[i]) && !(sourceText[i] == '\r' && i + 1 < sourceText.Length && sourceText[i + 1] == '\n'))
                (line, column) = (line + 1, 1);
            else
                column++;
        }

        return (offset, line, column);
    }

    // The offset of the first token at or after `offset`, which is not at a line's start: past white space and comments,
    // Annex B's HTML-like ones among them.
    private int SkipTrivia(int offset)
    {
        var i = offset;
        var lineStart = false;
        while (i < sourceText.Length)
        {
            var c = sourceText[i];
            if (IsLineTerminator(c))
            {
                lineStart = true;
                i++;
            }
            else if (NumberParsing.IsStrWhiteSpaceChar(c))
            {
                i++;
            }
            else if (StartsAt("/*", i))
            {
                var close = sourceText.IndexOf("*/", i + 2, StringComparison.Ordinal) + 2;
                lineStart |= sourceText.AsSpan(i, close - i).IndexOfAny("\n\r\u2028\u2029") >= 0;
                i = close;
            }
            else if (StartsAt("//", i) || StartsAt("<!--", i) || (lineStart && StartsAt("-->", i)))
            {
                while (i < sourceText.Length && !IsLineTerminator(sourceText[i]))
                    i++;
            }
            else
            {
                break;
            }
        }

        return i;
    }

    private bool StartsAt(string text, int offset) => string.CompareOrdinal(sourceText, offset, text, 0, text.Length) == 0;

    private static bool IsLineTerminator(char c) => c is '\n' or '\r' or '\u2028' or '\u2029';

    // A class declaration's statement, which completes empty and makes no copy-out.
    private BExpression LowerClassDeclaration(Lib.ClassDeclaration statement) => CreateClass(statement.Class, isDeclaration: true);
}
