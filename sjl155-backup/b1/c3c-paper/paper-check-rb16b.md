# Paper check RB-16b: commit 3c continued in b1/c3c-g from step d (owner record under 136a, list 512ac15c)

Read-only paper check, written 2026-12-15 (clock read 2026-12-15T21:23:25Z just before writing). Nothing was run, launched or
written except this file. No v13 script or lib function was called. `$S` = `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155`.

**Verdict: stop_needed false.** The record form checks against the folder's own figures. run-step under 512ac15c will
launch d in b1/c3c-g, and it reads nothing of a, b or c there. commit-candidate does not require one list hash across a
commit's steps: its coded carry accepts a, b and c under c67f0b3d on 3c's owner route, and requires 512ac15c of d and of
the e steps. The d and e predictions stand. No owner question is needed. The contingent Q-155-102 skeleton is in section 7.

## 0. Inputs read (sums taken in this check)

- `$S/v13/scripts-sha256-v13.txt` hashes to 512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111. `sha256sum -c` gives 0 lines other than OK (26 entries).
- `commit-candidate-v13.sh` c1c79aa3, `lib-v13.sh` 8c2c336f, `run-step-v13.sh` b0fd9318 and `launch-v13.sh` a451d755: each is the sum in the list. `config-v13.sh` was not read.
- Records `common-rules-1118-reconstructed.md` 230c12cc: 136a at L1131 and (lxxvii) at L1132, as quoted in the dated text. Also read: `rb16-wf-output.md` 3e27be99, `rb14/design-3c.md` a7e2a1fa, `b1/c3c-paper/paper-check-rb16.md`, `b1/notes/RB-16-report.md` fde8a450, `RB-16-actions.log` 26f8f00c, `RB-11-report.md` 51c222e2, `plan.md` 200962b9 and `v13-fix11-report.md` 026b7679.
- Dated text `$S/v13/docs/stepc-owner-136a-2026-12-15.md` 280cdf1f (the pin in lib L338).
- Cont list `$S/b1/scripts/scripts-sha256-cont.txt` 0172333190c40c4d…, 1887 lines. It holds commit-id.txt b156f034 and allow-prev.txt fc2d2240. It holds no stepc-owner.txt (grep: 0 lines).
- `$S/b1/logs-v13/launch-events.log`: the last line is `exit c3c-c rc=10` 19:45:27Z, and no c3c-d line. `cont-recorded.txt` last line: `2026-12-15T19:41:57Z 8a98c14d… 318348 1642`, so fix 11 added no cont-record. `gated.txt`: `none 2026-12-15T19:45:27Z`.
- Build root `/home/user/js-sjl155-build` is absent (ls). `df`: 47725 MiB free.

## 1. The record against b1/c3c-g's figures

Figures read:
- `c/timing.txt` L1 `timing …ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount outcome=Failed duration=00:00:15.5980000`
- `c/timing.txt` L2 `times wide=2000 wideMs=2956 baselineMs=315 baseline=500 ratio=9.4`
- `c-35c/timing.txt` L1 `… outcome=Passed duration=00:00:11.2530000`
- `c-35c/check-step.rc` `0`
- `commit-id.txt` `3c<TAB>d34e52793775c712051de3f35d6d5c58d8543108`

Rebuilt by hand, read-only, with lib L345-L354 `stepc_owner_expect`'s own printf and sed forms (one shell pipe into sha256sum, nothing written). The sum is **0dc57a39ee1c041c9fdfbb70533206e4ac0c400f0c799b2776d75acc76c03e86**. It equals `v13/work/fix11-dry/stepc-owner-expect-c3c-g-final.txt` and `fix11-close/stepc-owner-expect-c3c-g-close.txt` (both 0dc57a39). The four lines (cat -A) are exactly fix 11's L1-L4: TAB-separated, LF-ended, L2's path is the dated text at its pin.

stepc_owner's other branches (lib L356-L388), read against the folder now:
| Branch | Reads | Now |
|---|---|---|
| id in STEPC_OWNER_IDS | commit-id.txt field 1 | `3c`, in `"3c"` |
| c/STEPC.txt `stop` at check-step.rc 10 | c/STEPC.txt, c/check-step.rc | `stop`, `10` |
| timing key the only stop key | `cut -f1 c/check-stops.tsv \| sort -u` | 1 key (the ref and prev lines share it). The fix-11 dry reading got past this branch to "record missing", so the key equals `c\|TIMING_PROJECT\|TIMING_FQN` |
| c/timing.txt failure with its times | re1/re2 | L1 and L2 match |
| c-35c at its hashes, rc 0, Passed | `sha256sum -c --status` | rc 0, `0`, `Passed` |
| c-35c/STEPC.txt stop-outside-90a line for 3c | grep -qx | 1 line, matches the pattern |
| dated text at its pin | sha | 280cdf1f |
| record present and byte-equal to the expected text | cmp | absent now; once filed it must be cmp-equal to 0dc57a39 |
| HASHCHECK OK | hc (exact path) | needs the cont entry spelled `$S/b1/c3c-g/stepc-owner.txt` |
| listed_by(record, limit) | cont-recorded.txt | needs a cont-record line at or before the limit whose prefix covers the entry |

**Check before d's launch** (the brief's "own check"): `bash lib-v13.sh stepc-owner $S/b1/c3c-g 3c` (no limit, so the limit is now). It passes only after the batch **and a cont-record** line. listed_by reads only cont-recorded.txt, and its last line (19:41:57Z, 318348 bytes) does not cover a new entry. Run it before the cont-record and it prints REFUSED "was not in a recorded cont list".

Run lib twice before the call: it is a lib function, and listed_by runs python through clean_env. Its hc writes a HASHCHECK line to actions-v13.log. Predicted output, one line:
`stepc-owner OK commit 3c: answer 136a ($S/v13/docs/stepc-owner-136a-2026-12-15.md 280cdf1f…); first taking outcome=Failed duration=00:00:15.5980000 wide=2000 wideMs=2956 baselineMs=315 baseline=500 ratio=9.4; 35c rerun outcome=Passed duration=00:00:11.2530000, check-step.rc 0; record $S/b1/c3c-g/stepc-owner.txt 0dc57a39… listed by <the by-hand cont-record UTC> (limit <now>); label c -> c-35c`.

`stepc-owner-expect $S/b1/c3c-g 3c | cmp -s - <record>` is predicted to give rc 0. Write the check output outside c3c-g, under b1/notes, and list it. The record copy is the only by-hand write to c3c-g.

## 2. run-step / launch under 512ac15c at step d (what it checks; nothing of a, b, c)

launch-v13.sh runs these in order:
1. It refuses a non-empty `out` (`c3c-g/d`, now absent) and `out-35c`. For step d it does not look at c-35c.
2. It V13CHECKs prestart, run, wrap and run-step.
3. prestart runs, with B1_STAGE=RB-16. running-stages.txt needs a row whose first column is RB-16, written after its S-7 copy. Its state now: `none 21:14:13Z`, 7a4ca138.
4. **cont_record at L89, before the start line.** So the launch's own record also covers the record, as the dated text section 4 says ("a launch records the cont list").
5. The start line follows. launch and wrap pin the list: B1_LIST_SHA256 must equal the list's sum and `-c` must be all OK. c67f0b3d and 3c875fdd are refused here.

run-step's own checks for step d:
- L40-41: the list.
- L45: OUT empty. env.txt is written at L67-72, before the later refusals. **So a refused d leaves d/env.txt behind, and d cannot be relaunched in the same folder.** Get the batch, cont-record and stepc-owner check right first.
- L80-95: commit-id.txt HASHCHECK, `3c` = B1_COMMIT_ID, freeze_at.
- L102-112: 105a's list b1probe-ref adc48e87. 3c is in B1REF_COMMIT_ORDER (README L181). It is listed by the first commit launch (as at 3b).
- L121-146: the previous folder c3b-r's commit-id.txt, then docs_hops R3 -> 3b, one hop under DOCS_HOP_ONE_IDS. This is predicted as a, b and c show it: `docs-only hop f711a2b0… docs-only (parent 541ebb42…)`. Then label map ec12c563 `d d`, and verify_folder for `$REF/d` and `c3b-r/d`.
- L166-172: A3_ALLOW hc, allow-check (R2's chain), and listed_by against the commit's first launch. That launch is c3c-a's start, 19:31:04Z, matched by the `out=$CD/` prefix. Predicted: `A3_ALLOW listed by 2026-12-15T19:31:04Z`, as for a-c.
- L488: B1_SNIPPETS is required at d.

The file header L17-18 and dated text section 5 confirm it: **run-step reads nothing of its own folder's a, b, c or c-35c.** So d and the e steps launch after c's stop as after a pass. The only gate that ties d to the record is commit-candidate's listed-by-d's-first-start rule (the verifier's session item M-2/R-4). Hence the order: file, list, HASHCHECK, cont-record, stepc-owner check, then launch d.

Launch form: RB-16's text (RB-16-actions L10/L15/L20) with three changes: the list, the label/step and the out folder.
```
cd $S && env -u A3_PREV_LABEL -u A3_A_LABEL -u B1_LABEL -u B1_DEV_SNIPPETS
  B1_LIST_SHA256=512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111
  B1_STAGE=RB-16 A3_PREV=$S/b1/c3b-r A3_ALLOW=$S/b1/c3c-g/allow-prev.txt B1_COMMIT_ID=3c
  B1_PROBES=$S/b1/inputs/b1probes-86 B1_SNIPPETS=$S/b1/inputs/snippets-d-82
  bash $S/v13/scripts/launch-v13.sh c3c-<step> <step> d34e52793775c712051de3f35d6d5c58d8543108 $S/b1/c3c-g/<step>
```
Use the same text for e-eval-neg, e-annexb-neg and e-class-neg. **Keep A3_PREV byte-identical** (no trailing slash): commit-candidate L103 compares the strings. **Export A3_ALLOW at every e step**: L104-105 compares the `A3_ALLOW sha256` line, and a missing line reads `none` and is refused. That is what a, b, c and 3b's e steps did.

## 3. commit-candidate for o3c with the record (c1c79aa3, line by line)

Call, RB-11's form:
```
commit-candidate-v13.sh $S/b1/c3c-g d34e5279… f711a2b0… d28b01d0… $S/b1/c3c/message-3c.txt $S/b1/c3c/paths.txt $S/b1/c3c/deleted.txt --no-backup
```
Export B1_LIST_SHA256=512ac15c. Pass `<commit folder>` spelled exactly `$S/b1/c3c-g`: stepc_owner's hc and listed_by match `$CD/stepc-owner.txt` literally against the cont list entry.

1. L46, L53-58: the list is set, gate.lock (flock -n), gated.txt `none`, live() empty.
2. L76-79: commit-id.txt passes HASHCHECK and names o3c. CID=3c.
3. L83-86: **carry.** c/STEPC.txt is `stop` and 3c is in STEPC_OWNER_IDS, so carry=c67f0b3d.
4. L91-143, loop over STEPS_ALL `a b c d e-eval-neg e-annexb-neg e-class-neg` (c3b-r's label map). For each step:
   - hashes.txt checks. a, b and c check now (0 bad).
   - archive.txt names o3c. a, b and c do now.
   - env.txt `label=… step=<s> commit=o3c `.
   - **List (L97-101).** a, b and c read `B1_LIST_SHA256=c67f0b3d…` (read now). They pass through the carry with one line each: "taken under the v13 list c67f0b3d…, which v13 fix 11 superseded; kept as taken (answer 136a, ruling (lxxvii))". d and the e steps must read 512ac15c. Under c67f0b3d they would be refused, because the carry is a, b and c only (self-test 9x2). Launch refuses c67f0b3d anyway.
   - `commit id 3c from`.
   - A3_PREV the same string for every step.
   - A3_ALLOW sum fc2d2240 for every step.
   - Exit line `exit <label> rc=`. 0 for a, b, d and the e steps. c3c-c rc=10, accepted at L110-111 only with STEPC `stop` and check-step.rc 10 (both read now).
   - SUMMARY rc = check-step.rc. c: `SUMMARY c stop=2 note=0 rows=7552 rc=10` and `10`.
   - At c: L116 (the 90a line) does not apply. L121 takes the owner route. dfirst (L127-137) is the earliest `start` line for c3c-d, matched by label from d/env.txt or by `out=` realpath -m -s. That is d's own start. `stepc_owner(CD, 3c, dfirst)` must print OK: the record must be listed by a cont-record at or before d's start. The by-hand cont-record and launch L89 both qualify. Then LABEL[c]=c-35c, said as "step c: answer 136a's owner record (commit 3c), label c -> c-35c".
5. **Answer to the brief's question.** Neither script requires one list hash across a commit's steps. commit-candidate is the only script that reads another step's env.txt; grep over v13/scripts finds env.txt only in commit-candidate, run-step and selftest. It requires the current list of every step, except the carry above. run-step and launch check only their own launch's list. Self-test cases pass in 512ac15c's transcript (876 passed, 0 failed):
   - 9q: 3c's owner route with a-c under the superseded list passes the step loop.
   - 9r: another list is refused.
   - 9s: 3b's 90a route with the carry is refused.
   - 9w: 3d with the carry is refused.
   - 9x1: the record listed before d's start passes a-d; d takes no carry.
   - 9x2: d under the superseded list is refused.
   - 9x3-9x5: late listing, a start line found by label, and no start line.

   Rulings (lxxvii) ("a, b, c and c-35c kept as taken", "New list hash") and 136a sanction it. The carry's basis lies in spec 5.4/N-38, README R-33 and lib's comment, not in the pinned text 280cdf1f (verifier session item R-3). That is a records point, not a blocker.
6. L144-147: the allow file named in a/env.txt is still fc2d2240. It must not be edited. It was exported unchanged at d and e.
7. L150-160, all read true now (read-only git, GIT_OPTIONAL_LOCKS=0):
   - HEAD = R3 f711a2b0 = sjl-15-5.
   - o3c^ = R3, one parent.
   - tree d28b01d0.
   - The message is cmp-equal to message-3c.txt.
   - On sjl-15-5, and `status --porcelain --ignored` gives 0 lines.
   - `git diff --name-only R3 o3c` is cmp-equal to paths.txt.
   - deleted.txt is 0 bytes.
   - MERGE_RULE is after-commit-2.
   - msgcheck, pathguard and greps are predicted as the RB-15 records show (msgcheck-o3c.txt, pathguard-o3c.txt, greps-o3c.txt).
8. L166: freeze_at(WT, o3c, 3c), as RB-16 paper check section 7 shows: no frozen path and no Frontend path touched, and the 12-08 file present.
9. The **docs hop under DOCS_HOP_ONE_IDS** is not a commit-candidate check: it is checked only from HEAD = parent = R3. run-step checks it at every step, and each step's env.txt carries the hop line.
10. L174-177: label map `a=a b=b c=c-35c d=d e-eval-neg=e-eval-neg e-annexb-neg=e-annexb-neg e-class-neg=e-class-neg`. Its sum is not ec12c563 (c differs). It is written and hashed before L179's `git merge --ff-only o3c` (the one allowed worktree move). Then HEAD = o3c. The session lists label-map.txt before 3d's first step.
11. L60-67: the bundle is commit-candidate's own step. That means `bundle create <path>.new sjl-15-5`, `bundle verify`, `mv -f`, logged with its sum and head d34e5279, which is RB-7's form, as at RB-11 (no second by-hand bundle). Because the call carries `--no-backup`, the backup runs by hand through backup-v13.sh (ls-remote first, a fast-forward from 7e9486af).
12. The next commit (3d) will take c3c-g/c-35c as its previous step c. c-35c/archive.txt names o3c, and c-35c/rows.tsv is the whole 7552-row population (the overlay), so run-step's verify_folder passes.

## 4. d and e predictions (re-checked)

- **d**: `SUMMARY d stop=0 note=191 rows=111716 rc=0`, check-stops.tsv empty.
  - Against `$REF`: 189 = 3b's 187 ref NOTEs (c3b-r/d: 191 NOTE, 187 `ref=`, 4 `prev=`, the 4 being 3b's snippet moves against 3a) + 2 more:
    - V010-FF4 `"2,2"` -> `"2,1"`. Admit L2258 `d d|probe|V010-FF4 * exact:"2,1"`, read now.
    - ff4/0002 `classified-divergence|value: str:"2,2"` -> `match (divergence no longer holds)|value: str:"2,1"`. Admit L2148 globs.
  - Against 3b: exactly those 2, allowed by allow rows 1-2. Their prev fields equal c3b-r/d/rows.tsv L213 and L38172 and `$REF/d` L213 and L38172 (read now). The 4 snippet moves do not recur: c3c-dev1 gave 82 of 82 equal (RB-16 paper check 3.2).
  - The rows by prefix are 111377 vec + 171 probe + 86 b1probe + 82 snippet, which equals 111716.
  - Probe diff c3b-r/d vs dev/c3c-dev1 `probes-bundle/answers.tsv`: exactly L128 (read now).
  - env.txt is predicted to carry:
    - `B1_LIST_SHA256=512ac15c…`
    - `A3_ALLOW sha256 fc2d2240…`
    - `A3_ALLOW listed by 2026-12-15T19:31:04Z …`
    - `B1REF … adc48e87 …; commit 3c`
    - the docs-only hop line
- **e-eval-neg**: `stop=0 note=0 rows=694 rc=0` (660 passed, 34 skipped).
- **e-annexb-neg**: `stop=0 note=0 rows=2102 rc=0` (1999 passed, 4 failed, 99 skipped).
- **e-class-neg**: `stop=0 note=0 rows=5924 rc=0` (5144 passed, **33 failed**, 747 skipped).
- `$REF` = c3b-r for each e step (rows.tsv cmp-equal, read now). The e steps are predicted equal to b1/c3b-r row for row. A, b and c ran with the same allow file and gave 3b's counts (a 1374, b 700), so the d-only rows add no NOTE at other steps.
- Any other result is a stop ((xxxii)/(xxxiii)). The open point is unchanged from RB-16: only step d prints ff4/0002's rendered string.

## 5. Executor points (procedural; none a stop)

1. **Order:**
   1. S-7, then the running-stages row RB-16.
   2. First cont batch (fix-11 log and report as they stand, a dated plan copy, the S-7 copy).
   3. Copy the record into c3c-g (cp from 0dc57a39) and check it with `cmp -s`.
   4. HASHCHECK (with lib's V13CHECK pairs cited) before the batch.
   5. Batch the record, its cmp output and the other first-batch items.
   6. HASHCHECK after the batch.
   7. `lib-v13.sh cont-record`.
   8. READING line.
   9. `stepc-owner` and `stepc-owner-expect | cmp` checks, output listed.
   10. PREDICTION d, then LAUNCH c3c-d.
2. The cont entry path must be exactly `$S/b1/c3c-g/stepc-owner.txt` (no `//`, no `./`). Pass commit-candidate the same `$S/b1/c3c-g`.
3. d is launched once only: a refused or stopped d cannot be relaunched in b1/c3c-g/d.
4. Export the same A3_PREV string and A3_ALLOW at all four launches.
5. The stage is a stop on any other result. An allow row is never added or changed after a run is seen.

## 6. Departures of this paper check

- The tool harness saved one large read-only output (the dated text plus a grep of rb16-wf-output) under the tool-results folder outside sjl-rest2. It was not a by-hand write.
- `2>&1` was used once, into a pipe (`cat running-stages.txt 2>&1 | head`). That path does not exist under b1/notes; it printed one error line.
- `sha256sum -c` of the v13 list and of c-35c/c hashes was run by hand, read-only. Read-only git ran in the worktree with GIT_OPTIONAL_LOCKS=0.
- No python, no environment read, no config-v13.sh read.

## 7. Contingent owner question (not asked; only if d stops)

> Q-155-102 (SJL-15.5, commit 3c, step d). 3c's step d, launched under answer 136a's owner record, stopped. Seen: <keys,
> e.g. vector semantics/scopes/ff4/0002 printed `<now>` where allow row 2 of b1/c3c-g/allow-prev.txt names
> `match (divergence no longer holds)|value: str:"2,1"`; admitted against the reference by admit-v13.tsv L2148 or not>;
> V010-FF4 moved to "2,1" as allowed; nothing else moved. Under 98a no allow row is added or changed after a run is seen.
> How should 3c proceed? Options: 1. "Retake in b1/c3c-r with the printed row (Recommended)": file the printed string as
> row 2 under 98a/129a and take all seven steps again in a new folder (about 2.9 h; step c's timing test is taken again
> and could stop again; 136a would need the record in that folder too). 2. "Admit and record only": take the move as
> recorded for this commit (a departure from 98a). 3. "Hold 3c": diagnose first (diag budget 0 left; the owner's grant).
> Costs: 1 a full retake; 2 none but the departure; 3 a diag grant. Blocks: 3c's commit, its backup and 3d-3g.
