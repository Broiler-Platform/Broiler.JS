using System;
using System.Collections.Generic;
using Broiler.JavaScript.Ast.Expressions;
using Lib = Broiler.ECMAScript.Syntax;
using Sem = Broiler.ECMAScript.Semantics;

namespace Broiler.JavaScript.Compiler;

partial class FastCompiler
{
    // Rows RS2 and FF5 (milestone SJL-15.5, commit 3a; answer 74a): the semantic model's Dynamic answers, read once per
    // compile by the typed walk over the shared tree (SharedTreeWalk) inside the parse (ParseProgram), kept by the
    // identifier's offset. Only what the lowering reads is kept, never a model object: the model is still dropped when the
    // constructor returns. References and bindings have a map each, since a reference and a binding can meet at one offset.
    private readonly Dictionary<int, ReferenceFacts> referenceFacts;
    private readonly Dictionary<int, ReferenceFacts> bindingFacts;

    // Rows RS1, RS2 and RS3 (milestone SJL-15.5, commit 3b; design-3b 3.1 and its amendment of 2026-12-15, A-1 and A-2): every
    // IdentifierReference's answer, of every kind, read by the same walk inside the parse and kept by the identifier's
    // offset; from commit 3g (row RS1; answer 132a) one entry per offset in a dictionary, made once. A miss, or a name
    // that differs from the entry's, reads "no answer" (NameReferenceOf).
    private readonly Dictionary<int, NameReference> nameReferences;

    /// <summary>
    /// One entry of a Dynamic answer (milestone SJL-15.5, commit 3a): the scope's kind, the offset of its node (the function
    /// or arrow for a <c>Function</c> or <c>Parameters</c> scope, the statement for a <c>With</c> scope) and the entry's own
    /// reason, derived by the model's documented rule (<see cref="EntryReason"/>).
    /// </summary>
    internal readonly record struct DynamicEntry(int FunctionOffset, Sem.ScopeKind Kind, Sem.DynamicReason Reason);

    /// <summary>
    /// What the lowering keeps of one Dynamic answer (milestone SJL-15.5, commit 3a; rows RS2 and FF5): the name, the
    /// innermost entry's reason (the model's <c>Resolution.Reason</c>), every entry innermost first, and the offset of the
    /// function whose <c>Parameters</c> scope binds the name where the answer's fallback is that scope (-1 otherwise).
    /// </summary>
    internal sealed class ReferenceFacts
    {
        internal ReferenceFacts(string name, Sem.DynamicReason innermost, DynamicEntry[] entries, int bindingFunctionOffset)
        {
            Name = name;
            Innermost = innermost;
            Entries = entries;
            BindingFunctionOffset = bindingFunctionOffset;
            foreach (var entry in entries)
            {
                if (entry.Reason == Sem.DynamicReason.SloppyDirectEval)
                    HasSloppyDirectEvalEntry = true;

                if (entry.Reason == Sem.DynamicReason.With)
                    WithEntryCount++;

                if (FirstLowered == null && entry.Reason != Sem.DynamicReason.With && !IsBindingFunctionsOwn(entry))
                    FirstLowered = entry;
            }
        }

        internal string Name { get; }

        internal Sem.DynamicReason Innermost { get; }

        internal bool InnermostIsWith => Innermost == Sem.DynamicReason.With;

        internal DynamicEntry[] Entries { get; }

        internal int BindingFunctionOffset { get; }

        // Some entry is a scope a sloppy direct eval may add to.
        internal bool HasSloppyDirectEvalEntry { get; }

        // How many entries are `with` objects: those that lie between the name and the binding its fallback gives.
        internal int WithEntryCount { get; }

        // The first entry 3a lowers: neither a With entry (the with lowering's) nor a SloppyDirectEval entry of the function
        // whose Parameters scope binds the name (that function's own body eval keeps the base's lowering); null if none.
        internal DynamicEntry? FirstLowered { get; }

        // A SloppyDirectEval entry of the function whose Parameters scope binds the name.
        internal bool IsBindingFunctionsOwn(DynamicEntry entry)
            => entry.Reason == Sem.DynamicReason.SloppyDirectEval && entry.FunctionOffset == BindingFunctionOffset;
    }

    /// <summary>
    /// The kind of a reference's answer (milestone SJL-15.5, commit 3b; rows RS1 to RS3): the model's
    /// <c>ResolutionKind</c>, copied, so that no model object is kept.
    /// </summary>
    internal enum NameReferenceKind
    {
        Static,
        Dynamic,
        Global,
        Inherited,
    }

    /// <summary>
    /// One reference's answer (milestone SJL-15.5, commit 3b; design-3b 3.1 as amended, A-2): its offset and name, its kind,
    /// the kind of its fallback where it is Dynamic (else its own kind), and whether some entry of a Dynamic answer is a
    /// <c>With</c> scope. A Dynamic answer's other facts are 3a's (<see cref="ReferenceFacts"/>), read where 3a reads them.
    /// </summary>
    internal readonly record struct NameReference(int Offset, string Name, NameReferenceKind Kind, NameReferenceKind FallbackKind, bool HasWithEntry);

    /// <summary>
    /// The compact facts the parse returns beside the program and the model when they are asked for (milestone SJL-15.5,
    /// commit 3a; ParseProgram's third element): the reference and binding maps of the Dynamic answers, the holders (each
    /// function or arrow whose own <c>arguments</c> binding a block function's evaluation creates) by the offset of their
    /// node, each block function named <c>arguments</c>'s alias kind and holder by the offset of its node, and whether eval
    /// code's own top level has such an alias. But for the join (<see cref="SharedJoin"/>), nothing here keeps a node, a scope
    /// or a declaration of the library.
    /// </summary>
    internal sealed class ParseResolutions
    {
        internal Dictionary<int, ReferenceFacts> References { get; } = new();

        internal Dictionary<int, ReferenceFacts> Bindings { get; } = new();

        internal HashSet<int> Holders { get; } = new();

        internal Dictionary<int, (ArgumentsAliasKind Kind, int Holder)> ArgumentsAliases { get; } = new();

        internal bool EvalLevelArgumentsAlias { get; set; }

        // Commit 3b (A-1, A-2): every reference's answer, appended by the walk and sorted by offset after it.
        // From commit 3g (row RS1; answer 132a) they are kept by offset in a dictionary after it, not sorted.
        internal List<NameReference> NameReferenceList { get; } = new();

        internal Dictionary<int, NameReference> NameReferences { get; set; } = new();

        // Commit 3b (design-3b 3.5; A-13): the name of each block function whose Annex B alias the model gives as a
        // BlockFunctionAlias of the Script's scope (59b's walk), the Script's alias names.
        internal List<string> ScriptAnnexBAliasNames { get; } = new();

        // Commit 3e (row AB1; answer 141a): every block function's alias kind, by the offset of its function's node.
        internal Dictionary<int, ArgumentsAliasKind> AnnexBAliasKinds { get; } = new();

        // Commit 3e (row AB1; answers 140a and 141a): each function's or arrow's Annex B entry names, by the offset of its
        // node: the name of each block function whose alias the model gives as a BlockFunctionAlias of that function's
        // variable scope (59b's walk), and `arguments` in an arrow also where its alias is an existing var or function of the
        // arrow; never `arguments` in a function that is not an arrow; each name once, in source order.
        internal Dictionary<int, List<string>> FunctionAnnexBAliasNames { get; } = new();

        internal HashSet<(int Function, string Name)> FunctionAnnexBAliasNameSet { get; } = new();

        // Commit 3e (row AB1; answer 141a): the offset of the function of each if clause that is a function declaration
        // (Declaration.IsIfClauseFunction).
        internal HashSet<int> IfClauseFunctions { get; } = new();

        // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): each name some reference of which the model answers
        // Inherited, directly or as a Dynamic answer's fallback (eval code's names its caller binds), so that a free
        // name's kind is the model's answer, never a reading of the goal.
        internal HashSet<string> InheritedNames { get; } = new(StringComparer.Ordinal);

        // Row SC1 (commit 4a; answers 132a and 164a): the join of the library's tree and the program the bridge built from it;
        // null where the two differ.
        internal SharedJoin SharedJoin { get; set; }
    }

    /// <summary>
    /// Reads the model's answers over <paramref name="tree"/> once (milestone SJL-15.5, commit 3a; design-3a 3.2 and its
    /// amendment of 2026-12-14, A-1, A-2 and A-14): run on the parse thread, inside the parse, so that only compact facts
    /// leave it. Each Dynamic answer of an IdentifierReference or a BindingIdentifier is kept with each entry's reason, and
    /// each block function named <c>arguments</c> with its alias kind and holder (answers 53b and 59b). From commit 3b (rows
    /// RS1 to RS3; design-3b 3.1 and 3.5 as amended, A-1, A-2 and A-13) every IdentifierReference's answer is also kept
    /// (<see cref="NameReference"/>), and the name of each block function the model gives the Script's Annex B alias. From
    /// commit 3e (row AB1) every block function's alias kind, each function's and arrow's Annex B entry names and the if
    /// clauses' functions are kept too (<see cref="MapAnnexBAlias"/>). From commit 3g (rows RS1 and FC1; answers 131a
    /// and 132a) so are the names the model answers Inherited (<see cref="ParseResolutions.InheritedNames"/>), and the
    /// references' answers are kept in a dictionary by offset.
    /// </summary>
    /// <remarks>
    /// The walk throws, refusing the compile, where the model and the lowering would disagree: two Dynamic answers at one
    /// offset; an entry whose scope is not a <c>With</c>, <c>Function</c> or <c>Parameters</c> scope; a derived
    /// <c>BlockFunction</c> entry of a name other than <c>arguments</c>; an innermost derived reason other than the
    /// model's; and a <c>BlockFunction</c> entry of a function that is not a holder (clause 1 outside clause 2). From commit
    /// 3b, two answers of any kind at one offset (answer 74a's throw on a collision, over every reference).
    /// </remarks>
    internal static ParseResolutions MapResolutions(Lib.ProgramNode tree, Sem.SemanticModel model)
    {
        var resolutions = new ParseResolutions();
        SharedTreeWalk.Visit(
            tree,
            reference =>
            {
                var resolution = model.Resolve(reference);
                Keep(resolutions.References, reference.Span.Offset, reference.Name, model, resolution);
                resolutions.NameReferenceList.Add(NameReferenceFor(reference.Span.Offset, reference.Name, resolution));
                // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): a name the model answers Inherited, directly
                // or as a Dynamic answer's fallback.
                if (resolution.Kind == Sem.ResolutionKind.Inherited
                    || (resolution.Kind == Sem.ResolutionKind.Dynamic && resolution.Fallback?.Kind == Sem.ResolutionKind.Inherited))
                    resolutions.InheritedNames.Add(reference.Name);
            },
            binding => Keep(resolutions.Bindings, binding.Span.Offset, binding.Name, model, model.Resolve(binding)),
            declaration => MapAnnexBAlias(resolutions, model, declaration));
        CheckBlockFunctionEntries(resolutions.References, resolutions.Holders);
        CheckBlockFunctionEntries(resolutions.Bindings, resolutions.Holders);
        resolutions.NameReferences = MapNameReferences(resolutions.NameReferenceList);
        return resolutions;
    }

    // Commit 3b (A-2): one reference's answer, the model's kinds copied.
    private static NameReference NameReferenceFor(int offset, string name, Sem.Resolution resolution)
    {
        var kind = KindOf(resolution.Kind);
        var fallbackKind = kind;
        var hasWithEntry = false;
        if (resolution.Kind == Sem.ResolutionKind.Dynamic)
        {
            if (resolution.Fallback is { } fallback)
                fallbackKind = KindOf(fallback.Kind);

            var scopes = resolution.DynamicScopes;
            for (var i = 0; i < scopes.Count && !hasWithEntry; i++)
                hasWithEntry = scopes[i].Kind == Sem.ScopeKind.With;
        }

        return new NameReference(offset, name, kind, fallbackKind, hasWithEntry);
    }

    private static NameReferenceKind KindOf(Sem.ResolutionKind kind) => kind switch
    {
        Sem.ResolutionKind.Static => NameReferenceKind.Static,
        Sem.ResolutionKind.Dynamic => NameReferenceKind.Dynamic,
        Sem.ResolutionKind.Global => NameReferenceKind.Global,
        Sem.ResolutionKind.Inherited => NameReferenceKind.Inherited,
        _ => throw new InvalidOperationException("A resolution of a kind the compiler does not know: the model and the lowering must not disagree on a reference's answer."),
    };

    // Commit 3b (A-1, A-3): the answers sorted by offset once; a second answer at one offset throws, as 3a's map does for
    // its Dynamic answers (answer 74a).
    // From commit 3g (row RS1; answer 132a) the answers are kept in a dictionary by offset in place of the sorted
    // array, made once after the walk, with the same refusal and the same message.
    private static Dictionary<int, NameReference> MapNameReferences(List<NameReference> list)
    {
        var map = new Dictionary<int, NameReference>(list.Count);
        foreach (var reference in list)
        {
            if (!map.TryAdd(reference.Offset, reference))
                throw new InvalidOperationException("Two answers at one offset of the source: the name-reference map is keyed by the offset of the identifier.");
        }

        return map;
    }

    /// <summary>
    /// The answer kept for <paramref name="identifier"/> (milestone SJL-15.5, commit 3b; design-3b 3.1 as amended, A-2): a
    /// lookup by its offset, from commit 3g (row RS1; answer 132a) one dictionary read in place of a binary search. A
    /// miss, or a name that differs from the entry's (a for-loop temporary at a real token's offset, an identifier no
    /// model reference holds), reads "no answer", and the caller keeps the base's behaviour; unlike 3a's lookup this
    /// never throws. The name test stays ordinal.
    /// </summary>
    private bool NameReferenceOf(NameUse identifier, out NameReference reference)
    {
        var references = nameReferences;
        if (references != null
            && references.TryGetValue(identifier.Offset, out var candidate)
            && identifier.Name.Equals(candidate.Name))
        {
            reference = candidate;
            return true;
        }

        reference = default;
        return false;
    }

    // Keeps a Dynamic answer, each entry with its derived reason; every other answer is not kept, so a miss reads "not
    // Dynamic" and the lowering does what commit 2 does.
    private static void Keep(Dictionary<int, ReferenceFacts> map, int offset, string name, Sem.SemanticModel model, Sem.Resolution resolution)
    {
        if (resolution.Kind != Sem.ResolutionKind.Dynamic)
            return;

        var scopes = resolution.DynamicScopes;
        var entries = new DynamicEntry[scopes.Count];
        for (var i = 0; i < entries.Length; i++)
            entries[i] = new DynamicEntry(scopes[i].Node.Span.Offset, scopes[i].Kind, EntryReason(model, scopes[i], name));

        if (entries.Length == 0 || resolution.Reason is not { } innermost || entries[0].Reason != innermost)
            throw new InvalidOperationException("The reason derived for the innermost entry of a dynamic answer for '" + name + "' differs from the semantic model's: the model and the lowering must not disagree on where a binding may appear.");

        var bindingFunction = resolution.Fallback is { Kind: Sem.ResolutionKind.Static, Scope: { Kind: Sem.ScopeKind.Parameters } bound }
            ? bound.Node.Span.Offset
            : -1;
        if (!map.TryAdd(offset, new ReferenceFacts(name, innermost, entries, bindingFunction)))
            throw new InvalidOperationException("Two dynamic answers at one offset of the source: the reference map is keyed by the offset of the identifier.");
    }

    /// <summary>
    /// Each entry's reason, as the model builds its entries (the documented rule of <c>DynamicReason</c> and of
    /// <c>Resolution.DynamicScopes</c>): a <c>With</c> scope's is <c>With</c>; a function's or arrow's <c>Function</c>
    /// scope is <c>SloppyDirectEval</c> where its body holds a sloppy direct eval, and its <c>Parameters</c> scope where its
    /// parameters do, or its body does and it has no parameter expressions (no separate variable environment); every other
    /// <c>Function</c> or <c>Parameters</c> entry is <c>BlockFunction</c>, which gains <c>arguments</c> alone.
    /// </summary>
    private static Sem.DynamicReason EntryReason(Sem.SemanticModel model, Sem.Scope entry, string name)
    {
        if (entry.Kind == Sem.ScopeKind.With)
            return Sem.DynamicReason.With;

        bool sloppyDirectEval;
        if (entry.Kind == Sem.ScopeKind.Function)
        {
            sloppyDirectEval = model.EnvironmentOf(entry.Node).DirectEvalInBody;
        }
        else if (entry.Kind == Sem.ScopeKind.Parameters)
        {
            var environment = model.EnvironmentOf(entry.Node);
            sloppyDirectEval = environment.DirectEvalInParameters
                || (environment.DirectEvalInBody && !model.FactsOf(entry.Node).HasParameterExpressions);
        }
        else
        {
            throw new InvalidOperationException("A dynamic answer for '" + name + "' has an entry that is not a with, function or parameters scope: no other scope may gain a binding at run time.");
        }

        if (sloppyDirectEval)
            return Sem.DynamicReason.SloppyDirectEval;

        if (name != "arguments")
            throw new InvalidOperationException("A dynamic answer for '" + name + "' has an entry that may gain only 'arguments': a block function's evaluation creates no other binding.");

        return Sem.DynamicReason.BlockFunction;
    }

    /// <summary>
    /// A block function's Annex B alias (milestone SJL-15.5, commits 3a, 3b and 3e; rows AB1 and RS2; amendment A-14, answers
    /// 53b, 59b, 140a and 141a): read once per FunctionDeclaration whose declaration the model calls a block function, from
    /// the model's <c>AnnexBAlias</c>, with its variable scope by answer 59b's walk. It keeps the alias's kind
    /// (<see cref="ParseResolutions.AnnexBAliasKinds"/>); for a block function named <c>arguments</c> its alias facts, as
    /// since commit 3a: a <c>BlockFunctionAlias</c> whose variable scope is a function's or an arrow's makes that function a
    /// holder (design-3a 3.2's clause 2), and one of eval code's top level is recorded; each <c>BlockFunctionAlias</c>'s
    /// name in its variable scope's entry list, the Script's (since commit 3b; a null variable scope counted as the
    /// Script's) or a function's or an arrow's, but <c>arguments</c> in a function that is not an arrow, whose alias is its
    /// arguments binding or its own holder binding; <c>arguments</c> in an arrow's list also where its alias is an existing
    /// var or function of the arrow; and an if clause's function by its offset (<c>Declaration.IsIfClauseFunction</c>).
    /// The bridge's own lists are not read (answer 53b).
    /// </summary>
    private static void MapAnnexBAlias(ParseResolutions resolutions, Sem.SemanticModel model, Lib.FunctionDeclaration statement)
    {
        var function = statement.Function;
        if (function.Name is not { } name || model.DeclarationOf(name) is not { IsBlockFunction: true } declaration)
            return;

        var offset = function.Span.Offset;
        var isArguments = name.Name == "arguments";
        if (declaration.IsIfClauseFunction)
            resolutions.IfClauseFunctions.Add(offset);

        var alias = model.AnnexBAlias(declaration);
        var kind = ArgumentsAliasKind.None;
        if (alias != null)
        {
            switch (alias.Kind)
            {
                case Sem.BindingKind.BlockFunctionAlias:
                    kind = ArgumentsAliasKind.BlockFunctionAlias;
                    break;
                case Sem.BindingKind.Arguments:
                    kind = ArgumentsAliasKind.Arguments;
                    break;
                case Sem.BindingKind.Var:
                case Sem.BindingKind.Function:
                    kind = ArgumentsAliasKind.VarOrFunction;
                    break;
                default:
                    if (isArguments)
                        throw new InvalidOperationException("A block function named 'arguments' has an Annex B alias that is neither its own, the arguments binding nor an existing var or function declaration.");
                    break;
            }
        }

        if (!resolutions.AnnexBAliasKinds.TryAdd(offset, kind))
            throw new InvalidOperationException("Two block functions at one offset of the source: the alias kinds are keyed by the offset of the function's node.");

        var holder = -1;
        if (kind == ArgumentsAliasKind.BlockFunctionAlias || (isArguments && kind == ArgumentsAliasKind.VarOrFunction))
        {
            var varScope = ArgumentsAliasVarScopeOf(model, model.ScopeOf(statement));
            var varScopeKind = varScope == null ? Sem.FunctionKind.Script : model.FactsOf(varScope.Node).Kind;
            if (kind == ArgumentsAliasKind.VarOrFunction)
            {
                // Row AB1 (commit 3e; answer 140a): `arguments` whose alias is an existing var or function of an arrow is in
                // the arrow's list, so that the arrow's body makes its own binding of the name, as the bridge's list did.
                if (varScopeKind == Sem.FunctionKind.Arrow)
                    AddAnnexBEntryName(resolutions, varScope.Node.Span.Offset, name.Name);
            }
            else if (varScopeKind == Sem.FunctionKind.Script)
            {
                resolutions.ScriptAnnexBAliasNames.Add(name.Name);
            }
            else if (varScopeKind == Sem.FunctionKind.EvalCode)
            {
                if (isArguments)
                    resolutions.EvalLevelArgumentsAlias = true;
            }
            else
            {
                if (isArguments)
                {
                    holder = varScope.Node.Span.Offset;
                    resolutions.Holders.Add(holder);
                }

                if (!isArguments || varScopeKind == Sem.FunctionKind.Arrow)
                    AddAnnexBEntryName(resolutions, varScope.Node.Span.Offset, name.Name);
            }
        }

        if (isArguments && !resolutions.ArgumentsAliases.TryAdd(offset, (kind, holder)))
            throw new InvalidOperationException("Two block functions at one offset of the source: the alias facts are keyed by the offset of the function's node.");
    }

    // Row AB1 (commit 3e): a name in a function's or an arrow's entry list, once, in source order.
    private static void AddAnnexBEntryName(ParseResolutions resolutions, int functionOffset, string name)
    {
        if (!resolutions.FunctionAnnexBAliasNameSet.Add((functionOffset, name)))
            return;

        if (!resolutions.FunctionAnnexBAliasNames.TryGetValue(functionOffset, out var names))
        {
            names = new List<string>();
            resolutions.FunctionAnnexBAliasNames.Add(functionOffset, names);
        }

        names.Add(name);
    }

    // Answer 59b's walk, a composition of public answers: from the block function's scope up ParentOf past Block, Catch,
    // Switch, For, With, ClassBody and FunctionName scopes to the first Function, Parameters, Script, Module or StaticBlock
    // scope (the internal DeclarationsWalk.AnnexBVarScope re-composed).
    private static Sem.Scope ArgumentsAliasVarScopeOf(Sem.SemanticModel model, Sem.Scope scope)
    {
        for (var current = scope; current != null; current = model.ParentOf(current))
        {
            if (current.Kind is Sem.ScopeKind.Function or Sem.ScopeKind.Parameters or Sem.ScopeKind.Script
                or Sem.ScopeKind.Module or Sem.ScopeKind.StaticBlock)
            {
                return current;
            }
        }

        return null;
    }

    // Clause 1 of design-3a 3.2, a cross-check: every BlockFunction entry names a holder's scope.
    private static void CheckBlockFunctionEntries(Dictionary<int, ReferenceFacts> map, HashSet<int> holders)
    {
        foreach (var facts in map.Values)
        {
            foreach (var entry in facts.Entries)
            {
                if (entry.Reason == Sem.DynamicReason.BlockFunction && !holders.Contains(entry.FunctionOffset))
                    throw new InvalidOperationException("A dynamic answer for 'arguments' names a function that no block function's alias makes a holder: the model and the lowering must not disagree on where the binding appears.");
            }
        }
    }

    /// <summary>
    /// The Dynamic answer kept for <paramref name="identifier"/>, by its offset, checked against its name (H-1): a for-loop
    /// temporary, whose name holds a ':' no identifier can, at a real token's offset is the lowering's own and misses; any
    /// other name that differs throws.
    /// </summary>
    private bool TryGetReferenceFacts(NameUse identifier, out ReferenceFacts facts)
    {
        var offset = identifier.Offset;
        var name = identifier.Name.Value;
        return TryGetFacts(referenceFacts, offset, name, out facts) || TryGetFacts(bindingFacts, offset, name, out facts);
    }

    private static bool TryGetFacts(Dictionary<int, ReferenceFacts> map, int offset, string name, out ReferenceFacts facts)
    {
        if (map == null || !map.TryGetValue(offset, out facts))
        {
            facts = null;
            return false;
        }

        if (string.Equals(facts.Name, name, StringComparison.Ordinal))
            return true;

        if (name != null && name.Contains(':', StringComparison.Ordinal))
        {
            facts = null;
            return false;
        }

        throw new InvalidOperationException("The identifier at this offset is not the one the reference map holds there: the map is keyed by the offset of the identifier.");
    }

    // M2's consistency check (design-3a 3.3): the eval-shadow boundaries a walk crossed must be among the model's
    // SloppyDirectEval entries (the binding function's own left out, and for `arguments` those before the first
    // BlockFunction entry, whose holder's own binding carries the rest; that chain is compared by CheckHolderChain only at
    // a reference whose first lowered entry is the holder's BlockFunction entry, so a holder with no such reference has its
    // chain uncompared); where the walk reached the binding itself rather than a shadow or a holder's binding already
    // made, they must be exactly those entries.
    private static void CheckCrossedBoundaries(ReferenceFacts facts, List<FastFunctionScope> crossed, bool complete)
    {
        var expected = new HashSet<int>();
        foreach (var entry in facts.Entries)
        {
            if (entry.Reason == Sem.DynamicReason.BlockFunction)
                break;

            if (entry.Reason != Sem.DynamicReason.SloppyDirectEval)
                continue;

            // The eval of the function whose parameter the name is may hide it only where the body has an environment of its
            // own, and is then crossed as that environment.
            if (!facts.IsBindingFunctionsOwn(entry)
                || crossed.Exists(boundary => boundary.IsBodyEnvironment && boundary.Function.Start.Span.Offset == entry.FunctionOffset))
            {
                expected.Add(entry.FunctionOffset);
            }
        }

        var seen = new HashSet<int>();
        foreach (var boundary in crossed)
        {
            var offset = boundary.Function.Start.Span.Offset;
            if (!expected.Contains(offset))
                throw new InvalidOperationException("A reference to '" + facts.Name + "' crosses an eval-shadow boundary the semantic model does not name: the model and the lowering must not disagree on where a direct eval's var may land.");

            seen.Add(offset);
        }

        if (complete && seen.Count != expected.Count)
            throw new InvalidOperationException("A reference to '" + facts.Name + "' does not cross every eval-shadow boundary the semantic model names: the model and the lowering must not disagree on where a direct eval's var may land.");
    }

    // Row RS2 (commit 3a; design-3a 3.3 and 3.5 item 5): the binding 3a reads or writes an `arguments` reference through,
    // chosen by the first entry 3a lowers: a BlockFunction entry's holder's own binding, or for an arrow's SloppyDirectEval
    // entry the eval shadow at that boundary, chained outward; with no such entry, the binding function's own binding where
    // that function is a holder. False where the answer is not Dynamic, has neither, or the chain has no outer binding to
    // forward to: the base's lowering then stays.
    private bool TryGetArgumentsRoute(NameUse identifier, out ReferenceFacts facts, out FastFunctionScope.VariableScope binding)
    {
        binding = null;
        if (!TryGetReferenceFacts(identifier, out facts))
            return false;

        // A function with parameter expressions whose own body holds both the block function and a sloppy direct eval: its
        // Function entry's reason is the eval's, and as the binding function's own it is no first lowered entry, but the
        // function is a holder all the same and its body's binding is the one the name reaches.
        if (facts.FirstLowered is not { } first)
            return TryGetCreatedArguments(facts.BindingFunctionOffset, out binding, out _);

        if (first.Reason == Sem.DynamicReason.BlockFunction)
        {
            if (!TryGetCreatedArguments(first.FunctionOffset, out binding, out var holderBody))
                return false;

            CheckHolderChain(facts, holderBody);
            return true;
        }

        binding = ArgumentsChain(scope.Top, facts, out _);
        return binding != null;
    }

    // The holder's own `arguments` binding (design-3a 3.5 item 1) for a reference inside the holder whose node is at
    // <paramref name="holderOffset"/>: the binding its body scope made, and that body scope.
    private bool TryGetCreatedArguments(int holderOffset, out FastFunctionScope.VariableScope binding, out FastFunctionScope holderBody)
    {
        for (var current = scope.Top; current != null; current = current.Parent)
        {
            if (current.CreatedArguments != null && current.Function != null && current.Function.Start.Span.Offset == holderOffset)
            {
                binding = current.CreatedArguments;
                holderBody = current;
                return true;
            }
        }

        binding = null;
        holderBody = null;
        return false;
    }

    // The holder chain's consistency check (design-3a 3.5 item 2 and section 11 risk 3), at a reference whose first lowered
    // entry is a holder's BlockFunction entry: the arrow eval-shadow boundaries the holder's chain crossed (recorded by
    // CreateHolderArguments on its body scope) must be among the reference's SloppyDirectEval entries after that entry, up
    // to the next BlockFunction entry (another holder, whose binding ends the chain; the rest is compared at that holder's
    // own BlockFunction-first references, if it has any), With entries skipped and the binding function's own left out;
    // where the chain reached a binding rather than a shadow or a holder's binding already made, they must be exactly those
    // entries. A chain that found no outer binding is not compared, as ArgumentsChain does not compare M2's walk there.
    private static void CheckHolderChain(ReferenceFacts facts, FastFunctionScope holderBody)
    {
        if (holderBody.CreatedArgumentsChainEnd == FastFunctionScope.ArgumentsChainEnd.None)
            return;

        var expected = new HashSet<int>();
        var pastHolder = false;
        foreach (var entry in facts.Entries)
        {
            if (entry.Reason == Sem.DynamicReason.BlockFunction)
            {
                if (pastHolder)
                    break;

                pastHolder = true;
                continue;
            }

            if (pastHolder && entry.Reason == Sem.DynamicReason.SloppyDirectEval && !facts.IsBindingFunctionsOwn(entry))
                expected.Add(entry.FunctionOffset);
        }

        var seen = new HashSet<int>();
        foreach (var offset in holderBody.CreatedArgumentsCrossed)
        {
            if (!expected.Contains(offset))
                throw new InvalidOperationException("A reference to '" + facts.Name + "' in a holder reads a binding whose chain crosses an eval-shadow boundary the semantic model does not name: the model and the lowering must not disagree on where a direct eval's var may land.");

            seen.Add(offset);
        }

        if (holderBody.CreatedArgumentsChainEnd == FastFunctionScope.ArgumentsChainEnd.Complete && seen.Count != expected.Count)
            throw new InvalidOperationException("A reference to '" + facts.Name + "' in a holder reads a binding whose chain does not cross every eval-shadow boundary the semantic model names: the model and the lowering must not disagree on where a direct eval's var may land.");
    }

    // At a block function named `arguments` whose alias makes the function being compiled a holder (amendment A-14): that
    // holder's own binding. The holder is scope.Top's function, whose node must be at the offset the facts give; a mismatch
    // throws, as a miss of the per-function map does.
    private FastFunctionScope.VariableScope CreatedArgumentsOf(int holderOffset)
    {
        var holder = scope.Top.Function;
        if (holder != null && holder.Start.Span.Offset == holderOffset)
        {
            for (var current = scope.Top; current != null && current.Function == holder; current = current.Parent)
            {
                if (current.CreatedArguments != null)
                    return current.CreatedArguments;
            }
        }

        throw new InvalidOperationException("No holder's own arguments binding for this block function: the alias facts name a holder the lowering is not compiling.");
    }

    /// <summary>
    /// The binding an <c>arguments</c> chain forwards to, walking outward from <paramref name="start"/> (design-3a 3.3 and
    /// 3.5 item 2, as amended by the second amendment's 4.3): an eval shadow or a holder's own binding met on the way; an
    /// ordinary binding of <c>arguments</c> (a program-level or eval-level declaration, case (iii), forwarded by the base's
    /// rule for a global-object-backed binding); at the first non-arrow function, its materialised binding; at a Script's
    /// program root the binding it holds of the name, which from commit 3e (row FF3, answer 141a) is never an arguments
    /// object, a Script having none (a root given host argument names keeps its object, which the chain never takes),
    /// and at eval code's top level nothing but an eval-level binding. Each arrow eval-shadow boundary crossed on the
    /// way gets its shadow of
    /// <c>arguments</c>, chained outermost first. Where nothing lies outward, null; nothing here calls
    /// <c>MaterializeArgumentsBinding</c> where the root scope has no function.
    /// </summary>
    private FastFunctionScope.VariableScope ArgumentsChain(FastFunctionScope start, ReferenceFacts facts, out bool isGlobal)
        => ArgumentsChain(start, facts, out isGlobal, out _, out _);

    // ArgumentsChain, also handing back the arrow eval-shadow boundaries the walk crossed, in walk order, and how it ended:
    // at no outer binding (None), at an eval shadow or a holder's binding already made (Partial), or at any other binding
    // (Complete). CreateHolderArguments records both for the holder chain's consistency check (CheckHolderChain).
    private FastFunctionScope.VariableScope ArgumentsChain(FastFunctionScope start, ReferenceFacts facts, out bool isGlobal,
        out List<FastFunctionScope> crossedBoundaries, out FastFunctionScope.ArgumentsChainEnd chainEnd)
    {
        isGlobal = false;
        var crossed = new List<FastFunctionScope>();
        crossedBoundaries = crossed;
        chainEnd = FastFunctionScope.ArgumentsChainEnd.None;
        FastFunctionScope.VariableScope outer = null;
        var outerIsGlobal = false;
        for (var current = start; current != null; current = current.Parent)
        {
            if (current.TryGetOwnVariable("arguments", out var own) && own.Variable != null)
            {
                if (own.IsEvalShadow)
                {
                    outer = own;
                    break;
                }

                // Row FF3 (commit 3e; answer 141a): a root the compiler was given host argument names for (a module
                // wrapper compiled as a Script) keeps its arguments object, which is no binding the model names: the
                // chain never takes it, and an arrow reads it by its own static lookup, as before this commit.
                if (current.Function == null && current.Parent == null && !isDirectEvalCompilation && hostArgumentNames != null)
                    break;

                // Row FF3 (commit 3e; answer 141a): any other Script's program root makes no arguments object, so a
                // binding of the name there is one the model names (a var or an Annex B alias), which the chain
                // forwards to.
                outer = own;
                outerIsGlobal = current.Function == null
                    && !own.IsLexical
                    && !(isDirectEvalCompilation && usesDirectEvalLocalVarEnvironment);
                break;
            }

            if (current.IsEvalShadowBoundary && IsArrowOf(current.Function))
                crossed.Add(current);

            if (ReferenceEquals(current, current.RootScope))
            {
                if (current.Function != null)
                    outer = MaterializeArgumentsBinding();

                break;
            }
        }

        if (outer == null)
            return null;

        chainEnd = outer.IsEvalShadow ? FastFunctionScope.ArgumentsChainEnd.Partial : FastFunctionScope.ArgumentsChainEnd.Complete;
        if (facts != null)
            CheckCrossedBoundaries(facts, crossed, complete: !outer.IsEvalShadow);

        var next = outer;
        var nextIsGlobal = outerIsGlobal;
        for (var i = crossed.Count - 1; i >= 0; i--)
        {
            next = crossed[i].CreateEvalShadow("arguments", next.Variable, nextIsGlobal);
            nextIsGlobal = false;
        }

        isGlobal = nextIsGlobal;
        return next;
    }

    /// <summary>
    /// Makes a holder's own <c>arguments</c> binding in its body scope (design-3a 3.5 items 1 and 2; K14, row RS2
    /// BlockFunction): an eval shadow of <c>arguments</c> that forwards reads and writes to the binding the model's next
    /// entry outward names until the block function's evaluation sets it. For an arrow whose parameters hold a direct eval
    /// the chain starts at the arrow itself, so its parameter-level eval shadow of <c>arguments</c> is made (or reused) and
    /// is the outer; for any other arrow it starts outside the arrow, so a holder that is its own eval boundary has
    /// one binding; a non-arrow holder's outer is its own parameters' materialised binding. The boundaries the chain crossed
    /// and how it ended are recorded on the body scope for the holder chain's consistency check (design-3a 3.5 item 2).
    /// </summary>
    private FastFunctionScope.VariableScope CreateHolderArguments(FastFunctionScope bodyScope, FastFunctionScope holderScope)
    {
        var holder = holderScope.Function;
        var start = IsArrowOf(holder) && !FunctionFactsOf(holder).DirectEvalInParameters ? holderScope.Parent : holderScope;
        var outer = ArgumentsChain(start, null, out var outerIsGlobal, out var crossed, out var chainEnd);
        var crossedOffsets = new int[crossed.Count];
        for (var i = 0; i < crossedOffsets.Length; i++)
            crossedOffsets[i] = crossed[i].Function.Start.Span.Offset;

        bodyScope.CreatedArgumentsCrossed = crossedOffsets;
        bodyScope.CreatedArgumentsChainEnd = chainEnd;
        return bodyScope.CreateCreatedArguments(outer?.Variable, outerIsGlobal);
    }

    // Commit 3a (77a; design-3a 3.6): whether a function's frame-pop try holds its tail calls, so that the bindings its frame
    // carries stay visible to eval code nested in it while a callee runs: sloppy code whose model says a direct eval or a
    // `with` stands within it, and that is a holder, or an arrow whose own body's direct eval now declares into its frame
    // (rule (b)). Generator and async bodies have no frame-pop try. Row FF6 (commits 3c and 3e): the kinds are the model's.
    private static bool HoldsFrameBindings(FunctionParameterFacts facts)
        => facts != null
            && !facts.IsGenerator
            && !facts.IsAsync
            && facts.DirectEvalOrWithWithin
            && (facts.CreatesArguments || (facts.IsArrow && facts.DirectEvalInBody));
}
