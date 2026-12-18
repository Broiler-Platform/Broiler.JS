v13/verify/: an earlier verifier's snapshot (RB-1's verify, 2026-12-11 about 08:54Z), kept as that verifier left it.

verify/pyc/ holds copies of five Python scripts (check-ref, check-step, devcheck, devcmp, mk-admit) and two more
(mk-tree, procs) as they stood then, with their compiled caches, and verify/tagcheck.py is that verifier's tag checker.
They are NOT the current scripts: the scripts are ../scripts/ (their sums are in ../MANIFEST.sha256 under ./scripts/),
and every later stage (the v13 fixer, the reconciliation fixer, RB-1b and RB-1b's fixer) changed them. Nothing reads
these copies; they are listed in ../MANIFEST.sha256 only so that the package's files are all hashed.
(Labelled by RB-1b's fixer, 2026-12-11, on the v13-regress review's note.)
