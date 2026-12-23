using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Ast.Statements;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Lib = Broiler.ECMAScript.Syntax;
using Sem = Broiler.ECMAScript.Semantics;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    /// <summary>
    /// What the caller's model gives one direct-<c>eval</c> candidate's eval code (milestone SJL-15.5, commit 1; rows
    /// DE3, FF6 and PN1): the caller's records as <see cref="EvalContextEncoding"/> writes them (null where the call is in
    /// sloppy eval code whose own request gave none), the four inherited flags, described, and the private names visible
    /// at the call, an empty list where no class holds it.
    /// </summary>
    internal sealed class DirectEvalEntry(string[] callerScopes, int inheritedContext, string[] privateNames)
    {
        internal string[] CallerScopes { get; } = callerScopes;

        internal int InheritedContext { get; } = inheritedContext;

        internal string[] PrivateNames { get; } = privateNames;
    }

    /// <summary>
    /// The direct-eval map of one compile (reading (i)): the model is read once, here, and dropped when the constructor
    /// returns, so that the map, with the per-function facts map (<see cref="MapFunctionFacts"/>, commit 2) and the
    /// reference and binding maps of the model's Dynamic answers (<see cref="MapResolutions"/>, commit 3a), is all a
    /// compiler, and the deferred bodies that keep it alive, holds of it, each of values copied from the model. Keyed by the
    /// offset of the call's <c>eval</c> IdentifierReference: on the library's side the <see cref="Lib.Identifier"/>
    /// reached by unwrapping every <see cref="Lib.ParenthesizedExpression"/> around the candidate's callee (a candidate's
    /// callee is such an identifier through any number of them), on the compiler's the callee identifier's own token,
    /// which the bridge keeps at its offset with the parentheses dropped; one base offset for both.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>One pass</b> over <see cref="Sem.SemanticModel.DirectEvalCalls"/>, in the order of the key, beside one
    /// offset-ordered sweep over <see cref="Sem.SemanticModel.Functions"/>: no per-call scan of the functions.
    /// </para>
    /// <para>
    /// <b>The flags</b> (row FF6; PerformEval steps 7 and 11.e to 11.h, through GetThisEnvironment) are those of the
    /// innermost non-arrow function holding the call. "Holding" is containment in the function's own code, not in its
    /// node's span: a method's node begins at its element, key included, and a field initialiser's node is the field
    /// definition, key and value; so the sweep reads, for a function, the span from its first parameter (or its body
    /// where it has none) to its end, and for a field initialiser the span of its value alone. An eval in a computed key
    /// is thereby in the context around the class, as ClassDefinitionEvaluation evaluates the key. Any such function sets
    /// <c>InFunction</c>; a method, a getter, a setter, either constructor, a field initialiser and a static block set
    /// <c>InMethod</c>; a derived constructor <c>InDerivedConstructor</c>; a field initialiser
    /// <c>InClassFieldInitializer</c>. With none found, eval code takes its own request's flags, and a script's or a
    /// module's top level none.
    /// </para>
    /// <para>
    /// <b>The private names</b> (row PN1) are the names of each class environment from the call's scope outwards, a class's
    /// own environment skipped where the call lies in its heritage (which is resolved in the environment around the
    /// class); in eval code the request's own names follow.
    /// </para>
    /// <para>
    /// <b>The records</b> (row DE3) are <see cref="Sem.SemanticModel.CallerScopesOf"/>'s answer.
    /// </para>
    /// <para>
    /// A second candidate at one offset throws, as does a miss in <see cref="DirectEvalEntryFor"/>: a fault of the key is
    /// an internal error, never a silent request that describes nothing.
    /// </para>
    /// </remarks>
    /// <param name="model">The compile's semantic model.</param>
    /// <param name="evalContext">The inherited context of the eval code compiled; null for a script or a module.</param>
    private static Dictionary<int, DirectEvalEntry> MapDirectEvalCalls(Sem.SemanticModel model, Lib.InheritedContext evalContext)
    {
        var calls = model.DirectEvalCalls;
        var map = new Dictionary<int, DirectEvalEntry>(calls.Count);
        if (calls.Count == 0)
            return map;

        // The candidates in the order of their key.
        var keyed = new List<(int Key, Lib.CallExpression Call)>(calls.Count);
        foreach (var call in calls)
            keyed.Add((EvalKeyOf(call), call));
        keyed.Sort(static (a, b) => a.Key.CompareTo(b.Key));

        // The non-arrow functions' own code, in the order of its start, an outer one before the ones it holds.
        var holders = new List<(int Start, int End, Sem.FunctionKind Kind)>();
        foreach (var facts in model.Functions)
        {
            if (CodeSpanOf(facts) is { } span)
                holders.Add((span.Start, span.End, facts.Kind));
        }

        holders.Sort(static (a, b) => a.Start != b.Start ? a.Start.CompareTo(b.Start) : b.End.CompareTo(a.End));

        var open = new List<(int Start, int End, Sem.FunctionKind Kind)>();
        var next = 0;
        foreach (var (key, call) in keyed)
        {
            while (next < holders.Count && holders[next].Start <= key)
            {
                var holder = holders[next++];
                while (open.Count > 0 && open[^1].End <= holder.Start)
                    open.RemoveAt(open.Count - 1);
                open.Add(holder);
            }

            while (open.Count > 0 && open[^1].End <= key)
                open.RemoveAt(open.Count - 1);

            int inheritedContext;
            if (open.Count > 0)
            {
                var kind = open[^1].Kind;
                inheritedContext = EvalContextEncoding.Encode(
                    inFunction: true,
                    inMethod: kind is Sem.FunctionKind.Method or Sem.FunctionKind.Getter or Sem.FunctionKind.Setter
                        or Sem.FunctionKind.ClassConstructor or Sem.FunctionKind.DerivedConstructor
                        or Sem.FunctionKind.FieldInitializer or Sem.FunctionKind.StaticBlock,
                    inDerivedConstructor: kind == Sem.FunctionKind.DerivedConstructor,
                    inClassFieldInitializer: kind == Sem.FunctionKind.FieldInitializer);
            }
            else if (evalContext != null)
            {
                inheritedContext = EvalContextEncoding.Encode(evalContext.InFunction, evalContext.InMethod, evalContext.InDerivedConstructor, evalContext.InClassFieldInitializer);
            }
            else
            {
                inheritedContext = EvalContextEncoding.TopLevel;
            }

            var entry = new DirectEvalEntry(
                EvalContextEncoding.EncodeScopes(model.CallerScopesOf(call)),
                inheritedContext,
                VisiblePrivateNamesOf(model, call, key, evalContext));
            if (!map.TryAdd(key, entry))
                throw new InvalidOperationException("Two direct-eval candidates at one offset of the source: the direct-eval map is keyed by the offset of the eval identifier.");
        }

        return map;
    }

    /// <summary>The offset of the <c>eval</c> identifier a candidate's callee is, through its parentheses.</summary>
    private static int EvalKeyOf(Lib.CallExpression call)
    {
        var callee = call.Callee;
        while (callee is Lib.ParenthesizedExpression parenthesized)
            callee = parenthesized.Expression;

        return callee is Lib.Identifier identifier
            ? identifier.Span.Offset
            : throw new InvalidOperationException("A direct-eval candidate's callee is not an identifier.");
    }

    /// <summary>
    /// The span of a non-arrow function's own code, from its first parameter (or its body where it has none) to its end; a
    /// field initialiser's value; a static block's body. Null for an arrow, for a function with no parameter and an empty
    /// body (nothing can be held there), and for the program.
    /// </summary>
    private static (int Start, int End)? CodeSpanOf(Sem.FunctionFacts facts)
    {
        switch (facts.Node)
        {
            case Lib.FunctionNode function when !function.IsArrow:
            {
                var end = function.Span.Offset + function.Span.Length;
                int start;
                if (function.Parameters.Count > 0)
                    start = function.Parameters[0].Span.Offset;
                else if (function.Body.Count > 0)
                    start = function.Body[0].Span.Offset;
                else if (function.ExpressionBody != null)
                    start = function.ExpressionBody.Span.Offset;
                else
                    return null;

                return (start, end);
            }

            case Lib.FieldDefinition { Value: { } value }:
                return (value.Span.Offset, value.Span.Offset + value.Span.Length);

            case Lib.StaticBlock block:
                return (block.Span.Offset, block.Span.Offset + block.Span.Length);

            default:
                return null;
        }
    }

    /// <summary>
    /// The private names visible at <paramref name="call"/> (row PN1): each class environment's names from the call's scope
    /// outwards, a class's own skipped where the call lies in its heritage; then, in eval code, the request's own names.
    /// </summary>
    private static string[] VisiblePrivateNamesOf(Sem.SemanticModel model, Lib.CallExpression call, int key, Lib.InheritedContext evalContext)
    {
        List<string> names = null;
        for (var around = model.ScopeOf(call); around != null; around = model.ParentOf(around))
        {
            if (around.Kind != Sem.ScopeKind.ClassBody || around.Node is not Lib.ClassNode @class)
                continue;

            if (@class.Heritage is { } heritage && key >= heritage.Span.Offset && key < heritage.Span.Offset + heritage.Span.Length)
                continue;

            foreach (var binding in model.PrivateEnvironmentOf(@class).Names)
                (names ??= new List<string>()).Add(binding.Name);
        }

        if (evalContext?.VisiblePrivateNames is { } own)
        {
            foreach (var name in own)
                (names ??= new List<string>()).Add(name);
        }

        return names == null ? Array.Empty<string>() : names.ToArray();
    }

    /// <summary>
    /// The caller's-model entry of the direct-eval call whose callee is <paramref name="callee"/>: the map's entry at the
    /// identifier's offset. Every <c>eval</c> identifier callee the compiler meets outside an optional chain is a model
    /// candidate, so a miss is an internal error, not a <see cref="Broiler.JavaScript.Ast.Misc.FastParseException"/>.
    /// </summary>
    private DirectEvalEntry DirectEvalEntryFor(AstIdentifier callee)
    {
        var key = callee.Start.Span.Offset;
        if (directEvalCalls != null && directEvalCalls.TryGetValue(key, out var entry))
            return entry;

        throw new InvalidOperationException("No direct-eval candidate of the caller's semantic model at the offset of this eval call: the direct-eval map is keyed by the offset of the eval identifier.");
    }

    /// <summary>
    /// What the per-function facts map holds of one function (milestone SJL-15.5, commit 2; row FF2): the two parameter
    /// facts the lowering reads, copied once from its <see cref="Sem.FunctionFacts"/>, so that, as with
    /// <see cref="DirectEvalEntry"/>, no node of the library stays reachable from the compiler (reading (i)). From commit 3a
    /// (rows RS2 and FF5; answers 53b and 59b) it also holds three of its <see cref="Sem.EnvironmentFacts"/>, whether it is
    /// a holder (a function or arrow whose own <c>arguments</c> binding a block function's evaluation creates), and, for a
    /// block function named <c>arguments</c>, its Annex B alias's kind and holder (<see cref="ArgumentsAliasKind"/>). From
    /// commit 3c (rows FF1, FF4 and FF6) it also holds its strictness, whether its variable environment is separate and
    /// whether it is async or a generator, and (reading (t), answer 134a) the body declarations named like a parameter
    /// that get a binding of their own (<c>SeparateVariableName</c>). From commit 3e (rows FF3 and FF6; answers 140a and
    /// 141a) it also holds whether it has an arguments binding, whether its arguments object is needed and mapped, whether
    /// its <c>Function</c> scope declares a <c>var</c> named <c>arguments</c>, and whether it is an arrow. From commit
    /// 3f (row NE1; answers 131a, 132a and 148a) it also holds its named-evaluation answer: the name the model passes
    /// it at its site, or null, and whether a computed key names it at run time. From commit 3g (rows RS1 and FC1;
    /// answers 131a and 132a) it also holds its free names, each with the kind of its binding
    /// (<see cref="FreeNameKind"/>), and whether a named function expression's own name is used in its code, which the
    /// two off-by-default instruments read.
    /// </summary>
    internal sealed class FunctionParameterFacts(bool hasSimpleParameterList, string[] parameterNames, bool directEvalInParameters, bool directEvalInBody,
        bool directEvalOrWithWithin, bool createsArguments, ArgumentsAliasKind argumentsAlias, int argumentsAliasHolder,
        bool isStrict, bool hasSeparateVariableEnvironment, bool isAsync, bool isGenerator, SeparateVariableName[] separateVariableNames,
        bool hasArgumentsBinding, bool argumentsNeeded, bool argumentsMapped, bool declaresVarArguments, bool isArrow,
        string namedEvaluationName, bool namedEvaluationByKey, string[] freeNames, FreeNameKind[] freeNameKinds,
        bool functionNameReferenced)
    {
        internal bool HasSimpleParameterList { get; } = hasSimpleParameterList;

        internal string[] ParameterNames { get; } = parameterNames;

        // EnvironmentFacts.DirectEvalInParameters, DirectEvalInBody and DirectEvalOrWithWithin (commit 3a: M2, M3, M5).
        internal bool DirectEvalInParameters { get; } = directEvalInParameters;

        internal bool DirectEvalInBody { get; } = directEvalInBody;

        internal bool DirectEvalOrWithWithin { get; } = directEvalOrWithWithin;

        // A holder (commit 3a, design-3a 3.2's clause 2): a block function named `arguments` has this function or arrow as
        // its variable scope by answer 59b's walk, and the model's alias for it is a BlockFunctionAlias.
        internal bool CreatesArguments { get; } = createsArguments;

        // For a block function named `arguments` (amendment A-14): its alias kind, and its holder's node offset where the
        // kind is BlockFunctionAlias and the variable scope is a function's or an arrow's (-1 otherwise).
        internal ArgumentsAliasKind ArgumentsAlias { get; } = argumentsAlias;

        internal int ArgumentsAliasHolder { get; } = argumentsAliasHolder;

        // Rows FF1, FF4 and FF6 (commit 3c; design-3c 3.1 to 3.3): the function's FunctionFacts.IsStrict,
        // HasSeparateVariableEnvironment, IsAsync and IsGenerator, copied once.
        internal bool IsStrict { get; } = isStrict;

        internal bool HasSeparateVariableEnvironment { get; } = hasSeparateVariableEnvironment;

        internal bool IsAsync { get; } = isAsync;

        internal bool IsGenerator { get; } = isGenerator;

        // Rows FF4, DE2 and FF2 (commit 3c; reading (t), answer 134a): where HasSeparateVariableEnvironment holds, the body
        // var and top-level function declarations named like a parameter, each to get a binding of its own; empty otherwise.
        internal SeparateVariableName[] SeparateVariableNames { get; } = separateVariableNames;

        // Row FF3 (commit 3e; answer 141a): EnvironmentFacts.Arguments is not null (the function has the arguments binding
        // FunctionDeclarationInstantiation creates; an arrow never has one), ArgumentsNeeded and ArgumentsMapped, copied once.
        internal bool HasArgumentsBinding { get; } = hasArgumentsBinding;

        internal bool ArgumentsNeeded { get; } = argumentsNeeded;

        internal bool ArgumentsMapped { get; } = argumentsMapped;

        // Row FF3 (commit 3e): whether the function's Function scope declares a `var` named `arguments` (BindingKind.Var,
        // not lexical), read from the model's declarations as SeparateVariableNamesOf reads that scope.
        internal bool DeclaresVarArguments { get; } = declaresVarArguments;

        // Row FF3 (commit 3e; answer 141a): a `var arguments` of a sloppy function with a simple parameter list and an
        // arguments binding is that binding, which the body's hoisting initialises to the arguments object, so its
        // parameters keep their cells as for a mapped object (the scalar-parameter refusal).
        internal bool ArgumentsVarInCells => HasArgumentsBinding && !IsStrict && HasSimpleParameterList && DeclaresVarArguments;

        // Row FF6 (commit 3e): FunctionFacts.Kind is Arrow, copied once; the lowering's function-kind tests read it.
        internal bool IsArrow { get; } = isArrow;

        // Row NE1 (commit 3f; answers 131a, 132a and 148a): the model's NamedEvaluationName of the function's node, the
        // name its named evaluation passes it, and whether its NamedEvaluationKey is not null (a computed key's value
        // names it at run time), copied once; neither for a function no named evaluation reaches (a method, a getter, a
        // setter, a function with its own name, a function at no named-evaluation site).
        internal string NamedEvaluationName { get; } = namedEvaluationName;

        internal bool NamedEvaluationByKey { get; } = namedEvaluationByKey;

        // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): the model's FreeNames of the function's node, once each
        // in the source order of their first reference, each with the kind of its binding (FreeNamesOf), and its
        // EnvironmentFacts.FunctionNameReferenced (a named function expression's own name used in its code or nested
        // code), copied once; the deferral count and the capture check read them in place of a scan of their own.
        internal string[] FreeNames { get; } = freeNames;

        internal FreeNameKind[] FreeNameKinds { get; } = freeNameKinds;

        internal bool FunctionNameReferenced { get; } = functionNameReferenced;
    }

    /// <summary>
    /// A body <c>var</c> or top-level function declaration named like a parameter, in a function whose variable
    /// environment the model says is separate (milestone SJL-15.5, commit 3c; rows FF4, DE2 and FF2, reading (t), answer
    /// 134a): its binding is one of its own in the body, a <c>var</c>'s starting from the parameter's value and a function
    /// declaration's from undefined, then its function object (<c>IsFunction</c>: a function declaration of the name stands
    /// among them).
    /// </summary>
    internal readonly record struct SeparateVariableName(string Name, bool IsFunction);

    /// <summary>
    /// The model's Annex B alias answer for a block function named <c>arguments</c> (milestone SJL-15.5, commit 3a;
    /// amendment A-14; answer 53b): the binding its evaluation sets. From commit 3e (row AB1) also the kind of every block
    /// function's alias, of any name, which answers <c>Arguments</c> only for <c>arguments</c>.
    /// </summary>
    internal enum ArgumentsAliasKind
    {
        /// <summary>Not a block function named <c>arguments</c>.</summary>
        NotApplicable,

        /// <summary>A binding of its own (<c>BindingKind.BlockFunctionAlias</c>), which a holder's evaluation creates.</summary>
        BlockFunctionAlias,

        /// <summary>The function's arguments binding (<c>BindingKind.Arguments</c>).</summary>
        Arguments,

        /// <summary>An existing <c>var</c> or top-level function declaration of the name (<c>BindingKind.Var</c> or <c>Function</c>).</summary>
        VarOrFunction,

        /// <summary>No alias: Annex B does not admit the declaration (a parameter binds the name, a lexical conflict, a generator or async function, strict code).</summary>
        None,
    }

    /// <summary>
    /// The kind of a free name's binding (milestone SJL-15.5, commit 3g; rows RS1 and FC1; answers 131a and 132a), read
    /// from the model's answers: whether this compile holds a binding for the name is decided by it, as the lowering
    /// decides for a reference by its answer's kind.
    /// </summary>
    internal enum FreeNameKind : byte
    {
        /// <summary>
        /// The model's <c>Captured</c> holds the name's declaration: a binding of a scope of this compile.
        /// </summary>
        Static,

        /// <summary>
        /// No binding the unit declares: the run-time lookup, unless this compiler keeps the name's storage.
        /// </summary>
        Global,

        /// <summary>
        /// A binding eval code's caller holds: the model answers some reference of the name Inherited.
        /// </summary>
        Inherited,
    }

    /// <summary>
    /// The per-function facts map of one compile (milestone SJL-15.5, commit 2; row FF2): each function's parameter facts
    /// (<see cref="FunctionParameterFacts"/>, copied from its <see cref="Sem.FunctionFacts"/> and, from commit 3a, its
    /// <see cref="Sem.EnvironmentFacts"/> and the parse's compact facts, <paramref name="resolutions"/>) by the offset of its
    /// node, read once from the model beside the direct-eval map (the part J note's "map of the per-function facts"). A
    /// function here is a <see cref="Lib.FunctionNode"/> or a class's
    /// <see cref="Lib.StaticBlock"/>, the two nodes the bridge builds a compiled function of, at its node's offset; the
    /// program and a field initialiser, which the lowering compiles as no function of their own, are not held.
    /// </summary>
    /// <remarks>
    /// One pass over <see cref="Sem.SemanticModel.Functions"/>, and each read one lookup. A second function at one offset
    /// throws, as a function the map does not hold does in <see cref="FunctionFactsOf"/>: one function must never read
    /// another's facts. From commit 3c (row FF1) the same pass takes the program's strictness from its one
    /// <c>ProgramNode</c> entry (none, or a second, throws); and (rows FF4, DE2 and FF2, reading (t), answer 134a), where a
    /// function's variable environment is separate, its body declarations named like a parameter, read from its
    /// <c>Function</c> scope, which from commit 3d the one pass over the model's scopes (<see cref="MapScopeDeclarations"/>)
    /// keeps where it declares a name. From commit 3f (row NE1) the same pass copies each function's named-evaluation
    /// answer, two lookups per function. From commit 3g (rows RS1 and FC1; answers 131a and 132a) it copies each
    /// function's free names, each with the kind of its binding (<see cref="FreeNamesOf"/>), and whether a named
    /// function expression's own name is used, two more lookups and a property read per function.
    /// </remarks>
    /// <param name="model">The compile's semantic model.</param>
    /// <param name="resolutions">The parse's compact facts: the holders and the alias facts (commit 3a).</param>
    /// <param name="functionScopes">The <c>Function</c> scopes that declare a name, by their function's offset (commit 3d).</param>
    /// <param name="programIsStrict">The program's <c>FunctionFacts.IsStrict</c> (commit 3c, row FF1).</param>
    private static Dictionary<int, FunctionParameterFacts> MapFunctionFacts(Sem.SemanticModel model, ParseResolutions resolutions,
        Dictionary<int, Sem.Scope> functionScopes, out bool programIsStrict)
    {
        var functions = model.Functions;
        var map = new Dictionary<int, FunctionParameterFacts>(functions.Count);
        bool? programStrictness = null;
        foreach (var facts in functions)
        {
            // Row FF1 (commit 3c): the program's strictness, from its one entry.
            if (facts.Node is Lib.ProgramNode)
            {
                if (programStrictness != null)
                    throw new InvalidOperationException("Two programs in one semantic model: the program's strictness is read from its one entry.");

                programStrictness = facts.IsStrict;
                continue;
            }

            if (facts.Node is not (Lib.FunctionNode or Lib.StaticBlock))
                continue;

            var names = facts.ParameterNames;
            var parameterNames = new string[names.Count];
            for (var i = 0; i < parameterNames.Length; i++)
                parameterNames[i] = names[i];

            var offset = facts.Node.Span.Offset;
            var environment = model.EnvironmentOf(facts.Node);
            var alias = resolutions.ArgumentsAliases.TryGetValue(offset, out var aliasFacts) ? aliasFacts : (Kind: ArgumentsAliasKind.NotApplicable, Holder: -1);
            // Rows FF4, DE2 and FF2 (commit 3c; reading (t), answer 134a): the body declarations named like a parameter, read
            // from the model's Function scope only where the variable environment is separate; from commit 3d the scope the one
            // pass over the model's scopes kept, so that DE2's names are read once per compile.
            var separateVariableNames = Array.Empty<SeparateVariableName>();
            if (facts.HasSeparateVariableEnvironment && facts.Node is Lib.FunctionNode)
                separateVariableNames = SeparateVariableNamesOf(functionScopes, offset, parameterNames);

            // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): the function's free names, each with the kind of its
            // binding, copied once; the two instruments read them in place of their own scan.
            var (freeNames, freeNameKinds) = FreeNamesOf(model, facts.Node, resolutions.InheritedNames);

            // Rows FF3 and FF6 (commit 3e; answer 141a): the arguments binding's existence, need and mapping, the Function
            // scope's `var arguments`, and the arrow kind. Row NE1 (commit 3f; answers 131a, 132a and 148a): the
            // model's named-evaluation answer for the function's node.
            var functionFacts = new FunctionParameterFacts(facts.HasSimpleParameterList, parameterNames, environment.DirectEvalInParameters,
                environment.DirectEvalInBody, environment.DirectEvalOrWithWithin, resolutions.Holders.Contains(offset), alias.Kind, alias.Holder,
                facts.IsStrict, facts.HasSeparateVariableEnvironment, facts.IsAsync, facts.IsGenerator, separateVariableNames,
                environment.Arguments != null, environment.ArgumentsNeeded, environment.ArgumentsMapped,
                DeclaresVarArgumentsOf(functionScopes, offset), facts.Kind == Sem.FunctionKind.Arrow,
                model.NamedEvaluationName(facts.Node), model.NamedEvaluationKey(facts.Node) != null,
                freeNames, freeNameKinds, environment.FunctionNameReferenced);
            if (!map.TryAdd(offset, functionFacts))
                throw new InvalidOperationException("Two functions at one offset of the source: the per-function facts map is keyed by the offset of the function's node.");
        }

        programIsStrict = programStrictness ?? throw new InvalidOperationException("No program in the semantic model: the program's strictness is read from its one entry.");
        return map;
    }

    // Rows RS1 and FC1 (commit 3g): FreeNames in their order, each Static where Captured holds its declaration (one per
    // name, in FreeNames' order), else Inherited where the model answers some reference of the name Inherited (eval
    // code), else Global. Names only: no declaration of the library is kept. Never throws: the instruments must not
    // change an answer.
    private static (string[] Names, FreeNameKind[] Kinds) FreeNamesOf(Sem.SemanticModel model, Lib.SyntaxNode node, HashSet<string> inheritedNames)
    {
        var names = model.FreeNames(node);
        if (names.Count == 0)
            return (Array.Empty<string>(), Array.Empty<FreeNameKind>());

        var captured = model.Captured(node);
        var copy = new string[names.Count];
        var kinds = new FreeNameKind[names.Count];
        var next = 0;
        for (var i = 0; i < copy.Length; i++)
        {
            copy[i] = names[i];
            if (next < captured.Count && string.Equals(captured[next].Name, names[i], StringComparison.Ordinal))
            {
                kinds[i] = FreeNameKind.Static;
                next++;
            }
            else
            {
                kinds[i] = inheritedNames.Contains(names[i]) ? FreeNameKind.Inherited : FreeNameKind.Global;
            }
        }

        // Outside the model's documented order (never expected): mark each captured name Static by search.
        for (; next < captured.Count; next++)
        {
            var index = Array.IndexOf(copy, captured[next].Name);
            if (index >= 0)
                kinds[index] = FreeNameKind.Static;
        }

        return (copy, kinds);
    }

    /// <summary>
    /// One class's named-evaluation answer (milestone SJL-15.5, commit 3f; row NE1; answers 131a, 132a and 148a),
    /// copied once from the model: the name its named evaluation passes it
    /// (<see cref="Sem.SemanticModel.NamedEvaluationName"/>), or null, and whether a computed key's value names it at
    /// run time (<see cref="Sem.SemanticModel.NamedEvaluationKey"/> is not null). A function's answer is held in its
    /// <see cref="FunctionParameterFacts"/>.
    /// </summary>
    internal readonly record struct NamedEvaluationAnswer(string Name, bool ByKey);

    /// <summary>
    /// The class map of one compile (milestone SJL-15.5, commit 3f; row NE1; answers 131a, 132a and 148a): each class's
    /// <see cref="NamedEvaluationAnswer"/>, read from the model once, beside the per-function facts map, which holds
    /// each function's. A class is no function of the model, so the map is made in one pass over
    /// <see cref="Sem.SemanticModel.Scopes"/>: the model makes one <c>ClassBody</c> scope per class, whose node is the
    /// <see cref="Lib.ClassNode"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Keyed by the class's end</b>, the offset after its node's last character: the bridge starts a class after its
    /// last decorator but ends it at the class node's end, so the end is the one offset both sides share.
    /// </para>
    /// <para>
    /// A second class at one end throws, as a class the map does not hold does in <see cref="ClassNamedEvaluationOf"/>:
    /// one class must never read another's answer.
    /// </para>
    /// </remarks>
    /// <param name="model">The compile's semantic model.</param>
    private static Dictionary<int, NamedEvaluationAnswer> MapClassNamedEvaluations(Sem.SemanticModel model)
    {
        var map = new Dictionary<int, NamedEvaluationAnswer>();
        foreach (var scope in model.Scopes)
        {
            if (scope.Kind != Sem.ScopeKind.ClassBody || scope.Node is not Lib.ClassNode @class)
                continue;

            var end = @class.Span.Offset + @class.Span.Length;
            var answer = new NamedEvaluationAnswer(model.NamedEvaluationName(@class), model.NamedEvaluationKey(@class) != null);
            if (!map.TryAdd(end, answer))
                throw new InvalidOperationException("Two classes at one end of the source: the class map is keyed by the end of the class's node.");
        }

        return map;
    }

    // Rows FF4, DE2 and FF2 (commit 3c; reading (t), answer 134a): the var and top-level function declarations of a
    // function's Function scope (its var-scoped declarations, not lexical) whose name is one of its parameter names, one
    // per name in source order, IsFunction where any of them is a function declaration. From commit 3d the scopes are the
    // ones the one pass over the model's scopes kept, which declare a name (decision B8's rule), so a function whose
    // Function scope is not among them has none of these.
    private static SeparateVariableName[] SeparateVariableNamesOf(Dictionary<int, Sem.Scope> functionScopes, int offset, string[] parameterNames)
    {
        if (!functionScopes.TryGetValue(offset, out var bodyScope))
            return Array.Empty<SeparateVariableName>();

        List<SeparateVariableName> names = null;
        foreach (var declaration in bodyScope.Declarations)
        {
            if (declaration.IsLexical
                || declaration.Kind is not (Sem.BindingKind.Var or Sem.BindingKind.Function)
                || Array.IndexOf(parameterNames, declaration.Name) < 0)
                continue;

            names ??= new List<SeparateVariableName>();
            var isFunction = declaration.Kind == Sem.BindingKind.Function;
            var index = -1;
            for (var i = 0; i < names.Count; i++)
            {
                if (string.Equals(names[i].Name, declaration.Name, StringComparison.Ordinal))
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
                names.Add(new SeparateVariableName(declaration.Name, isFunction));
            else if (isFunction)
                names[index] = names[index] with { IsFunction = true };
        }

        return names == null ? Array.Empty<SeparateVariableName>() : names.ToArray();
    }

    // Row FF3 (commit 3e; answer 141a): whether a function's Function scope, as the one pass over the model's scopes kept
    // it, declares a `var` named `arguments` (BindingKind.Var, not lexical); a function whose scope declares no name has none.
    private static bool DeclaresVarArgumentsOf(Dictionary<int, Sem.Scope> functionScopes, int offset)
    {
        if (!functionScopes.TryGetValue(offset, out var bodyScope))
            return false;

        foreach (var declaration in bodyScope.Declarations)
        {
            if (!declaration.IsLexical
                && declaration.Kind == Sem.BindingKind.Var
                && string.Equals(declaration.Name, "arguments", StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    /// <summary>
    /// The declared names of one compile's scopes, as the lowering hoists them (milestone SJL-15.5, commit 3d; rows DE1, DE2
    /// and SC1): for each function body and class static block, each block (an <c>if</c> clause's implicit block among
    /// them) and each <c>switch</c> whose scope of the model declares a name, its list, by the offset of the scope's node, in
    /// one map per kind, so that offset alone is the key within a map. Values copied from the model (reading (i)).
    /// </summary>
    internal sealed class ScopeDeclarations
    {
        // The Function scopes of functions and the StaticBlock scopes, by the node's offset, a compiled function's key.
        internal Dictionary<int, IFastEnumerable<StringSpan>> Bodies { get; } = new();

        // The Block scopes: a block statement's, at its opening brace, and an if clause's function declaration's.
        internal Dictionary<int, IFastEnumerable<StringSpan>> Blocks { get; } = new();

        // The Switch scopes, by the switch statement's offset.
        internal Dictionary<int, IFastEnumerable<StringSpan>> Switches { get; } = new();

        // Row SC1 (commit 5b): of each Block scope, the names its let, const, using and class declarations bind, and the names
        // of the functions it declares; of each Switch scope, the former. They replace the lowering's walks of a block's and
        // a switch's statements for a block or switch lowered from the library's tree.
        internal Dictionary<int, HashSet<string>> BlockLexicalNames { get; } = new();

        internal Dictionary<int, HashSet<string>> BlockFunctionNames { get; } = new();

        internal Dictionary<int, HashSet<string>> SwitchLexicalNames { get; } = new();

        // Row SC1 (commits 6a and 6b): the same of each function's Function scope and static block's scope, by its offset: the names its body's let,
        // const, using and class declarations bind, and the names of the functions its body declares at its top level.
        internal Dictionary<int, HashSet<string>> BodyLexicalNames { get; } = new();

        internal Dictionary<int, HashSet<string>> BodyFunctionNames { get; } = new();

        // Row SC1 (commit 7a; answer 178a): the program's lexical names, and a module's *default* where the default export is
        // no function, which the prologue makes.
        internal HashSet<string> ProgramLexicalNames { get; set; }
    }

    /// <summary>
    /// The declarations the lowering hoists, read from the model once per compile (milestone SJL-15.5, commit 3d; rows DE1,
    /// DE2 and SC1), in place of the parser bridge's hoisting lists: one pass over <see cref="Sem.SemanticModel.Scopes"/>,
    /// taking by <see cref="Sem.Scope.Kind"/> the program's <c>Script</c> or <c>Module</c> scope, the <c>Function</c> scope
    /// of each function, and each <c>StaticBlock</c>, <c>Block</c> and <c>Switch</c> scope; the other kinds have no list.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>The list</b> of a scope is its <see cref="Sem.Scope.Declarations"/> in source order, made as the bridge makes its
    /// list from the same scope, so that the two are equal: an import binding and a module's <c>*default*</c> are left out;
    /// in a non-arrow function's <c>Function</c> scope a <c>var</c> or a top-level function named like a parameter, which
    /// is that parameter's binding, is left out, and from commit 3e (answer 140a) in any function's whose variable
    /// environment is not separate, an arrow's included; each name is kept once, at its first declaration; and a name is the
    /// source's span where the source spells it so there, the cooked name where it is escaped.
    /// </para>
    /// <para>
    /// <b>The keys.</b> A scope that declares no name has no entry (decision B8's rule), and a lookup that misses answers
    /// the empty list. One offset can hold scopes of several kinds (a function's name, parameter and body scopes; an
    /// <c>if</c> clause's block and its function's), so each kind has a map of its own. A second scope at one key of a
    /// map, a second program scope or none, and a <c>Function</c> or <c>StaticBlock</c> scope on another node than a
    /// function or a static block throw: one site must never read another's declarations.
    /// </para>
    /// </remarks>
    /// <param name="model">The compile's semantic model.</param>
    /// <param name="code">The compiled source, in whose string the model's offsets are.</param>
    /// <param name="programDeclarations">The program's list.</param>
    /// <param name="functionScopes">
    /// The <c>Function</c> scopes of functions that declare a name, by the function's offset, for the separate bindings
    /// (<see cref="MapFunctionFacts"/>, reading (t)); dropped when the constructor returns.
    /// </param>
    private static ScopeDeclarations MapScopeDeclarations(Sem.SemanticModel model, in StringSpan code,
        out IFastEnumerable<StringSpan> programDeclarations, out Dictionary<int, Sem.Scope> functionScopes)
    {
        var source = code.Source ?? string.Empty;
        var declarations = new ScopeDeclarations();
        IFastEnumerable<StringSpan> program = null;
        functionScopes = new Dictionary<int, Sem.Scope>();
        foreach (var scope in model.Scopes)
        {
            switch (scope.Kind)
            {
                case Sem.ScopeKind.Script or Sem.ScopeKind.Module:
                    if (program != null || scope.Node is not Lib.ProgramNode)
                        throw new InvalidOperationException("A second program scope in one semantic model, or one on another node than the program: the program's declarations are read from its one scope.");

                    program = DeclaredNamesOf(scope, null, source);
                    declarations.ProgramLexicalNames = NamesOf(scope, isFunction: false);
                    break;

                case Sem.ScopeKind.Function:
                    if (scope.Node is not Lib.FunctionNode function)
                        throw new InvalidOperationException("A Function scope on another node than a function: the compiler parses no dynamic function's goal.");

                    if (scope.Declarations.Count == 0)
                        break;

                    // A var or top-level function named like a parameter is that parameter's binding where the function's
                    // variable environment is not separate, an arrow's included (rows DE2 and FF4, commit 3e; answer 140a).
                    var bodyFacts = model.FactsOf(function);
                    AddDeclarations(declarations.Bodies, function.Span.Offset,
                        DeclaredNamesOf(scope, bodyFacts.HasSeparateVariableEnvironment ? null : bodyFacts.ParameterNames, source));
                    declarations.BodyLexicalNames[function.Span.Offset] = NamesOf(scope, isFunction: false);
                    declarations.BodyFunctionNames[function.Span.Offset] = NamesOf(scope, isFunction: true);
                    functionScopes[function.Span.Offset] = scope;
                    break;

                case Sem.ScopeKind.StaticBlock:
                    if (scope.Node is not Lib.StaticBlock)
                        throw new InvalidOperationException("A StaticBlock scope on another node than a class static block: its declarations are read by the static block's offset.");

                    if (scope.Declarations.Count > 0)
                    {
                        AddDeclarations(declarations.Bodies, scope.Node.Span.Offset, DeclaredNamesOf(scope, null, source));
                        declarations.BodyLexicalNames[scope.Node.Span.Offset] = NamesOf(scope, isFunction: false);
                        declarations.BodyFunctionNames[scope.Node.Span.Offset] = NamesOf(scope, isFunction: true);
                    }

                    break;

                case Sem.ScopeKind.Block:
                    if (scope.Declarations.Count > 0)
                    {
                        AddDeclarations(declarations.Blocks, scope.Node.Span.Offset, DeclaredNamesOf(scope, null, source));
                        declarations.BlockLexicalNames[scope.Node.Span.Offset] = NamesOf(scope, isFunction: false);
                        declarations.BlockFunctionNames[scope.Node.Span.Offset] = NamesOf(scope, isFunction: true);
                    }

                    break;

                case Sem.ScopeKind.Switch:
                    if (scope.Declarations.Count > 0)
                    {
                        AddDeclarations(declarations.Switches, scope.Node.Span.Offset, DeclaredNamesOf(scope, null, source));
                        declarations.SwitchLexicalNames[scope.Node.Span.Offset] = NamesOf(scope, isFunction: false);
                    }

                    break;
            }
        }

        programDeclarations = program ?? throw new InvalidOperationException("No program scope in the semantic model: the program's declarations are read from its one scope.");
        return declarations;
    }

    // Rows DE1 and DE2 (commit 3d): a second scope of one kind at one key throws: one site must never read another's
    // declarations.
    private static void AddDeclarations(Dictionary<int, IFastEnumerable<StringSpan>> map, int offset, IFastEnumerable<StringSpan> names)
    {
        if (!map.TryAdd(offset, names))
            throw new InvalidOperationException("Two scopes of one kind at one offset of the source: the lowering's declarations are keyed by the offset of the scope's node.");
    }

    // Rows DE1 and DE2 (commit 3d): one scope's list. Its declarations in source order, an import binding and a module's
    // *default* left out, a var or top-level function named like one of parameterNames (from commit 3e a function's whose
    // variable environment is not separate, else null) left out, each name once, at its first declaration; a name is the
    // source's span where the source spells it so there,
    // the cooked name where it is escaped. The empty list where none is left.
    private static IFastEnumerable<StringSpan> DeclaredNamesOf(Sem.Scope scope, IReadOnlyList<string> parameterNames, string source)
    {
        var list = new Sequence<StringSpan>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var declaration in scope.Declarations)
        {
            if (declaration.Kind is Sem.BindingKind.Import or Sem.BindingKind.ExportDefault)
                continue;
            if (parameterNames != null && !declaration.IsLexical && IsListedName(parameterNames, declaration.Name))
                continue;
            if (!seen.Add(declaration.Name))
                continue;

            var name = declaration.Name;
            var span = declaration.Node.Span;
            list.Add(span.Length == name.Length && string.CompareOrdinal(source, span.Offset, name, 0, name.Length) == 0
                ? new StringSpan(source, span.Offset, span.Length)
                : new StringSpan(name));
        }

        return list.Count == 0 ? Sequence<StringSpan>.Empty : list;
    }

    // Row SC1 (commits 5b and 7a): the names a program's, block's or switch's scope binds by a let, const, using or class declaration, or by a
    // function declaration, as the lowering's walks of its statements collected them.
    private static HashSet<string> NamesOf(Sem.Scope scope, bool isFunction)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var declaration in scope.Declarations)
        {
            var matches = isFunction
                ? declaration.Kind == Sem.BindingKind.Function
                : declaration.Kind is Sem.BindingKind.Let or Sem.BindingKind.Const or Sem.BindingKind.Using or Sem.BindingKind.AwaitUsing or Sem.BindingKind.Class
                    || declaration is { Kind: Sem.BindingKind.ExportDefault, Node: Lib.ExportDefaultDeclaration { Declaration: not Lib.FunctionDeclaration } };
            if (matches)
                names.Add(declaration.Name);
        }

        return names;
    }

    // Row SC1 (commits 5b and 6a): a Block, Switch or Function scope's names, by its node's offset; none where it declares no name.
    private static HashSet<string> NamesAt(Dictionary<int, HashSet<string>> map, int offset)
        => map != null && map.TryGetValue(offset, out var names) ? names : EmptyNames;

    private static readonly HashSet<string> EmptyNames = new(StringComparer.Ordinal);

    private static bool IsListedName(IReadOnlyList<string> names, string name)
    {
        foreach (var each in names)
        {
            if (string.Equals(each, name, StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    // Rows DE1 and DE2 (commit 3d; design-3d 3.1.5): the declarations a block hoists, read from the model, tested in this
    // order: a block the for-loop pass rebuilt when it renamed a head's binding has none, as before; the body of `function`
    // (the function whose scope is on top in VisitBlock, the walked arrow's, the function being created) has its function's
    // Function or StaticBlock scope's, by the function's offset; a per-iteration block of the pass has the loop's names with
    // its source body's Block scope's, composed as the pass composes them; any other block has its Block scope's, by its
    // offset. Null where a per-iteration block has no name, as its list was.
    private IFastEnumerable<StringSpan> DeclarationsOf(AstBlock block, AstFunctionExpression function)
    {
        if (IsRebuiltByForLoopPass(block))
            return Sequence<StringSpan>.Empty;

        if (function != null && ReferenceEquals(block, function.Body))
            return BodyDeclarationsOf(function);

        if (forLoopRecord != null && forLoopRecord.PerIterationBlocks.TryGetValue(block, out var perIteration))
        {
            return ForLoopPreparation.CombineHoisting(perIteration.LoopNames,
                perIteration.BodyOffset >= 0 ? BlockDeclarationsAt(perIteration.BodyOffset) : null);
        }

        return BlockDeclarationsAt(block.Start.Span.Offset);
    }

    // Rows DE1 and DE2 (commit 3d): a compiled function's body list, by the function's offset, the per-function facts map's
    // key; the empty list where its scope declares no name.
    private IFastEnumerable<StringSpan> BodyDeclarationsOf(AstFunctionExpression function)
        => DeclarationsAt(scopeDeclarations?.Bodies, function.Start.Span.Offset);

    // Rows DE1 and DE2 (commit 3d): a Block scope's list, by its node's offset.
    private IFastEnumerable<StringSpan> BlockDeclarationsAt(int offset) => DeclarationsAt(scopeDeclarations?.Blocks, offset);

    // Rows DE1 and SC1 (commit 3d): a Switch scope's list, by its node's offset.
    private IFastEnumerable<StringSpan> SwitchDeclarationsAt(int offset) => DeclarationsAt(scopeDeclarations?.Switches, offset);

    private static IFastEnumerable<StringSpan> DeclarationsAt(Dictionary<int, IFastEnumerable<StringSpan>> map, int offset)
        => map != null && map.TryGetValue(offset, out var names) ? names : Sequence<StringSpan>.Empty;

    // Commit 3d (design-3d 3.1.5): whether the for-loop pass rebuilt this block or switch statement when it renamed a head's
    // binding in a test or an update; such a node carries no list, so the lowering gives it none.
    private bool IsRebuiltByForLoopPass(AstNode node) => forLoopRecord != null && forLoopRecord.RebuiltNodes.Contains(node);

    // Row FF2 (commit 2): the parameter facts of a function, read once from the model. ParameterNames is the BoundNames of
    // the parameters in source order, a name bound twice listed twice, and not `arguments` unless a parameter is spelled
    // so: what the deleted walk over the parameter list collected.
    private bool HasSimpleParameterList(AstFunctionExpression function) => FunctionFactsOf(function).HasSimpleParameterList;

    private bool ParameterNamesContain(AstFunctionExpression function, in StringSpan name)
    {
        var value = name.Value;
        foreach (var parameterName in FunctionFactsOf(function).ParameterNames)
        {
            if (string.Equals(parameterName, value, StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    // Row RS3 (milestone SJL-15.5, commit 3b; design-3b 3.5 as amended, A-13 and A-14): the Script's Annex B alias names,
    // copied by the constructor from the parse's compact facts; read only outside the eval flag.
    private readonly string[] programAnnexBAliasNames;

    // Row RS1 (commit 3g; answer 132a): the same names in a set, built once beside the list and read only by
    // IsScriptAnnexBAliasName, so that a Global answer's test is one lookup; the list keeps their source order for the
    // bindings VisitProgram makes.
    private readonly HashSet<StringSpan> programAnnexBAliasNameSet;

    // Row RS3 (commit 3b; design-3b 3.5): whether a name is an Annex B alias the model gives a Script's block
    // function (row AB1). From commit 3e (answer 141a) VisitProgram makes each such alias's binding, as the global object's
    // property, from this list, in place of the parser bridge's list. A Global answer for a listed name keeps that storage,
    // as a host's argument name does. No compile under the eval flag (answer 114a: eval code, direct or indirect, and every
    // compile made while eval code runs) makes such a binding.
    // Row RS1 (commit 3g; answer 132a): the same test for a name, one lookup in the set in place of a scan of the list
    // (ordinal, as the scan's comparison was); the eval-flag guard first, as before. The instruments' lookup rule asks
    // it for a free name the model answers Global.
    private bool IsScriptAnnexBAliasName(in StringSpan name)
    {
        if (isDirectEvalCompilation || programAnnexBAliasNameSet == null)
            return false;

        return programAnnexBAliasNameSet.Contains(name);
    }

    // Row AB1 (commit 3e; answers 140a and 141a): each function's or arrow's Annex B entry names, by its node's offset
    // (MapAnnexBEntryNames), and the offsets of the functions that are the whole of an if clause, copied by the constructor
    // from the parse's compact facts.
    private readonly Dictionary<int, IFastEnumerable<StringSpan>> annexBEntryNames;

    private readonly HashSet<int> ifClauseFunctionOffsets;

    // Row AB1 (commit 6c): every block function's Annex B alias kind, by the offset of its function's node, copied as they are.
    private readonly Dictionary<int, ArgumentsAliasKind> annexBAliasKinds;

    // Row FF6 (commit 3e): whether a function is an arrow, read from its facts (FunctionFacts.Kind); false for none.
    private bool IsArrowOf(AstFunctionExpression function) => function != null && FunctionFactsOf(function).IsArrow;

    // Row AB1 (commit 3e; answers 140a and 141a): the names whose var binding a function's body makes at entry for its
    // block functions, from the model's aliases: each BlockFunctionAlias of its variable scope, and in an arrow `arguments`
    // where its alias is an existing var or function of the arrow; null where it has none.
    private IFastEnumerable<StringSpan> AnnexBEntryNamesOf(AstFunctionExpression function)
        => annexBEntryNames != null && annexBEntryNames.TryGetValue(function.Start.Span.Offset, out var names) ? names : null;

    // Row AB1 (commit 3e): the entry names as the lowering enumerates them, made once per compile.
    private static Dictionary<int, IFastEnumerable<StringSpan>> MapAnnexBEntryNames(ParseResolutions resolutions)
    {
        var map = new Dictionary<int, IFastEnumerable<StringSpan>>(resolutions.FunctionAnnexBAliasNames.Count);
        foreach (var (offset, names) in resolutions.FunctionAnnexBAliasNames)
        {
            var list = new Sequence<StringSpan>(names.Count);
            foreach (var name in names)
                list.Add(new StringSpan(name));

            map.Add(offset, list);
        }

        return map;
    }

    /// <summary>
    /// The name the model's named evaluation passes <paramref name="expression"/> at its site (milestone SJL-15.5,
    /// commit 3f; row NE1; answers 131a, 132a and 148a): for an anonymous function expression, arrow or class, the
    /// model's name, read from the per-function facts map or the class map; null for every other node and where the
    /// model passes none (a function or class with its own name, a parenthesised or compound target, a method, a
    /// getter, a setter). The site that holds the expression asks; one lookup, no scan of the model.
    /// </summary>
    private string NamedEvaluationNameOf(AstExpression expression) => expression switch
    {
        AstFunctionExpression { IsStatement: false } function => FunctionFactsOf(function).NamedEvaluationName,
        AstClassExpression @class => ClassNamedEvaluationOf(@class).Name,
        _ => null,
    };

    /// <summary>
    /// Whether the model's named evaluation passes <paramref name="expression"/> a name at its site (commit 3f; row
    /// NE1; answers 131a, 132a and 148a), by a name the source fixes or by a computed key's run-time value
    /// (<paramref name="byKey"/>); false, with <paramref name="byKey"/> false, for every node the model passes none.
    /// </summary>
    private bool IsNamedEvaluation(AstExpression expression, out bool byKey)
    {
        switch (expression)
        {
            case AstFunctionExpression { IsStatement: false } function:
                var facts = FunctionFactsOf(function);
                byKey = facts.NamedEvaluationByKey;
                return byKey || facts.NamedEvaluationName != null;

            case AstClassExpression @class:
                var answer = ClassNamedEvaluationOf(@class);
                byKey = answer.ByKey;
                return byKey || answer.Name != null;

            default:
                byKey = false;
                return false;
        }
    }

    // Row NE1 (commit 3f): a class the map does not hold, or two classes at one end, throws, as FunctionFactsOf does:
    // one class must never read another's answer. The key is the end of the class's End token, the class node's end.
    private NamedEvaluationAnswer ClassNamedEvaluationOf(AstClassExpression @class)
    {
        var key = @class.End.Span.Offset + @class.End.Span.Length;
        if (classNamedEvaluations != null && classNamedEvaluations.TryGetValue(key, out var answer))
            return answer;

        throw new InvalidOperationException("No class of the semantic model at the end of this class: the class map is keyed by the end of the class's node.");
    }

    // A function the map does not hold, or two functions at one offset, throws: one function must never read another's facts.
    private FunctionParameterFacts FunctionFactsOf(AstFunctionExpression function) => FunctionFactsAt(function.Start.Span.Offset);

    // Row SC1 (commit 5b): the same, by the offset of the function's node, which a function of the library's tree gives.
    private FunctionParameterFacts FunctionFactsAt(int key)
    {
        if (functionFactsByOffset != null && functionFactsByOffset.TryGetValue(key, out var facts))
            return facts;

        throw new InvalidOperationException("No function of the semantic model at the offset of this function: the per-function facts map is keyed by the offset of the function's node.");
    }
}
