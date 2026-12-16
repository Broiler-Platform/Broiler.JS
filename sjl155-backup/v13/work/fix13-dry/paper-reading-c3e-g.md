# Dry reading of b1/c3e-g under the v13 list 18728330 (v13 fix 13; a record, not a check)

Paper only. Nothing under `b1/c3e-g` or `b1/c3c-g` was written (find -newermt 2026-12-16 18:25:00: 0 before and after).
The lib calls whose outputs sit beside this file ran after their pair lib, lib (actions-v13.log L25125-L25137).

## 1. As the folder stands (no stepc-owner.txt)

- `lib stepc-owner <abs>/b1/c3e-g 3e <now>`: `stepc-owner REFUSED: .../b1/c3e-g/stepc-owner.txt missing (answer 147a's
  owner record, ...)`, rc 1 (`stepc-owner-c3e-g.txt`). Every earlier branch passed: id 3e is a row of the table;
  c/STEPC.txt 'stop'; c/check-step.rc 10; the timing key alone in c/check-stops.tsv; c/timing.txt the failed taking;
  c-35c at its hashes, rc 0, Passed; c-35c/STEPC.txt run-step's stop-outside-90a line for 3e; 147a's text at its pin.
- **commit-candidate** (paper; not run: it takes the gate lock and needs d and the e steps). commit-id.txt names 3e and
  o3e 9c7a5dda. c/STEPC.txt reads 'stop' and 3e is a row, so the carry is 3e's row: `ce7bddb5`, fix 13, 147a,
  (lxxxviii). Steps a, b and c name `B1_LIST_SHA256=ce7bddb5...` in env.txt (not 18728330): each is accepted by the carry
  with the line `step <s>: taken under the v13 list ce7bddb5..., which v13 fix 13 superseded; kept as taken (answer
  147a, ruling (lxxxviii))`. Same A3_PREV (b1/c3d-g) and A3_ALLOW sum (26912362) at a, b and c. Exit lines:
  launch-events.log L332 `exit c3e-a rc=0`, L335 `exit c3e-b rc=0`, L338 `exit c3e-c rc=10`; c's rc 10 is accepted
  (STEPC 'stop', check-step.rc 10). Step c is not 90a's fail-then-pass, so the owner branch runs: no step d folder, so
  the limit is the call's time, and stepc_owner refuses as above: `REFUSED step c: stepc-owner REFUSED: ... missing`.
- **run-step at step d** (paper; not run). Its head under 18728330: the v13 list's sum equals the exported one; it reads
  nothing of the folder's step c (fix 11's reading; 9p, 9p2, 9p3); commit-id.txt; config's B1REF list checks (unchanged);
  from 3e `b1ref_ext_check 3e`: OK (`b1ref-ext-check-3e.txt`: 140a's list d4a690f4 pinned, in the cont list recorded
  at 2026-12-16T15:46:57Z, by the first launch of a commit after 34e40da4), so its B1REF-140A line is unchanged by fix
  13; A3_PREV b1/c3d-g and its label map; A3_ALLOW b1/c3e-g/allow-prev.txt (HASHCHECK, allow-check, listed by the
  commit's first launch, 2026-12-16T17:28:04Z). Nothing of fix 13 holds d back; d is launched under 18728330.

## 2. Once stepc-owner.txt is filed (predicted, paper)

- The record is `stepc-owner-expect-c3e-g.txt` (2022be47...), four TAB lines: `commit 3e 9c7a5dda...`; `answer 147a
  <abs>/s155/v13/docs/stepc-owner-147a-2026-12-16.md 164c6e92...`; `first c outcome=Failed duration=00:00:24.0340000
  wideMs=5068 baselineMs=554 ratio=9.2`; `rerun c-35c outcome=Passed duration=00:00:17.5100000 check-step.rc=0`.
- Order: copy it byte for byte to `b1/c3e-g/stepc-owner.txt` (cmp -s equal), list it in a cont batch (HASHCHECK before
  and after), then launch d with `B1_LIST_SHA256=18728330...` (d's launch records the cont list before its start line).
- Then `stepc_owner` at d's start line: OK (answer 147a, figures as above, record listed by that launch). When d and the
  three e steps end rc 0 under 18728330 with the same A3_PREV and A3_ALLOW: a, b and c carried (three carry lines), d and
  the e steps under the current list, c -> c-35c (`step c: answer 147a's owner record (commit 3e), label c -> c-35c`),
  label map `a a, b b, c c-35c, d d, e-eval-neg e-eval-neg, e-annexb-neg e-annexb-neg, e-class-neg e-class-neg`; then the
  object, message, path guard, greps, freeze and backup checks as for any commit.
- Still refused: a record listed after d's first launch; one naming 136a or other figures; d or an e step under
  ce7bddb5 or any list but the current one; a step under c67f0b3d.

## 3. Commit 3c under the new lib (unchanged in effect; a reading, 3c is committed)

- `lib stepc-owner-expect <abs>/b1/c3c-g 3c` (`stepc-owner-expect-c3c-g.txt`, 0dc57a39) is cmp -s equal to the filed
  `b1/c3c-g/stepc-owner.txt` (0dc57a39).
- `lib stepc-owner <abs>/b1/c3c-g 3c 2026-12-15T21:30:26Z` (c3c-d's first start line): `stepc-owner OK commit 3c: answer
  136a (...stepc-owner-136a-2026-12-15.md 280cdf1f...); ... listed by 2026-12-15T21:28:59Z (limit
  2026-12-15T21:30:26Z); label c -> c-35c` (`stepc-owner-c3c-g.txt`), the line form fix 11 wrote.
