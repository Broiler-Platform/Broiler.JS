# greps-v13 comment rule, paper reading of commit 3d's source (b1/c3d/src)

Written 2026-12-16 at RB-18 by the source writer, before mk-tree. greps-v13.sh itself runs on the candidate commit
(after mk-tree, a later step of this stage); this is its rule restated over src, read as text (greps-v13.sh L18-L20;
MODEL_RE lives in config-v13.sh, which is not read: the model-name check here is a stand-in, the script's own run
decides).

## Inputs

- the diff's added lines: b1/c3d/added-lines-o3d.txt (42414d76; the 432 '+' lines of src-vs-o3c.diff 13902448, the
  '+++' headers left out, by awk);
- the comment lines of the 13 src files (lines whose first non-blank characters are `//`, `/*` or `*`, as greps-v13.sh
  L34 selects them). The folder's other .cs files are o3c's, which passed greps at 3c (b1/c3c/greps-o3c.txt).

## Result (grep -cE, the call that wrote added-lines-o3d.txt at 2026-12-16T05:52:15Z by stat)

| Check (greps-v13.sh) | added lines | comment lines of the 13 files |
|---|---|---|
| (1) `\.cs:[0-9]` (CSN, L18) | 0 | 0 |
| (2) LABELS (L20: step and folder labels, development and review labels, residual labels `R-<n><x>-<n>`, `c-35c`, the e step names, `b1/`, `logs-v13`, scratch paths) | 0 | 0 |
| (3) model-name tokens (a stand-in pattern, not written down) | 0 | - |

The new comments cite rows (DE1, DE2, SC1, FF4, FF2), readings ((i), (t)), decision B8, milestone and commit names and
design sections (design-3d 3.1.5, 3.1.6), as 3c's cite design-3c's; no residual label, step label, `b1/` path or
file:line. The commit message's body (message-3d.txt's first 28 lines) holds none of msgcheck (4)'s patterns either.
