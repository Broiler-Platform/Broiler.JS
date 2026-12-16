# Comment rule of o3e's source (greps-v13.sh L18 and L20's patterns, restated; the gated greps run on the candidate)

Written 2026-12-16 at RB-21 by the source writer. greps-v13.sh is not run by hand; its patterns are read as text
(L18 `\.cs:[0-9]`; L20 the step, folder, development, review and residual labels and the scratch paths; the
model-name pattern comes from config-v13.sh, which is not read, so model-name tokens are restated by a
case-insensitive grep whose pattern is not written down). Restated by `grep -E` over:

| Text | Lines | `.cs:N` | labels and scratch paths | model-name tokens | `@` |
|---|---|---|---|---|---|
| `b1/c3e/added-lines-o3e.txt` (`0eddd74e`): the diff's added lines, all 14 files, the architecture test included | 338 | 0 | 0 | 0 | 0 |
| `b1/c3e/work/comment-lines-o3e.txt`: every comment line of the 13 src compiler files | 2668 | 0 | 0 | 0 | - |
| `b1/c3e/message-3e.txt` (`493485e3`) lines 1-35 (the trailers excepted) | 35 | 0 | 0 | 0 | 0 |

The new and reworded comments cite rows (FF3, FF5, FF6, AB1, DE2, FF4), answers (140a, 141a) and earlier answers or
design sections already cited in the files; none names a residual label (`R-3e-n`, `R-3a-n`), a step label, `c-35c`, a
`b1/` path or a `<file>.cs:<line>`. The other compiler files are o3d's blobs, whose comments passed 3d's greps. The
candidate's own greps (greps-v13.sh over `git diff -U0 o3d o3e` and the candidate's comment lines) run at the gated
stage.
