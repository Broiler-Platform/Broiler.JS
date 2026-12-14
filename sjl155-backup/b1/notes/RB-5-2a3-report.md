# SJL-15.5 B-1 redo, stage RB-5-2a3 (B1_STAGE=RB-5), commit 2's candidate under answers 113a, 114a and 115a: implementer's report (2026-12-14)

**Result: the remade candidate is ready for RB-5-2b.** Commit 2's candidate was remade as **o2r
`5999dca4912f16ff1699e121a04c36545a2f4c4d`** (tree `0081301c391ce170c63f4205a7501f6616e82765`, parent commit 1a
`153e42e8`, dangling). It follows design-2 as amended by the new dated text
`s155/rb2a/design-2-amendment-2026-12-14-113a.md` (sha256 9d99fb8f, 362 lines), which was listed before mk-tree.
- **c2-compile-2:** clean, 0 errors and 0 warnings.
- **c2-dev2:** devcheck `Result: CLEAN`. devcmp against c1a-dev1 is `DEVCMP DIFFERENT` **exactly as predicted**: only
  `probes-bundle/answers.tsv` and `probes-bundle/transcript.txt` differ, and only in the lines of T112, T113, T114 and
  T117. Each of the four now reads the library's message, for example `THROWS (template) SyntaxError: Private field '#y'
  must be declared in an enclosing class` (T117: `'#x'`). The other 87 files are EQUAL.
- **No stop and no owner question.** NEXT_Q stays **Q-155-73**.
- **Checks left for commit 2:** compile 4 of 6, development 1 of 3 (the third is the last; DEVSTOP_Q Q-155-39).
- No gated step a-e, no allow file, no commit-candidate. `sjl-15-5` stays at 153e42e8 and was never pushed. No PR, no
  CI.

Paths are relative to `s155/` unless absolute. The stage log is `b1/notes/RB-5-2a3-actions.log`. V13CHECK, HASHCHECK
and DEPARTURE lines are in `b1/notes/actions-v13.log` from line 3159. From L3159 to L3394 (the close batch) there are
196 V13CHECK OK, 39 HASHCHECK OK and 1 DEPARTURE line, with 0 FAIL and 0 REFUSED. lib-v13.sh read e241fd1c at every
check.

## 1. Re-entry and running-stages (log 06:31:37Z-06:32:46Z)

| Check | Result |
|---|---|
| broiler.js | main 18345e2b, porcelain 0, worktrees 2 |
| Worktree `/home/user/js-sjl155` | [sjl-15-5] 153e42e8, `status --porcelain --ignored` 0 lines |
| o2 `b0717087` | a commit, tree e6817bca, parent 153e42e8, in no branch; `b1/c2/src` -c OK against `src-sums-o2.txt` |
| Broiler.VM | 731c0afc, porcelain 0 |
| v13 list / MANIFEST / `$REF` MANIFEST | 424423fb -c OK (26 entries) / 4dcf46da -c OK / 93158930 -c OK |
| (xxxv) pairs | lib+lib then cont-check OK 2cebd987 (247); lib+config; lib, procs-v13.py, lib then `live` rc 0, empty; lib+launch then `launch-v13.sh --pin-check` rc 0 |
| pin-check output | `b1/notes/RB-5-2a3-pin-check-20261214.txt` 8c2971c0, byte-equal to RB-5-2a's |
| gated.txt | `none 2026-12-14T02:14:44Z` |
| Processes, load, disk | no dotnet, MSBuild, VBCSCompiler, node, flock, tail, run-v13, wrap-v13, launch-v13, run-step-v13 or run_test262 process (`pgrep`); load1 0.16; build tree and suite absent; /home/user 49245 MiB free, /dev/shm 16088 MiB |

**S-7.** The running-stages state as found was `none 2026-12-14T06:02:34Z` (sha256 0d4d70f2, the state RB-5-2a2's last
log line records). It was copied with `cp -p` to `b1/notes/RB-5-2a3-running-stages-0d4d70f2.txt` and listed in the
first batch. Only then was the file rewritten (06:32:46Z): first column `RB-5`, text naming RB-5-2a3, sha256 39000dbd.
No by-hand dotnet or node was run. The SDK, 10.0.405, is read from `b1/dev/c2-dev2/logs/machine-before.txt`.

## 2. First cont batch (06:32:32Z)

Before: cont-check OK 2cebd987 (247). After: cont list OK **4ae79f2b** (262). HASHCHECK OK 15 of 15, each after its
pair lib+lib.

The batch lists:
- RB-5-2a2's final report (`b1/notes/RB-5-2a2-report.md` 4456d59b, 304 lines) and whole log (`RB-5-2a2-actions.log`
  77f6b2cf);
- the prior running-stages copy (0d4d70f2);
- the two scan notes, `b1/c2/scan-114a/m1-m2-114a.md` dfcc91c8 and `m3-115a.md` 51b003da;
- the m3 scan's ten outputs (`b1/c2/scan-114a/m3-115a/out/*`).

RB-5-2a2's five backup records were all listed at 06:02:28Z, so none was outstanding. The two scans' extractions
(`m1-m2-114a/x`, 234 MiB; `m3-115a/test262-ccaac100...`, 246 MiB) are copies of the pinned tar's files. They are kept
and not listed. The scans ran before this log began, so the log records them in a RECORD line (06:39Z).

## 3. The amendment (`rb2a/design-2-amendment-2026-12-14-113a.md`, 9d99fb8f; listed 06:40:30Z, before mk-tree)

It quotes 113a, 114a, 115a, (xlii) and (xliii) **verbatim**: the rules file's lines 1019, 1023, 1024, 1020 and 1025,
copied by `sed -n`. It carries all of the brief's items (a)-(g):

- **(a) 113a** (sections 2.1, 3.1, 5.2, 5.3):
  - `ValidateIndirectEval` passes `Array.Empty<string>()`.
  - T112, T113, T114 and T117 move in message only. The predicted text comes from SyntaxMessages.cs L118, the name
    with its `#` (DW L2711-2713; V036-PN1's answer at c1a-dev1), and the bundle's `THROWS (template)` form
    (prelude.js L47-53). It was marked [inference] until run.
  - There are four 4.1 rows; their previous answers are copied from `b1/c1a/d/rows.tsv` L198-200 and L203.
  - A check of this stage: 113a's V-I reach at step e is 0 files. Of the 4360 subset files, 295 hold an indirect-eval
    call, and none has a `#` in the call's first-argument literal. The 20 subset files with `#name` in eval text are all
    direct evals.
- **(b) 114a with (xliii)(1)** (2.1, 2.2, 3.2, 3.3):
  - It applies in FastCompiler.cs only. The code is `context.DirectEvalPrivateNamesInScope ?? Array.Empty<string>()`
    and `context.DirectEvalCallerScopes ?? Array.Empty<string>()`, with the request built through `EvalRequestFor`
    using CompileEvalRequestFor's own five other arguments.
  - Parse.cs stays undeclared, and `CompileEvalRequestFor` is left without a reader (S-3).
  - "Eval code's OWN compile unchanged": shown in 3.2, with a correction (section 7, item 1).
  - M1 and M2 are restored as message moves against 1a. No gated input reaches them: steps a-d none (c2-dev1 run
    evidence; vector and step-c greps), step e none (the scans).
  - M4 is recorded as a residual for commit 3's design. The further M1 reaches are recorded: the code cache keyed
    without the goal (the private-name part is closed, the goal mix stays a residual) and the tiering recompile
    (restored to 1a's refusal) [inference].
- **(c) 115a** (section 4): K13's note gains the three lexical forms (let/const, class, catch parameter), accepted from
  commit 2 on. There is no code change. `de3-param-initialiser-var-arguments` stays MATCH.
- **(d) (xlii)** (section 6): S-1(a) the record value type `FunctionParameterFacts`; S-2 the comment rewording; S-3;
  S-4; S-5 readings R1, R2 and R3.
- **(e)** the "Unexpected await" line (section 8): not reached, even at 153e42e8; no prediction.
- **(f)** the scans (section 7): no step-e row is predicted to move, so there is no e-row for the allow file.
- **(g)** c2-dev2's devcmp reading (section 9).
- **Also:** the commit message, amended (section 10; see 4.2 below).

## 4. The remake (log 06:33Z-06:41:40Z)

### 4.1 o2's records

The brief says "move o2's records". **Only the unlisted ones were moved.** A **DEPARTURE** line was written first
(actions-v13.log, event time 06:33:54Z; written at about 06:33:46Z).

- **Moved** to `b1/c2/superseded-o2-b0717087/` (14 files): `src/` (10 files), `paths.txt`, `deleted.txt`,
  `message-2.txt` and `commit-id.txt`.
- **Kept at their cont-listed paths:** `compile-1-command.txt`, `compile-1/`, `c2-dev1-reading.txt`, `mk-tree-o2.txt`,
  `o2.diff`, `src-sums-o2.txt`, `pathguard-1.txt`, `greps-1.txt`, `msgcheck-1.txt`, `design-check-o2.txt` and
  `line-ends-o2.txt`. Moving any of them would fail cont-check's `sha256sum -c` of the append-only list (spec 6.3,
  each path listed once).
- **The file list** `b1/c2/superseded-o2-b0717087/FILES.sha256` (574c77eb, 39 entries: 14 moved, 10 kept single files,
  15 compile-1 files) is -c OK and was listed at 06:40:30Z.
- The remade object's records take new names: `-o2r` and `-2`.

### 4.2 Sources

`b1/c2/src` was seeded with `cp -a` from the superseded src (-c OK; each blob equal to b0717087's). `paths.txt` and
`deleted.txt` are byte-equal copies. The sources were edited by inline `python3 -I` heredocs, each old block found
exactly once. Three files changed; the other seven edited files are byte-equal to o2's.

| File | Change |
|---|---|
| DirectEvalSupport.cs | **113a:** null -> `Array.Empty<string>()` in `ValidateIndirectEval`, with its doc. **S-2:** the L159 and `EvalOptions` comments |
| FastCompiler.cs | **114a:** the defaults and the `EvalRequestFor` call, with a 7-line comment. **S-1(a):** the field type. **S-2:** four comments |
| Syntax/FastCompiler.ModelFacts.cs | **S-1(a):** `FunctionParameterFacts` and the once-per-function copy. **S-2:** two doc comments |

- `message-2.txt` follows amendment 10. Its diff against the superseded copy is exactly three changes: paragraph 1's
  parenthesis, paragraph 2's FunctionFacts sentence, and a new paragraph on 113a, 114a and 115a. Then trailers.txt's
  two lines, appended by `cat`. Sum 4c7f6204.
- **Line ends** (`b1/c2/line-ends-o2r.txt` 573c261b): FastCompiler.cs has 31 CRLF lines before and after, with their
  texts equal in order. DirectEvalSupport.cs and ModelFacts.cs have 0. No added line carries a CR. The BOMs and final
  LFs are kept.
- **Design check** (`b1/c2/design-check-o2r.txt` c422df2e, against design-2 as amended): no file outside 2.1, no
  behaviour the amendment does not state, no test change beyond 2.5. **No stop before mk-tree.**
- `src-sums-o2r.txt` 493cf13c (10).

### 4.3 mk-tree and guards (06:40:50Z)

The checks lib, lib, then the pair lib+mk-tree-v13.py, then lib. Then `sha256sum -c` of the sums gave 10 OK, and
`lib-v13.sh clean-env - python3 -I mk-tree-v13.py ...` returned rc 0 (`b1/c2/mk-tree-o2r.txt` cd21d50d).

- **o2r** 5999dca4, tree 0081301c, one parent 153e42e8, in no branch. Its message is `cmp`-equal to `message-2.txt`.
  Each declared blob equals `git hash-object` of its src file, and both deleted paths are absent.
- **`b1/c2/o2r.diff`** b8f815e3 (2527 lines): 12 files, 10 M and 2 D, no mode change, 171 insertions and 2084
  deletions.
- **Against the superseded o2:** `b1/c2/o2-to-o2r.diff` b5205320, 3 files, 66 insertions and 25 deletions.
- **Guards**, each after its pair:
  - `pathguard-2.txt` ef3edff1: rc 0, "12 changed, 12 declared (incl. 2 deleted)";
  - `greps-2.txt` d37857b3: rc 0, all five `none`;
  - `msgcheck-2.txt` e1302130: rc 0, (1)-(5) OK, labels none.
- `b1/c2/commit-id.txt` = `2<TAB>5999dca4...` (a7918f7c; not listed).
- `sjl-15-5` and the worktree are unchanged.

## 5. c2-compile-2 (log 06:41:40Z-06:45:00Z)

- **The command file.** `b1/c2/compile-2-command.txt` 434fb2c4 is c2-compile-1's with exactly the commit, the build
  folder, the out folder and the label changed. It was listed at 06:41:40Z (cont **b7622b7f**, 275) and HASHCHECKed.
- **The run.** After the pairs lib+run-v13.sh and lib+wrap-v13.sh, it ran in the foreground in c1-compile-1's form
  (ruling (xli)(1)). The exact text is in the LAUNCH line.
- **Gate and run.** Lock HELD and gate PASS load1=0.00 at 06:41:53Z. runs.tsv rc=0, wall 165.1 s, maxrss 895 MB.
- **Result:** `c2-compile-2 rcs: Broiler.JavaScript=0 Broiler.JavaScript.Compiler.Tests=0 Broiler.JavaScript.Parser.Tests=0 Broiler.JavaScript.Integration.Tests=0 shutdown=0 warnings=0 errors=0`.
  - Every build output reads `0 Warning(s) 0 Error(s)`, and `diagnostics.txt` is empty.
  - Archive: 14331 files, 1424 MiB.
  - `b1/c2/compile-2/hashes.txt` 93016dfb, -c OK.
  - Watchdog peak 1741 (FLAG, recorded only, (xxviii)).
- The unread `CompileEvalRequestFor` gave no warning, as predicted.
- Cleanup rc 0 afterwards (removed 1742 MiB).

## 6. c2-dev2 (log 06:45:11Z-06:52:40Z)

- **Prediction**, written at 06:45:11Z before the launch, from amendment 5.2 and 9.
  - A quoting slip printed the quotes around `#y` and `#x` as `'"'"'`. A CORRECTION line at 06:45:16Z, still before
    the launch, gives the exact text.
- **Launch.** After its pair, the check was launched as c2-dev1 was: `B1_LABEL=c2-dev2`, `B1_STAGE=RB-5`,
  snippets-d-82, b1probes-86, commit o2r. launch-v13.sh's own stdout line: `launched dev-c2-dev2 (detached launcher pid
  15860)`.
- **Wait.** One foreground `timeout 590 tail --pid=15860 -f /dev/null` returned rc 0 at 06:51:56Z, then one tail of
  launch-events.log. There was no loop or poll.
- **Run.** Start 06:45:33Z. The gate waited (load1 1.73), then passed at 06:46:13Z (load1 0.89, checks=4). Exit rc=0
  at 06:51:54Z. runs.tsv: wall 340.7 s, maxrss 818 MB. `b1/dev/c2-dev2/hashes.txt` 7f9548a0, -c OK. check-step rc 0,
  build warnings 0. Watchdog peak 1612 (FLAG, recorded).
- **devcheck** (c1a-dev1's exact command with `--dev c2-dev2`, `--commit-id 2`): rc 0, **Result: CLEAN**
  (`b1/dev/c2-dev2-devcheck.txt` f556033c).
  - 13 DECISIVE EQUAL and 47 EXPECT EQUAL; 11 DIAG.
  - B-1 probes 84 MATCH, 0 DIFF and 2 EQUAL (105a); exception lines 0; build warnings 0.
  - Its body (from line 4) equals c2-dev1's.
- **devcmp** `--this c2-dev2 --earlier c1a-dev1`: rc 1, `DEVCMP DIFFERENT` (`b1/dev/c2-dev2-devcmp.txt` e2bef943). 87
  files are EQUAL and 2 are DIFFERENT (`probes-bundle/answers.tsv`, `probes-bundle/transcript.txt`). Read by `diff`:
  exactly answers.tsv L113-115 and L118, and transcript.txt L224, L226, L228 and L234.

| Probe | c1a-dev1 (= `$REF/d`) | c2-dev2 |
|---|---|---|
| T112-EE0167-top, T113-EE0167-nested, T114-EE0167-called | `THROWS (template) SyntaxError: Private name is not declared in an enclosing class` | `THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class` |
| T117-EE0167-top | the same | `THROWS (template) SyntaxError: Private field '#x' must be declared in an enclosing class` |

**As predicted** (amendment 9, the brief's (g)). As information only: against c2-dev1 the same four lines differ,
accepted to refused. Cleanup rc 0 afterwards (removed 1613 MiB).

## 7. Findings and records for the session (not owner points)

1. **The brief's premise for eval code's own compile is wrong for one list.** The premise reads "its lists are non-null
   already".
   - **Holds:** for C-D, both lists, and for C-I's caller's records (`Array.Empty`, JSContext.cs L2790).
   - **Does not hold:** for **C-I's private names**. They are null at o2: JSGlobal.cs L145 calls
     `PushDirectEvalCompilation()` with its null default (JSContext.cs L942-945; `DirectEvalPrivateNamesInScope` L1046)
     [code]. Under 114a that list becomes empty.
   - **The outcome does not move** [code]. The library reads the list only at DW L281 (EA0009) and L1482 (an empty root
     `PrivateScope`, which holds nothing). V-I parses the same text with the same empty list first (113a).
     `VisiblePrivateNamesOf` treats null and empty alike.
   - The amendment (3.2) states this before mk-tree, and c2-dev2 shows no other move. It is recorded here for the
     review. It is within 114a's words ("when the running eval gives none").
2. **DEPARTURE (06:33:54Z):** o2's cont-listed records were left in place (4.1).
   - **Records slip:** the line was written about 8 s ahead of its event time, as dep() requires. But the `mv` ran at
     06:33:50Z, 4 s before the time the line names. The line still preceded the act. Log line 5 records it.
   - An earlier `dep` call at 06:33:36Z was refused by dep() itself, because its event time was one second behind now.
     It wrote no line, and nothing ran after it (one extra V13CHECK line).
3. **The commit message was revised** (amendment 10; the brief allowed it "unless the amendment says otherwise"). The
   old parenthesis, "no outcome moves against commit 1 but the duplicate-parameter check's", became untrue under 115a.
4. **Log slips, corrected by appended lines:** the superseded file list's group count ("moved 15" -> 14); the
   compile-2 command-file diff ("9 lines" -> 10 segments); the prediction's quoting; line 16's "LAUNCH 06:41:5xZ" (it
   was 06:41:53Z, line 14).
5. **S-3 now also holds** `FastCompiler.Parse.cs`'s `CompileEvalRequestFor` (unread). The other S-3 items are the
   `parserOptions` local with `ParserOptions`, and `EvalOptions`. All are for commit 3's design.
6. **Scan writes.** The scans wrote only under `b1/c2/scan-114a`. The m3 scanner's sibling-folder move happened inside
   that folder. This stage added `b1/c2/scan-114a/subset-files-union.txt` (718726bc, listed).
7. **No new probe or snippet** was written (list 424423fb; RB-5-2a2 report 3.3 item 1).

## 8. What RB-5-2b must write

**Allow file `b1/c2/allow-prev.txt`: nine rows**, tab-separated, exactly as below. These are design-2 4.1's five plus
the amendment's four. The previous answers were copied from `b1/c1a/a/rows.tsv` L141, L3933 and `b1/c1a/d/rows.tsv`
L38389, L38407, L38451, L198-200, L203. The four probe rows' new answers are now observed at c2-dev2. The other five
rows' new answers follow the forms in commit 1a's rows (`accepted|-|-`; `match (divergence no longer holds)|<value>`),
with the expected values from `$REF/d/engine-vectors.tsv` L38059, L38077 and L38121 [inference until steps a and d run].

```text
a	a|K|J000072|sloppy	refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|Duplicate parameter name not allowed in this context	accepted|-|-	design-2 4.1 (section 4 step a; 50a; 59a)
a	a|K|J001979|sloppy	refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|Duplicate parameter name not allowed in this context	accepted|-|-	design-2 4.1 (section 4 step a; 50a; 59a)
d	d|vec|syntax/functions-and-classes/ee0097/0001	classified-divergence|error: SyntaxError	match (divergence no longer holds)|value: f64:0x4000000000000000	design-2 4.1 (section 4 step d; 53a)
d	d|vec|syntax/functions-and-classes/ee0111/0001	classified-divergence|error: SyntaxError	match (divergence no longer holds)|value: str:"function"	design-2 4.1 (section 4 step d; 53a)
d	d|vec|syntax/functions-and-classes/ee0147/0001	classified-divergence|error: SyntaxError	match (divergence no longer holds)|value: str:"function"	design-2 4.1 (section 4 step d; 53a)
d	d|probe|T112-EE0167-top	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
d	d|probe|T113-EE0167-nested	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
d	d|probe|T114-EE0167-called	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#y' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
d	d|probe|T117-EE0167-top	THROWS (template) SyntaxError: Private name is not declared in an enclosing class	THROWS (template) SyntaxError: Private field '#x' must be declared in an enclosing class	design-2 amendment 2026-12-14 5.2 (113a)
```

**Before writing it, RB-5-2b should:**
- check each previous answer against commit 1a's rows.tsv, and leave out any row whose previous answer differs
  (design-2 4.1);
- run `check-step-v13.py allow-check`;
- list the file before the first gated step `c2-a`.

**Step b:** design-2 4.1's open note stands (v13's key form). Steps c and e have no row.

**Also to list:** `b1/c2/commit-id.txt` (a7918f7c), `paths.txt` (a119e4cc), `deleted.txt` (43766a48), `message-2.txt`
(4c7f6204), the 10 `b1/c2/src` files (sums in `src-sums-o2r.txt`), and this report and log.

## 9. Cont batches of this stage

| Batch | Contents | cont list after |
|---|---|---|
| 06:32:32Z | the first batch (section 2), 15 files | 4ae79f2b (262) |
| 06:40:30Z | the amendment, the superseded file list, src-sums-o2r, design-check-o2r, line-ends-o2r, subset-files-union (before mk-tree) | 77bef51d (268) |
| 06:41:40Z | compile-2-command.txt, mk-tree-o2r.txt, o2r.diff, o2-to-o2r.diff and the three guard outputs | b7622b7f (275) |
| 06:52:55Z | compile-2/hashes.txt, c2-dev2/hashes.txt, its devcheck and devcmp, and the pin-check output | **059666c6** (280) |

Each file was HASHCHECKed OK after its pair lib+lib. No batch was written while a launcher or run-v13.sh was alive.

## 10. Backup and final state

See section 11, which is written after the push.

## 11. Backup and final state (written after the push; sections 0-10 are not rewritten)

**The backup** was this stage's one push, at the stage close. Its records are in `b1/notes/RB-5-2a3-backup/`.
- **Message and files:** `backup-message.txt` (subject `SJL-15: `, body, a blank line, then trailers.txt's two lines by
  `cat`) and `files.txt` (81 files, the list in the log line at 06:53Z). The files were staged by `cp -p` into
  `s155/sjl155-backup`; their sums are in `staged-sha256.txt` b931c7c2 (81).
- **Hygiene:** `backup-v13.sh --no-push` rc 0, `hygiene OK` (`hygiene-no-push-1.txt`).
- **ls-remote before the push:** `30dd2996eedaa85a521f98386eecf9d0614caf4a`, as expected.
- **Push:** `backup-v13.sh <message>` rc 0 (`backup-push.txt`).
  - Backup commit **151a9cb65d7a8d5f36bd77409e87798166c4e105**: tree 1f1e7ae2, parents 30dd2996 and 153e42e8.
  - A fast-forward, `30dd2996..151a9cb6`. ls-remote after: equal. The remote printed a moved-repository notice and
    nothing else.
  - The tree holds 81 files, all under `sjl155-backup/`, and each blob's sha256 equals `staged-sha256.txt` (bad 0).
  - The staged files were unchanged before and after the push. plan.md gained its 06:55:37Z line. The staging folder
    was removed.
- **Carried in the backup:** this report's sections 0-10 and the log as it stood at 06:53Z. This section and the log's
  closing lines exist only on local disk, for the next stage's first batch.
- **Close cont batch** (06:55:54Z): the five backup records. HASHCHECK OK 5 of 5; cont list OK **adeba509** (285
  entries).
- **actions-v13.log from L3159 to L3424:** 221 V13CHECK OK, 44 HASHCHECK OK, 1 DEPARTURE (06:33:54Z); 0 FAIL and 0
  REFUSED.

**Final state:**

| Item | State |
|---|---|
| `sjl-15-5` | 153e42e839986edf8baab686a89ad783b28e78cd (commit 1a, unchanged, never pushed); worktree `--ignored` 0 lines |
| Candidate | **o2r 5999dca4912f16ff1699e121a04c36545a2f4c4d**, tree 0081301c, dangling; `b1/c2/src` -c OK against `src-sums-o2r.txt` |
| Superseded | o2 b0717087, dangling; its records per `b1/c2/superseded-o2-b0717087/FILES.sha256` (574c77eb) |
| main checkout | 18345e2b, porcelain 0 |
| gated.txt | `none 2026-12-14T06:51:54Z` |
| running-stages.txt | `none 2026-12-14T06:56:05Z` (bd44cb24) |
| live and processes | `live` empty; no dotnet, MSBuild, VBCSCompiler, node, flock, tail or v13 process |
| build, suite, staging | absent; v13/tmp empty; no NuGet or telemetry files; nothing written at the scratchpad root; /home/user 49242 MiB free |
| cont list | adeba5099d4b8cb230bd89abb579138da91a93fa7892892a0627501abbdd8e7c (285 entries) |
| backup branch | 151a9cb65d7a8d5f36bd77409e87798166c4e105 |
| checks left for commit 2 | compile 4 of 6; development 1 of 3 |
| NEXT_Q | **Q-155-73** (no question drafted) |
| Next | RB-5-2a3's review, then RB-5-2b: the nine-row allow file (section 8), the seven gated steps `c2-<step>`, commit-candidate and backup |

There was no PR and no CI. No working file of `/home/user/broiler.js`, `/home/user/Broiler.VM` or the worktree was
edited. No environment value was printed or written, and no file outside `sjl-rest2` was written.

## 12. Review fixer (2026-12-14, 07:11Z on; appended, sections 0-11 not rewritten)

Three read-only reviews: amendment against the answers (5 nits), code (1 should-fix, 2 nits), procedure and records
(5 should-fix, 3 nits). The fixer checked each one against the files, and **all hold**. The full text is in
RB-5-2a3-actions.log from line 32.

- **Code: unchanged.** o2r stays `5999dca4912f16ff1699e121a04c36545a2f4c4d` (tree 0081301c, o2r.diff b8f815e3).
  - No remake, and no compile, development or gated check. Left for commit 2: compile 4, development 1 (the last).
  - Code finding 1 (C-I's private names go from null to the empty list, with no outcome move) needs a session ruling:
    SI-1.
  - Code findings 2 and 3 are comment and message text only, proposed for commit 3's design or a later cleanup: SI-3.
- **Amendment: a second dated note, not an edit.**
  - The note is `rb2a/design-2-amendment-2026-12-14-113a-note-2.md` 7a4f5196, listed at 07:14:01Z.
  - It corrects one reference: 5.3 L273 "section 8" is read as "section 9".
  - It corrects one scan figure: 90 is read as 83, the stripped dynamic-import count.
  - It records the other points as readings for the session (SI-1 to SI-6).
- **Design check (procedure finding 3).** `b1/c2/design-check-o2r-read-against-9d99fb8f-2026-12-14.txt` (36c2a4ad)
  reads c422df2e against the hashed amendment 9d99fb8f. Every line holds.
- **Records: seven appended CORRECTION lines.**
  - (xxxv) single lib checks at L3219, L3220 and L3288.
  - The unbacked 'lib, procs-v13.py, lib' live claims.
  - The DEPARTURE's event time.
  - The unnamed scratch diff, now listed.
  - This report's L18, L55, L271 and L282: the times and labels named in procedure finding 7.
  - The close's running-stages copy: the in-stage state 39000dbd was reconstructed byte-exact and listed.
  - The scan figure.
- **Drafted:** session items SI-1 to SI-10, and owner question **Q-155-73, conditional**. Q-155-73 is asked only if
  the session does not accept SI-1. It offers three options, with 'Accept as built' recommended. All are in the stage
  log; none is decided.
- **NEXT_Q** stays Q-155-73. It is not asked unless SI-1 is rejected.
