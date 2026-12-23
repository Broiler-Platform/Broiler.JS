# Bundle SJL-15-001's decision rule (Broiler.JS), revised on 2026-12-23, before any judged run: the merges SJL-15.5 landed in, its base commit and its after commit, and the changes merged between them, as the owner's answer to Q-11-4 names

**Written:** 2026-12-23, at milestone SJL-15 (work package SJL-15.5, commit 11), read at Broiler.JS `main`,
`41451f66c2c631fe88240140a373290dc49ea0e6` (Broiler-Platform/Broiler.JS#1234). **No judged run of this rule has been taken or seen.** Seen before it was
written: every check of commits 1 to 11, which this bundle's README records; they compared the engine with itself and with node, and with
test262 on parts of its population, and none is a run of this rule. **Owner:** the Broiler.JS maintainer. **Reviewer:** none; every role is
one person (the programme's EX-30), and this revision does not claim that anyone independent has read it.

**Whose decision.** It is filed by the owner's answer of 2026-12-23 to Q-11-4 of commit 11's design (Broiler.VM,
`docs/javascript-shared-libraries/milestones/sjl-15-5-commit-11-design.md`), which asked:

- Q: The rule's base commit, open since commit 4a?
  Chosen, the first option, by "Build as recommended": "A dated revision of the rule, filed before any judged run: the base stays
  `18345e2b`, the after commit is the merge that ends commit 11, and the fixes merged between are listed".
  Not taken: "the rest as a second window with its own base".

What this file says beyond those words is the session's reading, labelled where it stands, and the owner may overturn it.

**The rule revised** is [`decision-rule.md`](decision-rule.md) as revised last by
[`decision-rule-revised-2026-12-08.md`](decision-rule-revised-2026-12-08.md) (SHA-256 `8665f7c331d80bc8d1d51378c60b54af27354f72c342112521b1da68abb3664d`), which names every revision before it. This is
the rule's tenth revision. No earlier file is edited, and the rule commit is unchanged, as that revision says.

## Why it is written

The rule reads "The after commit is the default-branch merge that lands SJL-15.5, one merge". SJL-15.5 landed in 48 merges by commit
10's records, and commit 11 adds more. The rule provides for that: "If SJL-15.5 had to land in more than one merge, each is named in this
bundle, its base is the first one's first parent, and its after runs are taken at the last one." What it does not provide for is that other
changes went into the default branch between those merges, some of which change what programs answer. A run at the two ends sees both.

## What changed

1. **The base commit is `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d`**, the first parent of `fa2988368`, the first of the merges below. **The after
   commit is the merge that brings in commit 11's records**, the last of SJL-15.5. It carries part I's search script,
   [`tools/part-i/search.py`](tools/part-i/search.py). The bundle's README names it when it exists.
2. **SJL-15.5's merges** are those of the first table, and the merges of commit 11's pull requests, which the README names when they exist.
3. **The other merges between** are those of the second table. The rule's sentence that "the after commit is the only first-parent commit
   that carries any part of SJL-15.5" reads: the merges of item 2 are the only ones.
4. **How a difference that one of those merges makes is read** (the session's reading of "the fixes merged between are listed").
   A difference between the base and the after commit that a merge of the second table makes, and not SJL-15.5, is listed with that merge and
   with its entry in `Broiler.JS/CHANGELOG.md`, and is no regression where it is toward the pinned text's answer. It is shown to be that
   merge's by the row's outcome at the merge and at its first parent. A difference away from the pinned text's answer is a regression, whoever
   made it. *Not taken:* reading each as a C1 correction, since no row of the correspondence names them; and leaving them unread.
5. **The recorded moves of SJL-15.5 itself**, which the README's cut-over notes list by commit, are read the same way, with the note in place
   of the merge (the session's reading too: they are fixes the owner took by row, and the correspondence names few of them).

### SJL-15.5's merges up to commit 10

| Merge | Date | Pull request | What |
|---|---|---|---|
| `fa2988368` | 2026-12-18 | Broiler-Platform/Broiler.JS#1158 | Sjl 15 5 |
| `0c9cb378c` | 2026-12-18 | Broiler-Platform/Broiler.JS#1160 | SJL-15: lower names, literals, templates and new.target from the shared tree (SJL-15.5 commit 4a) |
| `1828cacd9` | 2026-12-20 | Broiler-Platform/Broiler.JS#1162 | SJL-15.5 commit 4b: lower operators and assignment from the shared tree, with the template fix |
| `af55783a9` | 2026-12-21 | Broiler-Platform/Broiler.JS#1188 | SJL-15.5 commit 4c: lower members, calls, new, optional chains and tagged templates from the shared tree |
| `21a2d4332` | 2026-12-21 | Broiler-Platform/Broiler.JS#1189 | SJL-15.5 commit 4d: lower array and object literals from the shared tree |
| `a9978dba2` | 2026-12-21 | Broiler-Platform/Broiler.JS#1190 | SJL-15.5: records after commit 4d |
| `beecb13ba` | 2026-12-22 | Broiler-Platform/Broiler.JS#1191 | SJL-15.5 commit 5a: lower the simple statements and the jumps from the shared tree |
| `816f445a7` | 2026-12-22 | Broiler-Platform/Broiler.JS#1192 | SJL-15.5 commit 5b: lower blocks, statement lists, switch, try and declarations from the shared tree |
| `9a25feeb5` | 2026-12-22 | Broiler-Platform/Broiler.JS#1193 | SJL-15.5 commit 5c: lower the for loops the for-loop pass leaves alone from the shared tree |
| `e0f04c600` | 2026-12-22 | Broiler-Platform/Broiler.JS#1194 | SJL-15.5 commit 5d: the destructuring engine reads the shared tree's patterns |
| `8ca370d78` | 2026-12-22 | Broiler-Platform/Broiler.JS#1195 | SJL-15.5 commit 5e: a switch with a number case and a string case compiles |
| `6bf66f201` | 2026-12-22 | Broiler-Platform/Broiler.JS#1196 | SJL-15.5: records after commit 5 |
| `17c7a43e0` | 2026-12-22 | Broiler-Platform/Broiler.JS#1197 | SJL-15.5, a fix to commit 5d: patterns inside a lexical for head compile again |
| `52f9a4ed3` | 2026-12-22 | Broiler-Platform/Broiler.JS#1198 | SJL-15.5 commit 6a: lower functions from the shared tree |
| `61cf0cb85` | 2026-12-22 | Broiler-Platform/Broiler.JS#1199 | SJL-15.5: find super anywhere in an object literal's method |
| `03e5c4856` | 2026-12-22 | Broiler-Platform/Broiler.JS#1200 | SJL-15.5 commit 6b: lower classes and super calls from the shared tree |
| `6a1dc04de` | 2026-12-22 | Broiler-Platform/Broiler.JS#1201 | SJL-15.5 commit 6c: the Annex B copy-out reads the model |
| `e5b277bc8` | 2026-12-22 | Broiler-Platform/Broiler.JS#1202 | SJL-15.5 commit 6d: the scans over code read the shared tree |
| `3736a1a0c` | 2026-12-22 | Broiler-Platform/Broiler.JS#1203 | SJL-15.5: keep a const loop head as written, and rename only a let head's bindings |
| `5a50f1680` | 2026-12-22 | Broiler-Platform/Broiler.JS#1204 | SJL-15.5 commit 6e: an arrow's own var arguments is a separate variable |
| `00f3b90e6` | 2026-12-22 | Broiler-Platform/Broiler.JS#1205 | SJL-15.5 commit 6f: a class has its name before its static elements run |
| `406089c1a` | 2026-12-22 | Broiler-Platform/Broiler.JS#1206 | SJL-15.5: records after commit 6 |
| `bfd16efd9` | 2026-12-23 | Broiler-Platform/Broiler.JS#1218 | SJL-15.5 commit 9a: a number is read before a later operand changes it |
| `a3a81cf90` | 2026-12-23 | Broiler-Platform/Broiler.JS#1219 | SJL-15.5 commit 9b: `eval` in a loop's update sees the current iteration |
| `5d0444ae2` | 2026-12-23 | Broiler-Platform/Broiler.JS#1207 | SJL-15.5: a function named with an escape gets that name |
| `d4e882751` | 2026-12-23 | Broiler-Platform/Broiler.JS#1208 | SJL-15.5 commit 7a: lower modules, import() and import.meta from the shared tree |
| `9f878e639` | 2026-12-23 | Broiler-Platform/Broiler.JS#1209 | SJL-15.5 commit 7b: the module linker reads the model's module record |
| `ac4cddf21` | 2026-12-23 | Broiler-Platform/Broiler.JS#1210 | SJL-15.5 commit 7c: import() in eval code loads a module not yet loaded |
| `56503a9c2` | 2026-12-23 | Broiler-Platform/Broiler.JS#1211 | SJL-15.5: records after commit 7 |
| `4195ea5e5` | 2026-12-23 | Broiler-Platform/Broiler.JS#1212 | SJL-15.5 commit 8a: read eval code and its calls from the shared tree |
| `8d99eb02e` | 2026-12-23 | Broiler-Platform/Broiler.JS#1213 | SJL-15.5 commit 8b: a logical assignment names a function only where it should |
| `dc6f30e0a` | 2026-12-23 | Broiler-Platform/Broiler.JS#1214 | SJL-15.5 commit 8c: a direct eval among the parameters sees arguments |
| `be6449644` | 2026-12-23 | Broiler-Platform/Broiler.JS#1215 | SJL-15.5 commit 8d: eval code looks a deleted variable's name up again |
| `8e5e29fdc` | 2026-12-23 | Broiler-Platform/Broiler.JS#1216 | SJL-15.5 commit 8e: a direct eval's call drops two unneeded lists |
| `23e50ce95` | 2026-12-23 | Broiler-Platform/Broiler.JS#1220 | SJL-15.5: the record of commits 8a to 8e |
| `0dd363d5b` | 2026-12-23 | Broiler-Platform/Broiler.JS#1221 | SJL-15.5 commit 9c: the right side of `+=` and `||=` is compiled once |
| `3027c3ca2` | 2026-12-23 | Broiler-Platform/Broiler.JS#1222 | SJL-15.5 commit 9d: a plan of each loop, from the shared tree |
| `085b091d6` | 2026-12-23 | Broiler-Platform/Broiler.JS#1223 | SJL-15.5 commit 9e: the number analyses read the shared tree |
| `02779dbe1` | 2026-12-23 | Broiler-Platform/Broiler.JS#1224 | SJL-15.5 commit 9f: guarded arithmetic reads the shared tree |
| `eb4109d45` | 2026-12-23 | Broiler-Platform/Broiler.JS#1225 | SJL-15.5 commit 9g: loops with their own variables come from the shared tree |
| `9f7b9f118` | 2026-12-23 | Broiler-Platform/Broiler.JS#1226 | SJL-15.5 commit 9h: `||=` stores nothing when it does not assign |
| `c6625fe65` | 2026-12-23 | Broiler-Platform/Broiler.JS#1227 | SJL-15.5: the record of commits 9a to 9h |
| `daf5350eb` | 2026-12-23 | Broiler-Platform/Broiler.JS#1228 | SJL-15.5 commit 10a: a called function no longer sees the caller's `with` object |
| `9c08056b8` | 2026-12-23 | Broiler-Platform/Broiler.JS#1229 | SJL-15.5 commit 10b: the compiler lowers the shared tree alone |
| `a5ba78925` | 2026-12-23 | Broiler-Platform/Broiler.JS#1230 | SJL-15.5 commit 10c: the compiler's scopes hold the shared tree's nodes |
| `9f8679f71` | 2026-12-23 | Broiler-Platform/Broiler.JS#1231 | SJL-15.5 commit 10d: the compiler parses without the bridge |
| `17f72b515` | 2026-12-23 | Broiler-Platform/Broiler.JS#1232 | SJL-15.5 commit 10e: `FreeNameScan` answers from the semantic model |
| `84a45befe` | 2026-12-23 | Broiler-Platform/Broiler.JS#1233 | SJL-15.5: the record of commits 10a to 10e |

### The other merges between

Broiler-Platform/Broiler.JS#1162 is in the first table and brought fixes of its own besides commit 4b: its branch had merged
Broiler-Platform/Broiler.JS#1164, #1172 and #1174, on names in eval code and in `with`. Their changelog entries are of 2026-12-18 and 2026-12-20, and item 4
reads them as if they stood in this table.

| Merge | Date | Pull request | What |
|---|---|---|---|
| `a7367d0e2` | 2026-12-18 | no pull request | Update review workflows |
| `6c0db8761` | 2026-12-18 | Broiler-Platform/Broiler.JS#1159 | SJL: prune finished evidence and condense the shared-libraries plan |
| `2ec47a856` | 2026-12-20 | Broiler-Platform/Broiler.JS#1175 | Give each loop iteration of a generator its own bindings |
| `c207601c7` | 2026-12-20 | Broiler-Platform/Broiler.JS#1173 | Write the function's binding in a first-use assignment to arguments |
| `04906d497` | 2026-12-20 | Broiler-Platform/Broiler.JS#1176 | Let an array pattern's value stand anywhere in an expression |
| `94deed18a` | 2026-12-20 | Broiler-Platform/Broiler.JS#1177 | Iterate a spread where it stands, with the array's own iterator in an array literal |
| `c8ee510d1` | 2026-12-20 | Broiler-Platform/Broiler.JS#1178 | Keep the stack level where a generator's jump leaves a try |
| `c57ed33fa` | 2026-12-20 | Broiler-Platform/Broiler.JS#1180 | Let a function expression in a generator refer to its own name |
| `6e4e48cb7` | 2026-12-21 | Broiler-Platform/Broiler.JS#1163 | Test typeof in a conditional as typeof answers, and read its operand once |
| `abf583aec` | 2026-12-21 | Broiler-Platform/Broiler.JS#1181 | Run the field initializers of a class without a constructor in a frame of their own |
| `dce7cfd3d` | 2026-12-21 | Broiler-Platform/Broiler.JS#1179 | Give a direct eval's caller variables to everything its code creates, and to nothing else |
| `8fb511de8` | 2026-12-21 | Broiler-Platform/Broiler.JS#1186 | Let two M6 validation tests stand on their own |
| `adc055646` | 2026-12-21 | Broiler-Platform/Broiler.JS#1170 | Test that a name a direct eval introduced keeps its value at the next eval or with |
| `bc65dd544` | 2026-12-21 | Broiler-Platform/Broiler.JS#1169 | Resume a generator with undefined when a step sends no value |
| `aa123f6ef` | 2026-12-21 | Broiler-Platform/Broiler.JS#1182 | Keep the variables around a direct eval out of code it calls |
| `04130442c` | 2026-12-21 | Broiler-Platform/Broiler.JS#1184 | Give new.target in a field initializer no value beside a written constructor too |
| `6b40771fb` | 2026-12-21 | Broiler-Platform/Broiler.JS#1187 | Resolve a field initializer's names in the class's scope beside a written constructor |
| `ddf3621af` | 2026-12-23 | Broiler-Platform/Broiler.JS#1217 | A CommonJS module's top-level declarations are its own |
| `41451f66c` | 2026-12-23 | Broiler-Platform/Broiler.JS#1234 | Two threads can call `Eval` on one context |

## What it does not change

- Any part's population, configuration, comparison, class, table, tolerance or bound, but for items 4 and 5.
- Part J: its arms are the base commit's build and the after commit's. Its quantity is the time from source text to the compiled delegate, which the
  harness takes first and by a whole compile. Commit 11c changes what the harness calls `parse`, which part J does not read.
- It takes no reading of any part, and declares nothing met.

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
