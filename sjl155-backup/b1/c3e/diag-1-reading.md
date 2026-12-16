# c3e-diag-1 reading: the 29 snippets-3e drafts on o3d's build (144a, the base)

Run: `b1/c3e/diag-1` (hashes.txt 5d390ccc, -c OK), of o3d 34e40da4a6091e5935650fb0a2aa585e0d5e4225 (tree c88c150b),
by the command file `b1/c3e/diag-1-command.txt` c3e154bf. run-v13.sh rc 0; 'c3e-diag-1 build=0 snippets=29 shutdown=0
warnings=0 errors=0'; diagnostics 0 lines; snippet sums 29 OK; wall 123.1 s (runs.tsv). Read by hand against node
v22.23.5's answers (`rb20/work/design/node-answers-r2.tsv` de8bfbd0) and the design's inferred o3d answers
(`rb20/snippets-3e/expected-rows.tsv` 05877666 column 5; design-3e 7.2), under the reading rule of the PREDICTION
(RB-21-actions.log line 34): a base answer that differs from the inferred prediction is recorded and read; it is a
design revision only if it changes what 3e's diag-2 must show.

Every out file holds exactly two lines, '<name> => <value>' and '# exit=0' (asserted). No Stack overflow, Aborted or
System.*Exception line (grep -l: 0).

## Rows

| Snippet | Class | node | inferred o3d | o3d (observed) | as inferred | 3e vs 3d (design) |
|---|---|---|---|---|---|---|
| 3e-01-arrow-param-block-fn | DECISIVE | `1,number:1,number` | `undefined,undefined:undefined,undefined` | `undefined,undefined:undefined,undefined` | yes | toward |
| 3e-02-script-arguments | DECISIVE | `undefined|undefined|ReferenceError` | `undefined|object|[object Arguments]` | `object|object|[object Arguments]` | NO | toward |
| 3e-03-arrow-eval-writes-local | EXPECT | `2|5:5` | `2|5:5` | `2|5:5` | yes | unchanged |
| 3e-04-strict-eval-reads-local | DECISIVE | `3` | `3` | `3` | yes | unchanged |
| 3e-05-class-key-eval | DECISIVE | `kx|h` | `ReferenceError|ReferenceError` | `ReferenceError|ReferenceError` | yes | toward |
| 3e-06-if-switch-param | EXPECT | `number:number:function` | `number:number:function` | `number:number:function` | yes | unchanged |
| 3e-07-later-lexical | EXPECT | `undefined:undefined` | `undefined:undefined` | `undefined:undefined` | yes | unchanged |
| 3e-08-nonsimple-arrow-eval-named | DIAG | `function|fe:undefined|function` | `undefined|TypeError:undefined|function` | `TypeError:object|function` | NO | toward |
| 3e-09-param-eval-vs-body | EXPECT | `1,2|undefined,3` | `1,2|undefined,3` | `1,2|number,3` | NO | unchanged |
| 3e-10-delete-arguments-holder | EXPECT | `true:true` | `true:true` | `true:true` | yes | unchanged |
| 3e-11-eval-declares-arguments | EXPECT | `9:3:4` | `9:3:4` | `9:3:4` | yes | unchanged |
| 3e-12-paren-eval-arrow | EXPECT | `2:1:3` | `2:1:3` | `2:1:3` | yes | unchanged |
| 3e-13-mapped-unmapped | EXPECT | `2:3:1:1` | `2:3:1:1` | `2:3:1:1` | yes | unchanged |
| 3e-14-block-arguments-mapped | EXPECT | `function|7:6|function` | `function|7:6|function` | `function|7:6|function` | yes | unchanged |
| 3e-15-global-eval-alias | DECISIVE | `undefined:function:2` | `undefined:TypeError` | `undefined:TypeError` | yes | toward |
| 3e-16-arrow-var-param | DECISIVE | `5:6:function:8` | `undefined:undefined:function:NaN` | `undefined:undefined:function:NaN` | yes | toward |
| 3e-17-mapped-first-in-strict-arrow | DIAG | `9` | `1` | `1` | yes | toward |
| 3e-18-write-only-and-copy-out-arguments | DECISIVE | `1:undefined|1number` | `1:undefined|1number` | `1:undefined|1number` | yes | unchanged |
| 3e-19-optional-and-strict-eval | EXPECT | `undefined|s` | `undefined|s` | `undefined|s` | yes | unchanged |
| 3e-20-script-block-function-arguments | EXPECT | `function|function|fa` | `function|function|fa` | `function|function|fa` | yes | unchanged |
| 3e-21-top-read-then-arrow-eval | DIAG | `undefined|number` | `object|object` | `object|object` | yes | toward |
| 3e-22-later-lexical-read | DIAG | `ReferenceError` | `undefined` | `ReferenceError` | NO | toward |
| 3e-23-if-clause-parenthesised-function | DIAG | `undefined` | `open` | `function` | open | open |
| 3e-24-arrow-var-arguments-block-fn | DECISIVE | `undefined|function|object|1` | `undefined|function|object|1` | `undefined|function|object|1` | yes | unchanged |
| 3e-25-nonsimple-arrow-var-arguments-block-fn | DIAG | `function|object` | `undefined|object` | `undefined|object` | yes | toward |
| 3e-26-class-field-eval-reads-local | DECISIVE | `fi` | `ReferenceError` | `ReferenceError` | yes | toward |
| 3e-27-heritage-arguments-mapped | DIAG | `9` | `1` | `1` | yes | toward |
| 3e-28-arguments-null-eval | EXPECT | `function|7` | `function|7` | `function|7` | yes | unchanged |
| 3e-29-script-var-arguments-arrow-eval | DIAG | `e|top|set|set` | `open` | `e|top|set|set` | open | open |

## Totals

- 23 rows gave the inferred o3d answer: 3e-01, 3e-03, 3e-04, 3e-05, 3e-06, 3e-07, 3e-10, 3e-11, 3e-12, 3e-13, 3e-14, 3e-15, 3e-16, 3e-17, 3e-18, 3e-19, 3e-20, 3e-21, 3e-24, 3e-25, 3e-26, 3e-27, 3e-28.
- 4 rows differ from the inferred o3d answer: 3e-02, 3e-08, 3e-09, 3e-22 (read below).
- 2 open rows (no o3d answer inferred): 3e-23, 3e-29.
- o3d at node's answer: 16 rows; away from node: 13 rows.

## The rows read

- **3e-02-script-arguments**: o3d `object|object|[object Arguments]`, node `undefined|undefined|ReferenceError`. DIFFERS from the inferred o3d answer in field 1 (the program-level arrow reads `object`, not `undefined`); fields 2-3 as inferred. 3e is predicted at node on all three fields (design 3.1 item 1: the arguments branch leaves a program root to the ordinary resolution), so what diag-2 must show is unchanged.
- **3e-08-nonsimple-arrow-eval-named**: o3d `TypeError:object|function`, node `function|fe:undefined|function`. DIFFERS from the inferred o3d answer. outer() gives `TypeError`: the call of the undefined `eval` binding throws inside the try, so the whole first part is the error name (the inferred `undefined|TypeError` could not be printed by this draft). outer2() gives `object|function`: the edition's and the model's first field (design L579-580), where the design inferred node's `undefined`. 3e moves outer() only (the row's '3e vs 3d': toward (first part); design 3.4, R-3c-7) and none of the node-not-edition shapes (design L575-580, which names this second field), so diag-2 must show `function|fe:object|function`. The design column 'predicted 3e (recommended)' = node read outer2 at node from the wrong o3d inference; the relation it rests on is unchanged.
- **3e-09-param-eval-vs-body**: o3d `1,2|number,3`, node `1,2|undefined,3`. DIFFERS from the inferred o3d answer in g() (`number`, not `undefined`): o3d is not at node here. The design predicts 3e unchanged against 3d (7.2 'unchanged'; L685: 'moved' against `$REF` only; mechanism: the boundary, CI-13, unchanged), so diag-2 must show o3d's `1,2|number,3`. A non-node row at 3d and 3e (as 3d-06 is), carried to the session.
- **3e-22-later-lexical-read**: o3d `ReferenceError`, node `ReferenceError`. DIFFERS from the inferred o3d answer (`undefined`): o3d already gives node's `ReferenceError`. 3e is predicted at node (the entry list from AnnexBAlias), the same value, so this row will not move against diag-1.
- **3e-23-if-clause-parenthesised-function**: o3d `function`, node `undefined`. OPEN (no o3d answer inferred): o3d gives `function` (the leaked binding, one of the design's two inferences); node `undefined`. 3e is predicted at node (IsIfClauseFunction, 141a): read and recorded at diag-2.
- **3e-29-script-var-arguments-arrow-eval**: o3d `e|top|set|set`, node `e|top|set|set`. OPEN (no o3d answer inferred): o3d gives `e|top|set|set`, node's answer. 3e is predicted at node (the guard deleted with the root's object): read and recorded at diag-2; the same value as here.

## What c3e-diag-2 must show (fixed here, before its PREDICTION)

No base answer changes a relation the design states for 3e: every row keeps its design direction (12 toward node, 15
unchanged, 2 open). Two predicted values follow the base instead of the design's value column, each by the design's
own statements: 3e-08 (outer2 at the edition's `object`, which 3e does not move, L575-580) and 3e-09 (unchanged against
3d, at o3d's `number`). So no design revision is needed and there is no stop. Per row, 3e's predicted answer and its
relation to this run:

| Snippet | predicted 3e | against c3e-diag-1 |
|---|---|---|
| 3e-01-arrow-param-block-fn | `1,number:1,number` | differs (toward node) |
| 3e-02-script-arguments | `undefined|undefined|ReferenceError` | differs (toward node) |
| 3e-03-arrow-eval-writes-local | `2|5:5` | equal |
| 3e-04-strict-eval-reads-local | `3` | equal |
| 3e-05-class-key-eval | `kx|h` | differs (toward node) |
| 3e-06-if-switch-param | `number:number:function` | equal |
| 3e-07-later-lexical | `undefined:undefined` | equal |
| 3e-08-nonsimple-arrow-eval-named | `function|fe:object|function` | differs (toward node) |
| 3e-09-param-eval-vs-body | `1,2|number,3` | equal |
| 3e-10-delete-arguments-holder | `true:true` | equal |
| 3e-11-eval-declares-arguments | `9:3:4` | equal |
| 3e-12-paren-eval-arrow | `2:1:3` | equal |
| 3e-13-mapped-unmapped | `2:3:1:1` | equal |
| 3e-14-block-arguments-mapped | `function|7:6|function` | equal |
| 3e-15-global-eval-alias | `undefined:function:2` | differs (toward node) |
| 3e-16-arrow-var-param | `5:6:function:8` | differs (toward node) |
| 3e-17-mapped-first-in-strict-arrow | `9` | differs (toward node) |
| 3e-18-write-only-and-copy-out-arguments | `1:undefined|1number` | equal |
| 3e-19-optional-and-strict-eval | `undefined|s` | equal |
| 3e-20-script-block-function-arguments | `function|function|fa` | equal |
| 3e-21-top-read-then-arrow-eval | `undefined|number` | differs (toward node) |
| 3e-22-later-lexical-read | `ReferenceError` | equal |
| 3e-23-if-clause-parenthesised-function | `undefined` | differs (toward node) |
| 3e-24-arrow-var-arguments-block-fn | `undefined|function|object|1` | equal |
| 3e-25-nonsimple-arrow-var-arguments-block-fn | `function|object` | differs (toward node) |
| 3e-26-class-field-eval-reads-local | `fi` | differs (toward node) |
| 3e-27-heritage-arguments-mapped | `9` | differs (toward node) |
| 3e-28-arguments-null-eval | `function|7` | equal |
| 3e-29-script-var-arguments-arrow-eval | `e|top|set|set` | equal |

Counts: 12 rows predicted to differ from c3e-diag-1 (3e-01, 3e-02, 3e-05, 3e-08, 3e-15, 3e-16, 3e-17, 3e-21, 3e-23, 3e-25, 3e-26, 3e-27), 17 predicted byte-equal (the 15
unchanged rows, 3e-09 included, and 3e-22 and 3e-29, already at node's answer on o3d). Every predicted 3e answer is
node's except 3e-08 (its outer2 field) and 3e-09 (its g field). Any other c3e-diag-2 answer is an unpredicted
difference (144a): diagnosed against the design before any gated step.
