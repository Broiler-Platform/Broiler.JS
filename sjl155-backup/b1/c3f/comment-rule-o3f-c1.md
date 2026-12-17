# The greps-v13 comment rule over o3f's remade source c1 (commit 3f, stage RB-26)

Written 2026-12-17 at RB-26 by the addendum writer and source remaker, before mk-tree, after `b1/c3f/src-c1` was made
(`rb26/work/make_src_c1.py` c16dfb4d; remake-c1.md c0aa06f1 listed first). Same method as `comment-rule-o3f.md`
(RB-25): greps-v13.sh (in the v13 list a325089e; read as text L18-L20, L26-L35, not run here) checks, over the added
lines of `git diff -U0 <parent> <candidate>` and over the comment lines of the `.cs` files under the compiler folder at
the candidate, (1) `\.cs:[0-9]`, (2) its step, folder, development, review, residual and scratch labels (its LABELS
pattern, L20, copied into the grep), (3) model-name tokens (config-v13.sh's MODEL_RE, not read; restated by a
case-insensitive word list, its pattern not written down). The same forms were run by grep over:

| Text | Lines | (1) `.cs:N` | (2) labels | (3) model tokens | at-sign |
|---|---|---|---|---|---|
| `b1/c3f/added-lines-o3f-c1.txt` (`6a76518f`, the 230 added lines of `src-c1-vs-o3e.diff`, `+++` headers excluded) | 230 | 0 | 0 | 0 | 8, each the C# verbatim identifier of a class node in MF's code, as at RB-25 (none in a comment line: 0) |
| `rb26/work/comment-lines-o3f-c1.txt` (`a0d59e1f`, the comment lines of the 5 src-c1 files, by greps-v13.sh's comment form `^\s*(//\|/\*\|\*)`) | 1086 | 0 | 0 | 0 | 1, o3e's own VA comment naming the well-known unscopables symbol (unchanged) |
| `rb26/work/message-3f-c1-body.txt` (the message body; counted in `message-3f-c1.txt`'s log line) | see the log | 0 | 0 | 0 | 0 |

The remake's reworded comments (VD L85-L90, VA L248-L249 of src-c1) cite row NE1, commit 3f and answers 131a, 148a and
152a only; each new comment line is at most 120 columns (asserted by `make_src_c1.py`). The other `.cs` files under the
folder are o3e's blobs, which greps-v13.sh passed at o3e. The actual greps-v13.sh run is the candidate stage's (after
mk-tree, o3e against o3f); this note predicts it prints none for each check, rc 0.
