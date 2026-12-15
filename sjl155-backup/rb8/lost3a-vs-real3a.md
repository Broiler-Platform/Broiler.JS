# SJL-15.5 B-1 redo, stage RB-8 (paper): design-3b's assumptions about 3a, read against the real commit 3a

## 0. What this is

- Written 2026-12-15 (date -u read 02:15:00Z before writing), stage RB-8, reader "lost3a-vs-real3a", paper only.
  Nothing was built, launched, committed, pushed or fetched; no dotnet, node or v13 script ran. Git use was read-only
  (`GIT_OPTIONAL_LOCKS=0`; `git show`, `git grep`, `git diff --stat`, `git log`) on `/home/user/js-sjl155`.
- Texts read: design-3b `rb2c/design-3b.md` (b78c9cae; `rb2c/MANIFEST.sha256` dfc86489 checked, all OK; never
  edited), its snippets, expected files, allow draft and probes; design-3a `rb2b/design-3a.md` (1777c696) with the
  amendments `rb6a/design-3a-amendment-2026-12-14.md` (dddcaf31), `-117a.md` (1226fca1), `-124a.md` (9a1bf750), the
  123a record (70d0e25c), the SI-2 mapping (4502a5a4), the rb6b2 corrections (50358184), `-125a.md` (1b5d3f24) and its
  correction-1 (03eacc6c), `rb6a/scan-sp33.md`; the records file (answers 74a, 76a, 77a, 79a, 82a, 83a, 87a-90a, 98a,
  101a-104a, 114a, 117a-125a; rulings (xl)-(lviii)); `plan.md`; `rb7-wf-output.md` next_stage_facts; commit 3a's gated
  records `b1/c3a-r` (and `b1/c2r`, `ref`) step d snippet outputs, probes and e-step rows.
- Code: commit 3a `5f29310f` (o3a-r4), R2 `52425115` (docs only; outside docs/ its tree equals 3a's), the base
  `783e5759` for design-3b's own anchors. Tags: [code] read at 5f29310f; [records]; [observed] a gated row of
  b1/c3a-r; [inference].
- What design-3b assumed about 3a: it says it was written "over the redone 3a (`rb2b/design-3a.md`)" with code read at
  `783e5759`; its mechanisms (M1-M8, the B-1c2s fix, `IsHostArgumentName`, `TryGetStorageByKind`,
  `programAnnexBAliasNames`, the inherited-arguments plan) come from the lost c3b2 source, written over the lost 3a
  `efc1ecee`. Its "3a (previous)" column was inferred from the base code plus design-3a as it stood on 2026-12-11,
  before RB-6's amendments (117a, 121a-125a) and before any 3a run.

## 1. The headline

1. **design-3b's "3a (previous)" column: 25 of 27 cells hold byte for byte** [observed: b1/c3a-r/d/snippets, equal
   to `$REF` and c2r for all 27]. The one failed inference is `3b-10` (119a); `c3b3-09`'s two open fields are now
   observed (`2:2:1`). `3b-14`'s medium inference (`object`) holds, so the designed-move count stays **3**.
2. **3b-10 re-derived** (119a): 3a prints `6:function:true:function:function` (= node, edition, `$REF`, c2r). The
   design's 3b value `5:number:false:number:number` rested on the same failed reading: site (a) gives `f++` and
   `delete f` the walk's property-backed alias binding, whose read and write go through the JSContext indexer that
   checks the direct-eval binding first (the B-1c2s writer's own narrowing, records L560ff), and whose `delete` ends at
   `DeleteIdentifier` (VisitUnaryExpression L104, L108 [code]). **3b predicted `6:function:true:function:function`,
   unmoved** [inference]. R-3b-8's "latent shape, off the edition, kept at 3a's lowering" is withdrawn; the message
   draft's "update and delete forms ... which keep commit 3a's lowering" sentence goes.
3. **c3b3-09 re-derived** (119a): `2:2:1` at `$REF`, c2r, c3a and c3a-r; 3b predicted `2:2:1`, unmoved [inference:
   field 2 is direct eval code's Inherited answer, the base walk; field 3 is indirect eval code's Global answer, no
   storage under the eval flag, the run-time lookup as at 3a]. Field 3 is off the edition (node `2`) at the
   reference already.
4. **Where real 3a differs from what design-3b's mechanisms assumed**: the tree never leaves the parse thread (the map
   must be built inside `MapResolutions`); 3a keeps two maps (references and bindings) with a throwing name check;
   3a already keeps every Dynamic answer's `With` entries and lowers them for `arguments`; M2's consistency check is
   already 3a's; 123a changed the `with` fallback overlay; 124a replaced the tail-call hold; 114a widened the eval
   flag's reach; and a new reach: 3b's dispatch at the arrow-`arguments` branches bypasses the root's materialised
   `arguments` (R-3a-5/R-3a-8 case (ii)).
5. **Owner-reserved**: one item only (L3A-03, a reading of c3b3-09's observed field 3 as R-3b-12's cause); recommended
   record-only. Everything else is a session point with its alternative.

## 2. Items

Status: holds / moved (same text, other lines) / changed (assumption fails or is incomplete) / gone (the 3a code or
3b step it named no longer exists) / new (a 3a fact design-3b could not know) / conflict (a 3b mechanism and real 3a
cannot both stand as written).

### A. The "3a (previous)" column and the residuals it fed

**L3A-01 `3b-10` (design-3b 7.3 L547, 5 R-3b-8 L448, 11 message) - changed.**
Assumed: 3a `5:number:false:number:number` [inference, "B-1c2s review CS4: 3a and c3b3"], 3b the same, a DIAG kept
wrong answer. At 3a [observed]: `6:function:true:function:function` (sha256 0503eee8 in b1/c3a-r/d/rows.tsv), equal to
`$REF`, c2r, node and the edition. 119a: a failed inference; unmoved at 3a with no row. Re-derived 3b column:
`6:function:true:function:function` [inference: `f` in `g` answers Dynamic(SloppyDirectEval) with a Global fallback;
site (a) -> `IsScriptAnnexBAliasName` true -> the walk -> VisitProgram's `JSVariableBuilder.Property` binding
(VisitProgram L283-298 [code]), the binding 3a reads]. Consequence: R-3b-8's second half and the message's "Left as
they are ... update and delete forms" clause are withdrawn; `3b-10` becomes a control of site (a). Recommendation:
the dated amendment records the failed inference and the re-derived value in a new development expected file at a new
path (117a's pattern; `snippets-3b/expected.tsv` not edited), kind kept DIAG as 117a kept kinds. Alternative not
taken: EXPECT in the new development file (tests site (a) directly, but sets a kind from a value read after runs were
seen).

**L3A-02 `c3b3-09` fields 2-3 (design-3b 7.3 L536, 5 R-3b-12) - changed.**
Assumed: `2:?:?` at 3a and 3b, fields 2-3 unpredicted. Observed: `2:2:1` at `$REF`, c2r, c3a and c3a-r (c86a235d).
Re-derived 3b column (119a): `2:2:1`, unmoved [inference, above]. Recommendation: write `2:2:1` as 3b's predicted value
in the new development expected file, kind DIAG kept. Alternative not taken: keep fields 2-3 unpredicted at 3b (119a
asks for the re-derivation; leaving them open leaves 3b's step d with two unpredicted fields).

**L3A-03 R-3b-12's discriminator, read from c3b3-09's observed field 3 (design-3b 5 L449) - new; owner-reserved.**
design-3b's own key reads `2:2:1` as "a second registered cell [inference]"; the observed answer is that one, at the
reference. Read so, the stale `globalVars` cell is a base engine fact, not made by any commit's compiler. This is a
reading made after runs were seen and bears on an engine fix outside the compiler folder (83a). Recommendation: record
the observed value beside R-3b-12 without a decided cause ("consistent with design-3b's second-cell key; present at
the reference"); nothing proposed. Alternative not taken: draft a question from Q-155-86 attributing the cause (no
3b step depends on it; the fix and every prediction are independent of it, as the B-1c2s fixer said).

**L3A-04 R-3b-13's `delete` clause (design-3b 3.5 L400-401, 5 L450) - changed.**
Assumed: `delete f` of a bridge-only alias "changes route ... from the binding's non-deletable path to
`DeleteIdentifier`". At 3a (= base here) [code]: a binding whose Expression is the `GlobalValue` property is excluded
from the non-deletable `false` fold (VisitUnaryExpression L102-105) and ends at `DeleteIdentifier` (L108), the route
3b's run-time lookup also takes. 3b-10's observed `true` at 3a agrees. Recommendation: drop the clause; R-3b-13's read
half stands (`3b-17` observed `function:2` at 3a, the inference holds; 3b still unpredicted). Alternative not taken:
keep the clause as written (contradicted by the code).

**L3A-05 The other 25 cells and the allow draft (design-3b 7.3, 10, allow-prev-3b.draft.tsv) - holds.**
Observed at c3a-r equal to design-3b's 3a column: `3b-02` `false:undefined`, `3b-08` `undefined`, `3b-14` `object`
(medium inference confirmed: 3 designed moves, not 2), `3b-13` `-1`, `3b-17` `function:2`, the ten `c3b3-*` but -09, and
the rest. The draft's previous sums equal b1/c3a-r/d/rows.tsv (10d7ff0d, 26bc4aa6, 80ab6190). The folder is
`b1/c3a-r` (A3_PREV), not `b1/c3a` (the first taking's record): design-3b 10's "b1/c3a/d" reads b1/c3a-r/d.
Recommendation: the paper check re-reads the three sums from b1/c3a-r before any freeze. Alternative not taken: read
them from b1/c3a/d (equal for these rows, but not A3_PREV).

### B. 3a's code that 3b's mechanisms sit on

**L3A-06 Where the name-reference map is built (design-3b 3.0 FastCompiler.cs row, 3.1 sketch) - changed.**
Assumed: "the constructor maps the references beside 3a's map, before the model is dropped" with
`MapNameReferences(ProgramNode tree, SemanticModel model)`. At 3a [code]: the walk runs only inside `ParseProgram`'s
lambda on the parse thread (Parse.cs L54-67; amendment A-1, A-2: the tree never leaves that thread), returning
`ParseResolutions`; the constructor gets `(jScript, model, resolutions)` (FastCompiler.cs L192-201). Recommendation:
3b widens `MapResolutions`/`ParseResolutions` (Resolutions.cs, a 3a file) to keep every `Identifier` reference's kind
and fallback kind, so Parse.cs stays undeclared. Alternative not taken: declare Parse.cs and add a fourth element.

**L3A-07 3a's maps and lookup rule (design-3b 3.0 Resolutions.cs row, 3.1 "3b departs", 3.3 per-reference cost, 2
RS1 note) - changed.**
Assumed: one Dynamic dictionary (`referenceFacts`); "only Identifier references are mapped (binding identifiers are
TryResolveBinding's half, 3g)". At 3a [code]: two maps, `referenceFacts` and `bindingFacts`. `TryGetReferenceFacts`
probes both. `TryGetFacts` throws on a differing name unless the name holds ':' (Resolutions.cs L261-286). `Keep`
keeps every Dynamic answer, its `With` entries included, innermost first with each node offset (L115-135,
`EntryReason` L144-172). So 3a already reads `Resolve(BindingIdentifier)` for Dynamic answers, and 3b's
`HasWithEntry`/`HasSloppyDirectEvalEntry` are derivable from 3a's `ReferenceFacts.Entries`. Recommendation: 3b keeps
only what 3a lacks (every reference's `Kind` and `Fallback.Kind`) in its own no-throw lookup. It reads the Dynamic
facts, and M3/M7's "a With entry before the owner's scope" test, from 3a's entries. It never calls 3a's throwing
lookup where 3a does not. Alternative not taken: design-3b's parallel `NameReference` array, which duplicates the
Dynamic facts and adds a second offset key family.

**L3A-08 RS2's `With` entries: the part 3a took (design-3b 2 RS2 row, 3.4 item 1, 3.6) - changed.**
Assumed: the `with` paths are the base's, and every answer with a `With` entry takes the base's walk. At 3a [code]:
an `arguments` answer with 3a's entries is routed by 3a: the with-object lookup first, 3a's binding as its fallback
(VisitIdentifier L362-366, `WithObjectLookupOr` L481-494; VisitAssignmentExpression L195-200, L720-721).
`FirstLowered` skips With entries. 3b's dispatch is never reached for these. Real 3a has taken the map half of RS2's
`With` entries and their lowering for `arguments`. 3b's "rest of RS2" is the `With` entries of other names, the eval
callee under `with`, and eval code's Inherited `arguments` (M3/M7). Recommendation: state 3b's RS2 scope that way and
keep 3a's `arguments` route ahead of any 3b route. Alternative not taken: re-route `arguments` under `with` by 3b's
plan as well (reaches 3a's rows and 3a-45's 123a shadows).

**L3A-09 R-3a-4 (i), given to "RS2's With part, 3b's" by design-3a 4 (design-3b 5, 3a's residual row) - new.**
A `With` entry between two of 3a's entries (a holder or eval boundary inside a `with` inside another): 3a's chain skips
that `with` object. design-3b does not name it. Recommendation: 3b records it as carried and not taken, since no row
of any population reaches it [records: simulation, design-3a fix round 3] and the remedy changes 3a's
`ArgumentsChain`/`CheckCrossedBoundaries`. Alternative not taken: take it in 3b. That needs a design of its own for
3a's chain and a new check.

**L3A-10 The `with` fallback overlay (design-3b 3.4 item 1, 3.6 "VisitWithStatement and the run-time with lookup") -
changed.**
At 3a, 123a's rule leaves every eval shadow named `arguments` (all of them 3a's) out of `GetWithFallbackVariables`
(FastFunctionScope L710ff, L732 [code]). The overlay 3b "keeps" is 3a's, not the base's. 3b-03, 3b-12, 3b-15 and 3b-16
are unmoved at 3a [observed]. Consequence: 123a's premise "all of them 3a's" holds only while 3b makes no `arguments`
shadow. M5 keeps `arguments`'s name test in `TryResolveEvalShadow`, so it holds. Recommendation: say so in 3b's 3.3/3.6
and keep `arguments` excluded there. Alternative not taken: drop the `arguments` test too (would add non-3a
`arguments` shadows to 123a's set).

**L3A-11 `TryResolveEvalShadow` at 3a: M1, M2, M5, M8 (design-3b 3.3, 4) - changed.**
At 3a [code, VisitIdentifier L29-144]: the five-name test (L37-39), the gate `HasSloppyDirectEvalEntry` (L41), the
`with` early return (L45-46), the base's `withinBoundary` return (L70-71), M2's check `CheckCrossedBoundaries`
(subset, plus completeness when the walk reached a binding; L109; Resolutions.cs L293-317), and the base's `outerIsGlobal`
(L90-92). So:
- M2 "kept" is 3a's own check (taken by 3a; nothing for 3b to add).
- M1 has nothing to remove (3a never had the c3b2 loop).
- M5 narrows L37-39 as designed.
- M8 needs the reference's fallback kind, which 3a's `ReferenceFacts` does not keep (only `BindingFunctionOffset` for a
  Static Parameters fallback). It comes from 3b's map (L3A-07).
Recommendation: the amendment re-reads 3.3 against these lines. Alternative not taken: carry design-3b 3.3's wording
(it describes M2 as 3b's).

**L3A-12 New reach: 3b's dispatch at the arrow-`arguments` branches (design-3b 3.0 callers L298 and L395 at the base,
13 risk 2) - new.**
At 3a these are VisitIdentifierReference L311 and VisitIdentifier L417 [code]. They are reached when 3a's route
returned false. There the base walk can find a compile-time binding that is neither a host argument nor a Script
alias: the root's materialised `arguments` (R-3a-5), in R-3a-8's case (ii) (a top-level read compiled first), or a
3a-made `arguments` binding. For an answer that is Global, or Dynamic with a Global fallback, 3b's dispatch returns
false (the run-time lookup) where 3a used that binding. R-3a-8's example would move `object` -> `number`; a plain
program-scope arrow's `typeof arguments` after a top-level read would move `object` -> `undefined` (both toward)
[inference]. Gated reach: none [records: scan-sp33 4.4: case (ii) occurs in no population; `3a-10` and `3a-21` field
2 are case (i)]. Recommendation: list this under design-3b's risk 2 and predict no gated move, with a paper re-trace of
the 82 step-d snippets' L311/L417 reads before mk-tree. Alternative not taken: make `GlobalAnswerHasStorage` true for
`arguments` where the walk finds a root or 3a binding (keeps 3a exactly, and keeps R-3a-5's extension that 3a kept).

**L3A-13 The Script alias list and 3a's `arguments` alias facts (design-3b 3.5 "programAnnexBAliasNames in the redo",
2 AB1) - changed.**
Assumed: no such field at 3a, and every other AB1 alias stays on `AnnexBFunctionNames`. Holds [code: no
`programAnnexBAliasNames` at 5f29310f]. But 3a's `MapArgumentsAlias` already visits every `FunctionDeclaration` on the
parse thread, reads `DeclarationOf`/`AnnexBAlias` and runs 59b's walk `ArgumentsAliasVarScopeOf` (Resolutions.cs
L179-241), for the name `arguments` only. A Script-level `arguments` alias is `BlockFunctionAlias` with holder -1
((xlix) V-2). Recommendation: fill the Script alias names in the same declaration callback, widened to every name,
and reuse `ArgumentsAliasVarScopeOf` (it carries no `arguments` filter). Alternative not taken: design-3b's
constructor pass over `model.Scopes` (it works, since the model reaches the constructor, but it walks the scopes a
second time beside 3a's).

**L3A-14 The eval flag's reach (design-3b 3.5 "null in eval code (isDirectEvalCompilation, which an indirect eval sets
too)", 8) - changed.**
At 3a, with 114a [code: FastCompiler.cs L159-168, L180-194]: the flag spans eval code's run. Every compile made while
eval code runs (Function constructor bodies, a host's evalScript, a tiering recompile, 114a-M4's module body) is
compiled under it and parsed with the Eval goal. 3b's `IsScriptAnnexBAliasName` returns false for all of them, and
VisitProgram makes no alias binding for them (L283 `!isDirectEvalCompilation`). The two stay consistent. Recommendation:
the comment and 3.5 read "every compile under the eval flag (114a)", not "eval code". Alternative not taken: gate on
the goal instead (that is 114a-M4's change, L3A-15).

**L3A-15 118a: is 3b the first 3x commit whose rows read the compile's goal? (design-3b: not addressed; 3a amendment
10.5) - new.**
3b's rows read the model's answer kinds (Global, Inherited), which the goal shapes, but no 3b mechanism chooses or
reads the `ParseGoal`. FastCompiler.cs L192-194 and Parse.cs L43-48 are unchanged by design-3b. Recommendation:
**3b is not that commit**. 114a-M4 and SI-4 stay carried, not taken by 3b. The amendment records that under M4 a
module body compiled while eval code runs gets Eval-goal answers, routed by 3b's dispatch like any eval code
(`usage-from-eval.js` only; no gated input). Alternative not taken: take M4 in 3b (a parse-outcome change outside 3b's
rows, with new predictions).

**L3A-16 M3's hand-over "a flag passed through the eval compile's code cache" (design-3b 3.4 [open], 13 risk 5) -
conflict.**
The words are a compaction summary of the lost line (transcript L114), not a record. At 3a, the code cache key is
options, location, args and code, with no goal and no such flag (`RT/JSCode.cs` `Key` [code]; SI-4). A compile-time
flag baked into eval code would be shared through the cache between an eval with a plan and the same text without
one. design-3b's own run-time form, `Condition(HasInheritedArgumentsPlan, ResolveInheritedArguments, ...)` over a
`[ThreadStatic]`, makes the compiled code independent of the plan. Recommendation: the hand-over is run-time only. No
compile-time flag passes through the cache; risk 5's [open] is closed that way and tested in 3b's development checks.
Alternative not taken: add the flag to the cache key (`RT/JSCode.cs`, outside the compiler folder: the owner's, 83a).

**L3A-17 `FunctionFactsOf` and the per-function map (design-3b 3.4 item 3, 4 M7) - holds.**
At 3a, `FunctionFactsOf` throws on a miss (ModelFacts.cs L346-352). 3a's `FunctionParameterFacts` gained
`DirectEvalInParameters`, `DirectEvalInBody`, `DirectEvalOrWithWithin`, `CreatesArguments` and the alias fields
(L237-259). M7 RESTORE stands as designed. Recommendation: none beyond the anchor. Alternative not taken: n/a (no
change needed).

**L3A-18 The lost-line mechanisms themselves (design-3b 3.1-3.5, 4) - changed.**
None of `NameReference`, `NameReferenceOf`, `TryGetStorageByKind`, `IsHostArgumentName`, `GlobalAnswerHasStorage`,
`IsScriptAnnexBAliasName`, `programAnnexBAliasNames`, `BuildInheritedArgumentsPlan` or the inherited-arguments helpers
exists at 5f29310f [code: `git grep`]. Each is built anew over 3a's code; design-3b already says so. The B-1c2s
judge's premises, read on the lost 3a, re-checked at the real 3a:
- Site (b)'s "restores 3a's forwarding to the alias, with `outerIsGlobal` true": the forwarding exists (VisitIdentifier
  L90-92, L114-127).
- "3a reads the property through JSContext's indexer": consistent with the 16 `existing-block-fn-update` rows passing
  at c3a-r and with `c3b3-01`..`-08` equal to the edition [observed].
Recommendation: carry the premises with these anchors. Alternative not taken: re-derive the fix from scratch (no
premise failed).

### C. 3b's rows against what real 3a took or blocks

**L3A-19 RS1's `GetVariable` half (design-3b 2 RS1 row, 3.0 callers) - moved.**
3a left `TryGetStaticIdentifierVariable` as the base's body, at L276-301 (base L263-288) [code]. The callers are in the
same files and no caller's file changes:
- CreateMemberExpression L37, L59; NumericSpeculation L565, L777; VisitBinaryExpression L407; VisitUnaryExpression
  L82; InternalUpdateExpression L80; VisitVariableDeclaration L110 (all unmoved).
- VisitAssignmentExpression L219, L737 (were L210, L716); VisitCallExpression L106, L466 (were L105, L457).
- VisitIdentifier L311, L317, L335, L417, L463 (were L298, L304, L322, L395, L441).
Not taken or blocked by 3a. Recommendation: the amendment's anchor table. Alternative not taken: n/a.

**L3A-20 RS3 and 3a's base deviations (design-3b 2 RS3 row, 3.6, 5 "3a's residuals") - changed.**
3a takes nothing of RS3. But design-3b's residual row names only R-3a-1..4 and E-1..E-3. Since then there are:
- R-3a-5 and R-3a-8 (base deviations; (l); 122a), R-3a-6 and R-3a-7 (base residuals; 121a).
- (lii) SI-4 (`delete arguments` in a program-scope or eval-top-level holder arrow) and SI-6 (non-lexical `arguments`
  at Script or global-eval top level).
- (liii) SI-3's coverage limit and C-1.
- 125a's six admitted known-wrong answers (3a-15, -18, -24, -25, -27, -37), which R2's note leaves "for commit 3b or
  later engine work".
A Script's own top-level `arguments` takes `MaterializeArgumentsBinding` (L453, FF3, kept), never 3b's RS3 route, so
R-3a-5 stays (L3A-12 covers the arrow branches). Recommendation: 3b's residual table names each one, takes none, and
predicts each unmoved at 3b (engine E-1..E-3 outside the folder, 103a; FF3, AB1 rest and FF4 later). Alternative not
taken: take R-3a-5 in 3b (FF3's materialisation is not 3b's row; R2's note leaves FF3 to later commits).

**L3A-21 AB1's rest, R-3a-6 and R-3b-13 (design-3b 2 "Left", 3.5 not-taken (a), 5 R-3b-13) - holds.**
3a took only the `arguments` alias (R2 note). 3b reads the model's aliases for its storage decision and takes neither
AB1's other aliases' lowering nor the bridge's names (not-taken (a)). So under 121a, R-3a-6 is not 3b's, and R-3a-7
(AB1 rest/FF4) is not either. R-3b-13 (the bridge admits, the model refuses, Script level) is R-3a-6's kind.
Recommendation: name R-3b-13 for the same commit 121a names R-3a-6 for. Alternative not taken: keep R-3b-13 as 3b's
own open residual with no named commit.

**L3A-22 NE1 (design-3b 2 "Left") - holds.**
Neither 3a nor 3b takes it [code: no `namedEvaluationNameByOffset`]; R2's note leaves it to later commits.
Recommendation: unchanged. Alternative not taken: n/a.

**L3A-23 F5 and Q-155-61 (design-3b 5 F5 row, 7.2, 12) - holds.**
3a moved none of 3b's with/eval snippets [observed]. Q-155-61 was answered 104a "Leave them out", design-3b's
recommended option. NEXT_Q is now Q-155-86. Recommendation: cite 104a; any new question numbers from Q-155-86.
Alternative not taken: n/a.

**L3A-24 X4 (design-3b 5 F5/X4 row) - holds.**
Records L428: "for 3b or later engine work". 3b leaves the engine (103a), so X4 is carried past 3b by name.
Recommendation: unchanged. Alternative not taken: n/a.

### D. Predictions per step, against the real 3a's records

**L3A-25 Step d, 3a's 29 moved snippets and the stop count (design-3b 7.3 last paragraph, 9.4) - changed.**
Assumed: 3a's snippets "unmoved ... as 3a's design". At 3a [observed] they are b1/c3a-r/d's rows: 29 moved and
admitted (125a; admit-v13.tsv L2304-2332, global per (lv) R-1), 117a's seven re-derived. 3b predicts each equal to
c3a-r (no allow row needed against prev). The designed stops are `3b-02`, `3b-08` and `3b-14`, each against `$REF`
and prev: **stop=6** (c3a-d's 58 = 29 x 2 [records]). Under (lv) M-2, a 3a-24/3a-37 drift at 3b is an unpredicted
STOP and a new owner question. Recommendation: the PREDICTION line reads stop=6 and names the three; the paper check
derives the note count from check-step's classes against b1/c3a-r. Alternative not taken: carry design-3b's
uncounted "3 move toward".

**L3A-26 B-1 probes (design-3b 8, 9.4) - changed.**
Assumed: every probe MATCHes at 3b as at 3a. At c3a-r/d [observed]: 85 MATCH, and `ff2-arrow-destructured` DIFF
(`undefined` against 5), equal to `$REF` under 105a. `blockargs-arrow-non-simple-after` is read against its manifest
from 3a (105a) and MATCHes. The three 3b probes MATCH. The 100a probe's refusal is now the library's (EA0007; commit
2, 115a), not DirectEvalSupport L736-748. Recommendation: 3b predicts 85 MATCH plus `ff2-arrow-destructured` equal to
`$REF` (105a). Alternative not taken: n/a.

**L3A-27 Step c (design-3b 6) - changed.**
90a holds. (lvi): a fail-then-pass at 3b counts **stop=2**, on the timing key only, against `$REF` and prev
(A3_PREV=b1/c3a-r, whose label map gives c -> c-35c). run-step's rc is 0 and the rerun's label is taken; both failing
stops to the owner. 3a's own takings: c3a-c passed at 14.965 s; c3a-r-c failed at 8.3x (3755/450), then passed at
13.341 s. 3b's added per-compile work in the timing test is the alias pass only (r = 0). Recommendation: the
PREDICTION line reads "stop=0; on a fail-then-pass stop=2, timing key only (ref and prev)". Alternative not taken:
stop=1 (that miscount is (lvi)'s recorded error).

**L3A-28 Steps e (design-3b 9.5) - holds.**
c3a-r: e-eval-neg 694, e-annexb-neg 2102, e-class-neg 5924 rows, stop=0, equal to c2r and `$REF`. The 16 `global-*-eval-
global-existing-block-fn-update.js` rows are passed at 3a [observed]. Equal row for row to b1/c3a-r stands. 3a's
step-e scan list (SI-4, SI-6, C-2, SI-3 shapes) concerns 3a's mechanisms, which 3b does not change. Recommendation:
carry the list unchanged into 3b's paper check. Alternative not taken: re-scan 3a's shapes for 3b.

**L3A-29 Steps a and b (design-3b 9.1, 9.2) - holds.**
c3a-r-a stop=0 note=1374, c3a-r-b stop=0 note=700, tests.rc 0 are the prev. 3a's own compile-time throws (EntryReason,
`CheckBlockFunctionEntries`, `CheckHolderChain`, the name check, M2) are unchanged by 3b. Recommendation: list them
beside 3b's new throws in 9.1. Alternative not taken: n/a.

### E. Anchors and carried items

**L3A-30 Anchors moved (design-3b 3.1-3.5, 6, 8) - moved.**
At 5f29310f [code]:
- VisitIdentifier: the fold is L325-338 (was L312-325); eval code's `arguments` is L396-399 (was L374-377); `arguments`
  under `with` is L437-451 (was L415-429); the tail is L456-476 (was L434-454).
- VisitCallExpression: the eval callee is L106-110; `VisitArguments(null, ...)` is L110; `scope.Top.ThisExpression` is
  L193; the Execute call is L220; the with-callee branch is L458-501 (was L446-490).
- DirectEvalSupport.cs (650 lines): Execute at L105/L115/L127; `compiled(new Arguments(@this ?? context))` at L248
  (was L229).
- FastCompiler.cs: the constructor is at L131; `argsList` is used at L265-296, L334, L359 (still a constructor
  parameter only).
- FastFunctionScope: `GetVariable` at L988; the flag at L997.
- JSContext.cs: shifted +34 after L1127 by commit 1, so design-3b's L1598-1622 reads about L1632-1656.
- Unchanged: VisitProgram L283-296, VisitUnaryExpression L82-86, SemanticModel L1199-1201, JSGlobal.cs L145.
Recommendation: the amendment's anchor table. Alternative not taken: n/a.

**L3A-31 Anchors gone (design-3b 3.1 `BridgeRequestFor` L126-146; 8 DirectEvalSupport L736-748) - gone.**
`BridgeRequestFor` is gone. Commit 1's `ParseProgram` maps Module, Eval and Script (Parse.cs L37-68). The
dynamic-function goal is still never requested, so the claim stands on new anchors. The L736-748 refusal is gone
(L3A-26). Recommendation: re-cite. Alternative not taken: n/a.

**L3A-32 Items 3a's amendment placed on 3b (3a amendment 3.1, 10.7; records (lvii) OP-8) - new.**
- S-3 (c), `DirectEvalSupport.EvalOptions` (now L611), "3b or a later cleanup", and design-3b declares that file.
- SI-3 (b)'s comment, DirectEvalSupport L159-162.
- Execute's `lexicalBindings`/`parameterBindings`/`catchParameterNames` and their `Capture*` helpers, "the 3x commit
  that takes the Execute signature". 3b does not take it, so carry-forward 7's `parameterBindings` part stays open.
- `CaptureDirectEvalPrivateNames` (VisitCallExpression, declared by 3b) belongs to PN1's commit.
- FF1's reference and the two `TargetOf` fallbacks are not 3b's.
- ForLoopPreparation's S-4 is in a file 3b does not declare.
- 120a's five comments outside the folder stay through 3b.
Recommendation: 3b takes S-3 (c)'s deletion (if still unread) and SI-3 (b)'s rewording in its declared file, on 3a's
SP-11 precedent, and leaves the rest as placed. Alternative not taken: leave S-3 (c) and SI-3 (b) to a later cleanup
too.

**L3A-33 The tail-call hold (design-3b 3.6 "tail-call hold") - changed.**
124a replaced design-3a 3.6's rethrowing catch with an inner try/finally (CreateFunction.cs
`TryFinally(TryFinally(body, Empty), Pop)`). R-3a-2 now answers `RangeError` (3a-24, 3a-37, admitted by 125a). 3b does
not touch CreateFunction.cs. Recommendation: cite 124a in 3.6. Alternative not taken: n/a.

## 3. Counts

33 items:
- holds 8: L3A-05, -17, -21, -22, -23, -24, -28, -29.
- moved 2: L3A-19, -30.
- changed 16: L3A-01, -02, -04, -06, -07, -08, -10, -11, -13, -14, -18, -20, -25, -26, -27, -33.
- new 5: L3A-03, -09, -12, -15, -32.
- gone 1: L3A-31.
- conflict 1: L3A-16.

Owner-reserved: L3A-03 only.

Failed assumptions about 3a's behaviour (answers): one cell (`3b-10`, 119a's case) and one code reading (R-3b-13's
`delete` clause). Mechanisms that depended on lost-3a code or the lost line's words:
- The constructor-side map (L3A-06).
- The single dictionary and the per-reference probe (L3A-07).
- M2 as 3b's (L3A-11).
- The code-cache hand-over (L3A-16).
- The "eval code" reading of the eval flag (L3A-14).
- The lost mechanisms rebuilt anew (L3A-18).

Places where real 3a took or blocks part of 3b's rows:
- RS2's `With` entries: the map half, and the `arguments` lowering under `with` (L3A-08); R-3a-4 (i) handed to 3b
  (L3A-09); 123a's overlay (L3A-10).
- RS2's eval shadow: M2 already 3a's (L3A-11).
- AB1: 3a's `arguments` alias facts overlap 3b's alias list (L3A-13).
- RS1's binding half: 3a's `bindingFacts` (L3A-07).
- RS1's `GetVariable` half, RS3, F5, X4 and NE1: not taken by 3a (L3A-19, -20, -23, -24, -22). RS3 meets the base
  deviations 3a recorded (L3A-12, -20).
