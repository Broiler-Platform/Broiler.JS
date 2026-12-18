using System.Collections.Generic;
using Broiler.ECMAScript.Semantics;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Parser.Bridge;
using Broiler.JavaScript.Parser.SharedSyntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// The compiler's parse (milestone SJL-15.5, commit 1; decision PR-155-4; rows EE1, LB1, PN1, MR1 and EE2): the shared
    /// library's <c>SyntaxParser.Parse</c>, called here with the semantic model requested, on the library's documented
    /// stack; a refusal is the library's first diagnostic, in its order, thrown as <see cref="FastParseException"/> at the
    /// token where its span begins with this engine's text; an accepted source gives the compiler's tree, built through
    /// the bridge's tree builder until the lowering reads the library's tree (commits 4 to 9), with the model.
    /// </summary>
    /// <remarks>
    /// Both of the compiler's parses run here: the compile's (the constructor) and eval code's validating parse
    /// (<c>DirectEvalSupport</c>). With the model on, the library reports the model's early errors among its diagnostics
    /// and the tree, side tables and other diagnostics are as with it off, so no model member is read for these rows: the
    /// refusal is the parse's.
    /// </remarks>
    /// <param name="code">The source; its offset is the base offset of every span.</param>
    /// <param name="goal">The goal: a script, a module, or eval code.</param>
    /// <param name="forcedStrict">Whether the code is strict from its start: eval code whose caller is strict.</param>
    /// <param name="topLevelAwait">Whether <c>await</c> may stand at the top level of a script or a module.</param>
    /// <param name="context">Eval code's inherited context (<see cref="EvalRequestFor"/>); null for the other goals.</param>
    /// <param name="mapResolutions">
    /// Whether the parse also reads the model's answers the lowering keeps (milestone SJL-15.5, commit 3a; rows RS2 and FF5,
    /// answer 74a): the typed walk over the library's tree (<see cref="MapResolutions"/>) runs here, on the parse's thread,
    /// after the bridge has built the program, and only its compact facts leave the parse; null when not asked for.
    /// </param>
    /// <exception cref="FastParseException">The library refused the source.</exception>
    internal static (AstProgram Program, SemanticModel Model, ParseResolutions Resolutions) ParseProgram(in StringSpan code, ParseGoal goal, bool forcedStrict, bool topLevelAwait, InheritedContext context, bool mapResolutions = false)
    {
        var span = code;
        var request = SyntaxRequests.For(span, goal, forcedStrict, topLevelAwait, goal == ParseGoal.Eval ? context : null, buildSemanticModel: true);
        var bridgeRequest = new BridgeRequest
        {
            Goal = goal switch
            {
                ParseGoal.Module => BridgeGoal.Module,
                ParseGoal.Eval => BridgeGoal.Eval,
                _ => BridgeGoal.Script,
            },
            AllowTopLevelAwait = topLevelAwait,
            ForcedStrict = forcedStrict,
            BuildSemanticModel = true,
        };

        return SyntaxThread.OnParseThread(() =>
        {
            var tokens = new BridgeTokens(span);
            var result = SyntaxParser.Parse(request);
            if (result.Outcome != ParseOutcome.Accepted || result.Tree is null || result.Declarations is null || result.Model is null)
                throw SyntaxThread.Refusal(result, span, goal == ParseGoal.Module, tokens.At, () => tokens.Eof);

            var program = new BridgeTreeBuilder(span, tokens, result.Declarations, bridgeRequest).Build(result.Tree);
            tokens.Link();
            // Commit 3a (design-3a 3.2; amendment A-1, A-2): the walk of result.Tree, on this thread's stack, where the
            // compiler holds the library's tree; a throw of the walk is a refusal of the compile, as the parse's are.
            var resolutions = mapResolutions ? MapResolutions(result.Tree, result.Model) : null;
            // Row SC1 (commit 4; answers 132a, 164a and 165a): the shared tree's side of the join, its nodes in the
            // bridge's order, made here where the compiler holds the shared tree; the constructor pairs it with the
            // bridged tree before the for-loop pass.
            if (resolutions != null)
                resolutions.SharedOrder = SharedJoin.LibraryOrder(result.Tree, span);
            return (program, result.Model, resolutions);
        });
    }

    /// <summary>
    /// Eval code's inherited context, built once for both of its parses (F-4): the validating parse's
    /// (<c>DirectEvalSupport</c>, from the compiled call's arguments) and the compile's (the constructor, from the
    /// <see cref="JSContext"/> the compile runs under). Where <paramref name="inheritedContext"/> is described (rows DE3
    /// and FF6), the four flags are the caller's model's, so that a field initialiser's flag reaches the compile's request
    /// too; otherwise the four flags given, as code compiled before this commit passes them. The visible private names
    /// and the caller's records (<see cref="EvalContextEncoding"/>) are passed as given.
    /// </summary>
    internal static InheritedContext EvalRequestFor(int inheritedContext, bool inFunction, bool inMethod, bool inDerivedConstructor, bool inClassFieldInitializer, IReadOnlyList<string> visiblePrivateNames, string[] callerScopes)
        => EvalContextEncoding.Decode(inheritedContext, inFunction, inMethod, inDerivedConstructor, inClassFieldInitializer, visiblePrivateNames, callerScopes);
}
