using System.Collections.Generic;
using Broiler.ECMAScript.Semantics;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Parser.SharedSyntax;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// The compiler's parse (milestone SJL-15.5, commit 1; decision PR-155-4; rows EE1, LB1, PN1, MR1 and EE2): the shared
    /// library's <c>SyntaxParser.Parse</c>, called here with the semantic model requested, on the library's documented
    /// stack; a refusal is the library's first diagnostic, in its order, thrown as <see cref="FastParseException"/> at the
    /// token where its span begins with this engine's text; an accepted source gives the library's tree with the model.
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
    /// and its compact facts leave the parse beside the tree and the model; null when not asked for.
    /// </param>
    /// <exception cref="FastParseException">The library refused the source.</exception>
    internal static (ProgramNode Tree, SemanticModel Model, ParseResolutions Resolutions) ParseProgram(in StringSpan code, ParseGoal goal, bool forcedStrict, bool topLevelAwait, InheritedContext context, bool mapResolutions = false)
    {
        var span = code;
        var request = SyntaxRequests.For(span, goal, forcedStrict, topLevelAwait, goal == ParseGoal.Eval ? context : null, buildSemanticModel: true);

        return SyntaxThread.OnParseThread(() =>
        {
            var result = Accepted(request, span);
            if (goal == ParseGoal.Module)
                RefuseUnknownAttributes(result.Tree, span);
            // Commit 3a (design-3a 3.2; amendment A-1, A-2): the walk of result.Tree, on this thread's stack; a throw of the walk
            // is a refusal of the compile, as the parse's are.
            return (result.Tree, result.Model, mapResolutions ? MapResolutions(result.Tree, result.Model) : null);
        });
    }

    // `type` is the only import attribute this engine knows: a declaration with another is refused, the first one in the source.
    private static void RefuseUnknownAttributes(ProgramNode program, in StringSpan span)
    {
        foreach (var statement in program.Body)
        {
            var attributes = statement switch
            {
                ImportDeclaration import => import.Attributes,
                ExportNamedDeclaration export => export.Attributes,
                ExportAllDeclaration export => export.Attributes,
                _ => null,
            };
            if (attributes == null)
                continue;

            foreach (var attribute in attributes)
            {
                var key = attribute.Key is StringLiteral text ? text.Value : ((IdentifierName)attribute.Key).Name;
                if (key != "type")
                    throw new FastParseException(new SourceTokens(span).At(attribute.Key.Span.Offset), $"Invalid attribute key \"{key}\".");
            }
        }
    }

    // The library's parse of a request, or its refusal as this engine's exception; run on the parse's thread.
    private static ParseResult Accepted(ParseRequest request, in StringSpan span)
    {
        var result = SyntaxParser.Parse(request);
        if (result.Outcome == ParseOutcome.Accepted && result.Tree is not null && result.Declarations is not null && result.Model is not null)
            return result;

        throw SyntaxThread.Refusal(result, span, request.Goal == ParseGoal.Module);
    }

    /// <summary>
    /// Eval code's validating parse (commit 8a): <see cref="ParseProgram"/>'s, for the library's early errors and its tree
    /// alone. The bridge builds nothing, since the compile parses the code again.
    /// </summary>
    /// <exception cref="FastParseException">The library refused the source.</exception>
    internal static ProgramNode ParseEvalTree(string text, bool forcedStrict, InheritedContext context)
    {
        var span = new StringSpan(text);
        var request = SyntaxRequests.For(span, ParseGoal.Eval, forcedStrict, false, context, buildSemanticModel: true);
        return SyntaxThread.OnParseThread(() => Accepted(request, span).Tree);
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
