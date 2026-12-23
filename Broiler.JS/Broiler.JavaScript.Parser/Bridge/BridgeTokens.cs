#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Parser.SharedSyntax;
using Broiler.JavaScript.Runtime.Unicode;

namespace Broiler.JavaScript.Parser.Bridge;

/// <summary>
/// The bridge's token chain (milestone SJL-14.2, decision D44): the <see cref="FastToken"/>s the old tree's nodes
/// name as their first and last tokens, made from the shared tree's spans over the parse's source, each with its
/// source, offset, length and start and end locations, and linked into one chain in source order.
/// </summary>
/// <remarks>
/// <para>
/// <b>Where the facts come from.</b> A literal's or a name's token takes its facts from the shared tree's node (its
/// cooked value, number, flags, regular-expression body and flags, template value). A node's first and last tokens
/// take their extent from the node's span: the token that begins where the span begins, and the one that ends where
/// it ends. Decision D44 names the shared token stream as their source; the library keeps that stream internal at
/// SJL-13.2f (<c>ParseResult.Tokens</c>, "fixed when the first consumer reads it", its design's section 9.3), so the
/// bridge reads a boundary token's extent from the source text at the span's edge instead, which needs no scanning
/// of anything the library has not already accepted. When the library publishes its stream, this class reads it in
/// place of <see cref="LexemeAt"/> and <see cref="LexemeEndingAt"/>; nothing else changes.
/// </para>
/// <para>
/// <b>The chain is sparse</b>: it links the tokens the tree names, the parentheses of each parenthesised
/// expression among them, and not every token of the source. Its one reader, <c>SyntaxValidation</c>'s
/// parenthesis check (<c>Start.Previous</c> and <c>End.Next</c>), sees a parenthesis exactly where one encloses
/// the node, as it does on the old parser's chain.
/// </para>
/// <para>
/// <b>Positions</b> are those of <c>FastScanner</c>: offsets in the source string the parse's text is a span of,
/// lines and columns from 1 at the start of that span, every ECMAScript line terminator a new line and CR LF one.
/// </para>
/// </remarks>
internal sealed class BridgeTokens : SourceTokens
{
    private readonly Dictionary<int, FastToken> byStart = new();
    private readonly Dictionary<int, FastToken> byEnd = new();
    private readonly List<FastToken> all = new();

    internal BridgeTokens(in StringSpan code) : base(in code)
    {
    }

    protected override void Register(FastToken token, int start, int count)
    {
        all.Add(token);
        byStart.TryAdd(start, token);
        byEnd[start + count] = token;
    }

    /// <summary><c>FastToken.AsString</c>: the same span as a string token, outside the chain, as the old parser made it.</summary>
    internal static FastToken AsString(FastToken token) => token.AsString();

    /// <summary>The token the source text has at <paramref name="start"/>, made once and shared.</summary>
    internal override FastToken At(int start)
    {
        if (start >= EndOffset)
            return Eof;
        if (byStart.TryGetValue(start, out var known))
            return known;
        return LexemeAt(start);
    }

    /// <summary>The token the source text has ending at <paramref name="end"/>, made once and shared.</summary>
    internal FastToken EndingAt(int end)
    {
        if (byEnd.TryGetValue(end, out var known))
            return known;
        return LexemeEndingAt(end);
    }

    /// <summary>The first token at or after <paramref name="offset"/>, past white space and comments, or end of file.</summary>
    internal FastToken After(int offset) => At(SkipTrivia(offset));

    /// <summary>
    /// The program's first token, at the parse's first code unit: the source's first token where nothing comes before
    /// it, and otherwise a token over the white space and comments before it, outside the chain, as the old scanner
    /// began a source with a leading comment at that comment.
    /// </summary>
    internal FastToken Leading()
    {
        var first = SkipTrivia(baseOffset);
        if (first == baseOffset)
            return At(baseOffset);
        return new FastToken(TokenTypes.LineTerminator, source, null, null, baseOffset, first - baseOffset, Location(baseOffset), Location(first));
    }

    /// <summary>Links every token made into one chain in source order.</summary>
    internal void Link()
    {
        all.Sort(static (a, b) => a.Span.Offset != b.Span.Offset ? a.Span.Offset.CompareTo(b.Span.Offset) : a.Span.Length.CompareTo(b.Span.Length));
        FastToken? previous = null;
        foreach (var token in all)
        {
            if (previous != null && ReferenceEquals(previous, token))
                continue;
            token.Previous = previous;
            if (previous != null)
                previous.Next = token;
            previous = token;
        }

        if (previous != null && eof != null)
        {
            previous.Next = eof;
            eof.Previous = previous;
        }
    }

    // The lexeme that ends where a node ends: a closing punctuator, a name, `++`/`--`, or another punctuator.
    private FastToken LexemeEndingAt(int end)
    {
        if (end <= baseOffset)
            return At(baseOffset);
        if (NamePartEndingAt(end) > 0)
        {
            var start = end - NamePartEndingAt(end);
            while (start > baseOffset && NamePartEndingAt(start) > 0)
                start -= NamePartEndingAt(start);
            if (start > baseOffset && source[start - 1] == '\\')
                start--;
            if (char.IsAsciiDigit(source[start]) || (start > baseOffset && source[start - 1] == '.' && char.IsAsciiDigit(source[start])))
                return At(start);
            return At(start);
        }

        for (var count = Math.Min(4, end - baseOffset); count > 0; count--)
        {
            var start = end - count;
            var type = Punctuator(source.AsSpan(start, count));
            if (type == TokenTypes.None)
                continue;
            if (byStart.TryGetValue(start, out var known) && known.Span.Length == count)
                return known;
            return Make(type, start, count);
        }

        return Make(TokenTypes.None, end - 1, 1);
    }

    private int NamePartEndingAt(int end)
    {
        if (end <= baseOffset)
            return 0;
        var low = source[end - 1];
        var start = char.IsLowSurrogate(low) && end - 2 >= baseOffset && char.IsHighSurrogate(source[end - 2]) ? end - 2 : end - 1;
        return NamePartAt(start) > 0 && start + NamePartAt(start) == end ? end - start : 0;
    }

    /// <summary>
    /// The old scanner's token stream over an accepted source, made from the library's (window W2, milestone SJL-14.5):
    /// every token of <paramref name="tokens"/>, the request's <see cref="ParseResult.Tokens"/>, as this engine's
    /// <see cref="FastToken"/> with the kind, keyword facts, cooked value, number and flags the old scanner gave it, one
    /// line-terminator token before each token a line terminator precedes, the end of file among them, and the end-of-file
    /// token, linked in source order. A private name is the old scanner's two tokens, <c>#</c> and the name. Returns the first token.
    /// </summary>
    internal FastToken Chain(IReadOnlyList<Broiler.ECMAScript.Syntax.Token> tokens)
    {
        var made = new List<FastToken>(tokens.Count + 8);
        var previousEnd = baseOffset;
        foreach (var token in tokens)
        {
            if (token.Kind == Broiler.ECMAScript.Syntax.TokenKind.EndOfInput)
                continue;

            var start = baseOffset + token.Start;
            var count = token.End - token.Start;
            if (token.NewLineBefore)
            {
                var at = FirstLineTerminator(previousEnd, start);
                var width = at + 1 < source.Length && source[at] == '\r' && source[at + 1] == '\n' ? 2 : 1;
                made.Add(new FastToken(TokenTypes.LineTerminator, source, null, null, at, width, Location(at), Location(at + width)));
            }

            var raw = source.AsSpan(start, count);
            switch (token.Kind)
            {
                case Broiler.ECMAScript.Syntax.TokenKind.IdentifierName:
                    made.Add(Name(start, count, token.Value ?? raw.ToString(), token.IsEscaped));
                    break;
                case Broiler.ECMAScript.Syntax.TokenKind.PrivateIdentifier:
                    made.Add(Make(TokenTypes.Hash, start, 1));
                    made.Add(Name(start + 1, count - 1, (token.Value ?? raw.ToString()).TrimStart('#'), token.IsEscaped));
                    break;
                case Broiler.ECMAScript.Syntax.TokenKind.NumericLiteral:
                    made.Add(raw[^1] switch
                    {
                        'n' => Make(TokenTypes.BigInt, start, count),
                        'm' => Make(TokenTypes.Decimal, start, count),
                        _ => Make(TokenTypes.Number, start, count, number: token.Number),
                    });
                    break;
                case Broiler.ECMAScript.Syntax.TokenKind.StringLiteral:
                    made.Add(Make(TokenTypes.String, start, count, cooked: token.Value));
                    break;
                case Broiler.ECMAScript.Syntax.TokenKind.NoSubstitutionTemplate:
                case Broiler.ECMAScript.Syntax.TokenKind.TemplateTail:
                    made.Add(Make(TokenTypes.TemplateEnd, start, count, cooked: token.Value ?? string.Empty, cookedInvalid: token.Value == null));
                    break;
                case Broiler.ECMAScript.Syntax.TokenKind.TemplateHead:
                    made.Add(Make(TokenTypes.TemplateBegin, start, count, cooked: token.Value ?? string.Empty, cookedInvalid: token.Value == null));
                    break;
                case Broiler.ECMAScript.Syntax.TokenKind.TemplateMiddle:
                    made.Add(Make(TokenTypes.TemplatePart, start, count, cooked: token.Value ?? string.Empty, cookedInvalid: token.Value == null));
                    break;
                case Broiler.ECMAScript.Syntax.TokenKind.RegularExpressionLiteral:
                    var slash = raw.LastIndexOf('/');
                    made.Add(Make(TokenTypes.RegExLiteral, start, count, cooked: raw[1..slash].ToString(), flags: raw[(slash + 1)..].ToString()));
                    break;
                default:
                    made.Add(Make(Punctuator(raw), start, count));
                    break;
            }

            previousEnd = start + count;
        }

        // A line terminator between the last token and the end of the text is a line-terminator token before the end of
        // file, as the old scanner gave it (found in review of window W2): "a\n" is a, a line terminator and the end.
        var last = FirstLineTerminator(previousEnd, EndOffset);
        if (last < EndOffset && source[last] is '\n' or '\r' or '\u2028' or '\u2029')
        {
            var width = last + 1 < EndOffset && source[last] == '\r' && source[last + 1] == '\n' ? 2 : 1;
            made.Add(new FastToken(TokenTypes.LineTerminator, source, null, null, last, width, Location(last), Location(last + width)));
        }

        made.Add(Eof);
        for (var i = 1; i < made.Count; i++)
        {
            made[i - 1].Next = made[i];
            made[i].Previous = made[i - 1];
        }

        return made[0];
    }

    // The first ECMAScript line terminator in [from, to), white space and comments between two tokens; from when none.
    private int FirstLineTerminator(int from, int to)
    {
        for (var i = from; i < to; i++)
        {
            if (source[i] is '\n' or '\r' or '\u2028' or '\u2029')
                return i;
        }

        return from;
    }

}
