#nullable enable

using System;
using Broiler.ECMAScript.Syntax;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Parser.SharedSyntax;

namespace Broiler.JavaScript.Parser.Bridge;

/// <summary>
/// The bridge (milestone SJL-14.2, window W1; Broiler.VM's JSD-0083, decisions D41 and D44): parses with the shared
/// syntax library, <c>Broiler.ECMAScript.Frontend</c>, and builds this engine's <see cref="AstProgram"/> from the
/// library's tree, token facts and side tables, so that the compiler parses through the library and reads the tree it
/// has always read.
/// </summary>
/// <remarks>
/// <para>
/// <b>Every compile parses through it</b> from window W2 (milestone SJL-14.3), which removes the test-only switch of
/// SJL-14.2 (decision D43): until W2 the compiler parsed through the bridge only when its options' internal switch was
/// on, which tests and the shell's hidden flag set.
/// </para>
/// <para>
/// <b>The request</b> carries what the old parser's options carried (the goal and the permission to await at the top
/// level) and what decision D44 adds: eval code's inherited context, the dynamic function's goals and kind, this
/// engine's proposal flags (decorators, <c>accessor</c>, and the two import-phase call forms, decision D17), the
/// <c>m</c> suffix through the lexer extension, the library's supported maximum nesting (decision D47), the first
/// error, this engine's Unicode tables and its regular-expression validator (<see cref="BridgeRegularExpressions"/>,
/// decision D51). From milestone SJL-15.5 it is built by <see cref="SyntaxRequests"/> (decision PR-155-5), which the
/// compiler's own parses use too, and it carries one more per-request flag, <see cref="BridgeRequest.BuildSemanticModel"/>,
/// which only the obsolete parser facade's whole-text parses set (decision PR-155-6).
/// </para>
/// <para>
/// <b>The parse thread</b> (decision D47 (a)): the parse and the tree's construction run on a thread whose stack is at
/// least the library's documented <see cref="ParseLimits.StackBytes"/>: on the calling thread when it is a compile
/// worker the engine started with such a stack, and otherwise on a compile worker of at least that stack, whatever
/// size the engine's compile stack is configured to (<c>CompilationStack.RunOnFreshStack(work, minimumStackBytes)</c>).
/// The parse uses no <c>StackSegment</c>. The hop is <see cref="SyntaxThread"/>'s from milestone SJL-15.5.
/// </para>
/// <para>
/// <b>A refusal</b> is the library's first diagnostic, thrown as today's exception type,
/// <see cref="FastParseException"/>, at the token where the diagnostic's span begins, with the text this engine's
/// message table renders (<see cref="BridgeMessages"/>, decision D46), made by <see cref="SyntaxThread"/> from milestone
/// SJL-15.5.
/// </para>
/// </remarks>
internal static class SharedSyntaxBridge
{
    /// <summary>Parses <paramref name="code"/> under <paramref name="request"/> and returns this engine's tree.</summary>
    /// <exception cref="FastParseException">The library refused the source, or the bridge refused what this engine cannot honour.</exception>
    internal static AstProgram Parse(in StringSpan code, BridgeRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Goal is BridgeGoal.FormalParameters or BridgeGoal.FunctionBody)
            throw new ArgumentException("The dynamic function's goals are checked by CheckDynamicFunction, not parsed to a tree.", nameof(request));

        var span = code;
        return OnParseThread(() =>
        {
            var tokens = new BridgeTokens(span);
            var result = SyntaxParser.Parse(Request(span, request));
            // A script's top-level await is refused as the library refuses it, at the token where its diagnostic
            // begins and with that diagnostic's text: the old parser never read it as an await expression, so the text
            // the shell's top-level-await retry reads ("Unexpected await") never reached it from a script, and the
            // bridge gives that retry nothing the old parser did not.
            if (result.Outcome != ParseOutcome.Accepted || result.Tree is null || result.Declarations is null)
                throw Refusal(result, span, request, tokens);

            var program = new BridgeTreeBuilder(span, tokens, result.Declarations, request).Build(result.Tree);
            tokens.Link();
            return program;
        });
    }

    /// <summary>
    /// Parses <paramref name="code"/> under <paramref name="request"/> and returns the shared library's own tree, with no
    /// tree of this engine's built: for the readers that read the shared tree directly from window W2 (milestone SJL-14.3,
    /// decision D41), the module analysis among them. The parse runs on the library's documented stack (decision D47 (a)),
    /// as <see cref="Parse"/>'s does.
    /// </summary>
    /// <exception cref="FastParseException">The library refused the source.</exception>
    internal static ProgramNode ParseSharedTree(string code, BridgeRequest request)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(request);
        if (request.Goal is BridgeGoal.FormalParameters or BridgeGoal.FunctionBody)
            throw new ArgumentException("The dynamic function's goals are checked by CheckDynamicFunction, not parsed to a tree.", nameof(request));

        return OnParseThread(() =>
        {
            var span = new StringSpan(code);
            var result = SyntaxParser.Parse(Request(span, request));
            if (result.Outcome != ParseOutcome.Accepted || result.Tree is null)
                throw Refusal(result, span, request, new BridgeTokens(span));

            return result.Tree;
        });
    }

    /// <summary>
    /// CreateDynamicFunction's two parses (ECMA-262 clause 20.2.1.1.1, steps 18 to 20): the parameter text under the
    /// FormalParameters goal and the body text under the FunctionBody goal, each alone, with the function's kind.
    /// </summary>
    /// <exception cref="FastParseException">Either piece is refused.</exception>
    internal static void CheckDynamicFunction(string parameters, string body, BridgeFunctionKind kind)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentNullException.ThrowIfNull(body);
        OnParseThread(() =>
        {
            Check(parameters, BridgeGoal.FormalParameters);
            Check(body, BridgeGoal.FunctionBody);
            return true;
        });

        void Check(string text, BridgeGoal goal)
        {
            var span = new StringSpan(text);
            var request = new BridgeRequest { Goal = goal, FunctionKind = kind };
            var result = SyntaxParser.Parse(Request(span, request));
            if (result.Outcome != ParseOutcome.Accepted)
                throw Refusal(result, span, request, new BridgeTokens(span));
        }
    }

    /// <summary>
    /// The old scanner's token stream over <paramref name="code"/> under <paramref name="request"/>'s goal, made from the
    /// library's (window W2, milestone SJL-14.5; <see cref="BridgeTokens.Chain"/>): its first token, linked to the end of
    /// file. <c>FastScanner</c>'s and <c>FastTokenStream</c>'s facades read it. The parse runs on the library's stack.
    /// </summary>
    /// <exception cref="FastParseException">The library refused the source, which has no token stream then.</exception>
    internal static FastToken TokenChain(in StringSpan code, BridgeRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var span = code;
        return OnParseThread(() =>
        {
            var tokens = new BridgeTokens(span);
            var result = SyntaxParser.Parse(Request(span, request, retainTokens: true));
            if (result.Outcome != ParseOutcome.Accepted)
                throw Refusal(result, span, request, tokens);

            return tokens.Chain(result.Tokens);
        });
    }

    /// <summary>
    /// The library's request for <paramref name="request"/> over <paramref name="code"/>, built by
    /// <see cref="SyntaxRequests"/> (milestone SJL-15.5, decision PR-155-5), the semantic model on only where
    /// <paramref name="request"/>'s own flag says so (decision PR-155-6).
    /// </summary>
    internal static ParseRequest Request(in StringSpan code, BridgeRequest request, bool retainTokens = false)
    {
        var goal = request.Goal switch
        {
            BridgeGoal.Script => ParseGoal.Script,
            BridgeGoal.Module => ParseGoal.Module,
            BridgeGoal.Eval => ParseGoal.Eval,
            BridgeGoal.FormalParameters => ParseGoal.FormalParameters,
            BridgeGoal.FunctionBody => ParseGoal.FunctionBody,
            _ => throw new ArgumentOutOfRangeException(nameof(request), request.Goal, "Not a goal."),
        };

        var context = goal == ParseGoal.Eval
            ? new InheritedContext
            {
                InFunction = request.InFunction,
                InMethod = request.InMethod,
                InDerivedConstructor = request.InDerivedConstructor,
                InClassFieldInitializer = request.InClassFieldInitializer,
                VisiblePrivateNames = request.VisiblePrivateNames,
            }
            : null;

        var functionKind = request.FunctionKind switch
        {
            BridgeFunctionKind.Generator => DynamicFunctionKind.Generator,
            BridgeFunctionKind.Async => DynamicFunctionKind.Async,
            BridgeFunctionKind.AsyncGenerator => DynamicFunctionKind.AsyncGenerator,
            _ => DynamicFunctionKind.Normal,
        };

        return SyntaxRequests.For(code, goal, request.ForcedStrict, request.AllowTopLevelAwait, context, functionKind, retainTokens,
            request.BuildSemanticModel, request.UnicodeTables);
    }

    // The refusal at its place and the parse thread are SyntaxThread's from milestone SJL-15.5 (decision PR-155-5), which
    // the compiler's own parses use too.
    private static FastParseException Refusal(ParseResult result, in StringSpan code, BridgeRequest request, BridgeTokens tokens)
        => SyntaxThread.Refusal(result, code, request.Goal == BridgeGoal.Module, tokens.At, () => tokens.Eof);

    private static T OnParseThread<T>(Func<T> parse) => SyntaxThread.OnParseThread(parse);
}
