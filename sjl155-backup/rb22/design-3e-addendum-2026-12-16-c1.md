# SJL-15.5 B-1 redo, stage RB-22 part A: a dated addendum to the design of commit 3e (written 2026-12-16)

## 0. Header

- **Date:** 2026-12-16. **Stage:** RB-22 (B1_STAGE=RB-22), part A, the addendum writer. Paper only: no build, run,
  launch, dotnet, node, gated or diag run; no code change; o3e `9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a` stays as made
  (ruling (lxxxvi), records L1155).
- **Version c1** (corrected on 2026-12-16 by the RB-22 part-A fixer after three review lenses): this text is the
  whole addendum and supersedes version 642cd921 at `s155/rb22/design-3e-addendum-2026-12-16.md`, which stays at its
  path unchanged and listed in the cont list (L5391). The corrected text has a new path because the cont list lists
  each path once (v13 README L410, "a changed file gets a new path"); the DEPARTURE is at actions-v13.log L24654.
  Section F lists every change from 642cd921, finding by finding. The rest of the text is 642cd921's, unchanged.
- **Answers served, quoted verbatim** (copied mechanically from `common-rules-1118-reconstructed.md` `b42afa28`, line
  1154, the whole line; checked as a substring of the records file when this text was hashed, RB-22-actions.log):

> - Owner answers (2026-12-16, AskUserQuestion, VERBATIM option labels): 145a Q-155-113 (the diag misses, 144a): "Dated addendum (Recommended)" - a dated addendum to design-3e (the frozen design unedited) records 3d's observed answers on 3e-02, 3e-08, 3e-09 and 3e-22 and restates 3e's: 3e-08's second field is object (the edition's answer); 3e-09 stays number, a non-node row at 3d and 3e, placed at 3g on R4's list; 3e-22 has no move. A reviewed paper step, no code change, no run; blocks 3e's gated stage until accepted. 146a Q-155-114 (the unlisted arrow 'var arguments' move, 131a): "List it, 3g (Recommended)" - listed as a 3e answer change (away to away, gated reach 0); the family goes to 3g with R-3e-9 under 142a; one dated text, with 145a's addendum or on its own; no code change, no run; blocks 3e's gated stage until recorded.

- **Ruling served** (records L1155, ruling (lxxxvi)): one dated text for both answers, at this path, also carrying the
  L492-494 cite correction (section C) and the resolution of design L579-580 against `expected.tsv` on 3e-08 (section
  A.3). The ruling and the brief cite 'L578-579'. The sentence "Node not the edition: 3e-08's second field" is at
  design L579-580, and L578 before it holds "3e moves none of them". This text cites L579-580 for the sentence and
  L578 on its own. The session accepts it if the part-A verifier passes and no owner question arises, else the stage stops after
  part A.

## 0.1 Scope, and what this addendum supersedes

**Scope:** commit 3e and later commits that cite 3e's design. `rb20/design-3e.md` `dbd571f5` (1106 lines) stays frozen
and is not edited; where a line below is superseded, the design's text stays as written and this addendum governs.
Nothing here changes o3e, its message `b1/c3e/message-3e-c1.txt` `a103d0bd`, the admit list, the allow file or any
v13 file. The message does not list section B's family; B.4 records this.

| Design-3e line (dbd571f5) or package file | What it says | Superseded by |
|---|---|---|
| L473 | R-3d-1's cite "ModelFacts L491-493" | C: o3d ModelFacts **L492-494** (ruling (lxxxiii), records L1148) |
| L654 (7.2, 3e-02) | predicted o3d `undefined\|object\|[object Arguments]` (medium) | A.1: observed o3d `object\|object\|[object Arguments]`; 3e's answer unchanged (node's) |
| L660 (7.2, 3e-08) | predicted o3d `undefined\|TypeError:undefined\|function` (low); predicted 3e "node" | A.1, A.3: observed o3d `TypeError:object\|function`; 3e's answer `function\|fe:object\|function` (second field object, the edition's) |
| L661 (7.2, 3e-09) | predicted o3d "same" (= node `1,2\|undefined,3`, medium); 3e "same" | A.1, A.4: observed o3d `1,2\|number,3`; 3e's answer `1,2\|number,3` (a non-node row at 3d and 3e, to 3g on R4's list) |
| L674 (7.2, 3e-22) | predicted o3d `undefined`; 3e vs 3d "toward (K1)" | A.1, A.5: observed o3d `ReferenceError` (node's); 3e vs 3d **unchanged** (no move at 3e) |
| L675, L681 (7.2, 3e-23, 3e-29) | o3d [open] | A.1: observed o3d `function` (3e-23) and `e\|top\|set\|set` (3e-29); 3e's answers unchanged (node's) |
| L683-685 (7.2 totals) | 12 toward node (3e-01, -02, -05, -08, -15, -16, -17, -21, **-22**, -25, -26, -27); 2 open; 15 unchanged | A.6: 12 toward node (3e-01, -02, -05, -08, -15, -16, -17, -21, **-23**, -25, -26, -27); 17 unchanged (3e-22 and 3e-29 among them); 0 open |
| L579-580 (5, "Node not the edition: 3e-08's second field") against `rb20/snippets-3e/expected.tsv` `c058dc61` L9 | the field is node-not-edition, yet expected.tsv predicts node's `undefined` for it | A.3: the field's 3e answer is `object`, the edition's; expected.tsv L9's value is superseded |
| `expected.tsv` `c058dc61` L9, L10 | 3e-08 `function\|fe:undefined\|function`; 3e-09 `1,2\|undefined,3` | A.2: `function\|fe:object\|function`; `1,2\|number,3` (the restated 29-row column) |
| `expected-rows.tsv` `05877666` L3, L9, L10, L23, L24, L30, column 5 (predicted o3d) | inferred values | A.1's observed o3d column |
| `expected-rows.tsv` L9 and L10 column 12 ("3e vs node (recommended)": `equal`); L23 column 10 (`toward`) | | 3e-08 and 3e-09: not equal to node (A.3, A.4); 3e-22: unchanged against 3d (A.5) |
| L264 (3.1 item 3: a `var arguments` alone "now unmapped: unobservable (nothing reads it)") | | B: not for an arrow's own `var arguments` with no block function `arguments`, which 146a lists as a 3e answer change |
| L578 ("... and R-3e-9: 3e moves none of them") | | B: 3e moves the two shapes of section B (away to away); the family goes to 3g with R-3e-9 under 142a |
| L572 (R-3e-9 "kept at 3e") | | Not superseded in its shape: R-3e-9's own shape (`typeof arguments` before the arrow's `var`) is unchanged at 3e (B.2). It is placed at 3g by 142a. Section B's family is a separate, listed move (146a) |

Nothing else in design-3e is superseded: sections 3 (the change), 6 (step c), 9 (predictions per step), 10 (the allow
file) and 12 (Q-155-110 held in its on-stop form, L934-948) stand; section D confirms section 9 on paper.

## A. 145a (Q-155-113): 3d's observed answers on the diag rows, and 3e's restated

### A.1 The rows (each cell cited from its file and line)

Files: design `rb20/design-3e.md` dbd571f5 (7.2 table, L651-681); `rb20/snippets-3e/expected-rows.tsv` 05877666
(column 5, the inferred o3d answer); `b1/c3e/diag-1-reading.md` b4340fce (the o3d observed column, its table L16-46);
`rb20/snippets-3e/expected.tsv` c058dc61 (the design's 3e answer); `b1/c3e/diag-2-reading.md` 76ad3315 (the o3e
observed column, its table L14-44); `rb20/work/design/node-answers-r2.tsv` de8bfbd0 (node v22.23.5). Each observed
value is also the first line of the run's out file (`b1/c3e/diag-1/snippets/<name>.out.txt`,
`b1/c3e/diag-2/snippets/<name>.out.txt`, sums at the `hashes.txt` lines given), read by
`rb22/work/compare_3e_column.py` into `rb22/work/restated-3e-vs-diag2.tsv` (A.2).

| Row | Design's inferred o3d | Diag-1 observed o3d | Design's 3e | Diag-2 observed o3e | Node | Restated 3e (145a) |
|---|---|---|---|---|---|---|
| 3e-02-script-arguments | `undefined\|object\|[object Arguments]` (design L654; rows L3 col 5) | `object\|object\|[object Arguments]` (diag-1-reading L19; diag-1 hashes.txt L14 `ae41848a`) | `undefined\|undefined\|ReferenceError` (expected.tsv L3; design L654 "node") | `undefined\|undefined\|ReferenceError` (diag-2-reading L17; diag-2 hashes.txt L14 `57ad2db0`) | `undefined\|undefined\|ReferenceError` (node-answers-r2 L2) | `undefined\|undefined\|ReferenceError` (unchanged; toward node) |
| 3e-08-nonsimple-arrow-eval-named | `undefined\|TypeError:undefined\|function` (design L660; rows L9 col 5) | `TypeError:object\|function` (diag-1-reading L25; hashes.txt L20 `d184dcd0`) | `function\|fe:undefined\|function` (expected.tsv L9; design L660 "node") | `function\|fe:object\|function` (diag-2-reading L23; hashes.txt L20 `ada84f12`) | `function\|fe:undefined\|function` (node-answers-r2 L8) | **`function\|fe:object\|function`**: second field object, the edition's answer (A.3) |
| 3e-09-param-eval-vs-body | `1,2\|undefined,3` (design L661 "same (medium)"; rows L10 col 5) | `1,2\|number,3` (diag-1-reading L26; hashes.txt L21 `1f286a9c`) | `1,2\|undefined,3` (expected.tsv L10; design L661 "same") | `1,2\|number,3` (diag-2-reading L24; hashes.txt L21 `1f286a9c`) | `1,2\|undefined,3` (node-answers-r2 L9) | **`1,2\|number,3`**: stays number, a non-node row at 3d and 3e (A.4) |
| 3e-22-later-lexical-read | `undefined` (design L674; rows L23 col 5) | `ReferenceError` (diag-1-reading L39; hashes.txt L34 `32667e31`) | `ReferenceError` (expected.tsv L23; design L674 "node (every option)") | `ReferenceError` (diag-2-reading L37; hashes.txt L34 `32667e31`) | `ReferenceError` (node-answers-r2 L22) | `ReferenceError`: **no move** at 3e (A.5) |
| 3e-23-if-clause-parenthesised-function (open) | [open] (design L675; rows L24 col 5 `open`) | `function` (diag-1-reading L40; hashes.txt L35 `700d38a6`) | `undefined` (expected.tsv L24; design L675 "node (Q-155-108 option 1)") | `undefined` (diag-2-reading L38; hashes.txt L35 `06b1a8ba`) | `undefined` (node-answers-r2 L23) | `undefined` (unchanged; the open o3d answer is now `function`, so 3e moves toward node) |
| 3e-29-script-var-arguments-arrow-eval (open) | [open] (design L681; rows L30 col 5 `open`) | `e\|top\|set\|set` (diag-1-reading L46; hashes.txt L41 `cd32cbb0`) | `e\|top\|set\|set` (expected.tsv L30; design L681 "node (Q-155-108 option 1)") | `e\|top\|set\|set` (diag-2-reading L44; hashes.txt L41 `cd32cbb0`) | `e\|top\|set\|set` (node-answers-r2 L29) | `e\|top\|set\|set` (unchanged; no move at 3e: o3d already at node) |

The other 23 rows: diag-1 gave the inferred o3d answer and diag-2 the design's 3e answer on each (diag-1-reading
L50; diag-2-reading L48 with `restated-3e-vs-diag2.tsv`); they are not restated.

### A.2 The restated 29-row 3e column equals c3e-diag-2 on 29 of 29 rows

The restated column is `expected.tsv` c058dc61 (L2-L30) with only the two values 145a restates: 3e-08 (L9)
`function|fe:object|function` and 3e-09 (L10) `1,2|number,3`. Each row's implied out file is `<name> => <value>` and
`# exit=0` (the run's form, diag-1-reading L11, diag-2-reading L9); its sha256 is compared with the sum diag-2's
`hashes.txt` lists for the out file and with the out file's own sum (`rb22/work/compare_3e_column.py`, python3 -I -B,
cwd `rb22/work`, run 2026-12-16T16:46:37Z; output `rb22/work/restated-3e-vs-diag2.tsv`, its last line
`RESULT restated 3e column vs c3e-diag-2: 29 of 29 rows equal by out file sum`):

| Row | Restated 3e | Implied out sum = diag-2 hashes.txt line: listed sum = out file sum | Diag-1 out sum (same hashes.txt line) |
|---|---|---|---|
| 3e-01 | `1,number:1,number` | L13 `1117f8e1` | `46d47ca9` |
| 3e-02 | `undefined\|undefined\|ReferenceError` | L14 `57ad2db0` | `ae41848a` |
| 3e-03 | `2\|5:5` | L15 `b870f315` | `b870f315` |
| 3e-04 | `3` | L16 `11e35f9f` | `11e35f9f` |
| 3e-05 | `kx\|h` | L17 `96e3cfd4` | `b21c3d5b` |
| 3e-06 | `number:number:function` | L18 `ed112f63` | `ed112f63` |
| 3e-07 | `undefined:undefined` | L19 `24edce7e` | `24edce7e` |
| 3e-08 | `function\|fe:object\|function` | L20 `ada84f12` | `d184dcd0` |
| 3e-09 | `1,2\|number,3` | L21 `1f286a9c` | `1f286a9c` |
| 3e-10 | `true:true` | L22 `2e943dfa` | `2e943dfa` |
| 3e-11 | `9:3:4` | L23 `e6d31039` | `e6d31039` |
| 3e-12 | `2:1:3` | L24 `d593202f` | `d593202f` |
| 3e-13 | `2:3:1:1` | L25 `8ad90a2d` | `8ad90a2d` |
| 3e-14 | `function\|7:6\|function` | L26 `9f311d55` | `9f311d55` |
| 3e-15 | `undefined:function:2` | L27 `9dbb1299` | `fe83ae08` |
| 3e-16 | `5:6:function:8` | L28 `5a4b264b` | `70a8c3b8` |
| 3e-17 | `9` | L29 `81fbf222` | `2ca18580` |
| 3e-18 | `1:undefined\|1number` | L30 `3f9499a7` | `3f9499a7` |
| 3e-19 | `undefined\|s` | L31 `977873d9` | `977873d9` |
| 3e-20 | `function\|function\|fa` | L32 `9257e972` | `9257e972` |
| 3e-21 | `undefined\|number` | L33 `8aaa0d9e` | `f894dfa6` |
| 3e-22 | `ReferenceError` | L34 `32667e31` | `32667e31` |
| 3e-23 | `undefined` | L35 `06b1a8ba` | `700d38a6` |
| 3e-24 | `undefined\|function\|object\|1` | L36 `a1ae1a36` | `a1ae1a36` |
| 3e-25 | `function\|object` | L37 `ef321881` | `d8b48b0c` |
| 3e-26 | `fi` | L38 `101d3d59` | `94b96c6e` |
| 3e-27 | `9` | L39 `c6d9f517` | `557d5b8a` |
| 3e-28 | `function\|7` | L40 `cbc8b4a6` | `cbc8b4a6` |
| 3e-29 | `e\|top\|set\|set` | L41 `cd32cbb0` | `cd32cbb0` |

29 of 29 equal (implied = listed = actual). The 12 rows whose diag-1 sum differs (3e-01, -02, -05, -08, -15, -16, -17,
-21, -23, -25, -26, -27) are the rows that move at 3e, all toward node (diag-2-reading L49-50); the 17 equal sums
(3e-09, 3e-22 and 3e-29 among them) are the rows 3e does not move. The diag runs themselves: diag-1 `b1/c3e/diag-1`
(hashes.txt 5d390ccc, o3d 34e40da4, diag-1-reading L3-5), diag-2 `b1/c3e/diag-2` (hashes.txt ff56b070, o3e 9c7a5dda,
diag-2-reading L3-5); neither is re-run here (diag budget 0).

### A.3 3e-08: its second field is object, the edition's answer; design L579-580 against expected.tsv, resolved

**The fields.** The snippet prints `outer()`, a colon, then `outer2()` (diag-1-reading L58: `outer()` gives the first
part, `outer2()` the part after the colon). Split by `|`, the value has three fields: o3e `function` / `fe:object` /
`function`. 145a's "second field" is the `|`-field `fe:object`, whose part after the colon is `outer2()`'s first field;
`expected-rows.tsv` L9 column 13 names the same place "outer2's first field".

**The inconsistency** (RB-21 verifier, `fix12-rb21-wf-output.md` b70c6587 result.verify.problems): design L579-580
say "Node not the edition: 3e-08's second field (V8 hoists a var `arguments`)", with L575-578's list of kept answers
"3e moves none of them"; `expected-rows.tsv` L9 column 13 says the same ("node is not the edition in outer2's first
field (V8 hoists a var arguments; B.3.2.1 'F is not arguments' and the model's Dynamic(BlockFunction): 'object')");
yet `expected.tsv` L9 (and design 7.2 L660, "predicted 3e (recommended)": "node", and `expected-rows.tsv` L9 column 12
`equal`) predicted node's `function|fe:undefined|function`, which puts that field at node's `undefined`.

**The resolution, in writing (145a):** the field's answer at 3e is **`object`, the edition's answer** (and the model's,
per expected-rows L9 column 13); node's `undefined` is not the edition's there, as L579-580 say. So L579-580 stand,
and `expected.tsv` L9's value, design L660's "node" and expected-rows L9 column 12's `equal` are superseded for this
field. 3e's answer on the row is `function|fe:object|function`: its first part moves toward node (o3d `TypeError`,
3e `function|fe` = node's; design L660 "toward (first part)" stands), its second part keeps the edition's `object`,
as at o3d (o3d `TypeError:object|function`: `outer2()` gives `object|function` at 3d and at 3e). Observed: diag-1
`TypeError:object|function` (diag-1-reading L25), diag-2 `function|fe:object|function` (diag-2-reading L23, hashes.txt
L20 `ada84f12` = the implied sum, A.2).

### A.4 3e-09: stays number, a non-node row at 3d and 3e, placed at 3g on R4's list

o3d gives `1,2|number,3` (diag-1-reading L26) and o3e the same, byte for byte (diag-1 and diag-2 hashes.txt L21 both
`1f286a9c`); node gives `1,2|undefined,3` (node-answers-r2 L9). The design inferred o3d at node's answer (L661,
"same (medium)"; expected-rows L10 column 5) and predicted 3e unchanged against 3d (L661 "unchanged"; L685, verbatim
but for its full stop: 3e-09's "moved" is against `$REF` only; expected-rows L10 column 14: "control: the boundary (CI-13) is unchanged"). Under
145a the relation the design states (3e vs 3d: unchanged) stands; the value is o3d's observed `number`; the row is a
**non-node row at 3d and 3e**, as 3d-06 is (ruling (lxxxi), records L1142), and is **placed at 3g on R4's list**
(section E). No 3e change moves it, and none is made (145a: no code change, no run).

### A.5 3e-22: no move at 3e

o3d already gives node's `ReferenceError` (diag-1-reading L39; the design inferred `undefined`, L674), and o3e gives
the same (diag-2-reading L37); the out files are byte-equal (diag-1 and diag-2 hashes.txt L34 both `32667e31`). The
design's "3e vs 3d: toward (K1)" (L674; expected-rows L23 column 10) is superseded: **3e-22 has no move** at 3e. Its
3e answer (`ReferenceError`, node's, expected.tsv L23) is unchanged.

### A.6 3e-02 and the open rows, and the totals restated

- **3e-02:** o3d's first field is `object`, not the inferred `undefined` (diag-1-reading L57); 3e's answer stays
  node's `undefined|undefined|ReferenceError` (expected.tsv L3), observed at diag-2 (L17). The design's relation
  "toward" (L654) stands.
- **3e-23** (open in the design, L675): o3d gives `function` (diag-1-reading L40, L61), o3e node's `undefined`
  (diag-2-reading L38): a move toward node, recorded here as the row's relation (3e vs 3d: toward).
- **3e-29** (open in the design, L681): o3d and o3e both give node's `e|top|set|set` (diag-1-reading L46, L62;
  diag-2-reading L44; hashes.txt L41 both `cd32cbb0`): 3e vs 3d unchanged.
- **Totals restated** (replacing design L683-685): of the 29 drafts, **12 move against 3d, all toward node** (3e-01,
  -02, -05, -08 (first part), -15, -16, -17, -21, -23, -25, -26, -27); **17 unchanged** (the design's 15, 3e-09 among them,
  plus 3e-22 and 3e-29); **0 open**; o3e at node's answer on **27 of 29**, o3d on **16** (diag-2-reading L51-52;
  diag-1-reading L53); away from node at 3e: 3e-08 (its second field, the edition's `object`) and 3e-09 (`number`).

## B. 146a (Q-155-114): the arrow-with-own-`var arguments`-and-no-block-function move, listed as a 3e answer change

### B.1 The shapes and their answers (read from code; not run)

Read from code by RB-21's reviews (design-fidelity should-fix 1, the pre-build review's F2; code-soundness should-fix
1) and by the RB-21 fixer, recorded at `b1/notes/RB-21-actions.log` 8830cbe1 L90 (CORRECTION 3), L101 (fix SI-2)
and L108 (Q-155-114's draft), and `RB-21-report.md` 45c6cf8e section 12 item 3. **Neither shape was run** at 3d, at 3e
or under node by any stage; the 3d and 3e answers are inference from code, and node's TypeError (the arrow's own
`arguments` is `undefined`) is as the RB-21 records state it, not run here.

| Shape | 3d (o3d) | 3e (o3e) | node | Move |
|---|---|---|---|---|
| S1 `function f(a){ (() => { var arguments; arguments[0] = 9; })(); return a } f(1)` | `9` | `1` | TypeError | away to away |
| F2 `function f(a){ var g = () => { var arguments; return arguments; }; var x = g(); a = 2; return x[0]; } f(1)` | `2` | `1` | TypeError | away to away |

Nothing crashes in either; both answers are away from node at 3d and at 3e (RB-21-actions.log L90).

### B.2 The mechanism (o3e's source under `b1/c3e/src`, file:line)

- `Statements/FastCompiler.VisitBlock.cs` **L108-136**: the hoisting loop's `var arguments` branch is taken when the
  declaration is not lexical, its name is `arguments`, no block function of that name is in the block
  (`!blockFunctionNames.Contains`, L110), and `scope.RootScope.Function` is a non-arrow function (L111-112). For an
  arrow nested in a non-arrow function `f`, `RootScope` is `f`'s root scope (design L375-376: `FastFunctionScope.cs`
  L572, `RootScope = previous ?? this`), so the arrow's own `var arguments` makes the compiler build **`f`'s**
  arguments object (`MaterializeArgumentsBinding`, L134; with a separate variable environment, L127-131).
- `Expressions/FastCompiler.VisitIdentifier.cs` **L519-532**: at 3e that object is mapped only where the model says
  `f`'s is (`FunctionFactsOf(functionScope.Function).ArgumentsMapped`, L531-532; the FF3 comment L528-530). The model
  gives the arrow's `var arguments` to the arrow, so, where `f`'s own code does not otherwise need its object (as in
  both shapes), `f`'s `ArgumentsNeeded` and `ArgumentsMapped` are false and the object is built **unmapped**. At 3d (o3d `b1/c3e/read/o3d/.../FastCompiler.VisitIdentifier.cs` L626-628) the object
  was mapped by the strictness of the code and `f`'s simple parameter list.
- `Declarations/FastCompiler.CreateFunction.cs` **L1100-1102**: `f`'s parameters keep their cells only where
  `facts.ArgumentsMapped || facts.ArgumentsVarInCells`; with both false they may be scalar (RB-21-actions.log L90).
- So the arrow's writes through, or reads of, that object no longer reach or see `f`'s parameter: S1 `9` -> `1`, F2
  `2` -> `1`. Design L264 (3.1 item 3: a `var arguments` alone "now unmapped: unobservable (nothing reads it)") does
  not hold for this family, and design L572 and L578 (R-3e-9 "kept at 3e"; "3e moves none of them") do not cover it.
- Outside the family: a block function `arguments` in the arrow's body (L110 skips the branch; the arrow's binding
  comes from the Annex B loop, design L372-375: drafts 3e-24, 3e-25 and snippet 3a-39); a program-level arrow
  (`RootScope.Function` null, L111); a `var arguments` inside an eval string (compiled as eval code, not as the
  arrow's body; draft 3e-11's `g`, an arrow in a non-arrow function with `eval("var arguments = 3")`, gives `9:3:4` at
  3d and 3e: diag-1 and diag-2 hashes.txt L23 both `e6d31039`).

### B.3 Away to away; gated reach 0, per population

**RB-20's AST scan** (`rb20/work/fix/scan-fix.js` bfa6ef0f, class ARGARV at L13: "an arrow nested in a non-arrow
function whose own body declares `var arguments` (with or without a block function)", a superset of the family; run
by the RB-20 fixer, `b1/notes/RB-20-actions.log` line 17 (SCANS); outputs under `rb20/work/fix/scan/`): ARGARV **0** in the corpus
(`corpus-stdout.json` b393f180: 51,069 inputs, 50,398 parsed), the vectors (`vec-stdout.json` a936260c: 111,409,
106,545 parsed), the e populations (`e-stdout.json` 8b9960e6: 3,636, 3,627 parsed), b1probes-86 (`b1p86-stdout.json`
367eaaf4: 86), the bundle (`bundle-stdout.json` 58817b65: 171, 54 parsed); **1** in snippets-d-82 (`snip82-stdout.json`
21c28f29; `snip82-fix-hits.tsv` 5ab4ee72 L1: `3a-39-arrow-var-arguments.js ARGARV 1`, which also holds the block
function, ARGARR); the drafts 2 (`snippets3e-r2-fix-hits.tsv` 5c9bc843 L4, L6: 3e-24, 3e-25, both with the block
function). Confirmed by the RB-21 verifier ("corpus, vectors, e, b1p86 and bundle 0; snip82 1 (3a-39)",
`fix12-rb21-wf-output.md` b70c6587 result.verify checks).

**Re-run here, read only, as the populations stand** (`rb22/work/reach_argarv.py`, python3 -I -B, cwd `rb22/work`,
2026-12-16T16:44:59Z-16:45:03Z; output `rb22/work/reach-argarv.txt`): a text count, not a parse. S0 = the input holds
`=>`, the word `var` and the word `arguments` (a sound superset, with ESC counting inputs that hold `=>` and `var` and an
identifier escape `\u` but not the word, so an escaped spelling is counted apart); S1 = `=>` and `arguments` written as
a declared name of a `var` (destructuring included).

| Population | Path | Inputs | S0 | ESC | S1 | S1 inputs read (each outside the family) |
|---|---|---|---|---|---|---|
| snippets-d-82 | `s155/b1/inputs/snippets-d-82` (*.js) | 82 | 37 | 0 | 9 | 3a-39 (block function `arguments` in the arrow: L110 skips); 3a-41 (a non-arrow body's var); 3a-11 (an assignment `{ arguments = 5`, no declaration); 3a-17, 3a-42, 3a-43, 3a-44, 3a-45 (`eval("var arguments = 1")`, an eval string); 3a-21 (a program-level arrow, an eval string) |
| b1probes-86 | `s155/b1/inputs/b1probes-86/probes-b1.js` (tt lines) | 86 | 4 | 0 | 1 | rs2-arrow-param-eval-arguments (a program-level arrow; the declaration in an eval string) |
| bundle | `/home/user/js-sjl155/docs/evidence/sjl-15-001/probes/probes.tsv` (o3d worktree, program column) | 171 | 0 | 0 | 0 | - |
| vectors | `/home/user/js-sjl155/conformance/vectors` (o3d worktree; one record per `id:` line, its `in:`/`script:` lines) | 111,410 | 1 | 1 | 0 | - |
| corpus (steps a, b) | `/home/user/js-sjl155/conformance/parse/corpus.manifest` (o3d; test262 rows from `rb20/work/t262/test262-ccaac100.../`, the rest under `conformance/parse`; sha256 equal to the manifest's on every input: missing 0, differs 0) | 55,751 | 2,895 | 125 | 68 | The split below is a reading, not a recorded count: an inline python3 -I -B read with strings and comments blanked, whose command is not saved. `reach-argarv.txt` records only the S1 total, 68, and the S1 names. 50 hold it only inside strings or comments (eval strings); the 18 with a code-level one (strings and comments blanked, an inline read): 2 program-level arrows (eval-code/direct `arrow-fn-body-cntns-arguments-var-bind-*`, T028767-T028768), 8 non-arrow async function bodies (eval-code/direct `async-*-fn-body-cntns-arguments-var-bind-*`), 5 Script-level `var arguments` (class elements `nested-*-contains-arguments`, T034356, T034374, T034378, T034392, T046060), 3 staging (T052217 and T052870: non-arrow function bodies; T053003: a program-level arrow) |
| e-eval-neg | `rb20/work/read-tests-and-moves/e-eval-neg-files.txt` over the same extract | 347 | 60 | 0 | 60 | the same 60 paths as the corpus's eval-code/direct hits (set check: 60 of 60 in the corpus's 68) |
| e-annexb-neg | `.../e-annexb-neg-files.txt` | 1,051 | 0 | 0 | 0 | - |
| e-class-neg | `.../e-class-neg-files.txt` | 2,962 | 61 | 68 | 5 | the corpus's 5 class-element tests (5 of 5 in the corpus's 68) |
| steps b and c test sources (C# `InlineData` and `Eval` strings; no text count, a git grep) | the o3d tree's `Broiler.JS/*Tests*` (*.cs). Step c runs Compiler.Tests, Parser.Tests and Integration.Tests whole (`run-step-v13.sh` 9509052a run_c L386-391). Step b runs the closure-suite classes (run_b L346ff) | - | - | - | 0 arrow-owned | `rb20/work/fix/stepc-greps-o3d.txt` 0aa7baf5 (git grep at o3d over every `Broiler.JS/*Tests*` .cs file). Its `var arguments` section (L12-L42, 29 lines) has no arrow-owned declaration. The hits are in non-arrow function bodies (BuiltInsTests L4174-4175, L10124-10126; ScalarParameterTests L72; Issue845ClusterTests4 L79; Issue912ArgumentsShadowTests L36; Issue914 L58). Issue914's g8, g9 and g (L27-42, L67) have `var arguments` in the non-arrow `g*` body, and the default arrow `h=()=>arguments` declares none. The rest are eval strings (BuiltInsTests L4132, L4161; CompilerTests L2010), comments and C# locals (HostCultureProjects L287, ScalarParameterTests L200). Its arrow pattern `\(\) *=> *\{[^}]*var arguments` (L112-113) has 0 lines. Design L742 (the step c row) also reads "no arrow `var arguments`". o3e changes no test source: its 14 declared paths (`b1/c3e/paths.txt` 2e269cd7) are 13 compiler files and `scripts/performance/tests/test_phase3_architecture.py` |
| snippets-3e drafts (not gated) | `rb20/snippets-3e` | 29 | 14 | 0 | 6 | 3e-24, 3e-25 (block function); 3e-10, 3e-11, 3e-21, 3e-29 (the declaration in an eval string; 3e-29 also a Script-level var) |

(The vectors' 111,410 records against RB-20's 111,409 inputs: this count reads one record per `id:` line of every
`.vectors` file; the figure is a count of records, not of the inputs RB-20's tests reader built.) The e lists' 4,360 paths (347 + 1,051 +
2,962, all distinct) are each a test262 row of `corpus.manifest`: 4,360 of 4,360, checked read only by the part-A
fixer (python3 -I -B, cwd `rb22/work`, 2026-12-16T17:00:20Z, stdout only). So the corpus's ARGARV 0 covers them.
RB-20's `e-stdout.json` reads "inputs 3636, parsed 3627"; that count is not reconciled with 4,360 here. Step e runs
the tests through terser with compress off (design L735). Step a compiles each corpus input and records accept or
refuse (`run-step-v13.sh` run_a L327ff); it reads no answer. Step b dumps the corpus's prepared form and runs the
closure-suite test classes, whose sources are in the steps b and c row above. **Gated reach: 0**
in every gated population, by RB-20's AST class (ARGARV, 0 outside 3a-39) and by this text count's S1 hits, each read
above as outside the family. The text count bounds nothing by itself (S1 can miss a declaration after a `;` in an
initialiser; S0 and ESC are its sound superset, counted, not read one by one); the AST class is the reach.

**3a-39 unchanged at c3e-dev1:** `b1/dev/c3e-dev1-devcmp-c3d-dev1.txt` 7388ecca L50 `EQUAL
snippets/3a-39-arrow-var-arguments.out.txt`; `b1/dev/c3e-dev1-devcheck.txt` 837c74e0 L108 `EXPECT
3a-39-arrow-var-arguments EQUAL (expected undefined|function, read undefined|function)`. The eval-string snippets are
EQUAL there too (devcmp L22 3a-11, L28 3a-17, L53-56 3a-42..3a-45), and rs2-arrow-param-eval-arguments MATCHes
(`b1/dev/c3e-dev1/probes-b1.txt` 4ca88c1c L84). The devcmp's DIFFERENT lines are only the 7 allowed snippet moves and
the probe files of the ff2 move (L5, L6, L8, L21, L32, L49, L52, L79, L92, L93; L94 the summary).

### B.4 Listed, and placed at 3g

Under 146a the move is **listed as a 3e answer change**: an arrow with its own `var arguments` and no block function
`arguments`, nested in a non-arrow function: 3d -> 3e `9` -> `1` (S1) and `2` -> `1` (F2), node TypeError; away to
away; gated reach 0. It is not admitted or allowed (section D). **The family goes to 3g with R-3e-9 under 142a**
(records L1150: "R-3a-4 (i)/(ii), R-3b-14, CI-14's limit and R-3e-9 go to 3g's design, which drafts any new snippet or
listed move as its own question"): 3g's design drafts any snippet for the two shapes, and any move of them, as its own
question. R4's list gains the family (section E).

o3e's message (`b1/c3e/message-3e-c1.txt` a103d0bd) does not list this family. Its L28-32 read "Listed answer
changes, each toward the specification: ..." and name s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key,
3b-17 and the ff2-arrow-destructured probe. Its L33-35 ("Left as they are: ...") do not name the family either, and
this move is away to away, not toward. Under 146a ("one dated text") and ruling (lxxxvi) (o3e 9c7a5dda stays as made),
this dated addendum is the listing of record for this 3e answer change. The message, which is part of o3e, stays as
made.

## C. The L492-494 cite correction

Design L473 (R-3d-1 = R-3c-1 row of 3.4) cites "ModelFacts L491-493 (`function.IsArrow ? null : ...ParameterNames`)".
At o3d 34e40da4 (`git show 34e40da4:Broiler.JS/Broiler.JavaScript.Compiler/Syntax/FastCompiler.ModelFacts.cs`, read
only) the screen is at **L492-494**:

```
492:                    // A non-arrow function's var or top-level function named like a parameter is that parameter's binding.
493:                    AddDeclarations(declarations.Bodies, function.Span.Offset,
494:                        DeclaredNamesOf(scope, function.IsArrow ? null : model.FactsOf(function).ParameterNames, source));
```

(o3d L491 is a blank line.) The cite reads **L492-494**, as ruling (lxxxiii) (records L1148: "with the cite correction
L491-493 -> L492-494 made at 3e's paper check (frozen design not edited)") made it; RB-21's design check used the
corrected cite (`b1/c3e/design-check-o3e-c1.md` c299a84e L12-13, L102, L153). At o3e the screen is
`b1/c3e/src/.../Syntax/FastCompiler.ModelFacts.cs` L539-543 (`bodyFacts.HasSeparateVariableEnvironment ? null :
bodyFacts.ParameterNames`, L543).

## D. Impact on part B (the gated steps)

- **No gated step's prediction changes:** design-3e 9 (L740-746, against `$REF`; every step equal to 3d row for row
  except d) stands: a `stop=0 note=1374 rows=213926`; b `stop=0 note=700 rows=107196` (prepared hash unchanged, 139a);
  c `stop=0 note=0 rows=7552` if the timing test passes its first taking; d `stop=0 note=201 rows=111716` (the seven
  allowed snippet moves, s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key, 3b-17 to `$REF`'s `f976bca2`,
  and ff2-arrow-destructured `undefined` -> `5` as an INFO line); e-eval-neg `stop=0 note=0 rows=694`; e-annexb-neg
  `stop=0 note=0 rows=2102` (its 4 failing rows as at `$REF` and 3d); e-class-neg `stop=0 note=0 rows=5924` (its 33
  failing rows as at 3d). Reasons: (1) 145a restates answers of the 29
  drafts only, and no draft is an input of any step (design 7 heading L630 "DRAFTS; not step inputs"; L715 "The 29 drafts run only under Q-155-109's answer").
  The tooling also keeps the drafts out: step d checks `B1_SNIPPETS` by `snippets_check` (`run-step-v13.sh` L501,
  L460-466), which calls `before_rb4` (L421-429). That requires the folder's `MANIFEST.sha256` to be in a recorded cont
  list by RB-4's first HELD (2026-12-11T21:15:15Z, `b1/c3d-g/d/env.txt` L16, L18). `rb20/snippets-3e`'s MANIFEST
  (0c51ca18) was written at RB-20 (2026-12-16), so a draft folder would be refused. `check-step-v13.py` reads no
  `rb20/snippets-3e` file (grep: no line), and the D1 file `b1/c3e/expected-snippets-3e-dev.tsv` d35b286c holds no
  `3e-*` row (grep -c: 0).
  (2) 146a's family reaches no gated input (B.3, including the steps b and c test-source row).
  (3) c3e-dev1 already shows exactly the predicted moves on step d's snippet, bundle and B-1 probe inputs
  (`run-step-v13.sh` run_dev L475-482 runs `B1_DEV_SNIPPETS` = snippets-d-82, the bundle probes and the B-1 probes;
  `b1/dev/c3e-dev1/env.txt` L8, L10). Devcmp 7388ecca shows the 7 allowed snippet moves and the ff2 probe files (B.3).
  The dev step does not run the vectors; B.3's scan covers them. Design L769 stands: any other move, at any step,
  stops.
- **No admit or allow row is needed for either answer:** admit rows (against `$REF`) and allow rows (against 3d, the
  staged `v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` 26912362, 7 rows, all step-d snippet keys:
  s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key, 3b-17) govern moves of gated inputs; 145a's rows are
  drafts, not gated inputs, and 146a's family has reach 0, so neither can show at any step.
- **No budget is spent:** part A ran no compile, development, diag or modules run (budgets left: compile 5,
  development 2, diag 0, modules 0, records L1152).
- **Unchanged for part B:** A3_PREV `b1/c3d-g` (label map ec12c563, identity); A3_ALLOW the filed copy of 26912362;
  B1_LIST_SHA256 ce7bddb5; `B1_SNIPPETS` = `b1/inputs/snippets-d-82` and `B1_PROBES` = `b1/inputs/b1probes-86`, as 3d's
  step d recorded them (`b1/c3d-g/d/env.txt` L9-L10; config-v13.sh is hashed only, not read: b80deee2, as listed in the v13 list ce7bddb5); path guard `--allow-prefix scripts/performance/tests/` with no `--folder` (ruling (lxxxv));
  Q-155-110 held in its on-stop form (design L934-948); Q-155-106 reserved; the next new question Q-155-115.

## E. Carried items added

- **3g** (with R-3e-9 and 142a's leftovers): (1) **3e-09-param-eval-vs-body**, `1,2|number,3` at 3d and 3e, node
  `1,2|undefined,3` (A.4); (2) **the arrow `var arguments` family** of B (S1, F2: 3d `9`/`2`, 3e `1`/`1`, node
  TypeError; mechanism B.2), with R-3e-9 (design L572); 3g's design drafts any snippet or listed move for either as its
  own question (142a).
- **R4's list:** (1) 3e-09 as a non-node row at 3d and 3e (beside 3d-06, ruling (lxxxi)); (2) the arrow `var
  arguments` family as a listed 3e answer change, away to away, reach 0, placed at 3g (146a).
- **Recorded, no carry:** 3e-08's second field is the edition's `object` at 3d and 3e (node not the edition, design
  L579-580); 3e-22 and 3e-29 were already at node's answers at 3d; 3e-02's o3d first field `object` and 3e-23's o3d
  `function` (both moved to node's at 3e).

## F. Changes from version 642cd921 (c1, the RB-22 part-A fixer)

Three review lenses read 642cd921 (facts, answers-scope and hygiene). Every finding about this text was checked
against the files, and each one that holds is made here. No finding changes an answer, a prediction, an admit or allow
row or a carried item. None needs an owner decision.

- **Facts 1 and answers-scope 6** (the ruling's 'L578-579' against this text's L579-580): checked against design L578-580.
  Section 0, "Ruling served", now says why: the sentence is at L579-580, and L578 holds "3e moves none of them".
- **Facts 2** (A.4's quote of design L685 used single quotes): the quote is now verbatim, with the design's double
  quotes, without its full stop.
- **Answers-scope 1** (B.3 left out the steps b and c test sources): a row is added from `stepc-greps-o3d.txt`
  0aa7baf5 and design L742. D (2) cites that row. The lens cited the step c row as design L746; it is L742 (L746 is
  e-class-neg).
- **Answers-scope 2** (o3e's message does not list the family): B.4 records it, and 0.1 points to B.4. The message
  stays as made.
- **Answers-scope 3** (reach method): B.3 now marks the corpus's 50/18 split as a reading, not a count. It records the
  e lists' 4,360 of 4,360 corpus membership and leaves RB-20's 3,636 unreconciled, as stated. It adds what steps a and b
  run. The lens said that steps a and b read no answers. That is right for a only: b runs the closure-suite test
  classes, which the new steps b and c row covers.
- **Answers-scope 4** (D (3) said "on the step-d inputs"): it now names step d's snippet, bundle and B-1 probe inputs.
  The vectors are left to B.3.
- **Answers-scope 5** (0.1 called design L572 superseded by B): L578 and L572 are now separate rows. R-3e-9's own
  shape is unchanged at 3e and placed at 3g by 142a, and section B's family is a separate listed move.
- **Answers-scope 7** (D (1) rested on design text only): D (1) now gives the tooling's guard (`snippets_check` and
  `before_rb4`) as well, and "Unchanged for part B" names `B1_SNIPPETS` and `B1_PROBES`.
- **Hygiene 1-4** concern the writer's commands and the stage log, not this text. They are handled in
  `b1/notes/RB-22-actions.log` (late DEPARTUREs actions-v13.log L24621-L24648, every third line, and L24651 for the facts lens's
  own slip; two CORRECTION lines).
