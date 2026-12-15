# (xlv) key-form paper check of commit 3c's allow draft (no filing)

Written 2026-12-15 at RB-15 by the source writer. Paper only: check-step-v13.py is not run (never by hand); one inline
python3 -I -B run at 2026-12-15T18:21:29Z restated load_allow's form rules (check-step-v13.py L574-602, read as text) and
compared each data row with b1/c3b-r's step-d rows and the admit list; its output is b1/c3c/keyform-o3c.txt. Filing
(b1/c3c's commit folder allow-prev.txt, the two rows without the draft's comment lines, as b1/c3a-r/allow-prev.txt is)
is the gated stage's, after this check, under 134a ("Allow draft aaad611f (2 rows) stands, filed after the (xlv)
key-form check").

| Input | sha256 (8) |
|---|---|
| rb14/allow-prev-3c.draft.tsv (the draft; 2 data rows, 8 comment lines) | aaad611f |
| b1/c3b-r/d/rows.tsv (3b's step-d rows, A3_PREV) | a768671a |
| v13/scripts/admit-v13.tsv (B1_LIST_SHA256 c67f0b3d) | fec84c53 |
| b1/c3a-r/allow-prev.txt (3a's filed form, rows 1-2: V015-FF5, ff5/0004) | 71e25913 |

## The two rows

| Row | Key (c3b-r's form) | Previous = c3b-r rows.tsv field 2 | Now | Admitted (admit-v13.tsv) |
|---|---|---|---|---|
| 1 | `d\|probe\|V010-FF4` (rows.tsv L213) | `"2,2"` (equal) | `"2,1"` | L2258 `* exact:"2,1"`: matches |
| 2 | `d\|vec\|semantics/scopes/ff4/0002` (rows.tsv L38172) | `classified-divergence\|value: str:"2,2"` (equal) | `match (divergence no longer holds)\|value: str:"2,1"` | L2148 `glob:classified-divergence\|*` -> `glob:match (divergence no longer holds)\|*`: matches |

load_allow's form (L574-602): five tab-separated fields; step `d` (a step label); the key of a step-d kind (`d|`);
previous and now different; a design reference ("design-3c.md 3.2, 9 (step d) and 10 ..."); each (step, key, previous)
once: all hold for both rows. The keys and previous answers are byte-equal to c3b-r's rows, and prev_judge
(L1000-1018) matches an allow row by (step, key, previous, now) exactly, so row 1 meets V010's move exactly if 3c prints
`"2,1"` (node and the edition's answer; design 3.2.2).

## Open (the gated stage's)

Row 2's new answer is inferred on paper: its form (`<status>|value: <type>:<value>`) equals 3a's filed ff5/0004 row
(`match (divergence no longer holds)|value: f64:0x3FF0000000000000`) with the string type of its own previous answer
(`str:"2,2"`), and the reference-side admission is a glob, but the exact string is printed only by step d's vector run
(the development checks run no vectors). If 3c's step d prints another string for this key, prev_judge finds no allow
row and step d stops ((xliv)(11)/(xlv): an allow row after a run is seen is the owner's). Steps a, b, c and e: no row
(design 9); their no-row predictions are checked against v13's key forms for each step by the gated stage's paper check
((xlv) SI-2), part C's `b|unclassified|K|...` form included (RB-5-2b), before its first launch.

RESULT OK (both rows in c3b-r's key form, previous answers byte-equal, new answers admitted against the reference).
