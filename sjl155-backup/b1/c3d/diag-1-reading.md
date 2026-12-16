# c3d-diag-1: the 31 snippets-3d drafts on o3c's build (the base), read by hand against node's answers (138a)

Stage RB-18 (SJL-15.5 B-1 redo, commit 3d's candidate). Written 2026-12-16 after the run, by the implementer.

## What ran

- Object: o3c `d34e52793775c712051de3f35d6d5c58d8543108` (tree `d28b01d06aba7a8d4b50a0251f81e4eda8b4493a`), the
  committed 3c (sjl-15-5's head). This is 138a's base run: "the 31 drafts on o3c's build".
- Command file: `b1/c3d/diag-1-command.txt` (`8ee789b3`), 128a's form as `b1/c3c/diag-1-command.txt` (`1f967e44`) with
  the label, out folder, snippet folder, the 31 names and the count changed; the commit kept.
- Inputs: `rb17/snippets-3d` (MANIFEST `70ef0f8a`, `snippets-sha256-check.txt` 31 OK), the design's predicted answers
  `rb17/snippets-3d/expected.tsv` (`97551c39`; the predicted 3c answer, equal to the predicted 3d answer on every row),
  node v22's answers `rb17/work/design/node-answers-r2.tsv` (`f84fea79`), the full table `expected-rows.tsv`
  (`4235281f`).
- Run: `run-v13.sh` rc 0, gate PASS 2026-12-16T06:14:05Z (load1=0.14, procs=none), `runs.tsv` rc=0 wall=136.2s
  (06:14:05Z-06:16:21Z). `.out.txt`: `c3d-diag-1 build=0 snippets=31 shutdown=0 warnings=0 errors=0`. The build printed
  0 warnings and 0 errors, and `diagnostics.txt` has 0 lines. `hashes.txt` is `95f34bc1`, `-c` OK.
- `snippets=31` counts the copies, not the runs (RB-9c fix SI-4). The 31 runs are shown by the 31 out files below. Each
  file holds exactly two lines, `<name> => <value>` and `# exit=0`. None holds a Stack overflow, Aborted or
  System.*Exception line (grep -l: 0).

## Row by row

Columns: the row's class, o3c's answer (the out file's first line after ` => `), node's answer, the design's predicted
answer (expected.tsv), and the reading. "same" means equal to o3c's answer.

| Snippet | Class | o3c | node | Predicted | Reading |
|---|---|---|---|---|---|
| 3d-01-arrow-var-param-single-env | DIAG | `undefined:undefined:function` | `5:6:function` | same | EQUAL to the prediction; differs from node (R-3c-1, kept under 137a) |
| 3d-02-function-var-param-single-env | EXPECT | `1,2,3,4,8,9` | same | same | EQUAL to the prediction; node's answer |
| 3d-03-function-decl-param-single-env | EXPECT | `function,function,function` | same | same | EQUAL to the prediction; node's answer |
| 3d-04-mapped-arguments-var-param | EXPECT | `9,3` | same | same | EQUAL to the prediction; node's answer |
| 3d-05-separate-env-controls | EXPECT | `2,1\|function,1\|2,1` | same | same | EQUAL to the prediction; node's answer |
| 3d-06-global-creation-order | DIAG | `td06a,td06b,td06c` | `td06b,td06a,td06c` | `td06b,td06a,td06c` | DIFFERS from the prediction; not node's answer; recorded and read below |
| 3d-07-duplicate-functions-last-wins | EXPECT | `function,2,function,number,function:b` | same | same | EQUAL to the prediction; node's answer |
| 3d-08-block-duplicate-functions | EXPECT | `2,2` | same | same | EQUAL to the prediction; node's answer |
| 3d-09-tdz-block-switch-class | EXPECT | `ReferenceError,1,ReferenceError,ReferenceError,ReferenceError,7` | same | same | EQUAL to the prediction; node's answer |
| 3d-10-block-shadowing-closures | EXPECT | `o,i,n` | same | same | EQUAL to the prediction; node's answer |
| 3d-11-switch-scope | EXPECT | `function,ReferenceError,function` | same | same | EQUAL to the prediction; node's answer |
| 3d-12-catch-scopes | EXPECT | `2,undefined,3,in,outer,4` | same | same | EQUAL to the prediction; node's answer |
| 3d-13-for-let-per-iteration | EXPECT | `012,01,aabbuv` | same | same | EQUAL to the prediction; node's answer |
| 3d-14-class-scopes | EXPECT | `TypeError,function,undefined,undefined,number` | same | same | EQUAL to the prediction; node's answer |
| 3d-15-named-function-expression | EXPECT | `function,TypeError,4,undefined` | same | same | EQUAL to the prediction; node's answer |
| 3d-16-static-block-var | EXPECT | `o,false,undefined` | same | same | EQUAL to the prediction; node's answer |
| 3d-17-global-bindings-kinds | EXPECT | `true,true,false,false,false,true,undefined` | same | same | EQUAL to the prediction; node's answer |
| 3d-18-eval-var-into-function | EXPECT | `2,3,undefined` | same | same | EQUAL to the prediction; node's answer |
| 3d-19-if-clause-and-labelled-functions | EXPECT | `1,2,3` | same | same | EQUAL to the prediction; node's answer |
| 3d-20-block-function-arguments | DIAG | `function,object` | same | same | EQUAL to the prediction; node's answer |
| 3d-21-hoisting-order-in-body | EXPECT | `functionundefinedfunction` | same | same | EQUAL to the prediction; node's answer |
| 3d-22-function-lexical-collisions | EXPECT | `5,1` | same | same | EQUAL to the prediction; node's answer |
| 3d-23-dynamic-function-var-param | DIAG | `5,function,1,2` | same | same | EQUAL to the prediction; node's answer |
| 3d-24-eval-declares-arguments | DIAG | `1,function` | same | same | EQUAL to the prediction; node's answer |
| 3d-25-generator-separate-seed | DIAG | `9\|1,1` | `1\|1,1` | same | EQUAL to the prediction; differs from node (R-3c-2, open) |
| 3d-26-escaped-declaration-names | EXPECT | `1,2,3,4` | same | same | EQUAL to the prediction; node's answer |
| 3d-27-if-clause-function-named-as-parameter | EXPECT | `number,0,number` | same | same | EQUAL to the prediction; node's answer |
| 3d-28-block-var-registered-twice | EXPECT | `2,3,6` | same | same | EQUAL to the prediction; node's answer |
| 3d-29-arrow-body-declares-arguments | EXPECT | `5,7` | same | same | EQUAL to the prediction; node's answer |
| 3d-30-for-const-test-rebuilt-function | DIAG | `undefined,2,undefined` | same | `undefined,2,number` | DIFFERS from the prediction; node's answer; recorded and read below |
| 3d-31-for-copy-back-nested-static | EXPECT | `02,12,function:5,5` | same | same | EQUAL to the prediction; node's answer |

## Result

- **EXPECT (24 rows):** all 24 give the design's predicted answer, and each is node's answer.
- **DIAG (7 rows), recorded and read:**
  - 3d-20, 3d-23 and 3d-24 give the predicted answer, which is node's (3d-20's edition answer is `object,object`; the
    kept AB1 answer, as the design says).
  - 3d-01 gives `undefined:undefined:function`, the predicted answer, where node gives `5:6:function`. This is R-3c-1,
    kept at 3d under 137a (its first two parts are 3c-19's recorded answer).
  - 3d-25 gives `9|1,1`, the predicted answer (the RB-15 reviewer's reading), where node gives `1|1,1` (R-3c-2, open).
  - **3d-06 differs from the prediction.** o3c gives `td06a,td06b,td06c`, the edition's answer (GlobalDeclarationInstantiation
    creates the function binding first), where the design predicted `td06b,td06a,td06c` (node's; "inference, medium:
    VisitProgram creates globals in the list order"). Read (o3c's VisitProgram as text, `b1/c3d/read/o3c`, L100-160):
    VisitProgram collects the top-level function declarations apart (`CollectTopLevelFunctionDeclarations`, L106)
    from the hoisting list it walks (L154ff); the global creation order is therefore not the list's alone. The order
    of creation was not traced further [read, not traced]. The design's basis for this row was an inference.
  - **3d-30 differs from the prediction.** o3c gives `undefined,2,undefined`, node's (and the edition's) answer, where
    the design predicted `undefined,2,number` ("inference, low (open): the rebuilt body hoists nothing at o3c
    (HoistingScope null), so the var's assignment may reach the global object"). So at o3c the rebuilt function's
    `var t` does not reach the global object; the mechanism was not traced [not traced]. The design's basis for this
    row was an inference marked low and open.
- **Against the design's prediction:** 29 of 31 rows equal it; 3d-06 and 3d-30 (both DIAG, both inference rows) do not.
  A python3 -I -B read wrote nothing and checked each out file's sha256 against `expected-rows.tsv`'s "predicted 3d
  output sha256 (v13 row)" column: 29 of 31 equal, the two others being exactly 3d-06 and 3d-30.
- **What this means for 3d (138a):** under 138a and the brief, a base answer that differs from the design's prediction
  is recorded and read; it is not a stop by itself. The decisive comparison is c3d-diag-1 against c3d-diag-2, row by
  row: the design's property is 3d's identity with 3c, so c3d-diag-2 is predicted to give these 31 answers, 3d-06
  `td06a,td06b,td06c` and 3d-30 `undefined,2,undefined` included, and every out file byte-equal to this run's. The
  design's predicted answers for 3d-06 and 3d-30 (the same at 3c and 3d) are recorded here as not holding at 3c; that
  is a records fact for 3d's review and the report, not a design change (no code or prediction of 3d's identity rests
  on them).
- **Diag budget:** 1 of 2 spent (c3d-diag-1), no retake.
