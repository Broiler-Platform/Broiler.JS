# Bundle SJL-15-001: Broiler.JS on the shared semantic model

**Rules, records, probes and the `semantics` vectors' runs only. Nothing here is a verdict, and no run of the rule has been taken.**

*(Noted 2026-11-24, after part B's runs at the first model commit.)* The line above reads "Nothing here is a verdict, and
no run of the rule has been taken." The rule's first runs are now here: part B's at the first model commit `be6c4a5c` and
its first parent, in `part-b-be6c4a5c/`, with a per-part reading limited to the model
commits taken so far (the note of 2026-11-24 on part B's runs, below); nothing here is a verdict of the milestone. The
line is left as written.

**Written:** 2026-11-17, at milestone SJL-15 (work packages SJL-15.0 and SJL-15.1, Broiler.JS's half) of the shared
JavaScript libraries programme, Broiler.VM's `docs/javascript-shared-libraries/milestones/sjl-15-static-semantics.md`.
This repository's records are `docs/roadmap/SharedLibraries.md`, sections "Static semantics (SJL-15.1)" in "Area
verdicts" and "Shared static semantics (SJL-15)", with the decisions that bind this repository by Broiler.VM's JSD-0088's
names and numbers and this repository's own decisions of 2026-11-17. Broiler.VM's half is its bundle `sjl-15-001` and
JSD-0088 (merged in Broiler-Platform/Broiler.VM#214 as `0ddc146f`, and the owner's answer to its decision D-census in
Broiler-Platform/Broiler.VM#215 as `626e4ed8`; observed). **Base:** this bundle was written from Broiler.JS `6fda6ca4`
(Broiler-Platform/Broiler.JS#1119) and Broiler.VM `5e90bfe4` (Broiler-Platform/Broiler.VM#216), each repository's
default branch on 2026-11-17.

## What it holds

| File | What |
|---|---|
| [`decision-rule.md`](decision-rule.md) | The rule: ten predeclared parts, A to J, filed before any change it judges (no model beyond the declarations walk, no model merge, no cut-over, no deletion); it holds no figure |
| [`decision-rule-revised-2026-11-17.md`](decision-rule-revised-2026-11-17.md) | The rule's first revision, written before any run it judges: a model commit's conditions on Broiler.VM's merges, what part J decides, the commit that carries the class tables and the column, and part D's input; it quotes the rule whole *(row added 2026-11-17, after review)* |
| [`decision-rule-revised-2026-12-23.md`](decision-rule-revised-2026-12-23.md) | The rule's tenth revision, written before any judged run: SJL-15.5's merges by name, its base commit `18345e2b` and its after commit, and the changes merged between them *(row added 2026-12-23; those of 2026-12-03 to 2026-12-08 are named by it and by each other)* |
| [`tools/part-i/`](tools/part-i/search.py) | Part I's deletion search, with its two controls *(row added 2026-12-23)* |
| [`decision-rule-revised-2026-12-23b.md`](decision-rule-revised-2026-12-23b.md) | The rule's eleventh revision, written before any judged run: part D admits the one test commit 10e deleted, and runs its sources instead *(row added 2026-12-23)* |
| [`decision-rule-revised-2026-12-23c.md`](decision-rule-revised-2026-12-23c.md) | The rule's twelfth revision, written after the first judged runs were seen: a second after commit, with the fix of part A's one regression *(row added 2026-12-23)* |
| [`judged-runs.md`](judged-runs.md), with [`tools/judged-runs/`](tools/judged-runs/run.sh), [`tools/attribute/`](tools/attribute/attribute.py), [`tools/part-d/`](tools/part-d/Program.cs), [`controls-edits/`](controls-edits/README.md) and [`collect-part-j.py`](collect-part-j.py) | How the judged runs are taken, and their tools, filed before the first *(row added 2026-12-23)* |
| [`comparison/`](comparison/README.md), with `base/`, `after/` and `controls/` | The judged runs of parts A, C, D, E, H and I, taken 2026-12-23, and their comparison: one regression at part A, and nothing declared yet *(row added 2026-12-23)* |
| [`comparison-2/`](comparison-2/README.md), with `after-2/` and `controls-2/` | The judged runs at the second after commit, taken 2026-12-24, and their comparison: parts A, C, D, E, H and I read met; part J is not run *(row added 2026-12-24)* |
| [`admissions/`](admissions/README.md) | The dated texts that admitted moved answers at commits 3a, 3b and 3e *(row added 2026-12-23)* |
| [`inputs/closure-suites.txt`](inputs/closure-suites.txt) | Part D's population, the closure-sensitive suites, each test class with its file's digest at `6fda6ca4` and how it entered the list |
| [`dispositions.md`](dispositions.md) | SJL-15.5's deletion list member by member, and the disposition of every public type it empties (SJL-D-25), this engine's half of X6 |
| [`correspondence-broiler-js.md`](correspondence-broiler-js.md) | This engine's column of Broiler.VM's correspondence, read from code at `6fda6ca4`, each row with its class across both engines (decisions D-x2 and D-js-column), and its findings J1 to J7 |
| [`probes/`](probes/README.md) | The probes that settle the rows a reading cannot, run on both engines' default branches, every answer recorded beside the specification's |
| [`corrections.md`](corrections.md) and [`corrections/`](corrections/class-t.tsv) | The classes E and T and the corrections C1, each by row, before any run, written by [`tools/write_lists.py`](tools/write_lists.py) from the stage table and the probes |
| [`engine/`](engine/commands.txt) | The `semantics` vectors' runs: each engine's first run on corpus revision 42, with its negative control; both engines' runs on revision 43 as drafted, for the vectors it adds; and both engines' runs on revision 43, with their negative controls. Not runs of the rule *(noted 2026-11-24, at corpus revision 44: the folder also holds both engines' runs on revision 44 as drafted, for the vectors it adds, and both engines' runs on revision 44, with their negative controls; the cell is left as written)* |
| `part-b-be6c4a5c/` | Part B's runs at the first model commit `be6c4a5c` and at its first parent `8b1fa311`, with their comparison and the push runs at `be6c4a5c` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-24, after those runs)* |
| `part-b-6c61879b/` | Part B's runs at the second model commit `6c61879b` and at its first parent `2259fd4a`, with their comparison and the push runs at `6c61879b` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-25, after those runs)* |
| `part-b-d87044c9/` | Part B's runs at the third model commit `d87044c9` and at its first parent `77fe27aa`, with their comparison and the push runs at `d87044c9` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-25, after those runs)* |
| `part-b-56272150/` | Part B's runs at the fourth model commit `56272150` and at its first parent `9ae6aee0`, with their comparison and the push runs at `56272150` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-25, after those runs)* |
| `part-b-4d8aa93a/` | Part B's runs at the fifth model commit `4d8aa93a` and at its first parent `746591d2`, with their comparison and the push runs at `4d8aa93a` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-26, after those runs)* |
| `part-b-84d84cc3/` | Part B's runs at the sixth model commit `84d84cc3` and at its first parent `d3e64b4d`, with their comparison and the push runs at `84d84cc3` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-26, after those runs)* |
| `part-b-30af0dad/` | Part B's runs at the seventh model commit `30af0dad` and at its first parent `4e27f13d`, with their comparison and the push runs at `30af0dad` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-26, after those runs)* |
| `part-b-2c48beb1/` | Part B's runs at the eighth model commit `2c48beb1` and at its first parent `59ccb11c`, with their comparison and the push runs at `2c48beb1` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-27, after those runs)* |
| `part-b-950bea8f/` | Part B's runs at the ninth model commit `950bea8f` and at its first parent `26c6d6ec`, with their comparison and the push runs at `950bea8f` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-27, after those runs)* |
| [`part-b-159fd811/`](part-b-159fd811/README.md) | Part B's runs at the tenth model commit `159fd811` and at its first parent `b92ef028`, with their comparison and the push runs at `159fd811` of both workflows that run the test projects of `Broiler.JS.slnx`; runs of the rule *(row added 2026-11-28, after those runs)* |
| [`library-runs-159fd811/`](library-runs-159fd811/README.md) | Parts F and G of the rule, and bundle `sjl-13-001`'s part E as the rule applies it, at stage 8's commit `159fd811` (decision D-js-library-runs): part F's checklist, site listing, bundle `sjl-13-001`'s part H's controls, library-level run and control; part G's part C runs with K1 and K2, its part D local publications and Shared libraries' push run at `159fd811`; and the rules' checks; runs of the rule *(row added 2026-11-28, after those runs)* |
| [`tools/model_check.py`](tools/model_check.py) | Part F's checklist: the semantic model's public members against the milestone's facts and JSD-0080's rows, extending bundle `sjl-13-001`'s `contract_check.py` without editing it, with an outcome line per listing and per control of bundle `sjl-13-001`'s part H (decision D-js-part-f-tools) *(row added 2026-11-27, before any run of part F)* |
| [`tools/row_sites.py`](tools/row_sites.py) | Part F's listing, per `semantics` row of the stage table, of the library's sites that report it, read from the library's code and the stage table; it judges nothing (decision D-js-part-f-tools) *(row added 2026-11-27, before any run of part F)* |
| [`tools/broiler-vm-inputs.sha256`](tools/broiler-vm-inputs.sha256) | The Broiler.VM commit whose JSD-0080 and SJL-15 milestone file the checklist reads, with each file's SHA-256 *(row added 2026-11-27, before any run of part F)* |
| [`stage-9/`](stage-9/listing-e4b6b49e-159fd811.md) | Stage 9's listing: by merge, every source change from tag `ecmascript-v0.1.0-preview.11` (`e4b6b49e`) to stage 8's commit `159fd811` for the four packages Broiler.VM pins, with the build, workflow, test and gate inputs outside their folders labelled, the raw `git` outputs in [`stage-9/raw/`](stage-9/raw/) and their commands in [`stage-9/commands.txt`](stage-9/commands.txt), for JSD-0083's decision D30's syntax-half check; a record, not a run of the rule, and it classifies nothing *(row added 2026-11-28, at SJL-15.2 stage 9)* |
| [`hashes.txt`](hashes.txt) | The SHA-256 of every other file of the bundle |

*(Added 2026-12-27.)* **The raw run output of this bundle is pruned.** Of `base/`, `after/`, `after-2/`, `controls/`, `controls-2/`, `library-runs-159fd811/`, `part-b-159fd811/` and `probes/runs/` only the
READMEs, the commands and the lists of findings are left, and of `comparison/`, `comparison-2/` and `engine/` everything but the large files. All of it is in git at `d74837ce`, and [`manifest.json`](manifest.json) names every file as
it was there by its SHA-256. **Part J is not taken**, by the owner's decision of that day.

## What it will hold

Each named by the rule, retained when its run is taken, with the commit it ran at: part A's hosted runs at the base and
after commits; part B's identity runs at each model commit after W2; parts C, D, E, H and I's local runs; parts F and G's
runs at the library commit; part J's runs, void on a lane that is not controlled (decision D-measure); and `manifest.json`
(decision D56), written by the bundle's collector at the evidence step.

## The commits

- **The rule commit**: the last commit on this bundle's branch that changes `decision-rule.md`, and with it the merge
  that brings it into the default branch, named here when it exists. The rule is filed by that merge, before any model
  merge, and is never rewritten after it.
- **The model commits, the library commit, the base commit and the after commit**: named here when each exists, as the
  rule's section "The commits, named before they exist" defines them.

*(Noted 2026-11-17, after review, before any run of the rule.)* The rule commit was defined above as "the last commit on
this bundle's branch that changes `decision-rule.md`", which is `31ad8140`, a commit that carries none of
`corrections.md`, its tables, this engine's column or the probes, though the rule says they are "Committed in the same
change". They were added in `750630fb`, after the records and corpus revision 42, while Broiler.JS's first run on
revision 42 was being taken and before any result of any vector run had been seen. By the rule's revision of 2026-11-17
(matter 3), "the same change" is this branch's change, filed by its one merge, and **the rule commit is the last commit
on this branch that changes `decision-rule.md` or `decision-rule-revised-2026-11-17.md`**, with that merge: it carries
the rule, its revision, the class tables, the column and the probes together. The same revision says that a model commit
lands after Broiler-Platform/Broiler.VM#214 and after the Broiler.VM change of decision D-x2 have merged, each observed
and named here, rather than descending from them (matter 1).

*(Noted 2026-11-17, after review.)* Three files' prose was revised in place after the `semantics` vectors' first runs
(revision 42) had been seen: `corrections.md`, `correspondence-broiler-js.md` and `probes/README.md`, each in
`1f1f2bab` and again after review. Each holds a dated note quoting what was replaced. The class tables under
`corrections/` are as first committed in `750630fb` but for one row of `corrections.tsv`, C1's row of probe
`V046-EA0006`, moved from EA0006 to EA0007 after review, when the probe was found to test EA0007's step
(`corrections.md`'s note); no run of the rule had been taken. The `semantics` vectors do not yet hold the eval-code
inputs of probes V029, V030 and V046, which the probes show and revision 43 did not carry: they are next, by decision
D-js-revisions' note of 2026-11-17 in `docs/roadmap/SharedLibraries.md`.

**Owner:** the Broiler.JS maintainer. One person holds every role (the programme's EX-30, recorded in Broiler.VM), and
nothing here has been read by anyone but its author.

**What this repository's half leaves to Broiler.VM.** The column and the deletion list reach Broiler.VM's bundle
`sjl-15-001` and JSD-0088 by a dated note in a Broiler.VM change of its own (decision D-x2), which this change does not
make; until it merges, JSD-0088 records no row's class across both engines, and no SJL-15.2 code merges.

*(Noted 2026-11-18, before any run of the rule and before any SJL-15.2 code.)* The paragraph above, after its lead-in,
reads "The column and the deletion list reach Broiler.VM's bundle `sjl-15-001` and JSD-0088 by a dated note in a
Broiler.VM change of its own (decision D-x2), which this change does not make; until it merges, JSD-0088 records no
row's class across both engines, and no SJL-15.2 code merges." That change has merged:
**Broiler-Platform/Broiler.VM#217, merged as `450c785fd7773bf761c8bd857f9e4bc3dedd9869`** (first parent `5e90bfe4`) on
Broiler.VM's default branch, observed in Broiler.VM's history at `32b0fad0`. It fills the column "Broiler.JS" of
Broiler.VM's bundle `sjl-15-001`'s `correspondence.md` from this bundle's
[`correspondence-broiler-js.md`](correspondence-broiler-js.md), by the dated note of 2026-11-17 in Broiler.VM's
`correspondence.md`, and adds JSD-0088's dated note completing X2 and X6, which reads "No row's class is unknown" and
"Both engines' halves of X2 and X6 are then filed; this note meets no clause and moves no gate." This bundle's own
change had merged before it, in Broiler-Platform/Broiler.JS#1120 as `e4e45d38`.

**What that merge unblocks, by the rule's words.** The rule's revision of 2026-11-17, matter 1, says of a model commit
that "**it lands after** Broiler.VM's SJL-15.1 rule has merged (Broiler-Platform/Broiler.VM#214, `0ddc146f`,
observed) **and after** the Broiler.VM change that carries this engine's column and JSD-0088's dated note completing X2
and X6 has merged (decision D-x2), each merge observed and named, with its commit, in this bundle's README before any
run at the model commit is taken." The first merge is named in this README's opening paragraph; this note names the
second, with its commit. A merge of SJL-15.2 that lands from now on lands after both, and the paragraph above's "until
it merges" has passed.

**What it does not unblock.** It lets no SJL-15.2 code merge by itself. The eval-code inputs come first: this README's
note above reads "The `semantics` vectors do not yet hold the eval-code inputs of probes V029, V030 and V046, which the
probes show and revision 43 did not carry: they are next, by decision D-js-revisions' note of 2026-11-17", and that
note, in `docs/roadmap/SharedLibraries.md`, puts them in "a later corpus revision of the area, classified on both
engines' runs as revision 43's additions were, before any SJL-15.2 code merges". Broiler.VM's bundle `sjl-15-001`'s
README, as Broiler-Platform/Broiler.VM#217 left it, lists the same in "What waits, in order": "Broiler.JS's later
corpus revision with the eval-code inputs of probes V029, V030 and V046, classified on both engines' runs, before any
SJL-15.2 code". No such revision exists yet: `conformance/vectors/REVISIONS.md` ends at revision 43. SJL-11.5's hold
binds as well: the rule reads "None lands while SJL-11.5's bases are held (bundle `sjl-11-001`'s README, decision
D16)", and its revision leaves it: "The rest of the definition (W2, the dark windows of bundle `sjl-14-001`, SJL-11.5's
hold) is unchanged." No SJL-15.2 merge lands while those bases are held. This note names a merge and judges nothing;
the paragraph above is left as written.

*(Noted 2026-11-24, at corpus revision 44, before any SJL-15.2 code.)* The note above reads "No such revision exists
yet: `conformance/vectors/REVISIONS.md` ends at revision 43." This change adds it: corpus revision 44 (that file's row
44) adds the eval-code inputs of probes V029, V030 and V046 as `DirectEval` vectors, `since: 44`, and classifies both
engines' runs on them as revision 43's additions were, in `scripts/conformance/semantics-divergences.txt`: Broiler.JS's
at the default branch's engine `4f697339`, after SJL-14's W2, and Broiler.VM's at its origin/main `90e4cd24` from a
scratch pin. The runs and their commands are in [`engine/`](engine/commands.txt). Broiler.JS differs on V046's input
alone, accepting it (row DE3, a correction of Broiler.JS, C1's row EA0007); Broiler.VM differs on none of them, so the
vectors do not show the answer row AB1 of the correspondence records for Broiler.VM on probes V029 and V030, whose
sources ran as an indirect eval's code. The revision lands by this change's merge. It is no run of the rule, lets no
SJL-15.2 code merge by itself and judges nothing; the note above is left as written.

*(Noted 2026-11-24, at SJL-15.2 stage 1, written before any run of the rule.)* **The first model commit.** SJL-15.2's
stage 1, the model's foundation, changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the canonical dump in
`Broiler.ECMAScript/runners/SyntaxDump.cs`: the merge that lands it will be the first model commit after W2
by the rule's "The commits, named before they exist", and is named here once it exists. It lands after
Broiler-Platform/Broiler.VM#214 and #217, each named above with its commit, and after corpus revision 44. **Part B is
taken after that merge, against its first parent** (decision D-js-part-b-method, recorded in
`docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)" by this change): bundle `sjl-12-001`'s tool
built and run as the rule says at the merge and at its first parent, each from a clean `git archive`; compared per
input, variant and entry point by `scripts/compliance/compare_parse_corpus.py`, and per input by the dumps' hashes; with
the push runs at the merge of both workflows that run the test projects of `Broiler.JS.slnx`,
`.github/workflows/ci.yml` and Shared libraries (`.github/workflows/shared-libraries.yml`), imported here as bundle
`sjl-14-001`'s `bridge/w1-ci/` imported W1's; and nothing merged to the default branch after it until its ci.yml push run
has concluded, since a later push to the default branch cancels it. **Part B's reading at each model commit is limited
to the model commits taken so far**, each named, as bundle `sjl-14-001`'s reading of its own part B was limited to the
commits it had taken; the part's verdict waits for the last model commit before the base commit.

**How parts F and G will include the model, by stage 8** (decisions D-js-adapter, D-js-part-g, D-js-part-f-checklist and
D-js-library-runs, each recorded in the same section by this change): a library-level adapter for the `semantics`
vectors' `ScriptEvaluation` and `DirectEval` operations from stage 2, answering only the rows the model reports, and
growing stage by stage; the canonical dump's model section, which this change adds to
`Broiler.ECMAScript/runners/SyntaxDump.cs`, requested by the corpus runner's dump mode and by the Native AOT probe by
stage 8, with part G's control K2 planting a hash-ordered model side table; part F's checklist, a script in this bundle's
`tools/` that extends bundle `sjl-13-001`'s `tools/contract_check.py` to the milestone's facts, committed before any run
of part F, with part H's two controls; and parts F, G and E taken at stage 8's commit after its merge, each read as at
the library commit if no model commit lands before the base commit, and taken again at the actual library commit if one
does. No rule file is added or edited. This note names a merge to come and judges nothing.

*(Noted 2026-11-24, after SJL-15.2 stage 1's merge.)* **The first model commit is
`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`**, the merge of Broiler-Platform/Broiler.JS#1132 (head `f0418c36`), whose
first parent is `8b1fa311da6af71baac6378e8b4f8597a99c1312` (Broiler-Platform/Broiler.JS#1131, corpus revision 44). It
changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`,
among others the canonical dump in `Broiler.ECMAScript/runners/SyntaxDump.cs` and, moved to run alone,
`Broiler.JS/Broiler.JavaScript.Integration.Tests/Issue966InertEvalTests.cs`'s timing test, and descends from W2
(`83a9bd82`). The note above reads that the merge landing stage 1 "will be the first model commit
after W2 by the rule's "The commits, named before they exist", and is named here once it exists"; this names it. The
section's second item, which says of the model commits, the library commit, the base commit and the after commit
"named here when each exists", is left as written: the library commit, the base commit and the after commit do not
exist yet.

*(Noted 2026-11-24, after part B's runs at `be6c4a5c`.)* **Part B at the first model commit.** The note of 2026-11-24 at
SJL-15.2 stage 1 reads "Part B is taken after that merge, against its first parent". It is taken, in
`part-b-be6c4a5c/`: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at both commits,
built and run as the rule says from a clean `git archive` of `be6c4a5c` and of `8b1fa311`, entry points P and K and the
`--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive checked by its
SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no classification
file and by the dumps' hashes row for row; and both workflows' push runs at `be6c4a5c` imported as bundle `sjl-14-001`'s
`bridge/w1-ci/` imported W1's. Nothing merged to the default branch from before the first run until both push runs had
concluded. What the runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `8b1fa311` in two build trees differ the same way with every row the same, and two
  builds of each commit in one build tree gave byte-identical reports.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs carry the six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success` in its second attempt.** Its first attempt concluded `failure`: in
  windows-latest / Release's Test step, the test host of `Broiler.ECMAScript.Algorithms.Tests`, a project that step's
  filter selects no test of, died before any test ran ("testhost process failed to connect to datacollector process
  after 90 seconds", "Test Run Aborted."); every `Broiler.JavaScript.*` project in that job wrote "Passed!" with no
  test failed, two of them after the host's crash; the isolated CompilerScaling step was then skipped. The failed jobs were re-run once, under the session's rule that
  allows one re-run of a job that died before any test body ran; the re-run windows-latest / Release job and the CI
  result job concluded `success`, every other job carried from the first attempt green. ci.yml's jobs carry the
  fifteen `Broiler.JavaScript.*` test projects, each passed on Linux and, in the second attempt, on Windows, and the
  engine corpus in its two vectors jobs, passed. Both attempts are retained.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review.") and flagged for the owner: **part B read MET on the retained runs at the model commits taken so
far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`), limited to them; the part's verdict waits for the last model commit
before the base.** Its basis, plainly: the identity half rests on the runs above; the rule's "the commit's CI run of
every test project passed" is read on ci.yml's push run at `be6c4a5c` as it concluded, in its second attempt, whose
first attempt failed in a test host before any test ran and is retained beside it, and on Shared libraries' push run.
**The alternatives, not taken, for the owner:** to read part B NOT MET at `be6c4a5c` because that run's first attempt
concluded `failure`, as bundle `sjl-13-001`'s third revision of 2026-11-03
([`decision-rule-revised-2026-11-03-third.md`](../sjl-13-001/decision-rule-revised-2026-11-03-third.md)) reads its own
part D on a push run's first attempt ("its first attempt decides, and every attempt is retained"), a precedent this
reading does not follow; or a dated revision of the clause saying which attempt of a run it reads, which would be the
owner's, since the runs have been seen. A NOT MET at any later model commit makes part B NOT MET.

**On ci.yml's Test step** (no part of the reading). The step runs `dotnet test` over `Broiler.JS.slnx` with a filter
that leaves out every `Broiler.ECMAScript.` test, since Shared libraries runs those projects, but it still starts a test
host for each of them. Both recent Windows failures of that step were in those hosts: at the first parent `8b1fa311`,
its push run's windows-latest / Release job failed when `Broiler.ECMAScript.Frontend.Tests`' test process "did not
respond within 60 seconds"; and at `be6c4a5c`, the first attempt above. **Next, before stage 2:** a separate change
leaves the `Broiler.ECMAScript` test projects out of that step; it is named here and not made by this change, which is
records only.

*(Noted 2026-11-25, in the change that makes it.)* **ci.yml's Test step leaves the `Broiler.ECMAScript` test projects
out.** The paragraph above reads "The step runs `dotnet test` over `Broiler.JS.slnx` with a filter that leaves out every
`Broiler.ECMAScript.` test, since Shared libraries runs those projects, but it still starts a test host for each of
them" and "**Next, before stage 2:** a separate change leaves the `Broiler.ECMAScript` test projects out of that step".
That change is the one carrying this note: the step now passes `--engine-only` to `eng/run-tests.sh`, which tests a
solution filter of every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, with the same filter, and
refuses to run unless those are exactly the solution's projects under `Broiler.ECMAScript/`; it starts no test host for
a `Broiler.ECMAScript` test project. Shared libraries' Windows job then failed the same way on
Broiler-Platform/Broiler.JS#1133's head (`Broiler.ECMAScript.Frontend.Tests`' test process "did not respond within 60
seconds"), so the same change also has both workflows' Windows test steps start two test projects at a time and every
test host wait longer for its data collector. Why a test host, its data collector or its test process failed to answer
in the three failures is not known: those two settings are mitigations whose effect is not shown, and only the hosted
Windows runs can show whether these steps now pass. None of it is part of part B's reading.

**The method's notes.** A first attempt at `8b1fa311` was stopped at the disk gate before its dump run, the shortfall
being its own build tree with the suite extracted on disk beside it; it is kept in
`part-b-be6c4a5c/8b1fa311-attempt1-disk-gate/`, set
aside and not compared. From the run that followed, the suite is extracted afresh from its checked archive to
`/dev/shm` before each run, as bundle `sjl-14-001`'s `bridge/scripts/commit.sh` kept its suite. No rule file is added
or edited, and no earlier output changes.

*(Noted 2026-11-25, at SJL-15.2 stage 2, written before part B's run at it.)* **The second model commit.** This branch's
merge will be the second model commit: SJL-15.2 stage 2, the early-error channel and the function-context rows, named
here once it exists. Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both
workflows' push runs imported and decision D-js-part-b-attempt applying. The merge condition: both workflows are green
on the PR; after the merge, nothing merges to `main` until both push runs at the merge have concluded. For ci.yml's run
that includes the one re-run D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels
ci.yml's push run (`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run,
because its push group carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported
too, as at stage 1 ("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). The reading at it will be limited to the model commits taken so far.

From this change, part F's library-level run (the rule's part F, "Broiler.ECMAScript.Conformance.Tests' library-level
run, whose adapter answers a semantics vector's refusal or acceptance where the model decides it") is Conformance.Tests'
semantics adapter, `runners/AlgorithmsLibrary.Semantics.cs`, which answers the vectors of the rows the model reports,
by a row list of its own that a test holds equal to the Frontend's table (decisions D-js-adapter and D-js-adapter-form
in `docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)"). Part F's "every vector the adapter
answers matches" is read at the parse, `error: SyntaxError` as a refusal and any other outcome as an acceptance, as
bundle `sjl-13-001`'s rule reads its syntax vectors: a reading of the session's, taken before any run of part F, which
the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse (Recommended)"). EP0017 and EP0018 have no site of
their own in the library: no goal is ShadowRealm's, and EA0003, EA0004 or EE0162 refuses their sources first; whether
part F reads that as "a site in the library" is unknown, since the rule names only EA0006 to EA0008 as rows without one.
No rule file is added or edited. "What it will hold" above is left as written.

*(Noted 2026-11-25, after SJL-15.2 stage 2's merge.)* **The second model commit is
`6c61879bce81b1a7badf987e16c7b0531030258d`**, the merge of Broiler-Platform/Broiler.JS#1135 (head `8b0c233c`), whose
first parent is `2259fd4a1860aefc68d49b8f6f9f0200fcb6cc4d` (Broiler-Platform/Broiler.JS#1134, ci.yml's Test step). It
changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`,
among others the library-level adapter `Broiler.ECMAScript/runners/AlgorithmsLibrary.Semantics.cs` with its tests in
`Broiler.ECMAScript/Broiler.ECMAScript.Conformance.Tests/` and the Native AOT probe in
`Broiler.ECMAScript/Broiler.ECMAScript.Probe/`, and descends from W2 (`83a9bd82`) and from the first model commit
`be6c4a5c`. Its first parent is no model commit: nothing from `be6c4a5c` to `2259fd4a` changes a path under
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The note above of 2026-11-25 at SJL-15.2 stage 2 reads "This branch's
merge will be the second model commit: SJL-15.2 stage 2, the early-error channel and the function-context rows, named
here once it exists"; this names it. The section "The commits"' second item, "named here when each exists", is left as
written: the library commit, the base commit and the after commit do not exist yet.

*(Noted 2026-11-25, after part B's runs at `6c61879b`.)* **Part B at the second model commit.** The note of 2026-11-25
at SJL-15.2 stage 2 reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both
workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to the
model commits taken so far." It is taken, in `part-b-6c61879b/`, as part B at the first
model commit was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at both commits,
built and run as the rule says from a clean `git archive` of `6c61879b` and of `2259fd4a`, entry points P and K and the
`--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive checked by its
SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no classification
file and by the dumps' hashes row for row; and both workflows' push runs at `6c61879b` imported as at the first model
commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `2259fd4a` in two build trees differ the same way with every row the same, as two
  builds of `8b1fa311` did at the first model commit.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`), limited to them; the part's
verdict waits for the last model commit before the base.** At `6c61879b` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The reading at
`be6c4a5c`, its basis and its flag, in the note of 2026-11-24 above, stay as written. A NOT MET at any later model
commit makes part B NOT MET. **Next:** SJL-15.2 stage 3, jump targets and labels, the third model commit. No rule file
is added or edited, and no earlier output changes.

*(Noted 2026-11-25, at SJL-15.2 stage 3, written before part B's run at it.)* **The third model commit.** This branch's
merge will be the third model commit: SJL-15.2 stage 3, jump targets and labels, named here once it exists. Part B is
taken after it, against its own first parent (decision D-js-part-b-method), with both workflows' push runs imported and
decision D-js-part-b-attempt applying. The merge condition: both workflows are green on the PR; after the merge, nothing
merges to `main` until both push runs at the merge have concluded. For ci.yml's run that includes the one re-run
D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels ci.yml's push run
(`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run, because its push
group carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported too, as at stage 1
("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken after the merge, against the merge's own first parent.
Stage 2's part B records say the same of stage 2: "Nothing merged to the default branch until both push runs at it had
concluded" (`docs/roadmap/SharedLibraries.md:3893-3894`). The reading at it will be limited to the model commits taken
so far.

From this change the library-level adapter, `runners/AlgorithmsLibrary.Semantics.cs`, also answers the vectors of
stage 3's jump rows, and, by decision D-js-adapter-groups in `docs/roadmap/SharedLibraries.md`'s section "Shared static
semantics (SJL-15)", those of correspondence group `lb1`, row LB1, which rest on EE0082 and EE0166: the acceptances that
show hand-off H20 read by the specification. Each is read at the parse, the reading the owner ruled on 2026-11-25 to
keep ("Keep the reading at the parse (Recommended)"), as the note above at SJL-15.2 stage 2 records it. The longer
test-host wait that Broiler-Platform/Broiler.JS#1134 set on both workflows' test steps, which the note of 2026-11-25 in
the change that made it names among "mitigations whose effect is not shown", was kept by the owner's own answer of
2026-11-25, "Keep the 300 s wait", as `docs/roadmap/SharedLibraries.md`'s note of 2026-11-25 at SJL-15.2 stage 2 records
it. No rule file is added or edited, and no earlier output changes. "What it will hold" above is left as written.

*(Noted 2026-11-25, after SJL-15.2 stage 3's merge.)* **The third model commit is
`d87044c9db5fe2a26841782308bd53e2f9294656`**, the merge of Broiler-Platform/Broiler.JS#1137 (head `cd92761b`), whose
first parent is `77fe27aa4bc6e0a8a0819b32a2b1b1158a9fe913` (Broiler-Platform/Broiler.JS#1136, stage 2's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the library-level adapter
`Broiler.ECMAScript/runners/AlgorithmsLibrary.Semantics.cs` with its tests in
`Broiler.ECMAScript/Broiler.ECMAScript.Conformance.Tests/`, the library's canonical dump
`Broiler.ECMAScript/runners/SyntaxDump.cs` and the Native AOT probe in `Broiler.ECMAScript/Broiler.ECMAScript.Probe/`,
and descends from W2 (`83a9bd82`) and from the first and second model commits `be6c4a5c` and `6c61879b`. Its first
parent is no model commit: nothing from `6c61879b` to `77fe27aa` changes a path under
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The note above of 2026-11-25 at SJL-15.2 stage 3 reads "This branch's
merge will be the third model commit: SJL-15.2 stage 3, jump targets and labels, named here once it exists"; this names
it. The section "The commits"' second item, "named here when each exists", is left as written: the library commit, the
base commit and the after commit do not exist yet.

*(Noted 2026-11-25, after part B's runs at `d87044c9`.)* **Part B at the third model commit.** The note of 2026-11-25
at SJL-15.2 stage 3 reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both
workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to the
model commits taken so far." It is taken, in `part-b-d87044c9/`, as part B at the first and
second model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at both
commits, built and run as the rule says from a clean `git archive` of `d87044c9` and of `77fe27aa`, entry points P and K
and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive checked
by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `d87044c9` imported as at the
second model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `77fe27aa` in two build trees differ the same way with every row the same, as two
  builds of `2259fd4a` did at the second model commit.
- **Stage 3's `model-target` lines do not reach the tool's dumps.** Stage 3 adds them to the model section of the
  library's canonical dump, which is written only when a parse builds the model; this tool writes its own dump of
  Broiler.JS's tree, reaches the Frontend only through Broiler.JS's parser, and nothing under `Broiler.JS/` or in bundle
  `sjl-12-001` changes between the two commits or sets `ParseRequest.BuildSemanticModel`
  (`part-b-d87044c9/identity/model-target.txt`). The `--dump` output is
  identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`), limited to them; the part's verdict waits for the last model commit before
the base.** At `d87044c9` the rule's "the commit's CI run of every test project passed" is read on both workflows' push
runs as they concluded, each in its first attempt, so the question of which attempt decides, flagged for the owner at
the first model commit, does not arise here. The readings at `be6c4a5c` and at `6c61879b`, and the first one's flag, in
the notes above of 2026-11-24 and 2026-11-25, stay as written. A NOT MET at any later model commit makes part B NOT MET.
**Next:** SJL-15.2 stage 4, private-name environments, the fourth model commit. No rule file is added or edited, and no
earlier output changes.

*(Noted 2026-11-25, at SJL-15.2 stage 4, written before part B's run at it.)* **The fourth model commit.** This branch's
merge will be the fourth model commit: SJL-15.2 stage 4, private-name environments, named here once it exists. Part B is
taken after it, against its own first parent (decision D-js-part-b-method), with both workflows' push runs imported and
decision D-js-part-b-attempt applying. The merge condition: both workflows are green on the PR; after the merge, nothing
merges to `main` until both push runs at the merge have concluded. For ci.yml's run that includes the one re-run
D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels ci.yml's push run
(`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run, because its push
group carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported too, as at stage 1
("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken after the merge, against the merge's own first parent.
Stage 3's part B records say the same of stage 3: "Nothing merged to the default branch until both push runs at it had
concluded" (`docs/roadmap/SharedLibraries.md:3972-3973`). The reading at it will be limited to the model commits taken
so far.

From this change the library-level adapter, `runners/AlgorithmsLibrary.Semantics.cs`, also answers the vectors of
stage 4's private-name rows, EE0167 and EA0009 (EE0177 has none), each read at the parse, the reading the owner ruled on
2026-11-25 to keep ("Keep the reading at the parse (Recommended)"), as the note above at SJL-15.2 stage 2 records it. By
decision D-js-adapter-visible-names in `docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)", a
`DirectEval` vector's eval code now inherits the private names visible at the call, read from its Script's model, and
correspondence group `pn1` is not implemented: `pn1/0004` and `pn1/0005` expect a value the Script computes after
catching the eval code's refusal, which a reading at the parse cannot match. No rule file is added or edited, and no
earlier output changes. "What it will hold" above is left as written.

*(Noted 2026-11-25, after SJL-15.2 stage 4's merge.)* **The fourth model commit is
`56272150fe23725a0e70978fb18e3c25f2548548`**, the merge of Broiler-Platform/Broiler.JS#1139 (head `2c502843`), whose
first parent is `9ae6aee09012d6b7139856f253b43f7701cf7b8b` (Broiler-Platform/Broiler.JS#1138, stage 3's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the library-level adapter
`Broiler.ECMAScript/runners/AlgorithmsLibrary.Semantics.cs` with its tests in
`Broiler.ECMAScript/Broiler.ECMAScript.Conformance.Tests/` and the library's canonical dump
`Broiler.ECMAScript/runners/SyntaxDump.cs`, and descends from W2 (`83a9bd82`) and from the first, second and third model
commits `be6c4a5c`, `6c61879b` and `d87044c9`. Its first parent is no model commit: nothing from `d87044c9` to
`9ae6aee0` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The note above of 2026-11-25 at
SJL-15.2 stage 4 reads "This branch's merge will be the fourth model commit: SJL-15.2 stage 4, private-name
environments, named here once it exists"; this names it. The section "The commits"' second item, "named here when each
exists", is left as written: the library commit, the base commit and the after commit do not exist yet.

*(Noted 2026-11-25, after part B's runs at `56272150`.)* **Part B at the fourth model commit.** The note of 2026-11-25
at SJL-15.2 stage 4 reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both
workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to the
model commits taken so far." It is taken, in `part-b-56272150/`, as part B at the first,
second and third model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`)
at both commits, built and run as the rule says from a clean `git archive` of `56272150` and of `9ae6aee0`, entry points
P and K and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive
checked by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `56272150` imported as at the
third model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `9ae6aee0` in two build trees differ the same way with every row the same, as two
  builds of `77fe27aa` did at the third model commit.
- **Stage 4's private-name lines do not reach the tool's dumps.** Stage 4 adds `model-private-environment`,
  `model-private-name` and `model-private` lines to the model section of the library's canonical dump, as stage 3 added
  `model-target` lines, written only when a parse builds the model, and has the declarations walk read a request's
  visible private names, which Broiler.JS's bridge passes, only when it does; this tool writes its own dump of
  Broiler.JS's tree, reaches the Frontend only through Broiler.JS's parser, and nothing under `Broiler.JS/` or in bundle
  `sjl-12-001` changes between the two commits or sets `ParseRequest.BuildSemanticModel`
  (`part-b-56272150/identity/model-private.txt`). The `--dump` output is
  identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`), limited to them; the part's
verdict waits for the last model commit before the base.** At `56272150` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at
`be6c4a5c`, at `6c61879b` and at `d87044c9`, and the first one's flag, in the notes above of 2026-11-24 and 2026-11-25,
stay as written. A NOT MET at any later model commit makes part B NOT MET. **Next:** SJL-15.2 stage 5a, resolution and
the function environment facts, the fifth model commit. No rule file is added or edited, and no earlier output changes.

*(Noted 2026-11-26, at SJL-15.2 stage 5a, written before part B's run at it.)* **The fifth model commit.** This branch's
merge will be the fifth model commit: SJL-15.2 stage 5a, resolution and the function environment facts, named here once
it exists. Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both workflows'
push runs imported and decision D-js-part-b-attempt applying. The merge condition: both workflows are green on the PR;
after the merge, nothing merges to `main` until both push runs at the merge have concluded. For ci.yml's run that
includes the one re-run D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels
ci.yml's push run (`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run,
because its push group carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported
too, as at stage 1 ("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken after the merge, against the merge's own first parent.
Stage 4's part B records say the same of stage 4: "Nothing merged to the default branch until both push runs at it had
concluded" (`docs/roadmap/SharedLibraries.md:4077-4078`). The reading at it will be limited to the model commits taken
so far.

From this change the semantic model resolves every reference and binding identifier and answers each function's
environment facts (decisions D-js-resolution, D-js-environment-facts and D-js-arguments-binding in
`docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)"), and no row is added. The library-level
adapter, `runners/AlgorithmsLibrary.Semantics.cs`, answers no new vector: by decision D-js-environment-vectors the value
vectors of correspondence groups `ff3`, `ff4`, `ff5` and `rs2` stay not implemented, since they name no row and read at
the parse, the reading the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse (Recommended)"), as the note
above at SJL-15.2 stage 2 records it, each would match by acceptance alone. As a proposal, the model's FF4 and FF5 facts
(`FunctionFacts.HasSeparateVariableEnvironment`, `EnvironmentFacts.DirectEvalInParameters` and `DirectEvalInBody`) are
the specification's answers that the corrections C1's rows FF4 and FF5 name (`corrections/corrections.tsv`); SJL-15.5
applies them, and `corrections.md` and its tables are unchanged. No rule file is added or edited, and no earlier output
changes. "What it will hold" above is left as written.

*(Noted 2026-11-26, after SJL-15.2 stage 5a's merge.)* **The fifth model commit is
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`**, the merge of Broiler-Platform/Broiler.JS#1141 (head `48a987ca`), whose
first parent is `746591d22142a25dd68c2a9d132930b1008cd9dd` (Broiler-Platform/Broiler.JS#1140, stage 4's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the library-level adapter
`Broiler.ECMAScript/runners/AlgorithmsLibrary.Semantics.cs` and the library's canonical dump
`Broiler.ECMAScript/runners/SyntaxDump.cs`, and descends from W2 (`83a9bd82`) and from the first four model commits
`be6c4a5c`, `6c61879b`, `d87044c9` and `56272150`. Its first parent is no model commit: nothing from `56272150` to
`746591d2` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The note above of 2026-11-26 at
SJL-15.2 stage 5a reads "This branch's merge will be the fifth model commit: SJL-15.2 stage 5a, resolution and the
function environment facts, named here once it exists"; this names it. The section "The commits"' second item, "named
here when each exists", is left as written: the library commit, the base commit and the after commit do not exist yet.

*(Noted 2026-11-26, after part B's runs at `4d8aa93a`.)* **Part B at the fifth model commit.** The note of 2026-11-26
at SJL-15.2 stage 5a reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with
both workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to
the model commits taken so far." It is taken, in `part-b-4d8aa93a/`, as part B at the
first four model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at
both commits, built and run as the rule says from a clean `git archive` of `4d8aa93a` and of `746591d2`, entry points P
and K and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive
checked by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `4d8aa93a` imported as at the
fourth model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `746591d2` in two build trees differ the same way with every row the same, as two
  builds of `9ae6aee0` did at the fourth model commit.
- **Stage 5a's environment and resolution lines do not reach the tool's dumps.** Stage 5a adds `model-environment` and
  `model-resolution` lines to the model section of the library's canonical dump, as stage 4 added its private-name lines
  and stage 3 its `model-target` lines, written only when a parse builds the model, and has the declarations walk record
  the direct-`eval` candidates and finish the resolutions and the environment facts only when it does; this tool writes
  its own dump of Broiler.JS's tree, reaches the Frontend only through Broiler.JS's parser, and nothing under
  `Broiler.JS/` or in bundle `sjl-12-001` changes between the two commits, sets `ParseRequest.BuildSemanticModel` or reads
  a member stage 5a adds (`part-b-4d8aa93a/identity/model-resolution.txt`).
  The `--dump` output is identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`), limited to them; the part's verdict waits for the last model commit before
the base.** At `4d8aa93a` the rule's "the commit's CI run of every test project passed" is read on both workflows' push
runs as they concluded, each in its first attempt, so the question of which attempt decides, flagged for the owner at
the first model commit, does not arise here. The readings at `be6c4a5c`, at `6c61879b`, at `d87044c9` and at
`56272150`, and the first one's flag, in the notes above of 2026-11-24 and 2026-11-25, stay as written. A NOT MET at any
later model commit makes part B NOT MET. **Next:** SJL-15.2 stage 5b, Annex B block-function aliases, the sixth model
commit. No rule file is added or edited, and no earlier output changes.

*(Noted 2026-11-26, at SJL-15.2 stage 5b, written before part B's run at it.)* **The sixth model commit.** This branch's
merge will be the sixth model commit: SJL-15.2 stage 5b, Annex B's block-function aliases, named here once it exists.
Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both workflows' push runs
imported and decision D-js-part-b-attempt applying. The merge condition: both workflows are green on the PR; after the
merge, nothing merges to `main` until both push runs at the merge have concluded. For ci.yml's run that includes the one
re-run D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels ci.yml's push run
(`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run, because its push
group carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported too, as at stage 1
("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken after the merge, against the merge's own first parent.
Stage 5a's part B records say the same of stage 5a: "Nothing merged to the default branch until both push runs at it had
concluded" (`docs/roadmap/SharedLibraries.md:4209-4210`). The reading at it will be limited to the model commits taken
so far.

From this change the semantic model answers each block function's Annex B alias, row AB1 ("Annex B.3.3 block-function
aliases", an earlier edition's number for the pinned edition's Annex B.3.2), and resolution answers the names the
aliases bind (decisions D-js-annexb-aliases and D-js-annexb-vectors in `docs/roadmap/SharedLibraries.md`'s section
"Shared static semantics (SJL-15)"), and no row is added. The library-level adapter, `runners/AlgorithmsLibrary.Semantics.cs`,
answers no new vector: by decision D-js-annexb-vectors the value vectors of correspondence group `ab1` stay not
implemented, since they rest on no `semantics` row and read at the parse, the reading the owner ruled on 2026-11-25 to
keep ("Keep the reading at the parse (Recommended)"), as the note above at SJL-15.2 stage 2 records it, each would match
by acceptance alone. Row AB1 has no row in the corrections' C1: Broiler.JS gives the specification's answers on the
probes ([`correspondence-broiler-js.md`](correspondence-broiler-js.md), row AB1), and `corrections.md` and its tables
are unchanged. No rule file is added or edited, and no earlier output changes. "What it will hold" above is left as
written.

*(Noted 2026-11-26, after SJL-15.2 stage 5b's merge.)* **The sixth model commit is
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`**, the merge of Broiler-Platform/Broiler.JS#1143 (head `33323754`), whose
first parent is `d3e64b4df2c35acf706fca91707c3f198b53e6cd` (Broiler-Platform/Broiler.JS#1142, stage 5a's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the library's canonical dump
`Broiler.ECMAScript/runners/SyntaxDump.cs`, and descends from W2 (`83a9bd82`) and from the first five model commits
`be6c4a5c`, `6c61879b`, `d87044c9`, `56272150` and `4d8aa93a`. Its first parent is no model commit: nothing from
`4d8aa93a` to `d3e64b4d` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The note above of
2026-11-26 at SJL-15.2 stage 5b reads "This branch's merge will be the sixth model commit: SJL-15.2 stage 5b, Annex B's
block-function aliases, named here once it exists"; this names it. The section "The commits"' second item, "named here
when each exists", is left as written: the library commit, the base commit and the after commit do not exist yet.

*(Noted 2026-11-26, after part B's runs at `84d84cc3`.)* **Part B at the sixth model commit.** The note of 2026-11-26
at SJL-15.2 stage 5b reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with
both workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to
the model commits taken so far." It is taken, in `part-b-84d84cc3/`, as part B at the
first five model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at
both commits, built and run as the rule says from a clean `git archive` of `84d84cc3` and of `d3e64b4d`, entry points P
and K and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive
checked by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `84d84cc3` imported as at the
fifth model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `d3e64b4d` in two build trees differ the same way with every row the same, as two
  builds of `746591d2` did at the fifth model commit.
- **Stage 5b's Annex B lines do not reach the tool's dumps.** Stage 5b adds `model-annexb` lines and the `alias:` form to
  the model section of the library's canonical dump, as stage 5a added its environment and resolution lines, stage 4
  its private-name lines and stage 3 its `model-target` lines, written only when a parse builds the model, and has the
  declarations walk compute the Annex B aliases only when it does; this tool writes its own dump of Broiler.JS's tree,
  reaches the Frontend only through Broiler.JS's parser, and nothing under `Broiler.JS/` or in bundle `sjl-12-001`
  changes between the two commits, sets `ParseRequest.BuildSemanticModel` or reads a member stage 5b adds
  (`part-b-84d84cc3/identity/model-annexb.txt`). The `--dump` output is
  identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`), limited to them; the part's
verdict waits for the last model commit before the base.** At `84d84cc3` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at
`be6c4a5c`, at `6c61879b`, at `d87044c9`, at `56272150` and at `4d8aa93a`, and the first one's flag, in the notes above of
2026-11-24, 2026-11-25 and 2026-11-26, stay as written. A NOT MET at any later model commit makes part B NOT MET.
**Next:** SJL-15.2 stage 5c, the caller's names in the inherited context, the seventh model commit. No rule file is
added or edited, and no earlier output changes.

*(Noted 2026-11-26, at SJL-15.2 stage 5c, written before part B's run at it.)* **The seventh model commit.** This
branch's merge will be the seventh model commit: SJL-15.2 stage 5c, the caller's names in the inherited context, named
here once it exists. Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both
workflows' push runs imported and decision D-js-part-b-attempt applying. The merge condition: both workflows are green
on the PR; after the merge, nothing merges to `main` until both push runs at the merge have concluded. For ci.yml's run
that includes the one re-run D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels
ci.yml's push run (`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run,
because its push group carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported
too, as at stage 1 ("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken after the merge, against the merge's own first parent.
Stage 5b's part B records say the same of stage 5b: "Nothing merged to the default branch until both push runs at it had
concluded" (`docs/roadmap/SharedLibraries.md:4335-4336`). The reading at it will be limited to the model commits taken
so far.

From this change eval code's request may describe its caller's records (`InheritedContext.CallerScopes`), and the
semantic model reports catalogue rows EA0007 and EA0008 from them and decides eval code's Annex B aliases and carried
declarations with them; EA0006 is named as a row only a run reaches (decisions D-js-caller-scopes,
D-js-caller-scope-rows and D-js-adapter-caller-scopes in `docs/roadmap/SharedLibraries.md`'s section "Shared static
semantics (SJL-15)"). The library-level adapter, `runners/AlgorithmsLibrary.Semantics.cs`, newly answers the vectors of
EA0007, read at the parse, the reading the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse
(Recommended)"), as the note above at SJL-15.2 stage 2 records it, the nested parse of `ea0007/0005` included: a
refusal at any level is the answer. The vectors of EA0006 stay not implemented, and no EA0008 vector exists. EA0007's
rows in the corrections, C1's ([`corrections/corrections.tsv`](corrections/corrections.tsv), its EA0007 row) and E's and
T's (`corrections/class-e.tsv`, `corrections/class-t.tsv`, their EA0007 rows), are unchanged, and `corrections.md` and
its tables are unchanged. No rule file is added or edited, and no earlier output changes. "What it will hold" above is
left as written.

*(Noted 2026-11-26, after SJL-15.2 stage 5c's merge.)* **The seventh model commit is
`30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`**, the merge of Broiler-Platform/Broiler.JS#1145 (head `628f4b38`), whose
first parent is `4e27f13d3dc1bd3c38c5f29ea28ff4391ec8771b` (Broiler-Platform/Broiler.JS#1144, stage 5b's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the library's canonical dump
`Broiler.ECMAScript/runners/SyntaxDump.cs`, and descends from W2 (`83a9bd82`) and from the first six model commits
`be6c4a5c`, `6c61879b`, `d87044c9`, `56272150`, `4d8aa93a` and `84d84cc3`. Its first parent is no model commit: nothing
from `84d84cc3` to `4e27f13d` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The note above of
2026-11-26 at SJL-15.2 stage 5c reads "This branch's merge will be the seventh model commit: SJL-15.2 stage 5c, the
caller's names in the inherited context, named here once it exists"; this names it. The section "The commits"' second
item, "named here when each exists", is left as written: the library commit, the base commit and the after commit do not
exist yet.

*(Noted 2026-11-26, after part B's runs at `30af0dad`.)* **Part B at the seventh model commit.** The note of 2026-11-26
at SJL-15.2 stage 5c reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with
both workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to
the model commits taken so far." It is taken, in `part-b-30af0dad/`, as part B at the
first six model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at
both commits, built and run as the rule says from a clean `git archive` of `30af0dad` and of `4e27f13d`, entry points P
and K and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive
checked by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `30af0dad` imported as at the
sixth model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `4e27f13d` in two build trees differ the same way with every row the same, as two
  builds of `d3e64b4d` did at the sixth model commit.
- **Stage 5c's caller's-records lines do not reach the tool's dumps.** Stage 5c adds `model-eval-call` and
  `model-caller-scope` lines to the model section of the library's canonical dump, as stage 5b added its `model-annexb`
  lines and the `alias:` form, stage 5a its environment and resolution lines, stage 4 its private-name lines and stage 3
  its `model-target` lines, written only when a parse builds the model, and has the declarations walk compute the
  caller's records only when it does; this tool writes its own dump of Broiler.JS's tree, reaches the Frontend only
  through Broiler.JS's parser, and nothing under `Broiler.JS/` or in bundle `sjl-12-001` changes between the two
  commits, sets `ParseRequest.BuildSemanticModel` or `InheritedContext.CallerScopes`, or reads a member stage 5c adds
  (`part-b-30af0dad/identity/model-caller-scope.txt`). The `--dump`
  output is identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`,
`30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`), limited to them; the part's verdict waits for the last model commit before
the base.** At `30af0dad` the rule's "the commit's CI run of every test project passed" is read on both workflows' push
runs as they concluded, each in its first attempt, so the question of which attempt decides, flagged for the owner at
the first model commit, does not arise here. The readings at `be6c4a5c`, at `6c61879b`, at `d87044c9`, at `56272150`,
at `4d8aa93a` and at `84d84cc3`, and the first one's flag, in the notes above of 2026-11-24, 2026-11-25 and 2026-11-26,
stay as written. A NOT MET at any later model commit makes part B NOT MET. **Next:** SJL-15.2 stage 6, the module
records (correspondence rows MR1 and MR2, hand-off H19), the eighth model commit. No rule file is added or edited, and no
earlier output changes.

*(Noted 2026-11-27, at SJL-15.2 stage 6, written before part B's run at it.)* **The eighth model commit.** This branch's
merge will be the eighth model commit: SJL-15.2 stage 6, module records, named here once it exists. Part B is taken after
it, against its own first parent (decision D-js-part-b-method), with both workflows' push runs imported and decision
D-js-part-b-attempt applying. The merge condition: both workflows are green on the PR; after the merge, nothing merges to
`main` until both push runs at the merge have concluded. For ci.yml's run that includes the one re-run
D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels ci.yml's push run
(`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run, because its push group
carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported too, as at stage 1
("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken after the merge, against the merge's own first parent.
Stage 5c's part B records say the same of stage 5c: "Nothing merged to the default branch until both push runs at it had
concluded" (`docs/roadmap/SharedLibraries.md:4469-4470`). The reading at it will be limited to the model commits taken
so far.

From this change a Module's semantic model holds its record (`SemanticModel.Module`), and the model reports catalogue
rows EE0170 and EE0171, ModuleBody's early errors of exported names (decisions D-js-module-record and D-js-module-rows
in `docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)"). The library-level adapter,
`runners/AlgorithmsLibrary.Semantics.cs`, lists EE0170 and EE0171 and answers no new vector, because no `semantics`
vector reaches the Module goal (as EE0177 has none). EE0170's and EE0171's class E rows and EE0171's class T row
([`corrections/class-e.tsv`](corrections/class-e.tsv), [`corrections/class-t.tsv`](corrections/class-t.tsv), their
EE0170 and EE0171 rows) are unchanged. No rule file is added or edited, and no earlier output changes. "What it will
hold" above is left as written.

*(Noted 2026-11-27, after SJL-15.2 stage 6's merge.)* **The eighth model commit is
`2c48beb1e332dd7c9fa1577705ed5458b5686c1f`**, the merge of Broiler-Platform/Broiler.JS#1147 (head `d0008331`), whose
first parent is `59ccb11cc1279fe2a6f015acbccd7f6dbff185f2` (Broiler-Platform/Broiler.JS#1146, stage 5c's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the library's canonical dump
`Broiler.ECMAScript/runners/SyntaxDump.cs`, and descends from W2 (`83a9bd82`) and from the first seven model commits
`be6c4a5c`, `6c61879b`, `d87044c9`, `56272150`, `4d8aa93a`, `84d84cc3` and `30af0dad`. Its first parent is no model
commit: nothing from `30af0dad` to `59ccb11c` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The
note above of 2026-11-27 at SJL-15.2 stage 6 reads "This branch's merge will be the eighth model commit: SJL-15.2 stage 6,
module records, named here once it exists"; this names it. The section "The commits"' second item, "named here when each
exists", is left as written: the library commit, the base commit and the after commit do not exist yet.

*(Noted 2026-11-27, after part B's runs at `2c48beb1`.)* **Part B at the eighth model commit.** The note of 2026-11-27
at SJL-15.2 stage 6 reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with
both workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to
the model commits taken so far." It is taken, in `part-b-2c48beb1/`, as part B at the
first seven model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at
both commits, built and run as the rule says from a clean `git archive` of `2c48beb1` and of `59ccb11c`, entry points P
and K and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive
checked by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `2c48beb1` imported as at the
seventh model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `59ccb11c` in two build trees differ the same way with every row the same, as two
  builds of `4e27f13d` did at the seventh model commit.
- **Stage 6's module records and rows do not reach the tool's dumps or its answers.** Stage 6 adds, for a Module only,
  `model-module`, `model-request`, `model-attribute`, `model-import` and `model-export-*` lines to the model section of
  the library's canonical dump, as stage 5c added its `model-eval-call` and `model-caller-scope` lines, stage 5b its
  `model-annexb` lines and the `alias:` form, stage 5a its environment and resolution lines, stage 4 its private-name
  lines and stage 3 its `model-target` lines, written only when a parse builds the model; it has the declarations walk
  build the module record only when it does, and report the rows EE0170 and EE0171 only with the request member on.
  This tool writes its own dump of Broiler.JS's tree, reaches the Frontend only through Broiler.JS's parser, and nothing
  under `Broiler.JS/` or in bundle `sjl-12-001` changes between the two commits, sets `ParseRequest.BuildSemanticModel`,
  or names the model, the module record or a type stage 6 adds; Broiler.JS's own `ModuleRequest`, `ImportEntry` and
  `ExportEntry` records are its engine's, outside the Frontend's `Semantics` namespace
  (`part-b-2c48beb1/identity/model-module.txt`). The `--dump` output and
  P's and K's answers are identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`,
`30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`, `2c48beb1e332dd7c9fa1577705ed5458b5686c1f`), limited to them; the part's
verdict waits for the last model commit before the base.** At `2c48beb1` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at
`be6c4a5c`, at `6c61879b`, at `d87044c9`, at `56272150`, at `4d8aa93a`, at `84d84cc3` and at `30af0dad`, and the first
one's flag, in the notes above of 2026-11-24, 2026-11-25 and 2026-11-26, stay as written. A NOT MET at any later model
commit makes part B NOT MET. **Next:** SJL-15.2 stage 7, the ninth model commit: in the stage list of
`docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)", whose order decision D-js-stages fixes
("Stages 1, 2, 3, 4, 5a, 5b, 5c, 6, 7 and 8, one merge each, in that order"), "**stage 7**, named evaluation, free names
and captures"; stage 6's records name no next step of their own. No rule file is added or edited, and no earlier output
changes.

*(Noted 2026-11-27, at SJL-15.2 stage 7, written before part B's run at it.)* **The ninth model commit.** This branch's
merge will be the ninth model commit: SJL-15.2 stage 7, named evaluation, free names and captures, named here once it
exists. Part B is taken after it, against its own first parent (decision D-js-part-b-method), with both workflows' push
runs imported and decision D-js-part-b-attempt applying. The merge condition: both workflows are green on the PR; after
the merge, nothing merges to `main` until both push runs at the merge have concluded. For ci.yml's run that includes the
one re-run D-js-part-b-attempt allows (`docs/roadmap/SharedLibraries.md:3808`). A later push cancels ci.yml's push run
(`.github/workflows/ci.yml:25-27`, :36-39). A later push never cancels Shared libraries' push run, because its push group
carries the commit (`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported too, as at stage 1
("Nothing merged to the default branch until both push runs at it had concluded",
`docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken after the merge, against the merge's own first parent.
Stage 6's part B records say the same of stage 6: "Nothing merged to the default branch until both push runs at it had
concluded" (`docs/roadmap/SharedLibraries.md:4619-4620`). The reading at it will be limited to the model commits taken
so far.

From this change, with the request member on, the semantic model holds the name each anonymous function or class
definition's named evaluation passes, or the computed key that names it (`SemanticModel.NamedEvaluationName` and
`NamedEvaluationKey`), and each facts node's free names and captures (`FreeNames`, `Captured`, and `EnvironmentFacts`'
`DirectEvalOrWithWithin` and `FunctionNameReferenced`), under decisions D-js-named-evaluation, D-js-captures and
D-js-debugger in `docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)". The library-level
adapter, `runners/AlgorithmsLibrary.Semantics.cs`, answers no new vector: by decision D-js-named-evaluation-vectors
group `ne1` stays not implemented, since it names no catalogue row and each of its vectors would match by acceptance
alone when read at the parse, the reading the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse
(Recommended)"). As a proposal, the model's names are the specification's answers that C1's row NE1 names
([`corrections/corrections.tsv`](corrections/corrections.tsv), its NE1 row); SJL-15.5 applies them, and
[`corrections.md`](corrections.md) and its tables are unchanged. No rule file is added or edited, and no earlier output
changes. "What it will hold" above is left as written.

*(Noted 2026-11-27, after SJL-15.2 stage 7's merge.)* **The ninth model commit is
`950bea8f315aa5f10d4b251a7d39ed7658912512`**, the merge of Broiler-Platform/Broiler.JS#1149 (head `2dad6084`), whose
first parent is `26c6d6ecc0b071a47267daa1b504f7ff04a6a854` (Broiler-Platform/Broiler.JS#1148, stage 6's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/` and
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/`, among others the library's canonical dump
`Broiler.ECMAScript/runners/SyntaxDump.cs`, and descends from W2 (`83a9bd82`) and from the first eight model commits
`be6c4a5c`, `6c61879b`, `d87044c9`, `56272150`, `4d8aa93a`, `84d84cc3`, `30af0dad` and `2c48beb1`. Its first parent is
no model commit: nothing from `2c48beb1` to `26c6d6ec` changes a path under
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`. The note above of 2026-11-27 at SJL-15.2 stage 7 reads "This
branch's merge will be the ninth model commit: SJL-15.2 stage 7, named evaluation, free names and captures, named here
once it exists"; this names it. The section "The commits"' second item, "named here when each exists", is left as
written: the library commit, the base commit and the after commit do not exist yet.

*(Noted 2026-11-27, after part B's runs at `950bea8f`.)* **Part B at the ninth model commit.** The note of 2026-11-27
at SJL-15.2 stage 7 reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with
both workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to
the model commits taken so far." It is taken, in `part-b-950bea8f/`, as part B at the
first eight model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at
both commits, built and run as the rule says from a clean `git archive` of `950bea8f` and of `26c6d6ec`, entry points P
and K and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive
checked by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `950bea8f` imported as at the
eighth model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `26c6d6ec` in two build trees differ the same way with every row the same, as two
  builds of `59ccb11c` did at the eighth model commit.
- **Stage 7's names, free names and captures do not reach the tool's dumps or its answers.** Stage 7 adds
  `model-captures`, `model-captured` and `model-named` lines to the model section of the library's canonical dump, as
  stage 6 added its `model-module`, `model-request`, `model-attribute`, `model-import` and `model-export-*` lines,
  stage 5c its `model-eval-call` and `model-caller-scope` lines, stage 5b its `model-annexb` lines and the `alias:`
  form, stage 5a its environment and resolution lines, stage 4 its private-name lines and stage 3 its `model-target`
  lines, written only when a parse builds the model; it adds `SemanticModel.NamedEvaluationName`,
  `NamedEvaluationKey`, `FreeNames` and `Captured` and two `EnvironmentFacts` flags, whose maps the declarations walk
  makes and fills only with the request member on. This tool writes its own dump of Broiler.JS's tree, reaches the
  Frontend only through Broiler.JS's parser, and nothing under `Broiler.JS/` or in bundle `sjl-12-001` changes between
  the two commits, sets `ParseRequest.BuildSemanticModel`, or names the model or a member stage 7 adds; the words
  `FreeNames` and `Captured` in Broiler.JS are its engine's own, outside the Frontend's `Semantics` namespace
  (`part-b-950bea8f/identity/model-captures.txt`). The `--dump` output
  and P's and K's answers are identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green; its Build and SL rules
  jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test projects, each passed on both systems.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`,
`30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`, `2c48beb1e332dd7c9fa1577705ed5458b5686c1f`,
`950bea8f315aa5f10d4b251a7d39ed7658912512`), limited to them; the part's verdict waits for the last model commit before
the base.** At `950bea8f` the rule's "the commit's CI run of every test project passed" is read on both workflows' push
runs as they concluded, each in its first attempt, so the question of which attempt decides, flagged for the owner at
the first model commit, does not arise here. The readings at `be6c4a5c`, at `6c61879b`, at `d87044c9`, at `56272150`,
at `4d8aa93a`, at `84d84cc3`, at `30af0dad` and at `2c48beb1`, and the first one's flag, in the notes above of
2026-11-24, 2026-11-25, 2026-11-26 and 2026-11-27, stay as written. A NOT MET at any later model commit makes part B
NOT MET. **Next:** SJL-15.2 stage 8, the tenth model commit: in the stage list of `docs/roadmap/SharedLibraries.md`'s
section "Shared static semantics (SJL-15)", whose order decision D-js-stages fixes ("Stages 1, 2, 3, 4, 5a, 5b, 5c, 6, 7
and 8, one merge each, in that order"), "**stage 8**, the library's last model commit"; stage 7's records name no next
step of their own. No rule file is added or edited, and no earlier output changes.

*(Noted 2026-11-27, at SJL-15.2 stage 8, written before part B's run at it and before any run of parts F and G.)* **The
tenth model commit.** This branch's merge will be the tenth model commit: SJL-15.2 stage 8, the library's last model
commit, named here once it exists. Part B is taken after it, against its own first parent (decision
D-js-part-b-method), with both workflows' push runs imported and decision D-js-part-b-attempt applying. The merge
condition: both workflows are green on the PR; after the merge, nothing merges to `main` until both push runs at the
merge have concluded. For ci.yml's run that includes the one re-run D-js-part-b-attempt allows
(`docs/roadmap/SharedLibraries.md:3808`). A later push cancels ci.yml's push run (`.github/workflows/ci.yml:25-27`,
:36-39). A later push never cancels Shared libraries' push run, because its push group carries the commit
(`.github/workflows/shared-libraries.yml:34-39`). Its conclusion is imported too, as at stage 1 ("Nothing merged to the
default branch until both push runs at it had concluded", `docs/roadmap/SharedLibraries.md:3789-3790`). Part B is taken
after the merge, against the merge's own first parent. Stage 7's part B records say the same of stage 7: "Nothing
merged to the default branch until both push runs at it had concluded" (`docs/roadmap/SharedLibraries.md:4734-4735`).
Shared libraries' push run at the merge is also part G's hosted half if this merge is the library commit ("at stage 8's
commit, the library commit if no model commit lands before the base commit", decision D-js-library-runs), read as
decision D-js-library-readings reads it: its first attempt decides, and every attempt is retained. The reading at it
will be limited to the model commits taken so far.

**The readings parts F and G depend on**, each the session's, taken as recommended under the owner's direction and
recorded on this branch before any run of parts F and G, as the rule's "No run is taken before the base it names exists"
and the direction's "rules still come before runs" require; they are decisions D-js-digest-model, D-js-vector-listing,
D-js-part-f-tools, D-js-library-readings, D-js-adapter-final and D-js-last-model-commit in
`docs/roadmap/SharedLibraries.md`'s section "Shared static semantics (SJL-15)", each with the alternatives it did not
take. Each is flagged for the owner, who may rule otherwise, and none was put to the owner first; a reading changed after
a rehearsal or a run is seen is the owner's.
- **When the runs at stage 8's commit count.** Decision D-js-library-runs reads parts F, G and E "taken at stage 8's
  commit after its merge, each read "at stage 8's commit, the library commit if no model commit lands before the base
  commit", and taken again at the actual library commit if another model commit lands or the rule does not admit the
  early run". For parts F and G, "the base it names" in the rule's "No run is taken before the base it names exists" is
  the library commit they name; a run taken at stage 8's commit after it exists, as the rule's "Hosted runs are
  dispatched at any time after their commits exist" allows, is a run at the library commit if, once the base commit
  exists, stage 8's commit is the last model commit before it; until then it is read conditionally, as D-js-library-runs
  says.
- **Part G's text.** The rule reads bundle `sjl-13-001`'s parts C and D "as bundle sjl-13-001's rule defines them, read
  at the library commit", and was written after that bundle's revisions, whose library commit was read by its rule "as
  revised by" its first and second revisions (`commands.txt`). Part C is
  read as that bundle's first revision restates control K2
  ([`decision-rule-revised-2026-11-02.md`](../sjl-13-001/decision-rule-revised-2026-11-02.md): "run 1 against run 2
  must differ, so that this part's comparison of the runs' hashes, which runs in separate processes as the dumps are
  taken, reports the difference"), since as first written "rule SL9 must fail" "cannot hold of a correct control"; that
  revision was written after runs were seen at branch heads and is weaker evidence. Part D is read as that bundle's rule
  first wrote it, at this rule's library commit: its third revision's part D is bound to that bundle's library commit
  and its part D commit, so only its attempt clause is taken. Part G thus draws on that bundle's rule and on its first
  and third revisions.
- **Part D's hosted half.** Shared libraries' push run at the library commit, both `native-aot-probe` legs, imported by
  GET only; "its first attempt decides, and every attempt is retained"
  ([`decision-rule-revised-2026-11-03-third.md`](../sjl-13-001/decision-rule-revised-2026-11-03-third.md)); a failed
  first attempt stops the reading and goes to the owner, since nothing may be dispatched and no re-run reaches this
  half. Its local half is the linux-x64 Native AOT and JIT publications at the library commit, as bundle `sjl-13-001`'s
  library commit took them. This differs from D-js-part-b-attempt, which reads ci.yml's push run for part B after the
  re-run it allows: that decision reaches ci.yml's run for part B only, and each part decides alone. The first model
  commit's flag above, which records that its part B reading did not follow the first-attempt precedent, stays as
  written; this reading adopts that precedent for part G.
- **Part C's dump mode** is the probe's corpus digest mode,
  `Broiler.ECMAScript/Broiler.ECMAScript.Probe/CorpusDigest.cs` ("the home rule's part C, "the corpus runner's dump
  mode""), as at bundle `sjl-13-001`'s library commit; by decision D-js-digest-model it requests the semantic model for
  every input, variant and eval request of configuration V, through a copy of the request the corpus reader builds,
  whose default is unchanged; its population is bundle `sjl-13-001`'s part A population in configuration V as that
  bundle's rule commit holds it, test262 read at `ccaac100` and checked by SHA-256.
- **Part F's tools** are [`tools/model_check.py`](tools/model_check.py) and [`tools/row_sites.py`](tools/row_sites.py),
  their digests in [`hashes.txt`](hashes.txt), and the Broiler.VM commit whose JSD-0080 and milestone file the checklist
  reads, `c1b33a71db0e91494e8e588a6ad48c2f11dd4c22` (Broiler-Platform/Broiler.VM#232), is named with their digests in
  [`tools/broiler-vm-inputs.sha256`](tools/broiler-vm-inputs.sha256). The checklist extends bundle `sjl-13-001`'s
  [`contract_check.py`](../sjl-13-001/tools/contract_check.py) without editing it and prints an outcome line for its
  listing of the milestone's facts, for JSD-0080's rows, for engine-namespace lines, for engine rows with a producer, and,
  over a control archive, for bundle `sjl-13-001`'s part H's controls; it exits by the strictest of them, as a matter of
  form. **Which of them decide part F** is decided by the rule's "if and only if": the listing of the milestone's facts
  ("every fact has a public member") and the listing of engine-namespace lines ("no public type names an engine type"),
  with the rule's part F control; JSD-0080's rows, the engine rows with a producer and bundle `sjl-13-001`'s part H's
  controls are printed and kept and decide nothing of part F, since the rule's part F names its facts and an engine
  type, its population holds no row of JSD-0080's, and each part decides alone. "The caller's lexical names" is looked
  for at stage 5c's members, `InheritedContext.CallerScopes`, `CallerScope`, `SemanticModel.DirectEvalCalls`, an item of
  its own, and `SemanticModel.CallerScopesOf`, not listed absent with decision D16's reason, which D16 gives only "until
  SJL-15's model"; `contract_check.py` stays as it is. The site listing names per `semantics` row of the stage table its
  sites in the library's code, the table's basis, its `SemanticRows` entry and whether a vector names it, and judges
  nothing.
- **Part F's per-vector listing** (decision D-js-vector-listing): a Conformance test writes, per answered `semantics`
  vector, its verdict into the test's output, and part F's library-level run keeps it in the run's `trx` test log. The
  verdict is the vector's at the parse, as decision D-js-adapter-form reads part F's "matches", the reading the owner
  ruled on 2026-11-25 to keep ("Keep the reading at the parse (Recommended)").
- **Part F's control** suppresses the report of row EE0018 in a scratch copy, its `SemanticRows` entry and the adapter's
  list left as they are; the library-level run must report EE0018's refusal vectors, and only them, as differences; it is
  reverted, and the whole run's per-vector listing at the reverted tree is checked against the unpatched run's.
- **"E" in D-js-library-runs is bundle `sjl-13-001`'s part E**, since this rule's own part E runs at the base and after
  commits only: it is taken as checks and retained, and no part of the rule decides by it, since the rule is "Ten
  predeclared decisions, one per part" and none of its MET lines reads that part; a verdict would need a rule revision.
- **EP0017 and EP0018** have no site in the library. They are read as "named, with its reason, as no row the model can
  report" under the rule's part F: the reason is the committed line of
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticRows.cs`, "EP0017 and EP0018 have no report of their own: no
  goal is ShadowRealm's, and EA0003, EA0004 or EE0162 refuses their source first", with decision D-js-semantic-rows
  ("EP0017 and EP0018 are carried with no report of their own"). The rule's parenthetical describes the rows it names as
  "the stage table's rows that only a run reaches", and these are not run rows (their basis is `no-parser`), so this is
  the most contestable of the readings here; the note above of 2026-11-25, which records it unknown "whether part F at
  stage 8 reads EP0017 and EP0018 ... as having "a site in the library"", stays a record of then. A reporting site in
  code is not taken: it needs new public API and changes JSD-0080's input rows, which are Broiler.VM's, and it would
  have to land in this merge or move the library commit. EA0006 is named as a row only a run reaches, its basis
  `run-time`.
- **The value-vector groups** (decision D-js-adapter-final): `ab1`, `ff3`, `ff4`, `ff5`, `ne1`, `pn1` and `rs2` stay not
  implemented, each listed with the decision that leaves it in a Conformance test, since a vector whose outcome the model
  cannot decide at the parse is read as not a vector the adapter answers; `ea0006`'s vectors are listed apart, as a row.
- **The library commit's gap** (decision D-js-last-model-commit): until SJL-15.5's base the session lands no change to
  `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*` but an SJL-15.2 model commit, and each later stage's preconditions
  check that no other merge changed those paths; merges the session does not make are not bound by it.

The stage table's row EA0008 still reads, in its `rows` cell, "no parse-time site (eval-time; neither engine refuses: CAT
`neither`)", which stage 5c's site has made stale for the library; the table is left as written, since bundle
`sjl-13-001`'s tools read it, and the site listing prints the cell with that note. **Publication.** The owner's answer
of 2026-11-27 ("All publish-decisions can be done and run. So if a publish yes/no is the question, do the publish, wait
for the nuget-package-availability and continue", given in chat, unasked) answers the publication decision
D-js-packable leaves to the owner, "asked only after stage 8 and stage 9's listing", as publish: the publication follows
stage 9's listing, and JSD-0083's decision D30's syntax-half check is still read as the records require. This stage
publishes nothing, and D-js-packable's text is left as written. No rule file is added or edited, and no earlier output
changes. "What it will hold" above is left as written.

*(Noted 2026-11-27, at SJL-15.2 stage 8, after its check 3b was seen; the note above is left as written.)* **Check 3b's
bound, and the owner's answer of 2026-11-27.** The stage's check 3b, a rehearsal that decides nothing, parsed the whole
parse corpus by the probe's corpus digest mode (`Broiler.ECMAScript/Broiler.ECMAScript.Probe/CorpusDigest.cs`) at the
stage's head then, `20e53654`, which requests the model, and at its parent `b92ef028`; the scratch harness below ran at
`20e53654` too. Check 3b was not taken again at the stage's later commits, which change no code the digest mode reads:
in the library they change only documentation-comment lines. Before it ran, the session wrote down, and logged by
SHA-256 outside the repository, the bound of the inputs that could move from accepted to refused: the lines of
configuration V whose expectation in bundle `sjl-13-001`'s
[`classification.tsv.gz`](../sjl-13-001/classification/classification.tsv.gz) is `either`. The check's words for a line
outside its classes are "Any line outside these is a fault: stop and report." Lines moved from accepted to refused
outside that bound, so the bound, predeclared before the rehearsal ran, was too narrow. A scratch harness parsed each of
them with the member off and on: each is accepted off and refused on, and its first diagnostic is a row `SemanticRows`
holds. They are, by input and variant, with the row behind each, and its shared code and message identifier as
[`SemanticRows.cs`](../../../Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticRows.cs) gives them:

- **E6**, the eval request whose caller is a class field initialiser: T028759, T028761, T028764, T028766, T028768,
  T029504 and T029513 (variant E6 each), each refused by EA0005 (`JSE1905`, `class.initializer.arguments`, for
  `arguments` in eval code whose caller is a field initialiser, PerformEval step 11.h). Bundle `sjl-13-001`'s
  classification gives each of these lines `accepted` (column `expect`), with reason `eval-vm` and basis `B3:E6`, so the
  model's refusal differs from that classification. Nothing in bundle `sjl-13-001` is revised here.
- **test262 negative tests**, each `parse:SyntaxError` in
  [`corpus.manifest`](../../../conformance/parse/corpus.manifest), classified `refused` with reason `test262` in bundle
  `sjl-13-001`'s classification, and accepted with the member off: T037840, T037841 and T037842 (variant module),
  refused by EE0054 (`JSE1415`, `assignment.target.invalid`); T041636 and T041638 (variant module), refused by EE0171
  (`JSE1612`, `module.export.undeclared`); and T048863, T048869, T049556 and T049562 (variants strict and sloppy each),
  refused by EE0054 (`JSE1415`). Bundle `sjl-13-001`'s
  `classification-readings.tsv` reads each of these lines `either`
  (reading S1, or S2 for T041636 and T041638), which the bound, written from the classification file alone, left out.
- **The line refused both ways whose digest moves**, T041624 (variant module): its first diagnostic is EE0168
  (`JSE1609`, `scope.lexical.duplicate`, a row of `Rows.cs`) with the member off and EE0170 (`JSE1611`,
  `module.export.duplicate`) with it on, a `semantics` row `SemanticRows` holds. That is inside the digest class written
  before the rehearsal, "refused both ways: the digest may move only where the member-on parse reports a `semantics`
  row".

**The owner's answer of 2026-11-27**, given in chat, the owner's own, quoted verbatim: Asked (2026-11-27, in chat):
"Stage 8 (Broiler.JS's last semantic-model change) is built and pushed, and every other check passed. One rehearsal
check failed, and its own rule makes that your call. That check, 3b, parses the whole corpus with the model switched on,
at stage 8 and at its parent. Before it ran, I wrote down which inputs could move from accepted to refused: 2,488 moved,
and 20 of them were outside that list. Each of the 20 was traced to a named early-error row. 13 are test262 negative
tests that test262 expects to fail with SyntaxError. The library now refuses them, as test262 expects. The other 7 are
an eval case (E6) whose code runs from a class field initializer and uses `arguments`. Row EA0005 refuses these, as the
spec's PerformEval step 11.h requires, but the existing classification in bundle sjl-13-001 expected them to be
accepted, as Broiler.VM's E6 result. The rehearsal decides nothing on its own, but rewriting the list after seeing the
results is a reading you reserve. How should I proceed?" Chosen: "Acknowledge, merge (Recommended)" — "Record a dated
note that the predeclared list was too narrow and name all 20 lines with the row behind each, marked as weaker evidence
because it is written after the rehearsal. Note that the 7 E6 lines differ from sjl-13-001's classification. Then open
stage 8's PR and merge it, and take part B and parts F and G after the merge as planned. No code changes." Not taken:
"Hold, examine E6 first" — "Keep stage 8 unmerged. First check each of the 7 E6 lines against the spec and Broiler.VM,
and report back on whether EA0005's refusal or sjl-13-001's classification is right. Then ask you again. Everything
after it waits, about a few hours."; "Hold, revise classification" — "Keep stage 8 unmerged and prepare a dated revision
of bundle sjl-13-001's classification for the 7 E6 lines for you to approve. Then re-take check 3b against it and
merge."

Revising the bound after the rehearsal was seen is a reading the owner reserves, as the question says, and it is the
owner's: by this answer the bound is read as too narrow and the lines above are named, each with the row behind it, and
that reading is weaker evidence, because it is written after the rehearsal was seen (as bundle `sjl-13-001`'s [first
revision](../sjl-13-001/decision-rule-revised-2026-11-02.md) counted runs "taken and seen at the stage's branch heads",
"none of which is a run of a part"). The bound and the expected moves stay as they were written and logged before the
rehearsal, and are not derived again. Nothing is declared met or accepted by it: check 3b decides nothing, and part B
and parts F and G of this bundle's rule are taken after the merge and read by the rule as planned. No rule file is added
or edited, and no earlier output changes.

*(Noted 2026-11-28, after SJL-15.2 stage 8's merge.)* **The tenth model commit is
`159fd811f74d0f43e7ed7327081267a96f8f1196`**, the merge of Broiler-Platform/Broiler.JS#1151 (head `c8518398`), whose
first parent is `b92ef028327b7420d4f489cb805ef5270623e760` (Broiler-Platform/Broiler.JS#1150, stage 7's part B
records). It changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`, `Broiler.ECMAScript/Broiler.ECMAScript.Probe/`
and the Frontend and Conformance tests, among others, and descends from W2 (`83a9bd82`) and from the first nine model
commits `be6c4a5c`, `6c61879b`, `d87044c9`, `56272150`, `4d8aa93a`, `84d84cc3`, `30af0dad`, `2c48beb1` and `950bea8f`.
Its first parent is no model commit: nothing from `950bea8f` to `b92ef028` changes a path under
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`, and the merges on the default branch's first parent from `4d8aa93a`
that change such a path are exactly `84d84cc3`, `30af0dad`, `2c48beb1`, `950bea8f` and `159fd811`. The note above of
2026-11-27 at SJL-15.2 stage 8 reads "This branch's merge will be the tenth model commit: SJL-15.2 stage 8, the
library's last model commit, named here once it exists"; this names it. The section "The commits"' second item, "named
here when each exists", is left as written: the library commit, the base commit and the after commit do not exist yet.
Whether `159fd811` is the library commit is read only once the base commit exists (decision D-js-library-readings).

*(Noted 2026-11-28, after part B's runs at `159fd811`.)* **Part B at the tenth model commit.** The note of 2026-11-27
at SJL-15.2 stage 8 reads "Part B is taken after it, against its own first parent (decision D-js-part-b-method), with
both workflows' push runs imported and decision D-js-part-b-attempt applying" and "The reading at it will be limited to
the model commits taken so far." It is taken, in [`part-b-159fd811/`](part-b-159fd811/README.md), as part B at the
first nine model commits was taken and in the same layout: bundle `sjl-12-001`'s tool, the same tree (`5ede6114`) at
both commits, built and run as the rule says from a clean `git archive` of `159fd811` and of `b92ef028`, entry points P
and K and the `--dump` mode over every input and variant of `conformance/parse/corpus.manifest`, the suite's archive
checked by its SHA-256 before each run; compared by `scripts/compliance/compare_parse_corpus.py acceptance` with no
classification file and by the dumps' hashes row for row; and both workflows' push runs at `159fd811` imported as at the
ninth model commit. Nothing merged to the default branch from the merge until both push runs had concluded. What the
runs say:
- **Both runs are complete and identical in every field**: each report holds every input and variant of the manifest,
  at P and K and once for the dumps, with its end line; the comparison finds no difference and every row line of both
  modes is the same. The reports' headers differ only in each engine assembly's module version id, which is a build's
  name, not an answer: two builds of `b92ef028` in two build trees differ the same way with every row the same, as two
  builds of `26c6d6ec` did at the ninth model commit.
- **Stage 8's change does not reach the tool's dumps or its answers.** Stage 8 adds no line kind to the library's
  canonical dump and no member, type or row to the model; under the Frontend it changes only documentation lines and
  the project file's comment and description, so the rows table, which its tests now hold equal to the stage table's
  `semantics` rows but EA0006, is unchanged. Its one change of behaviour is the probe's corpus digest mode, which now
  requests the model through `CorpusDigestRequest.WithModel`. This tool does not use the probe, which nothing under
  `Broiler.JS/` or in bundle `sjl-12-001` names and no project the tool builds references (an inference from the
  projects' references); it writes its own dump of Broiler.JS's tree, reaches the Frontend only through Broiler.JS's
  parser, and nothing under `Broiler.JS/` or in bundle `sjl-12-001` changes between the two commits or sets
  `ParseRequest.BuildSemanticModel`, so the earlier stages' model lines, as
  `part-b-950bea8f/identity/model-captures.txt` showed for stage 7's, are
  written for neither commit's parses
  (`part-b-159fd811/identity/digest-model.txt`). The `--dump` output and
  P's and K's answers are identical at both commits.
- **Shared libraries' push run concluded `success`** in its first attempt, every job green, both `native-aot-probe`
  jobs among them; its Build and SL rules jobs test `Broiler.ECMAScript.slnf`, so its six `Broiler.ECMAScript.*` test
  projects, each passed on both systems. Nothing was re-run.
- **ci.yml's push run concluded `success`** in its first attempt, every job green, with no re-run: its Test step, which
  since #1134 tests every project of `Broiler.JS.slnx` but those of `Broiler.ECMAScript.slnf`, passed the fifteen
  `Broiler.JavaScript.*` test projects on Linux and on Windows, the isolated CompilerScaling step ran on both, and the
  engine corpus passed in its two vectors jobs. So the re-run decision D-js-part-b-attempt allows was not needed.

**The reading**, taken as recommended under the owner's direction ("Please do all recommended decisions and skip
waiting for review."): **part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`,
`30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`, `2c48beb1e332dd7c9fa1577705ed5458b5686c1f`,
`950bea8f315aa5f10d4b251a7d39ed7658912512`, `159fd811f74d0f43e7ed7327081267a96f8f1196`), limited to them; the part's
verdict waits for the last model commit before the base.** At `159fd811` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. Even now the verdict waits
for the base: whether `159fd811` is the last model commit before the base is known only once the base commit exists,
and the library commit is fixed only at SJL-15.5's merge. The readings at `be6c4a5c`, at `6c61879b`, at `d87044c9`, at
`56272150`, at `4d8aa93a`, at `84d84cc3`, at `30af0dad`, at `2c48beb1` and at `950bea8f`, and the first one's flag, in
the notes above of 2026-11-24, 2026-11-25, 2026-11-26 and 2026-11-27, stay as written. A NOT MET at any later model
commit makes part B NOT MET. **Next:** parts F and G and bundle `sjl-13-001`'s part E at the tenth model commit
(decision D-js-library-runs), read at stage 8's commit, the library commit if no model commit lands before the base
commit; then stage 9's listing. No rule file is added or edited, and no earlier output changes.

*(Noted 2026-11-28, after the runs of parts F and G and of bundle `sjl-13-001`'s part E at `159fd811`.)* **Parts F and
G, and bundle `sjl-13-001`'s part E, at stage 8's commit.** The note above of 2026-11-28 on part B's runs at `159fd811`
names the next step: "parts F and G and bundle `sjl-13-001`'s part E at the tenth model commit (decision
D-js-library-runs), read at stage 8's commit, the library commit if no model commit lands before the base commit; then
stage 9's listing". They are taken, in [`library-runs-159fd811/`](library-runs-159fd811/README.md), with its
[`env.txt`](library-runs-159fd811/env.txt) and [`commands.txt`](library-runs-159fd811/commands.txt), at
`159fd811f74d0f43e7ed7327081267a96f8f1196`, after stage 8's part B records merged (Broiler-Platform/Broiler.JS#1152,
`2e4a3c9e`, part B read MET on the retained runs at the model commits taken so far, `159fd811` among them) and after
both push runs at `159fd811` had concluded. No model commit has landed after `159fd811`: the default branch's
first-parent merges from `4d8aa93a` that change a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*` are
exactly `84d84cc3`, `30af0dad`, `2c48beb1`, `950bea8f` and `159fd811`, and nothing from `159fd811` to `2e4a3c9e` changes
such a path (decision D-js-last-model-commit). No rule file moved since stage 8's merge, and part F's tools are those
stage 8 committed, their digests in [`hashes.txt`](hashes.txt). Every local run is taken from a clean `git archive` of
`159fd811`, in Release with no build server, with `TZ=UTC` and no `LANG`, `LC_*` or `BROILER_*` variable, one at a time
through the machine's build lock and idle gate; part G's hosted half is imported by GET only, and nothing was
dispatched, cancelled or re-run. The steps that did not run through, none producing an output a reading rests on, are
kept in the folder's [`first-attempt/`](library-runs-159fd811/first-attempt/README.txt) and were taken again whole; part
D's local half and bundle `sjl-13-001`'s part E archived the commit less its top-level `docs/` and `logs/`, which none
of their commands reads; and the bash rendering of `eng/pack.ps1`, bundle `sjl-13-001`'s
`pack-shared.sh` re-checked against `eng/pack.ps1` at `159fd811`,
adds the checks of it that rendering left out, its diff kept beside it. The rehearsals stage 8 took on its branch decide
nothing and are no part of these runs.

**The direction and the readings these runs are read by.** No answer of the owner's to the readings parts F and G depend
on exists. They are the session's readings, taken under the owner's direction of 2026-10-18, which
[`SharedLibraries.md`](../../roadmap/SharedLibraries.md)'s section "Shared static semantics (SJL-15)" quotes: "Please do
all recommended decisions and skip waiting for review." Stage 8 recorded them on its branch, in its first change, before
any rehearsal and before any run of parts F and G, as decisions D-js-digest-model, D-js-vector-listing,
D-js-part-f-tools, D-js-library-readings, D-js-adapter-final and D-js-last-model-commit there, and in the note above of
2026-11-27 at SJL-15.2 stage 8; they are not the owner's answers, each is flagged for the owner, and the owner may rule
otherwise. As stage 8 recorded them:
- **EP0017 and EP0018** (decision D-js-library-readings): "EP0017 and EP0018 are named, with their reason, as no row the
  model can report: "EP0017 and EP0018 have no report of their own: no goal is ShadowRealm's, and EA0003, EA0004 or
  EE0162 refuses their source first" (`SemanticRows.cs`), with decision D-js-semantic-rows; EA0006 is named as a row
  only a run reaches."
- **Part F's readings** (decisions D-js-part-f-tools and D-js-adapter-final): "Its listing of the milestone's facts
  and its listing of engine types decide part F, with the rule's part F control"; "JSD-0080's rows, the engine rows with
  a producer and bundle `sjl-13-001`'s part H's controls are printed and kept and decide nothing of part F"; ""The
  caller's lexical names" is looked for at stage 5c's members, `InheritedContext.CallerScopes`, `CallerScope`,
  `SemanticModel.DirectEvalCalls`, an item of its own, and `SemanticModel.CallerScopesOf`."; and "The value vectors that
  earlier stages left to part F stay not implemented".
- **Part G's readings** (decision D-js-library-readings): "Part G reads bundle `sjl-13-001`'s part C as its first
  revision restates K2, and its part D as first written, at this rule's library commit: its hosted half Shared
  libraries' push run there, both `native-aot-probe` legs, whose first attempt decides, every attempt retained, a failed
  first attempt going to the owner; its local half the linux-x64 publications there. Part C's dump mode is the probe's
  corpus digest mode, as at bundle `sjl-13-001`'s library commit. Bundle `sjl-13-001`'s part E is taken as checks and no
  part decides by it. Part F's control suppresses EE0018's report, not its entry, and its revert is checked against the
  whole run's listing."
- **When the runs count** (decision D-js-library-readings): "For parts F and G, "the base it names" is the library
  commit they name; a run taken at stage 8's commit after it exists is a run at the library commit if, once the base
  commit exists, stage 8's commit is the last model commit before it; until then it is read conditionally, as
  D-js-library-runs says." Whether the rule's "No run is taken before the base it names exists" admits these early runs
  is the owner's, and is not decided here.

**What the runs say** (the folder's [`README.md`](library-runs-159fd811/README.md) gives each with its file):
- **Part F.** The checklist's listing of the milestone's facts passes, every item of every fact having its public
  member, and its listing of engine types finds no public type or reference naming an engine; JSD-0080's rows and the
  engine rows with a producer pass too, and both of bundle `sjl-13-001`'s part H's controls are reported, as
  predeclared. The site listing gives every `semantics` row of the stage table a site in the library's code but EA0006,
  named with its reason as a row only a run reaches, and EP0017 and EP0018, named with the reason `SemanticRows.cs`
  states; the stage table's EA0008 cell is printed with "stale for the library: a site exists". The library-level run
  passes every test, its per-vector listing lands in the run's `trx` log, and every vector the adapter answers matches
  at the parse. The rule's part F control, EE0018's report suppressed, is reported: the library-level run reports
  exactly EE0018's refusal vectors, and no other, as differences; reverted, the whole run's listing is the unpatched
  run's, byte for byte.
- **Part G, its part C half** (bundle `sjl-13-001`'s part C, its control K2 as that bundle's first revision restates
  it). SL9 passes, and SL2; the probe's corpus digest mode, requesting the model, gives what part C's MET line asks,
  "every input gives one hash in all four parses", the runs the same bytes and the run with `--two-threads` reporting no
  difference. K1 makes run 2 differ from run 1, and SL2 refuses the patched library; K2 makes run 1 and run 2 differ, so
  the comparison of the runs' hashes reports the difference; each control, reverted, agrees again with the run. These
  runs compare each input's digest across processes and read no outcome against bundle `sjl-13-001`'s classification, so
  the E6 lines that the note above of 2026-11-27 on check 3b's bound names as differing from it are read by no part
  here, and nothing in bundle `sjl-13-001` is revised.
- **Part G, its part D half** (bundle `sjl-13-001`'s part D as first written). Locally on linux-x64 both publications
  succeed with no warning and no managed assembly in the Native AOT folder, and the Native AOT image's, the JIT
  publication's and the JIT build's reports are the same bytes, with no failure. Hosted, Shared libraries' push run
  `46082299097` at `159fd811`, whose first attempt is its only attempt and decides: every job succeeded, both
  `native-aot-probe` legs among them; in each leg both publications report no trim, AOT or single-file warning, and the
  reports are the same bytes, the local runs' too, with no failure.
- **Bundle `sjl-13-001`'s part E, as checks.** Every architecture test passes, SL1 to SL10 with their witnesses refused
  and SL6's public API equal to `PublicAPI.txt` in both directions; the shared packages pack with package validation and
  pass the rendering's checks; the pristine consumer passes; the assurance check finds no violation; and the workflow's
  own pack and assurance jobs at `159fd811` succeeded.

**The readings**, each taken as recommended under the owner's direction:
- **part F read MET on the retained runs at `159fd811f74d0f43e7ed7327081267a96f8f1196`, at stage 8's commit, the library
  commit if no model commit lands before the base commit**;
- **part G read MET on the retained runs at `159fd811f74d0f43e7ed7327081267a96f8f1196`, at stage 8's commit, the library
  commit if no model commit lands before the base commit**: its part C half as bundle `sjl-13-001`'s part C, its control
  K2 as that bundle's first revision restates it, and its part D half as that bundle's part D as first written, its
  hosted half the first attempt of Shared libraries' push run `46082299097` and its local half the linux-x64
  publications, each half read MET on the same runs;
- **bundle `sjl-13-001`'s part E: taken at stage 8's commit as checks; no part of the rule decides by it.**

Each is "taken again at the actual library commit if another model commit lands or the rule does not admit
the early run" (decision D-js-library-runs). Whether the rule admits the early run is the owner's, and is not decided.
The readings rest on the session's readings quoted above, taken under the owner's direction, not on answers of the
owner's, and the owner may rule otherwise. The readings of part B, and the first model commit's flag, stay as written.
Every clause is unmet, and none of it is accepted. **Next:** stage 9's listing, for JSD-0083's decision D30's
syntax-half check; then the publication, which the owner's answer of 2026-11-27 ("All publish-decisions can be done and
run. So if a publish yes/no is the question, do the publish, wait for the nuget-package-availability and continue")
answers as publish. No rule file is added or edited, and no earlier output changes.

*(Noted 2026-11-28, at SJL-15.2 stage 9.)* **Stage 9's listing, and Q1.** The note above of 2026-11-28 after the runs of
parts F and G names the next step: "**Next:** stage 9's listing, for JSD-0083's decision D30's syntax-half check; then
the publication". The listing is taken, in [`stage-9/listing-e4b6b49e-159fd811.md`](stage-9/listing-e4b6b49e-159fd811.md),
from Broiler.JS `5ad84ae2` (Broiler-Platform/Broiler.JS#1153) and Broiler.VM `d384611f` (Broiler-Platform/Broiler.VM#234),
its raw `git` outputs in [`stage-9/raw/`](stage-9/raw/) and their commands in
[`stage-9/commands.txt`](stage-9/commands.txt). It lists, by first-parent merge, every source change from tag
`ecmascript-v0.1.0-preview.11` (`e4b6b49e`), the version Broiler.VM pins for `Algorithms`, `Frontend`, `Intl` and
`Generation` (its `Directory.Packages.props`, lines 28, 34, 40 and 48 at `d384611f`), to stage 8's commit `159fd811`. The
folders of `Algorithms`, `Intl` and `Generation` do not change. The Frontend's folder changes in the model commits alone,
`be6c4a5c` to `159fd811`: nothing under it changed from `e4b6b49e` to preview.12's commit `2f012739`, so its diff since
preview.11 is its diff since preview.12. The inputs outside the folders that changed are listed and labelled, in two
groups: the build and workflow inputs, and the test and gate inputs the publish workflow's `validate` job reads (the
corpus under `conformance/vectors/`, `scripts/conformance/` and `scripts/packaging/test_pristine_consumer.py`); the
two changed paths in neither group, `scripts/compliance/run_test262.py` and the engine's folder `Broiler.JS/`, are
named. Whether any of them counts as a "source diff" is Broiler.VM's to classify, and is not decided here. What changed
from `2f012739` to `159fd811` is listed too, since preview.12 is published.

**Q1**, "Publish a Broiler.ECMAScript stream version carrying the semantic model, from stage 8's commit, for Broiler.VM's
pin commit (D-pin)?", which decision D-js-packable has asked "only after stage 8 and stage 9's listing", is answered by
the owner's answer of 2026-11-27, given in chat, unasked, after the session listed the owner's open decisions: "All
publish-decisions can be done and run. So if a publish yes/no is the question, do the publish, wait for the
nuget-package-availability and continue". The session reads it as answering Q1 as publish, with D30's syntax-half check
still read as the records require; the listing quotes the session's record of the answer whole, the session's reading
with it, which the session holds and this repository does not. So the session
publishes after this listing merges, by a dispatch of `publish-shared.yml` on `main`, and waits until nuget.org lists
the version. With an empty version input, `eng/resolve-preview-version.mjs` resolves `0.1.0-preview.13`: nuget.org
lists `0.1.0-preview.12` for all four packages and tag `ecmascript-v0.1.0-preview.12` exists, and nothing higher does.
The suffix, `preview.12` (`Broiler.ECMAScript/Directory.Build.props:38`), need not move first: the resolver takes it as
the floor and goes past every spent number, and "Moving it publishes nothing" (the same file, line 30); preview.11 and
preview.12 were both published by dispatches from trees whose suffix read `preview.8`. Beyond preview.12, in the four
packages' folders, the version carries the Frontend's model commits and nothing in the other three folders, and the
tree it is built from differs from preview.12's commit also by the labelled inputs of both groups, if `main`'s tree
outside `docs/` is still `159fd811`'s when it is packed.

**D30's syntax-half check.** The listing quotes D30 whole from Broiler.VM `d384611f`. What it gives the check is the
listing; listing the changes in SJL-15's cut-over record, classifying them "by SJL-15's rule here as a correction by
row", and whether the labelled inputs count, are Broiler.VM's, at its pin commit. No such record exists before the pin
commit, and the model commits touch syntax-half files and may not be corrections by row; the check is read neither as
met nor as unmeetable. Carried as information: `Broiler.JavaScript.Parser`'s package depends on the Frontend at the
shared folder's version (`Broiler.ECMAScript/Directory.Build.props:28-30`); whether the published source must be the
library commit is unknown, since Broiler.VM's pin commit admits the version "as the owner published it"; a later
version for SJL-15.4 needs a second pin commit; EP0017 and EP0018, and the other readings parts F and G rest on, are the
session's readings flagged for the owner; and whether the rule admits the early runs at `159fd811` is the owner's, and is
not decided.

This records-only merge changes no `Broiler.ECMAScript/` path and is no model commit. No rule file is added or edited,
no decision's text changes, and nothing is dispatched or published here. Every clause is unmet, and none of it is
accepted. **Next:** the publication of `0.1.0-preview.13` by a dispatch of `publish-shared.yml` on `main` after this
merge; then Broiler.VM's pin commit (its decision D-pin), whose classification of the listed changes is Broiler.VM's.

### SJL-15.5's records before its base (noted 2026-12-08)

Filed on this records branch, which merges before SJL-15.5's base commit exists (decision PR-155-17 in
[`SharedLibraries.md`](../../roadmap/SharedLibraries.md)): the dated rule files of 2026-12-03, 2026-12-03b, 2026-12-03c,
2026-12-04, 2026-12-04b, 2026-12-05, 2026-12-06 and 2026-12-08; part C's comparison under `tools/part-c/`; part H's second
seeds under `inputs/`; SJL-15.5's predeclared list under `cutover/predeclared/`; and part J's protocol (below).
`decision-rule.md` and the revision of 2026-11-17 are unchanged, and the rule commit stays `98f2590d`.

**Each dated rule file is filed byte-identical to the text whose SHA-256 the session logged, with the time, when it
was fixed** (decision PR-155-22):

| File | SHA-256 | Logged (UTC) |
|---|---|---|
| [`decision-rule-revised-2026-12-03.md`](decision-rule-revised-2026-12-03.md) | `fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33` | 2026-12-03T19:16:25Z (as re-quoted) |
| [`decision-rule-revised-2026-12-03b.md`](decision-rule-revised-2026-12-03b.md) | `5daa66329699310644630cf727e660203b1f4cb27543dbcfe6cf6c1e2cbd4922` | 2026-12-03T19:14:11Z |
| [`decision-rule-revised-2026-12-03c.md`](decision-rule-revised-2026-12-03c.md) | `c9321be1e0b87ad26f9c9440736e3e2e0c77886518205a07e19d9249035a2fd4` | 2026-12-03T22:14:48Z |
| [`decision-rule-revised-2026-12-04.md`](decision-rule-revised-2026-12-04.md) | `e1ef476967e4ce9913b2ac128a1fcbb8b2aa307996ae62441655631e68e31215` | 2026-12-04T11:27:19Z (as its review fixed it) |
| [`decision-rule-revised-2026-12-04b.md`](decision-rule-revised-2026-12-04b.md) | `4fa6af5b06cd9ffd64691f34a94ef3c66957ca99049f4dd2cf5756299e67e0f5` | 2026-12-04T23:18:07Z |
| [`decision-rule-revised-2026-12-05.md`](decision-rule-revised-2026-12-05.md) | `3c376afe502e60a4a95c8e213db432616f5eb54fe27ba1c7fc71837ae1b709ab` | 2026-12-05T10:11:49Z |
| [`decision-rule-revised-2026-12-06.md`](decision-rule-revised-2026-12-06.md) | `11db640903dc2f6238d81275c3053487c960c592d26c637524c4420ab3fb96dd` | 2026-12-06T21:31:42Z |
| [`decision-rule-revised-2026-12-08.md`](decision-rule-revised-2026-12-08.md) | `8665f7c331d80bc8d1d51378c60b54af27354f72c342112521b1da68abb3664d` | 2026-12-08T08:29:20Z |

Each says what was seen before it was written. Between the logging of each of the first seven and this filing, the
session's later scratch steps and comparisons of SJL-15.5's local branch were seen as they were taken, and nothing in the
file was changed. The first three were fixed before any SJL-15.5 scratch run; the text of 2026-12-03 was re-quoted to
the exact words the owner was shown before it was first used and is filed as re-quoted; the text of 2026-12-04 is filed
in the form its review fixed before any commit of SJL-15.5 (the earlier logged form superseded); the next four were
fixed after the scratch steps each names. The text of 2026-12-08 carries the owner's answer 59a; it was written at this
filing, after SJL-15.5's scratch steps were seen, as it says, and fixed and logged before it was added here; no scratch
step or run was taken between its logging and this filing. *(Added 2026-12-08, after the first commit of this records
change:)* the session's log of the text of 2026-12-08 is filed as
[`cutover/predeclared/hashes-log/b0-hashes.txt`](cutover/predeclared/hashes-log/b0-hashes.txt), so that the file can
be checked against its log as the first seven can against `hashes-log/a0-hashes.txt`.

**Disclosures, the session's, none changing a filed text:**
- The text of 2026-12-04b says "eight" window-1 probe items (in its "What it does not admit" and "What it decides"
  sections); the eight are seven probe items and one changed message, as its own item 3 and the owner's answer 48b
  say. Read "eight" so.
- The text of 2026-12-04b reads 46a's "the file the commit moves them to" of each literal alone; the owner's answer 50c
  ("One file only") later settled it the narrow way, carried by the text of 2026-12-05.
- The text of 2026-12-06 says it was written before commit 2's rebuilt candidate was made. That holds for the candidate
  commit object; its tree had been written once, unrun and uncompared, by a review's single run of the rebuild script
  before the text was fixed, which the text's list of what was seen does not name.
- Part C's codes reading aid (`tools/part-c/codes-aid/`) was written and hashed after A-2's reference run at
  `783e5759` and before SJL-15.5's first commit; it is a reading aid (it decides no class) and is filed unchanged.

*Added 2026-12-08, after the first commit of this records change, on its review; none changes a filed text:*
- The text of 2026-12-08 quotes part C's MET line as `decision-rule.md` has it, and its item 1 ("Part C admits, besides
  the differences in C1, E, T and M, exactly these two") and item 4 ("the classes E, T, C1 and M") name the same four.
  The revision of 2026-12-03 (its item 2) had already widened the MET line to "every difference is in C1, E, T or M, or
  in rev-pass-absent, and is listed", and the text of 2026-12-08 leaves the earlier revisions standing but where its
  item 1 says. Read item 1's "besides the differences in C1, E, T and M" as "besides those the MET line as revised on
  2026-12-03 admits (C1, E, T, M and rev-pass-absent)"; the text of 2026-12-08 narrows nothing of that revision.
- The text of 2026-12-08 carries, beyond answer 59a's chosen text, paragraphs it labels the session's reading: where
  the deleted check stands; the reading of ECMA-262 15.5.1 and 15.8.1; and how part C's hashed classifier and its MET
  line read the two variants, which admits a listed difference only where its base outcome is `refused` "with the type
  and message the base gives above" (`Broiler.JavaScript.Runtime.JSException:SyntaxError`, `Duplicate parameter name
  not allowed in this context`) and its after outcome `accepted`. Answer 59a's chosen text says "refused at the base,
  accepted after" and names no type or message, so that condition is the session's, written after SJL-15.5's scratch
  steps were seen. These readings are named here for the owner, who may overturn them; this note decides none of them.
- The text of 2026-12-08's list of what was seen before it was written does not name two things read at the stage that
  wrote it, before the text was fixed: Broiler.VM's window-2 evidence at `e781732b` (that repository's bundle
  `sjl-15-001` README and its JSD-0088), and the session's paper drafts of this records change, written on 2026-12-07.
  Neither is a run of this rule.

**The owner's answers on SJL-15.5 that no dated file carries**, quoted from the session's record (each the owner's own,
given before any SJL-15.5 run unless it says otherwise):
- 41a (Q-155-1, base runs and dispatches). Chosen: "After the merge, no hold (Recommended)" - "SJL-15.5 merges first.
  Every base run is taken from a clean archive of its first parent, as SJL-17.5's were. I dispatch test262-evidence.yml
  once for the base and once for the after commit. Main is not held." Not taken: "Hold main as for W2"; "Not yet".
- 41b (Q-155-2, parts F and G at 159fd811). Chosen: "Admit the early runs (Recommended)" - "F and G stand once the base
  exists and 159fd811 is confirmed as the last model commit before it. Nothing is rerun." Not taken: "Retake the local
  halves"; "Retake both halves".
- 41f (Q-155-6, part J). Chosen: "Your lane, after merge (Recommended)". The session's record gives the chosen text
  only in summary, which reads (a summary, not a quotation): protocol note first (lane win-x64-r7-5800x,
  docs/roadmap/Measurement.md's harness, nine repetitions rotating B, A, A-again, the lane condition), then a brief to
  the owner. Not taken: "Record it void". The protocol note follows below.
- 41h (Q-155-12, part B's attempt flag at be6c4a5c). Chosen: "Keep 2nd-attempt reading (Recommended)" - "Part B is read
  as recorded, and the flag is closed." Not taken: "First attempt decides"; "Later".
- 42b (the configuration-J seed). Chosen: "Keep the list as hashed (Recommended)" - "Any move seen only in configuration
  J stops the stage and comes to you then, by row (Q-155-7) or as a rehearsal stop (Q-155-10)." Not taken: "Read J at
  A-2, add an addendum".
- 42c (41c and the classifier checks). Chosen: "Stands, disclosed (Recommended)" - "File the dated text as hashed. The
  script checks are disclosed in it and are not scratch comparisons of SJL-15.5." Not taken: "Read as scratch
  comparisons".

**The owner's answers 59a to 59c of 2026-12-07**, given after SJL-15.5's scratch steps were seen and before any judged
run, quoted verbatim as the session's record holds them, with the options not taken. Answer 59a is also carried by the
dated rule file of 2026-12-08, which it orders; answer 59b concerns SJL-15.5's commit 3a, which is not yet made, and is
recorded in its cut-over record when that commit is made; answer 59c is applied in the note under decision PR-155-20 in
[`SharedLibraries.md`](../../roadmap/SharedLibraries.md):
- 59a (Q-155-26, SJL-15.5; asked 2026-12-07 ~20:45Z, before any judged SJL-15.5 run, while W2-8b ran). Q: J000072 `async function f(a, a) {}` and J001979 `function* g(a, a) {}` (sloppy), admitted by answer 50a "beside SJL-15.5's predeclared list, not a class of this rule", move at K from refused to accepted; part C's hashed classifier has no class for a move to acceptance, so part C cannot read MET while they move. How should the judged reading treat them?
  Chosen: "Admit the two by row now (Recommended)" - before any judged run, a dated rule file admits at part C exactly these two K moves (J000072, J001979 sloppy; refused at the base, accepted after), by row, with the deleted check and ECMA-262 15.5.1, 15.8.1, as 50a admitted them to the list; it says it was written after SJL-15.5's scratch steps were seen. Strict variants stay refused; nothing else widens. A part A row of the same kind, if B-2's mandatory local test262 shows one, comes to the owner by row then, before B-5 and B-6.
  Not taken: "Admit by cause, at C and A"; "Read 50a as already admitting them"; "Leave them regressions".
- 59b (Q-155-27, SJL-15.5 commit 3a; asked with 59a). Q: the Annex B alias's variable scope (row AB1) is found by the draft's own walk over the model's public scopes (kind, parent; scope-kind filter), the walk the library does internally (AnnexBVarScope); no public member gives it; 53b asked commit 3 to read the model's answer. Which form?
  Chosen: "Keep the walk, recorded (Recommended)" - the walk reads only public scope facts; recorded in the cut-over record as a composition of public answers, as reading (t) recorded FF4's names. No library change; the library commit stays 159fd811.
  Not taken: "Add the member to the model first"; "Hold 3a for a redesign".
- 59c (reading P4-3, SJL-15.5; asked with 59a). Q: commit 2's e-eval-neg held the lock and waited at the idle gate when window 2's push-pending flag appeared, then built and ran after the flag, before window 2's push; nothing committed; every step of commit 2 is retaken. How should decision PR-155-20's note read it?
  Chosen: "A departure, recorded (Recommended)" - the note under PR-155-20 names it as a departure (a step that started its work after window 2's flag); no result from it is used.
  Not taken: "Already running, within the decision".

The session's decisions and readings on SJL-15.5 (PR-155-1 to PR-155-27) are recorded with their alternatives in
[`SharedLibraries.md`](../../roadmap/SharedLibraries.md)'s SJL-15 section. Nothing here is a run of the rule; every
clause is unmet, and none of it is accepted.

**Part J's protocol, filed before any part J run (the owner's answer 41f of 2026-12-03).** Part J reads:
"configuration: the harness Broiler.JS/docs/roadmap/Measurement.md names, on the lane the bundle names with its effective
configuration; interleaved arms; repetitions and warm-up as Measurement.md fixes them; each lane's condition, that every
workload compiles to the outcome the base gives, checked before and after", and "lane: the part is judged only on a
controlled lane as Measurement.md requires; on a lane that is not controlled the part is void - neither MET nor NOT MET -
and its runs are retained and recorded as void". The owner's answer 41f of 2026-12-03, given before any run of
SJL-15.5 (Q-155-6, "part J's lane"), chose "Your lane, after merge (Recommended)": a protocol note filed before any part J
run, naming the lane `win-x64-r7-5800x`, `docs/roadmap/Measurement.md`'s harness, nine repetitions rotating B, A and
A-again, and the lane condition, then a brief to the owner; not taken, "Record it void". This note is that protocol.
Part J is the owner's run on that lane, taken after SJL-15.5 merges (its arms are the base commit's build and the after
commit's); the session takes no part J run, and the brief goes to the owner after the merge.

- **The lane:** `win-x64-r7-5800x`, the lane the bundle names for part J by this note, the controlled lane on which
  bundle `sjl-14-001`'s part I and bundle `sjl-3-001`'s part B were taken by the owner. Its effective configuration is
  recorded by the run, as Measurement.md asks of a controlled lane; a run on any other lane is void (part J's "lane").
- **The harness and its path.** No `Broiler.JS/docs/roadmap/Measurement.md` exists at any ref; the harness is the one
  [`docs/roadmap/Measurement.md`](../../roadmap/Measurement.md) names, the benchmark project's `--compile-phases`, over
  the real corpora of `CompilePhaseMetrics` that bundle `sjl-14-001`'s
  [`inputs/workloads/README.md`](../sjl-14-001/inputs/workloads/README.md) names (part J's population: "the workloads of
  bundle sjl-14-001's inputs/workloads, as committed with that rule"), as bundle `sjl-14-001`'s B10 read the same path
  (decision PR-155-13).
- **Repetitions and their order:** nine, and in each, B, A and A-again each run once, in an order that rotates by
  repetition: B, A, A-again; then A, A-again, B; then A-again, B, A; and again. The order is balanced (each arm runs
  first, second and third in a third of the repetitions) and process-isolated (each arm's run in each repetition is its
  own process), as Measurement.md's acceptance gate asks in its item 1, and every repetition is in Q, as its item 4 asks;
  bundle `sjl-14-001`'s B10 quotes both items. Nine is that note's count, which this note keeps.
- **The harness's own repetitions and Q:** as bundle `sjl-14-001`'s B10 reads them: `--compile-phases` is passed its
  repetitions as Measurement.md's example passes them, each process reports each column as the median of its own
  repetitions, and **Q**, part J's "the median per workload and arm", is the median over an arm's nine processes of each
  process's reported median for that workload; N and D are read from those Q as the rule writes them.
- **A fresh confirmation run, warm-up, one corpus per process and the manifest:** as bundle `sjl-14-001`'s B10 reads
  them: the whole protocol taken a second time in fresh processes on the same lane if the first run would read part J
  MET, both retained, a reading that differs between the two going to the owner; no warm-up beyond the harness's own
  order; one corpus per process; the manifest, written before the first run, naming the lane's folder and the SHA-256 of
  its `machine.txt`, as the [lane's record](../lanes/win-x64-r7-5800x/README.md) asks.
- **The lane condition**, part J's "that every workload compiles to the outcome the base gives, checked before and
  after" (a reading of the session's, under the owner's direction of 2026-10-18; the owner may rule otherwise): before
  the first repetition and after the last, each arm compiles every workload once outside the timed runs and its outcome
  (accepted, or refused with its type and message) is recorded; the condition holds when A's and A-again's outcomes
  equal B's for every workload at both checks. *Not taken:* reading the condition from the timed runs' own outcomes,
  which records none.
- **The arms**, the rule's "B the base commit's build; A the after commit's; A-again, the A/A lane": each built in
  Release from a clean `git archive` of its commit, each running its own commit's harness, as bundle `sjl-14-001`'s B10
  reads "Each arm runs its own commit's harness".
- **The retention of the compiler's parse result** (an item the session left open at SJL-15.5's first commit, "decide
  before part J's lane measurement"; its reading (i) of 2026-12-04 reduced the retention of the whole parse result, in
  the commit after the first, to the map from a callee's offset to its encoded caller records, which the compiler reads
  from the model once; a later commit keeps, the same way, a map of the per-function facts it reads from the model):
  the arms are measured as their commits hold them, and the after commit's retention is
  recorded in its cut-over record (a reading of the session's, under the owner's direction of 2026-10-18; the owner may
  rule otherwise). *Not taken:* a further change to the retention before the merge for part J's sake, which would be a
  code change made for a measurement.
- **What part J decides:** no gate clause and no speed claim (the rule's "What part J decides"; the revision of
  2026-11-17, matter 2). Its figures are retained only in the bundle's part J folder.
- **Measured only by the owner.** Nothing in this note is measured by the session, and no figure is written into the
  rule, the README's readings or `docs/roadmap/SharedLibraries.md`.

### SJL-15.5's redo after the loss of 2026-12-10/11, and its records rebuilt (noted 2026-12-14)

Filed by SJL-15.5's records commit, made over the merge of `main` (`18345e2b`, Broiler-Platform/Broiler.JS#1157) into
the work package's branch `sjl-15-5` after its commit 2, as the owner's answer 97a of 2026-12-11 ("Base 783e5759, merge
after 2") orders: "the redo's branch starts at 783e5759; main (docs only) is merged after commit 2, R1 on top".

**The loss.** On 2026-12-10/11 the session's container was lost, and with it SJL-15.5's local branch, the scratch outputs
of its B-1 part and the session's records file as it then stood. The owner's answers 85a ("Rebuild records, then ask")
and 86a ("Push a backup ref") of 2026-12-11 had the records rebuilt first and a backup branch of the session's own
pushed, `claude/busy-lamport-m3yprr-sjl155-backup`, whose commits hold the records and hash lists and take the work
branch's head as a parent, after every local commit and (answer 87a) every stage close; the work branch itself is not
pushed. Answer 89a ("Record lost, drop from d") records window 1's probe sets as lost and not taken at B-1's step d,
by the dated text filed below.

**The redo.** The owner's answer 87a ("Re-plan as drafted") had the B-1 part redone: the stage scripts written anew,
reviewed and self-tested first; the designs of the commits re-derived on paper and reviewed; the reference taken again at
A-2's base `783e5759`; then the commits made afresh, each only after its gated steps were clean. Answer 92a records
commits 1b and 1c as not made. Commits 1, 1a and 2 are made, `main` is merged after commit 2 with no gated step (the
merge changes `docs/` alone), and this records commit follows. The branch has the recorded shape of the lost one; its
object ids are new.

**The records rebuilt.** The session's records file was rebuilt from what survived, each entry labelled as a
reconstruction or as an original record written after the loss; it is a scratch record and is not filed in this bundle.
It is cited by the backup commit that holds it as it stood at the merge:
`9492a06e4082e158918da66bab70ba853761c032` on `claude/busy-lamport-m3yprr-sjl155-backup`, the backup taken after the
merge, as `sjl155-backup/records/common-rules-1118-reconstructed.md` (SHA-256
`b7dfac5c1dd86ff3ab7b0b2566fb5ec5582d4ef664d5c7be22a2a5323adfed32`). The redo's later design texts (the amendments of
2026-12-12 and 2026-12-13 to the design of commits 1 to 1c, under answers 109a and 112a; the amendment of 2026-12-14 to
the design of commit 2, with its two notes; the dated text of 2026-12-12 under answer 110a with its expected file) name
no filing in this bundle and stay on that backup branch.

**Each dated text is filed byte-identical to the text whose SHA-256 the session logged, with the time, in its hash list**
(as decision PR-155-22 files the dated rule files above). The texts under answers 89a and 93a were logged before the
redo's first reference run; the text under answer 105a and its list were logged before the redo's commit 1 and before
the reference was taken again. The text under answer 105a, written after this commit's design listed its contents, says
that the redo's records commit files it, and the session's ruling of 2026-12-14 files it here with its list:

| File | SHA-256 | Logged (UTC) |
|---|---|---|
| [`dated-2026-12-11-window1-lost.md`](dated-2026-12-11-window1-lost.md) (answer 89a) | `e2cfb0d2714146fbc58a8b5d033cd5e5a0ca10e743c033df8010530c42f121b7` | 2026-12-11T15:15:24Z |
| [`dated-2026-12-11-commit1-stepc.md`](dated-2026-12-11-commit1-stepc.md) (answer 93a) | `b97e8787577c542fbdabee58ce09f085b64a2e268a447456cf08dfa36518759b` | 2026-12-11T15:15:24Z |
| [`dated-2026-12-11-commit1-stepc.tsv`](dated-2026-12-11-commit1-stepc.tsv) (answer 93a's one-row list) | `2489a7e7acdbe44d8f1e3751f140261dfd0d4cde924e3697281718896b4b673d` | 2026-12-11T15:15:24Z |
| [`dated-2026-12-12-b1probes-reference.md`](dated-2026-12-12-b1probes-reference.md) (answer 105a; its corrected copy, which says what it supersedes) | `4ec37f472cc5fca019dfa550fb95101fa080e0b7e5b241b925ed371408ac0987` | 2026-12-12T10:00:39Z |
| [`dated-2026-12-12-b1probes-reference.tsv`](dated-2026-12-12-b1probes-reference.tsv) (answer 105a's three-row list) | `adc48e8769393a4b1e67b66462d103413685fdaad4fd345b7724320c040f0096` | 2026-12-12T09:25:29Z |

Each says what was seen before it was written. Between its logging and this filing, the redo's later runs and commits
were seen as they were taken, and nothing in the file was changed. `docs/public-api.md` gains, in this commit, the row
the session's reading (p) owes for `DirectEvalSupport.Execute`'s overload with the caller's records (commit 1). Each of the
three texts says it is not a revision of this bundle's rule: it changes no part, class, row, table or bound of
`decision-rule.md` or of its revisions. The rule commit stays `98f2590d`. Nothing here is a run of the rule; every
clause is unmet, and none of it is accepted.

### SJL-15.5's commit 3a: its cut-over record (noted 2026-12-15)

Filed by SJL-15.5's records commit over its commit 3a, on the work package's branch `sjl-15-5`, in the place the owner's
answer 87a of 2026-12-11 gives it ("commit 2 with merge and R1, 3a, R2, 3b"). Commit 3a is the first of the consecutive
commits that the session's reading (s) of 2026-12-06 lets commit 3 be made as, "one row family each". This note is its
cut-over record.

**What 3a takes.** Of the rows the correspondence table gives to commit 3: row RS2's Dynamic answers of the semantic
model whose reason is a sloppy direct eval (in a function or an arrow) or a block function, which the compiler reads
through its own walk of the library's typed tree, as the owner's answer 74a orders ("Read Resolve via compiler walk");
row FF5's part for arrows (an arrow's direct eval declares into the arrow's own frame); and, of row AB1, the alias
named `arguments` alone, which the compiler recognises by the model's answer (`BindingKind.Arguments`, answer 53b). A
block function named `arguments` (K14 of the predeclared list) gets a binding of its own. The records commit after
commit 3a also gave `docs/public-api.md` a section of 2026-12-15 with one row, for the two public members 3a adds to the
compiler's `FastFunctionScope` (`CreatedArguments` and `CreateCreatedArguments`).

**What 3a leaves to commit 3b:** the rest of RS2 (its `With` entries), RS1 (its `GetVariable` half) and RS3. Row AB1's
other aliases, FF3's materialisation of `arguments` and NE1 stay for later commits of the series.

**The owner's answer 59b** of 2026-12-07 (quoted whole above, with answers 59a and 59c) chose: "Keep the walk, recorded
(Recommended)" - the walk reads only public scope facts; recorded in the cut-over record as a composition of public
answers, as reading (t) recorded FF4's names. No library change; the library commit stays 159fd811.
Recorded here: commit 3a finds the variable scope of a block function's alias named `arguments` by its own walk over
the model's public scopes. It goes from the block function's scope, by each scope's parent, to the first scope of kind
Function, Parameters, Script, Module or StaticBlock. That walk is a composition of public answers (`ScopeOf`,
`ParentOf` and `Scope.Kind`), and it re-composes the walk the library makes internally in
`DeclarationsWalk.AnnexBVarScope`, a private method of an internal class of the library
(`Broiler.ECMAScript/Broiler.ECMAScript.Frontend/DeclarationsWalk.cs`, line 910, the same file at `159fd811`, at
`18345e2b` and on this branch). No member is added to the model, and the library commit stays `159fd811`.

**Its admitted moves.** At its step d, 29 of the redo's own snippets moved as 3a's reviewed design predicted: 23
toward the specification's answer and 6 away from it. The owner's answer 125a of 2026-12-14 admitted all 29 at their
observed outputs; its admission of the 6 away is the first admission of known wrong answers, and 3a's gated steps were
then taken again. The answers that are known to be wrong remain for commit 3b or later engine work, as answer 77a
directs.

**The texts behind it.** The redo's design of commit 3a, its amendments and records of 2026-12-14 (under the session's
ruling of 2026-12-14 and answers 117a to 124a, with its development expected file, and the session's SI-2 mapping and
paper corrections) and the dated text of 2026-12-14 under answer 125a, with its correction, name no filing in this
bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as the note above says of the later
texts of commits 1 to 2.

**Corrected in place by this commit** (the records commit after commit 2 is not changed). In the note above, the
sentence "Each of the three texts says it is not a revision of this bundle's rule: it changes no part, class, row,
table or bound of `decision-rule.md` or of its revisions, and the rule commit stays `98f2590d`." is split, because the
texts say its first part and not its last clause, which is this bundle's own statement. `docs/public-api.md`'s section
of 2026-12-14 moves ahead of the section of 2026-11-19, into the file's newest-first order. Nothing here is a run of
the rule; every clause is unmet, and none of it is accepted.

### SJL-15.5's commit 3b: its cut-over record (noted 2026-12-15)

Filed by SJL-15.5's records commit over its commit 3b, on the work package's branch `sjl-15-5`. Commit 3b is the second
of the consecutive commits that the session's reading (s) of 2026-12-06 lets commit 3 be made as, "one row family each",
and the last of the order the owner's answer 87a of 2026-12-11 gives ("commit 2 with merge and R1, 3a, R2, 3b"). This
note is its cut-over record.

**What 3b takes.** The rows the note above on commit 3a leaves to it: row RS1's `GetVariable` half, the rest of row RS2
(its `With` entries) and row RS3. Every identifier reference's answer from the semantic model (`Resolve`: its kind, its
fallback's kind and its dynamic scopes) is kept by the reference's offset, read once per compile by commit 3a's walk of
the library's typed tree, and chooses the reference's lowering; the storage stays the lowering's. A static answer reads
the binding the compiler's scope walk finds, as before. An answer with a `With` entry takes the with lookup; a direct
eval whose callee's answer has a `With` entry calls an eval that the with object supplies with that object as `this`,
and eval code's `arguments` then consults the with objects inside the function that owns `arguments` before that
function's `arguments`. A global answer takes the run-time global lookup, except a name the compiler holds the binding
of: a host's argument name (a CommonJS module's `require`, `module` and `exports`) and a Script's Annex B alias that the
model lists, which keeps its global property binding (answer 83a's model read). `undefined` is folded only for a global
answer without such a binding, and in eval code as before. The eval shadow takes the model's answer for every name but
`arguments`. The compiler reads the model as answer 74a orders ("Read Resolve via compiler walk"), inside
`Broiler.JS/Broiler.JavaScript.Compiler/` only: the answers are kept by `MapResolutions` and found by `NameReferenceOf`
(`Syntax/FastCompiler.Resolutions.cs`), the Script's alias names are read by `IsScriptAnnexBAliasName`
(`Syntax/FastCompiler.ModelFacts.cs`), the lowering is chosen by `TryGetStorageByKind` and `GlobalAnswerHasStorage`
(`Expressions/FastCompiler.VisitIdentifier.cs`), and the with objects for eval code's `arguments` are kept by
`DirectEvalSupport.InheritedArgumentsPlan` and read by `DirectEvalSupport.ResolveInheritedArguments`. No member is added
to the model, and the library commit stays `159fd811`. `docs/public-api.md` gains, in this commit, a row for the public
members 3b adds to the compiler's `DirectEvalSupport`.

**How it was made.** Its design of 2026-12-11 was reconciled with the code after commit 3a by an amendment of 2026-12-15
and four corrections of it, and the candidate that was committed was remade once, by a text of the same day, after its
first development check: a direct eval's operands are kept in their order where a generator's or an async function's
rewrite would move them past the store of the with objects, and the function that owns `arguments` makes its binding
wherever such a store is compiled.

**Its admitted moves.** At its step d, 4 of the redo's own snippets moved against commit 3a and the reference. 3 moved
toward the specification's answer, as 3b's reviewed design predicted: 3b-02 (`false:undefined` to `true:fn`), 3b-08
(`undefined` to `number`) and 3b-14 (`object` to `number`). 1 moved away from it: 3b-17, a Script block function that
the parser bridge gives a global alias and the model does not, then a global-level direct eval, prints `function:2` at
the reference, at commit 3a and in the specification's answer, and ends at 3b in the TypeError "undefined is not a
function" (exit 1), the outcome of the design's own route. The owner's answer 126a of 2026-12-15 chose: "Model only,
admit (Recommended)" - Keep the design. Step d then stops on 8 lines (3b-02, 3b-08, 3b-14, 3b-17), and 3b-17's TypeError
is admitted as a second known wrong answer (an exception exit). No gated test reaches the shape. The owner's answer 129a
of 2026-12-15 chose: "Admit four, retake (Recommended)" - Write a dated admission text and add all four rows to the
admit list (new list hash, reviewed self-test). Then retake all seven steps in a new commit folder (~2.9 h); the e steps
are seen for the first time there. 3b-17 becomes the second admitted known wrong answer. The dated text under answer
129a admitted the 4 at exactly their observed outputs; 3b's seven gated steps were then taken again, each was clean, its
e steps equal to commit 3a's and the reference's, and commit 3b was made. 3b-17's answer, like the 6 away answers under
answer 125a, remains for a later commit or for engine work, as answer 77a directs.

**What 3b leaves.** The engine's global variable mirror, which can hold an alias's earlier value after a global-level
direct eval (its origin open, answer 127a); the global answers of a block function that the parser bridge gives a global
alias and the model does not (3b-17 above); row RS1's `TryResolveBinding` half, for a later commit of the series; and,
as the note above on commit 3a says, row AB1's other aliases, FF3's materialisation of `arguments` and NE1.

**A gap read again.** The session's reading (t) of 2026-12-06 carried "the parameterBindings gap ("arguments" left out
of FDI's parameterBindings)" to the work package's records. Read at commit 3b: the compiler's list of a function's
parameter bindings for its direct evals (`CollectDirectEvalParameterBindings`,
`Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateFunction.cs`, lines 965 to 994) holds
`arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that name,
never for the function's own `arguments` object. Since commit 2 no compiler check reads `arguments` from that list: at
run time it is read only for the name `eval` (`TryGetNestedDirectEvalText`,
`Broiler.JS/Broiler.JavaScript.Compiler/DirectEvalSupport.cs`, lines 589 to 592). The shape the gap concerned, a direct
eval in a sloppy function's parameter initialiser that declares `var arguments`, is refused by the library as a
SyntaxError against the caller's records (answers 114a and 115a). Commit 3b changes no capture of parameter bindings.
The gap is recorded here; the list goes with the later commit that takes `Execute`'s signature, the eval commit, since
no commit of the series changed `Execute`'s parameters.

**The texts behind it.** The redo's design of commit 3b (2026-12-11), its amendment of 2026-12-15 with corrections 1 to
4 and the dated correction of 2026-12-15 to its draft of Q-155-86, the diagnosis of snippet 3b-17, the remake text and
the development expected file (all of 2026-12-15), and the dated text under answer 129a, which quotes answers 126a and
129a whole, name no filing in this bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as
the notes above say of the texts of commits 1 to 3a. The admission texts under answers 125a and 129a go with the redo's
admission files to a later records commit.

**Corrected in place by this commit** (the records commit after commit 3a is not changed). In the note above on commit
3a: the parenthesis "(under answers 117a, 121a to 124a, with its development expected file)" reads "(under the session's
ruling of 2026-12-14 and answers 117a to 124a, with its development expected file, and the session's SI-2 mapping and
paper corrections)", and "the dated text of 2026-12-14 under answer 125a" reads "the dated text of 2026-12-14 under
answer 125a, with its correction", because the texts behind 3a include texts of the session's and a correction of 125a's
text; "admitted all 29 at their observed outputs, which is the first admission of known wrong answers" reads "admitted
all 29 at their observed outputs; its admission of the 6 away is the first admission of known wrong answers", because
only the 6 away are known wrong answers; and one sentence is added at the end of its paragraph "What 3a takes", naming
the row that commit gave `docs/public-api.md`, which the note did not name. Nothing here is a run of the rule; every
clause is unmet, and none of it is accepted.

### SJL-15.5's commit 3c: its cut-over record (noted 2026-12-17)

Filed by SJL-15.5's records commit over its commit 3g, on the work package's branch `sjl-15-5`, with the notes below on
commits 3d to 3g and on the close of the series. Commit 3c is the third of the consecutive commits that the session's
reading (s) of 2026-12-06 lets commit 3 be made as, "one row family each", and the first of the five that the owner's
answer 131a of 2026-12-15 orders after commit 3b: "Five families (Recommended)" - 3c function facts (strict mode,
separate parameter environment, async/generator kind); 3d declarations and scopes; 3e the arguments object, the
compiler's own direct-eval scans and the remaining Annex B aliases, with 3a's open leftovers; 3f NamedEvaluation names;
3g binding resolution for the two measurement tools, plus free names. Any unlisted answer change stops to you. 3a and 3b
each stopped once; 3e carries that risk most. The timing step has no leniency from 3c on, so at least one timing stop is
likely. This note is commit 3c's cut-over record.

**What 3c takes.** Rows FF1, FF4 and FF6 (row FF2 has nothing left to move). Strictness: a function's and the program's
`FunctionFacts.IsStrict` replaces the compiler's directive test, which is deleted with its literal test; the program
keeps its module and forced-strict terms, so the parse goal still decides nothing, and a parenthesised "use strict" is
no longer read as a directive. A function written in a class's computed key, a static field's initialiser or an instance
field's initialiser of a class without a constructor is strict, as class code is. The separate variable environment:
where the model's `FunctionFacts.HasSeparateVariableEnvironment` says a function's variable environment is separate, a
body var or top-level function declaration named like a parameter gets a binding of its own, starting from the
parameter's value or the function object; the names are the model's declarations of the body that are parameter names,
copied once per compile by `MapFunctionFacts` and handed over by `SeparateVariablesOf`
(`Syntax/FastCompiler.ModelFacts.cs`), as the owner's answer 134a chose: "Model's declarations at 3c (Recommended)".
Kinds: the model's `IsAsync` and `IsGenerator` replace the tree's flags where the compiler holds the function's facts,
with the same values. No member is added to the model, and the library commit stays `159fd811`.

**Its moves.** At its step d, probe V010 (`2,2` to `2,1`) and vector `ff4/0002` moved toward the specification's answer,
as its reviewed design and answer 134a listed them; two rows of its allow file named them, and the other steps were
equal to commit 3b's. The changes no step input observes are named in its message, as the owner's answer 135a directs
("Own diag run (Recommended)"): one separate run of the design's 30 draft snippets gave the specification's answer on
every row that decides or is expected, and on its diagnostic rows the answers the design predicted. Its step c failed
its timing test once at its first taking (9.4 times, 2956 ms against 315 ms) and passed on the same binary's rerun
(11.253 s); the owner's answer 136a chose "Host timing, continue (Recommended)" for commit 3c only, and its later steps
and the commit followed.

**What 3c leaves.** An arrow without parameter expressions whose body declares a var of a parameter's name keeps a body
binding of its own (corrected at commit 3e, below); the strictness of a class key's or field's own expression, outside
any function, which keeps the surrounding mode; strict eval code's own environment, which keeps the compiler's test; a
generator's body bindings, made after its first resumption, so a separate binding is seeded then and not at the call;
the compiler's numeric-local parameter walk, for the later compiler cleanup; FF6's other sites, which commit 3d takes;
and FF6's arrow and class-kind reads and the Annex B arrow sites, which commit 3e takes or places (below).

**The texts behind it.** The redo's design of commit 3c (2026-12-15), its two-row allow file, the draft and the filled
question on its step-c stop, the dated owner-route text under answer 136a and its step-c owner record name no filing in
this bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as the notes above say of the
texts of commits 1 to 3b.

### SJL-15.5's commit 3d: its cut-over record (noted 2026-12-17)

Commit 3d is the second of 131a's five. This note is its cut-over record.

**What 3d takes.** Rows DE1, DE2 and SC1. One pass over the model's scopes (`Scope.Declarations`), made once per
compile, gives each program, function body, static block, block and switch its declared names in source order, each once
(`DeclarationsOf`, `Syntax/FastCompiler.ModelFacts.cs`); every hoisting-list read of the lowering reads these lists, and
the separate bindings of commit 3c come from the same pass. The for-loop pass keeps its output tree as it was and
records, for each per-iteration block it builds, the loop's names and the body it replaced, so that the lowering
composes that block's names from the model too. A function's generator and async kinds reach its scope
(`FastFunctionScope.IsGeneratorFunction` and `FastFunctionScope.IsAsyncFunction`, passed to the scope's constructor),
its statements and the numeric loop planner from the model's facts. An unused parameter-name helper is deleted.
`docs/public-api.md` gains, in this commit, a row for `FastFunctionScope`'s two new properties and its constructor's two
new parameters.

**Its moves: none.** Every step was equal to commit 3c's, row for row, and its step c passed its timing test at its
first taking. The design's 31 draft snippets were run once on commit 3c's build and once on commit 3d's candidate and
were equal row by row, as the owner's answer 138a chose ("Diag runs on both (Recommended)"). One of them, 3d-06, the
order a Script creates its global var and function bindings in, prints `td06a,td06b,td06c` at commits 3c and 3d, which
is the specification's answer (GlobalDeclarationInstantiation makes the functions' bindings before the vars'); 3d moves
nothing on it. `td06b,td06a,td06c`, which this note first called the specification's answer, is V8's (corrected in
place by the records commit after commit 5, answer 182a).

**What 3d leaves.** The arrow's body binding of commit 3c, which 3d keeps as the owner's answer 137a chose ("Keep;
correct at 3e (Recommended)"); the compiler's own lexical-name collectors, the for-loop pass's lists and the scope
pushes that differ harmlessly from the model's scopes, for the lowering commits 4 to 9; the tests of eval code's own
scope, for commit 10 (below); and the parser bridge's lists, which the bridge still builds and the for-loop pass still
copies into its output tree, with the blocks the pass rebuilds without their lists, until the bridge goes at commit 10,
as the owner's answer 139a chose ("Keep to commit 10 (Recommended)").

**The texts behind it.** The redo's design of commit 3d (2026-12-16) names no filing in this bundle; it stays on the
backup branch.

### SJL-15.5's commit 3e: its cut-over record (noted 2026-12-17)

Commit 3e is the third of 131a's five. This note is its cut-over record.

**What 3e takes.** Rows FF3, FF5's rest and AB1's rest, with commit 3a's open leftovers. The arguments object: a
function makes its binding at entry where the model's `ArgumentsNeeded` says the object is needed and a direct eval or
with can reach it, maps it where `ArgumentsMapped` says it is mapped, and keeps its parameters out of raw locals and
itself out of tier-up only where the object is mapped or needed, or a var named `arguments` shares it; a Script has no
arguments object, and a module wrapper given argument names keeps its own. The compiler's own scans for a direct eval
are deleted: a function whose code holds a direct eval or a with keeps its locals out of raw locals by the model's
`DirectEvalOrWithWithin`. The Annex B var bindings a block function's evaluation sets are the model's aliases
(`AnnexBAlias`), per function and for the Script, and an if clause is a function declaration where the model's
declaration says so. A body var or function named like a parameter of an arrow without parameter expressions is that
parameter's binding, as the owner's answer 140a chose ("Correct all at 3e (Recommended)"), which corrects commit 3c's
arrow binding. `FastFunctionScope.MentionsArguments`, which the deleted scan set, is removed, and `docs/public-api.md`
gains, in this commit, a row for it. The performance tests' phase 3 architecture test, outside the compiler's folder,
names the fact the storage gate reads, as the owner's answer 143a chose ("Update it in 3e (Recommended)"); it passed (5
of 5) on commit 3e's candidate.

**Its admitted moves.** At its step d, seven snippets of its inputs and one B-1 probe moved, each toward the
specification's answer, as the owner's answers 140a and 141a (the latter "List all (Recommended)") listed them: a block
function named like an arrow's parameter (`s12-function-kinds`, 3a-38), a Script's `arguments` (3a-10, 3a-21), a block
function named `arguments` in a function with parameter expressions (3a-41), a direct eval in a class heritage
(`s12-offset-key`), a global eval's function withheld by a later `let` (3b-17, which returns to the reference's answer,
so the known wrong answer commit 3b admitted is gone), and a destructured arrow's body var (probe
`ff2-arrow-destructured`). A dated text of 2026-12-16 under answers 140a and 141a admitted the six that differ from the
reference's answer, with a new development expected file and a new reference list for the B-1 probes, and seven rows of
the allow file named the seven snippets. Its step c failed its timing test once at its first taking (9.2 times, 5068 ms
against 554 ms) and passed on the same binary's rerun (17.51 s); the owner's answer 147a chose "Host timing, continue
(Recommended)" for commit 3e only, and the test tool's owner route was made per commit before its step d.

**How it was made.** Its design's 29 draft snippets were run on commit 3d's build and on commit 3e's candidate, as the
owner's answer 144a chose ("Diag runs on both (Recommended)"). The runs differed from the design on four rows, and a
dated addendum of 2026-12-16 restated them, as the owner's answers 145a ("Dated addendum (Recommended)") and 146a ("List
it, 3g (Recommended)") chose: 3e-08's second field is `object`, the edition's answer; 3e-09, a direct eval in a
parameter initialiser against the body's var, prints `1,2|number,3` at commits 3d and 3e where the specification's
answer is `1,2|undefined,3`, a known answer that differs from the specification's, on no gated input; 3e-22 has no move;
and one further change, from one answer away from the specification to another, is listed: an arrow nested in a
function, whose own body declares `var arguments` with no block function of that name, still shares the enclosing
function's object where the specification gives the arrow a binding of its own, and since 3e that object is unmapped
there, so the arrow's writes and reads no longer reach the function's parameter (two forms: 9 to 1, and 2 to 1, where
the specification's answer is a TypeError), on no gated input.

**What 3e leaves.** The copy-out's own blocking test and target search for names other than `arguments`, for the
lowering of statements (the lowering commits 4 to 9); the eval code's own Annex B path and the eval-argument write
scan's arrow tests, with the eval-code group at commit 10; and the items the owner's answer 142a ("Place at 3g
(Recommended)") sent to commit 3g's design, placed after 3g by answer 159a (below).

**The texts behind it.** The redo's design of commit 3e (2026-12-16), its dated addendum of 2026-12-16 and that
addendum's correction, the dated admission text under answers 140a and 141a, the development expected file and its
draft, the reference list of the B-1 probes, the seven-row allow file, the draft and the filled question on its step-c
stop, the dated owner-route text under answer 147a and its step-c owner record name no filing in this bundle. They stay
on the backup branch. The admission text under answers 140a and 141a goes, with those under answers 125a and 129a, with
the redo's admission files to a later records commit.

### SJL-15.5's commit 3f: its cut-over record (noted 2026-12-17)

Commit 3f is the fourth of 131a's five. This note is its cut-over record.

**What 3f takes.** Row NE1's commit-3 cell. The lowering reads the model's named-evaluation answers
(`NamedEvaluationName` and `NamedEvaluationKey`, copied once per compile; `IsNamedEvaluation`,
`Syntax/FastCompiler.ModelFacts.cs`) in place of its own test for where a name is passed: a var, let or const declarator
passes the model's name to an anonymous function or arrow explicitly, an assignment or logical assignment to a name
passes it to an anonymous function, arrow or class explicitly, and object-literal values and class fields are named
where the model says a name is passed. The class name an anonymous class takes before its static elements comes from the
model at a declarator, as before, and the declarator adds no second naming call for it; the re-plan's class-creation
site is read as met through its inputs, as the owner's answer 149a chose.

**Its admitted moves and listed changes.** At its step d, probes V039 (`""` to `"f"`), V041 (`""` to `"a"`) and V042
(`""` to `"x"`) moved toward the specification's answer, as rows of the admit list already named them, and three rows of
its allow file named them; the other steps were equal to commit 3e's, and its step c passed its timing test at its first
taking. The owner's answer 148a chose: "List all (Recommended)" - 3f names at every site design-3f 3.9 lists (L1-L7
toward the specification, A1 away); the commit message and the records commit list each change; the gated steps move
only V039, V041, V042. Toward the specification, each on no gated input but the three probes (four vectors hold the
Script-level direct-eval form and keep their answer): a top-level var declarator of an anonymous function, arrow, async
function or generator in indirect-eval code, and a logical assignment to such a var; the same declarators and logical
assignments in a direct eval's code inside a function, for a var new to the function, and at a Script's top level, for a
var new to the Script, where the Script declares a binding of its own; a function's plain local var, parameter or
function declaration's binding, or a class static block's plain var; a var inside with stored to the object, and a
logical assignment to a with object's or the global object's property; a const for-loop head's binding, a function,
arrow or class assigned or logically assigned to it in the head's test or update, and a class so assigned in a let
head's update, which took a temporary's name or none; an eval shadow's write, and a write to `arguments` through its
holder's binding, where the forwarded store does not name; and a logical assignment, or such a write, to a read-only
binding (a function expression's own name, a const, a class's inner name or an import), which named nothing before. Away
from it, at a logical assignment and at an eval shadow's or an `arguments` write by plain assignment, not at a
declarator: an anonymous class whose own name property, set by a static element or a static block, has the string empty
or "native" (a Symbol with no, an empty or a "native" description, or an object converting to one of them, included) now
takes the assigned name where the store does not itself name it, a read-only binding included, and an object held there
is converted to a string at least once more, which can run user code, so a conversion that throws now throws, and a
cyclic one recurses without end. These are restated, with every effect a code reading found (a source name `native`,
which the runtime's placeholder test still reads as no name, among them), by the dated addendum of 2026-12-17 and its
revisions under the owner's answers 151a ("Trace, then addendum (Recommended)"), 152a ("Functions only at declarators
(Recommended)"), 153a ("List both under A1 (Recommended)"), 154a ("List them, no code (Recommended)") and 155a ("List
reach-0, no stop (Recommended)"); its last revision is the addendum of record. The design's 17 draft snippets were run
on commit 3e's build and on commit 3f's candidate, as the owner's answer 150a chose ("Diag runs on both (Recommended)").

**What 3f leaves.** With the commit that lowers functions and classes on the shared tree (commit 6), as the owner's
answer 149a chose ("With NE1's commit 6 (Recommended)"): a destructuring default's own naming rule (a default to a
parenthesised identifier is still named, where the specification names nothing; on no gated input); the class name
before static elements at the other sites (the negative class population's default-export row, which fails at the
reference and at commits 3e to 3g alike); and literal-key name strings (whether any answer differs is open; unchanged at
3f). Commit 6f took the first two and the default export, and the third is no defect (answers 185a and 186a; see the note on
commits 6a to 6f). Apart from answer 149a's list, the module default export's naming test is recorded open. Open also: a name that a
binding store gives outside named evaluation (a catch binding, a for-of binding, a pending value from an array), outside
the compiler's folder; the eval shadow's parenthesised logical target, which adds no clear; the runtime's placeholder
test, outside the compiler's folder, which reads a class's own name and converts it, the cause of the change away; the
right side of a logical assignment to a name, compiled once for the with branch and once for the dynamic branch; one
over-wide comment line in the assignment visitor; and seven of 3f's comments that cite row NE1 without an answer number.

**The texts behind it.** The redo's design of commit 3f (2026-12-16), its dated addendum of 2026-12-17 and that
addendum's five revisions, the remake text and the restated predictions of its draft snippets, and the three-row allow
file name no filing in this bundle. They stay on the backup branch.

### SJL-15.5's commit 3g: its cut-over record (noted 2026-12-17)

Commit 3g is the last of 131a's five and of the commit-3 series. This note is its cut-over record.

**What 3g takes.** Row RS1's `TryResolveBinding` half and row FC1's commit-3 cell, in the two off-by-default instruments
that classify function sites for deferral (`RecordDeferrability`) and predict a deferred body's captures
(`PredictCaptures`), both in `Declarations/FastCompiler.CreateFunction.cs`. A function's free names, the kind of each
name's binding, whether its body may reach bindings by a name its text does not hold, and whether a named function
expression's own name is used are the model's (`FreeNames`, `DirectEvalOrWithWithin`, `FunctionNameReferenced`), copied
once per compile with the other per-function facts; a free name's binding is looked up only where the model's kind says
this compile holds one (`TryResolveFreeName`, `GlobalNameHasStorage`), and the binding itself stays the lowering's,
found by name. The compiler's own free-name scan stays, with no caller on the compile path. The name lookup keeps one
answer per identifier offset in a dictionary, and the Script's Annex B alias names also in a set (`MapNameReferences`,
`NameReferenceOf`, `IsScriptAnnexBAliasName`), the performance revision carried since commit 3b.

**Its moves: no program's answer.** Every step was equal to commit 3f's, row for row; its step c passed its timing test
at its first taking; one launch of the e step's Annex B population was ended by a container restart, with no answer, and
was taken once in full afterwards. The instruments' counts change where the model and the old scan differ, as the
owner's answer 157a chose: "List them, no stop (Recommended)" - the changed deferral and capture-check counts are
instrument counts, not answers; named in the message and R4; the two unsafe ones (arrow this no longer a capture; a
closure in a const/using loop head test or update missed) recorded as residuals for commit 10; any program-answer or
gated move still stops; the RS1 field-5 reading (the model kind decides which names hold a binding; the binding stays
the lowering by-name lookup) taken. Named here: a named function expression's own name used only in nested code,
defaults and computed keys in a var pattern, a name read before a let of the same function, class names and class member
keys, `this`, a parameter default naming a later parameter or `arguments`, block functions with no Annex B var binding,
lexical declarations in a switch case, an optional call of eval, the order of the free names, and a const or using loop
head's closure in its test or update; and a global name without storage that the lowering registers anyway, which would
move from bound to unbound, a form no input is known to hold. Two of these move a count away from its safe side: an
arrow's use of `this` is no longer charged as a capture, and a closure in the test or update of a const or using loop
head is looked up by its source name, which the loop's rewrite has renamed.

**The deferral instruments' tests.** The instruments are off by default, and step c is the only gated step that runs the
deferral-population tests (steps b and c both run the capture-layout and free-name-scan tests). As the owner's answer
158a chose ("Grant one test run (Recommended)"), one filtered run of the deferral-population, capture-layout and
free-name-scan tests on commit 3g's candidate, before any gated step, passed 52 of 52 (18, 11 and 23), each equal to
commit 3f's step c; commit 3g's step c then gave its 7552 rows, equal to commit 3f's.

**What 3g leaves.** For commit 10, with the free-name scan's facade over the model: the scan itself, whose comment's
`debugger` claim is not what its walker does; its comments in the deferred body, the deferrable-functions and the
capture-layout sources, true while the scan exists; and the two count changes away from the safe side above, the loop
head's with the for-loop pass. For commits 4 to 9: the instruments' cell lookup by name, which reports the lowering's
binding where it differs from the model's declaration. Recorded: the counting test's blindness to a tiering change; two
comments above the name lookup that still say the answers are sorted by offset beside the line that says they are no
longer sorted; and the capture prediction's remark "exactly the set", which the loop head's form does not meet.

**The texts behind it.** The redo's design of commit 3g (2026-12-17) names no filing in this bundle; it stays on the
backup branch.

### SJL-15.5's commit-3 series, 3a to 3g: its close (noted 2026-12-17)

The commit-3 series that the session's reading (s) of 2026-12-06 allowed is complete with commit 3g: 3a and 3b in the
order of the owner's answer 87a, 3c to 3g in the order of answer 131a, each gated by its own seven steps and compared
with the commit before it. Its later stages are planned with the owner, as answer 133a chose: "Re-plan after 3g
(Recommended)" - After 3g and its records commit, a paper stage drafts the stage map from the correspondence table, the
Broiler.VM milestone's SJL-15.5/15.6 sections and what 3c-3g leave, then asks you to approve the map and the two
test-tool changes commit 4 needs (extending the commit order, and letting commit 4 sit on the records commit after 3g).

**The parse goal.** No commit of the series read the parse goal, as the owner's answer 156a records ("After 3x, recorded
(Recommended)"). Answer 114a's form for a module body parsed under the eval goal goes to the first later commit that
changes the parse goal, and its run-time part stays the owner's (answer 83a). The eval-code group goes to commit 10: the
eight tests of eval code's own scope, the eval form of snippet 3a-50, the eval-flag site of the Annex B arrow copy, and
the eval-argument write scan's arrow tests.

**Where the open items go.** As the owner's answer 159a chose ("Named later home (Recommended)"), each is recorded open
with its reach and a later code home: the arrow whose own body declares `var arguments` and shares the enclosing
function's object, with the family of commit 3e's listed change (on no gated input), with the lowering commits 4 to 9;
3a's chain at a `With` entry and at a holder whose parameters hold a direct eval, the run-time declaration of
`arguments` under a with, and the holder-chain check's coverage limit (each on no gated input), with commit 10 (the first of these was fixed by commit 6e, answer 184a). The
known answer that differs from the specification's, 3e-09, on no gated input, is recorded above (3d-06, first counted
with it, gives the specification's answer: corrected in place after commit 5), and the
class-kind parameters of the class-creation path (a constructor's `createClass` and `forceStrictMode`), which no commit
of the series took, are recorded open (commit 6b deleted `forceStrictMode`); these, and every item the notes above record as open without a home, are placed
by the re-plan of the later stages. The unused private-name helper goes to the later compiler cleanup, and the two "No
label found" jump fallbacks go to commit 5, as the owner's answer 132a chose ("Table governs (Recommended)"); no commit
of the series changed `Execute`'s parameters, so its three binding lists are re-placed with the commit that is to take
`Execute`'s signature, the eval commit (commit 8).

**The e step's populations.** Every design of commits 3c to 3g read the e step's three negative populations (eval code,
Annex B, class elements) and predicted them, and every commit's steps gave the predicted rows; at commit 3g they gave
694, 2102 and 5924 rows, each equal to commit 3f's and the reference's. The prediction premise the session's reading
(viii) carried for them is discharged at the series' close.

**The lost texts.** The revised texts of commit 3b's design, and a session point and two residual texts of that design,
lost with the records of 2026-12-10/11, were not applied (answer 88a); they are closed as lost.

**The public surface.** Commits 3c, 3f and 3g add, change or remove no public member; commits 3d and 3e change
`FastFunctionScope`'s, recorded in `docs/public-api.md` in this commit.

**Corrected in place by this commit** (the records commit after commit 3b is not changed). In the note above on commit
3b: "holds `arguments` only when a non-arrow function's body hoists or lexically declares that name" reads "holds
`arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that name",
because the list adds every parameter name, so a parameter named `arguments` is in the list, arrows included; "its
amendment of 2026-12-15 with corrections 1 to 4, the diagnosis" reads "its amendment of 2026-12-15 with corrections 1 to
4 and the dated correction of 2026-12-15 to its draft of Q-155-86, the diagnosis", because that dated correction, which
replaces the earlier drafts of that question, is one of 3b's texts; and "the list goes with the later commit of the
series that changes `Execute`'s parameters" reads "the list goes with the later commit that takes `Execute`'s signature,
the eval commit, since no commit of the series changed `Execute`'s parameters". Nothing here is a run of the rule; every
clause is unmet, and none of it is accepted.

### SJL-15.5's commits 4a to 4d: their cut-over record (noted 2026-12-21)

Commit 4, the expressions family, was made as four commits, as the owner's answer 165a chose ("Split into 4a-4d
(Recommended)"): 4a pairing, names, literals and templates; 4b operators and assignment; 4c members, calls, `new`,
optional chains and tagged templates; 4d array and object literals. This note is their cut-over record and the records
commit after 4d that the answer names.

**How they were made, which is not as planned.** The four were made in a later session on a Windows machine, from
`main`, and each went into `main` by a pull request of its own: 4a `4b14de5b` by Broiler-Platform/Broiler.JS#1160
(`0c9cb378`, 2026-12-18); 4b `2378a1b9` by Broiler-Platform/Broiler.JS#1162 (`1828cacd`, 2026-12-20), with the
correction of a literal substituted in a template (`afd8114b`, Broiler-Platform/Broiler.JS#1161); 4c `fc42180d` by
Broiler-Platform/Broiler.JS#1188 (`af55783a`, 2026-12-21); and 4d `e984d1b0` by Broiler-Platform/Broiler.JS#1189, open
when this note was written. None was gated by the seven steps (a, b, c, d and the e step's three negative populations):
their scripts are tied to the container the redo ran in. Answer 167a's diagnostic run was not taken in its designed form
either; the checks below stand in for it, and the snippets, the B-1 probes and the 58 forms were not run. `main` moved
under the series, as the changelog records: the template correction above, which changes answers, and the fixes of
Broiler-Platform/Broiler.JS#1163 to #1187, most of which change answers, between commits 4a and 4c. The rule's base
commit, which the commit plan asked the owner to decide before commit 4a, is still undecided, and the series' shape now
also differs from the rule's in those merges.

**The checks of each commit.** Each was compared with `main` as it stood before it. (1) The lowered tree of every file
of test262's checkout and of the parse conformance inputs, 55,844 files, each compiled as sloppy, strict and module
code, 167,532 compiles: every printed tree identical to `main`'s, with the join's diagnosis switch set to `check`, so
that a dropped join throws, and at 4b to 4d also with it set to `off`. No join was dropped at any of the four commits,
which measures what residual R-4-4 left open. (2) A copy with deliberate mistakes, built at 4b, 4c and 4d, which the
comparison found: at 4b one mistake in each of ten moved kinds, all ten found; at 4c a wrong access text and a dropped
optional flag on a call, at 4d an entry's name held the wrong way. (3) A part of test262 run as tests on both builds:
1,869 tests at 4a, 4,734 at 4b, 6,701 at 4c and 3,516 at 4d, the families each moves, with no verdict changed. (4) The
Integration, BuiltIns, Parser, Compiler and Architecture test projects, which passed. At 4c the Compiler project's
timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` failed on time in the full run and passed twice
alone, the case of the owner's answer 170a ("Add 4a-4d now (Recommended)"). (5) A compile-cost measurement over 178
files and the timing test's scaling: at 4a about 5 to 7% more time and 5% more allocation, the join's cost, which ends
when commit 10 removes the bridge; at 4b, 4c and 4d no time change beyond the variation between runs and less than 0.5%
more allocation, with the scaling unchanged.

**What they take.** Row SC1's and row RS1's expressions share, as the owner's answer 164a and the design of commit 4
(2026-12-17) place it. The join pairs each bridged expression with the library node it was built from, in one walk over
both trees; each bridged visitor of a moved kind asks the join first and keeps its own body for the `for` heads, the
for-loop pass's own nodes and a compile whose join is dropped. 4a: identifiers, `this`, literals, untagged templates and
`new.target`. 4b: unary and update expressions, the binary and logical operators, `#x in`, the conditional, the comma
operator, `await`, `yield` and assignment. 4c: member accesses, calls, `new`, optional chains, tagged templates, `super`
as an object, and the member targets of assignment, update and `delete`, which 4b left on the bridged tree. 4d: array
and object literals.

**Where they depart from the design.** The design held library-form copies of the long bodies; the commits instead give
each body one form that takes its facts from either tree (a name, an assignment's or an update's target, a member, a
call's arguments, an object literal's entry), so no body is written twice. 4a pairs the trees in one walk, not by
zipping two lists built apart. 4c moves the member targets of assignment, update and `delete` with the members, as 4b's
message said it would, and so touches the assignment, update and `delete` visitors and the member helpers, outside the
design's list of 4c's files. 4c's shared lowering reads the `this` binding where the bridged call lowering reads it,
before it tells a callee apart, because that read can capture the binding. 4d holds an entry's name over the source's
text where the name is one of the seven contextual keywords the old scanner marked (`get`, `set`, `of`, `constructor`,
`from`, `as`, `accessor`) and is written without an escape, and as a string of its own otherwise, as the bridged tree
holds it; the first comparison of 4d found five trees in two files that differed until it did. The design's dead lookup
of a computed key by name is not ported.

**What stays on the bridged tree, and where it goes.** A direct eval's call goes with eval (commit 8), and a
`super(...)` call with classes (commit 6). Read from a child's bridged node through the join (residual R-4-2): the
numeric tier's guarded and speculative trees (commit 9); a function or class an assignment names, an object literal's
method and accessor functions, the names NamedEvaluation gives, the test for `super` in a method, and a shorthand
entry's value, which is its name (commit 6); a destructuring pattern, a member inside one, and `CreateAssignment`'s
declaration callers (commit 5). The bridged visitors stay whole as the fallback (R-4-1), the library's nodes stay
reachable through the join (R-4-3), every expression in a `for` head stays bridged (R-4-5, rule H; commit 5 if it ports
the for-loop pass, else commit 10), and one stack guard serves both paths (R-4-6), each until commit 10. The access text
a nullish read's message quotes is taken from the library's spans as the bridged tokens gave it, its declines kept
(R-4-7). The answer to `eval("var undefined = 5; undefined")` in a function stays untraced (R-4-8, commit 8).

**The template raw text, kept.** A tagged template's raw text is the source over each piece, trimmed as before, and not
the library's raw value: a piece that begins with `}` loses every leading `}`, so `` String.raw`}a` `` gives `"a"` where
the specification gives `"}a"` (R-4-9). As the owner's answer 168a chose ("Keep and record (Recommended)"), it is a
known difference, recorded here; a later design may propose its fix, asked then. *(Noted 2026-12-27: asked and answered,
"Fix the String.raw defect as recommended". The compiler now takes one delimiter from each end.)* A tagged template's strings object
stays keyed by its first piece's offset.

**Where the open items go.** As the owner's answer 166a chose ("Place as drafted (Recommended)"): to commit 5, the
for-loop pass's lists and scope pushes, the copy-out's blocking test and 3d-06 (each placed again during commit 5:
see the note on commits 5a to 5e); to commit 6, the class and function-name
pushes, the arrow whose own body declares `var arguments` and its family (R-3e-9), and the class-kind parameters (see
the note on commits 6a to 6f); to
commit 8, the eval shadow's parenthesised logical target that adds no clear, and 3e-09; to commit 9, the instruments'
cell lookup by name, the counting test's blindness to a tiering change, the capture prediction's remark "exactly the
set", and the right side of a logical assignment compiled twice; to the comment-only cleanup of answer 120a, the two
comments that say the name answers are sorted by offset, the over-wide comment line in the assignment visitor and the
comments that cite row NE1 without an answer number. The two items of commit 3f outside the compiler's folder stay the
owner's (answer 83a). Each later commit's design decides its fix, and a fix that moves an answer is asked then. Commits
5 to 11 may each stand over one docs-only commit, as the owner's answer 169a chose ("One hop for 5-11 (Recommended)").

**The parse goal.** No commit of 4a to 4d reads it, so answer 114a's form stays with the first later commit that changes
the parse goal.

**The public surface.** Commits 4a to 4d add, change or remove no public member: every protected override keeps its
signature, and the members they add are private or internal.

**Corrected in place by this commit** (RB-31's wording corrections, as the session's ruling (cv) placed them after
commit 4). In the note on commit 3e: "as the owner's answers 140a and 141a ("List all (Recommended)") listed them" reads
"... (the latter "List all (Recommended)") ...", because the label is 141a's; and "for the lowering of statements
(commits 4 to 9)" reads "(the lowering commits 4 to 9)". In the note on commit 3f: answer 149a's items are named with
their reach, "on no gated input" for the destructuring default's naming rule and "whether any answer differs is open;
unchanged at 3f" for the literal-key name strings, and the module default export's naming test is set apart from 149a's
list. In the note on commit 3g: "step c is the only gated step that runs their tests (step b runs the capture-layout
tests, not the deferral-population tests)" reads "step c is the only gated step that runs the deferral-population tests
(steps b and c both run the capture-layout and free-name-scan tests)". In the close of the commit-3 series: "with the
storage commits 4 to 9" reads "with the lowering commits 4 to 9"; "the eval commit of the correspondence table (commit
8), whose design takes `Execute`'s signature" reads "the commit that is to take `Execute`'s signature, the eval commit
(commit 8)"; and "Every design of the series" reads "Every design of commits 3c to 3g". The records commit after commit
3g's message said `docs/public-api.md` gains rows for the members commit 3d adds; it adds or changes them. Two citations
of commit 4's design, which stays on the backup branch, are corrected here: answer 159a stands at line 1182 of the
session's records, not 1188; and the for-loop pass's line 796 writes an array pattern's element (`elements[i]`), not a
pattern's property list.

**The texts behind it.** The design of commit 4 (2026-12-17) and the owner's answers 164a to 170a stay on the backup
branch; the pull requests above hold each commit's checks.

### SJL-15.5's commits 5a to 5e: their cut-over record (noted 2026-12-22)

Commit 5, the statements and `for`-loop lowering, was made as five commits, as the owner's answer 171a chose ("Split
5a–5d (Recommended)", with 5e for the moves): 5a the simple statements and the jumps; 5b blocks, statement lists,
`switch`, `try` and declarations; 5c the `for` loops the for-loop pass leaves alone; 5d the destructuring engine; 5e the
`switch` that mixes number and string cases. This note is their cut-over record and the records commit after commit 5
that answer 169a names. The designs are Broiler.VM's: commit 5's (`docs/javascript-shared-libraries/milestones/
sjl-15-5-commit-5-design.md`) and 5d's own (`…/sjl-15-5-commit-5d-design.md`), which hold every answer below with its
question.

**How they were made.** In one session in a Linux container, each on a branch of its own stacked on the one before, from
the records commit after 4d (`8a7be3a1`): 5a `d6f1e218` (`claude/sjl-15-5-5a`), 5b `297a3d72` (`claude/sjl-15-5-5b`), 5c
`fdafd287` (`claude/sjl-15-5-5c`), 5d `3374fcb5` (`claude/sjl-15-5-5d`) and 5e `59a0d616` (`claude/sjl-15-5-5e`), with
this commit on `claude/sjl-15-5-records-5`. None had a pull request when this note was written, and `main` did not move
under them. None was gated by the seven steps, for the reason the note on 4a to 4d gives; the checks below are those of
4a to 4d, made again with a harness of the session's own, which is kept in no repository.

**The checks of each commit**, each against the commit before it. (1) The lowered tree of 55,464 files, test262 at the
pin without its fixture files and the parse conformance inputs, each compiled as sloppy, strict and module code: 166,392
compiles, each with a fresh context, the tree printed by a walk of every field (the expression printer fails on a null
argument), with the join's switch at `check`, at `off` and unset. Every tree was identical to the commit before's in
all three settings, and no join was dropped; no input holds either move below. A compile that throws part-way changes the
process-wide counters of the compiles after it in the same process, so each difference was confirmed by compiling its
file alone. The comparison compiles and does not run, so code a program hands to `eval` is not in it. (2) Handmade
inputs, four at 5a and thirteen by 5d, for the forms the corpus lacks. (3) A copy with deliberate mistakes, each alone:
twelve at 5a, thirteen at 5b, nine at 5c and eight at 5d. All were found but two, by the corpus or by a handmade input
made for it; the two that changed no tree, keeping a lexical head in the join (5c) and keeping its patterns (5d), are
no lowering errors and show those boundaries cost nothing. (4) Parts of test262 run as tests on both builds: 1,016 tests
at 5a, 1,627 and test262's 816 eval-code tests at 5b, 2,492 at 5c, 3,001 at 5d and 277 at 5e, with no verdict changed.
(5) The Integration, BuiltIns, Parser, Compiler and Architecture test projects, which passed at every commit with 6,768,
3,769, 664, 1,574 and 30 tests. (6) Compile cost over the 178 largest corpus files under 100 KB that compile (the files
of 4a to 4d's measurement are named nowhere): no time change beyond the variation between runs at 5a to 5d, and
allocation 0.47% above 5a at 5b and 0.13% above 5c at 5d, 0.6% over 4d in all, within the 1 to 3% commit 5's design
predicted. 5e was not measured: it sets one flag, and no corpus tree moved.

**What they take.** Row SC1's and row RS1's statements share, as answer 164a and commit 5's design place it. The join
keeps each statement, the program, its module items, every binding pattern, the keys of object patterns and every
expression of a `for` head but a lexical head's patterns; each statement visitor of a moved kind asks the join first and
keeps its own body for the nodes the for-loop pass makes or rebuilds, a function's body block and a compile whose join
was dropped. Each visitor's body became one method given its parts in either tree. 5a: expression and empty statements,
`if`, `while`, `do`-`while`, `return`, `throw`, `with`, labels, `break`, `continue`, `debugger`. 5b: blocks and the
program's list, read by the bridge's own list rule, an item the pass replaced taken from the pass's record of it;
`switch`; `try`; declarations; a block's and a `switch`'s names read from the model. 5c: `for`, `for`-`in` and
`for`-`of` whose head declares no lexical bindings. 5d: the destructuring engine reads a pattern of either tree, and
declarations, `catch`, those heads and destructuring assignments hand it the library's. 5e: the `switch` fix below. The
two "No label found" fallbacks are internal errors (answer 174a). A statement's line and column come from the library's
span, which counts lines as the bridge's tokens do.

**Where they depart from the designs.** 5a needed no line table. 5b read a decorated class declaration's position from
its bridged node, since the bridge starts it at the token after its last decorator (commit 6 moves it). 5d enters a
pattern's keys through the join, not by commit 4d's key form. The owner placed again during the series: the copy-out's
blocking test with commit 6 (answer 176a, "Move to commit 6 (Recommended)"), the destructuring engine with 5d (177a,
"With 5d (Recommended)"), the program's own collectors, which read exports, with modules at commit 7 (178a, "With
modules, 7 (Recommended)"), and the for-loop pass's port, with its lists, its scope pushes and the rest of rule H, as
the last part of commit 9 (180a, "Last part of commit 9 (Recommended)", revising 172a, "Port at 5, as 5d
(Recommended)"): four analyses read the pass's output, the numeric-local analyses and speculative trees (9), the
captured-name scan (6), the free-name scan (9) and eval's arguments-write scan (8), so the pass goes once they read the
library's tree. 5d was one commit (181a, "One commit (Recommended)").

**The moves, each asked and taken.** (1) Answer 175a ("Take the fix in 5a (Recommended)"): the label visitor read a
label's name from the source text and `break` and `continue` read it cooked, so `a\u0062: { break ab; }` was refused
with "No label found for ab"; both read the cooked name from 5a, and the program compiles. (2) Answer 179a ("Fix in 5e
(Recommended)"): a `switch` with a number case and a string case took the strings' dispatch, its number failed to
convert, and the compile threw `NotSupportedException`, through the script host an unhandled exception; from 5e a number
case closes the strings' dispatch and such a `switch` matches by `===`. No input of the corpus or of test262 holds
either form.

**3d-06, and what was found beside it.** Answer 173a ("Fix as 5e (Recommended)") placed item 3d-06's fix at 5e. Its
snippet gives the specification's answer at commits 3c, 3d, 3g, 4d and 5d, so there was nothing to fix; the note on
commit 3d is corrected in place above (answer 182a, "Record them, fix nothing (Recommended)"). Two differences from
GlobalDeclarationInstantiation were found beside it, as V8 has them too, and are recorded open: a Script's functions are
made in the order of each name's first declaration where the specification orders them by the last, and an Annex B block
function's binding is made after the functions and vars where B.3.2.2 makes it before them. Only the order of the global
object's keys shows either.

**What stays on the bridged tree, and where it goes.** A lexical `for` head's loop, the pass's own nodes and its
patterns (the last part of commit 9, answer 180a). A function's body block, function and class declarations, an `if`
clause's function and its Annex B block, a decorated class's position, a parameter's pattern, and the Annex B copy-out
with its blocking test (commit 6). The program's own collectors and the module items (commit 7). Eval code's own paths
(commit 8). The numeric tier's reads through partners (commit 9). A declarator's initializer and the named evaluation it
decides, and a `for`-`in` or `for`-`of` head's declarator count and kind, are read from the bridged node, compared in
`check` mode (commits 6 and 10). The bridged visitors stay whole as the fallback until commit 10.

**The public surface.** Commits 5a to 5e add, change or remove no public member: every protected override keeps its
signature, and the members they add are private or internal.

**Corrected in place by this commit.** The note on commit 3d said its snippet 3d-06 printed `td06a,td06b,td06c` "where
the specification's answer is `td06b,td06a,td06c`"; the first is the specification's answer and the second V8's. The
close of the commit-3 series counted 3d-06 among the known answers that differ from the specification's, and the note on
4a to 4d placed it at commit 5; both now say so.

**The texts behind it.** Commit 5's design and 5d's design, with the owner's answers 171a to 182a, are in Broiler.VM;
the branches above hold the commits, and their messages each commit's checks.

### SJL-15.5's commits 6a to 6f: their cut-over record (noted 2026-12-22)

Commit 6, functions and classes, was made as six commits, as the owner's answer 183a chose: 6a functions, 6b classes and
`super(...)`, 6c the Annex B copy-out, 6d the scans over code, 6e the arrow's own `var arguments`, 6f the rest of row NE1.
Three fixes of defects found on the way stand between them as commits of their own. This note is their cut-over record and
the records commit after commit 6. The design is Broiler.VM's (`docs/javascript-shared-libraries/milestones/
sjl-15-5-commit-6-design.md`), which holds every answer below with its question and the probes behind it.

**How they were made.** In one session in a Linux container, one after another on one branch from the records commit after
5e as merged (`6bf66f20`), which did not move under them:

| Commit | What |
|---|---|
| `aa46cad0` | A fix to commit 5d: the expressions of a lexical `for` head keep their patterns in the join |
| `cd4c9481` | 6a: functions |
| `13d7257e` | `super` found anywhere in an object literal's method (answer 187a) |
| `d1d96eef` | 6b: classes and `super(...)` |
| `73209178` | 6c: the Annex B copy-out |
| `6228b6d5` | 6d: the scans |
| `e15e3a25` | The loop heads: a `const` head kept as written, a `let` head's own bindings renamed alone (answer 190a) |
| `c8d9dfd5` | 6e: an arrow's own `var arguments` |
| `b4744a37` | 6f: a class's name before its static elements |

None was gated by the seven steps, for the reason the note on 4a to 4d gives; the checks are those of 4a to 5e, made with a
harness of the session's own, which is kept in no repository.

**The checks.** (1) The lowered trees of 55,348 files, test262 at the pin without its fixture files and the parse
conformance inputs, each as sloppy, strict and module code: 166,044 compiles, each commit against the one before it, with
the join's switch at `check` and at `off`, and at 6a and 6b unset too; `aa46cad0` was compared only as part of 6a's base. No
join was dropped. The comparison compiles and does not run, so code a program hands to `eval` is not in it. (2) Probes run in
a fresh context, each with the specification's answer beside it: 116 before the commit, and sets of their own for the
parts that change answers. (3) Copies with deliberate mistakes, each alone. (4) Parts of test262. (5) The Integration,
BuiltIns, Parser, Compiler, Architecture and Modules test projects.

| Commit | Trees moved | Deliberate mistakes | test262 |
|---|---|---|---|
| 6a | None | 15 of 16 found; the other could change nothing, and its code is gone | 7,625 run, 48 fail |
| `super` | 48 compiles of 16 files | Not made | 436 on both builds: one goes from fail to pass, 5 fail on both |
| 6b | None | 20 of 20 | 4,334 run, 32 fail |
| 6c | 2 compiles | 3 of 4; the fourth drops the scope walk in eval code, which may be needless there (commit 8) | 2,282 on both builds: 23 fail on both |
| 6d | 1 file | 14 of 15 by the trees, the other by its new tests | 3,380 run, 7 fail |
| Loop heads | 261 compiles of 87 files | Not made | 919 on both builds: all pass |
| 6e | None; a handmade input shows the comparison sees the change | 3 of 3, by probes | 3,817 run, 13 fail |
| 6f | 846 compiles of 298 files | 7 of 7, by probes | 2,717 run, 39 fail |

Where a row does not say "on both builds", only the tests that failed were run on the build before, and each failed there
too: no test went from pass to fail, and one that went from fail to pass would not have been seen.

The test projects pass at 6f with 6,901, 3,769, 664, 1,586, 30 and 195 tests; 133 of Integration's, twelve of Compiler's and two of
Modules' are new. One row of an existing test changed: `ForLoopPreparationTests` pinned a statement the pass added to a
`const` loop, and the pass adds none now. Compile time over the 178 largest corpus files under 100 KB that compile stayed within the variation
between runs and allocation did not change, where measured; 6c, 6e and the `super` fix were not measured.

**A timing test failed twice.** At the loop heads' commit `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passed
once and then failed twice (8.2 times on the last run, over its bound of 8). Measured alone, 2,000 declarations cost 6.2 to
6.9 times what 500 do on `6bf66f20` and 6.0 to 7.1 with the fix. The owner chose "Commit it, record it (Recommended)"
(answer 191a). The test and its bound are unchanged, and it passed at 6e and 6f.

**What they take.** 6a: a function's name, text, position, parameters and body are read through one view of either tree, and
the join keeps every function. 6b: a class, its elements and their keys likewise; `super(...)` is one method for both
paths; a decorated class's position comes from the library, which the note on 5a to 5e left to this commit;
`forceStrictMode` is deleted, since the model calls every part of a class strict. 6c: whether a block function's evaluation
sets the outer variable is the model's answer. 6d: the captured names, a constructor's field initializers, a computed key's
store and its suspension, and an object literal's `super` are read from the library's tree; in `check` mode each scan must
find all that the bridged one finds. 6e: the body's hoisting asks the body's own function whether it is an arrow. 6f:
`CreateClass` takes an anonymous class's name from the model, or from the value of its computed key, at every site.

**The moves, each asked and taken, each to the specification's answer.**

1. 187a: `super` only in a declarator, a `switch` case, a `catch` parameter or a pattern's entry of an object literal's
   method had no home object; the code crashed, recursed without end or read a wrong object.
2. 188a ("Take both fixes in 6c (Recommended)"): a block function named like the body's own function is copied out, and one
   nested in the block of another of its name no longer replaces that one.
3. 189a ("Take the whole fix in 6d (Recommended)"): the expressions of a `catch` parameter's pattern are read by the scans
   and by the numeric analysis; a store there could leave a variable `NaN`.
4. 190a ("After 6d, before 6e (Recommended)"): a `const` loop head's initializers find the head's own bindings, and a `let`
   head's update no longer takes a property's name for a binding. The question named only the first; the cause is one.
5. 184a, item R-3e-9: an arrow's own `var arguments` is a variable apart from the enclosing function's object, also inside
   a `with`, where a `let arguments` in an ordinary function is found now too.
6. 185a: an anonymous class has its name before its static fields and blocks run, at every site and in `export default`; a
   pattern's default for a parenthesised target gives no name.

`aa46cad0` moves an answer too: a pattern in an expression of a lexical `for` head threw at compile time from commit 5d on.

**What is no defect.** Names from literal keys (answer 186a): ten probes give the specification's answers.

**Recorded open.** A loop head's name used before its declarator, `for (let a = a; ; )`, reads an outer binding or
`undefined` where the specification throws a ReferenceError. A store to a frozen object in a computed class key that also
suspends is ignored where class code throws a TypeError. Both were so before commit 6. The gated row that failed for the
default export's name, in the negative class population, was not run again.

**What stays on the bridged tree, and where it goes.** The program's own collectors and the module items (commit 7). Eval
code's own paths, with the copy-out's scope walk there (commit 8). The numeric-local analyses, the loop planner, the tier-up
test, deferred bodies, the free-name scan and the for-loop pass (commit 9). The function's identity in the compiler's
scopes, the block the bridge makes for an `if` clause's function, the offset of a body's opening brace, and the bridged
visitors with the join (commit 10).

**The public surface.** The commits add, change or remove no public member of the packages: every protected override of the
compiler keeps its signature, and the types and members they add are private or internal.

**Corrected in place by this commit.** The notes on commit 3f, on the close of the commit-3 series and on 4a to 4d name items
as open that this commit took; each now says so.

### SJL-15.5's commits 7a to 7c: their cut-over record (noted 2026-12-22)

Commit 7, modules, `import()` and `import.meta`, was made as three commits, as the owner's answer 192a chose, after a fix of
its own. This note is their cut-over record and the records commit after commit 7. The design is Broiler.VM's
(`docs/javascript-shared-libraries/milestones/sjl-15-5-commit-7-design.md`), which holds every answer below with its question
and the probes behind it.

**How they were made.** In one session in a Linux container, on one branch from the records commit after commit 6 as merged
(`406089c1`):

| Commit | What |
|---|---|
| `ac3c15e1` | A function's name written with an escape (answer 195a) |
| `257aefab` | 7a: module items, the module prologue, `import()`, `import.meta`, the program's own lists |
| `75c8190a` | 7b: the linker reads the model's module record (answer 194a) |
| `51a9f249` | 7c: `import()` in eval code (answer 193a) |

None was gated by the seven steps, for the reason the note on 4a to 4d gives; the checks are made with a harness of the
session's own, which is kept in no repository.

**The checks.** (1) The lowered trees of 55,464 files, test262 at the pin without its fixture files and the parse conformance
inputs, each as sloppy, strict and module code: 166,392 compiles. No join was dropped. The switch at `off` was not run over the
corpus for 7b and 7c. A few nodes hold the path of the compiler's own source file, which differed between the builds; the
compiles this moved were compared again without it. (2) 326 handmade modules, also with the switch unset. (3) 236 probes, small
module graphs, each also run in node 22, with the switch unset, at `check` and at `off`. (4) test262, 3,157 tests, on the build
before commit 7 and on 7c: module code, `import`, `export`, `import()`, `import.meta`, functions, identifiers, global code, and
half of eval code, class decorators and `Function`. (5) The test projects, at 7c.

| Commit | Trees moved | Probes moved | Deliberate mistakes |
|---|---|---|---|
| The name | 19 compiles of 9 files at `check`, each with a function named with an escape | 9 | Not made |
| 7a | None, at `check` and at `off` | None | 16 of 16 found by the trees |
| 7b | None, compared with 7c | None | Not made. The old walk and the record gave the same lists for all 49,574 of the corpus and the handmade modules that compile |
| 7c | None | 23 | Not made |

test262: 2,736 pass and 421 fail on both builds, and no verdict differs. Most of the 421 are `import()` tests, which run in a
script host that has no module loader, and tests of `import defer`, which the engine refuses. So test262 does not show 7c's move.

The Integration, BuiltIns, Parser, Compiler, Architecture and Modules projects pass with 6,913, 3,769, 664, 1,586, 30 and 237
tests; twelve of Integration's and 42 of Modules' are new.

**The cost.** Over the 178 largest corpus files under 100 KB that compile as modules, compile time stayed within the variation
between runs. The linker's analysis takes about 0.3 s more for the 178 (0.6 s before, 0.9 s after) and allocates 620 MB, not
401 MB, since the model is built a second time for it: about 2% of the 14.7 s and the 9.4 GB their compiles take.

**What they take.** 7a: the names an import declaration binds and the local names a module exports come from the model's module
record; the program's lexical names, `*default*` among them, from its scope in the model; the functions it declares and
whether it awaits at its top level from the library's tree (rows SC1, MR1 and MR2, answer 178a). The collector of the
program's function names is deleted, since nothing read it. Module syntax outside a module, and an import name declared twice,
are refused by the library at the parse, so the compiler's refusals of them are internal errors. 7b: `ModuleSourceAnalysis`
copies its lists from the record, and the bridge's `ParseSharedTree`, which only its walk called, is deleted.

**The moves, each asked and taken, each to the specification's answer.**

1. 195a: a function whose name holds an escape was named by the first characters of the script, as many as the name has.
2. 193a: a module that eval code's `import()` was the first to load was compiled as eval code and refused. A module compile now
   takes nothing of the running eval, which narrows answer 114a. `import.source()` and `import.defer()` in eval code load their
   module now too, as they did elsewhere.

**Recorded open.** Script and eval code find the module loader as a property `import` of the global object, which a program can
see, replace or delete, and a `with` object's own `import` is called in its place (answer 196a: not this milestone's). The
phase of `import.source()` and `import.defer()` is dropped, so both act as `import()`. A specifier in code made by `Function`
or by an indirect eval resolves against the context's current path, not against the module that made the code.

**What stays on the bridged tree, and where it goes.** Eval code's own paths, with the copy-out's scope walk there (commit 8).
The numeric-local analyses, the loop planner, the tier-up test, deferred bodies, the free-name scan and the for-loop pass, with
its walk of export declarations (commit 9). The function's identity in the compiler's scopes, the block the bridge makes for an
`if` clause's function, the offset of a body's opening brace, and the bridged visitors with the join (commit 10).

**The public surface.** The commits add, change or remove no public member of the packages.

### SJL-15.5's commits 8a to 8e: their cut-over record (noted 2026-12-22)

Commit 8, eval, was made as five commits, as the owner's answer 197a chose. This note is their cut-over record and the records
commit after commit 8. The design is Broiler.VM's
(`docs/javascript-shared-libraries/milestones/sjl-15-5-commit-8-design.md`), which holds every answer below with its question
and the probes behind it.

**How they were made.** In one session in a Linux container, on five stacked branches from the records commit after commit 7:

| Commit | What |
|---|---|
| `dc7fd0d2`, `77f11a54` | 8a: a direct eval's call, what is read of eval code before its compile, the `arguments` scan; then two rows of its tests, below |
| `41f80e5e` | 8b: a logical assignment names no function it does not define (answer 198a) |
| `5b059a49` | 8c: `arguments` in eval code among a function's parameters (answer 199a) |
| `bece2a04` | 8d: a variable of a function's eval code that `delete` removed (answer 200a) |
| `30a54ad3` | 8e: `Execute`'s two lists are no longer filled (answer 201a) |

None was gated by the seven steps, for the reason the note on 4a to 4d gives.

**The checks.** (1) The lowered trees of the 55,464 files commit 7 names, in six modes: sloppy, strict and module code, and, for
the first time, eval code, at global level, in a function and strict: 332,784 compiles. The comparison numbers some variables
across a run, so a difference in one file could show in later ones; each file listed was compiled again on both builds. (2) 562
probes, each also run in node 22, with the switch unset, at `check` and at `off`, which agree. (3) test262, 2,794 tests, on 7c and
on 8e: eval code, Annex B's, `with`, `arguments`, `delete`, functions, assignment. (4) The six test projects, at 8e.

| Commit | Trees moved | Probes moved | Deliberate mistakes |
|---|---|---|---|
| 8a | None, at `check` and at `off`. A rule of the scan that could change no answer was removed after that run | None | 19 of 21 found. The other two can change no answer |
| 8b | 21 files, each with a logical assignment | 43 | Not made |
| 8c | 163 files, each with an `eval` | 28 | Not made |
| 8d | 30,038 files, as eval code in a function alone | 36 | Not made |
| 8e | 1,477 files, each with an `eval` | None | Not made |

test262: 2,778 pass and 16 fail on both builds, and no verdict differs. Four tests ran out of time on 8e's build while the machine
was overloaded, and pass when run again. The six projects pass, but for two rows of 8a's new tests, which expected what the probe
harness prints; CI found them, and `77f11a54` corrects them.

**The cost.** A direct eval costs what it did: over four kinds, short, long and with captured variables, the median ratio of 8e to 7c is 0.98 to 1.00 (8 runs of each). The design expected less. 8d slows a tight loop of plain `var` arithmetic in eval code by 5 to 8% (14 runs of each build in turn);
three shorter runs showed 30%. A loop over an array and one over `let` variables show no difference. By answer 200a's limit this
went back to the owner, who chose (answer 202a) to keep 8d as it is: only variables that a function's eval code declares pay, and
without it valid code throws.

**What they take.** 8a: a direct eval's call is lowered from the library's call, its records found by the callee's offset; the
parse before the compile returns the library's tree, and the bridge builds nothing for it; the scan that decides whether eval code
takes its caller's `arguments` reads the library's tree; the copy-out's scope walk that commit 6c kept for eval code is deleted.
8e: the call passes null for `Execute`'s lexical and parameter lists, and what built them is deleted.

**The moves, each asked and taken, each to the specification's answer.**

1. 198a: `x ??= (0, function () {})` named the function `x`, as did `||=` and `&&=`, in any code.
2. 199a: eval code among a function's parameters did not find the function's `arguments`.
3. 200a: after `delete`, a variable that a function's eval code had made threw when that code read it, and lost what it stored.

**Closed.** 3e-09 and R-4-8: both give the specification's answer. **Recorded open.** A second script may declare a `let` that an
earlier script declared.

**What stays on the bridged tree, and where it goes.** As the note on commit 7 lists for commits 9 and 10; `Execute`'s signature and
the public members of `FastFunctionScope` that 8e leaves unused go with commit 10.

**The public surface.** The commits add, change or remove no public member of the packages.

### SJL-15.5's commits 9a to 9h: their cut-over record (noted 2026-12-23)

Commit 9, deferral, tiering and the for-loop pass, was made as seven commits, as the owner's answer 203a chose, and an
eighth for two faults found on the way (answers 209a and 210a). This note is their
cut-over record and the records commit after commit 9. The design is Broiler.VM's
(`docs/javascript-shared-libraries/milestones/sjl-15-5-commit-9-design.md`), which holds every answer below with its question
and the probes behind it.

**How they were made.** In one session in a Linux container. 9a and 9b stand on `main` (`406089c1`), so that they can merge ahead of
commits 7 and 8 (answers 204a and 205a); 9c stands on 8e with both merged in, and each later one on the one before it.

| Commit | What |
|---|---|
| `16aa7979` | 9a: a numeric local is read before a later operand writes it (answer 204a) |
| `4c9027d7` | 9b: a `let` loop's test and update see the iteration, and nothing of the body (answer 205a) |
| `ea1d78cb` | 9c: a compound or logical assignment's right side is compiled once (answer 206a) |
| `fc3a9b86` | 9d: a plan of each loop with variables of its own, from the library's tree |
| `9b7d750c` | 9e: the numeric-local analyses, the loop planner and the tier-up test |
| `156c3726` | 9f: the guarded numeric trees and the native operands |
| `89d800b6`, `fbf3067f`, `47b0cd7b` | 9g: the loops; their tests; a name nothing reads, removed |
| `33391056` | 9h: an assignment to a name found at run time stores once, and only where it assigns (answers 209a and 210a) |

None was gated by the seven steps, for the reason the note on 4a to 4d gives.

**The checks.** (1) The lowered trees of the 55,464 files commit 7 names, as sloppy and module code and as eval code in a function:
166,392 compiles with the switch at `check`. 9c and 9g were compared at `off` too, and 9g unset with `off`, without the module code. The comparison renumbers the two kinds of
variable a process-wide counter names. (2) 1,913 probes and 1,200 random programs over numeric locals, each also run in node 22
but for 354: 9c's 340, compared with 8e since node departs from the specification there, and 14 made for the deliberate mistakes. (3) test262, 1,458 tests, on
`main`, 9b, 8e and 9g: a part of the loops, `let`, `const`, `using`, assignment, arithmetic, generators, `with` and eval code.
(4) The six test projects, at 9b and at 9g's tests (`fbf3067f`). `47b0cd7b` was compared by the trees of the 3,478 files with such a
loop alone.

| Commit | Trees moved | Probes moved | Deliberate mistakes |
|---|---|---|---|
| 9a | 8 files | 105, and 20 of the random programs | 3 of 3, one by its own tests alone |
| 9b | None: no file has an eval in a `let` loop's update | 53, and 69 of the 75 added for it | Not made |
| 9c | Not compared over the files | None of 340 | Not made |
| 9d to 9g | None, at `check` and at `off`; unset and `off` alike | None | 9d 20 of 20; 9e 23 of 29; 9f and 9g 19 of 21. Of the eight others, six can change no answer and two change a counter alone |
| 9h | Not compared over the files: it changes every plain assignment to a global name | 30 of 9c's 340, and 25 of the 193 added for it | Not made |

test262: all pass on the four builds. The six projects pass at 9g's tests with 7,152 (Integration), 3,769 (BuiltIns), 664 (Parser), 1,619
(Compiler), 30 (Architecture) and 237 (Modules). At 9h all six pass too, and 2,121 test262 tests, on assignment, `with`, global code,
eval code and 9g's, give 9g's verdicts: 2,116 pass and 5 fail.

**What the corpus did not show.** A destructuring update, `[i] = [i + 1]`, failed to compile in 9g's first form, over no file of the
corpus; a probe found it. `LexicalLoopTests` holds 81 loops of every form since.

**The cost.** 9a: loops whose code it changes are no slower (10 runs of each build in turn). Compile time over 100 large files, 9g
against 8e, is 1% more at the median, within the 6 to 13% between runs of one build, and allocation is unchanged. Seventeen nested
assignments to names found at run time took 8.4 s to compile, and thirty now compile at once.

**What they take.** A loop is lowered from the library's loop and a plan that holds what the for-loop pass decided: the temporaries'
names, whether the update moves into the iteration, whether the body keeps a block of its own and whether the copy back runs in a
`finally`. An update beside the iteration is lowered as written, with each head name standing for its temporary (rows DE1, DE2 and SC1,
answer 180a). The numeric tier reads an expression of either tree through one view and has one fixed point; it still tells names
apart by their text, though the model could tell bindings apart. The pass runs only for the bridged fallback and, in `check` mode, over
a second tree, with which the plans and the tier's answers are compared (answer 208a).

**Where they depart from the design.** 9b takes more: the names a loop's body declares were also seen by an eval in the loop's test,
and by a name in a declarator, a pattern's default or a `switch` case of a function in the test or the update. 9g makes the few
statements a plan adds as bridged nodes, as every child is still entered by one.

**The moves, each asked and taken, each to the specification's answer.**

1. 204a: `x + (x = 5)` in a function gave 10 for `x = 1`, as did any numeric operator whose left side holds a numeric local that a
   later operand, a call, a getter or a coercion changes.
2. 205a: a direct eval in a `let` loop's update had the loop's first variables, so that `for (let i = 0; i < 3; eval("i++"))` never
   ended.
3. 209a: a logical assignment to a global, or to a name a `with` object holds, stored the value it had read where it does not
   assign, so a setter ran and a read-only global threw in strict code.

9h also compiles the right side of a plain `=` to such a name once (answer 210a), which moves no answer.

**Recorded open.** A function called from inside a `with` finds the names of the `with` object, where it reads a global: with
`h = () => String(1)`, `with ({ String: () => 'x' }) h()` gives `x`. It was so before commit 7. A function in a loop's head that reads a name the head declares later does not find it, beside the item on loop heads in the note on commit 6.

**What stays on the bridged tree, and where it goes.** To commit 10: the deferral instruments, with deferred bodies and the free-name
scan (answer 207a); the for-loop pass and the bridged analyses; the statements a plan adds; and what the note on commit 7 lists there.

**The public surface.** The commits add, change or remove no public member of the packages.

### SJL-15.5's commits 10a to 10e: their cut-over record (noted 2026-12-23)

Commit 10, the bridge leaves the compiler, was made as five commits, as the owner's answer 211a chose. This note is their cut-over
record and the records commit after commit 10. The design is Broiler.VM's
(`docs/javascript-shared-libraries/milestones/sjl-15-5-commit-10-design.md`), which holds every answer below with its question and the
probes behind it.

**How they were made.** In one session in a Linux container. 10a stands on `main` (`ddf3621a`), and each later one on the one before it.

| Commit | What |
|---|---|
| `791fa84d` | 10a: a function called from inside a `with` does not see the `with` object (answer 212a) |
| `5074f473` | 10b: the compiler lowers the shared tree alone; the lowering of the bridged tree, the for-loop pass, and the `check` and `off` modes go (answers 213a and 215a) |
| `d46473c5` | 10c: the compiler's scopes are an internal type that holds the library's nodes; `FastFunctionScope` is obsolete |
| `7d378e03` | 10d: the compiler parses without the bridge; the join goes |
| `ee9f3c07` | 10e: `FreeNameScan` answers from the semantic model and is obsolete (answer 214a); an arrow's `this` is a capture again in the deferral counter |

None was gated by the seven steps, for the reason the note on 4a to 4d gives.

**Part I of the rule, looked at.** *(Corrected 2026-12-23, at commit 11: this read "Part I of the rule is met". No search had been run, and two
members of `FastCompiler` still had names of the deletion list, `HasSimpleParameterList` and `ParameterNamesContain`, which the reading R-1 of 2026-12-03c
does not admit. See the note on commit 11.)* No file of `Broiler.JS/Broiler.JavaScript.Compiler/` refers to `Broiler.JavaScript.Parser/Bridge/`, or to a
type the bridge builds, but `Scope/FastFunctionScope.cs` and `Declarations/FreeNameScan.cs`, the two obsolete types `dispositions.md`
keeps. The bridge itself stays for `FastParser`'s callers.

**The checks.** (1) The lowered trees of the 55,464 files commit 7 names, as sloppy, strict and module code and as eval code of a sloppy
and a strict function: 277,320 compiles for 10b against 10a, and as many for 10e against 10b. 10c and 10d were compared over 1,500 of the
files, 6,000 compiles each. The comparison renumbers the two kinds of variable a process-wide counter names, and leaves out the position
where a body with an environment of its own begins, which 10c takes from the parameters' end. (2) The same with the eleven numeric
switches set, over 4,940 files. (3) 5,378 probes of commits 7 to 10, 10e against 10a. (4) test262, 2,188 tests on `with`, eval code,
calls and functions, on `main` and 10a. All of `test/language`, 23,645 tests, on 10e, and the
466 that fail there on 10a.
(5) The six test projects, at 10a and 10e; at 10b, 10c and 10d by CI, on Linux and Windows.

| Commit | Trees moved | Probes moved | Deliberate mistakes |
|---|---|---|---|
| 10a | Not compared: it changes the engine, not the compiler | Toward node 22's answers, all but one of 540 | Not made |
| 10b | 3 files, listed below | See 10e | See 10e |
| 10c and 10d | None | See 10e | See 10e |
| 10e | None | None | 12 of 13. The other changes no answer in 216 probes made for it |

test262: 10a gives `main`'s verdicts, 2,186 pass and the same 2 fail. On 10e 23,179 language tests pass and 466 fail, and all 466 fail
on 10a too: 306 of them are on dynamic `import()` and 92 on `import defer`. The six projects pass at 10e with 7,187 (Integration), 3,772 (BuiltIns), 664 (Parser), 1,611 (Compiler), 30 (Architecture) and 268
(Modules). The Compiler project has fewer than at 10a: 10b deletes the tests of the for-loop pass, and 10e those that held the free-name
walk against a second one.

**The three files.** In two, `for-await-expr-template-literal.js` and `scope-head-lex-close.js`, the test or the update a loop's plan moves
into the iteration has another column: the first of its own text, where the bridge gave that of a token further in. In the third the key
of `{ in: a }` in a pattern is read from the script's text, as any other name is, and not from a constant with the same text.

**The cost.** Compiling 4,000 test262 files takes 8 to 17% less time, 10e against 10a, and 17% less memory; 14 files of 20 to 150 KB
take about 25% less time and 14% less memory. The design expected 8% and 16%, by the cost of the bridge and the join alone.

**What they take.** Every child is entered by its library node, with a stack guard of the compiler's own: source 9,000 levels deep
compiles on a stack of 8 MB as before, and overflows it without the guard. What a loop's plan adds is lowered without a node. The bridge
refused one source itself, an import attribute other than `type`; the compiler refuses it now, with the same message.

**Where they depart from the design.** 10b takes what the design gave to 10d: the children's entry, the plan's statements and
`FastCompiler`'s base class. Half a change of the entry would have needed a second guard. 10d is left with the parse, the join and the
refusals' tokens. The capture-layout check does not count an arrow's `this`, since it leaves `this` out on both sides by its own rule; the deferral
counter does.

**The moves.** 10a's, to the specification's answer: in a context without `ScriptHostMode`, a function called from inside a `with` found
the object's properties where it named a global. No program's answer moves in 10b to 10e. The answers of `FreeNameScan` move, as the
design's finding 4 lists, and one count of the deferral counter.

**The public surface.** `docs/public-api.md` has the entry of 2026-12-23. `FastCompiler` loses its base class, `AstMapVisitor<BExpression>`, with
its protected overrides and `ToNativeExpression`: a breaking change the owner took (answer 213a). `FastFunctionScope` and `FreeNameScan`
are marked obsolete with the removal version `1.0.0`.

**Recorded open.**

- A direct eval's `var arguments` in a function whose parameters hold a default or another expression gives the function's object, where
  the body has a new variable that starts as `undefined` (answer 216a).
- A direct eval in a class field leaks its `var`: `class K { v = (eval("var x = 7"), x) }` finds `x`, where class code is strict and must
  throw. It was so before commit 7.

**What is left to commit 11.** The rest of the test migration, the admission files, and the comments that still speak of the bridge.

### SJL-15.5's commit 11: its cut-over record (noted 2026-12-23)

Commit 11, tests and records, was made as four parts and this records commit, as the owner chose. The design is Broiler.VM's
(`docs/javascript-shared-libraries/milestones/sjl-15-5-commit-11-design.md`), which holds the five questions and answers.

| Part | What |
|---|---|
| 11a | Class code's names and direct evals are strict in a field's initializer and a computed key; a direct eval sees an arrow's own `arguments` |
| 11b | The engine leaves the bridge, and the build refuses the old types |
| 11c | 175 old snippets become tests; the benchmarks time the parse a compile makes |
| 11d | Comments that spoke of what is gone |

The pull requests are Broiler-Platform/Broiler.JS#1235 (11a) to #1238 (11d) and #1239 (the records). The rule's after commit is the merge of #1239.

**Nothing in the engine reads the bridge.** The check of the text of `new Function` and of a CommonJS module was the last use, outside the
compiler: a parse by the library that stood in `Bridge/`. A test holds that no assembly but the parser's own refers to it. The obsolete mark
`BJS0002` is an error in every engine project but the parser's and the tree's; it found one more use, a list pool of the parser package
that the compiler passed around and never used. Four public overloads of `ListOfExpressionsExtensions` take its scope, and are obsolete.

**Part I's search** ([`tools/part-i/search.py`](tools/part-i/search.py)) lists 2,496 hits at 11d, each under a kind the rule's revisions admit, and no
finding. On commit 10 it reports the two names above. Both controls are reported, and nothing is left when they are put back. This is a check,
and not the judged run, which is taken at the after commit.

**The moves.**

- 11a, class code: a direct eval in a field's initializer or a computed key ran as sloppy code, so its `var` leaked, an undeclared name became a
  global and `with` was accepted. A name used there without an eval was no strict reference either, which the design did not know:
  `class A { [undeclared = 1] = 1 }` made a global.
- 11a, `arguments`: six snippets that each of 3a to 3g answered rightly were wrong from Broiler-Platform/Broiler.JS#1162 on, by two fixes it
  brought (`a12d5efc7`, `a60eceee1`), and no record said so, since nothing ran the snippets after 3g. They are right again, and so are 3a-06 and
  3a-15, the same fault. Of 672 variants of the form 153 answers are righted and none made wrong, judged by a rewriting of each that means
  the same without the name `arguments`, run on node.
- 11b to 11d: none.

**The checks.**

| Check | Result |
|---|---|
| Lowered trees, 277,320 compiles, 11d against 10e | 199 files differ, as sloppy script and as eval code of a sloppy function: 110 by a name's strict lookup, 89 by the arguments of an `eval` call, all in class code. Strict and module code: identical |
| 5,378 probes of commits 7 to 10 | One moved, to the specification's answer: a class field's eval in a `with` |
| Refusals of function text, 488 texts for the four constructors, 360 refused | Message, type and place identical, 11b against 11a |
| test262, 2,999 tests: every language and Annex B test with an eval, and those of classes, computed names, `arguments`, arrows, `switch` and the function constructors | 13 fail on 11d, and all 13 fail on 10e too: 12 on another realm's prototypes, 1 on `import()` |
| The six test projects at 11d | Pass: 7,420 (Integration), 3,772 (BuiltIns, 3 not run), 664 (Parser), 1,611 (Compiler), 30 (Architecture), 268 (Modules). At 11a they pass too |
| Controls of the two new guards | An old type used in an engine project fails the build, and a call of the bridge fails the test |
| 11d | Every changed line of code is a comment |

**What the checks found.** 11b broke a `switch` on number cases for a while: two overloads taken for twins were not. The 82 snippets found it, and
the sample of 1,500 lowered trees had not.

**Recorded open.**

- An assignment to `arguments` in a direct eval where no function is around, only arrows, is read back as `undefined` in the arrow that has
  a block's function of that name: `(() => { const g = () => (eval("arguments = 5"), typeof arguments); if (false) { function arguments() {} } return g(); })()`.
- The items the earlier notes record as open, among them answer 216a.
- Tools that serve no engine code still parse with `FastParser`: the benchmarks' stub maker and the evidence tools. They go or change with
  version 1.0.0.

**SJL-15.5 is complete with this commit.** What follows is the judged runs of the rule, whose commits
[`decision-rule-revised-2026-12-23.md`](decision-rule-revised-2026-12-23.md) names, and SJL-15.6.

### The exit reading of SJL-15 (noted 2026-12-24)

The owner confirmed the reading of SJL-15's eleven clauses on 2026-12-24 (answer 228a). It is Broiler.VM's `docs/javascript-shared-libraries/milestones/sjl-15-6-exit-reading.md`. This
bundle's clauses are read met: 1 and 2 on part F and 3 on part G, at `159fd811`; 10 on part I and 11 on part A, at `2e1c8ea9`. Clauses 10 and 11 are read on weaker evidence, since the
rule's revision that names that commit was written after the first runs were seen, and clause 11 also because the changelog entry for the corrections of commits 1 to 3 and 6 was
written after the runs. Parts B, C, D, E and H are read met too. Part J is not run; no clause waits for it.
