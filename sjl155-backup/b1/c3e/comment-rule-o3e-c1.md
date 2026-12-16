# Comment rule of o3e's source, correction-1 (greps-v13.sh L18 and L20's patterns, restated)

Written 2026-12-16 at RB-21 by the source writer, correction-1. `comment-rule-o3e.md` (`612faf19`) is kept as written;
this restates it for correction-1's source (one changed file, Resolutions: the program-root guard kept at a root given
host argument names, its two comments, and the chain's doc) and message (`message-3e-c1.txt`). greps-v13.sh is not
run by hand; its patterns are read as text (L18 `\.cs:[0-9]`; L20 the step, folder, development, review and residual
labels and the scratch paths); model-name tokens are restated by a case-insensitive grep whose pattern is not written
down (config-v13.sh, where the gated pattern lives, is not read). Restated by `grep -E` at 2026-12-16T15:11:23Z over:

| Text | Lines | `.cs:N` | labels and scratch paths | model-name tokens | `@` |
|---|---|---|---|---|---|
| `b1/c3e/added-lines-o3e-c1.txt` (`ba7d1091`): the correction-1 diff's added lines, all 14 files | 344 | 0 | 0 | 0 | 0 |
| `b1/c3e/work/comment-lines-o3e-c1.txt` (`6a39e8fb`): every comment line of the 13 src compiler files (find order, CR kept, as `comment-lines-o3e.txt`) | 2673 | 0 | 0 | 0 | 4 (o3d's own comments, unchanged; 0 in the added lines) |
| `b1/c3e/work/message-3e-c1-body.txt` (`653e83d1`): `message-3e-c1.txt` lines 1-36 (the trailers excepted) | 36 | 0 | 0 | 0 | 0 |

Against the source writer's texts: the comment lines differ only in Resolutions (2 doc lines become 3; the one
2-line comment becomes a 3-line and a 3-line comment), and the added lines only in the same hunks (+6). The new
comments cite row FF3 and answer 141a, as the file's other comments do; none names a residual label, a step label,
a `b1/` path or a `<file>.cs:<line>`. The candidate's own greps run at the gated stage.
