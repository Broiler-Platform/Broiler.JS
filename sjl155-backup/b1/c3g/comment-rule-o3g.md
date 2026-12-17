# The greps-v13 comment rule over o3g's source (commit 3g, stage RB-30)

Written 2026-12-17 at RB-30 by the source writer, before any build or mk-tree, after `b1/c3g/src` was made
(`b1/c3g/work/make_src_o3g.py` `8f2e7c4f`, run 4). Same method as RB-25's `comment-rule-o3f.md`: greps-v13.sh (in the
v13 list `a325089e`; read as text L18-L20, L26-L35, not run here) checks, over the added lines of `git diff -U0
<parent> <candidate>` and over the comment lines of the `.cs` files under the compiler folder at the candidate, (1)
`\.cs:[0-9]`, (2) its step, folder, development, review, residual and scratch labels (its LABELS pattern, L20, copied
into the grep), (3) model-name tokens (config-v13.sh's MODEL_RE, not read; restated by a case-insensitive word list,
its pattern not written down). The same forms were run by grep over:

| Text | Lines | (1) `.cs:N` | (2) labels | (3) model tokens | at-sign |
|---|---|---|---|---|---|
| `b1/c3g/added-lines-o3g.txt` (`ab223f34`, the added lines of `src-vs-o3f.diff` by greps-v13.sh's own awk form, `+++` headers excluded; 94 of them comment lines) | 210 | 0 | 0 | 0 | 0 |
| `b1/c3g/work/comment-lines-o3g.txt` (`8e52869a`, the comment lines of the 4 src files, by greps-v13.sh's comment form `^\s*(//\|/\*\|\*)`) | 1383 | 0 | 0 | 0 | 0 |
| `b1/c3g/work/message-3g-body.txt` (`0d7b2dcf`, the message body) | 26 | 0 | 0 | 0 | 0 |

**Citations** (the brief: comments cite RS1/FC1/131a/132a/157a only): the 94 added comment lines cite row RS1 23 times,
row FC1 14, answer 131a 14, answer 132a 21 and answer 157a once (RecordDeferrability's lower-bound paragraph, the two
away shapes); no other row, answer, residual label, step label, `b1/` path or `<file>.cs:<line>`. Where an o3f comment
line carried older citations (3b's `A-1`, `A-2`, `A-3`, answer 74a in Resolutions), that line is kept unchanged and the
commit-3g text is a new line after it. Each new comment line is at most 120 columns (asserted by `make_src_o3g.py`).

The other `.cs` files under the folder are o3f's blobs, which greps-v13.sh passed at o3f (3f's candidate stage). The
actual greps-v13.sh run is the candidate stage's (after mk-tree, o3f against o3g); this note predicts it prints none
for each check, rc 0.
