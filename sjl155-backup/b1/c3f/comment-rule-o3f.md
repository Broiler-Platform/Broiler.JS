# The greps-v13 comment rule over o3f's source (commit 3f, stage RB-25)

Written 2026-12-17 at RB-25 by the source writer, before mk-tree. greps-v13.sh (in the v13 list a325089e; read as text,
not run: the check-step and v13 scripts run only at the stage's later steps) checks, over the added lines of
`git diff -U0 <parent> <candidate>` and over the comment lines of the `.cs` files under the compiler folder at the
candidate: (1) `\.cs:[0-9]`, (2) its step, folder, development, review, residual and scratch labels (greps-v13.sh L18-L20),
(3) model-name tokens (config-v13.sh's MODEL_RE, not read; restated here by a case-insensitive word list, its pattern
not written down). The same forms were run here by grep over:

| Text | Lines | (1) `.cs:N` | (2) labels | (3) model tokens | at-sign |
|---|---|---|---|---|---|
| `added-lines-o3f.txt` (`12d63074`, the 226 added lines of `src-vs-o3e.diff`) | 226 | 0 | 0 | 0 | 8, each the C# verbatim identifier of a class node in MF's code (none in a comment line: 0) |
| `work/comment-lines-o3f.txt` (`81dd11ba`, the comment lines of the 5 src files) | 1084 | 0 | 0 | 0 | 1, o3e's own VA comment naming the well-known unscopables symbol (unchanged) |
| `work/message-3f-body.txt` (`d45a8097`, the message body) | 34 | 0 | 0 | 0 | 0 |

The other `.cs` files under the folder are o3e's blobs, which greps-v13.sh passed at o3e (RB-21's `greps-o3e.txt`,
all five none). New and reworded comments cite row NE1, commit 3f and answers 131a, 132a and 148a only. Every new
comment line is at most 120 columns (asserted by `work/make_src_o3f.py`).

The actual greps-v13.sh run is the candidate stage's (after mk-tree, against o3e and o3f); this note predicts it
prints none for each of the three, rc 0.
