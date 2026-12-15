# v13 fix 11: dry reading of b1/c3c-g under the final list 3c875fdd (a record, not a check)

Written by the v13 fix 11 fixer on 2026-12-15, after the run at 2026-12-15T20:38:55Z recorded in
`b1/notes/v13-fix11-actions.log`. Nothing was run against `b1/c3c-g` except `lib-v13.sh stepc-owner` and
`stepc-owner-expect`, which only read files. `commit-candidate-v13.sh` and `run-step-v13.sh` were not run: the first
takes the gate lock and writes `commit-candidate.txt` into the folder, and the second is a gated step. Their parts below
are a reading of their code against the folder's files.

## 1. As the folder stands now (no `stepc-owner.txt`)

- **`lib-v13.sh stepc-owner <b1/c3c-g> 3c`** printed `stepc-owner REFUSED: <...>/b1/c3c-g/stepc-owner.txt missing
  (answer 136a's owner record, filed and listed in the cont list before step d's first launch)` with rc 1
  (`stepc-owner-c3c-g-final.txt`, cmp-equal to the run under list c24b6808, `stepc-owner-c3c-g.txt`). Every branch
  before the record passed:
  - the id is 3c;
  - `c/STEPC.txt` reads `stop`, and `c/check-step.rc` is 10;
  - the timing key is the only stop key (`c/check-stops.tsv`: ref and prev);
  - `c/timing.txt` holds `outcome=Failed duration=00:00:15.5980000` with its times;
  - c-35c is at its hashes (0 bad), rc 0, outcome Passed, with run-step's stop-outside-90a line for commit 3c;
  - the dated text is at its pin, 280cdf1f.
- **`commit-candidate-v13.sh`** (reading of 79dbdc83 against the folder's files):
  - `carry` would be c67f0b3d, because c/STEPC.txt reads `stop` and 3c is in `STEPC_OWNER_IDS`.
  - Steps a, b and c: hashes are 0 bad, each is taken at d34e5279, and each env.txt names `commit id 3c`, A3_PREV
    b1/c3b-r and allow fc2d2240.
  - Their env.txt name c67f0b3d, not the current list. Each is therefore accepted only through the carry, with a
    `step <s>: taken under the v13 list c67f0b3d..., which v13 fix 11 superseded` line.
  - The exit lines are a rc=0, b rc=0 and c rc=10 (launch-events.log L278, L281, L284). c's rc 10 is accepted because
    STEPC reads `stop`.
  - c's rc 10 with STEPC `stop` takes the owner branch, so `stepc_owner` runs and refuses: `REFUSED step c: stepc-owner
    REFUSED: <...>/stepc-owner.txt missing (...)`, rc 1.
  - Steps d and the e steps would be reached only after c, and today they would be refused at `step folder <...>/d
    missing`.
- **`run-step-v13.sh` at step d** reads nothing of b1/c3c-g's step c (actions log, line stamped
  2026-12-15T20:23:11Z), so the missing record does not hold d back. Its own checks are unchanged from those RB-16's
  steps a-c passed:
  - commit-id.txt names 3c at d34e5279;
  - A3_PREV b1/c3b-r is reached through R3 by `docs_hops` (one hop, fix 10);
  - the label map of b1/c3b-r;
  - the allow file is listed by the commit's first launch;
  - at d, 105a's list.
  The launch needs the new list exported, 3c875fdd.

## 2. Predicted, once the session files the record (paper)

Suppose the session writes `b1/c3c-g/stepc-owner.txt` byte-equal to `stepc-owner-expect-c3c-g-final.txt`
(0dc57a39, four TAB lines: `commit 3c d34e52793775c712051de3f35d6d5c58d8543108`; `answer 136a
<abs>/s155/v13/docs/stepc-owner-136a-2026-12-15.md 280cdf1f...`; `first c outcome=Failed duration=00:00:15.5980000
wideMs=2956 baselineMs=315 ratio=9.4`; `rerun c-35c outcome=Passed duration=00:00:11.2530000 check-step.rc=0`). Suppose
also that it lists the record in a cont batch (HASHCHECK before and after) and that a launch records the cont list, as
launch-v13.sh does before its start line, before d's launch. Then:

- **`stepc-owner <b1/c3c-g> 3c <d's first start time>`** gives `stepc-owner OK commit 3c: answer 136a (...); first
  taking outcome=Failed duration=00:00:15.5980000 wide=2000 wideMs=2956 baselineMs=315 baseline=500 ratio=9.4; 35c
  rerun outcome=Passed duration=00:00:11.2530000, check-step.rc 0; record <...> <sum> listed by <the d launch's
  cont-recorded time> (limit <d's start>); label c -> c-35c`, rc 0.
- **`commit-candidate`**, once d, e-eval-neg, e-annexb-neg and e-class-neg are rc 0 under 3c875fdd with the same
  A3_PREV and allow sum:
  - a, b and c pass through the carry lines;
  - c takes `c-35c` (`step c: answer 136a's owner record (commit 3c), label c -> c-35c`);
  - the four later steps pass on the current list.
  The label map then reads `a a`, `b b`, `c c-35c`, `d d` and the e steps as themselves.
- **Still refused after filing:**
  - a record listed only after d's first launch (the listing branch);
  - a record with any other figure (the figures branch);
  - any later step under c67f0b3d (only a-c carry).
