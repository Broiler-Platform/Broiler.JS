# SESSION-RESPONSE (DRAFT), stage RB-24 of the SJL-15.5 B-1 redo: commit 3f (NamedEvaluation names, row NE1)

**Written 2026-12-16 by the designer (the RB-24 log `b1/notes/RB-24-actions.log` from 2026-12-16T23:22:37Z, its first
line); reviewed by four lenses and revised by the RB-24 fixer on 2026-12-17 (design-3f section 14; the designer's text
`99009e7d` is kept as `work/pre-fix-rb24/SESSION-RESPONSE-rb24-draft.md`); paper only, after SJL-15.5's 3a to 3e runs
were seen; not accepted.** It proposes the session decisions RB-24's design package needs, each with its
recommendation first and the alternative not taken, points to the owner questions the design drafts (Q-155-116,
Q-155-117, Q-155-118; Q-155-115 contingent), and reports what bears on later stages. It records nothing and asks
nothing. Nothing was built; no dotnet, `run.sh`, gated script, launch, commit or branch move; no repository working
file was changed (read-only `git show`, `git grep`, `git diff`, `git ls-tree`, `git rev-parse`, `git status`, `git
cat-file` at o3e `9c7a5dda`, Broiler.JS `18345e2b`, Broiler.VM `731c0afc`, `GIT_OPTIONAL_LOCKS=0`; the commands beyond
`git show`/`git grep` are recorded as late DEPARTUREs, actions-v13.log L25911-L25934); node v22.23.5 and `python3 -I -B`
(3.13.18) ran only under `rb24/work/`. Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`;
config-v13.sh was neither read nor hashed. No model identifier and no e-mail address appears in any package file; the
message draft carries a placeholder where the trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb24/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3f.md` | 3f's design in design-3e's section form (0-14; 14 the review's findings and outcomes) |
| `allow-prev-3f.draft.tsv` | the allow draft under 98a against 3e: 3 rows (V039, V041, V042), not filed (header restated at review, rows unchanged) |
| `snippets-3f/` | 17 DRAFT snippets (no step input; 3f-14 to 3f-17 added at review) and their `MANIFEST.sha256` |
| `work/design/` | `scan3f.js` (reach classes) and `scan-out/` (every gated population; `cross-ci-3f.txt`), `cross_ci_3f.py`, `ne-forms.js` and `ne-forms-node.tsv` (48 forms, node's answers beside the design's predictions), `gen_snippets3f.py`, `predictions-3f.tsv` (the diag runs' expected rows), `run-node.js` (byte-equal to rb20's `25545466`), `node-answers-3f.tsv` (13 of 13 equal) and `node-answers-3f-r2.tsv` (17 of 17 equal), `check_allow_form.py`, `qlen.py` (byte-equal to rb20's), `stepc-greps-o3e.txt`, `lists/`, `vec/` (the 94 vectors files at o3e by `git show`), `selftest/` |
| `work/o3e-src/` | `git show` copies of the o3e files the design cites by line (14 files) |
| `work/t262/` | the 4,360 test262 files of the three e populations, extracted from the pinned tar (`f58ce791`) |
| `work/read-*`, `work/review-*` | the readers' and the four review lenses' scratch (as they left it) |
| `work/pre-fix-rb24/`, `work/fix/` | the designer's files before the fix; the fixer's scripts and outputs (`scan_slips.py`, `noat.py`, `evfn_superset.py`, `dump_cmds.py` and their outputs) |

## Session decisions (recommendation first; alternative not taken)

1. **What 3f replaces** (design 3.2-3.4, 3.7): at declarators and identifier assignments the model gives where a name
   is passed and which; at object data entries and fields, whether a name is passed. *Alternative:* the model at every
   site including destructuring defaults, CreateClass and Module.cs (moves K7's second form and the e-class-neg
   default-export row: owner-reserved, Q-155-117 option 2).
2. **Explicit names where the model answers one** (3.2, 3.3): a value wrapper, never `inferredFunctionName` (3.1), so
   the name no longer depends on the store. The answer changes this makes are listed in design 3.9 (L1-L7 toward the
   specification, A1 away; revised at review: the scalar locals, a direct eval in a function, the for-loop
   temporaries, the eval shadow's conditional case and the static-name exception were added) and put to the owner
   (**Q-155-116**, recommended option 1). *Alternative:* the declarator and logical arms only (option 2: the with and
   global-property forms keep `""`).
3. **No clear added or removed** (3.7, finding 4): the model says where a name is passed, not where a pending name
   must be cleared. *Alternative:* clear wherever the model answers none (moves store-time inference forms, S01-S03,
   no row).
4. **CreateClass.cs unchanged** (3.5): the hint's producer reads the model; 3g's R-3e-5 trace starts from o3e's
   `className`. **This reads re-plan 3.4's and ruling (lxxxix)(8)'s CreateClass site as met through its two inputs**
   (the hint and the field gate) and so declares five files that are not the re-plan's four (3.0, revised at review);
   the session rules on that reading, and Q-155-117 tells the owner. *Alternative:* CreateClass reads the model for its
   own class (moves the e-class-neg row `failed -> passed`, no admission: a stop).
5. **Literal-key strings stay the compiler's** (3.4, R-3f-3). *Alternative:* the model's `KeyName` (equality [open]).
6. **The class map** (3.1): one pass over the model's scopes, `ClassBody` scopes, keyed by the class's end offset, a
   miss throws. *Alternatives:* the start offset (misses decorated classes); a fourth SharedTreeWalk callback; folding
   the pass into `MapScopeDeclarations` (equal cost, a larger hunk in 3d's method).
7. **Module.cs unchanged** (R-3f-5; modules budget 0). *Alternative:* read the model there (value-equal names, a sixth
   file outside the re-plan's four).
8. **Five files, one commit** (3.0). *Alternative:* map and sites as two commits (a commit with no row).
9. **No new step-d snippet, no new B-1 probe** (7.1, 8); 17 drafts for diag runs only (**Q-155-118**, recommended
   option 1, diag budget two; `predictions-3f.tsv` the expected rows, read by 7.2's rule). *Alternative:* no diag run
   (option 3).
10. **The allow file** (10): 3 rows, filed by fix 12's route before c3f-a, fields 1-4 byte-equal to the draft (field
    5 and the header may name the reviewed design and the owner's answer). *Alternative:* `A3_ALLOW` naming the staged
    path (fix 12's ruling W-1/R-7 took the copy).
11. **Step c** (6): **Q-155-115** pre-drafted in the on-stop form (recommended), with the up-front form as the
    alternative; a 3f stepc_owner row is drafted only, never decided.
12. **v13 changes: none** under the recommended answers (10); the B1REF route applies to 3f unchanged; M-1 stays with
    the next v13 change ((lxxxix)(5)).
13. **Leftovers** (5.1): R-3f-1..R-3f-3 placed by the owner (**Q-155-117**, recommended: NE1's "6" half at commit 6);
    R-3f-4..R-3f-7 recorded for R4 (reach 0 or outside the folder; R-3f-7, added at review, is the runtime's
    `HasPlaceholderName`, outside the folder under 83a, its one answer change listed inside Q-155-116).
14. **Budgets for 3f's candidate stage**: compile <=6, development <=3 (D1-D3 as design 7.4), diag 0 (two under
    Q-155-118 option 1), modules 0.
15. **The readers' findings, corrected where re-verification differed**: the tests reader's step-d NOTE count 204 is
    **200** (194 against `$REF` + 3 admitted + 3 allowed; the 7 rows 3e moved against 3d no longer move against 3e;
    `check-step-v13.py` L855-L885, L1000-L1018); its INFO count follows: 97. The code reader's "minimum 6 files"
    included CreateClass.cs; the design changes 5 (CreateClass's source is the hint field, 3.5). The code reader's
    line numbers for VisitAssignmentExpression (L192, L221, L233, L282, L551, L1226) are right; the designer's own
    first read of that file used `nl`, which skips blank lines, and was redone with `awk` on the `work/o3e-src` copy
    before any citation. The row reader's K7, COL:58, model and class-family findings stand.
16. **Hygiene, recorded late by `lib dep` (no retake)** (revised at review, records lens should-fix 5): the designer's
    stage-log lines 10-11 named only some of its slips and were not written by `lib dep`; this response's earlier claim
    that each designer slip was "already written as a DEPARTURE or NOTE line" was wrong. Every slip the records lens and
    the fixer's transcript scan (`work/fix/scan-slips-1.txt`) found is now a DEPARTURE in actions-v13.log: L25911 the
    designer (four more `; echo` separators, a bare `; echo;`, the `2>&1` after a file redirect, the plain `ls` of
    `v13`, four `mkdir -p`, `git ls-tree`/`cat-file`/`diff`); L25914 the code-sites reader (`git ls-files`/`ls-tree`/
    `cat-file`/`log`/`diff`, a `| cat` filler); L25917 the row-and-model reader (a `2>&1` inside `$(...)`, `tar -xzOf`
    reads, `git ls-tree`, `mkdir -p`); L25920 the tests-and-moves reader (a process substitution with `| head -0`,
    `; echo` separators and labels, `tar -xzOf` reads, `git ls-tree`/`diff`, `mkdir -p`); L25923, L25926, L25929 and
    L25934 the four review lenses (the predictions lens's three `2>/dev/null` among them; the feasibility lens's
    `<(true)`). None wrote outside `rb24/work` but the designer's log lines and the package.
17. **(lxxxix)(6)/(7)'s start records** were not done by the designer and are now done by the fixer, before its
    first cont batch: the RB-23 verifier's two slips (AL L25905, L25908), the CORRECTION (324 V13CHECK) in the stage
    log, the dated no-at-sign copy of `v13-fix13-actions.log` ((lxxxix)(3)), the first batch (2026-12-17T00:09:26Z,
    cont L5566-L5572), the S-7 copy and the RB-24 running-stages row; their lateness is a DEPARTURE (AL L25962).
    *Alternative:* none (they were due at the start).
18. **The development checks** (7.4, added at review): D1 under the existing 3e D1 expected file unchanged; devcmp
    against `c3e-dev1` shows only the bundle's V039, V041 and V042. *Alternative:* a new expected file (no snippet
    is predicted to move, so none is needed).
19. **3f-05 re-classed DIAG** (7.2, added at review): its base column is a medium inference whose failure would be an
    unlisted change; it is listed conditionally (3.9 L7) and named among the five base answers a diag run settles.
    *Alternative:* keep it EXPECT (an unpredicted base answer would then be a design revision rather than a reading).

## What bears on later stages

- **3f's candidate stage** (after the owner's answers to Q-155-116, -117, -118): declared files 5; mk-tree from o3e;
  D1 as design 7.4; the allow file filed before c3f-a; the predictions of design 9 (d `stop=0 note=200
  rows=111716`, INFO 97; every other step as 3e's SUMMARY).
- **3g** inherits everything design-3e and addendum c1 placed there, unchanged by 3f (design 5.2).
- **R4** names R-3f-1..R-3f-7 with their reach, design 3.9's lines as the owner lists them, and the owner's answers.
- NEXT_Q after this package: **Q-155-119** (Q-155-106 stays reserved).
