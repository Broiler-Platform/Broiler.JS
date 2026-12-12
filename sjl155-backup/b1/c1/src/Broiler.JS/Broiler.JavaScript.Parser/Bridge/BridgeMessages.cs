#nullable enable

using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Parser.SharedSyntax;

namespace Broiler.JavaScript.Parser.Bridge;

/// <summary>
/// This engine's message table (milestone SJL-14.2, decision D46), as the bridge names it. The table moved to
/// <see cref="SyntaxMessages"/> at milestone SJL-15.5 (decision PR-155-5: out of
/// <c>Broiler.JavaScript.Parser/Bridge/</c>, to a home the compiler may call, with the texts it lacked), and this type
/// forwards to it, so that the compiler's refusals and the bridge's are rendered by one table.
/// </summary>
internal static class BridgeMessages
{
    /// <summary>
    /// The text this engine gives <paramref name="diagnostic"/>, at the line and column its span begins at, over
    /// <paramref name="text"/> (the parse's text, whose offset 0 is <paramref name="baseOffset"/> in the spans).
    /// </summary>
    internal static string Render(SyntaxDiagnostic diagnostic, string text, int baseOffset, bool module = false)
        => SyntaxMessages.Render(diagnostic, text, baseOffset, module);
}
