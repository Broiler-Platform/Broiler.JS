v13 fix 3's confined self-test harness. mk.sh <v13> <h> writes <h>/harness-selftest.sh, a copy of
scripts/selftest-v13.sh with HERE set to the real scripts, its run root under <h> (here /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/selftest/fix3-harness) and its transcript copied
to <h>/harness.out instead of $V13/selftest/selftest-v13.out. Run as: TMPDIR=<h>/tmp B1_LIST_SHA256=<list sum> bash
<h>/harness-selftest.sh. harness.out here is the transcript of the run with B1_LIST_SHA256=62c97c318e0088aad4c7bdff81ceb53318b3dbf3a155014b858c5fbe9207986d
(531 passed, 0 failed). The run folder, the harness copy (sha256 f9dae95ed2404e78135d27f9c6d7102500c1011da3c43decdb20ebb63a9d4ee5), console.out (byte-identical to harness.out)
and tmp (empty after the run) were deleted after the secret scan found nothing. This is the fixer's own check, not
the self-test pass 87a requires.
