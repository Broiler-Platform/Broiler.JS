# (xlv) key-form note of commit 3d (no allow row; A3_ALLOW unset)

Written 2026-12-16 at RB-18 by the source writer. Paper only: check-step-v13.py is not run (never by hand); the v13
scripts and the spec are read as text (config-v13.sh is not read). Nothing is filed.

| Input | sha256 (8) |
|---|---|
| rb17/allow-prev-3d.draft.tsv (the draft: 12 comment lines, no data row) | c33adf9d |
| design-3d.md 9 and 10 (every step predicted equal to 3c row for row; "no row under either option of Q-155-102") | bc7601af |
| v13/spec-v13.md 2.2 (B1_LIST_SHA256 512ac15c) | read as text |

## The answer the stage needs

**No allow file.** Spec 2.2 (spec-v13.md L487-488): "A commit with no predicted previous-commit move needs no allow
file (every such move then stops)." Under the answers taken (137a, 139a; Q-155-106 not asked) design-3d 9 predicts
steps a, b, c (against c-35c), d, e-eval-neg, e-annexb-neg and e-class-neg equal to 3c's row for row, and the draft
holds no data row. So 3d's gated stage runs with **A3_ALLOW unset**, and any move against 3c stops.

The v13 scripts take an unset A3_ALLOW consistently (read as text):

- run-step-v13.sh L61 (an unset value passes the path test), L70 (the sum line only when set), L166-L172 (HASHCHECK,
  allow-check and the cont-recorded proof only when set), L500 (`--allow "${A3_ALLOW:--}"`: check-step reads `-` as no
  allow file, so no row is ever read as allowed);
- prestart-v13.sh L68-L75 (the allow checks only when set);
- commit-candidate-v13.sh L104-L105 (each step's env.txt sum, `none` when unset, the same at every step) and L144
  (the frozen-file test only when a sum was seen).

**Not taken:** filing the draft, or an empty file of comment lines only, as `A3_ALLOW`: it would make commit-candidate
require its sum at every step for nothing (design 10, feasibility lens), and spec 2.2 asks for no file. So the
empty-file form is not drafted.

## What the gated stage still checks

- Every step's env.txt shows no `A3_ALLOW sha256` line (unset at each launch), and commit-candidate's allow sum is
  `none` for all seven.
- Under Q-155-102 option 2 (not taken) the probe would need no row either (`--b1probe-rule manifest`); under
  Q-155-105 option 2 (not taken) step b's moved prepared hashes would have needed admit and allow rows. Neither applies.
- The 31 snippets-3d drafts are no step input (138a: two diag runs in 128a's form; step d's inputs unchanged), so they
  have no row.
