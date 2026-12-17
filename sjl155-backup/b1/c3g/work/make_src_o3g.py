import hashlib, os, sys

# make_src_o3g.py <c3g folder>: o3g's source for the 4 declared paths of design-3g 3.0, from the o3f copies under
# read/o3f, written under src (open mode x). Each edit's old text is asserted found exactly the stated number of times
# and to hold no carriage return (the edited regions are LF lines; every other byte, BOM and CRLF lines included, is
# kept). Every new comment line is asserted at most 120 columns (no re-fill: the texts are wrapped by hand). Prints one
# line per file: edits, sha256.
root = sys.argv[1]
C = "Broiler.JS/Broiler.JavaScript.Compiler/"

CF = C + "Declarations/FastCompiler.CreateFunction.cs"
FC = C + "FastCompiler.cs"
MF = C + "Syntax/FastCompiler.ModelFacts.cs"
RS = C + "Syntax/FastCompiler.Resolutions.cs"

edits = {CF: [], FC: [], MF: [], RS: []}


def edit(path, old, new, count=1):
    edits[path].append((old, new, count))


# ---- ModelFacts.cs (design-3g 3.0 row 1, 3.1, 3.5 (c)) -------------------------------------------------------------
edit(MF, """    /// it at its site, or null, and whether a computed key names it at run time.
    /// </summary>
    internal sealed class FunctionParameterFacts(""", """    /// it at its site, or null, and whether a computed key names it at run time. From commit 3g (rows RS1 and FC1;
    /// answers 131a and 132a) it also holds its free names, each with the kind of its binding
    /// (<see cref="FreeNameKind"/>), and whether a named function expression's own name is used in its code, which the
    /// two off-by-default instruments read.
    /// </summary>
    internal sealed class FunctionParameterFacts(""")

edit(MF, """        string namedEvaluationName, bool namedEvaluationByKey)
    {
""", """        string namedEvaluationName, bool namedEvaluationByKey, string[] freeNames, FreeNameKind[] freeNameKinds,
        bool functionNameReferenced)
    {
""")

edit(MF, """        internal bool NamedEvaluationByKey { get; } = namedEvaluationByKey;
    }
""", """        internal bool NamedEvaluationByKey { get; } = namedEvaluationByKey;

        // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): the model's FreeNames of the function's node, once each
        // in the source order of their first reference, each with the kind of its binding (FreeNamesOf), and its
        // EnvironmentFacts.FunctionNameReferenced (a named function expression's own name used in its code or nested
        // code), copied once; the deferral count and the capture check read them in place of a scan of their own.
        internal string[] FreeNames { get; } = freeNames;

        internal FreeNameKind[] FreeNameKinds { get; } = freeNameKinds;

        internal bool FunctionNameReferenced { get; } = functionNameReferenced;
    }
""")

edit(MF, """        /// <summary>No alias: Annex B does not admit the declaration (a parameter binds the name, a lexical conflict, a generator or async function, strict code).</summary>
        None,
    }
""", """        /// <summary>No alias: Annex B does not admit the declaration (a parameter binds the name, a lexical conflict, a generator or async function, strict code).</summary>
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
""")

edit(MF, """    /// keeps where it declares a name. From commit 3f (row NE1) the same pass copies each function's named-evaluation
    /// answer, two lookups per function.
    /// </remarks>""", """    /// keeps where it declares a name. From commit 3f (row NE1) the same pass copies each function's named-evaluation
    /// answer, two lookups per function. From commit 3g (rows RS1 and FC1; answers 131a and 132a) it copies each
    /// function's free names, each with the kind of its binding (<see cref="FreeNamesOf"/>), and whether a named
    /// function expression's own name is used, two more lookups and a property read per function.
    /// </remarks>""")

edit(MF, """            // Rows FF3 and FF6 (commit 3e; answer 141a): the arguments binding's existence, need and mapping, the Function
""", """            // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): the function's free names, each with the kind of its
            // binding, copied once; the two instruments read them in place of their own scan.
            var (freeNames, freeNameKinds) = FreeNamesOf(model, facts.Node, resolutions.InheritedNames);

            // Rows FF3 and FF6 (commit 3e; answer 141a): the arguments binding's existence, need and mapping, the Function
""")

edit(MF, """                model.NamedEvaluationName(facts.Node), model.NamedEvaluationKey(facts.Node) != null);
""", """                model.NamedEvaluationName(facts.Node), model.NamedEvaluationKey(facts.Node) != null,
                freeNames, freeNameKinds, environment.FunctionNameReferenced);
""")

edit(MF, """        programIsStrict = programStrictness ?? throw new InvalidOperationException("No program in the semantic model: the program's strictness is read from its one entry.");
        return map;
    }
""", """        programIsStrict = programStrictness ?? throw new InvalidOperationException("No program in the semantic model: the program's strictness is read from its one entry.");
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
""")

edit(MF, """    private readonly string[] programAnnexBAliasNames;
""", """    private readonly string[] programAnnexBAliasNames;

    // Row RS1 (commit 3g; answer 132a): the same names in a set, built once beside the list and read only by
    // IsScriptAnnexBAliasName, so that a Global answer's test is one lookup; the list keeps their source order for the
    // bindings VisitProgram makes.
    private readonly HashSet<StringSpan> programAnnexBAliasNameSet;
""")

edit(MF, """    private bool IsScriptAnnexBAliasName(AstIdentifier identifier)
    {
        if (isDirectEvalCompilation || programAnnexBAliasNames == null)
            return false;

        foreach (var name in programAnnexBAliasNames)
        {
            if (identifier.Name.Equals(name))
                return true;
        }

        return false;
    }
""", """    private bool IsScriptAnnexBAliasName(AstIdentifier identifier) => IsScriptAnnexBAliasName(identifier.Name);

    // Row RS1 (commit 3g; answer 132a): the same test for a name, one lookup in the set in place of a scan of the list
    // (ordinal, as the scan's comparison was); the eval-flag guard first, as before. The instruments' lookup rule asks
    // it for a free name the model answers Global.
    private bool IsScriptAnnexBAliasName(in StringSpan name)
    {
        if (isDirectEvalCompilation || programAnnexBAliasNameSet == null)
            return false;

        return programAnnexBAliasNameSet.Contains(name);
    }
""")

# ---- Resolutions.cs (design-3g 3.0 row 2, 3.1, 3.5 (a)) ------------------------------------------------------------
edit(RS, """    // offset, sorted once. A miss, or a name that differs from the entry's, reads "no answer" (NameReferenceOf).
    private readonly NameReference[] nameReferences;
""", """    // offset; from commit 3g (row RS1; answer 132a) one entry per offset in a dictionary, made once. A miss, or a name
    // that differs from the entry's, reads "no answer" (NameReferenceOf).
    private readonly Dictionary<int, NameReference> nameReferences;
""")

edit(RS, """        // Commit 3b (A-1, A-2): every reference's answer, appended by the walk and sorted by offset after it.
        internal List<NameReference> NameReferenceList { get; } = new();

        internal NameReference[] NameReferences { get; set; } = [];
""", """        // Commit 3b (A-1, A-2): every reference's answer, appended by the walk and sorted by offset after it.
        // From commit 3g (row RS1; answer 132a) they are kept by offset in a dictionary after it, not sorted.
        internal List<NameReference> NameReferenceList { get; } = new();

        internal Dictionary<int, NameReference> NameReferences { get; set; } = new();
""")

edit(RS, """        internal HashSet<int> IfClauseFunctions { get; } = new();
    }
""", """        internal HashSet<int> IfClauseFunctions { get; } = new();

        // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): each name some reference of which the model answers
        // Inherited, directly or as a Dynamic answer's fallback (eval code's names its caller binds), so that a free
        // name's kind is the model's answer, never a reading of the goal.
        internal HashSet<string> InheritedNames { get; } = new(StringComparer.Ordinal);
    }
""")

edit(RS, """    /// clauses' functions are kept too (<see cref="MapAnnexBAlias"/>).
    /// </summary>
""", """    /// clauses' functions are kept too (<see cref="MapAnnexBAlias"/>). From commit 3g (rows RS1 and FC1; answers 131a
    /// and 132a) so are the names the model answers Inherited (<see cref="ParseResolutions.InheritedNames"/>), and the
    /// references' answers are kept in a dictionary by offset.
    /// </summary>
""")

edit(RS, """                resolutions.NameReferenceList.Add(NameReferenceFor(reference.Span.Offset, reference.Name, resolution));
            },
""", """                resolutions.NameReferenceList.Add(NameReferenceFor(reference.Span.Offset, reference.Name, resolution));
                // Rows RS1 and FC1 (commit 3g; answers 131a and 132a): a name the model answers Inherited, directly
                // or as a Dynamic answer's fallback.
                if (resolution.Kind == Sem.ResolutionKind.Inherited
                    || (resolution.Kind == Sem.ResolutionKind.Dynamic && resolution.Fallback?.Kind == Sem.ResolutionKind.Inherited))
                    resolutions.InheritedNames.Add(reference.Name);
            },
""")

edit(RS, """        resolutions.NameReferences = SortNameReferences(resolutions.NameReferenceList);
""", """        resolutions.NameReferences = MapNameReferences(resolutions.NameReferenceList);
""")

edit(RS, """    // Commit 3b (A-1, A-3): the answers sorted by offset once; a second answer at one offset throws, as 3a's map does for
    // its Dynamic answers (answer 74a).
    private static NameReference[] SortNameReferences(List<NameReference> list)
    {
        var sorted = list.ToArray();
        Array.Sort(sorted, static (a, b) => a.Offset.CompareTo(b.Offset));
        for (var i = 1; i < sorted.Length; i++)
        {
            if (sorted[i].Offset == sorted[i - 1].Offset)
                throw new InvalidOperationException("Two answers at one offset of the source: the name-reference map is keyed by the offset of the identifier.");
        }

        return sorted;
    }
""", """    // Commit 3b (A-1, A-3): the answers sorted by offset once; a second answer at one offset throws, as 3a's map does for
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
""")

edit(RS, """    /// The answer kept for <paramref name="identifier"/> (milestone SJL-15.5, commit 3b; design-3b 3.1 as amended, A-2): a
    /// binary search by its offset. A miss, or a name that differs from the entry's (a for-loop temporary at a real token's
    /// offset, an identifier no model reference holds), reads "no answer", and the caller keeps the base's behaviour; unlike
    /// 3a's lookup this never throws.
    /// </summary>
    private bool NameReferenceOf(AstIdentifier identifier, out NameReference reference)
    {
        var references = nameReferences;
        if (references != null)
        {
            var offset = identifier.Start.Span.Offset;
            int low = 0, high = references.Length - 1;
            while (low <= high)
            {
                var middle = low + ((high - low) >> 1);
                var candidate = references[middle];
                if (candidate.Offset == offset)
                {
                    if (string.Equals(candidate.Name, identifier.Name.Value, StringComparison.Ordinal))
                    {
                        reference = candidate;
                        return true;
                    }

                    break;
                }

                if (candidate.Offset < offset)
                    low = middle + 1;
                else
                    high = middle - 1;
            }
        }

        reference = default;
        return false;
    }
""", """    /// The answer kept for <paramref name="identifier"/> (milestone SJL-15.5, commit 3b; design-3b 3.1 as amended, A-2): a
    /// lookup by its offset, from commit 3g (row RS1; answer 132a) one dictionary read in place of a binary search. A
    /// miss, or a name that differs from the entry's (a for-loop temporary at a real token's offset, an identifier no
    /// model reference holds), reads "no answer", and the caller keeps the base's behaviour; unlike 3a's lookup this
    /// never throws. The name test stays ordinal.
    /// </summary>
    private bool NameReferenceOf(AstIdentifier identifier, out NameReference reference)
    {
        var references = nameReferences;
        if (references != null
            && references.TryGetValue(identifier.Start.Span.Offset, out var candidate)
            && identifier.Name.Equals(candidate.Name))
        {
            reference = candidate;
            return true;
        }

        reference = default;
        return false;
    }
""")

# ---- FastCompiler.cs (design-3g 3.0 row 3, 3.5 (c)) ----------------------------------------------------------------
edit(FC, """    // holds each function's eval facts (EnvironmentFacts), whether it is a holder, and a block function `arguments`'s
    // Annex B alias facts.
    private readonly Dictionary<int, FunctionParameterFacts> functionFactsByOffset;
""", """    // holds each function's eval facts (EnvironmentFacts), whether it is a holder, and a block function `arguments`'s
    // Annex B alias facts. From commit 3g (rows RS1 and FC1; answers 131a and 132a) it also holds each function's free
    // names, the kind of each one's binding and whether its own name is used, which the two off-by-default instruments
    // read.
    private readonly Dictionary<int, FunctionParameterFacts> functionFactsByOffset;
""")

edit(FC, """        programAnnexBAliasNames = resolutions.ScriptAnnexBAliasNames.ToArray();
""", """        programAnnexBAliasNames = resolutions.ScriptAnnexBAliasNames.ToArray();
        // Row RS1 (commit 3g; answer 132a): the same names in a set, which only the alias test reads; the list keeps
        // their source order for the bindings the program makes.
        programAnnexBAliasNameSet = new HashSet<StringSpan>(resolutions.ScriptAnnexBAliasNames.Count);
        foreach (var aliasName in resolutions.ScriptAnnexBAliasNames)
            programAnnexBAliasNameSet.Add(aliasName);
""")

# ---- CreateFunction.cs (design-3g 3.0 row 4, 3.2-3.4) --------------------------------------------------------------
edit(CF, """                RecordDeferrability(functionDeclaration, previousScope);
""", """                RecordDeferrability(facts, previousScope);
""")

edit(CF, """                    // captures as a miss.
                    if (FreeNameScan.Of(functionDeclaration).Dynamic)
""", """                    // captures as a miss. Rows RS1 and FC1 (commit 3g; answers 131a and 132a): such a
                    // body is the model's DirectEvalOrWithWithin, the fact the scalar-replacement plan
                    // above reads.
                    if (facts.DirectEvalOrWithWithin)
""")

edit(CF, """                            PredictCaptures(functionDeclaration, previousScope, cs));
""", """                            PredictCaptures(functionDeclaration, facts, previousScope, cs));
""")

edit(CF, """    /// cannot answer the question. <see cref="FreeNameScan"/> gives the names the body references
    /// and does not bind; whether each of them <em>costs</em> anything depends on where it
    /// resolves, and only the enclosing compiler scope knows that. A name that resolves to nothing
""", """    /// cannot answer the question. The model's free names (<see cref="FunctionParameterFacts.FreeNames"/>;
    /// rows RS1 and FC1, commit 3g, answers 131a and 132a) give the names the body references and
    /// does not bind; whether each of them <em>costs</em> anything depends on where it resolves: the
    /// model's kind of each says whether this compilation holds its binding
    /// (<see cref="TryResolveFreeName"/>), and the enclosing compiler scope, asked by name, which
    /// binding that is. A name that resolves to nothing
""")

edit(CF, """    /// afterwards rather than argued about now.
    /// </para>
    /// </remarks>
    private static void RecordDeferrability(AstFunctionExpression function, FastFunctionScope enclosing)
    {
        var scan = FreeNameScan.Of(function);
        if (scan.Dynamic)
        {
            CompilerSpecializationDiagnostics.RecordDeferralDecision(DeferralRefusal.Dynamic, scan.Free.Count, 0, 0, 0);
            return;
        }

        var bound = 0;
        var functionOwned = 0;
        var cellBacked = 0;
        foreach (var name in scan.Free)
        {
            if (enclosing == null || !enclosing.TryResolveBinding(name, out var binding))
                continue;
""", """    /// afterwards rather than argued about now. Two shapes fall outside that bound since commit 3g
    /// (answer 157a): an arrow's use of <c>this</c>, which is no name of the model's, is not charged
    /// as a capture of the enclosing <c>this</c>; and a closure in the test or update of a
    /// <c>const</c> or <c>using</c> loop head is looked up by its source name, which the loop
    /// rewrite has renamed.
    /// </para>
    /// </remarks>
    private void RecordDeferrability(FunctionParameterFacts facts, FastFunctionScope enclosing)
    {
        var names = facts.FreeNames;
        if (facts.DirectEvalOrWithWithin)
        {
            CompilerSpecializationDiagnostics.RecordDeferralDecision(DeferralRefusal.Dynamic, names.Length, 0, 0, 0);
            return;
        }

        var bound = 0;
        var functionOwned = 0;
        var cellBacked = 0;
        for (var i = 0; i < names.Length; i++)
        {
            if (!TryResolveFreeName(enclosing, names[i], facts.FreeNameKinds[i], out var binding))
                continue;
""")

edit(CF, """            cellBacked == 0 ? DeferralRefusal.CaptureFree : DeferralRefusal.CapturesEnclosingBinding,
            scan.Free.Count,
""", """            cellBacked == 0 ? DeferralRefusal.CaptureFree : DeferralRefusal.CapturesEnclosingBinding,
            names.Length,
""")

edit(CF, """    /// <b>The same two steps the deferral itself would run</b>, and no others:
    /// <see cref="FreeNameScan"/> for the names the body references and does not bind, then the
    /// enclosing scope for where each resolves. A name that resolves to nothing this compilation
""", """    /// <b>The same two steps the deferral itself would run</b>, and no others: the model's free
    /// names (<see cref="FunctionParameterFacts.FreeNames"/>; rows RS1 and FC1, commit 3g, answers
    /// 131a and 132a) for the names the body references and does not bind, then, for each the
    /// model's kind says this compilation holds a binding for (<see cref="TryResolveFreeName"/>), the
    /// enclosing scope for where it resolves. A name that resolves to nothing this compilation
""")

edit(CF, """    /// <b>A <see cref="FreeNameScan.Dynamic"/> body predicts nothing and is not counted</b>, because
    /// the mechanism refuses to defer it \u2014 a direct <c>eval</c>, a <c>with</c> or a <c>debugger</c>
    /// can reach a binding the text never names, so there is no set to be right about.
""", """    /// <b>A body whose <see cref="FunctionParameterFacts.DirectEvalOrWithWithin"/> holds predicts nothing and is
    /// not counted</b>, because the mechanism refuses to defer it \u2014 a direct <c>eval</c> or a <c>with</c> can
    /// reach a binding the text never names, so there is no set to be right about.
""")

edit(CF, """    private static List<BParameterExpression> PredictCaptures(
        AstFunctionExpression function,
        FastFunctionScope enclosing,
        FastFunctionScope own)
""", """    private List<BParameterExpression> PredictCaptures(
        AstFunctionExpression function,
        FunctionParameterFacts facts,
        FastFunctionScope enclosing,
        FastFunctionScope own)
""")

edit(CF, """        var scan = FreeNameScan.Of(function);
        if (scan.Dynamic)
            return captures;

        foreach (var name in scan.FreeInOrder)
        {
            if (!enclosing.TryResolveBinding(name, out var binding))
            {
""", """        if (facts.DirectEvalOrWithWithin)
            return captures;

        var names = facts.FreeNames;
        for (var i = 0; i < names.Length; i++)
        {
            var name = names[i];
            if (!TryResolveFreeName(enclosing, name, facts.FreeNameKinds[i], out var binding))
            {
""")

edit(CF, """        // The specification binds it inside the function, so FreeNameScan is right to leave it out
""", """        // The specification binds it inside the function, so the model is right to leave it out
""")

edit(CF, """        // Gated on SelfNameReferenced rather than on "has a name", because adding it
""", """        // Gated on the model's FunctionNameReferenced (rows RS1 and FC1; commit 3g, answers 131a
        // and 132a) rather than on "has a name", because adding it
""")

edit(CF, """        // mentions its own name is handed no cell for it. FreeNameScan gives the self-name its own
""", """        // mentions its own name is handed no cell for it. The model gives the self-name its own
""")

edit(CF, """            && scan.SelfNameReferenced
""", """            && facts.FunctionNameReferenced
""")

edit(CF, """        return captures;
    }

    private static int GetExpectedArgumentCount(""", """        return captures;
    }

    // Row RS1 (commit 3g; answers 131a and 132a): whether this compile holds a binding for a free name, by the model's
    // kind, as the lowering routes a reference: a Static or Inherited answer's binding is held, a Global answer's only
    // where the compiler keeps the name's storage (a host's argument name, a Script's Annex B alias), and `arguments`
    // always takes the lookup, as the lowering's own walk does. The binding is the lowering's (storage stays the
    // lowering's): the side-effect free lookup by name, never GetVariable, which would turn the tiering gate off for a
    // function it only asks about.
    private bool TryResolveFreeName(FastFunctionScope enclosing, string name, FreeNameKind kind, out FastFunctionScope.VariableScope binding)
    {
        binding = null;
        if (enclosing == null)
            return false;

        if (kind == FreeNameKind.Global && name != "arguments" && !GlobalNameHasStorage(name))
            return false;

        return enclosing.TryResolveBinding(name, out binding);
    }

    // Row RS1 (commit 3g): the Global answers whose storage this compiler keeps, by name, as GlobalAnswerHasStorage
    // tests a reference: a host's argument name and a Script's Annex B alias.
    private bool GlobalNameHasStorage(string name)
        => (hostArgumentNames != null && hostArgumentNames.Contains(name)) || IsScriptAnnexBAliasName(name);

    private static int GetExpectedArgumentCount(""")

# ---- apply ----------------------------------------------------------------------------------------------------------
paths = [p for p in open(os.path.join(root, "paths.txt")).read().split("\n") if p]
assert sorted(paths) == sorted(edits), paths
for p in paths:
    if os.path.exists(os.path.join(root, "src", p)):
        sys.exit("src exists: " + p)
out = {}
long_lines = []
for p in paths:
    text = open(os.path.join(root, "read/o3f", p), "rb").read().decode("utf-8")
    n = 0
    for old, new, count in edits[p]:
        assert "\r" not in old and "\r" not in new, (p, old[:60])
        found = text.count(old)
        assert found == count, (p, found, count, old[:80])
        old_lines = old.split("\n")
        for line in new.split("\n"):
            if line.strip().startswith(("//", "///")) and line not in old_lines and len(line) > 120:
                long_lines.append((p.split("/")[-1], len(line), line.strip()[:60]))
        text = text.replace(old, new)
        n += count
    out[p] = (text.encode("utf-8"), n)
for item in long_lines:
    print("LONG", *item)
assert not long_lines, len(long_lines)
for p in paths:
    dst = os.path.join(root, "src", p)
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    with open(dst, "xb") as f:
        f.write(out[p][0])
    print(p, "edits", out[p][1], hashlib.sha256(out[p][0]).hexdigest())
