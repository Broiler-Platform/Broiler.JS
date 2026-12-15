# Close of v13 fix 11: paper reading of commit-candidate's d-launch rule on b1/c3c-g

Read with the fixer's `../fix11-dry/paper-reading-c3c-g.md` (38067d4d). A record, not a check: commit-candidate is not
run here (it takes the gate lock and writes `commit-candidate.txt` in the folder). Paths relative to `sjl-rest2/s155/`.

## As the folder stands (read at 2026-12-15T21:05:20Z)

- `b1/c3c-g` has no step d folder (`ls`: absent) and `b1/logs-v13/launch-events.log` holds no `start` line labelled
  `c3c-d` (grep -c: 0) and none whose `out=` names `b1/c3c-g/d`.
- The lib calls under the close's list give the fixer's outputs byte for byte: `stepc-owner` refuses with
  "stepc-owner.txt missing", rc 1 (4a81c40a); `stepc-owner-expect` prints the record 0dc57a39.
- commit-candidate today: a, b and c through the carry (c67f0b3d), c's exit rc 10 accepted (c/STEPC.txt 'stop',
  c/check-step.rc 10), then at step c: no step d folder, so the limit is the call's own time, and `stepc_owner` refuses
  at "record missing". (With the real STEPS_ALL the loop would refuse at d's missing folder in any case.)

## Once the record is filed and listed, then d launched (the order RB-16b keeps)

- d's launch (launch-v13.sh) records the cont list (L89 `cont_record`) and then writes its `start` line with label
  `c3c-d` (run-step's label form for this folder: c3c-a, c3c-b, c3c-c) and `out=<abs>/b1/c3c-g/d`.
- At commit time `b1/c3c-g/d` exists; commit-candidate takes d's label from `d/env.txt` and the canonical
  `<abs>/b1/c3c-g/d`, and the earliest `start` line matching either is d's own first launch (no earlier `c3c-d` line
  exists, so no other folder's launch can be picked up; if one appeared, the earlier time would only make the limit
  stricter).
- `listed_by` then needs a cont-recorded prefix at or before that start line holding the record at its sum: the
  record listed in a cont batch before d's launch, and d's own launch's cont record, satisfy it.
- A record filed after d's launch is refused at step c whatever the `out=` spelling; a d folder with no start line is
  refused at step c.
- When d and the three e steps are rc 0 under the close's list, the label map is `a a, b b, c c-35c, d d, e-* e-*`.
