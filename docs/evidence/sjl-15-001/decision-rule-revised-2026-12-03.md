# Bundle SJL-15-001's decision rule (Broiler.JS), revised on 2026-12-03, before any run it judges: part C's pass column, a compile past the bound of V000002 at part H, and part I's kinds of hit and the surface the dispositions keep, as the owner's answers 41c, 41d, 41e and 41g of 2026-12-03 name, and nothing wider

**Written:** 2026-12-03, at milestone SJL-15 (work package SJL-15.5, before its branch holds any commit), read at
Broiler.JS `783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45). It is
written **before any run this rule judges, before the base commit exists, and before any scratch run or scratch
comparison of SJL-15.5's change**: nothing of SJL-15.5 has been built or run. Seen before it was written: the retained
runs of this bundle (part B at the ten model commits, parts F and G at `159fd811`, the `engine/` vector runs and the
probes), none of which is a run of parts C, H or I; the runs of bundle [`sjl-14-001`](../sjl-14-001/README.md), which
answers 41d and 41e follow, as each says: its part J's sessions at its after commit `83a9bd82` (the first and the one
corrected at `53afd382`) and the reading aid at its base commit for the seed V000002, and its part K's search, listings
and readings; readings of this repository's tree at `783e5759` by `git grep` and `git show`, which are no run of
part I (its search script does not exist yet); and the draft of part C's classifier exercised on this bundle's retained
part B reports at `b92ef028` and `159fd811` (no difference) and on synthetic reports made from them, which compares no
code of SJL-15.5. Those are the only comparisons taken before it was written; the owner may read answer 41c's
"scratch comparison" as reaching them. **Owner:** the Broiler.JS maintainer. **Reviewer:** none; every role is
one person (the programme's EX-30), and this revision does not claim that anyone independent has read it.

**When it was fixed, and when it is filed.** This text was fixed, and its SHA-256 logged with the time, before
SJL-15.5's first scratch run. It is filed byte-identical to the text so logged, on a records branch that merges before
the base commit exists, so that the logged SHA-256 shows that nothing in it was changed after any SJL-15.5 scratch run
or scratch comparison taken between its logging and its filing; those runs and comparisons are seen as they are taken.

**Whose decision.** This revision is filed by the owner's answers 41c, 41d, 41e and 41g of 2026-12-03, answers of the
owner's own, not ones taken under the owner's direction of 2026-10-18, given before any run of SJL-15.5 and before any
scratch comparison. Each is quoted exactly as the owner was shown it: the question, the chosen option's label and
text, and the options not taken with their texts. Where the session's plan (its section 6) drafted an option at
greater length than the owner was shown (answer 41g's chosen option: "FastCompiler keeps its constructors", and the
refusals' "place computed from the source"), those words are the session's reading of the chosen option, taken under
the owner's direction of 2026-10-18, and the owner may overturn them.

Answer 41c. Asked (2026-12-03, in chat): "SJL-15.5, Q-155-3: part C compares dump hashes per input at base and after.
SJL-12's tool hashes the tree after ForLoopPreparation.Prepare, found by reflection. SJL-15.5 removes that pass, so
the tool writes "absent" where the base wrote "prepared" for every accepted input; no class admits that. Keeping the
method would break part I (no compiler member naming AstProgram). No run has been seen. How should part C read it?"
Chosen: "Admit by dated file now (Recommended)" — "A dated rule file written before any run or scratch comparison
admits "absent" after where the base read "prepared", with its pass hash, for every accepted input. The parser-tree
hash, outcomes and messages are compared as written." Not taken: "Keep a Prepare entry" ("The compiler keeps the
method over the bridged tree for the tool only. Part I would read NOT MET, and it is a dead path."); "As written"
("Every accepted input is a regression; part C reads NOT MET.").

Answer 41d. Asked (2026-12-03, in chat): "SJL-15.5, Q-155-4: in SJL-14 (answer 14) you had V000002's compile past the
10 s fuzz bound revised by name; the seed takes about 15.5 s at both base and after. Broiler.JS's sjl-15-001 part H
uses the same fuzz session and has no such entry. How should part H treat V000002?" Chosen: "Admit by name now
(Recommended)" — "A dated file before any part H run admits V000002's compile past the bound by name, in sjl-14-001's
words, saying it follows sjl-14-001's runs." Not taken: "As written" ("No entry. V000002's timeouts would count as
findings in part H.").

Answer 41e. Asked (2026-12-03, in chat): "SJL-15.5, Q-155-5: part I's deletion search also covers Broiler.ECMAScript/,
which SJL-15.5 doesn't change. At today's main it finds HasSimpleParameterList 17 times there (public model members,
tests, changelog, PublicAPI.txt) and FreeNameScan in model code and 21 test lines, so as written part I reads NOT MET
whatever the code does. In SJL-14 you allowed carve-outs after the runs (answers 15, 16). Should those carve-outs be
filed now, before any run?" Chosen: "File them now (Recommended)" — "One dated file before any run adopts them for
part I: changelog, comment and record lines; other types' same-named members; words in string literals; .NET library
types by name. Each hit is listed with its declaration or message table, and the file says it follows sjl-14-001's
runs." Not taken: "As written, ask after" ("Part I runs as written, and the hits come back to you after the run.").

Answer 41g. Asked (2026-12-03, in chat): "SJL-15.5, Q-155-11: part I is MET only if every hit is a member
dispositions.md keeps as an obsolete facade over the model, and the compiler reads no bridged tree. But kept types
expose parser-tree types: FastFunctionScope (members listed for deletion; signatures take AstFunctionExpression),
FreeNameScan.ForProgram(AstNode)/Of(AstFunctionExpression) (called by part D tests), public FastCompiler deriving from
obsolete AstMapVisitor, and FastParseException thrown in 17 files. No run seen. How should part I read these?" Chosen:
"Kept surface as kept (Recommended)" — "A dated file before any run counts these as "members dispositions.md keeps".
FastFunctionScope's members stay obsolete, answering as at the base, unused by the lowering. "Reads no bridged tree"
means no lowering path reads one. FastCompiler loses its obsolete base, noted in D-js-dispositions. Refusals stay
FastParseException, listed." Not taken: "Narrow the surface" ("The kept types drop their parser-tree-typed members.
That is a public break D-js-dispositions doesn't name, and part D's FreeNameScanTests are revised and listed."); "As
written" ("Part I likely reads NOT MET on these hits.").

This file is that dated revision. It changes no rule of Broiler.VM's or of any other bundle.

**The rule revised** is [`decision-rule.md`](decision-rule.md) as blob `0ea0ace2a2f2a180bbf037cdc84c35a4b4c9b77e`
(SHA-256 `61f73147e40ca4c8e59a3508239e92562449a95b2ce0efec08c7b6439adb0f12`), as revised on 2026-11-17 by
[`decision-rule-revised-2026-11-17.md`](decision-rule-revised-2026-11-17.md), blob
`e97aa70b71cd030b74905a5fd64601aa5b7de1be` (SHA-256 `28921ea017580b8d0aa93e13db0cdaff110b0920700b1330437b97afbbb27110`),
which stands. The rule is quoted whole at the end of this file, as the revision of 2026-11-17 quotes it, and no earlier
file is edited, as the rule's section "Revisions" requires. **Its name** is the rule's file name with `-revised-` and
the date, as the revision of 2026-11-17 is named; the name decides nothing.

**The rule commit is unchanged.** The revision of 2026-11-17 reads the rule commit as "the last commit on this branch
that changes `decision-rule.md` or this file, with the merge that brings it into the default branch" (its matter 3).
This file changes neither, so the rule commit stays `98f2590db19457972d3b2d6f58c26fbf78b991fb`, brought into the
default branch by `e4e45d3878f4af6ebf4d3bad287abbd1792e1254` (Broiler-Platform/Broiler.JS#1120).

## Why it is written

Part C's comparison, classes and MET line read, whole:

```rule
comparison: scripts/compliance/compare_parse_corpus.py, per input, variant and entry point: outcome, exception type and message; per input, the dump hashes
admitted difference classes: C1, E, T and M, each by the rows corrections.md lists
every other difference is a regression
MET if and only if both runs are complete, the control is reported, and every difference is in C1, E, T or M and is listed.
```

Bundle `sjl-12-001`'s tool, which part C runs "as part B builds it" (part C's configuration), finds the compiler's
for-loop pass by reflection, "the type `Broiler.JavaScript.Compiler.ForLoopPreparation` and its static method
`AstProgram Prepare(AstProgram program, int directEvalDepth)`, public or not. Where there is none ... every accepted
row's pass column reads `absent`, and the header's `for-loop-pass` field says why"
(`docs/evidence/sjl-12-001/tools/parse-corpus/README.md:64-69` at `783e5759`), and its dump report's columns are "`id`,
`variant`, `slot` ..., `parse` (P's outcome), `parser-sha256`, `pass` (`prepared`, `threw` or `absent`), `pass-sha256`"
(the same README, "The reports"). SJL-15.5 lowers `for` loops on the shared tree, which has no public constructors, so
the pass goes.

Part H's reading line reads, whole:

```rule
reading: each mutant is accepted, or refused with a SyntaxError; a finding is any other exception type, a lost process or a compile past the bound
```

and its population takes "the seeds of bundle sjl-14-001's inputs/fuzz-seeds.txt", which hold V000002
(`docs/evidence/sjl-14-001/inputs/fuzz-seeds.txt:191`). Bundle `sjl-14-001`'s revision of 2026-11-24 admitted a
compile past the bound of that seed for its own part J only (its item 6), after its runs showed the seed compiling past
that list's bound at that bundle's base commit as at its after commit (the owner's answer 14 of 2026-11-24, which that
revision quotes). This bundle has no such line.

Part I's MET line reads, whole:

```rule
MET if and only if no listed implementation is found, every hit is a member dispositions.md keeps as an obsolete facade over the model, the compiler reads no bridged tree, and both controls are reported.
```

and its configuration searches "over Broiler.JS/ and Broiler.ECMAScript/ outside docs/, each listed member's
declarations and references", "as bundle sjl-14-001's part K runs its search". Bundle `sjl-14-001`'s part K needed two
revisions after its runs, of 2026-11-24 (its item 7) and of 2026-11-24 for part K (its item 1), for changelog, comment
and record lines, other types' members of the same name, words of message strings and a .NET library type's member.
[`dispositions.md`](dispositions.md) lists `FastFunctionScope`'s `GetVariable`, `TryGetOwnVariable` and `CreateVariable`
among "What goes" (its deletion list's first row) and keeps the type obsolete, "its members answer as at the base for a
caller that builds one" (its table of dispositions, first row); it keeps `FreeNameScan` "A facade over the model's free
names and captures, each public member answering as today"; and it gives `FastCompiler`, public and derived from the
obsolete `AstMapVisitor<BExpression>` (`Broiler.JS/Broiler.JavaScript.Compiler/FastCompiler.cs:20`;
`Broiler.JS/Broiler.JavaScript.Ast/AstMapVisitor.cs:14-19`, `:32`), no disposition.

## What changed

1. **Part C's admitted difference classes** (answer 41c). "admitted difference classes: C1, E, T and M, each by the rows
   corrections.md lists" now reads "admitted difference classes: C1, E, T and M, each by the rows corrections.md lists;
   and rev-pass-absent", with this class:
   - **rev-pass-absent** - an input variant accepted at entry point P at the base commit and at the after commit, whose
     dump row's `pass` reads `prepared` at the base and `absent` after, and whose `pass-sha256` is a SHA-256 at the base
     and `-` after, because the after commit declares no
     `Broiler.JavaScript.Compiler.ForLoopPreparation.Prepare(AstProgram, int)`; listed with the input, its variant and
     the base's `pass-sha256`. *Read with it* (a reading of the session's, taken under the owner's direction of
     2026-10-18; the owner may overturn it): answer 41c's "every accepted input" is every input variant accepted at P at
     both commits, since only those have a `pass` column at both (bundle `sjl-12-001`'s tool writes `-` in it for a
     refused row); "with its pass hash" is read as listed with the base's `pass-sha256`; and the header move is the
     tool's own (`absent: ...` after, `found: ...` at the base). *Not taken:* reading "every accepted input" as every
     input accepted at the base, which would reach inputs refused after, whose `pass` column reads `-`, not `absent`.
2. **Part C's MET line.** "every difference is in C1, E, T or M and is listed" now reads "every difference is in C1, E,
   T or M, or in rev-pass-absent, and is listed". Nothing else of the line changes, and the NOT MET line stands.
3. **Part H's reading** (answer 41d), in bundle `sjl-14-001`'s words (its revision of 2026-11-24, item 6). "reading:
   each mutant is accepted, or refused with a SyntaxError; a finding is any other exception type, a lost process or a
   compile past the bound" now reads "reading: each mutant is accepted, or refused with a SyntaxError; a finding is any
   other exception type, a lost process or a compile past the bound; but a compile past the bound of the seed V000002,
   `conformance/parse/inputs/broiler-vm/generated/refuse-more-locals-than-the-frame-admits.js` (blob
   `12412cacaebf9c23753e3f2045227abf30a793c4`, SHA-256
   `875ff95ce7bf8af754d637c19327bb231574c898c21deba0a731963783cfd28f`, the blob `783e5759` holds), or of a mutant of that seed that the frontend accepts, is not a finding; listed with the
   mutant's index and SHA-256". Any other finding of V000002 (another exception type, or a lost process) is a finding,
   and so is a compile past the bound of any other seed. The MET line stands, read with the reading as revised, and so
   do the control and the NOT MET line.
4. **Part I's MET line** (answer 41e), in bundle `sjl-14-001`'s words (its revisions of 2026-11-24, item 7, and of
   2026-11-24 for part K, item 1). "every hit is a member dispositions.md keeps as an obsolete facade over the model"
   now reads "every hit is a member dispositions.md keeps as an obsolete facade over the model, a line of a changelog,
   a code comment or a record (a Markdown file, a JSON manifest or a PublicAPI.txt list), words inside a string literal
   that is a message text, or a hit the bundle lists with the declaration that shows it is another type's member of the
   same name; each such line and hit listed with the declaration that shows it, where words inside a string literal are
   listed with the message table that holds the literal (the member and its declaration, its file and line at the after
   commit) and the string is no member name used by reflection or lookup, and a member of a type outside the
   repository, of a .NET library, is shown by naming that type and its assembly in place of a file and line". "no
   listed implementation is found", "the compiler reads no bridged tree" (read as item 5 says) and "both controls are
   reported" stand, and so does the NOT MET line. Part I's configuration is unchanged: answer 15's "narrowed scopes as
   read in scope.txt" of bundle `sjl-14-001` is not adopted, since answer 41e names it not.
5. **How part I reads the surface the dispositions keep** (answer 41g). Part I's MET line, as item 4 has it, is read so:
   - **"A member dispositions.md keeps as an obsolete facade over the model"** includes the kept obsolete types' own
     public members and the bridged types their signatures name: `FastFunctionScope` and
     `FastFunctionScope.VariableScope` (`dispositions.md`, its table of dispositions, first and second rows) and `FreeNameScan` (third row), with
     `FreeNameScan.ForProgram(AstNode)` and `FreeNameScan.Of(AstFunctionExpression)`
     (`Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FreeNameScan.cs:115`, `:129` at `783e5759`).
   - **`FastFunctionScope`'s listed members** (its public `CreateVariable`, `GetVariable` and `TryGetOwnVariable`,
     `Broiler.JS/Broiler.JavaScript.Compiler/Scope/FastFunctionScope.cs:906`, `:983`, `:1005` at `783e5759`, and the
     other members the deletion list's first row names) stay as obsolete members answering as at the base for a caller
     that builds one, and the type's scope analysis is no longer used by the lowering. A hit that is such a member's
     declaration, or a reference to it from no lowering path, is read as a member dispositions.md keeps, and not as "a
     listed implementation found".
   - **"The compiler reads no bridged tree"** means that no lowering path of `Broiler.JS/Broiler.JavaScript.Compiler/`
     reads one. The kept members above, and `FastCompiler`'s kept surface below, are not lowering paths.
   - **`FastCompiler`** keeps its public constructors and loses its obsolete base `AstMapVisitor<BExpression>`. That is
     added to decision D-js-dispositions by a dated note in `docs/roadmap/SharedLibraries.md`, not by this file.
   - **The compiler's refusals** stay `FastParseException`, with a place computed from the source; each file of the
     compiler that names `FastParseException` at the after commit is listed by part I's search with that reading.
6. **Nothing else changes**: parts A, B and D to G and J; every other line of parts C, H and I (their evidence class,
   population, configuration, completeness, controls, comparison, and "every other difference is a regression" for
   every difference these classes do not name); the header, the classes E, T, C1 and M and their tables; the commits it
   names; and the revision of 2026-11-17.

## What it does not admit

- **At part C:** a `parser-sha256` difference, which stays compared as written; a base `pass` of `threw` against
  `absent` after, which answer 41c's words ("where the base read "prepared"") do not reach; any change of outcome,
  exception type or message, compared as written; and the move of an input variant not accepted at P at both commits,
  which has no `pass` column after and is a difference of its outcome, read by part C's classes as written (the
  reading in "What changed", item 1).
- **At part H:** any finding of another seed, and any finding of V000002 other than a compile past the bound; a
  compile past the bound of a V000002 whose blob differs from the one named.
- **At part I:** words of a string literal that is not a message text; a member of a type outside the repository that
  is not shown by naming that type and its assembly; the narrowed scopes of bundle `sjl-14-001`'s `scope.txt`; a
  `FastFunctionScope` member that a lowering path calls; a lowering path that reads a bridged tree; and any other kind
  of hit, read as the rule reads it.

## How it reads

- **Only the named entries.** rev-pass-absent names one column move for the accepted input variants; part H's sentence
  names one seed by its path and blob; part I's additions name kinds of line, each listed with the declaration that
  shows it, and read the surface `dispositions.md` keeps as answer 41g says.
- **Not C1, E, T or M.** rev-pass-absent adds no row to [`corrections.md`](corrections.md) or its tables.
- **It follows bundle `sjl-14-001`'s runs**, as answers 41d and 41e ask it to say: its words for part H and part I are
  those that bundle's revisions wrote after its own runs were seen. None of those runs is a run of this rule.

## What it decides, and what it does not

- **It decides** that part C admits the pass column's `absent` after for every input variant accepted at P at both
  commits, by rev-pass-absent (read as "What changed", item 1, says); that part H reads a compile past the bound of
  V000002, and of its accepted mutants, as no
  finding; that part I's MET line admits the kinds of hit answer 41e names; and how part I reads the surface
  `dispositions.md` keeps, as answer 41g says.
- **It does not change** any other line of the rule or of the revision of 2026-11-17. It widens no tolerance, adds no
  row to the corrections and changes no bound.
- **It is written before any run it judges**: in the words of the rule's section "Revisions", "a new dated file of the
  same kind, which says so". It was written after bundle `sjl-14-001`'s runs were seen, which it follows, and after
  this bundle's retained runs of part B at the ten model commits and of parts F and G at `159fd811` were seen, which
  it does not judge; and before any run of parts C, H or I at SJL-15.5's base or after commit and any scratch
  comparison of SJL-15.5's change.
- **It takes no reading** of any part and declares nothing met.
- **The alternatives not taken** are the owner's, quoted above.

## The rule, quoted whole as it stood when this revision was written

````markdown
# Bundle SJL-15-001's decision rule: Broiler.JS on the shared semantic model, judged by test262 per path, by the model merges' identity, by the parse corpus across the cut-over, by the closure-sensitive suites, by the `semantics` vectors, by the home's three clauses, by fuzzing, by the deletion search and by this engine's compile measurement

**Written:** 2026-11-17, at milestone SJL-15 (work package SJL-15.1, Broiler.JS's half) of the shared JavaScript
libraries programme, with this repository's `docs/roadmap/SharedLibraries.md` sections "Static semantics (SJL-15.1)" and
"Shared static semantics (SJL-15)" and Broiler.VM's JSD-0088, before any change it judges exists: no semantic model
beyond the declarations walk SJL-13.2 began, no model merge, no cut-over of this engine's compiler and no deletion.
Committed in the same change: [`corrections.md`](corrections.md) with its tables (the classes E and T and the corrections,
each by row, before any run), [`inputs/closure-suites.txt`](inputs/closure-suites.txt) (part D's suites), and this
engine's column of the correspondence, [`correspondence-broiler-js.md`](correspondence-broiler-js.md), with its probes.
**Milestone judged:** SJL-15, `Broiler.VM/docs/javascript-shared-libraries/milestones/sjl-15-static-semantics.md`: its
home clauses 1 ("The semantic model is implemented under the contract."), 2 ("Every catalogue row is covered.") and 3
("Rule SL9 and the Native AOT probe pass."), and its Broiler.JS clauses 10 ("Its scope analysis and its scattered early
errors are gone, and the compiler reads no bridged tree.", as revised at SJL-14.1 by decision D41) and 11 ("test262 per
path meets the rule. Every correction is listed."); and SJL-15.6's items for this engine: its closure-sensitive suites,
fuzzing and its own measurement. **Owner:** the Broiler.JS maintainer. **Reviewer:** none. Every role this rule names
is held by one person (the programme records this as Broiler.VM's exception EX-30), and this rule does not claim that
anyone independent has read it.

**What this file is.** Ten predeclared decisions, one per part, each of one evidence class. Part A is template T2, part E
template T3 and part J template T5; part B is an identity, part C the parse corpus across the cut-over with bundle
`sjl-12-001`'s tool, part D the closure-sensitive suites, part F the home's clauses 1 and 2, part G the home's clause 3,
part H fuzzing (layer L9) and part I the deletion search. Each part decides alone, and no part reads another's verdict.
It holds no figure: where a count matters, it names the file that fixes it. The bundle has a `manifest.json` at its
evidence step (decision D56).

**SJL-13's and SJL-14's rules, applied to the semantic half.** The milestone's SJL-15.1 says "The rules are those of
SJL-13 and SJL-14, applied to the semantic half". This rule reads that so: bundle `sjl-14-001`'s parts A (test262 per
path), B (identity), D (the parse corpus across the cut-over), J (fuzzing), K (the deletion search) and I (the
measurement) are applied to SJL-15.5's cut-over, each named below where it applies, with its classes; bundle
`sjl-13-001`'s parts B (the vectors at library level), C (determinism), D (the Native AOT probe), E (the rules) and H
(the contract's checklist) are applied to the model at the library commit for the home's clauses. **Decision D52 binds
SJL-15.2's model merges**: before this engine's SJL-14 cut-over (window W2 of bundle `sjl-14-001`), each is a dark
window of SJL-14, judged by part B of bundle `sjl-14-001`'s rule, not by this one.

**The correspondence this rule classifies by** is Broiler.VM's `docs/evidence/sjl-15-001/correspondence.md`, its rows
named by their letters (SC, DE, AB, FF, RS, LB, PN, MR, NE, FC, EE, SL), with this engine's column as
[`correspondence-broiler-js.md`](correspondence-broiler-js.md) gives it (decision D-js-column).

**The classes** (decisions D45 and D64, its second half, as decision D-js-timing lists them), named before any run with
their rows in [`corrections.md`](corrections.md):
- **E, early-error stage** - an input this engine accepts at entry point P (the parse alone, through the bridge or, after
  SJL-15.5, the library) at the base and refuses at P after, refusing it at K (the whole compile) at both, with a
  SyntaxError whose shared code is a `semantics` row of the stage table that this engine checks in a compiler stage
  ([`corrections/class-e.tsv`](corrections/class-e.tsv)). The model reports at the parse what this engine checked only
  in its compiler.
- **T, timing** - an input or test262 row whose SyntaxError, of a row of
  [`corrections/class-t.tsv`](corrections/class-t.tsv), this engine raised at the base after other code had run, or not
  at all, and raises after before any of the program runs: the rows whose site is `FastCompiler.EarlyErrors`, a `Visit*`
  method or `DirectEvalSupport`, which run as a function body is compiled or when eval runs, and the rows this bundle's
  probes show raised late or not at all.
- **C1, correction** - a difference where the model follows the pinned text and this engine did not, by a row of
  [`corrections/corrections.tsv`](corrections/corrections.tsv): the `semantics` rows this engine checks nowhere, the
  rows its probes show answered with another error than a SyntaxError, and the rows of this engine's column whose class
  is a correction of Broiler.JS; each listed with its row and in `Broiler.JS/CHANGELOG.md` at the cut-over (decision
  SJL-D-16 (a)). A C1 difference that no row explains is a finding against the correspondence and a regression.
- **M, message** - a refusal with the same exception type at the same entry point whose message differs, each listed in
  a generated message table with both texts (decision D46).

**The product paths** (decision D42): `Broiler.JS/` except `Broiler.JS/benchmarks/` and `Broiler.JS/CHANGELOG.md`,
`Broiler.ECMAScript/` outside `Broiler.ECMAScript/docs/`, and the root's `Directory.Packages.props`,
`Directory.Build.props`, `Directory.Build.targets`, `global.json` and `NuGet.config`.

**The commits, named before they exist.**
- **The rule commit** carries this file.
- **A model commit** is a default-branch merge of SJL-15.2 that changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*/`.
  It descends from the rule commit, from Broiler.VM's SJL-15.1 rule (merged in Broiler-Platform/Broiler.VM#214) and from
  the corpus revision that adds the `semantics` vectors. Before W2 it is a dark commit of bundle `sjl-14-001`, judged
  there; after W2 it is judged by part B here, against its first parent. None lands while SJL-11.5's bases are held
  (bundle `sjl-11-001`'s README, decision D16).
- **The library commit** is the last model commit before the base commit, at which the home's clauses are judged
  (parts F and G), as bundle `sjl-13-001` judged the syntax half at its library commit.
- **The after commit** is the default-branch merge that lands SJL-15.5, one merge: the compiler on the shared tree and
  the model, and the deletion list of [`dispositions.md`](dispositions.md) deleted. **The base commit** is its first
  parent, which descends from the rule commit, from W2 of bundle `sjl-14-001` and from the library commit; the after
  commit is the only first-parent commit that carries any part of SJL-15.5.
- If SJL-15.5 had to land in more than one merge, each is named in this bundle, its base is the first one's first
  parent, and its after runs are taken at the last one.
- Hosted runs are dispatched at any time after their commits exist; local runs are taken from a clean `git archive` of
  each commit they name.

A part whose base was taken at any other commit, or whose commits fail those conditions, is void. **No run is taken
before the base it names exists**: an output taken at another commit, a "before" output at the rule commit among them,
is not a run of this rule and decides nothing.

## Part A - test262 parity per path, in UTC, with negative tests (template T2; clause 11)

```rule
evidence class: conformance parity (not a measurement)
population, configuration, comparison and timeouts: bundle sjl-14-001's part A's, at the base commit and the after commit of this rule
admitted difference classes:
  C1 correction - a row failing at the base that passes after, explained by a row of corrections/corrections.tsv; listed with its path, its variant and its row, and in the changelog; a C1 row that none explains is a finding against the correspondence and is a regression
  T timing (decision D64, its second half) - a negative row failing at the base that passes after because the SyntaxError of a row of corrections/class-t.tsv, which this engine raised late or not at all, is raised before evaluation; listed with its path, its variant and its row
no C3 and no C5: no limit moves at SJL-15.5, and no data, pin or policy
every other difference is a regression, including a row that passes at the base and fails, times out or is skipped after
MET if and only if both runs are complete (every expected shard reported, one suite revision, one shell, every shard in the zone, includeNegative true in both), the two runs' host-zone records read alike, the script finds them comparable, and every changed verdict is in C1 or T and is listed.
NOT MET otherwise; and if the two runs' host-zone records differ, the part is not judged until the base is taken again at the same commit in the after run's zone record.
```

## Part B - a model commit's identity after W2

```rule
evidence class: identity (not a measurement)
population: every input and variant of conformance/parse/corpus.manifest
configuration: bundle sjl-12-001's tool, byte-unchanged and built as bundle sjl-14-001's rule says, in Release against each commit's projects, on one thread with a 256 MB stack, no LANG and TZ=UTC: entry points P and K, and the --dump mode, at each model commit after W2 and at its first parent; and every test project of Broiler.JS.slnx at the model commit by its CI run
comparison: per input, variant and entry point, the outcome, the exception type and the message; per input, the dumps' hashes
admitted difference classes: none
MET if and only if, at every model commit after W2, both runs are complete and identical in every field, and the commit's CI run of every test project passed.
NOT MET otherwise.
```

**How it is read.** Until SJL-15.5 this engine's compiler reads none of the model, so a model merge after W2 that moves
any of its outcomes has moved the parse it reads, and is not a model merge but a change of the syntax half.

## Part C - the parse corpus across the cut-over

```rule
evidence class: conformance parity (not a measurement)
population: part B's
configuration: bundle sjl-12-001's tool, as part B builds it, at the base commit and at the after commit, entry points P and K, and the --dump mode
completeness: every input and variant at both entry points at both commits; the manifest's digest equal
controls: a copy of the base report with one outcome flipped and one message changed, which the comparison must report as two differences; retained
comparison: scripts/compliance/compare_parse_corpus.py, per input, variant and entry point: outcome, exception type and message; per input, the dump hashes
admitted difference classes: C1, E, T and M, each by the rows corrections.md lists
every other difference is a regression
MET if and only if both runs are complete, the control is reported, and every difference is in C1, E, T or M and is listed.
NOT MET otherwise.
```

## Part D - the closure-sensitive suites (SJL-15.1's "Broiler.JS's closure-sensitive suites")

```rule
evidence class: conformance (not a measurement)
population: every test of the test classes inputs/closure-suites.txt names, as the base commit holds them
configuration: dotnet test of each named test project in Release, filtered to the named classes, from a clean git archive of the base commit and of the after commit, TZ=UTC with no LANG
comparison: per test, its result at the base against the after commit
admitted difference classes: a test the after merge revises is listed with its diff, and must assert at the after commit what it asserted at the base, but where its assertion is of an outcome a row of corrections.md moves (C1, E, T or M), each such test listed with the class and the row
every other difference is a regression, a test that fails or is skipped at the after commit among them
MET if and only if every test passes at both commits, every revised test is listed and asserts what it did but for a listed class, and no test of the named classes is deleted.
NOT MET otherwise.
```

**How it is read.** The milestone names "Broiler.JS's closure-sensitive suites" without listing them. `inputs/closure-suites.txt`
names them, from a search of the test file names at `6fda6ca4` for "closure", "captur" and "scope", completed by reading
each test class whose subject is a fact the model moves into the compiler: `arguments`, a separate variable environment,
direct `eval`, `with`, labels and private names. A test class added later is not in the population unless a dated
revision of this rule, written before the base commit exists, adds it.

## Part E - the `semantics` vectors at engine level (template T3, decision D61)

```rule
evidence class: conformance (not a measurement)
population: every vector of the semantics area at the corpus revision the base commit holds
configuration: Broiler.JS/Broiler.JavaScript.Vectors.Tests's engine-level run, TZ=UTC with no LANG, at the base commit and the after commit, from a clean git archive of each
controls: a copy of one semantics vector's expected outcome changed to this engine's opposite answer; the run must report it as a difference; retained
comparison: per vector, the verdict at the base against the verdict after
admitted difference classes: C1 - a vector whose verdict is classified-divergence at the base and match after, listed with its row of the correspondence; a divergence field that no longer holds is retired by the next corpus revision (decision D61, the route the syntax vectors took)
every other change is a regression, including a vector that matches at the base and does not after
MET if and only if every vector's verdict after is match or classified-divergence, every change is in C1 and is listed, and the control is reported.
NOT MET otherwise.
```

## Part F - the model under the contract, and every catalogue row covered (home clauses 1 and 2)

```rule
evidence class: code fact and library-level conformance (not a measurement)
population: the model's public surface at the library commit; every row of Broiler.ECMAScript/docs/frontend/stages.tsv whose stage is semantics; the semantics vectors at the corpus revision the library commit holds
configuration: at the library commit, from a clean git archive: the contract's checklist as bundle sjl-13-001's part H reads it, applied to the facts the milestone lists (scopes and their kinds, declarations and conflicts, Annex B.3.3 aliases, per-function flags, reference resolution with dynamic markers, labels and jump targets, private-name environments, module records, named-evaluation names, free names and captures, and every early error); a listing, per semantics row, of the library's site that reports it, read from the library's code and its stage table; and Broiler.ECMAScript.Conformance.Tests' library-level run, whose adapter answers a semantics vector's refusal or acceptance where the model decides it
controls: a scratch copy of the library commit in which the model reports no diagnostic for one semantics row the vectors refuse; the library-level run must report that row's vectors as differences; reverted
comparison: per fact, the public member that answers it; per row, its site; per vector the adapter answers, its verdict
MET if and only if every fact has a public member and no public type names an engine type, every semantics row has a site in the library or is named, with its reason, as no row the model can report (the stage table's rows that only a run reaches, EA0006 to EA0008), every vector the adapter answers matches, and the control is reported.
NOT MET otherwise.
```

## Part G - rule SL9 and the Native AOT probe (home clause 3)

```rule
evidence class: rule runs and publish (not a measurement)
population and configuration: bundle sjl-13-001's parts C (determinism, by rule SL9 and three runs of the parse corpus in two orders and on two threads) and D (the Native AOT probe) at the library commit, the model's side tables included in what the determinism runs compare
MET if and only if both are MET as bundle sjl-13-001's rule defines them, read at the library commit.
NOT MET otherwise.
```

## Part H - fuzzing (layer L9)

```rule
evidence class: robustness (not a measurement)
population: the seeds of bundle sjl-14-001's inputs/fuzz-seeds.txt, each with its goal, its count of mutants and the time bound per compile, and the semantics vectors' scripts as seeds of their own, with the same count and bound
configuration: bundle sjl-14-001's part J's session, at the after commit in Release
reading: each mutant is accepted, or refused with a SyntaxError; a finding is any other exception type, a lost process or a compile past the bound
controls: a scratch copy in which the compiler throws on one model fact the seeds reach; the session must report a finding; reverted
MET if and only if no finding is reported and the control is reported.
NOT MET otherwise.
```

## Part I - the deletion search (clause 10)

```rule
evidence class: code fact (not a comparison)
population: SJL-15.5's deletion list member by member as dispositions.md lists it, and "the compiler reads no bridged tree": no reference from Broiler.JS/Broiler.JavaScript.Compiler/ to the bridge (Broiler.JavaScript.Parser/Bridge/) or to a type the bridge builds
configuration: the deletion search script, committed to the bundle with the after commit's change, as bundle sjl-14-001's part K runs its search: at the after commit, over Broiler.JS/ and Broiler.ECMAScript/ outside docs/, each listed member's declarations and references, and the compiler project's references to the bridge, every hit listed with its file and line
controls: a scratch copy of the after commit in which one deleted member is declared again and one compiler file calls the bridge; the search must report both; reverted, and the revert checked
MET if and only if no listed implementation is found, every hit is a member dispositions.md keeps as an obsolete facade over the model, the compiler reads no bridged tree, and both controls are reported.
NOT MET otherwise.
```

## Part J - this engine's compile measurement (template T5; decision D-measure)

```rule
evidence class: measurement
population: the workloads of bundle sjl-14-001's inputs/workloads, as committed with that rule; quantity: the time from source text to the compiled delegate, measured on the calling thread
arms: B the base commit's build; A the after commit's; A-again, the A/A lane
configuration: the harness Broiler.JS/docs/roadmap/Measurement.md names, on the lane the bundle names with its effective configuration; interleaved arms; repetitions and warm-up as Measurement.md fixes them; each lane's condition, that every workload compiles to the outcome the base gives, checked before and after
quantity, noise floor and comparison: Q the median per workload and arm; N = |Q(A) - Q(A-again)|; D = Q(A) - Q(B) against N
lane: the part is judged only on a controlled lane as Measurement.md requires; on a lane that is not controlled the part is void - neither MET nor NOT MET - and its runs are retained and recorded as void
MET if and only if the lane is controlled, every condition passes, and for every workload D <= N.
NOT MET if and only if the lane is controlled and a condition fails or some workload has D > N.
```

**What part J decides.** No gate clause: SJL-15's exit gate has no measurement clause and none is added (decision
D-measure). The part is a rule part, as bundle `sjl-14-001`'s part I is, and on a lane that is not controlled it is void.
No speed claim.

## Revisions

A rule revised after any run it judges has been seen is a new dated file in this directory. It quotes this one whole
and says it was written afterwards, and its decision is then weaker evidence. A revision written before any run it
judges, as the population of part D may need, is a new dated file of the same kind, which says so.

## What this file does not decide

- **Clause 10's code fact beyond part I**, read from the tree at the after commit, which the bundle retains.
- **Broiler.VM's clauses 4 to 9**, which Broiler.VM's bundle `sjl-15-001` judges.
- **The model's design in detail**, SJL-15.2's under JSD-0080's contract.
- **Each publication of the shared stream**, the owner's (JSD-0083's decision D30).
- **A speed claim of any kind.**
````
