#nullable enable

using System;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;

namespace Broiler.JavaScript.Parser.SharedSyntax;

/// <summary>
/// The check of a function's text given in two pieces, as the <c>Function</c> constructors take it, and as a CommonJS module's is
/// (decision D44; moved out of <c>Broiler.JavaScript.Parser/Bridge/</c> at milestone SJL-15.5, commit 11b: it builds no tree).
/// </summary>
internal static class DynamicFunctionSyntax
{
    /// <summary>
    /// CreateDynamicFunction's two parses (ECMA-262 clause 20.2.1.1.1, steps 18 to 20): the parameter text under the
    /// FormalParameters goal and the body text under the FunctionBody goal, each alone, with the function's kind.
    /// </summary>
    /// <exception cref="FastParseException">Either piece is refused.</exception>
    internal static void Check(string parameters, string body, DynamicFunctionKind kind)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(body);
        SyntaxThread.OnParseThread(() =>
        {
            Check(parameters, ParseGoal.FormalParameters, kind);
            Check(body, ParseGoal.FunctionBody, kind);
            return true;
        });
    }

    private static void Check(string text, ParseGoal goal, DynamicFunctionKind kind)
    {
        var span = new StringSpan(text);
        var result = SyntaxParser.Parse(SyntaxRequests.For(span, goal, functionKind: kind));
        if (result.Outcome != ParseOutcome.Accepted)
            throw SyntaxThread.Refusal(result, span, module: false);
    }
}
