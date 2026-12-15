# c3c-diag-1: the 30 snippets-3c drafts on o3c, read by hand against node's answers (135a)

Stage RB-15 (SJL-15.5 B-1 redo, commit 3c's candidate). Written 2026-12-15 after the run, by the implementer.

## What ran

- Candidate: o3c `d34e52793775c712051de3f35d6d5c58d8543108` (tree `d28b01d06aba7a8d4b50a0251f81e4eda8b4493a`, one
  parent R3 `f711a2b02da8036ccb28cb61110dc5f4b7db6e76`, dangling).
- Command file: `b1/c3c/diag-1-command.txt` (`1f967e44`), 128a's form as `b1/c3b/diag-1-command.txt` (`f6245942`) with
  the commit, label, out folder, snippet folder, its manifest name, the 30 names and the count changed.
- Inputs: `rb14/snippets-3c` (MANIFEST `c31092f5`, `snippets-sha256-check.txt` 30 OK), predicted answers
  `rb14/snippets-3c/expected.tsv` (`a4da4e8e`), node v22's answers `rb14/work/design/node-answers.tsv` (`75a867ed`).
- Run: `run-v13.sh` rc 0, gate PASS 2026-12-15T18:48:09Z, `runs.tsv` rc=0 wall=94.7s (18:48:09Z-18:49:44Z).
  `.out.txt`: `c3c-diag-1 build=0 snippets=30 shutdown=0 warnings=0 errors=0`. The build printed 0 warnings and 0 errors,
  and `diagnostics.txt` has 0 lines. `hashes.txt` is `b130684c`, `-c` OK.
- `snippets=30` counts the copies, not the runs (RB-9c fix SI-4). The 30 runs are shown by the 30 out files below. Each
  file holds exactly two lines, `<name> => <value>` and `# exit=0`. None holds a Stack overflow, Aborted or
  System.*Exception line (grep -l: 0).

## Row by row

Columns: the row's class, o3c's answer (the out file's first line after ` => `), node's answer, the design's predicted
answer at 3c (expected.tsv), and the reading.

| Snippet | Class | o3c | node | Predicted 3c | Reading |
|---|---|---|---|---|---|
| 3c-01-paren-directive-functions | DECISIVE | `false:false` | `false:false` | `false:false` | EQUAL |
| 3c-02-paren-directive-script | EXPECT | `sloppy` | `sloppy` | `sloppy` | EQUAL |
| 3c-03-paren-directive-eval | EXPECT | `number:undefined:number` | `number:undefined:number` | same | EQUAL |
| 3c-04-class-computed-key-function | DECISIVE | `strictKey` | `strictKey` | `strictKey` | EQUAL |
| 3c-05-static-field-function | EXPECT | `true` | `true` | `true` | EQUAL |
| 3c-06-static-field-arrow-store | DIAG | `ReferenceError:undefined` | `ReferenceError:undefined` | same | recorded; node's answer |
| 3c-07-directive-controls | EXPECT | `true:true:false:true` | same | same | EQUAL |
| 3c-08-function-var-noinit-seeded | DECISIVE | `1,2,1` | `1,2,1` | `1,2,1` | EQUAL |
| 3c-09-arrow-var-noinit-seeded | DECISIVE | `1,2,1` | `1,2,1` | `1,2,1` | EQUAL |
| 3c-10-function-decl-named-as-parameter | DECISIVE | `function,number` | `function,number` | same | EQUAL |
| 3c-11-generator-v010 | EXPECT | `2,1` | `2,1` | `2,1` | EQUAL |
| 3c-12-async-v010 | EXPECT | `2,1\|3,1` | `2,1\|3,1` | same | EQUAL |
| 3c-13-methods-v010 | EXPECT | `2,1\|5,1\|6,1\|4` | same | same | EQUAL |
| 3c-14-eval-reads-separate-var | DIAG | `2,1` | `2,1` | `2,1` | recorded; node's answer |
| 3c-15-strict-outer-v010 | EXPECT | `2,1` | `2,1` | `2,1` | EQUAL |
| 3c-16-body-var-not-parameter-control | EXPECT | `outer,inner` | same | same | EQUAL |
| 3c-17-nonsimple-noexpr-control | EXPECT | `3,2\|function` | same | same | EQUAL |
| 3c-18-var-arguments-separate-control | EXPECT | `object,true` | same | same | EQUAL |
| 3c-19-arrow-var-param-single-env | DIAG | `undefined:undefined` | `5:6` | `undefined:undefined` | recorded; differs from node, as the design predicts (R-3c-1, a kept wrong answer) |
| 3c-20-kinds-annexb-control | EXPECT | `function,undefined,undefined,undefined` | same | same | EQUAL |
| 3c-21-kinds-behaviour-control | EXPECT | `123:7:12true:45` | same | same | EQUAL |
| 3c-22-arrow-v010-control | EXPECT | `2,1` | `2,1` | `2,1` | EQUAL |
| 3c-23-dynamic-function-directive-control | EXPECT | `true,false,SyntaxError` | same | same | EQUAL |
| 3c-24-ctorless-instance-field-function | EXPECT | `true:true` | `true:true` | same | EQUAL |
| 3c-25-ctorless-instance-field-arrow-store | DIAG | `ReferenceError:undefined` | same | same | recorded; node's answer |
| 3c-26-ctorless-instance-field-eval-var | EXPECT | `undefined:undefined` | same | same | EQUAL |
| 3c-27-ctorless-instance-field-arguments-mapping | EXPECT | `1` | `1` | `1` | EQUAL |
| 3c-28-ctorless-instance-field-annexb | EXPECT | `undefined` | `undefined` | `undefined` | EQUAL |
| 3c-29-parameter-named-arguments | DIAG | `1,1,2` | `1,1,2` | `1,1,2` | recorded; node's answer |
| 3c-30-paren-directive-non-simple | EXPECT | `false` | `false` | `false` | EQUAL |

## Result

- **DECISIVE and EXPECT (25 rows: 5 DECISIVE, 20 EXPECT):** all 25 are EQUAL to node's answer. No design revision is
  needed, and nothing stops under 135a.
- **DIAG (5 rows), recorded and read:**
  - 3c-06, 3c-14, 3c-25 and 3c-29 give node's answer. Each is the design's predicted 3c answer. The design rated its
    confidence in these rows low (3c-06) or medium (3c-14, 3c-25, 3c-29).
  - 3c-19 gives `undefined:undefined`, the design's predicted answer, where node gives `5:6`. This is R-3c-1, a wrong
    answer 3c keeps on purpose: an arrow without parameter expressions whose body declares a var of a parameter's name
    keeps its single environment. It goes to 3d.
- **Against the design's prediction:** all 30 rows equal it. A python3 -I -B read wrote nothing and checked each out
  file's sha256 against `expected-rows.tsv`'s "predicted 3c output sha256 (v13 row)" column: 30 of 30 equal.
  - Against the "predicted 3b output sha256" column, 9 of 30 are equal. These are exactly the 9 rows the design calls
    unmoved: 3c-07, 3c-16, 3c-17, 3c-18, 3c-19, 3c-20, 3c-21, 3c-22 and 3c-23.
  - So the 21 rows the design predicts to move toward the edition did move. None of them has been run at R3 or 3b, so
    their 3b answers rest on the design's inference, not on a run.
- **Diag budget:** 1 of 1 spent, and no retake.
