v13 fix 4's confined harness and demonstration (2026-12-12).
mk.sh <v13> <h> writes <h>/harness-selftest.sh: a PART of scripts/selftest-v13.sh (setup; helpers xl, CS, hashf;
section 16's trx fixtures and prelude; section 18's prelude, 18a, 18b, 18c; section 22; section 20; the end) with HERE
the real scripts, its run root under <h> and its transcript copied to <h>/harness.out. It holds no launch-v13.sh or
run-v13.sh call (the fix's brief forbade them; sections 1h, 2, 5j and 17a call them), so it is not the self-test pass
87a requires: the session takes the whole self-test for the new list. Run as: TMPDIR=<h>/tmp B1_LIST_SHA256=<sum> bash
<h>/harness-selftest.sh. harness.out here is the transcript of the run with h=/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/fix4-harness and
B1_LIST_SHA256=0e8f460762221b38593b051163630d8f19162541ce644280be80db371489559a (47 passed, 0 failed; all 35 section-22
cases pass). The run folder, the harness copy (sha256 f255ed745d95ee87c07894b67b07a9cd26c1997c52af20a6162a01568960ddbb), console.out (byte-identical to harness.out) and tmp (empty
after the run) were deleted after a name-only scan for secret-named values found none (12 names, 667 files, 0 hits).
demo-prefix.sh <v13> <d> takes section 22's check-step cases (22g-22m) on the same copied ref-c results with the pre-fix
check-step-v13.py (work/pre-fix-4) and the fixed one, side by side, in a scratch folder <d> (deleted after the run);
demo.out is its output: the pre-fix copy gives 3 REFSTOP (R1, R2, R5, as ref-c's 45), 6 STOP rows read absent for the 3
keys with a backslash (as ref-c's 608 keys would give 1216), a document-order STOP, 3 twin keys in a 35c overlay (8 -> 11,
as ref-c's 7552 -> 7566) and step b's REFSTOP; the fixed copy none of them. The run-step defect cannot be run on the
pre-fix copy (config-v13.sh refuses any folder but $V13/scripts); section 22c's control build reproduces ref-b's NU1015
on the in-tree layout instead.
