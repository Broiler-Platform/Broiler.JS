# c3d-diag-2: the 31 snippets-3d drafts on 3d's final candidate o3d, compared row by row with c3d-diag-1 (138a)

Stage RB-18 (SJL-15.5 B-1 redo, commit 3d's candidate). Written 2026-12-16 after the run, by the implementer.

## What ran

- Object: o3d `34e40da4a6091e5935650fb0a2aa585e0d5e4225` (tree `c88c150bb11c6c28c4760e966231369f84d4684d`, one parent
  o3c `d34e52793775c712051de3f35d6d5c58d8543108`, dangling), 3d's final candidate: c3d-compile-1 0 warnings 0 errors,
  c3d-dev1 CLEAN with devcmp against c3c-dev1 EQUAL; no remake.
- Command file: `b1/c3d/diag-2-command.txt` (`b7df3fb8`) = `b1/c3d/diag-1-command.txt` (`8ee789b3`) with only the
  commit (o3c -> o3d), the label and the out folder changed (11 of 50 ';'-segments).
- Run: `run-v13.sh` rc 0, gate PASS 2026-12-16T06:31:44Z (load1=0.22, procs=none), `runs.tsv` rc=0 wall=107.8s
  (06:31:44Z-06:33:32Z). `.out.txt`: `c3d-diag-2 build=0 snippets=31 shutdown=0 warnings=0 errors=0`. The build printed
  0 warnings and 0 errors; `diagnostics.txt` 0 lines; `snippets-sha256-check.txt` 31 OK. `hashes.txt` is `e14421cc`,
  `-c` OK. Each of the 31 out files holds exactly two lines, `<name> => <value>` and `# exit=0`.

## Row by row (c3d-diag-1 on o3c against c3d-diag-2 on o3d)

Columns: class, o3c's answer (c3d-diag-1), o3d's answer (c3d-diag-2; "same" = equal to o3c's), node's answer ("same" =
equal to o3d's), the first 8 hex of o3d's out file sha256, and the byte comparison of the two out files (`cmp -s`, then
this table's inline python3 -I -B read, nothing else written).

| Snippet | Class | o3c (diag-1) | o3d (diag-2) | node | o3d sum | diag-1 vs diag-2 |
|---|---|---|---|---|---|---|
| 3d-01-arrow-var-param-single-env | DIAG | `undefined:undefined:function` | same | `5:6:function` | `70d451e6` | byte-equal |
| 3d-02-function-var-param-single-env | EXPECT | `1,2,3,4,8,9` | same | same | `608f419d` | byte-equal |
| 3d-03-function-decl-param-single-env | EXPECT | `function,function,function` | same | same | `d4a5f94a` | byte-equal |
| 3d-04-mapped-arguments-var-param | EXPECT | `9,3` | same | same | `021937c6` | byte-equal |
| 3d-05-separate-env-controls | EXPECT | `2,1\|function,1\|2,1` | same | same | `dc36477f` | byte-equal |
| 3d-06-global-creation-order | DIAG | `td06a,td06b,td06c` | same | `td06b,td06a,td06c` | `1113ca27` | byte-equal |
| 3d-07-duplicate-functions-last-wins | EXPECT | `function,2,function,number,function:b` | same | same | `fff5a79d` | byte-equal |
| 3d-08-block-duplicate-functions | EXPECT | `2,2` | same | same | `a2207f9c` | byte-equal |
| 3d-09-tdz-block-switch-class | EXPECT | `ReferenceError,1,ReferenceError,ReferenceError,ReferenceError,7` | same | same | `748bd916` | byte-equal |
| 3d-10-block-shadowing-closures | EXPECT | `o,i,n` | same | same | `e2078385` | byte-equal |
| 3d-11-switch-scope | EXPECT | `function,ReferenceError,function` | same | same | `72f005ff` | byte-equal |
| 3d-12-catch-scopes | EXPECT | `2,undefined,3,in,outer,4` | same | same | `994428a7` | byte-equal |
| 3d-13-for-let-per-iteration | EXPECT | `012,01,aabbuv` | same | same | `89ddc01a` | byte-equal |
| 3d-14-class-scopes | EXPECT | `TypeError,function,undefined,undefined,number` | same | same | `ae5f370e` | byte-equal |
| 3d-15-named-function-expression | EXPECT | `function,TypeError,4,undefined` | same | same | `c5717efc` | byte-equal |
| 3d-16-static-block-var | EXPECT | `o,false,undefined` | same | same | `a79efb4f` | byte-equal |
| 3d-17-global-bindings-kinds | EXPECT | `true,true,false,false,false,true,undefined` | same | same | `604bb26d` | byte-equal |
| 3d-18-eval-var-into-function | EXPECT | `2,3,undefined` | same | same | `c4373a2d` | byte-equal |
| 3d-19-if-clause-and-labelled-functions | EXPECT | `1,2,3` | same | same | `8a2cc6d8` | byte-equal |
| 3d-20-block-function-arguments | DIAG | `function,object` | same | same | `a225a478` | byte-equal |
| 3d-21-hoisting-order-in-body | EXPECT | `functionundefinedfunction` | same | same | `0e5fc7c9` | byte-equal |
| 3d-22-function-lexical-collisions | EXPECT | `5,1` | same | same | `c1a75cff` | byte-equal |
| 3d-23-dynamic-function-var-param | DIAG | `5,function,1,2` | same | same | `72992217` | byte-equal |
| 3d-24-eval-declares-arguments | DIAG | `1,function` | same | same | `e539d7b9` | byte-equal |
| 3d-25-generator-separate-seed | DIAG | `9\|1,1` | same | `1\|1,1` | `1132caef` | byte-equal |
| 3d-26-escaped-declaration-names | EXPECT | `1,2,3,4` | same | same | `53e6e24c` | byte-equal |
| 3d-27-if-clause-function-named-as-parameter | EXPECT | `number,0,number` | same | same | `8a87cbd6` | byte-equal |
| 3d-28-block-var-registered-twice | EXPECT | `2,3,6` | same | same | `44ffb2ce` | byte-equal |
| 3d-29-arrow-body-declares-arguments | EXPECT | `5,7` | same | same | `3f203e6b` | byte-equal |
| 3d-30-for-const-test-rebuilt-function | DIAG | `undefined,2,undefined` | same | same | `e4f50c8d` | byte-equal |
| 3d-31-for-copy-back-nested-static | EXPECT | `02,12,function:5,5` | same | same | `c2fdf553` | byte-equal |

## Result

- **31 of 31 out files byte-equal** between c3d-diag-1 (o3c) and c3d-diag-2 (o3d): no row differs, so 3d changes no
  answer of the 31 drafts, as the design predicts (identity with 3c, design 7.2, every row "unchanged"). Under 138a
  there is no design revision and no stop.
- The two rows where o3c's answer differed from the design's predicted value (diag-1-reading.md: 3d-06
  `td06a,td06b,td06c`, 3d-30 `undefined,2,undefined`) are at o3c's answer on o3d too; both are DIAG rows, recorded.
- Against node: 28 of 31 rows give node's answer at o3d as at o3c; 3d-01 (`undefined:undefined:function`, node
  `5:6:function`; R-3c-1 kept under 137a, R-3d-1 to 3e), 3d-06 (`td06a,td06b,td06c`, node `td06b,td06a,td06c`; o3c and o3d
  give the edition's answer) and 3d-25 (`9|1,1`, node `1|1,1`; R-3c-2 open) do not, at o3c and o3d alike.
- **Diag budget:** 2 of 2 spent (c3d-diag-1, c3d-diag-2), no retake. Step d's inputs are unchanged (138a).
