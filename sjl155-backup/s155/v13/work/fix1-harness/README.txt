v13 fixer after RB-3's smoke: confined self-test run (2026-12-11T16:38:11Z-16:39:34Z). Built with mk.sh
(bash mk.sh <V13> <V13>/selftest/fix1-harness) as a copy of selftest-v13.sh pointed at ../../scripts and the rebuilt
real list scripts-sha256-v13.txt (1a4c754b0aa559984faec7520883858103dc79085fa9b3a686cae5ad4ef4e2c5, 26 files), TMPDIR
under the harness folder; fake dotnet, no network. Result: 490 passed, 0 failed; SELFTEST-LIST start and end OK.
harness.out is the transcript. The run folder was deleted after the run, and the harness copy too (sha256 0b3068d55e58dfbf2aac3f54a09036bf1e4ca5a5cfa641095b091ba00df64113;
mk.sh rebuilds it from selftest-v13.sh at 97fdf370...): it repeated the self-test's fixture addresses. A fixer's
check, not RB-3's pass.
