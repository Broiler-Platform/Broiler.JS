# RB-4 retake plan after v13 fix 6 (answers 105a and 106a; session readings (xix) to (xxii), (xxii) as corrected)

SJL-15.5 B-1 redo, stage RB-4: the reference runs at `783e57592d09ac4410a169de6300fb8b7c9e7400`, retaken whole.
Rewritten 2026-12-12T09:56Z (machine clock) by v13 fix 6, between runs. Fix 5's text of this plan is kept as
`v13/work/pre-fix-6/notes/RB-4-retake-plan.md`, and fix 4's as `v13/work/pre-fix-5/RB-4-retake-plan.md`.
**Launched by this round: nothing.** No gated run, no smoke, no push. The self-test's own fake-mode calls of
`launch-v13.sh` and `run-v13.sh` ran under reading (xix).

Sources:
- the records' end: answers 105a and 106a, readings (xix) to (xxii); the session's correction of (xxii) (seven `refv-*`
  steps, refv-b included);
- `s155/v13-fix5-report.md` (fix 5, its self-test step, its review and the verifier's five problems);
- `s155/rb4-recovery-report.md`;
- `b1/notes/RB-4-actions.log`, `RB-4-recovery-actions.log`, `v13-fix5-actions.log`, `v13-fix6-actions.log`;
- `v13/spec-v13.md` sections 2.6, 3, 4.4, 4.6, 5.1 and 8 (N-13, N-17, N-28, N-31 to N-34);
- `v13/scripts/README.md`;
- `b1/logs-v13/gate.log`.

## 1. Why RB-4 is retaken, and under which list

Every folder of RB-4's first taking (2026-12-11T21:15Z to 2026-12-12T00:54Z) ran under the list `62c97c31`. Since then:
- v13 fix 4 corrected ref-b's codes aid (N-32) and ref-c's repeated theory names and key escaping (N-31): list `0e8f4607`.
- v13 fix 5 added answer 105a's per-probe reading at a commit's step d (N-33): list `b35620e6`.
- v13 fix 6 (fix 5's review) makes the development checks read 105a's list as step d does, adds `check-ref-v13.py facts`'
  REF105A check of the retaken reference's two answers, and holds `check-ref`'s `--ref`/`--verify` to the real `$S/ref`
  and `$S/ref-verify` (N-34). It gives the list
  **`8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c`**. The old list is kept as
  `v13/work/list-b35620e6.txt`.

Reading (xxii), as the session now corrects it: "the first taking's ref and ref-verify folders are kept under dated names
as a record and are not the baseline; RB-4 is retaken whole (seven `ref-*` and **seven** `refv-*`, refv-b included) under
the final list". The final list is `8c9058dd`, unless review of fix 6 changes a listed file; then the list is rebuilt and
the self-test taken again before the first retake (87a).

Fixes 5 and 6 change no step's rows:
- 105a's list is read only at a commit's step d and in the development checks, never at the reference.
- prestart's 105a check applies only to a launch whose commit is not `REF_BASE`.
- Every `ref-*`, `refv-*` and `smoke-*` launch takes `REF_BASE`.
- The REF105A check is in `check-ref-v13.py facts`, which reads the reference after its steps; it writes nothing into
  `$REF`.

So the retaken reference's rows are expected exactly as fix 4's plan expected them (section 4's table).

## 2. The first taking's folders: kept under dated names (done by fix 5)

Reading (xxii) directed the move; fix 5 took it at 09:09:36Z after its DEPARTURE line (event 09:09:28Z), logged in
`b1/notes/v13-fix5-actions.log`:
- `$S/ref` → **`$S/ref-list62c97c31-20261212`**; `$S/ref-verify` → **`$S/ref-verify-list62c97c31-20261212`**;
- file lists `b1/work-rb4/ref-list62c97c31-files.sha256` (280 files) and `ref-verify-list62c97c31-files.sha256` (91);
- a `KEPT-NOTE.txt` at each root, and a path-map line in `RB-4-actions.log`.

**These folders are records, not inputs.** They lie outside `CONFINE_ROOTS`; no v13 script writes there. Since fix 6,
`devcheck-v13.py --ref` and `check-ref-v13.py --ref`/`--verify` refuse them (rc 2). The one use of their contents is the
dated text's and the recorded file's record of the first taking's two answers. The scripts compare each commit with the
**retaken** `$REF/d`.

## 3. Preconditions before the first retake (the session's)

1. **Review and verify fix 6.** The checks to rerun are `selftest-v13.sh` section 24 (56 cases) and
   `v13/work/fix6-harness/demo-realdata.out` (devcheck and facts on copies of the kept first-taking data).
2. **Record the list** `8c9058dd...` in the records and in the backup (86a).
3. **The self-test for the list** (README step 6, 87a). The self-test listed so far is fix 5's step-6 transcript
   `v13/selftest/selftest-v13-b35620e6-step6.out` (`1501e39001ed336417fc0fcb61362fb4514a463a008b512b346df0048d03155d`,
   run folder `run-20261212T092358Z-5865`, 633 passed, 0 failed), listed in the cont batch of 09:25:29Z. It is the pass
   for `b35620e6`, which fix 6 supersedes, so it does not stand for the retake. (Fix 5's own run,
   `selftest-v13-b35620e6.out`, `8a629b77...`, was never listed.)

   Fix 6 took the whole self-test once for `8c9058dd` as the fixer's check: 689 passed, 0 failed, transcript
   `v13/selftest/selftest-v13-8c9058dd-fix6.out` (`ba3d78371fb195f387b56737e2c433cc67b4accf1bfa4a3011ff52dd862fd84d`, run
   folder `run-20261212T095338Z-3221`), not listed. The session takes step 6 for `8c9058dd` under a new transcript name
   (for example `selftest-v13-8c9058dd-step6.out`), side-copying and restoring the listed `selftest-v13.out`
   (`8e162b49`) as fix 5's step did.
4. **One cont batch before the retake**, recorded by the retake's first launch. It holds:
   - the step-6 transcript of item 3;
   - 105a's corrected dated text `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md`
     (`4ec37f472cc5fca019dfa550fb95101fa080e0b7e5b241b925ed371408ac0987`);
   - the recorded-answers file `b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv` (`B1REF_RECORDED`,
     `7bd1ef16875c30675de7d69079014c159badb799765702eb57529825e7dba272`).

   Already listed (09:25:29Z) and unchanged: the superseded dated text `dated-2026-12-12-b1probes-reference.md`
   (`0a3374c5...`, kept as the record of what was logged first) and the companion list `b1probe-ref-2026-12-12.tsv`
   (`B1REF_LIST`, `adc48e87...`), which does not move. The REF105A check needs the recorded file listed before check-ref
   facts (row 8); the scripts need `B1REF_LIST` only before the first launch of a commit.
5. **Smoke-3: recommended yes.** Take it under the new list before ref-a, as RB-3's smoke for the final list:
   - reading (xviii) ties the smoke to the list RB-4 runs under, and smoke-2 ran under `62c97c31`;
   - the container restarted since smoke-2 (2026-12-12T08:08Z); a smoke proves the restored machine (SDK, NuGet restore
     through the proxy, the cleared dotnet environment) before about six hours of locked runs.

   Its form: smoke-2's command (`b1/notes/smoke-2-command.txt`, listed) with the label `smoke-3` and the output
   `$S/b1/smoke-3`. Write it as `b1/notes/smoke-3-command.txt`, list it in item 4's batch, and launch it through
   `run-v13.sh` and `wrap-v13.sh` as smoke-2 was.

   *Option for the session, not taken here:* add to smoke-3 the codes aid's restore and build outside any tree (as
   run-step's step b does in `$BUILD/.aid-<label>`). *Not taken:* letting smoke-2 stand ((xviii) and the restart).
6. **The RB-4 row** in `running-stages.txt` again, and the re-entry checks of `RB-4-actions.log` L10:
   - floors, and `/dev/shm` at or above `SHM_SUITE_NEED_MIB`;
   - `launch-v13.sh --pin-check` with `8c9058dd`. It notes "no reference manifest yet", since `$REF` is absent;
   - `cont-check`.
7. **The inputs stay as they are**: `B1_PROBES` (`b1/inputs/b1probes-86`), `B1_SNIPPETS` (`b1/inputs/snippets-d-82`) and
   93a's step-c list. RB-4's first `lock ref-* HELD` (`gate.log`, 2026-12-11T21:15:15Z) stays the first HELD, so the 89a
   and 93a checks pass again.

## 4. Order, labels and time

Each step is one locked run through `launch-v13.sh`, with `B1_STAGE=RB-4`, the same `B1_PROBES` and `B1_SNIPPETS`, and
`A3_*` unset. Before each by-hand call, a V13CHECK of the script called. After each run, `cleanup-v13.sh`.

The labels repeat the first taking's, so `gate.log`, `runs.tsv` and `launch-events.log` hold two rows per label, told
apart by time. The session's wait reads the `exit <label>` line after the **new** `start` line.

| # | Label | Out | Last wall | Expected |
|---|---|---|---|---|
| 0 | smoke-3 (recommended) | `$S/b1/smoke-3` | 86 s (smoke-2) | rc 0 for version, build and shutdown, under `8c9058dd` |
| 1 | ref-a | `$REF/a` | 252 s | rows 213926, `f9da941c...` |
| 2 | ref-b | `$REF/b` | (209 s to the failed build) | first answer: the aid built in `$BUILD/.aid-ref-b`, 2 packages restored; **any rc other than 0: stop, section 5** |
| 3 | ref-c | `$REF/c` | 232 s | rows 7552, `94df923a...`; no `REFSTOP`, no `c-35c` |
| 4 | ref-d | `$REF/d` | 2863 s | rows 111716, `5f04ee36...`; 11 `REFDIFF` and the `FLAG` (recorded; 105a's two among them) |
| 5-7 | ref-e-eval-neg, ref-e-annexb-neg, ref-e-class-neg | `$REF/e-*` | 516 s, 1516 s, 4008 s | the `E_POP_*` populations |
| 8 | check-ref facts (by hand; command below) | `b1/notes/RB-4-retake-check-ref-facts.txt` | - | `RESULT OK`, with two `OK ... REF105A` lines; **a `REF105A-DIFF` (rc 10) stops RB-4, section 6** |
| 9-15 | refv-a, refv-b, refv-c, refv-d, refv-e-eval-neg, refv-e-annexb-neg, refv-e-class-neg (seven: reading (xxii) as corrected) | `$REF-verify/<step>` | as above | rows equal to the `ref-*` rows |
| 16 | check-ref retake (by hand; command below), then `$REF/MANIFEST.sha256` and one cont batch (spec 3) | `b1/notes/RB-4-retake-refv-compare.txt` | - | `RETAKE EQUAL` |

**Row 8, check-ref facts** (between runs, after ref-e-class-neg's `exit` line and cleanup; nothing gated on):

```bash
S=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155
V13=$S/v13
REF=$S/ref
export B1_LIST_SHA256=8c9058ddcbef490a57ff367387e7a5033ca0a3f4ac942888e09483e8d1d5f51c
bash "$V13/scripts/lib-v13.sh" v13c "$V13/scripts/check-ref-v13.py"
bash "$V13/scripts/lib-v13.sh" hc "$S/b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv"
bash "$V13/scripts/lib-v13.sh" clean-env - python3 -I "$V13/scripts/check-ref-v13.py" facts \
  --ref "$REF" --repo /home/user/broiler.js \
  --partc-commit 18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d --ref-base 783e57592d09ac4410a169de6300fb8b7c9e7400 \
  --pop 'e-eval-neg=347 694 6 660:34:0' --pop 'e-annexb-neg=1051 2102 18 1999:99:4' \
  --pop 'e-class-neg=2962 5924 706 5144:747:33' \
  --b1ref-recorded "$S/b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv" \
  --b1ref-probes 'ff2-arrow-destructured blockargs-arrow-non-simple-after' \
  --out "$S/b1/notes/RB-4-retake-check-ref-facts.txt"
```

The `--pop` values are config's `E_POP_*`, and the probes config's `B1REF_PROBES`, written out as the first taking wrote
its facts call (`RB-4-actions.log` L231). `--ref` must be `"$REF"`, the real `$S/ref`: the script refuses any other
folder (`REF-PATH-REFUSED`, rc 2), the kept `$S/ref-list62c97c31-20261212` included. No `--pa-blob`.

**Row 16, check-ref retake** (between runs, after refv-e-class-neg's `exit` line and cleanup):

```bash
bash "$V13/scripts/lib-v13.sh" v13c "$V13/scripts/check-ref-v13.py"
bash "$V13/scripts/lib-v13.sh" clean-env - python3 -I "$V13/scripts/check-ref-v13.py" retake \
  --ref "$REF" --verify "$REF-verify" --out "$S/b1/notes/RB-4-retake-refv-compare.txt"
```

`--verify` must be `"$REF-verify"`, the real `$S/ref-verify` (the kept `$S/ref-verify-list62c97c31-20261212` is refused).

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
- **check-ref facts with rc 10** stops RB-4 before refv-a: a `MISMATCH` line as at the first taking (conditional NEXT_Q
  (reference) or (e-step populations)), or a `REF105A-DIFF` line (section 6).
- **A container restart** is recovered between runs as after the first taking: `gated.txt` by a DEPARTURE line, and a
  partial folder moved and noted, never removed.

## 6. After the reference steps

- **NEXT_Q (reference step b or c)** should fire only if a result truly fails (N-31).
- **105a's two probes, checked mechanically (v13 fix 6).** Row 8's facts compares the retaken `$REF/d`'s answers with
  the recorded file: `ff2-arrow-destructured` `undefined`, `blockargs-arrow-non-simple-after` `THROWS TypeError: undefined
  is not a function`. A difference, or no answer, writes `REF105A-DIFF` and makes facts rc 10: RB-4 stops to the session,
  which brings it to the owner before commit 1 (the dated text: "not read as admitting the new answer by itself"). The
  scripts would otherwise compare every commit with the new answer.
- **The other nine `REFDIFF` probes** are those commit 1's design moves. The retaken ref-d should give the first
  taking's 11 DIFFs; a different DIFF set is brought to the session before RB-5 (N-28's `FLAG`), as at the first taking.
- **Answer 106a** (outcome counts per name) is fix 4's N-31 as it stands.

## 7. From commit 1 (for the session; changed by fix 6)

- **Development checks read 105a's list** (spec 5.1, N-34). At every development check from commit 1, after a V13CHECK of
  `devcheck-v13.py`:

  ```bash
  bash "$V13/scripts/lib-v13.sh" clean-env - python3 -I "$V13/scripts/devcheck-v13.py" \
    --dev "$S/b1/dev/<c>-dev<k>" --expected <expected.tsv> --out "$S/b1/dev/<c>-dev<k>-devcheck.txt" \
    --b1-probes "$S/b1/inputs/b1probes-86" \
    --b1ref-list "$S/b1/notes/dated/b1probe-ref-2026-12-12.tsv" --b1ref-order '1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g' \
    --b1ref-probes 'ff2-arrow-destructured blockargs-arrow-non-simple-after' --commit-id <c> --ref "$REF/d"
  ```

  `ff2-arrow-destructured` (every commit) and `blockargs-arrow-non-simple-after` (commits 1 to 2) then count as `EQUAL`
  when they keep the retaken reference's answers, and are NOT CLEAN on any move. Without these options devcheck keeps
  its earlier rule (every probe MATCH), under which both are NOT CLEAN. `--ref` must be the real `$S/ref/d`.

## 8. Open items for the session

- **`CONSUMPTION_MIB`** (spec 4.6).
- **`B1REF_COMMIT_ORDER`'s 3c to 3g** (from `b1-replan-draft.md`, "not re-planned"): to confirm before a commit after 3b.
