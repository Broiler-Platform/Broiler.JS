using System;
using System.Collections.Generic;
using Broiler.ECMAScript.Numbers;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.Runtime;
using Lib = Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

// Row SC1 (milestone SJL-15.5, commit 6b; answers 132a, 164a and 183a): a class and its elements in either tree, as CreateClass
// and InitMembers read them. A class or an element the join pairs is read from the library's node, and each expression and
// function in it is entered through its bridged node; one the for-loop pass rebuilt, and one of a compile whose join was
// dropped, is read from the bridged node.
partial class FastCompiler
{
    /// <summary>The name of an object literal's entry or of a class's element, from either tree.</summary>
    private readonly struct PropertyKeyUse
    {
        internal readonly EntryKeyKind Kind;
        internal readonly StringSpan Name;

        /// <summary>A string's value, and a BigInt's text.</summary>
        internal readonly string Text;

        internal readonly double Number;

        /// <summary>The bridged node of a key in brackets, or the bridged literal of a number.</summary>
        internal readonly AstExpression Node;

        /// <summary>The library's literal of a number, where the key is read from the library's tree.</summary>
        internal readonly Lib.NumericLiteral SharedNumber;

        /// <summary>Whether the key is a number that is an array index (<see cref="UInt"/>).</summary>
        internal readonly bool IsUInt;

        internal readonly uint UInt;

        internal bool Computed => Kind == EntryKeyKind.Computed;

        internal PropertyKeyUse(AstExpression key, bool computed, bool isPrivate)
        {
            if (computed)
            {
                Kind = EntryKeyKind.Computed;
                Node = key;
                IsUInt = key.IsUIntLiteral(out UInt);
                return;
            }

            switch (key)
            {
                case AstIdentifier { Type: FastNodeType.Identifier } id:
                    Kind = isPrivate ? EntryKeyKind.Private : EntryKeyKind.Name;
                    Name = id.Name;
                    break;
                case AstLiteral { Type: FastNodeType.Literal, TokenType: TokenTypes.String } @string:
                    Kind = EntryKeyKind.String;
                    Text = @string.StringValue;
                    break;
                case AstLiteral { Type: FastNodeType.Literal, TokenType: TokenTypes.Number } number:
                    Kind = EntryKeyKind.Number;
                    Number = number.NumericValue;
                    Node = number;
                    IsUInt = number.IsUIntLiteral(out UInt);
                    break;
                case AstLiteral { Type: FastNodeType.Literal, TokenType: TokenTypes.BigInt } bigInt:
                    Kind = EntryKeyKind.BigInt;
                    Text = bigInt.StringValue;
                    break;
                default:
                    Kind = EntryKeyKind.Other;
                    break;
            }
        }

        internal PropertyKeyUse(FastCompiler compiler, Lib.SyntaxNode key)
        {
            switch (key)
            {
                case Lib.ComputedPropertyName computed:
                    Kind = EntryKeyKind.Computed;
                    Node = compiler.PartnerOf(computed.Expression);
                    IsUInt = IsUIntNumber(WithoutParentheses(computed.Expression), out UInt);
                    break;
                case Lib.IdentifierName name:
                    // The bridged key's name is the source's own text where the name is one of the seven contextual keywords
                    // the old scanner marked, written without an escape, and the name's own string otherwise; the key is the
                    // same, and the constant the tree holds for it is the bridged tree's.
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

        internal bool Equals(in PropertyKeyUse other)
            => Kind == other.Kind
                && (Kind != EntryKeyKind.Computed || ReferenceEquals(Node, other.Node))
                && SameName(Name, other.Name)
                && string.Equals(Text, other.Text, StringComparison.Ordinal)
                && Number.Equals(other.Number)
                && IsUInt == other.IsUInt
                && UInt == other.UInt;
    }

    /// <summary>One element of a class: a method, an accessor, the constructor, a field or a static block.</summary>
    private readonly struct ElementUse(AstClassProperty bridged, Lib.SyntaxNode shared, AstPropertyKind kind, bool isStatic, bool isAutoAccessor,
        in PropertyKeyUse key, AstExpression value, int start, int end)
    {
        /// <summary>The bridged element, by which the class's scopes hold a field and its key (until commit 10).</summary>
        internal readonly AstClassProperty Bridged = bridged;

        internal readonly Lib.SyntaxNode Shared = shared;

        /// <summary><c>Init</c> for a static block, <c>Data</c> for a field.</summary>
        internal readonly AstPropertyKind Kind = kind;

        internal readonly bool IsStatic = isStatic;

        internal readonly bool IsAutoAccessor = isAutoAccessor;

        internal readonly PropertyKeyUse Key = key;

        /// <summary>The bridged node of a field's initializer, or null; or of a method's or a static block's function.</summary>
        internal readonly AstExpression Value = value;

        /// <summary>The element's extent in the source, its decorators left out.</summary>
        internal readonly int Start = start;

        internal readonly int End = end;

        internal AstFunctionExpression Function => (AstFunctionExpression)Value;

        internal bool Computed => Key.Computed;

        internal bool IsPrivate => Key.Kind == EntryKeyKind.Private;
    }

    private readonly struct ClassUse(AstClassExpression bridged, bool isDeclaration, NameUse? name, AstExpression heritage, Sequence<ElementUse> elements,
        in StringSpan code, int line, int column)
    {
        internal readonly AstClassExpression Bridged = bridged;

        internal readonly bool IsDeclaration = isDeclaration;

        internal readonly NameUse? Name = name;

        /// <summary>The bridged node of the superclass, or null.</summary>
        internal readonly AstExpression Heritage = heritage;

        internal readonly Sequence<ElementUse> Elements = elements;

        /// <summary>The class's source text, its decorators left out, which <c>toString</c> answers.</summary>
        internal readonly StringSpan Code = code;

        internal readonly int Line = line;

        internal readonly int Column = column;
    }

    private ClassUse ClassUseOf(AstClassExpression @class)
    {
        var owner = sharedJoin?.SharedOf(@class);
        var shared = owner is Lib.ClassExpression expression ? expression.Class : owner as Lib.ClassNode;

        // The elements are read from the bridged list: the for-loop pass may rebuild a class and leave most of them, and each
        // the join pairs is read from the library's node.
        var elements = new Sequence<ElementUse>(@class.Members.Count);
        var members = @class.Members.GetFastEnumerator();
        while (members.MoveNext(out var member))
            elements.Add(ElementUseOf(member));

        var position = @class.Start.Start;
        var bridged = new ClassUse(@class, @class.IsDeclaration, @class.Identifier == null ? default(NameUse?) : @class.Identifier, @class.Base, elements, @class.Code,
            position.Line, position.Column);
        if (shared == null)
            return bridged;

        var (start, line, column) = StartOf(shared.Span, shared.Decorators);
        var use = new ClassUse(@class, owner is Lib.ClassNode, shared.Name == null ? default(NameUse?) : BindingNameOf(shared.Name),
            shared.Heritage == null ? null : PartnerOf(shared.Heritage), elements,
            new StringSpan(sourceText, start, shared.Span.Offset + shared.Span.Length - start), line, column);
        if (SharedJoin.IsChecking)
            CheckSame(use, bridged, shared);

        return use;
    }

    private ElementUse ElementUseOf(AstClassProperty element)
    {
        if (sharedJoin?.SharedOf(element) is not { } shared)
            return BridgedElementUseOf(element);

        var use = shared switch
        {
            Lib.MethodDefinition method => new ElementUse(element, method, KindOf(method), method.IsStatic, false, new PropertyKeyUse(this, method.Key),
                PartnerOf(method.Function), StartOf(method.Span, method.Decorators).Offset, EndOf(method.Function)),
            Lib.FieldDefinition field => new ElementUse(element, field, AstPropertyKind.Data, field.IsStatic, field.IsAccessor, new PropertyKeyUse(this, field.Key),
                field.Value == null ? null : PartnerOf(field.Value), StartOf(field.Span, field.Decorators).Offset, EndOf(field.Value ?? field.Key)),
            _ => new ElementUse(element, shared, AstPropertyKind.Init, true, false, default, PartnerOf(shared), shared.Span.Offset, EndOf(shared)),
        };

        if (SharedJoin.IsChecking)
            CheckSame(use, BridgedElementUseOf(element));

        return use;
    }

    private static ElementUse BridgedElementUseOf(AstClassProperty element)
        => new(element, null, element.Kind, element.IsStatic, element.IsAutoAccessor,
            element.Kind == AstPropertyKind.Init ? default : new PropertyKeyUse(element.Key, element.Computed, element.IsPrivate),
            element.Init, element.Start.Span.Offset, element.End.Span.Offset + element.End.Span.Length);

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

    // In the join's check mode: every fact read of a library class or element is the bridged one's.
    private static void CheckSame(in ClassUse shared, in ClassUse bridged, Lib.ClassNode node)
    {
        if (shared.IsDeclaration != bridged.IsDeclaration
            || shared.Name.HasValue != bridged.Name.HasValue
            || (shared.Name is { } name && (name.Offset != bridged.Name.Value.Offset || !SameName(name.Name, bridged.Name.Value.Name)))
            || !ReferenceEquals(shared.Heritage, bridged.Heritage)
            || !SameName(shared.Code, bridged.Code)
            || shared.Line != bridged.Line
            || shared.Column != bridged.Column)
        {
            throw new InvalidOperationException("The class at " + node.Span.Offset + " reads differently from the shared tree.");
        }
    }

    private static void CheckSame(in ElementUse shared, in ElementUse bridged)
    {
        if (shared.Kind != bridged.Kind
            || shared.IsStatic != bridged.IsStatic
            || shared.IsAutoAccessor != bridged.IsAutoAccessor
            || !shared.Key.Equals(bridged.Key)
            || !ReferenceEquals(shared.Value, bridged.Value)
            || shared.Start != bridged.Start
            || shared.End != bridged.End)
        {
            throw new InvalidOperationException("The class element at " + shared.Shared.Span.Offset + " reads differently from the shared tree.");
        }
    }

    // A class declaration's statement, which completes empty and makes no copy-out.
    private BExpression LowerClassDeclaration(Lib.ClassDeclaration statement, AstStatement bridged)
    {
        var @class = PartnerOf(statement.Class);
        if (SharedJoin.IsChecking)
            CheckSameChild(@class, ((AstExpressionStatement)bridged).Expression);

        return StatementExpression(@class, false);
    }
}
