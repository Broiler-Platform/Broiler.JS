# c3e-diag-2 reading: the 29 snippets-3e drafts on 3e's candidate o3e, row by row (144a)

Run: `b1/c3e/diag-2` (hashes.txt ff56b070, -c OK), of o3e 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a (tree 92225fbd),
by `b1/c3e/diag-2-command.txt` 277b7524 (diag-1's file with only the commit, the label and the out folder changed).
run-v13.sh rc 0; 'c3e-diag-2 build=0 snippets=29 shutdown=0 warnings=0 errors=0'; diagnostics 0 lines; snippet sums
29 OK; wall 100.9 s (runs.tsv). Compared with the prediction (RB-21-actions.log line 63, from the table of
`diag-1-reading.md` b4340fce) and with c3e-diag-1 (`b1/c3e/diag-1`, hashes.txt 5d390ccc) by cmp of each out file.

Every out file holds exactly two lines, '<name> => <value>' and '# exit=0' (asserted). No Stack overflow, Aborted or
System.*Exception line (grep -l: 0).

## Rows

| Snippet | Class | node | o3d (diag-1) | o3e (diag-2) | predicted | as predicted | cmp with diag-1 | o3e out sum |
|---|---|---|---|---|---|---|---|---|
| 3e-01-arrow-param-block-fn | DECISIVE | `1,number:1,number` | `undefined,undefined:undefined,undefined` | `1,number:1,number` | `1,number:1,number` | yes | differs | 1117f8e1 |
| 3e-02-script-arguments | DECISIVE | `undefined|undefined|ReferenceError` | `object|object|[object Arguments]` | `undefined|undefined|ReferenceError` | `undefined|undefined|ReferenceError` | yes | differs | 57ad2db0 |
| 3e-03-arrow-eval-writes-local | EXPECT | `2|5:5` | `2|5:5` | `2|5:5` | `2|5:5` | yes | same | b870f315 |
| 3e-04-strict-eval-reads-local | DECISIVE | `3` | `3` | `3` | `3` | yes | same | 11e35f9f |
| 3e-05-class-key-eval | DECISIVE | `kx|h` | `ReferenceError|ReferenceError` | `kx|h` | `kx|h` | yes | differs | 96e3cfd4 |
| 3e-06-if-switch-param | EXPECT | `number:number:function` | `number:number:function` | `number:number:function` | `number:number:function` | yes | same | ed112f63 |
| 3e-07-later-lexical | EXPECT | `undefined:undefined` | `undefined:undefined` | `undefined:undefined` | `undefined:undefined` | yes | same | 24edce7e |
| 3e-08-nonsimple-arrow-eval-named | DIAG | `function|fe:undefined|function` | `TypeError:object|function` | `function|fe:object|function` | `function|fe:object|function` | yes | differs | ada84f12 |
| 3e-09-param-eval-vs-body | EXPECT | `1,2|undefined,3` | `1,2|number,3` | `1,2|number,3` | `1,2|number,3` | yes | same | 1f286a9c |
| 3e-10-delete-arguments-holder | EXPECT | `true:true` | `true:true` | `true:true` | `true:true` | yes | same | 2e943dfa |
| 3e-11-eval-declares-arguments | EXPECT | `9:3:4` | `9:3:4` | `9:3:4` | `9:3:4` | yes | same | e6d31039 |
| 3e-12-paren-eval-arrow | EXPECT | `2:1:3` | `2:1:3` | `2:1:3` | `2:1:3` | yes | same | d593202f |
| 3e-13-mapped-unmapped | EXPECT | `2:3:1:1` | `2:3:1:1` | `2:3:1:1` | `2:3:1:1` | yes | same | 8ad90a2d |
| 3e-14-block-arguments-mapped | EXPECT | `function|7:6|function` | `function|7:6|function` | `function|7:6|function` | `function|7:6|function` | yes | same | 9f311d55 |
| 3e-15-global-eval-alias | DECISIVE | `undefined:function:2` | `undefined:TypeError` | `undefined:function:2` | `undefined:function:2` | yes | differs | 9dbb1299 |
| 3e-16-arrow-var-param | DECISIVE | `5:6:function:8` | `undefined:undefined:function:NaN` | `5:6:function:8` | `5:6:function:8` | yes | differs | 5a4b264b |
| 3e-17-mapped-first-in-strict-arrow | DIAG | `9` | `1` | `9` | `9` | yes | differs | 81fbf222 |
| 3e-18-write-only-and-copy-out-arguments | DECISIVE | `1:undefined|1number` | `1:undefined|1number` | `1:undefined|1number` | `1:undefined|1number` | yes | same | 3f9499a7 |
| 3e-19-optional-and-strict-eval | EXPECT | `undefined|s` | `undefined|s` | `undefined|s` | `undefined|s` | yes | same | 977873d9 |
| 3e-20-script-block-function-arguments | EXPECT | `function|function|fa` | `function|function|fa` | `function|function|fa` | `function|function|fa` | yes | same | 9257e972 |
| 3e-21-top-read-then-arrow-eval | DIAG | `undefined|number` | `object|object` | `undefined|number` | `undefined|number` | yes | differs | 8aaa0d9e |
| 3e-22-later-lexical-read | DIAG | `ReferenceError` | `ReferenceError` | `ReferenceError` | `ReferenceError` | yes | same | 32667e31 |
| 3e-23-if-clause-parenthesised-function | DIAG | `undefined` | `function` | `undefined` | `undefined` | yes | differs | 06b1a8ba |
| 3e-24-arrow-var-arguments-block-fn | DECISIVE | `undefined|function|object|1` | `undefined|function|object|1` | `undefined|function|object|1` | `undefined|function|object|1` | yes | same | a1ae1a36 |
| 3e-25-nonsimple-arrow-var-arguments-block-fn | DIAG | `function|object` | `undefined|object` | `function|object` | `function|object` | yes | differs | ef321881 |
| 3e-26-class-field-eval-reads-local | DECISIVE | `fi` | `ReferenceError` | `fi` | `fi` | yes | differs | 101d3d59 |
| 3e-27-heritage-arguments-mapped | DIAG | `9` | `1` | `9` | `9` | yes | differs | c6d9f517 |
| 3e-28-arguments-null-eval | EXPECT | `function|7` | `function|7` | `function|7` | `function|7` | yes | same | cbc8b4a6 |
| 3e-29-script-var-arguments-arrow-eval | DIAG | `e|top|set|set` | `e|top|set|set` | `e|top|set|set` | `e|top|set|set` | yes | same | cd32cbb0 |

## Result

- 29 of 29 rows give the predicted answer; 12 differ from c3e-diag-1 and 17 are byte-equal to it, exactly as
  predicted (the differing ones: 3e-01, 3e-02, 3e-05, 3e-08, 3e-15, 3e-16, 3e-17, 3e-21, 3e-23, 3e-25, 3e-26, 3e-27).
- Every differing row moves toward node: 3e-01, 3e-02, 3e-05, 3e-08 (outer() only), 3e-15, 3e-16, 3e-17, 3e-21, 3e-23, 3e-25, 3e-26, 3e-27.
- o3e at node's answer: 27 rows (o3d: 16); away from node: 2: 3e-08 (outer2's field, `object`, the edition's and
  the model's, design L575-580) and 3e-09 (g's field, `number`, as at o3d; unchanged against 3d).
- The two open rows: 3e-23 `undefined` (node; o3d `function`), 3e-29 `e|top|set|set` (node, as at o3d): read and
  recorded, each at its stated prediction.
- No unpredicted difference, so under 144a there is no design revision and no stop.
