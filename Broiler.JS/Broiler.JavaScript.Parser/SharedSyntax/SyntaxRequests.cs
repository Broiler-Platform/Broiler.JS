#nullable enable

using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Runtime.Unicode;

namespace Broiler.JavaScript.Parser.SharedSyntax;

/// <summary>
/// The shared syntax library's request as this engine makes it (milestone SJL-15.5, decision PR-155-5: the request
/// builder moved out of <c>Broiler.JavaScript.Parser/Bridge/</c> to a home the compiler may call): the goal, the forced
/// strictness and the permission to await at the top level, eval code's inherited context, the dynamic function's kind,
/// whether the result keeps its tokens and whether the parse builds the semantic model, with this engine's proposal flags
/// (decision D17), the <c>m</c> suffix through the lexer extension, the library's supported maximum nesting (decision
/// D47), this engine's Unicode tables and its regular-expression validator (<see cref="SyntaxRegularExpressions"/>,
/// decision D51).
/// </summary>
/// <remarks>
/// <para>
/// The bridge's <c>SharedSyntaxBridge.Request</c> maps its own request onto this one, and the compiler builds its two
/// parses' requests here (decision PR-155-4), so that both send the library the same request for the same source.
/// </para>
/// <para>
/// <b>The semantic model</b> is built only where the caller asks for it: the compiler's parses and the obsolete parser
/// facade's whole-text parses ask (decisions PR-155-4 and PR-155-6); dynamic functions' check, module analysis and the
/// token chains do not (PR-155-6, PR-155-10, answer 48c). With the model on, the library reports the model's early errors
/// among the diagnostics, in decision D11's order.
/// </para>
/// </remarks>
internal static class SyntaxRequests
{
    // Decision D17: what this engine parses today among the proposals' forms.
    private const ProposalFlags Proposals = ProposalFlags.Decorators | ProposalFlags.AutoAccessors
        | ProposalFlags.ImportSourceDeclarations | ProposalFlags.ImportSourceCalls | ProposalFlags.ImportDeferDeclarations | ProposalFlags.ImportDeferCalls;

    /// <summary>The library's request for <paramref name="code"/> under <paramref name="goal"/>.</summary>
    /// <param name="code">The source; its offset is the base offset of the request's spans.</param>
    /// <param name="goal">The goal symbol.</param>
    /// <param name="forcedStrict">Whether the code is strict from its start: eval code whose caller is strict.</param>
    /// <param name="topLevelAwait">Whether <c>await</c> may stand at the top level; read for a script and a module alone.</param>
    /// <param name="context">Eval code's inherited context; read for the eval goal alone, where null is the top level's.</param>
    /// <param name="functionKind">The dynamic function's kind; read for its two goals alone.</param>
    /// <param name="retainTokens">Whether the result keeps the token stream.</param>
    /// <param name="buildSemanticModel">Whether the parse builds the semantic model and reports its early errors.</param>
    /// <param name="unicodeTables">The Unicode provider; null for this engine's own tables.</param>
    internal static ParseRequest For(
        in StringSpan code,
        ParseGoal goal,
        bool forcedStrict = false,
        bool topLevelAwait = false,
        InheritedContext? context = null,
        DynamicFunctionKind functionKind = DynamicFunctionKind.Normal,
        bool retainTokens = false,
        bool buildSemanticModel = false,
        Broiler.Unicode.Algorithms.IUnicodeTables? unicodeTables = null)
    {
        var switches = ParseSwitches.For(goal) with
        {
            ForcedStrict = forcedStrict,
            TopLevelAwait = goal is ParseGoal.Script or ParseGoal.Module && topLevelAwait,
        };

        var source = new SourceText(code.Value ?? string.Empty, string.Empty, code.Offset);
        return new ParseRequest(source, goal, unicodeTables ?? JSUnicodeTables.Instance, SyntaxRegularExpressions.Instance)
        {
            Switches = switches,
            Context = goal == ParseGoal.Eval ? context ?? InheritedContext.TopLevel : null,
            Proposals = Proposals,
            RetainTokens = retainTokens,
            Extensions = LexerExtensions.DecimalSuffix,
            Limits = ParseLimits.Default,
            FunctionKind = goal is ParseGoal.FormalParameters or ParseGoal.FunctionBody ? functionKind : DynamicFunctionKind.Normal,
            BuildSemanticModel = buildSemanticModel,
        };
    }
}
