#nullable enable

using System;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.ExpressionCompiler;

namespace Broiler.JavaScript.Parser.SharedSyntax;

/// <summary>
/// The parse thread and the refusal (milestone SJL-15.5, decision PR-155-5: moved out of
/// <c>Broiler.JavaScript.Parser/Bridge/</c> to a home the compiler may call, the bridge using them as before).
/// </summary>
/// <remarks>
/// <para>
/// <b>The parse thread</b> (decision D47 (a)): the parse runs on a thread whose stack is at least the library's
/// documented <see cref="ParseLimits.StackBytes"/>: on the calling thread when it is a compile worker the engine started
/// with such a stack, and otherwise on a compile worker of at least that stack, whatever size the engine's compile stack
/// is configured to (<c>CompilationStack.RunOnFreshStack(work, minimumStackBytes)</c>). The parse uses no
/// <c>StackSegment</c>.
/// </para>
/// <para>
/// <b>A refusal</b> is the library's first diagnostic, thrown as this engine's exception type,
/// <see cref="FastParseException"/>, at the token where the diagnostic's span begins, with the text this engine's
/// message table renders (<see cref="SyntaxMessages"/>, decision D46).
/// </para>
/// </remarks>
internal static class SyntaxThread
{
    /// <summary>Runs <paramref name="parse"/> on a thread with the library's documented stack (decision D47 (a)).</summary>
    // The hop is skipped on a compile worker that has that stack. The hop's worker has at least that stack whatever
    // CompilationStack.SizeBytes is configured to.
    internal static T OnParseThread<T>(Func<T> parse)
        => CompilationStack.CurrentWorkerStackBytes >= ParseLimits.StackBytes
            ? parse()
            : CompilationStack.RunOnFreshStack(parse, ParseLimits.StackBytes);

    /// <summary>The refusal of a parse, at the token <see cref="SourceTokens"/> makes.</summary>
    internal static FastParseException Refusal(ParseResult result, in StringSpan code, bool module)
    {
        var tokens = new SourceTokens(code);
        return Refusal(result, code, module, tokens.At, () => tokens.Eof);
    }

    /// <summary>
    /// The refusal of <paramref name="result"/> over <paramref name="code"/>: its first diagnostic, at the token
    /// <paramref name="tokenAt"/> gives for the offset where the diagnostic's span begins, with this engine's text; a
    /// result with no diagnostic is refused at <paramref name="endOfFile"/>'s token.
    /// </summary>
    /// <param name="result">A parse that did not accept the source.</param>
    /// <param name="code">The parsed source, whose offset is the spans' base offset.</param>
    /// <param name="module">Whether the goal was a module, which two of the message table's kept texts read.</param>
    /// <param name="tokenAt">This engine's token at a source offset.</param>
    /// <param name="endOfFile">This engine's end-of-file token.</param>
    internal static FastParseException Refusal(ParseResult result, in StringSpan code, bool module, Func<int, FastToken> tokenAt, Func<FastToken> endOfFile)
    {
        if (result.Diagnostics.Count == 0)
            return new FastParseException(endOfFile(), "The shared syntax library gave no answer for the source (" + result.Outcome + ")");

        var diagnostic = result.Diagnostics[0];
        var text = code.Value ?? string.Empty;
        var message = SyntaxMessages.Render(diagnostic, text, code.Offset, module);
        return new FastParseException(tokenAt(diagnostic.Span.Offset), message);
    }
}
