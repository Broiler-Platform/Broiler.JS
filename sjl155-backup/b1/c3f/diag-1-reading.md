# c3f-diag-1 reading: the 17 snippets-3f drafts on o3e's build (150a, the base run)

Stage RB-25 (B1_STAGE=RB-25), implementer step. Run: `b1/c3f/diag-1` (hashes.txt def95419), of o3e
`9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a` (tree `92225fbd`), command file `b1/c3f/diag-1-command.txt` 557fee8b.
Expected rows: `rb24/work/design/predictions-3f.tsv` 8b6c8004 (design-3f f05dd7a5 7.2; column 'predicted o3e' and
column 'predicted 3f'). Node: `rb24/work/design/node-answers-3f-r2.tsv` fe70d7b2 (node v22.23.5). Reading rule
(150a; design 7.2): a base answer that differs from the inferred o3e column is recorded and read, and it is a design
revision only if it changes what c3f-diag-2 must show; a candidate answer that differs from the 3f column on a
DECISIVE or EXPECT row is a design revision before any gated step. Written by `work/make_diag1_reading.py` (every
value below asserted against the out files); read by hand before it was written. No code was traced after the run.

## 1. Run form

- Each of the 17 out files holds exactly two lines, `<name> => <value>` and `# exit=0` (asserted).
- No Stack overflow, Aborted or System.*Exception line (grep -l: 0).
- 'c3f-diag-1 build=0 snippets=17 shutdown=0 warnings=0 errors=0'; diagnostics.txt 0 lines; sums 17 OK.

## 2. Row table

| Draft | Class | node | predicted o3e | o3e (observed) | as inferred? | predicted 3f | design's 3f against o3e |
|---|---|---|---|---|---|---|---|
| 3f-01-indirect-var-kinds | DECISIVE | `f1,g1,h1,i1` | `,,,` | `,,,` | yes | `f1,g1,h1,i1` | toward |
| 3f-02-indirect-logical | DECISIVE | `b1,c1,d1` | `,,` | `,,` | yes | `b1,c1,d1` | toward |
| 3f-03-with-var | DECISIVE | `f3|undefined` | `|undefined` | `|undefined` | yes | `f3|undefined` | toward |
| 3f-04-dynamic-logical | DECISIVE | `a4|u4` | `|` | `|` | yes | `a4|u4` | toward |
| 3f-05-eval-shadow | DIAG | `h5|h6` | `h5|h6 (medium; the base run decides)` | `h5|h6` | yes (open: the base decides) | `h5|h6` | unchanged, or toward if o3e's forwarded write does not infer (medium) |
| 3f-06-unchanged-sites | EXPECT | `,l7,e7,w7,` | `,l7,e7,w7,` | `,l7,e7,w7,` | yes | `,l7,e7,w7,` | unchanged |
| 3f-07-k7-paren-destructuring | EXPECT | `|` | `a8|t8` | `a8|t8` | yes | `a8|t8` | unchanged (away from node, kept) |
| 3f-08-k7-jsc238 | EXPECT | `C9|D9|function` | `C9|D9|function` | `C9|D9|function` | yes | `C9|D9|function` | unchanged |
| 3f-09-class-name-before-statics | EXPECT | `C10|k|k1|D10` | `|||D10` | `|||D10` | yes | `|||D10` | unchanged (away from node, kept: NE1's 6 half) |
| 3f-10-store-inference | DIAG | `||` | `[open]` | `|a11|` | open | `= o3e` | unchanged |
| 3f-11-object-and-fields | EXPECT | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | yes | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | unchanged |
| 3f-12-literal-keys | DIAG | `1000,16,0.5,1000,10,16` | `[open]` | `1000,16,0.5,1000,10,16` | open | `= o3e` | unchanged |
| 3f-13-direct-eval-global | EXPECT | `f14|a14` | `f14|a14` | `|` | NO | `f14|a14` | unchanged |
| 3f-14-for-head-temps | DIAG | `f15|C15/C15|D15` | `[open: a loop temporary's name]` | `0:1|0:2/0:2|0:3` | open | `f15|C15/C15|D15` | toward (o3e: a temporary's name) |
| 3f-15-function-locals | DECISIVE | `f16,g16,a16|b16|e16|c16` | `,,||e16|c16` | `,,||e16|c16` | yes | `f16,g16,a16|b16|e16|c16` | toward |
| 3f-16-direct-eval-in-function | DIAG | `f17|a17` | `[open]` | `f17|a17` | open | `f17|a17` | toward where o3e gives '' |
| 3f-17-static-name-field | DECISIVE | `["",""]|0|object` | `["",""]|1|object` | `["",""]|2|object` | NO | `["a18",""]|2|object` | away (R-3f-7): a18 named against the specification; one more ToString call per declarator or logical arm |

Counts: 11 rows at the inferred o3e answer (3f-05 among them, the open row the base decides), 2 rows NOT at a
definite inferred o3e answer (3f-13, 3f-17), 4 rows with no o3e answer inferred (3f-10, 3f-12, 3f-14, 3f-16).
o3e is at node's answer on 6 rows and away on 11.

Out file sums (sha256, first 8): 3f-01 74dcd611; 3f-02 364bb7dd; 3f-03 638a7d22; 3f-04 c8c2f009; 3f-05 7e202be7; 3f-06 30e3203e; 3f-07 63588b64; 3f-08 c31fa22d; 3f-09 d06f2ba0; 3f-10 bde9019a; 3f-11 d00702e8; 3f-12 7a72cc4f; 3f-13 07c54280; 3f-14 d5eecc22; 3f-15 01c0af7e; 3f-16 22def447; 3f-17 636a79d5.

## 3. The open base answers (read and recorded)

- **3f-05** `h5|h6`: node's, as the design inferred (medium; 'the base run decides'). The design's 3f answer is
  `h5|h6`, 'unchanged, or toward if o3e's forwarded write does not infer': the write infers, so unchanged; diag-2
  must show `h5|h6`, byte-equal. No conflict with the design.
- **3f-10** `|a11|` (node `||`): o3e's binding setter names the anonymous function `a11 ??= arr11[0]` stores, away
  from node on field 2 (R-3f-4, the store inference the design leaves). The design's 3f answer is '= o3e',
  'unchanged': diag-2 must show `|a11|`, byte-equal. No conflict.
- **3f-12** `1000,16,0.5,1000,10,16`: node's. The design's 3f answer is '= o3e', 'unchanged' (R-3f-3): diag-2 must
  show it byte-equal. No conflict.
- **3f-14** `0:1|0:2/0:2|0:3` (node `f15|C15/C15|D15`): every field is a for-loop temporary's name, the form the
  design left open ('a loop temporary's name', medium-high). The design's 3f answer is `f15|C15/C15|D15`, 'toward'
  (3.9 L6): diag-2 must show node's answer, differing from diag-1. No conflict.
- **3f-16** `f17|a17`: node's; the design's open o3e answer named both forms (`|a17` or `f17|a17`). The design's 3f
  answer is `f17|a17`, 'toward where o3e gives ""': o3e gives no `""`, so diag-2 must show `f17|a17`, byte-equal.
  No conflict. 3.9 L3's listed move is not shown by this draft at o3e (no gated reach either way).

## 4. The base answers that differ from a definite inferred o3e answer (recorded and read)

- **3f-13-direct-eval-global** (EXPECT): o3e gave `|`; the design inferred `f14|a14` ('RECORDED analogue: vectors
  ne1/0019 and 0020 match at 3e') and node gives `f14|a14`. A direct eval at the Script's top level does not name
  its `var f14 = function () {}` or its `a14 ??= () => 1` at o3e. The design states two things for c3f-diag-2 on this
  row: the 3f answer `f14|a14` (predictions-3f.tsv column 6, the value 7.2's rule binds on an EXPECT row) and the
  relation 'unchanged' against o3e (column 7; design 7.2 table: '3f (predicted) = same'; design 7.3: 'direct eval
  at the Script's top level: match at 3e and named there already'). With o3e at `|` the two cannot both hold: either
  3f moves this row (`|` -> `f14|a14`), a move design 3.9's list (L1-L7, A1) does not name (L1 is indirect-eval
  code; L3 is a direct eval inside a function), or 3f keeps `|` and differs from its EXPECT answer. Either way the
  base answer changes what diag-2 must show: a DESIGN REVISION (7.2's rule), and a possible unlisted answer change
  (131a). Which of the two 3f does is a reading of the candidate's code after this run, beyond what 150a directs.
- **3f-17-static-name-field** (DECISIVE): o3e gave `["",""]|2|object`; the design inferred
  `["",""]|1|object` (medium: 'the Script var's setter calls ToString once'); node gives `["",""]|0|object`.
  The object-valued static `name` field's toString is called twice at o3e, not once. The design states for
  c3f-diag-2 the 3f answer `["a18",""]|2|object` and the relation 'one more ToString call per declarator or
  logical arm' (3.9 A1, R-3f-7; 148a lists A1 as written). With o3e at 2 the two cannot both hold: one more call
  gives 3, not the column's 2. The base answer changes what diag-2 must show: a DESIGN REVISION (7.2's rule).
  Fields 1, 3 are unaffected (field 1 is o3e's `["",""]` as inferred).

## 5. What c3f-diag-2 must show

Fifteen rows are fixed by the design's own columns with the base as observed: 3f-01, -02, -03, -04, -14, -15 move
toward node (to node's answer); 3f-05, -06, -07, -08, -09, -10, -11, -12, -16 byte-equal to diag-1. Two rows are
not fixed: 3f-13 and 3f-17 (section 4), where the frozen design's statements for diag-2 contradict each other once
the base is read. Fixing either from this run would be a reading after the run beyond what 150a directs (the
RB-21 precedent: its fixer's correction 1, ruled a stop under (lxxxv) and answered by 145a's dated addendum).

## 6. Result

Run form AS PREDICTED. Rows: 11 at the inferred o3e answer (3f-05 among them, the open row the base decides), 4
with no o3e answer inferred, read and recorded with no conflict (3f-10, -12, -14, -16), and two
rows (3f-13 EXPECT, 3f-17 DECISIVE) that differ from a definite inferred o3e answer in a way that changes what
c3f-diag-2 must show. Under 150a and design 7.2 this is a design revision before any gated step; its fix needs a
design change (a dated addendum restating the two rows, and for 3f-13 an owner listing under 131a if 3f moves it),
so under the brief's STOPS the stage stops BEFORE mk-tree: no o3f, no compile, development or diag-2 check spent.
The owner question is drafted from Q-155-119 (b1/c3f/q-155-119-draft.md). Diag budget spent: 1 of 2, no retake.
