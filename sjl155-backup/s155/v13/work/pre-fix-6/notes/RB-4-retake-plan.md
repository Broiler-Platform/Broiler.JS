# RB-4 retake plan after v13 fix 5 (answers 105a and 106a; session readings (xix) to (xxii))

SJL-15.5 B-1 redo, stage RB-4: the reference runs at `783e57592d09ac4410a169de6300fb8b7c9e7400`, retaken whole.
Rewritten 2026-12-12T09:21Z (machine clock) by v13 fix 5, between runs. Fix 4's text of this plan (with the drafted
Q-155-62, since answered 105a) is kept as `v13/work/pre-fix-5/RB-4-retake-plan.md`.
**Launched by this round: nothing.** No gated run, no smoke, no push. The self-test's own fake-mode calls of
`launch-v13.sh` and `run-v13.sh` ran under reading (xix). The one change on disk outside v13 and the notes is section 2's
move of the first taking's trees, which reading (xxii) directs.

Sources:
- the records' end: answers 105a and 106a, readings (xix) to (xxii);
- `s155/rb4-recovery-report.md`;
- `b1/notes/RB-4-actions.log`, `RB-4-recovery-actions.log`, `v13-fix5-actions.log`;
- `v13/spec-v13.md` sections 2.6, 3, 4.4, 4.6 and 8 (N-13, N-17, N-28, N-31, N-32, N-33);
- `v13/scripts/README.md`;
- `b1/logs-v13/gate.log`.

## 1. Why RB-4 is retaken, and under which list

Every folder of RB-4's first taking (2026-12-11T21:15Z to 2026-12-12T00:54Z) ran under the list `62c97c31`. Since then:
- v13 fix 4 corrected two v13 defects that taking showed: ref-b's codes aid (N-32) and ref-c's repeated theory names and
  key escaping (N-31). It gave the list `0e8f4607`.
- v13 fix 5 adds answer 105a's per-probe reading at a commit's step d. It gives the list
  **`b35620e6b3db1804ef22e3472fd3d0ed9a7fd7c90d1ab53f5d1470b322b31dbc`**. The old list is kept as
  `v13/work/list-0e8f4607.txt`.

Reading (xxii): "the first taking's ref and ref-verify folders are kept under dated names as a record and are not the
baseline; RB-4 is retaken whole (seven ref-* and six refv-*, refv-b included) under the final list". The final list is
`b35620e6`, unless review of fix 5 changes a listed file. In that case the list is rebuilt, and the self-test is taken
again before the first retake (87a).

Fix 5 changes no step's rows:
- 105a's list is read only at a commit's step d, never at the reference.
- prestart's new check applies only to a launch whose commit is not `REF_BASE`.
- Every `ref-*`, `refv-*` and `smoke-*` launch takes `REF_BASE`.

So the retaken reference's rows are expected exactly as fix 4's plan expected them (section 4's table).

**Count of the `refv-*` steps.** Reading (xxii) says "six refv-*, refv-b included". Taking every reference step again
(spec 3, N-13) gives **seven**: refv-a, refv-b, refv-c, refv-d, refv-e-eval-neg, refv-e-annexb-neg and refv-e-class-neg.

**Recommended: take all seven.** The session should confirm which reading it meant before refv-a. If only six are
meant, the step left out needs a DEPARTURE line at the time, naming it and the reason.

## 2. The first taking's folders: kept under dated names (done by this round)

Reading (xxii) directs the move; fix 4's plan section 2 gave the steps. Each step below was logged in
`b1/notes/v13-fix5-actions.log`.

1. **Re-entry checks** (09:07:53Z):
   - `gated.txt` read `none`;
   - `live()` was empty;
   - `$BUILD`, `$SUITE` and `$WT` were absent;
   - `sha256sum -c hashes.txt` passed in all 11 step folders of both trees;
   - `d.interrupted-20261212T081129Z` checked against `b1/work-rb4/refv-d-interrupted-files.sha256`.
2. **File lists**, relative to each tree's root:
   - `b1/work-rb4/ref-list62c97c31-files.sha256` (280 files);
   - `b1/work-rb4/ref-verify-list62c97c31-files.sha256` (91 files).
3. **A DEPARTURE line**, written through `dep` before the event (event 2026-12-12T09:09:28Z, `actions-v13.log`). The
   spec says nothing on retiring a reference set taken under a superseded list, and N-17 forbids removal, not a move.
4. **The move**, at 09:09:36Z, after the event time, with `mv -T` on the same file system:
   - `$S/ref` → **`$S/ref-list62c97c31-20261212`**;
   - `$S/ref-verify` → **`$S/ref-verify-list62c97c31-20261212`**.

   Both file lists check after the move. `$S/ref` and `$S/ref-verify` are now absent. `wrap-v13.sh` creates
   `$REF/<step>` at the first retake.
5. **Notes:**
   - `KEPT-NOTE.txt` at each tree's root. It sits outside every step folder's `hashes.txt` and states that the tree is a
     record, not a baseline.
   - One path-map line appended to `RB-4-actions.log`: `ref/<x>` reads `ref-list62c97c31-20261212/<x>`, and
     `ref-verify/<x>` reads `ref-verify-list62c97c31-20261212/<x>`.

**These folders are records, not inputs.**
- They lie outside `CONFINE_ROOTS`, so no v13 script writes there, and none reads them.
- No cont-list entry points under them (checked: 0 entries under `s155/ref`).
- The one use of their contents after the move is the 105a dated text. It records the first taking's answers of the two
  probes from `ref-list62c97c31-20261212/d/probes-b1.txt` (`393ae692...`), as what was seen.
- The scripts compare each commit with the **retaken** `$REF/d`.

## 3. Preconditions before the first retake (the session's)

1. **Review and verify fix 5.** The checks to rerun are:
   - `selftest-v13.sh` section 23 (67 cases);
   - `v13/work/fix5-harness/demo-realdata.out`: check-step on a copy of the kept first-taking ref-d, read as commits 1, 2
     and 3a. Without the list it gives 11 STOPs. With the list it gives 9 at commits 1 and 2 (the nine probes commit 1's
     design moves), with INFO lines for 105a's two probes; at 3a it gives 10, with blockargs back under 99a.
2. **Record the list** `b35620e6...` in the records and in the backup (86a).
3. **The self-test for the list.** This round took the whole self-test with `B1_LIST_SHA256=b35620e6...`:
   - 633 passed, 0 failed (the 566 of `0e8f4607` plus section 23's 67);
   - transcript `v13/selftest/selftest-v13-b35620e6.out` (`8a629b77...`), run folder `run-20261212T091902Z-3425`.

   Its launch and run calls are fake-mode, as reading (xix) allows. Recording it as 87a's self-test is the session's
   decision. The listed `selftest-v13.out` was restored to `8e162b49`.
4. **One cont batch before the retake**, recorded by the retake's first launch. It holds:
   - the transcript above;
   - 105a's dated text `b1/notes/dated/dated-2026-12-12-b1probes-reference.md`;
   - its list `b1/notes/dated/b1probe-ref-2026-12-12.tsv` (`B1REF_LIST`; `b1ref-check` OK by hand after a V13CHECK of
     check-step).

   This is (1) of the brief: the list is listed before RB-4's retake. The scripts need it only before the first launch
   of a commit: prestart refuses a commit's launch without it, and run-step refuses a commit's step d unless it was
   recorded by the first such launch. The retake's `ref-*` and `refv-*` launches do not need it.
5. **Smoke-3: recommended yes.** Take it under the new list before ref-a, as RB-3's smoke for the final list. The
   reasons:
   - Reading (xviii) ties the smoke to the list RB-4 runs under, and smoke-2 ran under `62c97c31`.
   - The container restarted since smoke-2 (2026-12-12T08:08Z). A smoke proves the restored machine (SDK, NuGet restore
     through the proxy, the cleared dotnet environment) before about six hours of locked runs.

   Its form: smoke-2's command (`b1/notes/smoke-2-command.txt`, listed) with the label `smoke-3` and the output
   `$S/b1/smoke-3`. Write it as `b1/notes/smoke-3-command.txt`, list it in section 3 item 4's batch, and launch it
   through `run-v13.sh` and `wrap-v13.sh` as smoke-2 was.

   *Option for the session, not taken here:* add to smoke-3 the codes aid's restore and build outside any tree (as
   run-step's step b now does in `$BUILD/.aid-<label>`). It would show before ref-a whether the aid's two new packages
   restore. Under reading (xxi), a ref-b failure stops RB-4.

   *Not taken:* letting smoke-2 stand. Fix 4's plan recommended that, but (xviii) and the restart weigh against it.
6. **The RB-4 row** in `running-stages.txt` again, and the re-entry checks of `RB-4-actions.log` L10:
   - floors, and `/dev/shm` at or above `SHM_SUITE_NEED_MIB`;
   - `launch-v13.sh --pin-check` with `b35620e6`. It notes "no reference manifest yet", since `$REF` is absent;
   - `cont-check`.
7. **The inputs stay as they are.** These are `B1_PROBES` (`b1/inputs/b1probes-86`), `B1_SNIPPETS`
   (`b1/inputs/snippets-d-82`) and 93a's step-c list. RB-4's first `lock ref-* HELD` (`gate.log`, 2026-12-11T21:15:15Z)
   stays the first HELD, so the 89a and 93a checks pass again.

## 4. Order, labels and time

Each step is one locked run through `launch-v13.sh`, with `B1_STAGE=RB-4`, the same `B1_PROBES` and `B1_SNIPPETS`, and
`A3_*` unset. Before each, run a V13CHECK of the scripts called by hand. After each, run `cleanup-v13.sh`.

The labels repeat the first taking's, so `gate.log`, `runs.tsv` and `launch-events.log` hold two rows per label, told
apart by time. The session's wait reads the `exit <label>` line after the **new** `start` line (review nit N5).

| # | Label | Out | Last wall | Expected |
|---|---|---|---|---|
| 0 | smoke-3 (recommended) | `$S/b1/smoke-3` | 86 s (smoke-2) | rc 0 for version, build and shutdown, under `b35620e6` |
| 1 | ref-a | `$REF/a` | 252 s | rows 213926, `f9da941c...` |
| 2 | ref-b | `$REF/b` | (209 s to the failed build) | first answer: the aid built in `$BUILD/.aid-ref-b`, 2 packages restored; **any rc other than 0: stop, section 5** |
| 3 | ref-c | `$REF/c` | 232 s | rows 7552, `94df923a...`; no `REFSTOP`, no `c-35c` |
| 4 | ref-d | `$REF/d` | 2863 s | rows 111716, `5f04ee36...`; 11 `REFDIFF` and the `FLAG` (recorded; 105a's two among them) |
| 5-7 | ref-e-eval-neg, ref-e-annexb-neg, ref-e-class-neg | `$REF/e-*` | 516 s, 1516 s, 4008 s | the `E_POP_*` populations |
| 8 | check-ref facts (by hand, after a V13CHECK) | `b1/notes` | - | `RESULT OK` |
| 9-15 | refv-a, **refv-b**, refv-c, refv-d, refv-e-eval-neg, refv-e-annexb-neg, refv-e-class-neg | `$REF-verify/<step>` | as above | rows equal to the `ref-*` rows |
| 16 | `check-ref-v13.py retake`, then `$REF/MANIFEST.sha256` and one cont batch (spec 3) | - | - | every step equal |

One set takes about 2.8 h (step b estimated at 10 minutes), so the two sets with the smoke and cleanups take 5.5 to
6 h. `CONSUMPTION_MIB` (spec 4.6) stays the session's decision. The complete ref-b gives the step-b figure.

## 5. If a step fails (reading (xxi))

- **ref-b ending with any rc other than 0 stops RB-4.** This covers 5 (the build failed twice), 6, 2 (a parent folder
  holding a build file), 91, and 10 (a part D test not passing at the reference, which also fires NEXT_Q (reference step
  b or c)). RB-4 stops to the session **before launching anything more**: no ref-c to ref-e, and no refv-*. The session
  runs `cleanup-v13.sh`, keeps `$REF/b` as it was written, and brings the case to the session with the step's
  `run-step.log`, `build.out.txt` and `env.txt`.

  *Not taken:* going on with c to e as at the first taking (reading (xxi)).
- **smoke-3 failing** stops before ref-a, the same way.
- **Any other reference step** stops as spec 3 says:
  - a step-c test not passing: `REFSTOP`, the 35c rerun, then the owner;
  - a run failure: 35c, then a stop.
- **A container restart** is recovered between runs as after the first taking: `gated.txt` by a DEPARTURE line, and a
  partial folder moved and noted, never removed.

## 6. After the retake

- **NEXT_Q (reference step b or c)** should fire only if a result truly fails (N-31).
- **105a's two probes.** NEXT_Q (a B-1 probe that DIFFs at the reference) is answered by 105a for
  `ff2-arrow-destructured` and `blockargs-arrow-non-simple-after`. The other nine are probes commit 1's design moves.

  The retaken ref-d should give the first taking's 11 DIFFs. If it gives a different DIFF set, or answers either of
  105a's two probes otherwise than the dated text records (`undefined`; `THROWS TypeError: undefined is not a
  function`), bring it to the session before commit 1. The scripts would compare each commit with the new answer, and
  the dated text does not admit it by itself (README R-31).
- **Answer 106a** (outcome counts per name) is fix 4's N-31 as it stands. Fix 5 changes nothing there.

## 7. Open items for the session (not changed by fix 5)

- **`devcheck-v13.py`'s development-check rule.** Spec 5.1 says "B-1 probes MATCH", so `CLEAN` needs every B-1 probe
  MATCH and none DIFF. It does not read 105a's list. Commit 1's development checks would report
  `ff2-arrow-destructured` and `blockargs-arrow-non-simple-after` as DIFF and be NOT CLEAN, at every commit for the
  first and until 3a for the second, even where step d reads them against the reference.

  The brief limited fix 5 to step d, so devcheck is unchanged. The session should decide, before commit 1's first
  development check, between:
  - a devcheck reading of the list, in a further v13 fix;
  - a session reading.
- **The `refv-*` count** (section 1).
- **`CONSUMPTION_MIB`** (spec 4.6).
