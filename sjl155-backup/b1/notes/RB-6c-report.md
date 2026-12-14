# SJL-15.5 B-1 redo, stage RB-6c (B1_STAGE=RB-6): commit 3a's gated steps a-d on o3a-r4, stopped at step d as 101a expects

Implementer's report. Written 2026-12-14 (UTC). Every figure below names the file it comes from. Paths are relative to
`s155/` unless absolute. The stage log is `b1/notes/RB-6c-actions.log`. V13CHECK and HASHCHECK lines are in
`b1/notes/actions-v13.log` from L5479.

## 0. Result

- **Step d stopped exactly as predicted, and under 101a that stop closes the stage.** c3a-a, c3a-b and c3a-c are clean
  and equal to commit 2 in every judged key. c3a-d gave `SUMMARY d stop=58 note=156 rows=111716 rc=10`
  (`b1/c3a/d/check-step.txt` a7b3718e). Its 58 STOP rows are the 29 designed snippet moves, each counted twice
  (against `$REF` and against commit 2), and nothing else (`b1/c3a/d/check-stops.tsv` d02420b1).
- **Every one of the 29 snippets answered as c3a-dev3 did.** All 82 snippet outputs of c3a-d are byte-equal to
  c3a-dev3's. Each of the 29 equals its 117a expected value (`b1/c3a/readings/d-reading.txt` 76a5ec20).
- **The two allow-file rows were used as written.** V015-FF5 (2 -> 1) and `semantics/scopes/ff5/0004` were each
  admitted against `$REF` (admit-v13.tsv:2259, :2149) and allowed against commit 2 (`b1/c3a/allow-prev.txt:1`, `:2`).
- **Not taken:** the e steps (e-eval-neg, e-annexb-neg, e-class-neg) and commit-candidate. 3a is **not committed**.
  sjl-15-5 stays at R1 `c18743475f697970f1c541e594e15f14213eb58b`, and o3a-r4 `5f29310f` stays dangling.
- **Q-155-7 is drafted completely in section 5** from the observed answers. It is not asked here and nothing is decided.
  NEXT_Q stays Q-155-85: no unpredicted move arose, so Q-155-85 was not drafted.
- **Checks spent:** no compile or development check was spent. 3a's budget is unchanged: compile 3 of 6, development
  3 of 3.

## 1. Re-entry (log line 2)

All checks were taken 19:10:58Z-19:11:21Z with B1_LIST_SHA256 exported. Git reads used GIT_OPTIONAL_LOCKS=0 and
core.fsmonitor=false.

- **Repositories:**
  - broiler.js main `18345e2b`, porcelain 0, 2 worktrees.
  - The worktree `/home/user/js-sjl155` is on [sjl-15-5] at R1 `c1874347`; `status --porcelain --ignored` gives 0
    lines.
  - Broiler.VM `731c0afc`, porcelain 0.
- **The candidate o3a-r4 `5f29310f`:**
  - It is a commit with tree `f469f444`, one parent (R1), and no branch containing it.
  - Its message is cmp-equal to `b1/c3a/message-3a.txt` e124644c.
  - `b1/c3a/src-r4` checks OK against `src-sums-o3a-r4.txt` 3ad69466 (12 files).
  - `b1/c3a/commit-id.txt` e0cb9676 holds '3a TAB 5f29310f... LF' (44 bytes).
- **Lists:**
  - v13 list `424423fb`, -c OK (26).
  - v13 MANIFEST 4dcf46da, OK (44).
  - `$REF/MANIFEST.sha256` 93158930, OK (14).
  - cont list `95d1e33e`, 571 entries.
- **Machine:**
  - live empty, and pin-check rc 0. The pin-check output `b1/notes/RB-6c-pin-check-20261214.txt` 8c2971c0 is
    byte-equal to RB-5-2c's.
  - gated.txt 'none 2026-12-14T18:23:52Z'; running-stages 'none 2026-12-14T18:40:53Z' (ca94d297).
  - No dotnet, MSBuild, VBCSCompiler, node, flock, tail or v13 process.
  - The build tree and suite are absent, and v13/tmp is empty.
  - launch-events.log holds 0 start lines with `out=<abs>/b1/c3a/`, so c3a-a's launch is the commit's first.
- **Backup branch:** ls-remote gave `7dc300b7c2f1a6629c1e97313ad40784c7efee6b`, as expected. No sjl-15-5 is on the
  remote.

## 2. Records written and listed before the first launch (log lines 3-5)

**S-7 copies (cp -p).**
- running-stages as found: `b1/notes/RB-6c-running-stages-ca94d297.txt`.
- plan.md: `b1/notes/RB-6c-plan-c32f1d62.md`.
- the records file: `b1/notes/RB-6c-records-bf0cae70.md`.

**`b1/c3a/allow-prev.txt`.** It was filed with python3 -I in 'xb' mode as the two data lines of
`rb6a/allow-prev-3a.tsv` e0d478c3, leaving out its '#' head lines.
- Form: 2 lines, 5 TAB fields each, LF, no CR, 361 bytes.
- Sum: `fce74394c51a3db378323cf580326a8844346ce44129221c7dc972d8c920f0bf`, equal to the brief's and the paper check's.

**Checks of the allow file:**
- `b1/c3a/allow-rows-check.txt` e7cccce8, RESULT OK. Each previous answer equals `b1/c2r/d/rows.tsv` (8132854a) L218 and
  L38178, and also `$REF/d/rows.tsv` (5f04ee36) at the same lines. Each new answer is admitted against the reference
  by admit-v13.tsv:2259 and :2149. Keys and design references are as `load_allow` requires.
- `b1/c3a/allow-check-1.txt` 212558b3: v13's `allow-check` gave 'ALLOW OK ... rows=2 sha256=fce74394...'.

**The first cont batch** (2026-12-14T19:12:24Z) listed 12 files and gave cont list 664c01f8 (583). Each file was
HASHCHECK OK. The files were:
- RB-6b2's final log 7df7bac2 and report e95c29ff;
- `s155/rb6b2-wf-output.md` 1651d731 (cont-listed and kept out of backups, (liii) SI-4);
- the three S-7 copies and the pin-check;
- `b1/c3a/paper-check-rb6c.md` 333d8007 and `b1/c3a/scan-rb6c/scan-output.txt` bcb00417;
- `allow-prev.txt` and its two checks.

**Proof the allow file was listed in time.** run-step wrote 'A3_ALLOW listed by 2026-12-14T19:13:08Z (cont-recorded),
the commit's first launch 2026-12-14T19:13:08Z' into env.txt (`b1/c3a/a/env.txt`).

**running-stages.txt** was rewritten at 19:12:33Z, after the batch. Its first column is RB-6 and its text names RB-6c
(e5915610).

## 3. The four gated steps (log lines 6-29; readings in `b1/c3a/readings/`)

One gated run ran at a time. Each launch had the following sequence:
1. a prediction line, written before the launch;
2. the (xl) pair lib+launch-v13.sh;
3. a LAUNCH line stating its run form first;
4. `bash -c "$CMD"` with the text held in a shell variable;
5. the launcher's own stdout line, logged.

Settings for every step:
- A3_PREV = `b1/c2r` (label map ec12c563, identity), A3_ALLOW = `b1/c3a/allow-prev.txt`;
- B1_COMMIT_ID=3a, B1_STAGE=RB-6;
- B1_PROBES `b1/inputs/b1probes-86`, B1_SNIPPETS `b1/inputs/snippets-d-82`.

Each wait was a foreground `timeout 590 tail --pid=<launcher pid>`, followed by one tail of launch-events.log. Each
step's end line was written before its cleanup line.

| Step | gate PASS / exit | wall | SUMMARY (check-step.txt) | hashes.txt | Moves against commit 2 | Allow rows used | Reading |
|---|---|---|---|---|---|---|---|
| a | 19:13:08Z / 19:18:18Z | 309.1 s | `stop=0 note=1374 rows=213926 rc=0` (24d7645e) | 04a98f2b | none: rows.tsv f3242ad8 = c2r's | none | a-reading 8c8b0153 |
| b | 19:19:19Z / 19:24:49Z | 329.7 s | `stop=0 note=700 rows=107196 rc=0` (8971faaa) | 635e8040 | none: rows.tsv 11ca1730 = c2r's; classify-prev-k 0 | none | b-reading fe6ec954 |
| c | 19:25:52Z / 19:30:10Z | 257.3 s | `stop=0 note=0 rows=7552 rc=0` (60aba672) | 4187651c | none: rows.tsv 94df923a = c2r's = `$REF`'s | none | c-reading 1dfc34f3 |
| d | 19:31:53Z / 20:24:29Z | 3155.8 s | `stop=58 note=156 rows=111716 rc=10` (a7b3718e) | a6f0f6bd | 32 rows: 29 snippets (STOP), V015-FF5 and ff5/0004 (NOTE), the blockargs b1probe (INFO) | 1, 2 | d-reading 76a5ec20 |

**Against the prediction.** All four SUMMARY lines equal rb6c_facts and the paper check (section 1 table).

**Step a.**
- rows.tsv is cmp-equal to `b1/c2r/a/rows.tsv`.
- `parse-corpus-c.tsv.gz` equals c2r's except the five build-id `#% assembly` lines.
- The note count falls from c2r's 1376 to 1374. c2r's two prev NOTEs (its allow rows 1 and 2) are not judged now,
  because 3a equals commit 2 there.
- No InvalidOperationException K row appeared. The scan's 'no C-2/SI-3 throw' holds over the corpus.

**Step b.**
- tests.rc is 0 for Compiler (143/143), Integration (91/91), Modules (5/5) and Portable (1/1), the same totals as c2r.
  build-warnings is empty.
- codes-K/P and classify-ref(-k) are cmp-equal to c2r's; part C's held rows are 699 and 673.
- classify-prev(-k) holds 0 unclassified rows. c2r's 2 there were its allow rows 10 and 11.
- The note count falls from 702 to 700.

**Step c.**
- Compiler 1557/1557, Parser 664/664, Integration 5400/5400.
- The timing test `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` passed at its first taking in 14.965 s
  (c2r: 20.285 s). There was no c-35c, so 90a was not invoked.

**Gates outside the allow file:**
- WARNINGS new=0 at every step.
- Freeze OK at every step: the 12-08 file is present after the merge, and the Frontend freeze holds.
- sdk 10.0.405 at every step (`logs/machine-before.txt`).
- The watchdog FLAG near-constant peaks were 1666, 2035, 1771 and 1730 MiB. They are recorded only, under (xxviii).
- c3a-d's gate waited 51 s after c3a-c's cleanup (load1 0.95, checks=5).

## 4. Step d by key and answer (`b1/c3a/readings/d-reading.txt` 76a5ec20)

**rows.tsv d64562be differs from c2r's 8132854a in exactly 32 of 111716 lines.**
- **29 `d|snippet` keys.** Each is a STOP: against `$REF` 'not in the list', and against commit 2 'not admitted'.
  The allow file has no snippet row, under 101a.
- **`d|probe|V015-FF5`** 2 -> 1. It is a NOTE twice: admit 2259, and allow row 1.
- **`d|vec|semantics/scopes/ff5/0004`** `classified-divergence|value: f64:0x4000000000000000` ->
  `match (divergence no longer holds)|value: f64:0x3FF0000000000000`. It is a NOTE twice: admit 2149, and allow row 2.
- **`d|b1probe|blockargs-arrow-non-simple-after`** 'THROWS TypeError: undefined is not a function' -> '"function|fn"'.
  This is not a judged key. 105a's list row 12 reads it against its manifest at 3a, where it MATCHes. It produces two
  INFO lines ('recorded, not judged'), so INFO goes 95 -> 97. The paper check (section 3 d) and rb6c_facts predicted it.

**The NOTE count** is 156:
- 154 against `$REF`: c2r's 152, plus V015-FF5 and ff5/0004 (118 probe + 36 vec in all);
- 2 against commit 2 (allow rows 1 and 2).

c2r's seven prev NOTEs, its allow rows 3-9, are not judged now.

**Everything else is unmoved:**
- probes-bundle answers equal c3a-dev3's (9eb8da0d);
- probes-b1.txt equals c3a-dev3's except its folder line;
- b1probe: 84 MATCH, blockargs MATCH, ff2-arrow-destructured EQUAL to `$REF` (105a), 0 DIFF.

**Snippets.** c2r equals `$REF` at all 82. c3a-d equals c3a-dev3 at all 82, byte for byte. The 29 that differ from
commit 2 are exactly the designed set.

| Snippet | Commit 2 (b1/c2r/d) | 3a observed (c3a-d = c3a-dev3) | 117a expected | design-3a 5.2: node / edition | Direction |
|---|---|---|---|---|---|
| 3a-01-y04 | `undefined:function` | `function:function` | DECISIVE `function:function` | `undefined:function` / `function:function` | toward |
| 3a-02-y04-indirect | `undefined:function` | `function:function` | EXPECT same | `undefined:function` / `function:function` | toward |
| 3a-03-y04-direct-top | `undefined:function` | `function:function` | EXPECT same | `undefined:function` / `function:function` | toward |
| 3a-04-y04-args | `undefined:function` | `function:function` | EXPECT same | `undefined:function` / `function:function` | toward |
| 3a-05-y04-outer-reads | `undefined\|undefined:function` | `object\|function:function` | EXPECT same | `undefined\|undefined:function` / `object\|function:function` | toward |
| 3a-07-y04-eval-in-h | `undefined:function` | `function:function` | EXPECT same | `undefined:function` / `function:function` | toward |
| 3a-08-y04-g-no-eval | `undefined:function` | `function:function` | EXPECT same | `undefined:function` / `function:function` | toward |
| 3a-11-arrow-write-before | `function\|object` | `function\|number` | EXPECT same | `function\|object` / `function\|number` | toward |
| 3a-12-nonsimple-param-closure | `function\|function` | `object\|function` | EXPECT same | `object\|function` / same | toward |
| 3a-13-arrow-before-after | `undefined\|function` | `object\|function` | DECISIVE same | `undefined\|function` / `object\|function` | toward |
| 3a-15-escape-closure | `function` | `object` | EXPECT same | `function` / `function` | **away** (RS2 escape) |
| 3a-16-arrow-eval-var-local | `2:2` | `2:1` | DECISIVE same | `2:1` / `2:1` | toward (V015) |
| 3a-17-arrow-eval-arguments | `number:number` | `number:object` | EXPECT same | `number:object` / same | toward |
| 3a-18-arrow-eval-closure | `3:number` | `ReferenceError:undefined` | EXPECT same | `3:undefined` / `3:undefined` | **away** (R-3a-1) |
| 3a-24-tail-depth (DIAG) | `function` | `RangeError` (exit 0) | DIAG `RangeError` | `RangeError` / none set | **away** (R-3a-2, holder clause; 124a) |
| 3a-25-program-walk | `undefined` | `function` | EXPECT same | `undefined` / `undefined` | **away** (program-scope walk) |
| 3a-27-program-walk-tail | `undefined` | `function` | EXPECT same | `undefined` / `undefined` | **away** (program-scope walk, tail) |
| 3a-32-arrow-eval-shadowed | `2:2` | `2:1` | EXPECT same | `2:1` / `2:1` | toward |
| 3a-33-holder-own-eval | `undefined\|function` | `object\|function` | EXPECT same | `undefined\|function` / `object\|function` | toward |
| 3a-34-arrow-param-closure | `object\|undefined` | `object\|function` | EXPECT same | `object\|function` / same | toward |
| 3a-37-arrow-tail-depth (DIAG) | `0` | `RangeError` (exit 0) | DIAG `RangeError` | `RangeError` / none set | **away** (R-3a-2, rule-(b) clause; 124a) |
| 3a-42-holder-under-arrow-eval | `undefined\|function` | `number\|function` | EXPECT same | `undefined\|function` / `number\|function` | toward |
| 3a-43-arrow-eval-reads-past-holder | `undefined\|number` | `number\|number` | EXPECT same | `undefined\|number` / `number\|number` | toward |
| 3a-44-holder-param-eval | `undefined\|undefined` | `number\|function` | EXPECT same | `undefined\|function` / `number\|function` | toward |
| 3a-45-arrow-eval-arguments-with | `number\|number` | `number\|object` | EXPECT same | `number\|object` / same | toward |
| 3a-46-holder-with-read | `object` | `function` | EXPECT same | `function` / `function` | toward |
| 3a-47-arrow-eval-var-with | `1\|1` | `1\|0` | EXPECT same | `1\|0` / `1\|0` | toward |
| 3a-51-eval-arrow-in-holder | `undefined\|function` | `object\|function` | EXPECT same | `undefined\|function` / `object\|function` | toward |
| s12-blockargs (line ba-arrow-non-simple-after) | `THROWS TypeError` | `function\|fn` | (RB-1b's set) | (K1/K14) | toward |

In s12-blockargs only the `ba-arrow-non-simple-after` line changed; its other nine lines are unchanged. Every 3a output
ends '# exit=0'.

**Totals.** There are 23 toward moves (22 of 3a's own plus s12-blockargs) and 6 away moves (3a-15, -18, -24, -25, -27,
-37). The direction column follows design-3a 5.2.

**3a-44.** Commit 2's observed answer is `undefined|undefined`, where design-3a 5.2's commit-2 column guessed
`undefined|function` [inference, medium]. The 3a answer, `number|function`, is the edition's.

**The six undetermined snippets (117a) are unmoved** and sit at their 117a values:
- `3a-10-arrow-at-program` `function|object`;
- `3a-21-arrow-param-eval` `param|object`;
- `3a-38-param-named-arguments` `undefined`;
- `3a-41-nonsimple-var-arguments` `object|object`;
- `3a-48-arrow-param-expr-own-param` `1:1`;
- `3a-49-function-param-expr-own-param` (DIAG) `1:1`.

## 5. Q-155-7, drafted (101a's named question at 3a's step-d stop; not asked, not decided)

**Q-155-7 (SJL-15.5 B-1 redo, commit 3a, step d).**

**Seen:**
- **The stop.** c3a-d on o3a-r4 stopped with `stop=58`: 29 step-d snippets moved against commit 2 and against the
  reference.
  - These are exactly the 29 the reviewed design predicted and that 101a ("Ask at the stop") left unadmitted.
  - Each observed answer equals the last development check's (c3a-dev3) and the 117a expected file's.
  - Nothing else moved:
    - steps a, b and c equal commit 2 in every judged key;
    - V015-FF5 (2 -> 1) and `ff5/0004` (-> f64 1) were admitted and allowed as filed;
    - the B-1 probe `blockargs-arrow-non-simple-after` now MATCHes its manifest (`function|fn`).
- **The 23 toward moves** reach the edition's answer. Each is listed as commit 2 -> 3a:
  - y04 (102a), 3a-01 to 3a-05, 3a-07, 3a-08: `undefined:function` -> `function:function`; 3a-05 is
    `undefined|undefined:function` -> `object|function:function`;
  - 3a-11 `function|object` -> `function|number`;
  - 3a-12 `function|function` -> `object|function`;
  - 3a-13 `undefined|function` -> `object|function`;
  - 3a-16 `2:2` -> `2:1` (V015's);
  - 3a-17 `number:number` -> `number:object`;
  - 3a-32 `2:2` -> `2:1`;
  - 3a-33 `undefined|function` -> `object|function`;
  - 3a-34 `object|undefined` -> `object|function`;
  - 3a-42 `undefined|function` -> `number|function`;
  - 3a-43 `undefined|number` -> `number|number`;
  - 3a-44 `undefined|undefined` -> `number|function` (SP-33's criterion-(3) hit; commit 2's answer was guessed
    `undefined|function`);
  - 3a-45 `number|number` -> `number|object`;
  - 3a-46 `object` -> `function`;
  - 3a-47 `1|1` -> `1|0`;
  - 3a-51 `undefined|function` -> `object|function`;
  - s12-blockargs `ba-arrow-non-simple-after` `THROWS TypeError` -> `function|fn` (K1/K14).
- **The 6 away moves** are known wrong answers that 77a sends to Q-155-7. Each is listed as commit 2 -> 3a, with node
  v22 and the edition after it:
  - RS2 escape, 3a-15: `function` -> `object` (node `function`, edition `function`);
  - program-scope walk, 3a-25: `undefined` -> `function` (`undefined`, `undefined`);
  - program-scope walk tail, 3a-27: `undefined` -> `function` (`undefined`, `undefined`);
  - R-3a-1, 3a-18: `3:number` -> `ReferenceError:undefined` (`3:undefined`, `3:undefined`);
  - R-3a-2, deep tail recursion in a held frame, now through 124a's inner try/finally:
    - 3a-24: `function` -> `RangeError` (node `RangeError`; the edition sets no answer, a resource limit);
    - 3a-37: `0` -> `RangeError` (same).
- **The six undetermined snippets are unmoved** at the 117a values: 3a-10 `function|object`, 3a-21 `param|object`,
  3a-38 `undefined`, 3a-41 `object|object`, 3a-48 `1:1`, 3a-49 (DIAG) `1:1`.
- **Residuals by name, with their answers** (F9-R, rules line 402):
  - **With step-d snippets:**
    - RS2 escape 3a-15 `object`;
    - program-scope walk 3a-25, 3a-27 `function`;
    - the walk's base control 3a-26 (DIAG) `number`, unmoved;
    - R-3a-1 3a-18 `ReferenceError:undefined`;
    - R-3a-2 3a-24, 3a-37 `RangeError`;
    - R-3a-3 3a-50 `undefined|function`, unmoved; the edition gives `object|function`;
    - R-3a-5 3a-10/3a-21 field 2 `object`; the edition gives `undefined`;
    - R-3a-6 3a-38 `undefined` (121a).
  - **Without snippets:**
    - R-3a-4;
    - R-3a-7;
    - R-3a-8 (with RB-6b SI-6 beside it);
    - RB-6b SI-4 (`delete arguments` in a top-level holder arrow, beside R-3a-3);
    - the coverage limits C-1 and (liii) SI-3;
    - 114a-M4 with its SI-4 (118a);
    - the latent R-3 (e), X3-K (both forms), X3-N, F5, X4.
  - RB-6c's paper scan found none of the SI-4, SI-6, C-2 or SI-3 shapes in any gated population.
  - The engine fixes E-1 to E-3 stay written down for 3b or later (103a).
- **Source:** `b1/notes/RB-6c-report.md` section 4; `b1/c3a/readings/d-reading.txt`; `b1/c3a/d/check-stops.tsv`.

**Question:** 101a left 3a's 29 designed step-d snippet moves to be asked at the stop with their observed answers. All 29
answered as designed and as the last development check showed, and nothing else moved. Which of the 29 moves should be
admitted for 3a's retake?

**Options** (recommended first):

1. **"Admit all 29 by row, retake (Recommended)".**
   - What it does:
     - A dated text, written and listed before any further gated run, admits the 29 `d|snippet` rows at their observed
       answers (their sha256 forms in c3a-d's rows.tsv, each named with its readable answer).
     - The 23 toward rows are admitted at the edition's answer. The 6 away rows are admitted as known wrong answers
       carried to 3b or later engine work under 77a and 103a.
     - 3a is retaken in a new commit folder: a new commit-id.txt naming o3a-r4 unchanged, and a new allow file of 31
       rows (the 2 filed rows plus the 29). The steps are a to e-class-neg, then commit-candidate and a backup.
     - `b1/c3a` stays as the record of this first taking.
   - Costs:
     - The reference-side admission needs the admit list (`admit-v13.tsv`, a v13-list file) or a companion dated list
       that check-step reads (the pattern of 93a and 105a). Either way it is a v13 change under a new B1_LIST_SHA256,
       reviewed and self-tested: one paper stage.
     - About 4 to 5 hours of gated runs: a-d took 68 min here; commit 2's e steps took about 2.1 h.
     - The six away answers become recorded wrong answers, as 77a already named them.
     - Departs from no record: 101a itself names "then a dated text and a retake".
2. **"Admit the 23 toward rows only".**
   - What it does: the dated text admits the 23 toward rows. The 6 away rows keep stopping, so 3a cannot be committed as
     built.
   - Costs:
     - It needs a design change that removes the away answers. E-1 to E-3 lie outside the compiler folder, and R-3a-2 is
       a resource limit that the edition does not set.
     - It reopens 103a and 77a.
     - It brings a new candidate, compile checks and a further development check, beyond 3a's three, which are spent
       (DEVSTOP_Q Q-155-39 territory).
3. **"Hold 3a for a redesign".**
   - What it does: nothing is admitted, and 3a is not committed.
   - Costs:
     - 3b and every later commit wait.
     - It departs from 101a's "then a dated text and a retake" and from 74a's route.

**Blocks:**
- commit 3a: its e steps, commit-candidate and the commit;
- the retake stage and its v13 list change;
- 3b's design reconciliation and every later commit of SJL-15.5 B-1, since 3b's previous commit is 3a.

It blocks nothing already made: commits 1, 1a and 2, the merge and R1 stand.

**Interplay:**
- Q-155-78, Q-155-81 and Q-155-84 are drafted and unasked; none depends on this answer.
- NEXT_Q for any new question is Q-155-85.

## 6. Departures and slips of this stage

1. **Log line 2 states something before checking it.** Its last sentence ("b1/c3a has no a, b, c, d or -35c folder, no
   allow-prev.txt and no readings folder") was taken from the paper check. The `ls` that confirmed it ran in the same
   shell call, right after the line was written (19:11:3xZ), and confirmed every part. No result depends on it.
2. **`s155/rb6b2-wf-output.md` was added to the first cont batch.** It is beyond the brief's batch list, under (liii)
   SI-4 ('stay cont-listed') and RB-6b2's precedent for rb6b-wf-output.md. It is kept out of this stage's backup.
3. **No other slips:**
   - no by-hand read of config-v13.sh in any form, and no by-hand dotnet or node;
   - no fetch (ls-remote only);
   - no background process, loop or poll; no wrapper script, `.tmp` or `.new` file;
   - nothing was written to /dev/shm or the scratchpad root by hand;
   - every V13CHECK and HASHCHECK of the stage is OK: 214 V13CHECK and 55 HASHCHECK to L5747, 0 FAIL, REFUSED or
     DEPARTURE.
   - The step-c timing reading and the e steps are not owed: 90a was not invoked, and the e steps are not taken under
     101a.

## 7. For the session

1. **Ask Q-155-7 (section 5)** or rule otherwise. An allow row after a run is seen is the owner's.
2. **The records of this first taking** stay as written: `b1/c3a/{a,b,c,d}`, the readings and `allow-prev.txt`
   fce74394. A retake goes to a new commit folder (the pattern of 116a).
3. **The next stage's first cont batch and backup** should list this report and `b1/notes/RB-6c-actions.log` as they
   finally stand.

## 8. The backup and final state (appended after the push; sections 0-7 unchanged)

**Corrections to sections 0-7** (log line 30). Sections 0-7 are backed up as written.
- Section 3's heading 'log lines 6-29' reads 'log lines 6-25'.
- Log line 29's 'lines 1-34' reads 'lines 1-28'.

**Staging** (log line 28):
- 169 files in `s155/sjl155-backup`, listed in `b1/notes/RB-6c-backup/files.txt`.
- The staged sums are in `staged-sha256.txt` e42826e9 (bad 0).
- `s155/rb6b2-wf-output.md` was not carried ((liii) SI-4).
- **Slip:** the message had trailers.txt's two lines appended by cat before trailers.txt's HASHCHECK (OK 46abfaae,
  20:29:06Z). The text carried is the listed text.

**Message.** `backup-message.txt` has subject 'SJL-15: ' and ends with trailers.txt's two lines.

**Push** (log line 29):
- `--no-push` gave hygiene OK (`hygiene-no-push-1.txt` afdf42a9).
- ls-remote before the push gave `7dc300b7`, as expected.
- `backup-v13.sh` pushed rc 0 (`backup-push.txt` 4f0cff10). The backup commit is
  `6d133cddd915c809667682f6acdab45b07a92920` (tree `c27fdf65`), with parents `7dc300b7` and R1 `c1874347`.
- The push `7dc300b7..6d133cdd` was a fast-forward. ls-remote after the push equals the local tip.
- The tree holds 169 files, all under `sjl155-backup/`, each blob equal to `staged-sha256.txt` (bad 0), and 0
  wf-output paths. The raw message is cmp-equal to the message file.
- The staging folder was removed. That was the stage's only push. sjl-15-5 was not pushed; no PR, no CI.
- The backed-up log is lines 1-28. The backed-up report is sections 0-7 (6f5c05ee).

**Close cont batch** 2026-12-14T20:30:11Z (log line 31): 6 files, giving cont list `e9ea774b` (602). They are the
backup records and the in-stage running-stages copy `b1/notes/RB-6c-running-stages-e5915610.txt`. running-stages was
then set to 'none 2026-12-14T20:30:12Z' (29ff0d08).

**Final state** (log line 32, read at 20:30:21Z):
- **Repositories:**
  - main `18345e2b`, porcelain 0;
  - the worktree [sjl-15-5] at R1 `c1874347`, status 0 lines;
  - o3a-r4 `5f29310f` dangling, not committed;
  - Broiler.VM `731c0afc`, porcelain 0.
- **Gate and stages:** gated.txt 'none 2026-12-14T20:24:29Z'; running-stages none.
- **Processes:** live is empty. No dotnet, node or v13 process is running.
- **Disk:** the build tree, suite and staging are absent. Free space on /home/user is 48881 MiB.
- **Cont list:** `e9ea774b` (602).
- **Backup branch:** `6d133cdd`.
- **actions-v13.log, this stage (L5479-L5784):**
  - 244 V13CHECK OK;
  - 62 HASHCHECK OK;
  - 0 FAIL, REFUSED or DEPARTURE.
- **Not listed in the cont list:** this report and `b1/notes/RB-6c-actions.log` as they finally stand. The next stage
  lists them and carries them in its backup.

## 9. Review fixer (appended 2026-12-14 from 20:36Z; sections 0-8 unchanged)

Three reviews of this stage were checked one by one against the files, read only. Every finding holds. No gated run,
build, launch or check ran, and no output, hash, commit, allow row or branch changed. The fixer's log lines are
`RB-6c-actions.log` from line 34; the corrections are its lines 37-42 and 50.

**Findings and outcomes.**

| Lens | Finding | Outcome |
|---|---|---|
| moves-and-allow | should-fix: Q-155-7's option 1 reuses Q-155-58's untaken label; 'Departs from no record' unexplained; first admission of known wrong answers unsaid | holds; CORRECTION 1; Q-155-7 corrected by the dated note below |
| moves-and-allow | nit: 3a-24/3a-37 admitted at the exact RangeError output | holds; CORRECTION 2; cost line in the note below |
| moves-and-allow | nit: the scan's 3 C-2 boundaries unnamed in section 5 | holds; CORRECTION 3 |
| gate-procedure | should-fix: log line 3 names four checks, actions-v13.log holds three | holds; CORRECTION 4; SI-1 |
| gate-procedure | nit: 19:12:33Z for 19:12:35Z (log line 5, section 2) | holds; CORRECTION 5 |
| gate-procedure | nit: the two self-disclosed slips | holds as already recorded (sections 6 and 8); SI-2 |
| records-and-hygiene | should-fix: four step files not carried in 6d133cdd | holds; CORRECTION 6; carried in this fixer's backup; SI-3 |
| records-and-hygiene | nit: trailer lines inside the backed-up backup-message.txt | holds as a fact, follows precedent; SI-4 |

**Corrections to sections 0-8** (each also a log line; the backed-up copy is not edited):
- Section 2: '(lib, lib, lib+check-step-v13.py at 19:12:02Z' in log line 3, which section 2 follows) reads 'lib, lib,
  check-step-v13.py (actions-v13.log L5486-L5488; the second lib opens the (xl) pair)'. 'rewritten at 19:12:33Z' (L83)
  reads 'rewritten at 19:12:35Z'.
- Section 5 (L275): 'RB-6c's paper scan found none of the SI-4, SI-6, C-2 or SI-3 shapes in any gated population'
  reads 'RB-6c's paper scan found 3 C-2 boundaries, 0 reachable (T052239 `staging/sm/Function/function-name-method.js`,
  snippets 3a-48 and 3a-49), and none of the SI-3, SI-4 or SI-6 shapes'. Observed: `b1/c3a/a/rows.tsv` L104519-104520
  keep `a|K|T052239` sloppy and strict at `accepted|-|-`, as c2r; 3a-48 and 3a-49 are unmoved at `1:1`. The scan's
  step-e predictions stay unobserved, since the e steps were not taken.
- Section 8 ('the four steps' records'): 6d133cdd did not carry `b1/c3a/a/acceptance-vs-ref.txt` (e1f79f04),
  `b1/c3a/b/classify-prev.txt` (d9d1ae81), `classify-ref.txt` (05a958f6) and `codes-aid.txt` (d9278f76), which commit
  2's backup carried for c2r. Each passes `sha256sum -c` against its step's cont-listed hashes.txt (a 04a98f2b,
  b 635e8040). This fixer's backup carries them.

**Q-155-7: dated correction note (2026-12-14, review fixer; section 5's draft is otherwise unchanged; not asked, nothing
decided).**

1. **Labels.** Read the options as:
   1. "Admit the 29 at the stop, retake (Recommended)";
   2. "Admit the 23 toward rows at the stop";
   3. "Hold 3a for a redesign" (unchanged).

   The old labels 1 and 2 echoed Q-155-58's options 3 and 2 ("Admit all 29 by row", "Admit the toward moves"), which
   101a did not take (records L949).
2. **Why option 1 departs from no record.**
   - 101a's untaken "Admit all 29 by row" was an admission BEFORE the run, as Q-155-58 asked it (design-3a.md L1170).
   - Option 1 is the admission AFTER the stop that 101a's own route names: "Q-155-7 carries the observed answers by
     name, then a dated text and a retake".
   - Q-155-58 named a 77a departure for the 6 away rows (L1170, L1174). It does not apply here, because Q-155-7 is the
     question 77a names ("known wrong answers that go to Q-155-7 at step d").
   - For the same reason, predeclared.md section 7 (at 18345e2b, L192-193) sends a 'no row' K move (K1/K14: s12-blockargs
     and the y04/arguments rows) to Q-155-7. An answer there departs from it no more than from 77a.
3. **First admission of known wrong answers.** Option 1 would be the first time an owner answer admits known wrong
   answers. design-3a.md L1174 records that 79a admitted four rows "at their edition answers" only, never a wrong
   answer, and 89a records 79a's rows as not read. The 6 away rows (3a-15, -18, -24, -25, -27, -37) would be the first.
   Option 2 admits edition answers only.
4. **Added cost line for option 1.** An admission row can name only the exact sha256 of the normalised output
   (check-step-v13.py L394). On the retake, 3a-24 and 3a-37 are therefore admitted at the `RangeError` output (exit 0)
   seen twice so far, byte-equal at c3a-dev3 and c3a-d. That answer is a resource limit the edition does not set, and
   it depends on stack depth (124a's [inference]). If a retake's stack depth gave a different output, that would be a
   further step-d stop, and it would go to Q-155-85.

**Session items** (drafted, none decided; recommendation first):
- **SI-1** (CORRECTION 4). Later briefs name each V13CHECK of a lib-function pair as actions-v13.log holds it, by line.
  This wording slip recurred (RB-5-2c L51, RB-6c line 3). Not taken: nothing; no retake is possible or useful.
- **SI-2** (the slips). Later briefs order the close 'lib, lib, HASHCHECK trailers.txt, then build the message'. A
  statement that a folder is absent is written after the ls that reads it. Not taken: nothing.
- **SI-3** (CORRECTION 6). A closing backup's file list is compared by step-file names with the previous commit's
  backup list before staging. Not taken: leaving the four files recorded by sum only.
- **SI-4** (the trailer-copy nit). Rule once that a backup-message.txt copy in a backup tree is trailer text, which
  is backup-v13.sh's own exemption for message files its rule names (L26-29). Not taken: leaving backup-message.txt out
  of later backups, which would break every backup's precedent since RB-5-2c.

**Unchanged:** Q-155-7 is drafted and not asked. NEXT_Q stays Q-155-85, not drafted, because no finding needs a new
owner question. Q-155-78, -81 and -84 are drafted and unasked. Checks for 3a are unchanged: compile 3 of 6, development
3 of 3.

**Backup.** This fixer's closing backup carries this log and report as they stand, the running-stages copies, the
implementer's close records, the four step files above and the cont list. The log records the push. The report is
carried as it stands with this section.

- Correction (review fixer, 2026-12-14T20:40:28Z, to this section's first 'Corrections' bullet): the count 'lib, lib,
  lib+check-step-v13.py' is in log line 3 only; section 2 does not state it. Section 2's only correction is
  19:12:33Z -> 19:12:35Z. (Log line 51.)
