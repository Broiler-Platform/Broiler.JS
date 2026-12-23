#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Runtime.Unicode;

namespace Broiler.JavaScript.Parser.SharedSyntax;

/// <summary>
/// This engine's <see cref="FastToken"/> at an offset of a source the shared library parsed, and the line and column of an
/// offset: what a refusal is thrown at (<see cref="SyntaxThread.Refusal"/>).
/// </summary>
/// <remarks>
/// <b>Positions</b> are those of <c>FastScanner</c>: offsets in the source string the parse's text is a span of,
/// lines and columns from 1 at the start of that span, every ECMAScript line terminator a new line and CR LF one.
/// </remarks>
internal class SourceTokens
{
    protected readonly string source;
    protected readonly int baseOffset;
    private readonly int length;
    private readonly List<int> lineStarts = new() { 0 };
    protected FastToken? eof;

    internal SourceTokens(in StringSpan code)
    {
        source = code.Source ?? string.Empty;
        baseOffset = code.Offset;
        length = code.Length;
        for (var i = 0; i < length; i++)
        {
            var c = source[baseOffset + i];
            if (c == '\r')
            {
                if (i + 1 < length && source[baseOffset + i + 1] == '\n')
                    i++;
                lineStarts.Add(i + 1);
            }
            else if (c is '\n' or '\u2028' or '\u2029')
            {
                lineStarts.Add(i + 1);
            }
        }
    }

    /// <summary>The source string every token's span is a part of.</summary>
    internal string Source => source;

    /// <summary>The offset in <see cref="Source"/> of the parse's first code unit.</summary>
    internal int BaseOffset => baseOffset;

    /// <summary>The offset in <see cref="Source"/> just past the parse's last code unit.</summary>
    internal int EndOffset => baseOffset + length;

    /// <summary>The location of <paramref name="offset"/>, an offset in <see cref="Source"/>.</summary>
    internal SpanLocation Location(int offset)
    {
        var relative = Math.Clamp(offset - baseOffset, 0, length);
        var index = lineStarts.BinarySearch(relative);
        if (index < 0)
            index = ~index - 1;
        return new SpanLocation(index + 1, relative - lineStarts[index] + 1);
    }

    /// <summary>The end-of-file token, at the end of the parse's text.</summary>
    internal FastToken Eof
    {
        get
        {
            if (eof != null)
                return eof;
            var location = Location(EndOffset);
            eof = new FastToken(TokenTypes.EOF, source, null, null, EndOffset, 0, location, location);
            return eof;
        }
    }

    /// <summary>A token of <paramref name="type"/> over <c>[start, start + count)</c>.</summary>
    internal FastToken Make(TokenTypes type, int start, int count, string? cooked = null, string? flags = null, double number = 0,
        bool isKeyword = false, FastKeywords keyword = FastKeywords.none, FastKeywords contextualKeyword = FastKeywords.none,
        bool isEscapedReservedWord = false, bool cookedInvalid = false)
    {
        var token = new FastToken(type, source, cooked, flags, start, count, Location(start), Location(start + count), number,
            isKeyword, keyword, contextualKeyword, isEscapedReservedWord, cookedInvalid);
        Register(token, start, count);
        return token;
    }

    /// <summary>
    /// An identifier name's token: its keyword facts as the old scanner gave them, the cooked
    /// name where it is written with an escape.
    /// </summary>
    internal FastToken Name(int start, int count, string name, bool escaped)
    {
        var (type, isKeyword, keyword, contextual, escapedReserved) = NameFacts(name, escaped);
        return Make(type, start, count, escaped ? name : null, isKeyword: isKeyword, keyword: keyword,
            contextualKeyword: contextual, isEscapedReservedWord: escapedReserved);
    }

    // The lexeme at a node's start: a name (with escapes), a punctuator, or, rarely, a literal's extent.
    protected FastToken LexemeAt(int start)
    {
        var c = source[start];
        if (IsNameStart(start) || c == '\\')
        {
            var end = ScanName(start);
            var raw = source.Substring(start, end - start);
            var escaped = raw.IndexOf('\\') >= 0;
            return Name(start, end - start, escaped ? Unescape(raw) : raw, escaped);
        }

        if (c is '"' or '\'')
            return Make(TokenTypes.String, start, ScanQuoted(start) - start);

        if (char.IsAsciiDigit(c) || (c == '.' && start + 1 < EndOffset && char.IsAsciiDigit(source[start + 1])))
            return Make(TokenTypes.Number, start, ScanNumber(start) - start);

        for (var count = Math.Min(4, EndOffset - start); count > 0; count--)
        {
            var type = Punctuator(source.AsSpan(start, count));
            if (type != TokenTypes.None)
                return Make(type, start, count);
        }

        return Make(TokenTypes.None, start, 1);
    }

    /// <summary>The offset of the first code unit at or after <paramref name="offset"/> that is not white space, a line terminator or a comment.</summary>
    internal int SkipTrivia(int offset)
    {
        var i = offset;
        var end = EndOffset;
        var lineStart = i == baseOffset;
        while (i < end)
        {
            var c = source[i];
            if (c is '\n' or '\r' or '\u2028' or '\u2029')
            {
                lineStart = true;
                i++;
                continue;
            }

            if (JSUnicode.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            // Annex B's HTML-like comments, which the library admits in a script: `<!--` anywhere and `-->` at the start
            // of a line, each to the end of its line (a module refuses both, so its tree never has one).
            if ((c == '<' && string.CompareOrdinal(source, i, "<!--", 0, 4) == 0 && i + 4 <= end)
                || (lineStart && c == '-' && string.CompareOrdinal(source, i, "-->", 0, 3) == 0 && i + 3 <= end))
            {
                while (i < end && source[i] is not ('\n' or '\r' or '\u2028' or '\u2029'))
                    i++;
                continue;
            }

            if (c == '/' && i + 1 < end && source[i + 1] == '/')
            {
                i += 2;
                while (i < end && source[i] is not ('\n' or '\r' or '\u2028' or '\u2029'))
                    i++;
                continue;
            }

            if (c == '/' && i + 1 < end && source[i + 1] == '*')
            {
                var close = source.IndexOf("*/", i + 2, end - i - 2, StringComparison.Ordinal);
                var stop = close < 0 ? end : close + 2;
                if (source.AsSpan(i, stop - i).IndexOfAny("\n\r\u2028\u2029") >= 0)
                    lineStart = true;
                i = stop;
                continue;
            }

            break;
        }

        return i;
    }

    private int ScanName(int start)
    {
        var i = start;
        while (i < EndOffset)
        {
            var c = source[i];
            if (c == '\\')
            {
                i++;
                if (i < EndOffset && source[i] == 'u')
                {
                    i++;
                    if (i < EndOffset && source[i] == '{')
                    {
                        while (i < EndOffset && source[i] != '}')
                            i++;
                        i++;
                    }
                    else
                    {
                        i += 4;
                    }
                }

                continue;
            }

            var width = NamePartAt(i);
            if (width == 0)
                break;
            i += width;
        }

        return Math.Min(i, EndOffset);
    }

    private int ScanQuoted(int start)
    {
        var quote = source[start];
        var i = start + 1;
        while (i < EndOffset && source[i] != quote)
            i += source[i] == '\\' ? 2 : 1;
        return Math.Min(i + 1, EndOffset);
    }

    private int ScanNumber(int start)
    {
        var i = start;
        while (i < EndOffset && (char.IsAsciiLetterOrDigit(source[i]) || source[i] is '.' or '_'))
            i++;
        return i;
    }

    // The engine's own identifier classes (ID_Start and ID_Continue with `$`, `_`, ZWNJ and ZWJ, as FastScanner reads
    // them), over the code point at an offset or ending at one: its width in code units, or 0 where it is no part of a
    // name.
    private bool IsNameStart(int offset)
    {
        var codePoint = CodePointAt(offset, out _);
        return codePoint >= 0 && JSUnicode.IsIdentifierStart(codePoint);
    }

    protected int NamePartAt(int offset)
    {
        var codePoint = CodePointAt(offset, out var width);
        return codePoint >= 0 && JSUnicode.IsIdentifierPart(codePoint) ? width : 0;
    }

    private int CodePointAt(int offset, out int width)
    {
        width = 0;
        if (offset >= EndOffset)
            return -1;
        var c = source[offset];
        if (char.IsHighSurrogate(c) && offset + 1 < EndOffset && char.IsLowSurrogate(source[offset + 1]))
        {
            width = 2;
            return char.ConvertToUtf32(c, source[offset + 1]);
        }

        width = 1;
        return char.IsSurrogate(c) ? -1 : c;
    }

    // A name with \u escapes, decoded; the shared tree gives every name it holds, so this serves only a boundary
    // token that is a keyword written with an escape.
    private static string Unescape(string raw)
    {
        var builder = new System.Text.StringBuilder(raw.Length);
        for (var i = 0; i < raw.Length; i++)
        {
            if (raw[i] == '\\' && i + 1 < raw.Length && raw[i + 1] == 'u')
            {
                int value;
                if (i + 2 < raw.Length && raw[i + 2] == '{')
                {
                    var close = raw.IndexOf('}', i + 3);
                    if (close < 0 || !int.TryParse(raw.AsSpan(i + 3, close - i - 3), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value))
                        return raw;
                    i = close;
                }
                else
                {
                    if (i + 6 > raw.Length || !int.TryParse(raw.AsSpan(i + 2, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value))
                        return raw;
                    i += 5;
                }

                if (value <= 0xFFFF)
                    builder.Append((char)value);
                else if (value <= 0x10FFFF)
                    builder.Append(char.ConvertFromUtf32(value));
                else
                    return raw;
                continue;
            }

            builder.Append(raw[i]);
        }

        return builder.ToString();
    }

    /// <summary>The facts the old scanner gave a name's token (until window W2 of milestone SJL-14, which deletes it).</summary>
    internal static (TokenTypes Type, bool IsKeyword, FastKeywords Keyword, FastKeywords Contextual, bool EscapedReserved) NameFacts(string name, bool escaped)
    {
        var known = Enum.TryParse<FastKeywords>(name, ignoreCase: false, out var keyword)
            && keyword != FastKeywords.none
            && name.Length > 0
            && char.IsAsciiLetterLower(name[0]);
        if (escaped)
        {
            var escapedReserved = known && keyword is not (FastKeywords.get or FastKeywords.set or FastKeywords.of
                or FastKeywords.constructor or FastKeywords.from or FastKeywords.@as or FastKeywords.@accessor
                or FastKeywords.async or FastKeywords.let or FastKeywords.yield or FastKeywords.@static or FastKeywords.await
                or FastKeywords.implements or FastKeywords.@interface or FastKeywords.package or FastKeywords.@private
                or FastKeywords.@public or FastKeywords.@protected or FastKeywords.@using);
            return (TokenTypes.Identifier, false, FastKeywords.none, FastKeywords.none, escapedReserved);
        }

        if (!known)
            return (TokenTypes.Identifier, false, FastKeywords.none, FastKeywords.none, false);

        return keyword switch
        {
            FastKeywords.instanceof => (TokenTypes.InstanceOf, false, FastKeywords.none, FastKeywords.none, false),
            FastKeywords.@in => (TokenTypes.In, false, FastKeywords.none, FastKeywords.none, false),
            FastKeywords.@null => (TokenTypes.Null, false, FastKeywords.none, FastKeywords.none, false),
            FastKeywords.@true => (TokenTypes.True, false, FastKeywords.none, FastKeywords.none, false),
            FastKeywords.@false => (TokenTypes.False, false, FastKeywords.none, FastKeywords.none, false),
            FastKeywords.get or FastKeywords.set or FastKeywords.of or FastKeywords.constructor or FastKeywords.from
                or FastKeywords.@as or FastKeywords.accessor => (TokenTypes.Identifier, false, FastKeywords.none, keyword, false),
            _ => (TokenTypes.Identifier, true, keyword, FastKeywords.none, false),
        };
    }

    // FastScanner's punctuators, by their text; None for any other text.
    internal static TokenTypes Punctuator(ReadOnlySpan<char> text) => text switch
    {
        ">>>=" => TokenTypes.AssignUnsignedRightShift,
        "..." => TokenTypes.TripleDots,
        "===" => TokenTypes.StrictlyEqual,
        "!==" => TokenTypes.StrictlyNotEqual,
        "**=" => TokenTypes.AssignPower,
        "<<=" => TokenTypes.AssignLeftShift,
        ">>=" => TokenTypes.AssignRightShift,
        ">>>" => TokenTypes.UnsignedRightShift,
        "&&=" => TokenTypes.AssignBooleanAnd,
        "||=" => TokenTypes.AssignBooleanOr,
        "??=" => TokenTypes.AssignCoalesce,
        "=>" => TokenTypes.Lambda,
        "==" => TokenTypes.Equal,
        "!=" => TokenTypes.NotEqual,
        "<=" => TokenTypes.LessOrEqual,
        ">=" => TokenTypes.GreaterOrEqual,
        "&&" => TokenTypes.BooleanAnd,
        "||" => TokenTypes.BooleanOr,
        "??" => TokenTypes.Coalesce,
        "?." => TokenTypes.QuestionDot,
        "++" => TokenTypes.Increment,
        "--" => TokenTypes.Decrement,
        "+=" => TokenTypes.AssignAdd,
        "-=" => TokenTypes.AssignSubtract,
        "*=" => TokenTypes.AssignMultiply,
        "/=" => TokenTypes.AssignDivide,
        "%=" => TokenTypes.AssignMod,
        "&=" => TokenTypes.AssignBitwideAnd,
        "|=" => TokenTypes.AssignBitwideOr,
        "^=" => TokenTypes.AssignXor,
        "**" => TokenTypes.Power,
        "<<" => TokenTypes.LeftShift,
        ">>" => TokenTypes.RightShift,
        "(" => TokenTypes.BracketStart,
        ")" => TokenTypes.BracketEnd,
        "[" => TokenTypes.SquareBracketStart,
        "]" => TokenTypes.SquareBracketEnd,
        "{" => TokenTypes.CurlyBracketStart,
        "}" => TokenTypes.CurlyBracketEnd,
        ";" => TokenTypes.SemiColon,
        "," => TokenTypes.Comma,
        "." => TokenTypes.Dot,
        "?" => TokenTypes.QuestionMark,
        ":" => TokenTypes.Colon,
        "#" => TokenTypes.Hash,
        "@" => TokenTypes.At,
        "!" => TokenTypes.Negate,
        "~" => TokenTypes.BitwiseNot,
        "+" => TokenTypes.Plus,
        "-" => TokenTypes.Minus,
        "*" => TokenTypes.Multiply,
        "/" => TokenTypes.Divide,
        "%" => TokenTypes.Mod,
        "<" => TokenTypes.Less,
        ">" => TokenTypes.Greater,
        "=" => TokenTypes.Assign,
        "&" => TokenTypes.BitwiseAnd,
        "^" => TokenTypes.Xor,
        "|" => TokenTypes.BitwiseOr,
        _ => TokenTypes.None,
    };

    /// <summary>The token the source text has at <paramref name="start"/>.</summary>
    internal virtual FastToken At(int start) => start >= EndOffset ? Eof : LexemeAt(start);

    /// <summary>Told of every token made, which a chain of them keeps.</summary>
    protected virtual void Register(FastToken token, int start, int count)
    {
    }
}
