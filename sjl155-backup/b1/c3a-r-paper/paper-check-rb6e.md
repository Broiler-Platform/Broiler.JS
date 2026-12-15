# SJL-15.5 B-1 redo, RB-6e: paper check of commit 3a's seven retaken steps (o3a-r4, list 4fc1838b, 31-row allow)

Written 2026-12-14 (started 21:45:29Z) by the paper checker under ruling (xlv). Read only: no build, run, launch,
dotnet, node or v13 script. check-step's comparison was re-typed inline (`python3 -I -B` on stdin, no import of any v13
file) and run only on existing records. Git use was read-only (`cat-file`, `show`, `diff`, `rev-list`, `rev-parse`,
`status`) in `/home/user/js-sjl155`. The pinned test262 tar was read in memory (`tarfile`), nothing extracted.
config-v13.sh was not read; config values below are quoted from recorded `env.txt` lines. Paths are relative to `s155/`.
Written: this file only. `b1/c3a-r/` does not exist yet, and its step folders are absent.

## 0. Verdict

**stop_needed: false.** No owner question is drafted.

- Each of the seven steps' predicted moves is covered by a row:
  - against `$REF`, by an admit-v13.tsv row;
  - against `b1/c2r`, by one of the 31 allow rows.
- No predicted move lacks a row.
- The five predictions a, b, c, d and e are reproduced on paper, under the forms listed in section 5.
- The allow file, commit-id.txt, the folder name and commit-candidate's arguments all meet the code.

Section 5 lists seven non-blocking points for the stage.

## 1. Inputs verified (hashes taken here)

- The v13 list `v13/scripts-sha256-v13.txt` is 4fc1838b256d2c67c566cea2b7c6711aa89cd17ed12898cef8346ddb102c79a8. `sha256sum -c` passes for all 26 entries.
  - `v13/MANIFEST.sha256` is 193e2cba and passes -c.
  - The files read here: check-step-v13.py 5b17a0b7, run-step-v13.sh 128f03b2, launch-v13.sh a451d755, commit-candidate-v13.sh 374d92a7, lib-v13.sh e241fd1c and admit-v13.tsv d38bb7a8.
- `$REF/MANIFEST.sha256` is 93158930 and passes -c.
- `b1/c2r/{d,e-*}` pass hashes.txt; `b1/c2r/d/hashes.txt` is 4cd2ef8c. `b1/c3a/{a,b,c,d}` each pass their hashes.txt.
- The draft allow file `v13/work/fix8-dry/allow-prev-3a-retake-draft.txt` is 71e25913. It is cont-listed at cont L713.
- `b1/c3a/commit-id.txt` is e0cb9676 (cont L632). `message-3a.txt` is e124644c, `paths.txt` 2e4131b3 and `deleted.txt` e3b0c442 (cont L503-505).
- The cont list is b1aa6910 with 655 entries.
- The candidate is 5f29310f. Its tree is f469f444b3ae88fa1ce5445724cd71c1b1f8afc3, and its only parent is c18743475f697970f1c541e594e15f14213eb58b (`rev-list --parents -n1`).
  - The worktree is on sjl-15-5 at R1, with `status --porcelain --ignored` 0 lines.
- The 125a dated text is 1b5d3f24 and its correction-1 is 03eacc6c.

## 2. Method

My own re-typed comparison (cmd_check's row loop, `admitted`/`pair_ok`/`cell_ok`, `load_allow`, `prev_judge`, the
`outcomes_canon` read-back) was run against:

- the reference: `$REF/<s>/rows.tsv`;
- the previous commit: `b1/c2r/<s>/rows.tsv`;
- now: `b1/c3a/<s>/rows.tsv` (the first taking of the same object);
- the new admit-v13.tsv and the 31-row draft.

Each rows.tsv was checked against its hashes.txt first. Result (independent of the fixer's dry reading, and equal to it):

| step | rows | NOTE vs $REF | NOTE vs c2r | STOP | moves c2r->3a | allow rows unused | c2r vs $REF moves |
|---|---|---|---|---|---|---|---|
| a | 213926 | 1374 (K 675, P 699) | 0 | 0 | 0 | none | 1374 |
| b | 107196 | 698 dump (+2 unclassified, from the recorded classify-ref-k) | 0 | 0 | 0 | none | 698 |
| c | 7552 | 0 | 0 | 0 | 0 | none | 0 |
| d | 111716 (b1probe rows left out, L850, L860-861) | 183 (probe 118, vec 36, snippet 29) | 31 (probe 1, vec 1, snippet 29) | 0 | 31 | none | 152 |

So a is 1374 NOTEs, b is 700 (698 + 2, check-step L934-974) and d is 183 + 31 = 214. This matches `v13/work/fix8-dry/dry-summary.txt` line by line.

**Stability of the retake.** The retake runs the same object as the first taking. The evidence that its outputs repeat:

- `b1/c3a/d` against `b1/dev/c3a-dev3`, two separate runs of o3a-r4: all 82 snippet outputs are byte-equal, the probes-bundle answers are equal and the probes-b1 answers are equal. That includes 3a-24 and 3a-37, which print `RangeError` and `# exit=0`.
- At a, b and c, c3a equals c2r at every key (0 prev moves), across two different commits.
- No rows.tsv answer holds a path, a label or a norm token: 0 lines across `b1/c3a/{a,b,c,d}` and `b1/c2r/e-*`. So the label change from `c3a-<s>` to `c3a-r-<s>` (TREE, DTMP and OUT change) cannot move any key.

## 3. Per step: key forms, predicted moves, covering rows

The common gates, read in run-step-v13.sh:

| Gate | run-step lines |
|---|---|
| list sum | L36-37 |
| empty out | L41 |
| no `<out>-35c` | L43 |
| commit id | L80-90 |
| previous folders | L118-159 |
| allow form and listing | L161-168 |
| warnings, reading (o) | L562-569 |

For the warnings gate, `$REF/<s>/build-warnings.txt` is empty for all seven steps, and c3a's a-d gave `WARNINGS ... new=0`.

The comparison itself is check-step-v13.py:

| What | check-step lines |
|---|---|
| ref loop | L864-884 |
| prev loop | L976-990 |
| prev_judge | L1000-1018 |
| unused-allow INFO | L991-994 |
| SUMMARY | L996 |
| admitted() | L565-571 |
| load_allow | L574-602 |

### a: `a|<entry>|<id>|<variant>`, answer `outcome|type|message`

- **Key form:** check-step L370-375, from parse-corpus-c.tsv.gz (entries P and K).
- **Moves:**
  - Against `$REF`: 1374 keys, each admitted by an `a` admit row (706 distinct rows between admit-v13.tsv L3 and L2136). These are the same 1374 that c2r already NOTEs.
  - Against c2r: 0 moves.
  - New rows: admitted() filters on `st == kind` (L567), so the 29 new `d` rows cannot touch a. The allow file has no `a` row.
- **Prediction:** `SUMMARY a stop=0 note=1374 rows=213926 rc=0`.
- **Other gates:**
  - The manifest digest (run-step L193-197).
  - The suite tar sum (L205-208).
  - The acceptance cross-check, which decides nothing (L314-317).
  - The path to a K move is a new compile exception, for example CheckHolderChain or CheckCrossedBoundaries. It is excluded by RB-6c's scan (`b1/c3a/paper-check-rb6c.md` 2.3) and was observed absent at c3a-a.

### b: `b|dump|<id>|<variant>`, `b|test|<project>|<test>`, `b|unclassified|<entry>|<id>|<variant>`, `b|partc|...`

- **Key forms:**
  - dump: check-step L376-383.
  - test, as an outcome multiset: L384 and L266.
  - part D, every test passed: L934-939.
  - `b|partc` rows, `$REF` side only: L489-515, held to the `partc-row` lines.
  - unclassified: L949-974.
- **Moves:**
  - Against `$REF`: 698 dump moves, each under its own row (700 distinct rows, L4-L2137, counting the 2 unclassified).
  - The 2 unclassified NOTEs are J000072 and J001979 sloppy (admit L2135 and L2137), from classify-ref-k.
  - Against c2r: 0 moves. Classify-prev-k compares c2r/a with c3a-r/a, which are equal at K, so it produces 0 rows and no prev_judge call.
- **Part D:** c3a/b `tests.rc` is all `rc=0`, and every b|test row is `['Passed']` (0 STOP).
- **Prediction:** `SUMMARY b stop=0 note=700 rows=107196 rc=0`, tests.rc 0.
- **Order:** b needs this commit's own a (`$CD/a` at its hashes, taken at COMMIT; run-step L341-343). So a must run before b in the same folder c3a-r.

### c: `c|<project>|<test>`, outcome multiset

- **Key form:** check-step L386-387.
- **Moves:**
  - Against `$REF`: 0.
  - Against c2r: 0.
- **Prediction:** `SUMMARY c stop=0 note=0 rows=7552 rc=0`. The first taking's timing test passed (`b1/c3a/c/timing.txt`: Passed, 14.965 s).
- **Step c lists:**
  - Answer 93a's one-row list `b1/notes/dated/stepc-admit-2026-12-11.tsv` (2489a7e7) is passed because it exists (run-step L472-481). At commit 3a, any failure of its key stops and names the list (check-step L712-720). None is predicted.
  - 3a is in `STEPC_90A_COMMITS=1 1a 1b 1c 2 3a 3b`, as quoted from `b1/c3a/c/env.txt`, so a timing fail-then-pass continues under 90a (run-step L587-611). See point P-1.

### d: `d|vec|<id>`, `d|probe|<id>`, `d|b1probe|<id>` (left out of the row loops), `d|snippet|<name>`

- **Key forms:**
  - vec: check-step L307.
  - probe: L390.
  - b1probe: L391, left out at L850 and L860-861 under B1PROBE_RULE manifest.
  - snippet: L392-394, the sha256 of the normalised text.
- **Moves against `$REF` (183):**
  - 118 probe and 36 vec moves, each admitted by its own row (admit L2138-L2303 range, `d` kind). These include V015-FF5 (L2259) and ff5/0004 (L2149), as at c3a-d.
  - 29 snippet moves, admitted by the exact rows admit-v13.tsv L2304-2332, one each (125a; 23 toward, 6 away).
  - No key in L2304-2332 has a glob character. 3a-24 is L2318, `exact:sha256:6c83c99a...75e3`, and 3a-37 is L2324, `exact:sha256:713cad81...4864`.
- **Moves against c2r (31):** each is covered by its exact allow row.
  - Row 1: `d|probe|V015-FF5`, `2 -> 1`.
  - Row 2: `d|vec|semantics/scopes/ff5/0004`.
  - Rows 3-31: the 29 snippets.
  - ref_ok is true for all 31 (equal to, or admitted against, `$REF`), so prev_judge's admitted-and-predicted path holds (L1008-1015).
- **B-1 probes:**
  - probes-b1.txt has 85 MATCH and 1 DIFF.
  - The DIFF is `ff2-arrow-destructured`. It is read against the reference by answer 105a's list row `ff2-arrow-destructured 1 * reference` (`b1/notes/dated/b1probe-ref-2026-12-12.tsv` adc48e87), equal at c3a, and gives an INFO line (L894-907).
  - `blockargs-arrow-non-simple-after` is read against the manifest from 3a (row `3a * manifest`) and MATCHes. Its moves against `$REF` and c2r are INFO lines only (L921-933).
  - 105a's list needs CID 3a in B1REF_COMMIT_ORDER (run-step L98-108). c3a/d's env.txt records the B1REF line for commit 3a.
- **Other gates:** b1_probes_check and snippets_check (run-step L414-421, L444-450). c3a/d's env.txt records both manifests, listed before RB-4's first HELD.
- **Prediction:** `SUMMARY d stop=0 note=214 rows=111716 rc=0`. That is 152 + 2 + 29 ref NOTEs (183) and 2 + 29 prev NOTEs (31), with no `INFO d allow row ... not used`.
- **3a-24/3a-37 drift:** if either drifts, its ref comparison fails `exact:` (a STOP), and so does its prev row lookup. This is Q-155-85 under 125a.

### e-eval-neg, e-annexb-neg, e-class-neg: `e|<path>|<variant>`, status only

- **Key form:** check-step L328-354 and L396-399. A failure-message move with the status unchanged is an INFO line (L883-884). An infrastructure result is rc 20 (L348-349).
- **Rows available to admit an e move:** none.
  - admit-v13.tsv has rows of kinds a (716), b (705), d (194) and partc-row (706) only, with no `e` row.
  - The allow file has no e row.
  - So **any** e status move, against `$REF` or c2r, is a STOP.
- **Baseline:** `$REF/e-*/rows.tsv` and `b1/c2r/e-*/rows.tsv` are byte-equal for all three steps.
  - e-eval-neg: 660 passed, 34 skipped.
  - e-annexb-neg: 1999 passed, 99 skipped, 4 failed.
  - e-class-neg: 5144 passed, 747 skipped, 33 failed.
- **Prediction:**
  - e-eval-neg `stop=0 note=0 rows=694 rc=0`;
  - e-annexb-neg `stop=0 note=0 rows=2102 rc=0`;
  - e-class-neg `stop=0 note=0 rows=5924 rc=0`.
  - The trace below finds no input that reaches 3a's changed code with a different status. Not observed at 3a [inference + code reading].

**e trace.** This adds to RB-6c's scan (C-2, SI-3, SI-4 and SI-6: no hit in step-e files) and SP-33 (`rb6a/scan-sp33.md` L64-88, H-1..H-4). Over the 4,402 e-subset and harness files in the pinned tar, I scanned the sloppy ones (flags without onlyStrict or module) that hold both `=>` and a direct-looking `eval(`. There are 95 files, plus one harness file, `harness/sm/non262-expressions-shell.js`, which no e path uses (0 `test/staging` rows in any e subset).

| Group | Changed code it could reach | Reading |
|---|---|---|
| 12 `eval-code/direct/arrow-fn-*` (e-eval-neg; c2r `passed`) | rule (b), eval-shadow boundary | The eval is in the arrow's **parameters**. Base: `useActivationBinding = arrow && parameterInitializerDepth > 0` (R1 VisitCallExpression L154). 3a: the arrow's own `DirectEvalInParameters \|\| DirectEvalInBody` (o3a-r4 L161). Both are true here, so the activation is the same. The top-level `function arguments(){}` in `*-func-decl-*` is not a block function, so it is not a holder. SP-33 H-1..H-4 and case (i) read the same: no move. Run analogues 3a-21 and 3a-40 are unmoved at c3a/d. |
| 48 `eval-code/direct/async-*` (e-eval-neg; passed) | boundary (CreateFunction L347-352) | The eval is in an async function's or method's parameters. The only arrow is `error => {...}`, which has no eval. The model fact DirectEvalInParameters equals the old syntactic test. Async bodies have no frame-pop try (L503-507), so there is no hold. |
| 3 `eval-code/direct/{new.target,super-call,super-prop}-arrow.js` (e-eval-neg; passed) | rule (b) now applies (a program-level arrow with a body eval) | The activation moves to the arrow's frame. The early errors do not read it: `disallowArgumentsDeclaration` (o3a-r4 L122), `allowSuperProperty`/`allowSuperCall`/`inDerivedConstructor` (L123, L140, L150) and `rejectNewTarget` (L181) are computed without `useActivationBinding` (L161-166). The code says "no early error moves through it". The SyntaxError stays, so the status stays `passed`. The M5 hold (CreateFunction L475, L507) only blocks a tail call: the semantics are unchanged. |
| 32 `{expressions,statements}/class/elements/*direct-eval*` (e-class-neg) | none | Class bodies are strict, so `sloppyFacts` is null (CreateFunction L347) and rule (b) is false (`!IsStrictMode`, L161). No 3a fact is read. |
| Holder (block function `arguments`): `annexB/language/function-code/block-decl-func-skip-arguments.js` original and terser (e-annexb-neg; c2r `failed`) | holder, BlockFunctionAlias, VisitBlock | It fails at case 1, a **simple** function, so not a holder (CreateFunction L410 needs CreatesArguments). The last assert gets `"function arguments() {}"`. The identical shape, B-1 probe `blockargs-function-before-after`, reads `"object\|function"` at both c2r and c3a (MATCH, not among c3a/d's prev moves). So case 1 still fails first, and the status stays `failed`. A message move would be INFO only. Case 3 (`..._`) cannot be reached before case 1's throw. |
| `annexB/.../script-decl-lex-collision.js` (failed), 33 class async-gen/default-export failures | none | They do not involve `arguments`, eval in an arrow, or a block-function `arguments`. Unchanged. |

The SI-2 check (CheckHolderChain) and M2's eval-shadow walk throw only in the C-2 relation, and RB-6c's scan found no such relation in any population.

## 4. Checks of the filing and the commit

**Allow file (copy target `b1/c3a-r/allow-prev.txt`, a byte copy of 71e25913).**

- **Form:** 31 lines, each with 5 TAB fields. Step `d` is in STEP_LABELS (L102), and each key starts with `d|` (L592).
  - There are no comment or blank lines and no prev==new (L594).
  - Each (step, key, prev) appears once (L598-600), and each reference is non-empty.
  - The fix-8 `allow-check-draft.txt` reads `ALLOW OK ... rows=31 sha256=71e25913...`.
- **Lines 1-2:** byte-equal (`cmp`) to `b1/c3a/allow-prev.txt` fce74394.
- **Row check:**
  - All 31 rows are used by the re-typed prev loop on c2r->c3a/d, with 0 unused.
  - Each prev equals `b1/c2r/d/rows.tsv` and each new equals `b1/c3a/d/rows.tsv`.
  - Each new answer is admitted against `$REF/d`: rows 1-2 by admit L2259 and L2149, rows 3-31 by L2304-2332.
  - This agrees with `v13/work/fix8-dry/allow-rows-check-draft.txt` (31/31).
- **Listing:**
  - run-step L163 HASHCHECKs it at its own path.
  - L165-167 then proves it listed by the commit's first launch (`listed_by`, lib L186-221).
  - So the copy must be cont-listed at `b1/c3a-r/allow-prev.txt` before c3a-r-a's launch, whose `cont_record` (launch L89) precedes the start line (launch L59).
  - The original draft stays listed at cont L713. A path is listed once (lib L173-175), and the copy is a new path, so this is fine.

**commit-id.txt (copy target `b1/c3a-r/commit-id.txt`, byte copy of e0cb9676).**

- **Bytes:** `3a<TAB>5f29310febd6af69c74d0ea2c8cd5879475a066f<LF>` (`cat -A`).
- **run-step:** needs it to pass HASHCHECK at its new path (L84). It must be one line (`grep -c .` = 1), name the commit (L86) and equal `B1_COMMIT_ID=3a` (L87).
  - The freeze reads the same id (L76, L88). 3a is not in NOT_MADE_IDS (L89).
- **commit-candidate:** L71-73 checks the same file: HASHCHECK, then that it names the candidate.

**Folder name `b1/c3a-r`.**

- It lies under `$S/b1`, so confine passes (check-step L117-139; launch L74; commit-candidate L28).
- run-step L165's prefix is `out=<abs>/b1/c3a-r/`. None of the four c3a start lines (`out=<abs>/b1/c3a/<s>`, launch-events.log 19:13:08Z-19:31:02Z) begins with it, and launch-events.log holds 0 lines naming `c3a-r`. So the proof reads c3a-r-a's own start.
- `b1/c3a-r/<s>`, `<s>-35c` and `c-35c` are absent (launch L78-80; run-step L41-43).
- This paper folder `b1/c3a-r-paper` is a sibling, so it is none of those paths.
- The labels `c3a-r-<step>` match `^[A-Za-z0-9._-]+$` (launch L75). `/home/user/js-sjl155-build` does not exist now, so TREE, `.aid-` and `.pin-` will not pre-exist (run-step L180, L272).

**commit-candidate-v13.sh arguments:** `b1/c3a-r 5f29310f... c1874347... f469f444... <message> <declared> <deleted> [--no-backup]`.

| Check | Status |
|---|---|
| Parent and HEAD (L109-110) | HEAD = R1 and the candidate's parent is R1 |
| One parent (L112) | one parent |
| Tree (L113) | f469f444 |
| Message (L114-117) | the message body (`sed '1,/^$/d'`) is cmp-equal to `b1/c3a/message-3a.txt`. Its last two lines equal `b1/notes/trailers.txt` 46abfaae. msgcheck at o3a-r4 gave rc 0 (`b1/c3a/msgcheck-o3a-r4.txt`). |
| Declared paths (L122) | `git diff --name-only R1..o3a-r4` equals `paths.txt`: 12 paths, 10 M and 2 A. pathguard at o3a-r4 gave "12 changed, 12 declared (incl. 0 deleted)". |
| Deleted paths | `deleted.txt` is empty, correct since there are 0 D |
| Worktree (L118-119) | on `sjl-15-5`, clean |
| Per step (L78-102) | needs, for all seven c3a-r folders: the hashes; the archive and env naming the candidate; `B1_LIST_SHA256=4fc1838b...` exactly (L84); `commit id 3a`; one A3_PREV string (L86); one A3_ALLOW sum (L88); the last `exit c3a-r-<s> rc=0` (L90); and rc 0 with an agreeing SUMMARY (L91-100). Step c may instead be 90a's fail-then-pass, with c-35c at rc 0 (L95-99). |
| Allow file frozen (L103-106) | c3a-r/allow-prev.txt must still be 71e25913 at commit time |

## 5. Points for the stage (non-blocking)

- **P-1 (step c form).** A 90a fail-then-pass of the timing test would end differently from the literal prediction line:
  - check-step's SUMMARY would read `stop=1 ... rc=10`, followed by `STEPC fail-then-pass ...`;
  - run-step would exit rc 0 and write c3a-r/c-35c;
  - the label map would read `c -> c-35c`.

  The brief's "with the timing test under 90a" covers this. The PREDICTION line before c3a-r-c should name both forms, so that a 90a continue is not read as an "other result". A both-failed result, or any other STOP, still stops.
- **P-2 (backup route).** commit-candidate without `--no-backup` needs `b1/c3a-r/backup-message.txt` before it starts (L127-130), and calls backup-v13.sh itself (L60). Commit 2's retake used `--no-backup` and a separate backup-v13.sh (RB-5-2c report L145-147). Whichever route is taken, the push must fast-forward from 9727a811.
- **P-3 (message, declared and deleted arguments).** Passing the listed originals `b1/c3a/{message-3a,paths,deleted}.txt` follows commit 2's precedent (`b1/c2/*`). commit-candidate checks them only by cmp and pathguard, with no HASHCHECK. If copies are put in c3a-r, list them in the first batch.
- **P-4 (same strings every launch).** A3_PREV is compared as a string across steps (L86). Use one spelling, `$S/b1/c2r`, absolute with no trailing slash, as c3a did. A3_ALLOW must be `<abs>/b1/c3a-r/allow-prev.txt` at all seven launches (L88, L104-105).
- **P-5 (commit-candidate's own writes).** commit-candidate writes these into c3a-r: `commit-candidate.txt`, `label-map.txt` and `label-map.sha256`, plus a transient `.candidate-message` (L114-116) and the bundle's `.new` (L56-58). These are the script's own writes, not by-hand ones.
- **P-6 (e steps on paper only).** The e prediction is inference and code reading (section 3). Any e status move has no admit or allow row and is a STOP, which goes to Q-155-86 onward.
- **P-7 (run-time gates).** The e steps' Terser digest (run-step L487-490) and the suite tar sum are checked at run time against config. They were not read here; c2r's e steps passed them.

## 6. Owner question

None drafted. stop_needed is false. NEXT_Q stays Q-155-85, reserved for a 3a-24/3a-37 drift; any other stop drafts
Q-155-86 onward.
