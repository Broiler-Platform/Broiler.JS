v13 fix 2: confined self-test run (harness 2, 2026-12-11T18:53:02Z to 2026-12-11T18:54:22Z). Built with mk.sh
(bash mk.sh <V13> <V13>/selftest/fix2-harness) as a copy of selftest-v13.sh pointed at ../../scripts and the rebuilt
real list scripts-sha256-v13.txt (24ef011ff3ba6ccd31b2fab10e47e86600e76fcce95c2ccd5f1014b06cd3932e, 26 files), TMPDIR under
the harness folder; fake dotnet, no network. Result: 510 passed, 0 failed; SELFTEST-LIST start and end OK; all 20 new
cases (2k, 16a4, 18n, 20a, 20b) PASS. harness.out is the transcript. Harness 1 (list 987c4ffb, the runner cases then
labelled 18l) also gave 510/0; its run folder and console copy were deleted. The run folder of harness 2, the harness
copy (sha256 28ac03649c04922ef7601d70ff46be8d12a56868f2b2dfa910e6d1811411934d; mk.sh rebuilds it from selftest-v13.sh, and it repeats the self-test's fixture addresses) and its
empty tmp folder were deleted after the run, after scan-secrets.py (../fix2-edit/) found none of the session's
secret-named values in any of its files. A fixer's check, not the self-test pass 87a asks for.
