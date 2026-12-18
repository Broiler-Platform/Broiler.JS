# RB-4 retake plan after v13 fix 4, and the drafted owner question Q-155-62

SJL-15.5 B-1 redo, stage RB-4: the reference runs at `783e57592d09ac4410a169de6300fb8b7c9e7400`.
Written 2026-12-12T08:33Z (machine clock) by v13 fix 4, between runs, after the recovery from the container restart.
This is a plan for the session. **Nothing here was launched, moved or recorded:** no gated run, no `launch-v13.sh` or
`run-v13.sh` call, no change under `$S/ref` or `$S/ref-verify`, no cont-list batch, no push.

Sources: `b1/notes/RB-4-actions.log`, `RB-4-recovery-actions.log`, `RB-4-interim-report.md`; `v13/spec-v13.md` sections
2.4, 2.5, 3, 4.4, 4.6, 6.1 and 8 (N-13, N-17); `v13/scripts/README.md`; `b1/logs-v13/gate.log`; the reference folders,
each at its `hashes.txt`.

## 1. Why the reference is retaken

v13 fix 4 changed four listed files (`check-step-v13.py`, `run-step-v13.sh`, `selftest-v13.sh`, `README.md`), so the
v13 list moved from `62c97c31...` (kept as `v13/work/list-62c97c31.txt`) to
**`0e8f460762221b38593b051163630d8f19162541ce644280be80db371489559a`**. Under spec 6.1 and 87a, a new list needs the
self-test again before the next gated step. Every reference folder RB-4 took ran under the old list.

What the fix changes in the reference's answers:

| Step | Taken under 62c97c31 | Under the new list |
|---|---|---|
| b | ref-b rc 5: the codes aid built inside the archived tree, `NU1015`; no answer | the aid is built in `$BUILD/.aid-<label>/codes-aid`; step b can answer for the first time |
| c | ref-c and refv-c rc 10: 45 `REFSTOP` keys whose every result passed; `c-35c` with 14 twin keys (7566 rows) | no `REFSTOP` and no `c-35c` expected. Checked on a scratch copy of ref-c's real trx with the fixed check-step: `REFERENCE c rows=7552`, `REFSTOP` 0, rc 0, `rows.tsv` byte-identical to ref-c's (`94df923a...`); refv-c's taking against it: stop 0 (the pre-fix copy: stop 1216) |
| a, d, e | rc 0 | the same rows expected (the fix touches no row of theirs: the sorted outcome list and the escaped keys apply to test rows only, and these steps' keys hold no backslash: 0 in ref/a, ref/d and the three ref/e `rows.tsv`, checked) |

**Recommended: retake every reference step fresh under the new list: all seven `ref-*` and all seven `refv-*`.**

- The reference is one set of folders that every commit is compared on (spec 3). A set split between two lists would
  need a reading the spec does not give.
- ref-c's `check-step.txt` holds 45 `REFSTOP` lines and a `REFERENCE-35C ... RB-4 stops to the owner` line. Under spec 3
  that is a stop, and the folder cannot be read as "every test passes" without rewriting a hashed file. Only a fresh
  taking removes it.
- ref-b has no answer at all.
- refv-d was cut off by the restart. No retake exists yet for b or for the three e steps.

**On the number of `refv-*` steps.** The brief recommends "the six `refv-*`". The plan recommends seven. The six were
set by the DEPARTURE of 2026-12-12T00:03:32Z, which left out refv-b because ref-b "gave no reference answer (rc 5 ... a
v13 defect that would fail the retake the same way)". Fix 4 ends that reason, and spec 3 retakes each reference step
(N-13). Keeping six would need a new DEPARTURE line at the time with that reason gone.

*Not taken:*
- Retaking b and c only. This saves about 2.6 h of machine time per set, but mixes lists and keeps ref-c's stop lines.
- Reading ref-c's REFSTOPs away by hand. That would rewrite a hashed record.

## 2. The old folders: kept as a dated record under a name no script writes

Spec 1.2 item 9 and wrap refuse a non-empty `<out>`, and run-step refuses an existing `<out>-35c` (rc 3). So `$REF/c-35c`
and every filled `$REF/<step>` block a fresh taking. N-17 forbids removing anything under `$S`. So the old set is
**moved, unchanged**, out of the configured names:

- `$S/ref` → `$S/ref-list62c97c31-20261212`
- `$S/ref-verify` → `$S/ref-verify-list62c97c31-20261212` (this holds `a`, `c`, `c-35c` and `d.interrupted-20261212T081129Z`)

These names lie outside `CONFINE_ROOTS`. A sibling of a root, such as `$S/ref-x`, is refused by every script's
confinement (self-test 17m), so no v13 script can write there. The steps, in this order, all between runs:

1. Re-entry checks:
   - `gated.txt` reads `none`;
   - `live()` is empty;
   - `$BUILD` and `$SUITE` are absent;
   - `sha256sum -c hashes.txt` passes in every folder of both trees.
2. A file list with sums, `b1/work-rb4/ref-list62c97c31-files.sha256`, with its own sum logged.
3. A **DEPARTURE** line written before the event, through `dep`. The spec says nothing on retiring a reference set taken
   under a superseded list. The move keeps every byte, and N-17 forbids removal, not a move.
4. `mv -T` of each tree on the same file system, then `sha256sum -c` of the file list again.
5. A line in the RB-4 actions log mapping old paths to new ones. The records, the interim report and the actions logs
   quote the old paths.

*Not taken:*
- Removal, which N-17 forbids.
- New output names for the retake. Spec 3 fixes `$REF/<step>` and `$REF-verify/<step>`, and the labels `ref-<step>` and
  `refv-<step>`.

## 3. Preconditions before the first retake (the session's)

1. **Review and verify fix 4.** Earlier fix rounds each had a verifier. The verifier can rerun
   `v13/work/fix4-harness/mk.sh` and `demo-prefix.sh`.
2. **Record the new list** `0e8f4607...` in the records and the backup (86a). The session does this; fix 4 recorded
   nothing.
3. **Take the whole self-test** with `B1_LIST_SHA256=0e8f4607...` (87a). Name its transcript
   `v13/selftest/selftest-v13-0e8f4607.out`, list it in the cont list, and keep the listed `selftest-v13.out` as it is.
   Fix 4 ran only a confined part of the self-test (47 passed, 0 failed; section 22: 35 of 35). The whole self-test
   calls `launch-v13.sh` and `run-v13.sh` in self-test mode, and this brief forbade any such call.
4. **The dotnet smoke.** Recommended: smoke-2 stands. Fix 4 changes neither `lib-v13.sh` `dotnet_env`, nor `run-v13.sh`,
   nor `wrap-v13.sh`. ref-b's first build under the new list is the first real build of the codes aid outside the tree.
   Its restore downloads `Broiler.ECMAScript.Frontend` 0.1.0-preview.13 and `Broiler.Unicode.Generation` 0.1.0-preview.6.
   - Neither package is in `/root/.nuget/packages` (checked by name). Both are listed on nuget.org (checked
     2026-12-12).
   - The restore goes through the user-level NuGet configuration (nuget.org only) and the proxy, the allowed restore
     of 7.1.
   - *Not taken:* a smoke-3. It would build Broiler.JS again and prove nothing about the aid.
5. **Section 2's move**, with its DEPARTURE line.
6. **The RB-4 row in `running-stages.txt`** again, and the re-entry checks of RB-4-actions.log L10:
   - floors;
   - `/dev/shm` at or above `SHM_SUITE_NEED_MIB`;
   - pins (`--pin-check` with the new list);
   - `cont-check`.
7. **The inputs stay as they are.** `B1_PROBES` (`b1/inputs/b1probes-86`), `B1_SNIPPETS` (`b1/inputs/snippets-d-82`)
   and 93a's step-c list were in a cont list recorded before RB-4's first `lock ref-* HELD`
   (`gate.log`, 2026-12-11T21:15:15Z, ref-a). That line stays the first HELD, so prestart's and run-step's 89a and 93a
   checks pass again for the retakes. A changed or new input set would be refused, because it would be listed after
   that line. This is why option 3 of Q-155-62 needs a v13 change.

## 4. Order, labels and time

One locked run at a time, through `launch-v13.sh`, with `B1_STAGE=RB-4`, the same `B1_PROBES` and `B1_SNIPPETS`, and
`A3_*` unset. Run a V13CHECK before each, and `cleanup-v13.sh` after each.

| # | Label | Out | Last wall (62c97c31) | Expected |
|---|---|---|---|---|
| 1 | ref-a | `$REF/a` | 252 s | rows 213926, `f9da941c...` |
| 2 | ref-b | `$REF/b` | (209 s to the failed build) | first answer; the aid restores 2 new packages; disk peak was 2196 MiB at the failed double build |
| 3 | ref-c | `$REF/c` | 232 s | rows 7552, `94df923a...`, no REFSTOP, no c-35c |
| 4 | ref-d | `$REF/d` | 2863 s | rows 111716, `5f04ee36...`; 11 REFDIFF; FLAG (Q-155-62) |
| 5-7 | ref-e-eval-neg, ref-e-annexb-neg, ref-e-class-neg | `$REF/e-*` | 516 s, 1516 s, 4008 s | `E_POP_*` populations |
| 8 | check-ref facts (by hand) | `b1/notes` | - | `RESULT OK` |
| 9-15 | refv-a ... refv-e-class-neg (b included) | `$REF-verify/<step>` | as above | rows equal to the `ref-*` rows |
| 16 | `check-ref-v13.py retake`, then `$REF/MANIFEST.sha256` and one cont batch (spec 3) | - | - | every step equal |

About 2.8 h per set (step b estimated at 10 minutes; its build failed before), so 5.5 to 6 h for both sets with cleanups. The labels repeat RB-4's earlier ones. `gate.log` and
`runs.tsv` will then hold two rows per label, told apart by time. The 89a and 93a checks read only the first `ref-*`
HELD line. `CONSUMPTION_MIB` (spec 4.6) stays the session's decision and is best set from the new set's peaks. ref-b's
complete build will give the step-b figure that RB-4 could not measure.

**Conditional questions after the retake.**
- **"Reference step b or c"** should no longer fire for step c. It still fires if any result truly fails.
- **"A B-1 probe that DIFFs at the reference"** fires again at ref-d, as Q-155-62 below. It blocks commit 1's step d
  only, not the retakes.

## 5. Q-155-62 (drafted; NEXT_Q; asked before RB-5a)

**Why it fires.** ref-d recorded 11 `REFDIFF` lines (`REFERENCE-B1PROBES d match=75 diff=11 noread=0`).

The design text supports reading **9** of them as probes that commit 1 moves to their manifest answers:
- `design-1-1c.md` 8.1 step d says each new B-1 probe MATCHes its manifest "from commit 1 on", and names the V046-kind
  probes `de3-indirect-nested-direct`, `de3-function-indirect-inner-conflict` and `msg-ea0007-indirect-let`.
- The manifest's "required by" column ties each of the five `ff6-*` DIFFs to design-1-1c 3.3 row FF6 (InFunction for a
  field initialiser, a static block, a plain function and a static field's key).
- It ties `msg-ea0007-function-block` to 3.6's moved EA0007 text.

So the question covers the **2** probes that commit 1's design does not move:

| Probe | Reference answer | Manifest (node v22) | Design text |
|---|---|---|---|
| `ff2-arrow-destructured` | `undefined` | `5` | No design moves it. It is a guard for design-2 2.3 risks 1 and 2 (commit 2's FunctionFacts refactor must not move it). |
| `blockargs-arrow-non-simple-after` | `THROWS TypeError: undefined is not a function` | `"function\|fn"` | Only design-3a moves it, at 3a: "a DIFF at the reference and at commits 1, 1a and 2" (`rb2b/design-3a.md` L655, L929-934, L1026). |

Under 99a, both would stop commit 1's step d, and `ff2-arrow-destructured` would stop every later step d too.
`RB-4-actions.log` L153 says `blockargs-arrow-non-simple-after` is moved by no redo design. That is corrected in
`RB-4-interim-report.md` section 3.

**In AskUserQuestion form** (question 851 characters; header 11; single choice):

```json
{
  "question": "SJL-15.5 (Q-155-62): RB-4's reference at 783e5759 recorded two B-1 probes that DIFF from their hashed manifest (node v22) and that commit 1's design does not move: ff2-arrow-destructured answers undefined (manifest 5; a guard for design-2 2.3 risks 1-2, which no redo design moves) and blockargs-arrow-non-simple-after answers THROWS TypeError: undefined is not a function (manifest \"function|fn\"; design-3a moves it at 3a only). The reference recorded both without stopping, as the session read your 99a there. Under 99a a DIFF stops the step, so commit 1's step d would stop on both, and every later step d on ff2. The other 9 reference DIFFs are probes commit 1's design moves (design-1-1c 3.3, 3.6, 8.1). Seen before writing: ref-d's probes-b1.txt, the manifest rows, design-2 2.3, design-3a L655 and L929-934. How should these two probes be read?",
  "header": "Probe DIFFs",
  "multiSelect": false,
  "options": [
    {"label": "Reference until designed (Recommended)", "description": "A dated text written before RB-5a reads ff2-arrow-destructured at every commit against the reference's answer, and blockargs-arrow-non-simple-after against it until 3a and against its manifest from 3a; any other move stops; both DIFFs stay recorded. Departs from 99a for these two probes only."},
    {"label": "Stop as 99a reads", "description": "Nothing changes: commit 1's step d stops on both and comes to you as Q-155-7 with their answers; ff2-arrow-destructured would stop every later step d the same way."},
    {"label": "Drop both from the set", "description": "A new B-1 probe set without the two, hashed before the retaken reference. Departs from 89a (hashed before any run: RB-4's first HELD has passed) and needs a v13 change, since prestart refuses a set listed after it."}
  ]
}
```

**Blocks:** commit 1's step d (RB-5a), and through `ff2-arrow-destructured` every later commit's step d. It does not
block RB-4's retakes, or commit 1's steps a to c and e.

**Recommendation basis.** RB-1b's draft recommended "Stop as 99a reads". This draft recommends the first option instead.
For `ff2-arrow-destructured`, "stop as 99a reads" would stop every commit's step d on a probe that no design is meant to
move. Reading it against the reference keeps its purpose as a guard (any move of it stops). For
`blockargs-arrow-non-simple-after`, reading it against the reference until 3a, and against the manifest from 3a,
follows design-3a's own prediction. If the owner prefers 99a's letter, option 2 costs one Q-155-7 stop at commit 1's
step d, and one more at each later step d for `ff2-arrow-destructured`.

**If the retaken ref-d differs.** Q-155-62 should be asked only after the retaken ref-d. If that run shows a different
DIFF set, the question is redrafted from the new `probes-b1.txt`. If it shows the same 11, the text above stands.
