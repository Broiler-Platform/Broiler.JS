#nullable enable

using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Parser.SharedSyntax;

namespace Broiler.JavaScript.Parser.Bridge;

/// <summary>
/// This engine's regular-expression validator behind the shared library's provider (milestone SJL-14.2, decision
/// D51), as the bridge names it. Its body moved to <see cref="SyntaxRegularExpressions"/> at milestone SJL-15.5
/// (decision PR-155-5: out of <c>Broiler.JavaScript.Parser/Bridge/</c>, to a home the compiler may call), and this type
/// forwards to it, so that one validator answers the compiler and the bridge's remaining callers alike.
/// </summary>
internal sealed class BridgeRegularExpressions : IRegularExpressionValidator
{
    /// <summary>The one validator: it holds no state.</summary>
    internal static BridgeRegularExpressions Instance { get; } = new();

    private BridgeRegularExpressions()
    {
    }

    /// <inheritdoc />
    public RegularExpressionVerdict Validate(string pattern, string flags)
        => SyntaxRegularExpressions.Instance.Validate(pattern, flags);
}
