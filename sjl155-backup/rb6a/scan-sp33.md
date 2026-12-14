# SJL-15.5 B-1 redo, stage RB-6a3: SP-33's paper scan before 3a's mk-tree (ruling (l)), 2026-12-14

## 1. What this is, and what binds it

- **Written** 2026-12-14 at stage RB-6a3, paper only. The brief's stamp is 15:35:00Z. `date -u` read 15:04:54Z at the
  extraction and 15:09:20Z before this file was written. Nothing was built, launched, committed, pushed or fetched. No
  dotnet, node or v13 script ran. Git use was read-only `git show`, `git grep`, `git diff --stat`, `git ls-tree` and
  `git cat-file` on `/home/user/js-sjl155` at R1 `c18743475f697970f1c541e594e15f14213eb58b`, printed to the terminal.
  For one exception, see section 7. Scans used `grep`, `sed`, `sha256sum` and inline `python3 -I`. No script file was
  written.
- **What binds it** [records]:
  - Ruling (l): "SP-33's paper scan before mk-tree, a hit stops to the owner as Q-155-78". VP-3 adds "SP-33's scan is
    clean (or Q-155-78 answered)" before RB-6b.
  - SP-33 as the second amendment's section 10 words it. Scan the step-e subset files, the vec rows and the probes for
    three things: (1) case (iii) shapes, (2) an arrow eval `var` named like its own parameter, (3) holders with
    `DirectEvalInParameters`.
  - SP-28 as ruled. Under it, case (ii) gives no outer and keeps commit 2's answers (R-3a-8). Case (ii) is therefore
    not a gate. It is reported for information only (4.4).
  - 101a: no snippet move is admitted, and step d stops on every move. 117a: step d and the allow file are unchanged.
- **Texts read**:

  | Text | sha256 |
  |---|---|
  | `common-rules-1118-reconstructed.md` | `6e5fba08...` |
  | `rb2b/design-3a.md` | `1777c696...` |
  | `rb6a/design-3a-amendment-2026-12-14.md` | `dddcaf31...` |
  | `rb6a/design-3a-amendment-2026-12-14-117a.md`, as read at this scan's start | `24b3a6e9...` |
  | `snippets-3a-expected-117a.tsv` | `98e39d8a...` |
  | `allow-prev-3a.tsv` | `e0d478c3...` |
  | `MANIFEST.sha256`, as read at this scan's start | `79caa823...` |
  | `s155/rb6a2-wf-output.md` | `7790c2f5...` |

  - The second amendment changed during this scan, by RB-6a3's own fix round 4: it is now `129a1d86...`, its
    pre-fix-4 copy is `24b3a6e9...`, and `MANIFEST.sha256` is now `1d369b45...`. The diff was read. It limits 4.3's
    walk test to Script code. It adds that an eval-level Annex B `arguments` var is made lazily on the root and is
    case (iii). It confirms that "SP-33's scan lists eval-level declarations among its case (iii) shapes". This
    scan's criteria already include eval-level declarations, so nothing in the scan changes.

## 2. Populations and method

| Population | Source read | Size | sha256 (records) |
|---|---|---|---|
| Step-e subset files | `$REF/e-annexb-neg/rows.tsv`, `e-class-neg/rows.tsv`, `e-eval-neg/rows.tsv` (each key is equal to `b1/c2r/e-*/rows.tsv`, and the whole files are byte-equal). Sources come from the pinned tar `test262-ccaac100...tar.gz` (`f58ce791...`), extracted at `rb6a/scan-sp33/x/` | 1,051 + 2,962 + 347 = 4,360 files, each run in an `original` and a `terser` form, plus 42 harness files (31 + 11 under `harness/sm/`), the subset extracted (the tar has 164; *fix round 5*: this read "`harness/` (32 files)"). The extraction holds 4,402 files (4,360 + 42): sorted per-file sha list `f2c16dcc...` | rows `b4c9c12e`, `da520194`, `5321421e` |
| Vec rows (step d) | `$REF/d/rows.tsv` (111,377 `d\|vec` rows). Sources: `conformance/vectors/**/*.vectors` at R1, with `script:` lines; `git diff --stat 783e5759 R1 -- conformance/vectors` is empty | 111,377 | rows `5f04ee36`; c2r rows `8132854a` |
| Probes (step d) | `$REF/d/probes-bundle/program.js`, equal at c2r. Each probe is compiled by `tt`'s indirect eval, so its source is global eval code | 171 | `2f61c685` |
| B-1 probes (step d) | `$REF/d/probes-b1/program.js`, equal at c2r. Also run through `tt`, as eval code | 86 | `94a15beb` |
| Snippets (step d) | `b1/inputs/snippets-d-82/*.js` (`MANIFEST.sha256` `6810b6f8`, `-c` all OK): 51 3a, 17 3b, 10 c3b3, 4 s12 | 82 | as listed in the manifest |

- **Method.** First, grep each population for: every declaration of `arguments` (`var`, `let`, `const`, `class`,
  `function`, `function*`, `async function`, and a block function); every direct `eval(...)` string literal; and
  every arrow next to a direct eval. Then use inline `python3 -I` over the extraction to place each
  `function arguments(` by its enclosing brace depth. Then read every candidate by hand.
- **Terms as applied:**
  - **Holder**: design-3a 3.2 clause 2, a sloppy function or arrow whose block function `arguments` has it as its
    variable scope with alias kind `BlockFunctionAlias`.
  - **Arrow eval boundary**: an arrow with a sloppy direct eval in its body or its parameters.
  - **Program level**: Script code not enclosed by a non-arrow function, a method, a class field initialiser or a
    static block.
  - **Eval level**: the top level of an eval program. This includes each probe's source, which `tt` compiles as global
    eval code.

## 3. Result

**No case (iii) shape** in any population. In none does a program-level or eval-level declaration of `arguments`
stand with a holder or an arrow eval boundary at that level that reads or writes `arguments`.

**Hits** were found only for criteria (2) and (3). All of them are named in the amendments, and the one gated move
among them (`3a-44`) is predicted by its row. The four test262 hits are not named by file. They are named as part of
the "twelve test262 `eval-code/direct/arrow-fn-*` files" set, and their 3a answer and "predicted by text" are
**[inference]** (H-1 to H-4): in these files the arrow's own parameter `arguments` binds the name, so they are not
really a case (i) outer reading, the parameter-named variant was not traced, and the `passed` prediction rests on the
base eval's SyntaxError, which 3a does not change (fix round 5). Under ruling (l), **no stop is needed and Q-155-78 is
not asked.**

| # | Input (population) | Shape | Commit 2's answer (c2r = `$REF`) | 3a's answer under the amendments | Moves | Predicted by text, by row |
|---|---|---|---|---|---|---|
| H-1 | `e\|test/language/eval-code/direct/arrow-fn-a-following-parameter-is-named-arguments-arrow-func-declare-arguments-assign.js\|original` and `\|terser` (e-eval-neg) | (2), parameter-eval form: `(p = eval("var arguments = 'param'"), arguments) => {}` at program level. The eval's `var` is named like the arrow's own parameter `arguments` | `passed` / `passed` (c2r `e-eval-neg/rows.tsv` L3-4) | `passed` / `passed`. It is no holder: there is no block function, so SP-32 does not apply. The parameter eval keeps the base's activation (rule (b) = `DirectEvalInParameters`, L154, as in the 117a text's `3a-21` row). The SyntaxError comes from the eval before any compiled read. With no program-level declaration it is grouped with case (i); its own parameter `arguments` binds the name, so it is not a case (i) outer reading [inference] | no | yes [inference]. The file is not named on its own. Second amendment section 8 and 4.3 (i) name it as one of "the twelve test262 `eval-code/direct/arrow-fn-*` files" (case (i), no move). Step e has no allow row, by the first amendment's 4.1 and 117a. [inference: the parameter-named variant is not traced separately] |
| H-2 | `...arrow-fn-a-following-parameter-is-named-arguments-arrow-func-declare-arguments-assign-incl-def-param-arrow-arguments.js` `\|original`/`\|terser` | as H-1, with `q = () => arguments` (q is never called) | `passed` / `passed` (L1-2) | `passed` / `passed` (as H-1) [inference] | no | yes [inference] (as H-1) |
| H-3 | `...arrow-fn-a-preceding-parameter-is-named-arguments-arrow-func-declare-arguments-assign.js` `\|original`/`\|terser` | (2), parameter-eval form: `(arguments, p = eval("var arguments = 'param'")) => {}` | `passed` / `passed` (L7-8) | `passed` / `passed` (as H-1) [inference] | no | yes [inference] (as H-1) |
| H-4 | `...arrow-fn-a-preceding-parameter-is-named-arguments-arrow-func-declare-arguments-assign-incl-def-param-arrow-arguments.js` `\|original`/`\|terser` | as H-3, with `q = () => arguments` | `passed` / `passed` (L5-6) | `passed` / `passed` (as H-1) [inference] | no | yes [inference] (as H-1) |
| H-5 | `d\|snippet\|3a-48-arrow-param-expr-own-param` (step d) | (2), body-eval form: `(a = 1, g = () => a) => { eval("var a = 2"); ... }` at program level | `1:1` (c2r `d/rows.tsv` L305, `51e53e90...`, cmp-equal to `$REF`) | `1:1`. Under rule (b) the eval's `var a` is a fresh frame binding, since parameters are lexical-flagged (second amendment 5) | no | yes, by row: `snippets-3a-expected-117a.tsv` `3a-48` EXPECT `1:1` (SP-27, SP-30) |
| H-6 | `d\|snippet\|3a-44-holder-param-eval` (step d) | (3): a holder arrow with `DirectEvalInParameters` (`(a = eval("var arguments = 1")) => { ... { function arguments() {} } ... }` inside function f). This is the only holder with a parameter eval in any population | `undefined\|undefined` (L301, `dd93e6f7...`, cmp-equal to `$REF`) | `number\|function`, by SP-32's parameter-level shadow | yes (toward) | yes, by row: `snippets-3a-expected-117a.tsv` `3a-44` EXPECT `number\|function` (second amendment 6.3, 7, SP-32). Under 101a the move is not admitted: step d stops and Q-155-7 carries it, as already planned. It is not Q-155-78's |

## 4. Per criterion and population (the negatives)

### 4.1 Criterion (1): case (iii)

- **Step-e files.** Only 8 files declare `arguments` at program level, all in e-class-neg, all `var arguments = 1;` at
  line 16:
  - `{expressions,statements}/class/elements/{,private-,nested-,nested-private-}indirect-eval-contains-arguments.js`.
  - Their field initialisers (some through an arrow) call only **indirect** eval (`(0, eval)('arguments;')`). (*Fix
    round 5*: this read "Their arrows are inside class field initialisers"; 5 of the 8 have no arrow.)
    That makes no arrow eval boundary, and they have no block function: no holder.
  - Commit 2: `passed` for all 16 rows. 3a: `passed`, since no 3a mechanism (M2, M3, M4) reaches them [inference].
  - **Not a hit.**
- **Step-e eval programs.** Every direct-eval string literal in the 4,360 files was listed. Those that declare
  `arguments` are `"var arguments = 'param'"` (102) and `"var arguments"` (90). All of them sit in a function's or
  arrow's **parameter initialiser**, an eval program that holds no holder or arrow. The eval programs that hold an
  arrow are `'executed = true; () => arguments;'` (3 files, class fields, refused by the field rule). They declare
  nothing. No eval source is built from a non-literal (`eval(` with a non-literal argument and `Function(` appear
  only in frontmatter).
- **Step-e harness.** The 42 extracted harness files declare no `arguments` at top level. `assert.js`'s only mention is inside a string.
- **Step-e block functions named `arguments`.** There are 33 files with a `function arguments(` (python depth scan):
  - 32 are at the top of a function or method body (`*-fn-body-cntns-arguments-func-decl-*`), so their kind is
    `Function`, not Annex B.
  - `annexB/language/function-code/block-decl-func-skip-arguments.js` holds three block functions in non-arrow
    functions, inside an IIFE. They are not at program level. Commit 2: `failed` (both forms), as at `$REF`.
- **Vec rows.** Every `script:` line naming `arguments` was read:
  - Program-level declarations occur only in `syntax/expressions/ee0005/0001` (`var arguments = 2; arguments`) and in
    `syntax/functions-and-classes/ee0071/0001`, `ee0098/0001`, `ee0112/0001`, `ee0148/0001` (a top-level
    `function`/`function*`/`async function`/`async function*` named `arguments`), plus one `"use strict"` parse case.
  - None has an arrow or a holder. Commit 2: `match` for all.
  - `semantics/annex-b/ab1/0005` is a block function in a simple non-arrow function: not at program level, and its
    alias is the `Arguments` binding (53b).
- **Probes (171).** The `arguments` declarations (V006, V007, V008, V028) all sit inside a function in the probe
  program. None is at eval level. The EE0130/EE0138 probes are class-element refusals.
- **B-1 probes (86).**
  - The only eval-level arrow eval boundary that reads `arguments` is `rs2-arrow-param-eval-arguments`. Its eval
    program declares only `var f`, and the inner `var arguments` belongs to f's parameter eval. That is case (i), named
    by the second amendment's section 8 (commit 2 `"param|undefined"` = `$REF`, MATCH).
  - The `blockargs-*` holders are inside `function outer`.
  - `de3-param-initialiser-var-arguments` is a non-arrow function.
- **Snippets (82).**
  - No program-level or eval-level declaration of `arguments`: no unindented declaration exists. Each `function
    arguments` is inside an arrow or a function. The program-level evals (`3a-03`, `3b-17`, `c3b3-*`) declare `f`.
  - The program-scope holders `3a-10` and `3a-31` and the boundary `3a-21` are case (i), as the second amendment
    says (section 8).
  - `3a-50`'s holder is an arrow inside eval code whose block function is in that arrow (R-3a-3's eval clause; fix
    round 4 says the same).
  - The arrow `var arguments` evals of `3a-17`, `3a-42` to `3a-45` are inside f.
  - None of the 3b, c3b3 or s12 snippets declares `arguments`.

### 4.2 Criterion (2): an arrow eval `var` named like the arrow's own parameter

- **Step-e:** H-1 to H-4 only, the parameter-eval form. Other direct-eval `var`/`function` strings (48 lines) are in
  functions or at top level, never in an arrow with a same-named parameter. The class-field arrows' evals declare
  nothing.
- **Vec rows:** the six `script:` lines with an arrow and `eval` were read. None of their arrows has a parameter named
  like an eval `var`.
  - `semantics/scopes/ff5/0004` has an arrow with no parameters (`var x` of the enclosing f). It is rule (b)'s FF5 row,
    already admitted in `allow-prev-3a.tsv` (`classified-divergence|... 0x4000...` -> `match (divergence no longer
    holds)|... 0x3FF0...`).
- **Probes:**
  - `V015-FF5` is the same FF5 shape, also an allow row (`2` -> `1`).
  - `V035-PN1` declares nothing.
- **B-1 probes:**
  - `rs2-strict-arrow-eval-var` is strict, and its arrow has no parameters.
  - The `ff6-*` arrows declare nothing.
- **Snippets:** H-5 (`3a-48`) only. `3a-30`'s eval `var w` is not its parameter `a`. `3a-49` is a non-arrow function
  (the DIAG row, 1:1, unmoved).

### 4.3 Criterion (3): holders with `DirectEvalInParameters` (SP-32's reach)

- H-6 (`3a-44`) only, in all five populations.
- **Step-e:** the only holder candidates are `block-decl-func-skip-arguments.js`'s three non-arrow functions, whose
  parameters (`()`, `(x)`, `(..._)`) hold no eval. The parameter-eval files (`*-declare-arguments*`) have no block
  function `arguments`: their `function arguments` is at body top level, kind `Function`.
- **Vec rows and probes:** no block function `arguments` sits in a function or arrow with a parameter eval.
- **B-1 probes:** the `blockargs-*` parameter lists (`a = 1`, `a`, `arguments`, `arguments = 2`) hold no eval.
- **Snippets:**
  - `3a-12` and `3a-34` have parameter closures but no parameter eval.
  - `3a-38` has a body eval and its parameter is named `arguments` (null alias, no holder).
  - `3a-21`'s parameter-eval arrow has no block function.
- So the parameter-level shadow added by SP-32 reaches only `3a-44`, as 6.3 states.

### 4.4 For information: case (ii) shapes (not a gate under SP-28 as ruled)

- A Script top-level `arguments` read beside a program-scope holder or arrow eval boundary occurs only in `3a-10` and
  `3a-21` field 2 (R-3a-5, 122a). Both reads come after the arrow in source and compile order, so the arrows are
  case (i).
- The twelve test262 `arrow-fn-*` files read only `globalThis.arguments` at top level. This was re-read at this scan:
  every other `arguments` in them is inside the arrow. The section 8 claim, marked "not re-read" at RB-6a2, is now
  [records, re-read].
- The 8 e-class-neg files read their declared `var arguments` (L350), not L426.

## 5. Outcome

- **stop_needed: false.** No gated input moves without a text that predicts it by row. The one gated move found
  (`3a-44`, toward) is already EXPECT `number|function` in the development expected file. Under 101a it reaches
  Q-155-7 at step d, as planned.
- **Q-155-78 stays drafted and unasked.** Its Seen line has nothing to fill. NEXT_Q stays Q-155-78 (unasked). New
  questions start from Q-155-82.
- No answer, kind, expected value or allow row is changed. No owner-reserved point is decided.

## 6. Limits [inference]

- The scan is grep plus a brace-depth placement, not a parser. Every candidate was read by hand, but a shape written
  without the literal tokens searched (an `arguments` declaration built at run time, or an eval source passed through
  a variable) would be missed. None was seen in the step-e files.
- The `terser` forms are produced at run time and are not on disk. They were read as the same shapes as their
  `original` files. Terser's defaults neither turn functions into arrows nor rename inside scopes that hold an eval.
- 3a's answers for H-1 to H-4 and for the 8 near-miss class files are paper readings of the design: no code path was
  traced at R1 for this scan. They rest on the amendments' 3a-21 row and on section 8.

## 7. Departures (for the session's ruling, (xxxviii) pattern)

- **One write outside the allowed folder.** At about 15:04Z, one shell command wrote the sorted list of the 4,360
  step-e test paths (relative test262 path names only, no content and no secret) to `/dev/shm/.nolist`. It removed the
  file in the same command, and the file was absent when checked at once. The extraction itself then read its list
  from stdin.
- **One read-only `git show` without the variable.** It read `conformance/vectors/semantics/annex-b.vectors` at R1 on
  `/home/user/js-sjl155` without `GIT_OPTIONAL_LOCKS=0` exported, using `-c core.fsmonitor=false` instead. `git show`
  takes no index lock, and nothing was written.
- **New files under `rb6a/` are not in its manifest.** The extraction (`rb6a/scan-sp33/x/`, 4,402 files, about 19 MiB,
  byte copies from the pinned tar) and this file are not listed in `rb6a/MANIFEST.sha256`. This scan did not edit the
  manifest. Hashing is left to the stage's verify-and-hash step. There is no `.tmp` file.

## 8. Fix record, round 5 (RB-6a3 second fixer, 2026-12-14; appended, dated)

- **Written** 2026-12-14 at stage RB-6a3, paper only (brief stamp 15:35:00Z; `date -u` read 15:17:53Z at the pre-fix-5
  copy). Nothing was built, launched, committed, pushed or fetched. The text before this round is kept at
  `rb6a/pre-fix-5/scan-sp33.md` (`732efe9e...`). The second amendment's round 5 is its section 15.
- **Nits fixed** (the review of round 4 and this scan):
  - 2: the harness count reads 42 extracted harness files (31 + 11 under `harness/sm/`), the subset extracted; the
    negative claim about harness `arguments` covers those 42 [checked: `find` in the extract gives 42, 11 under `sm/`].
  - 4.1: the 8 e-class-neg near misses' field initialisers (some through an arrow) call only indirect eval [checked:
    `=>` after the frontmatter in 3 of the 8 files, 0 in 5].
  - 3: H-1 to H-4's 3a answer and "predicted by text" are marked [inference] in the summary and the rows; their own
    parameter `arguments` binds the name. No stop follows: nothing moves (c2r `e-eval-neg` L1-8 `passed`, equal to
    `$REF`).
- **Manifest decision** (2026-12-14T15:17:53Z, session choice, not owner-reserved): `scan-sp33.md`, the `pre-fix-5/`
  copies and the second amendment are listed in `rb6a/MANIFEST.sha256`. The extract `rb6a/scan-sp33/x/` is **kept** and
  is **not** listed file by file (4,402 files). It is recorded here instead, by:
  - the pinned tar `/home/user/Broiler.VM/src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz`,
    sha256 `f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040`;
  - the extract's sorted per-file list sum `f2c16dcc5ba345b560fb40ec686bf7a76da6f951b8848f0f5c2c12187776c6c7`,
    4,402 files, given by `find . -type f -print0 | sort -z | xargs -0 sha256sum | sha256sum` run from
    `rb6a/scan-sp33/x/` (re-run at this round: same sum, same count).
  - A verifier checks the extract with that command; it is reproducible from the pin, so it may also be removed later
    without loss.
