using Broiler.ECMAScript.Semantics;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Parser.SharedSyntax;

namespace Broiler.JavaScript.Engine.Benchmarks;

/// <summary>
/// The parse a compile makes: the shared library's, with its semantic model and its early errors, under this engine's request and on
/// its parse thread. Until milestone SJL-15.5's commit 11c the harness timed <c>FastParser</c>, which builds the old tree besides, as
/// no compile does since commit 10d: a "parse" figure from before does not compare with one from now.
/// </summary>
internal static class SharedParse
{
    internal static SemanticModel Script(string source)
    {
        var span = new StringSpan(source);
        var result = SyntaxThread.OnParseThread(() => SyntaxParser.Parse(SyntaxRequests.For(span, ParseGoal.Script, buildSemanticModel: true)));
        return result.Outcome == ParseOutcome.Accepted ? result.Model! : throw SyntaxThread.Refusal(result, span, module: false);
    }
}
