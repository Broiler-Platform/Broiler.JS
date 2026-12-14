# Bundle SJL-15-001's decision rule (Broiler.JS), revised on 2026-12-08, after SJL-15.5's scratch steps were seen and before any judged run: two sloppy parse-corpus variants, refused at the base and accepted after at the configuration K, admitted at part C by row, as the owner's answer 59a of 2026-12-07 names, and nothing wider

**Written:** 2026-12-08, at milestone SJL-15 (work package SJL-15.5), stage B-0, read at Broiler.JS
`783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45; `origin/main`, read
by `git ls-remote` the same day, unmoved) and at SJL-15.5's local branch `sjl-15-5`, whose head is
`38c38f8fee33a84e76ee78c9001bf3e930a7c916` ("commit 1c"), nothing pushed. It is written **after SJL-15.5's scratch steps
were seen**: the reference run at `783e5759` (stage A-2); commits 1, 1a, 1b and 1c and their gated scratch steps a to e
(stage A-3, parts 1 to 3); the gated scratch steps of commit 2's candidates `e44f57f7`, `358fec68` and
`27d7db41c4a4d4a03ec7379e6a3b4631d7af6069` (dangling objects over commits 1a and 1c, never committed), the last one's steps
a to d and its step e's first subset taken from 2026-12-06T21:35:55Z to 2026-12-07T00:14:48Z (stage A-3, part 4); and the
development checks of commit 3's drafts, the last of them on `8e9c4b4f` (2026-12-06T21:42:32Z to 21:48:29Z), which are
scratch and decide nothing. Each was taken in scratch, outside this bundle, from a clean `git archive` of its commit, in
the steps the revision of 2026-12-04b names, and none of them is a run of this rule: the rule reads "**No run is taken
before the base it names exists**: an output taken at another commit, a "before" output at the rule commit among them,
is not a run of this rule and decides nothing." (`decision-rule.md:81-83`), and SJL-15.5's base commit does not exist.
**No judged run of this rule has been taken or seen.** Seen before it was written, besides those steps: the revisions of
2026-12-03, 2026-12-03b, 2026-12-03c, 2026-12-04, 2026-12-04b, 2026-12-05 and 2026-12-06 and what each says it saw;
SJL-15.5's predeclared list of expected differences with its three addenda (scratch, hashed before the steps they bound);
the stop records and reviews of those steps; part C's classifier as hashed on 2026-12-03 (`classify_c.py`, SHA-256
`6477d52f87ca398e98859bfdbb654c35fa81f91a00bd0e01d45386840c2c9a8b`, filed under `tools/part-c/` beside this file); and
readings of this repository's tree at `783e5759` by `git show`. **Owner:** the Broiler.JS maintainer. **Reviewer:** none;
every role is one person (the programme's EX-30), and this revision does not claim that anyone independent has read it.

**When it was fixed, and when it is filed.** This text was fixed, and its SHA-256 logged with the time, at stage B-0,
before it was added to the records branch that files it with the revisions of 2026-12-03 to 2026-12-06, and before any
run of this rule. That branch merges before the base commit exists.

**Whose decision.** This revision is filed by the owner's answer 59a of 2026-12-07, an answer of the owner's own, not one
taken under the owner's direction of 2026-10-18, given after SJL-15.5's scratch steps named above were seen and before
any judged run. It is quoted below exactly as the session's record of the owner's answers holds it: the question, the
chosen option's label and text, and the labels of the options not taken. **The chosen option's text is this file's
decision.** Everything this file says beyond those words, namely where the two variants and the deleted check stand,
the citation of the specification's steps, and how part C's hashed classifier and its MET line read the two, is the
session's reading of the chosen option, labelled where it stands, and the owner may overturn it.

- 59a (Q-155-26, SJL-15.5; asked 2026-12-07 ~20:45Z, before any judged SJL-15.5 run, while W2-8b ran). Q: J000072 `async function f(a, a) {}` and J001979 `function* g(a, a) {}` (sloppy), admitted by answer 50a "beside SJL-15.5's predeclared list, not a class of this rule", move at K from refused to accepted; part C's hashed classifier has no class for a move to acceptance, so part C cannot read MET while they move. How should the judged reading treat them?
  Chosen: "Admit the two by row now (Recommended)" - before any judged run, a dated rule file admits at part C exactly these two K moves (J000072, J001979 sloppy; refused at the base, accepted after), by row, with the deleted check and ECMA-262 15.5.1, 15.8.1, as 50a admitted them to the list; it says it was written after SJL-15.5's scratch steps were seen. Strict variants stay refused; nothing else widens. A part A row of the same kind, if B-2's mandatory local test262 shows one, comes to the owner by row then, before B-5 and B-6.
  Not taken: "Admit by cause, at C and A"; "Read 50a as already admitting them"; "Leave them regressions".

Answer 59a is carried here as its chosen text says ("a dated rule file admits at part C exactly these two K moves"). It
changes no rule of Broiler.VM's or of any other bundle.

**The rule revised** is [`decision-rule.md`](decision-rule.md) as blob `0ea0ace2a2f2a180bbf037cdc84c35a4b4c9b77e`
(SHA-256 `61f73147e40ca4c8e59a3508239e92562449a95b2ce0efec08c7b6439adb0f12`), as revised on 2026-11-17 by
[`decision-rule-revised-2026-11-17.md`](decision-rule-revised-2026-11-17.md), blob
`e97aa70b71cd030b74905a5fd64601aa5b7de1be` (SHA-256 `28921ea017580b8d0aa93e13db0cdaff110b0920700b1330437b97afbbb27110`),
on 2026-12-03 by [`decision-rule-revised-2026-12-03.md`](decision-rule-revised-2026-12-03.md) (SHA-256
`fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33`),
[`decision-rule-revised-2026-12-03b.md`](decision-rule-revised-2026-12-03b.md) (SHA-256
`5daa66329699310644630cf727e660203b1f4cb27543dbcfe6cf6c1e2cbd4922`) and
[`decision-rule-revised-2026-12-03c.md`](decision-rule-revised-2026-12-03c.md) (SHA-256
`c9321be1e0b87ad26f9c9440736e3e2e0c77886518205a07e19d9249035a2fd4`), on 2026-12-04 by
[`decision-rule-revised-2026-12-04.md`](decision-rule-revised-2026-12-04.md) (SHA-256
`e1ef476967e4ce9913b2ac128a1fcbb8b2aa307996ae62441655631e68e31215`, logged 2026-12-04T11:27:19Z) and
[`decision-rule-revised-2026-12-04b.md`](decision-rule-revised-2026-12-04b.md) (SHA-256
`4fa6af5b06cd9ffd64691f34a94ef3c66957ca99049f4dd2cf5756299e67e0f5`, logged 2026-12-04T23:18:07Z), on 2026-12-05 by
[`decision-rule-revised-2026-12-05.md`](decision-rule-revised-2026-12-05.md) (SHA-256
`3c376afe502e60a4a95c8e213db432616f5eb54fe27ba1c7fc71837ae1b709ab`, logged 2026-12-05T10:11:49Z), and on 2026-12-06 by
[`decision-rule-revised-2026-12-06.md`](decision-rule-revised-2026-12-06.md) (the owner's answers 53a and 53b; SHA-256
`11db640903dc2f6238d81275c3053487c960c592d26c637524c4420ab3fb96dd`, logged 2026-12-06T21:31:42Z). **This is the rule's
ninth revision.** It revises part C only where answer 59a says (item 1 below); the earlier revisions stand otherwise, the
revision of 2026-12-05's item 1 among them. The rule is quoted whole at the end of this file, as the revision of
2026-11-17 quotes it, and no earlier file is edited, as the rule's section "Revisions" requires. **Its name** is the
rule's file name with `-revised-` and the date; the name decides nothing.

**The rule commit is unchanged.** The revision of 2026-11-17 reads the rule commit as "the last commit on this branch
that changes `decision-rule.md` or this file, with the merge that brings it into the default branch" (its matter 3).
This file changes neither, so the rule commit stays `98f2590db19457972d3b2d6f58c26fbf78b991fb`, brought into the
default branch by `e4e45d3878f4af6ebf4d3bad287abbd1792e1254` (Broiler-Platform/Broiler.JS#1120), as the revisions of
2026-12-03c to 2026-12-06 say.

**When it was written, and what that makes it.** The rule's section "Revisions" reads, whole: "A rule revised after any
run it judges has been seen is a new dated file in this directory. It quotes this one whole and says it was written
afterwards, and its decision is then weaker evidence. A revision written before any run it judges, as the population of
part D may need, is a new dated file of the same kind, which says so." (`decision-rule.md:225-227`). No run of this rule
has been taken, so this file is written before any run it judges; but it is **written after SJL-15.5's scratch steps
were seen**, as answer 59a's chosen text says it must state, and the two moves it admits were first seen in those steps
(the first scratch step of commit 2's first candidate, as the revision of 2026-12-05 records). None of those steps is a
run of this rule, and the section names no such case. As the revisions of 2026-12-04 to 2026-12-06 did, this file states
when it was written, and **whether its decision is weaker evidence because it was written after those scratch steps
were seen is left to the owner**.

## Why it is written

The revision of 2026-12-05 (item 1, the owner's answer 50a) admits `J000072` and `J001979`, sloppy, refused at the base
and accepted after at the configuration K, "beside SJL-15.5's predeclared list, not a class of this rule", because "No
row of `corrections.tsv`, `class-t.tsv` or `class-e.tsv` names an acceptance", and it "changes no class". Part C is MET
"if and only if both runs are complete, the control is reported, and every difference is in C1, E, T or M and is
listed" (`decision-rule.md`, part C). C1, read with its definition ("a difference where the model follows the pinned
text and this engine did not, by a row of [`corrections/corrections.tsv`](corrections/corrections.tsv)",
`decision-rule.md:51-55`), needs a row of that table, and no row of it names either move; E and T are moves to a refusal
(`:41-50`); M is a refusal at both commits with another message (`:56-57`). Part C's classifier, hashed before any
SJL-15.5 scratch run, reads C1 only as "accepted or crashed at the base, refused after with a SyntaxError, the first
code's row in corrections/corrections.tsv" (`tools/part-c/classify_c.py:31-32`), and a move from refused to accepted
reaches its branch "%s at the base, %s after: no class admits it" (`:297`). So, as written, part C could not read MET
while the two move; answer 59a admits them at part C now, before any judged run.

## What changed

1. **Two sloppy parse-corpus variants admitted at part C, by row** (answer 59a). Part C admits, besides the differences
   in C1, E, T and M, exactly these two, each by its row:
   - `J000072`, variant sloppy, entry point K: `async function f(a, a) {}`, refused at the base, accepted after;
   - `J001979`, variant sloppy, entry point K: `function* g(a, a) {}`, refused at the base, accepted after.
   - **The deleted check** (the session's reading of where it stands, which the owner may overturn): at `783e5759`
     `Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768` throws `Duplicate parameter name not allowed in
     this context` wherever a function is strict or is an arrow, a generator, an async function, a method or has
     non-simple parameters, and has a duplicate parameter name (`:761-768`), and SJL-15.5's commit 2 deletes
     `SyntaxValidation` with the compiler's other early-error checks; at the base each variant is refused at K with
     `Broiler.JavaScript.Runtime.JSException:SyntaxError` and that message, as the revision of 2026-12-05 gives it.
   - **The specification** (the session's reading, which the owner may overturn): ECMA-262 15.5.1 (generator function
     definitions) and 15.8.1 (async function definitions) apply the early errors of UniqueFormalParameters to a
     function's FormalParameters only where "the source text matched by FormalParameters is strict mode code"; both
     parameter lists are simple, so in sloppy code a duplicate name is no early error, and the move is toward the
     specification. The revision of 2026-12-05's item 1 gives the same reading.
   - **As 50a admitted them to the list**: the two are the rows of the second addendum to SJL-15.5's predeclared list
     ([`cutover/predeclared/a0/list/predeclared-addendum-2026-12-05.tsv`](cutover/predeclared/a0/list/predeclared-addendum-2026-12-05.tsv),
     SHA-256 `b5b5ea498f3a34b6cc12e08158a1abed70b6281dd62185f8c01edc76cc9f4857`), filed unchanged beside this file.
   - **How part C's hashed classifier and its MET line read them** (the session's reading, which the owner may
     overturn): the classifier is not changed and no class is added. Run as its README in `tools/part-c/` says, it lists
     each of the two, at entry K, kind `outcome`, among its differences and in its `unclassified.tsv` with the basis
     "refused at the base, accepted after: no class admits it" (`classify_c.py:297`). Part C's judged reading reads a
     difference so listed as admitted by this file **only** where its entry, input and variant are one of the two above
     and its base and after outcomes are exactly `refused` (with the type and message the base gives above) and
     `accepted`; it is then "listed" in the MET line's sense by this file and by that listing. Any other unclassified
     difference stays a regression. The classifier's cross-check against `compare_parse_corpus.py acceptance` is read
     as written.

2. **Their strict variants stay refused.** `J000072` and `J001979` in the strict variant, at P and at K, are not
   admitted: a strict variant that moves is a regression of part C, as the revision of 2026-12-05 also says.

3. **Part A, by row, later** (answer 59a's last sentence): a part A row of the same kind (a test262 row that moves from
   refused to accepted because the duplicate-parameter check is deleted), if B-2's mandatory local test262 shows one,
   comes to the owner by row then, before B-5 and B-6. This file admits none at part A.

4. **Nothing else changes**: parts A, B and D to J; every line of the revisions of 2026-12-03 to 2026-12-06 but where
   item 1 says; the header, the classes E, T, C1 and M and their tables; the commits the rule names; the classifier,
   the predeclared list and its addenda, which stay as hashed.

## What it does not admit

- At part C, any move from refused to accepted other than the two item 1 lists, any other move of `J000072` or
  `J001979`, any move of their strict variants, and any other input, variant or entry point.
- At part A, anything: a row of the same kind goes to the owner by row after B-2 (item 3).
- Any class, or any change to `classify_c.py`, its tables or its outputs.

## How it reads

- **By row, and nothing wider.** Answer 59a admits two listed variants at part C by row. It admits no kind and no cause;
  "Admit by cause, at C and A" was not taken.
- **It is written after scratch steps were seen.** SJL-15.5's scratch steps named above were seen before it was written;
  it says so, as answer 59a's chosen text asks, and leaves to the owner whether that makes its decision weaker
  evidence.

## What it decides, and what it does not

- **It decides** that the two sloppy variants of item 1 are admitted at part C by row.
- **It does not change** any class, table, tolerance or bound of the rule or of its earlier revisions, adds no row to
  the corrections, and changes no script.
- **It is written before any judged run** of this rule: in the words of the rule's section "Revisions", "a new dated
  file of the same kind, which says so".
- **It does not decide** whether its decision is weaker evidence; that is the owner's. The session's readings it labels
  are the owner's to overturn.
- **It takes no reading** of any part and declares nothing met.
- **The alternatives not taken** in answer 59a are the owner's, quoted above.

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
