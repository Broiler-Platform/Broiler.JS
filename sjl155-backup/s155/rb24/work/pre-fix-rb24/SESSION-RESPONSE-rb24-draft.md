# SESSION-RESPONSE (DRAFT), stage RB-24 of the SJL-15.5 B-1 redo: commit 3f (NamedEvaluation names, row NE1)

**Written 2026-12-16 by the designer (the RB-24 log `b1/notes/RB-24-actions.log` from 2026-12-16T23:22:37Z, its first
line); paper only, after SJL-15.5's 3a to 3e runs were seen; not reviewed, not accepted.** It proposes the session
decisions RB-24's design package needs, each with its recommendation first and the alternative not taken, points to the
owner questions the design drafts (Q-155-116, Q-155-117, Q-155-118; Q-155-115 contingent), and reports what bears on
later stages. It records nothing and asks nothing. Nothing was built; no dotnet, `run.sh`, gated script, launch, commit
or branch move; no repository working file was changed (read-only `git show`, `git grep`, `git diff`, `git ls-tree`,
`git rev-parse`, `git status`, `git cat-file` at o3e `9c7a5dda`, Broiler.JS `18345e2b`, Broiler.VM `731c0afc`,
`GIT_OPTIONAL_LOCKS=0`); node v22.23.5 and `python3 -I -B` (3.13.18) ran only under `rb24/work/`. Nothing was written
into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`; config-v13.sh was neither read nor hashed. No model identifier and
no e-mail address appears in any package file; the message draft carries a placeholder where the trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb24/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3f.md` | 3f's design in design-3e's section form (0-14; 14 left for the fixer) |
| `allow-prev-3f.draft.tsv` | the allow draft under 98a against 3e: 3 rows (V039, V041, V042), not filed |
| `snippets-3f/` | 13 DRAFT snippets (no step input) and their `MANIFEST.sha256` |
| `work/design/` | `scan3f.js` (reach classes) and `scan-out/` (every gated population; `cross-ci-3f.txt`), `cross_ci_3f.py`, `ne-forms.js` and `ne-forms-node.tsv` (48 forms, node's answers beside the design's predictions), `gen_snippets3f.py`, `predictions-3f.tsv`, `run-node.js` (byte-equal to rb20's `25545466`), `node-answers-3f.tsv` (13 of 13 equal), `check_allow_form.py`, `qlen.py` (byte-equal to rb20's), `stepc-greps-o3e.txt`, `lists/` (the e populations' file lists from `b1/c3e-g/e-*/rows.tsv`), `vec/` (the 94 vectors files at o3e by `git show`), `selftest/` (the scanner's self-test) |
| `work/o3e-src/` | `git show` copies of the o3e files the design cites by line (14 files) |
| `work/t262/` | the 4,360 test262 files of the three e populations, extracted from the pinned tar (`f58ce791`) |
| `work/read-*` | the readers' scratch (as they left it) |

## Session decisions (recommendation first; alternative not taken)

1. **What 3f replaces** (design 3.2-3.4, 3.7): at declarators and identifier assignments the model gives where a name
   is passed and which; at object data entries and fields, whether a name is passed. *Alternative:* the model at every
   site including destructuring defaults, CreateClass and Module.cs (moves K7's second form and the e-class-neg
   default-export row: owner-reserved, Q-155-117 option 2).
2. **Explicit names where the model answers one** (3.2, 3.3): a value wrapper, never `inferredFunctionName` (3.1), so
   the name no longer depends on the store. The answer changes this makes are listed for the owner (**Q-155-116**,
   recommended option 1). *Alternative:* names only at V039's and V041's arms (option 2).
3. **No clear added or removed** (3.7, finding 4): the model says where a name is passed, not where a pending name
   must be cleared. *Alternative:* clear wherever the model answers none (moves store-time inference forms, S01-S03,
   no row).
4. **CreateClass.cs unchanged** (3.5): the hint's producer reads the model (value-equal); 3g's R-3e-5 trace starts from
   o3e's `className`. *Alternative:* CreateClass reads the model for its own class (moves the e-class-neg row
   `failed -> passed`, no admission: a stop).
5. **Literal-key strings stay the compiler's** (3.4, R-3f-3). *Alternative:* the model's `KeyName` (equality [open]).
6. **The class map** (3.1): one pass over the model's scopes, `ClassBody` scopes, keyed by the class's end offset, a
   miss throws. *Alternatives:* the start offset (misses decorated classes); a fourth SharedTreeWalk callback; folding
   the pass into `MapScopeDeclarations` (equal cost, a larger hunk in 3d's method).
7. **Module.cs unchanged** (R-3f-5; modules budget 0). *Alternative:* read the model there (value-equal names, a sixth
   file outside the re-plan's four).
8. **Five files, one commit** (3.0). *Alternative:* map and sites as two commits (a commit with no row).
9. **No new step-d snippet, no new B-1 probe** (7.1, 8); 13 drafts for diag runs only (**Q-155-118**, recommended
   option 1, diag budget two). *Alternative:* no diag run (option 3).
10. **The allow file** (10): 3 rows, filed by fix 12's route (byte copy to `b1/c3f-g/allow-prev.txt`, cmp-checked,
    HASHCHECK-listed, `A3_ALLOW` that copy) before c3f-a. *Alternative:* `A3_ALLOW` naming the staged path (fix 12's
    ruling W-1/R-7 took the copy).
11. **Step c** (6): **Q-155-115** pre-drafted in the on-stop form (recommended), with the up-front form as the
    alternative; a 3f stepc_owner row is drafted only, never decided.
12. **v13 changes: none** under the recommended answers (10); the B1REF route applies to 3f unchanged; M-1 stays with
    the next v13 change ((lxxxix)(5)).
13. **Leftovers** (5.1): R-3f-1..R-3f-3 placed by the owner (**Q-155-117**, recommended: NE1's "6" half at commit 6);
    R-3f-4..R-3f-6 recorded for R4 (reach 0 or outside the folder).
14. **Budgets for 3f's candidate stage**: compile <=6, development <=3, diag 0 (two under Q-155-118 option 1), modules 0.
15. **The readers' findings, corrected where re-verification differed**: the tests reader's step-d NOTE count 204 is
    **200** (194 against `$REF` + 3 admitted + 3 allowed; the 7 rows 3e moved against 3d no longer move against 3e;
    `check-step-v13.py` L855-L885, L1000-L1018); its INFO count follows: 97. The code reader's "minimum 6 files"
    included CreateClass.cs; the design changes 5 (CreateClass's source is the hint field, 3.5). The code reader's
    line numbers for VisitAssignmentExpression (L192, L221, L233, L282, L551, L1226) are right; the designer's own
    first read of that file used `nl`, which skips blank lines, and was redone with `awk` on the `work/o3e-src` copy
    before any citation. The row reader's
    K7, COL:58, model and class-family findings stand.
16. **Hygiene to record late** (by the stage's logger with `lib dep`, as earlier stages did): the designer's own slips,
    each already written as a DEPARTURE or NOTE line in `RB-24-actions.log` (a `; echo` newline separator in one
    read-only loop; one `2>&1` placed after a file redirect into a read pipe; a plain `ls` of `v13/` and
    `v13/scripts/`); and the three readers' self-reported slips (in their notes: a `| cat` filler; a process
    substitution with `| head -0` and `2>&1` into it; a bare `echo "$A"`; an `ls` glob over `b1`; parents created by
    `mkdir -p`; one malformed `git grep -A`). None wrote outside `rb24/work` but the designer's log lines and the
    package.
17. **Not done by the designer** (outside this step): ruling (lxxxix)(6)'s late DEPARTUREs for the RB-23 verifiers'
    slips and its CORRECTION (324 V13CHECK), and (lxxxix)(7)'s first cont batch at RB-24's start; the stage's
    close lists this package and the log in the cont list and its backup.

## What bears on later stages

- **3f's candidate stage** (after review, and after the owner's answers to Q-155-116, -117, -118): declared files 5;
  mk-tree from o3e; the allow file filed before c3f-a; the predictions of design 9 (d `stop=0 note=200
  rows=111716`, INFO 97; every other step as 3e's SUMMARY).
- **3g** inherits everything design-3e and addendum c1 placed there, unchanged by 3f (design 5.2).
- **R4** names R-3f-1..R-3f-6 with their reach and the owner's answers.
- NEXT_Q after this package: **Q-155-119** (Q-155-106 stays reserved).
