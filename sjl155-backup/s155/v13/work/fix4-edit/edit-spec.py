"""v13 fix 4: spec-v13.md text for the two defects RB-4 found (ref-b's rc 5, ref-c's 45 REFSTOP lines). Run once:
python3 -I edit-spec.py <spec-v13.md>."""
import sys

p = sys.argv[1]
s = open(p, encoding="utf-8").read()


def rep(old, new):
    global s
    assert s.count(old) == 1, old[:90]
    s = s.replace(old, new)


rep("""a python3 call outside the cleared environment (7 items 2, 18, 20 and the new 21). A new v13 list follows (6.1); the
list `24ef011f` is superseded.*
""", """a python3 call outside the cleared environment (7 items 2, 18, 20 and the new 21). A new v13 list follows (6.1); the
list `24ef011f` is superseded.*

*Fixed again on 2026-12-12 by v13 fix 4 (on two defects RB-4's reference runs at 783e5759 showed under the list
`62c97c31`, `b1/notes/RB-4-actions.log` L75-76 and L124-125, `RB-4-interim-report.md` section 2), between runs, after the
recovery from the container restart; pre-fix text `work/pre-fix-4/spec-v13.md`. (a) ref-b ended rc 5: run-step built the
codes aid inside the archived tree (`$TREE/.partc/codes-aid`), where MSBuild imported the tree's root
`Directory.Build.props` (783e5759 L169, a version-less `Microsoft.Net.Compilers.Toolset` reference whose version is set
centrally) into a project that turns central versions off: `NU1015` at restore, both builds; it would have failed every
commit's step b the same way. Changed: the aid is built outside the archived tree, as its own header says (2.4). (b)
ref-c ended rc 10 with 45 `REFSTOP` lines although all 7621 results passed: xunit theory cases whose display names are cut
with `···` share one key, whose outcome list then holds 2 to 5 `Passed`, and check-step read a test as passing only when
its list was exactly `['Passed']`; and a taking's own keys were compared raw while every earlier folder's are read back
escaped (608 of 7552 keys hold a backslash), so the c-35c overlay added 14 twin keys and every commit's step c would have
stopped on 1216 rows. Changed: a key passes when every one of its results passed, two takings compare outcome multisets,
and keys compare escaped (2.1, 2.4, 2.5, 3). Self-test item 22, from the real failing inputs copied as fixtures (7). A new
v13 list follows (6.1); the list `62c97c31` is superseded (`work/list-62c97c31.txt`), and every reference folder taken
under it is retaken under the new one (`b1/notes/RB-4-retake-plan.md`).*
""")

# 2.1 Rows: the compared form
rep("""- **Rows.** Each step defines its rows (2.3-2.7): a key and an answer. Two folders are compared row by row after
  folder-name normalisation (the step folder's own path and the build folder's label are replaced by fixed tokens)
  [RECOVERED report L549 "once folder names are mapped", L551].""",
    """- **Rows.** Each step defines its rows (2.3-2.7): a key and an answer. Two folders are compared row by row after
  folder-name normalisation (the step folder's own path and the build folder's label are replaced by fixed tokens)
  [RECOVERED report L549 "once folder names are mapped", L551]. Keys and answers are compared in the form `rows.tsv`
  writes them (backslash, tab, CR and LF escaped), the step's own taking as every earlier folder's [v13 fix 4: the
  taking's own keys were compared raw and an earlier folder's escaped, so a key with a backslash never met its twin].""")

# 2.4 Runs (2): the codes aid outside the archived tree
rep("""(1) the same tool `--dump --order manifest` → `b/parse-corpus-d1.tsv.gz`; (2) the codes
  reading aid `docs/evidence/sjl-15-001/tools/part-c/codes-aid/` built and run at P and K over the inputs the commit
  refuses;""",
    """(1) the same tool `--dump --order manifest` → `b/parse-corpus-d1.tsv.gz`; (2) the codes
  reading aid `docs/evidence/sjl-15-001/tools/part-c/codes-aid/` built and run at P and K over the inputs the commit
  refuses, built **outside the archived tree** in `$BUILD/.aid-<label>/codes-aid`, as the aid's own header says
  ("scratch, outside any repository tree", `codes-aid.csproj` at `PARTC_COMMIT`) [v13 fix 4: built inside the tree,
  `$TREE/.partc/codes-aid`, it imported the tree's root `Directory.Build.props`, whose version-less
  `<PackageReference Include="Microsoft.Net.Compilers.Toolset" PrivateAssets="all" />` (783e5759 L169; its version is
  set centrally in `Directory.Packages.props`) met the aid's `ManagePackageVersionsCentrally=false`: `NU1015` at restore,
  both builds, RB-4's ref-b rc 5]; no folder from the aid's folder up to `/` may hold a file MSBuild, NuGet or the SDK
  reads from a parent folder (`Directory.Build.props`, `Directory.Build.targets`, `Directory.Build.rsp`,
  `Directory.Packages.props`, `global.json`, `NuGet.config`, any case), else the step is refused before the build (rc 2);
  its restore reads the published packages (`Broiler.ECMAScript.Frontend` 0.1.0-preview.13, `Broiler.Unicode.*` and
  `Broiler.Regex` 0.1.0-preview.6) through the user-level NuGet configuration and the session's proxy, the allowed
  restore of 7.1; its warnings enter `build-warnings.txt` with its folder written `.aid/`;""")

# 2.4 Rows and part D
rep("""- **Rows**: per input/variant the parser-tree hash and the for-loop pass column; the classifier's class rows; per test
  (class, method) the trx outcome.""",
    """- **Rows**: per input/variant the parser-tree hash and the for-loop pass column; the classifier's class rows; per test
  name the trx outcomes, read as 2.5 reads them (a sorted list of every result's outcome; it passes when every result
  passed) [v13 fix 4].""")
rep("""and part D's
  rule "every test passes at both commits, none deleted" [MERGED ... predeclared.md L134-144 (§4)];""",
    """and part D's
  rule "every test passes at both commits, none deleted" [MERGED ... predeclared.md L134-144 (§4)], read per key as
  "every result of the key passed" (2.5's rows);""")

# 2.5 Rows
rep("""- **Rows**: (project, test fully qualified name) → trx outcome list, with the first non-passing result's message
  (normalised, at most 300 characters) kept beside it in `rows.tsv`'s third column and never compared [NEW v13, for
  item 6's "with a SyntaxError"]; plus `timing.txt`:""",
    """- **Rows**: (project, the trx `testName`) → the outcomes of every trx result with that name, as a sorted list
  (`['Passed']`; `['Passed', 'Passed']` when two results share the name), with the first non-passing result's message
  (normalised, at most 300 characters) kept beside it in `rows.tsv`'s third column and never compared [NEW v13, for
  item 6's "with a SyntaxError"]. **A key of several results** [v13 fix 4; RB-4's ref-c]: xunit writes a theory case's
  `testName` with its arguments cut at a fixed length and marked `···`, so two or more cases can share one name, and
  one key holds all their results (at 783e5759, 45 keys of 2 to 5 results, every one `Passed`). The merged rule compares
  step c "with A-2's reference ... and with the commit before it" (MERGED JS@18345e2b decision-rule-revised-2026-12-06.md
  L15-19, the steps of 2026-12-04b) and part D expects "every test passes at both commits, none deleted" (predeclared.md §4); so a key
  **passes** when its list is not empty and every outcome is `Passed`, and two takings compare the key's **outcome
  multiset**: a result that changes its outcome, appears or disappears moves the row (a STOP outside the list, as any
  move), while the order xunit wrote the results in is not an answer and is not compared (`rows.tsv` holds the sorted
  list; an earlier folder's list is read back sorted). *Not taken:* the document-order list (an order change alone would
  be a move); exactly `['Passed']` as the only pass (every multi-result key would be read as not passing: ref-c's 45
  REFSTOP lines); one key per result (the cut names give no stable way to tell the results apart). Plus `timing.txt`:""")

# 3: reference
rep("""- **A test that does not pass at the reference** (step b's part D classes or any step-c test, the timing test
  included) is not taken silently as the reference answer""",
    """- **A test that does not pass at the reference** (step b's part D classes or any step-c test, the timing test
  included; a key passes when every one of its results passed, 2.5 "Rows" [v13 fix 4]) is not taken silently as the
  reference answer""")

# 7: item 22
rep("""    run-step's `compare_parse_corpus.py` and `classify_c.py` calls through `pyclean`; and a copy of run-step with a bare
    call planted gives one finding (the control).
""", """    run-step's `compare_parse_corpus.py` and `classify_c.py` calls through `pyclean`; and a copy of run-step with a bare
    call planted gives one finding (the control).
22. **RB-4's two defects, from the real failing inputs** [v13 fix 4]: three fixtures copied verbatim and held to their
    sums: lines 1 and 168-171 of `Directory.Build.props` at 783e5759, `codes-aid.csproj` at `PARTC_COMMIT`, and 14
    results of ref-c's trx files (keys of 1, 2 and 5 results, keys with a backslash). The fake dotnet's build emulates
    MSBuild's import of the first `Directory.Build.props` above a project as far as `NU1015` needs it. (a) A commit whose
    tree holds those lines takes step a and step b to their end (rc 0) with the real `codes-aid.csproj` at a fixture
    `PARTC_COMMIT`, the aid built outside the tree (`env.txt`; no `NU1015` in the build log); a control build of the aid
    laid out inside such a tree, by hand through `dotnet_env`, gives ref-b's `NU1015` line (rc 1); a
    `Directory.Build.props` in a parent of the aid's folder is refused before the build (rc 2). (b) The reference's step
    c on ref-c's results ends rc 0 with no `REFSTOP` and no 35c folder, the five-result key one sorted row, keys with a
    backslash written escaped; on folders of those results: reference mode rc 0; a commit's taking of the same results
    against that reference rc 0, no row read as absent; a reference with one of two results failed `REFSTOP`s, its stops
    file holding the key as `rows.tsv` writes it; the same two outcomes in the other document order compare equal; one
    result failing, or one of five gone, stops; the 35c rerun of the stopped key's method answers it, rc 0, and its
    overlaid `rows.tsv` adds no twin key; and step b's part D key of two passed results reads as a pass.
""")

# 8: N-31, N-32
rep("""| N-30 | RB-4's inputs checked before the lock [RB-1b fixer] |""",
    """| N-31 | A test key holding several trx results (xunit theory cases whose cut display names are equal) [v13 fix 4] | the key passes when every result passed; two takings compare the outcome multiset (a sorted list); keys compared escaped (2.1, 2.5, 3) | exactly `['Passed']` as the only pass (RB-4's 45 false REFSTOPs); the document-order list; one key per result |
| N-32 | Where the codes aid is built [v13 fix 4] | outside the archived tree, `$BUILD/.aid-<label>/codes-aid`, with no MSBuild, NuGet or SDK parent file from its folder up to `/` (2.4) | inside the tree (`NU1015`, RB-4's ref-b rc 5); building it in the tree with MSBuild's imports switched off by property (the aid's header names a build outside any tree) |
| N-30 | RB-4's inputs checked before the lock [RB-1b fixer] |""")

open(p, "w", encoding="utf-8").write(s)
print("spec edited")
