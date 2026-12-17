# c3f-diag-2 reading (SJL-15.5 B-1 redo, stage RB-28, commit 3f candidate o3f)

Written by `b1/c3f/work/make_diag2_reading.py` (python3 -I -B, run once) after c3f-diag-2 exited.
Inputs: the final predictions `rb26/predictions-3f-c1.tsv` (8f8cb7fe; column 6 'predicted 3f'),
node's answers `rb24/work/design/node-answers-3f-r2.tsv` (fe70d7b2), c3f-diag-1 on o3e
(`b1/c3f/diag-1/snippets`, hashes def95419) and c3f-diag-2 on o3f f95342dc (`b1/c3f/diag-2/snippets`).

## 1. Run form

c3f-diag-2 build=0 snippets=17 shutdown=0 warnings=0 errors=0 (its .out.txt); each of the 17 out files
is exactly two lines, `<name> => <value>` and `# exit=0` (asserted here for diag-1 and diag-2).

## 2. Row table

| Draft | Class | node | o3e (c3f-diag-1) | o3f (c3f-diag-2) | predicted 3f (column 6) | against diag-1 | diag-2 out sha256 |
|---|---|---|---|---|---|---|---|
| 3f-01-indirect-var-kinds | DECISIVE | `f1,g1,h1,i1` | `,,,` | `f1,g1,h1,i1` | `f1,g1,h1,i1` | differs (moved), toward node | 66078b21 |
| 3f-02-indirect-logical | DECISIVE | `b1,c1,d1` | `,,` | `b1,c1,d1` | `b1,c1,d1` | differs (moved), toward node | dc55ab51 |
| 3f-03-with-var | DECISIVE | `f3\|undefined` | `\|undefined` | `f3\|undefined` | `f3\|undefined` | differs (moved), toward node | b491ca1f |
| 3f-04-dynamic-logical | DECISIVE | `a4\|u4` | `\|` | `a4\|u4` | `a4\|u4` | differs (moved), toward node | e122420c |
| 3f-05-eval-shadow | DIAG | `h5\|h6` | `h5\|h6` | `h5\|h6` | `h5\|h6` | byte-equal | 7e202be7 |
| 3f-06-unchanged-sites | EXPECT | `,l7,e7,w7,` | `,l7,e7,w7,` | `,l7,e7,w7,` | `,l7,e7,w7,` | byte-equal | 30e3203e |
| 3f-07-k7-paren-destructuring | EXPECT | `\|` | `a8\|t8` | `a8\|t8` | `a8\|t8` | byte-equal | 63588b64 |
| 3f-08-k7-jsc238 | EXPECT | `C9\|D9\|function` | `C9\|D9\|function` | `C9\|D9\|function` | `C9\|D9\|function` | byte-equal | c31fa22d |
| 3f-09-class-name-before-statics | EXPECT | `C10\|k\|k1\|D10` | `\|\|\|D10` | `\|\|\|D10` | `\|\|\|D10` | byte-equal | d06f2ba0 |
| 3f-10-store-inference | DIAG | `\|\|` | `\|a11\|` | `\|a11\|` | `\|a11\|` | byte-equal | bde9019a |
| 3f-11-object-and-fields | EXPECT | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | `m,n,x1,[d],get g,,__proto__,#m,f,__proto__` | byte-equal | d00702e8 |
| 3f-12-literal-keys | DIAG | `1000,16,0.5,1000,10,16` | `1000,16,0.5,1000,10,16` | `1000,16,0.5,1000,10,16` | `1000,16,0.5,1000,10,16` | byte-equal | 7a72cc4f |
| 3f-13-direct-eval-global | DECISIVE | `f14\|a14` | `\|` | `f14\|a14` | `f14\|a14` | differs (moved), toward node | 29333ce6 |
| 3f-14-for-head-temps | DIAG | `f15\|C15/C15\|D15` | `0:1\|0:2/0:2\|0:3` | `f15\|C15/C15\|D15` | `f15\|C15/C15\|D15` | differs (moved), toward node | 0d851b95 |
| 3f-15-function-locals | DECISIVE | `f16,g16,a16\|b16\|e16\|c16` | `,,\|\|e16\|c16` | `f16,g16,a16\|b16\|e16\|c16` | `f16,g16,a16\|b16\|e16\|c16` | differs (moved), toward node | bd41df39 |
| 3f-16-direct-eval-in-function | DIAG | `f17\|a17` | `f17\|a17` | `f17\|a17` | `f17\|a17` | byte-equal | 22def447 |
| 3f-17-static-name-field | DECISIVE | `["",""]\|0\|object` | `["",""]\|2\|object` | `["a18",""]\|2\|object` | `["a18",""]\|2\|object` | differs (moved), away from node | 7bd4d010 |

## 3. Result

- 17 of 17 rows at the predicted 3f answer (column 6 of predictions-3f-c1.tsv): no unpredicted difference,
  so no design revision and no stop under 150a and design 7.2's rule.
- Against c3f-diag-1: 8 rows differ, as predicted (3f-01, -02, -03, -04, -13, -14, -15 toward node;
  3f-17 field 1 away from node under A1, its count 2 and `object` equal to diag-1); 9 rows byte-equal
  (3f-05, -06, -07, -08, -09, -10, -11, -12, -16).
- o3f at node's answer on 13 rows (o3e 6); away on 4: 3f-07 and 3f-09 (kept, NE1's 6 half, 149a), 3f-10
  (DIAG, `|a11|` = o3e, R-3f-4, as column 6 states) and 3f-17 (A1, listed under 148a and 153a/154a).
- The PREDICTION line's totals sentence (RB-28-actions.log line 61) read 14 rows at node and 3 away; its
  per-row answers, 3f-10 `|a11|` among them, are all met: a count slip in that sentence only, recorded by a
  CORRECTION line, not a row difference.
- Diag budget for 3f: 2 of 2 spent, no retake.
