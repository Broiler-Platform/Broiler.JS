# SESSION-RESPONSE (DRAFT), stage RB-20 of the SJL-15.5 B-1 redo: commit 3e (`arguments` and Annex B aliases)

**Written 2026-12-16 by the designer (the RB-20 log's stamps from 2026-12-16T11:49:37Z, its first line; the
11:49:29Z this text first cited is the date -u of the designer's earlier Bash call 6), revised the same day by the
fixer and closer after four review lenses (design-3e.md section 14); paper only, after SJL-15.5's 3a to 3d runs were
seen; not accepted.** It proposes the session decisions RB-20's design package needs, each with its recommendation and
the alternative not taken, points to the owner questions the design drafts (Q-155-107, Q-155-108, Q-155-109, Q-155-111,
Q-155-112; Q-155-110 contingent), and reports what bears on later stages. It records nothing and asks nothing. Nothing
was built; no dotnet, `run.sh`, gated script, launch, commit or branch move; no repository working file was changed
(read-only `git show`, `git grep`, `git rev-parse`, `git status`, at o3d `34e40da4` and Broiler.JS `18345e2b`,
`GIT_OPTIONAL_LOCKS=0`); node v22.23.5 and `python3 -I -B` (3.13.18) ran only under `rb20/work/` but for the departures
recorded late (decision 18). Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. No model
identifier and no e-mail address appears in any package file; the message draft carries a placeholder where the
trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb20/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3e.md` | 3e's design in design-3d's section form (0-14; 14 the review's changes) |
| `snippets-3e/` | 29 DRAFT snippets (no step input; 3e-24..3e-29 the fixer's), `expected.tsv`, `expected-rows.tsv`, `MANIFEST.sha256` (the 29 `.js`) |
| `allow-prev-3e.draft.tsv` | the allow draft under 98a against 3d: 7 rows in three option groups (3b-17's under every option) |
| `expected-snippets-3e-dev.draft.tsv` | D1's expected file under the recommended answers (a 4-line comment header, then 43e835d5 with four EXPECT rows changed) |
| `work/design/` | `gen_snippets3e.py`, `run-node.js` (byte-equal to rb17's `25545466`), `node-answers.tsv` (23), `node-answers-r2.tsv` (29), `predict_gated.py`, `predicted-outputs/`, `allow-rows.tsv`, `gen_dev_expected.py`, `scan3e.js` (the tests reader's), `scan-out-3e/`, `cross_ci_3e.py`, `qlen.py` (rb17's) |
| `work/fix/` | the fixer's: `scan-fix.js` and `scan/` (the review's classes over every population), `cross_ci_3e_r2.py`, `stepc-greps-o3d.txt`, `forbfn-out.txt`, `write_allow_draft.py`, `fix_design.py` and `sections/`, `scan_slips.py`, `show_calls.py`, `dump_cmds.py`, `scan-slips-1.txt` |
| `work/pre-fix-rb20/` | the designer's package as it stood before the fix (38 files) |
| `work/read-*`, `work/review-*` | the three readers' and the four lenses' scratch (as they left it) |
| `work/t262/` | the pinned test262 tree extracted by the readers (test/ only; `work/bulk-sums.sha256`) |

## Decisions proposed (each [S]; recommendation first, the alternative not taken after it)

1. **One commit 3e** (design 3.0). *Not taken:* a split question of its own; the split is offered only as Q-155-108's
   third option.
2. **FF5's scalar gate reads `DirectEvalOrWithWithin`** (design 3.2), and because FF5's cell names
   `DirectEvalInParameters/DirectEvalInBody`, the choice is **put to the owner inside Q-155-108's text** (revised after
   the records lens) rather than taken as a session reading. *Not taken:* the word-for-word swap (an away move on
   `key-in-strict-function`); keeping the AST scan (Q-155-108 option 2).
3. **FF3's eager rule is `ArgumentsNeeded && DirectEvalOrWithWithin`** (3.1 item 2); where `Arguments` is null no eager
   binding (answers equal, 3e-28). *Not taken:* `ArgumentsNeeded` alone (more compiled-code change for equal answers).
4. **`MentionsArguments` replaced by `ArgumentsMapped || ArgumentsVarInCells` (scalar parameters) and `ArgumentsNeeded`
   (tiering)** (revised after the feasibility lens's blocking finding: `ScalarParameterTests` L72 holds a `var
   arguments` at 0 scalar locals); the public property deleted, with an R4 public-api row (3d's precedent). *Not taken:*
   `ArgumentsMapped` alone (step c stops); a test edit (outside the folder); keeping the property fed by a fact.
5. **R-3a-7 closed by the copy-out's alias route, not by VisitBlock L129's flag** (3.3 (a)): the flag also feeds the
   direct-eval conflict and reuse sets. *Not taken:* CI-9's one-flag fix.
6. **The copy-out keeps its own blocking test for names other than `arguments`** (R-3e-3, placed at commits 4-9).
   *Not taken:* `None -> no copy-out` for every name at 3e (it would move the o21 family, away from node, on no gated
   input).
7. **ForLoopPreparation unchanged** (139a supersedes re-plan 3.3's "ForLoopPreparation" item; step b's dump holds the
   copy). *Not taken:* none (139a).
8. **R-3c-6's Kind part taken for 28 reads**; the two AST walkers' reads and CreateClass's two parameters placed
   **inside the series at 3g** (R-3e-5; revised after the records lens: the class parameters were placed at commit 6,
   outside the series, which only the owner can place); R4 corrects design-3c L495's placement. *Not taken:* commit 6;
   mapping `createClass` to the model's constructor kinds now (a default constructor's facts are not traced).
9. **R-3c-7's first site (L733-736) placed with R-3d-4 at 3g** (it is reached only under the eval flag); its Kind read
   taken; **named in Q-155-107's text** (the records lens). *Not taken:* changing it under Q-155-107.
10. **CI-13 closed for the series at 3e** as a scan shape (3e changes neither boundary nor name test); (lxxiii)(7)'s
    rescan continues at every later 3x paper check. *Not taken:* carrying it on to 3g.
11. **R-3a-4 (i)/(ii), R-3b-14, CI-14's coverage limit and R-3e-9 are owner-reserved: Q-155-111** (revised after the
    records lens's blocking finding: 131a put "3a's open leftovers" in 3e and the records place them there; a placement
    elsewhere, or a new snippet, is the owner's). Recommended in the question: place at 3g. *Not taken:* recording them
    open by a session decision (the designer's draft).
12. **Execute's three binding lists** (`lexicalBindings`, `parameterBindings`, `catchParameterNames`; 132a, CI-25) **not
    taken at 3e** (no `Execute` signature change); the placement passes to 3g's design (re-plan 3.6), and R4 corrects it
    if 3g does not change `Execute` either.
13. **IsIfClauseFunction read at VisitIfStatement** under Q-155-108 option 1 (its one lowering use; a 0-reach move),
    with a loud cross-check against the AST's `IsStatement` (the model-soundness lens). *Not taken:* reading it nowhere
    (the cell names it); a silent miss.
14. **No new B-1 probe** (design 8).
15. **Step c: Q-155-110's on-stop form** (design 6). *Alternative (weighed, not recommended):* the up-front form, folding
    the per-commit owner route into the admission stage 3e needs anyway.
16. **Budgets** as (lxxxii): compile <=6, development <=3, diag 0 unless Q-155-109 grants, modules 0.
17. **Reading (u)** is cited as 132a's session reading (records L1122), with the 12-06 text's reading of the same label
    named as a different thing, not engaged at 3e (design 1).
18. **The stage's departures** as late DEPARTUREs, no retake (they were read-only or wrote only under `rb20/work`):
    the readers' (the designer's log line 2, and those the records lens found: the code-sites reader's three
    `2>/dev/null`, two echo separators, a `node --version` outside `rb20/work` and about 57 direct worktree reads; the
    tests-and-moves reader's two `2>/dev/null`, five echo separators, a `node --version` outside `rb20/work` and 16
    direct worktree reads; the rows-and-model reader's echo separators and two direct worktree reads); the designer's
    (its log line 5, stamped 2026-12-16T12:12:38Z, and what it left out or misstated: a second `2>/dev/null`, two node
    runs with a cwd outside `rb20/work`, python3 run **four** times outside `rb20/work` with only one `$(python3 ...)`,
    and line 5 written late without saying so); the four lenses' own; and the RB-19 verifier's five, under (lxxxii). Each
    is recorded by lib dep before the stage's first cont batch (actions-v13.log L22120-L22156).
19. **`arguments` enters an arrow's Annex B list where its alias is an existing var of the arrow** (3.3; the
    model-soundness lens's blocking finding, which the fixer found reaches `3a-39`, a step-d input). *Not taken:* the
    reviewer's option B (VisitBlock L120 testing the block's own function: a further FF3 move, R-3e-9).
20. **A root with host argument names keeps its arguments object** (3.1 item 1: the CommonJS wrapper, node `object`).
    *Not taken:* listing it as an owner-reserved away move.
21. **Under Q-155-108 option 1, `ArgumentsChain`'s program-root guard is deleted** with the root's object (3.1 item 1,
    draft 3e-29). *Not taken:* keeping it (an arrow's eval would be read past at a Script `var arguments`).
22. **R-3a-3's eval form (`3a-50`) placed with R-3d-4 at 3g** (3.6).
23. **101a's "Ask at the stop" is not offered** in Q-155-107/108, with the reason stated (design 12). *Alternative:* the
    session adds it as a fourth option.
24. **The v13 admission stage lands before mk-tree and compile-1** (design 10), and the probe's list change is a new
    dated list file with a config path change; only run-step's proof changes (owner-reserved).

## Owner questions drafted (design 12; nothing asked)

| Question | Header | Ask | Recommended |
|---|---|---|---|
| Q-155-107 (the arrow corrections together, 137a) | Q-155-107 | now | "Correct all at 3e" |
| Q-155-108 (3e's other answer changes, 131a) | Q-155-108 | now | "List all" |
| Q-155-109 (diag runs for the 29 drafts) | Q-155-109 | before the candidate stage | "Diag runs on both" |
| Q-155-110 (timing-only step-c stop) | Q-155-110 | on the stop (up-front form drafted, not recommended) | "Host timing, continue" |
| Q-155-111 (3e's leftovers, 131a) | Q-155-111 | now | "Place at 3g" |
| Q-155-112 (the architecture test outside the folder, 83a) | Q-155-112 | now | "Update it in 3e" |

NEXT_Q after these: Q-155-113. Q-155-106 stays reserved ((lxxxi)).

## What bears on later stages

- **A v13 admission stage is needed before 3e's mk-tree** under the recommended answers: one dated text, six admit rows
  through `mk-admit-v13.py`'s new pinned block and a new admit list, the new D1 expected file at a new path, a new dated
  B1REF list with the `ff2-arrow-destructured` rows and its config path, run-step's "written before commit 1" proof's
  change (owner-reserved), self-test cases, a new B1_LIST_SHA256; under Q-155-112 option 1 a declared
  `--allow-prefix scripts/performance/tests/` (design 10). Under the keep options only the allow file (3b-17's row) is
  needed.
- 3e is launched **with `A3_ALLOW` set** under every option (3b-17).
- 3g's design inherits: FreeNameScan's and the eval-argument write scan's Kind reads, CreateClass's class-kind
  parameters (with a traced default constructor), R-3c-7's first site, the eval kind (R-3d-4) with R-3a-3's eval form,
  Execute's three binding lists' placement, CI-1/CI-2, and under Q-155-111 option 1 R-3a-4 (i)/(ii), R-3b-14, CI-14's
  limit and R-3e-9.
- Commits 4-9 inherit R-3e-3 (the copy-out's own test) and, under the keep options, R-3e-1/2/4/7.
- R4 carries: the public-api row for `FastFunctionScope.MentionsArguments`; the names of the dated admission text and
  the new B1REF list; R-3e-1..R-3e-9; CI-13 closed for the series; design-3c L495's corrected placement; the
  architecture test's outcome under Q-155-112.
