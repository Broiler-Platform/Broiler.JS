# Design check of o3a's remade source (src-r2; RB-6b, before the second mk-tree)

Written 2026-12-14 by RB-6b's implementer, after src-r2's final bytes (src-sums-o3a-r2.txt, sha256 3d8ea6c15f81622de8967822a66b4d25d591661d1769c765c3fed17e1540d8cf) and
before mk-tree. The first candidate's guards (b1/c3a/greps-o3a.txt) found one label hit: a comment in
Syntax/FastCompiler.Resolutions.cs L397 cited the design's residual name of the form greps-v13.sh's LABELS pattern refuses
(R-<digits><letter>-<digits>). src-r2 is src with exactly two comment changes in that file, each keeping the line count:

- L397: "(R-3a-5)" reads "(the base's own deviation)";
- L443: "(SP-32)" removed from the doc comment (a session label, removed with it).

Every other byte of the twelve files is src's (diff -r: only these two lines). So design-check-o3a.md (78d52f37) maps every
design item to src-r2 at the same file:line, unchanged; its readings (section 8) and drafted session points (section 9)
stand. RESULT: no file outside the twelve, no behaviour the design does not state, no test change: no stop before mk-tree.
