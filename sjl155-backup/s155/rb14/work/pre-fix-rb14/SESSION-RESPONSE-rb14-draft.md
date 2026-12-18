# SESSION-RESPONSE (DRAFT), stage RB-14 of the SJL-15.5 B-1 redo: commit 3c (function facts)

**Written 2026-12-15 from 16:40:03Z to 17:04:42Z (the RB-14 log's designer stamps, date -u), paper only, after SJL-15.5's
3a and 3b runs were seen; a draft, not accepted** (RB-14's four lenses, fixer and verifier follow). It proposes the
session decisions RB-14's design package needs, each with its recommendation and the alternative not taken, drafts in
full the owner questions the design raises (Q-155-99, Q-155-100; Q-155-101 contingent), and reports what bears on other
stages. It records nothing and asks nothing. Nothing was built; no dotnet, `run.sh`, gated script or gate lock ran; no
repository working file was changed (read-only `git show`, `git grep`, `git rev-parse`, `git diff --stat`,
`git ls-files` at Broiler.JS R3 `f711a2b0`, `18345e2b`, `159fd811`); node v22.23.5 and `python3 -I -B` (3.13.18) ran only
under `rb14/work/`. Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. Outside `rb14/` this stage
wrote only its log lines in `s155/b1/notes/RB-14-actions.log` and the S-7 copy of `running-stages.txt`. No model
identifier and no e-mail address appears in any file; the message draft carries a placeholder where the trailers go.

## The package

All paths under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb14/` (sums in `MANIFEST.sha256`).

| File | What it is |
|---|---|
| `design-3c.md` | 3c's design in design-3b's section form: what binds, rows taken and left, the change per row with R3's sites, rulings carried, residuals (R-3c-1..5), step c, draft snippets, probes, predictions a-e, allow draft, message draft, Q-155-99/-100/-101, risks |
| `snippets-3c/` | 23 DRAFT snippets (no step input), `expected.tsv`, `expected-rows.tsv`, `MANIFEST.sha256` (the 23 `.js`) |
| `allow-prev-3c.draft.tsv` | the allow draft under 98a against 3b: two rows (V010-FF4, `ff4/0002`), admitted L2258, L2148 |
| `work/design/` | `gen_snippets3c.py`, `gen_allow3c.py`, `run-node.js` (byte-equal to RB-2c's, `25545466`), `node-answers.tsv`, `scan3c-design.js` (revision 2) and `scan-out/`, `dump_vectors.py` and `vectors-R3-scripts.tsv`, `cross_ci.py`; `snippets-3c-run/` (the copy node ran; its `.js` byte-equal to the package's) |
| `work/read-*` | the three readers' scratch (their oracles, scans and copies), kept as they wrote them |
| `work/t262/` | the pinned test262 tar's extraction (tests reader); outside the manifest |

## Session decisions [S] (recommended first; alternatives not taken recorded)

1. **Labelling.** `design-3c.md` is the first text of 3c, dated 2026-12-15, written after 3a's and 3b's runs were seen.
   *Not taken:* none (no earlier 3c text exists).
2. **131a's "separate parameter environment"** is read as FF4 (the separate variable environment), by Q-155-95's own
   option wording. *Not taken:* the parameter environment of FDI steps 19-20 (no row names it). If the session doubts
   the reading, it is an owner answer read differently: ask.
3. **FF1** at both sites, the program keeping `isModuleCompilation || forcedStrict ||` ((lxxiii)(2)) and a function its
   inherited term; the program's `IsStrict` taken from the one `ProgramNode` entry in `MapFunctionFacts`;
   `HasUseStrictDirective`, its literal test and CI-25's forward-reference comment deleted. *Not taken:* `facts.IsStrict`
   alone at the function site (goal-dependent under 114a-M4); `model.Functions[0]` by position.
4. **FF4's eval-code arm** stays the compiler's `isDirectEvalCompilation && IsStrictMode` (now fed by the model's
   strictness through `isStrictProgram`). *Not taken:* the program's fact (reads the goal; CI-1).
5. **VisitBlock L98** reads `HasSeparateVariableEnvironment`; **L101's lexical flag kept** (R-3a-7 to 3e). *Not taken:*
   keeping the proxy; fixing the flag (moves `3a-41`, a 94a stop).
6. **FastCompiler L731-737, L838-843** (Annex B arrow sites) stay for 3e with AB1's rest. *Not taken:* switching them at
   3c (no gated input reads the difference; AFNX 0).
7. **FF6** at the sites with the facts in hand (CreateFunction, the four FastCompiler block-function sites,
   `HoldsFrameBindings`, `TryPlanScalarReplacement` through its caller); FastFunctionScope's constructor, the four
   statement visitors and `NumericLoopPlanner` left (R-3c-3); no new `Kind` read, `IsArrowFunction` kept. *Not taken:*
   passing the facts to FastFunctionScope (two more files, a constructor signature); every `IsArrowFunction` read to
   `Kind == Arrow` (3a/3b files and CI-11's site, no answer change).
8. **FF2**: nothing to move; `NumericLocalAnalysis`'s parameter walk recorded as R-3c-4 (a tier policy, not
   value-neutral to switch). *Not taken:* switching it at 3c.
9. **Files declared**: five, all in the compiler folder (design 3.0). *Not taken:* FastFunctionScope.cs and the
   statement visitors (decision 7).
10. **R-3c-1** (an arrow with one environment keeps R3's fresh body binding; `ff2-arrow-destructured` stays `undefined`,
    read against the reference by 105a) recorded, not 3c's: DE2's names for arrows, 3d. *Not taken:* correcting it at
    3c (a 105a stop and a DE2 change).
11. **No new B-1 probe** (design 8). *Not taken:* twins of `3c-08`/`3c-10` (each DIFFs at the reference).
12. **The allow draft**: two rows; empty under Q-155-99's options 2 or 3. Filed by the gated stage after its (xlv)
    key-form check, without the comment lines, as `b1/c3a-r/allow-prev.txt`.
13. **Budgets** ((lxxiii)(4)): compile up to six, development up to three, diag 0 unless Q-155-100 option 1 grants one run,
    modules 0.
14. **Departure of this stage**: one read-only process substitution (`diff <(...) <(...)`) comparing the two snippet
    copies' sums, logged as a DEPARTURE at once and redone with `cmp` over two files under `rb14/work/design`; it wrote
    nothing. *Not taken:* hiding it.
15. **Scan shapes** ((lxxiii)(7)): the design-stage rescan (design 5.4) finds no input holding a CI shape and a 3c
    class; the gated stage's paper check repeats it against the candidate's diff.

## Owner questions drafted (from NEXT_Q Q-155-99; texts in design-3c.md 12)

- **Q-155-99** (blocks the candidate): how 3c builds reading (t)'s names, since the bridge's hoisting list omits them for
  non-arrow functions. Recommended: "Model's declarations at 3c". Alternatives: arrows at 3c and functions at 3d; FF4
  wholly to 3d.
- **Q-155-100** (blocks the development checks): FF1's and FF4's predicted corrections that no gated input sees.
  Recommended: "Own diag run, as 128a" (one run of the 23 drafts on the candidate). Alternatives: make them step-d
  inputs; record only.
- **Q-155-101** (contingent; asked only at a timing-only step-c stop): host timing for this commit (recommended),
  for 3c-3g, or measure first; the both-failed form separately.

After these, the next new number is Q-155-102.

## What bears on other stages

- **3d**: R-3c-1 (arrows' one environment; 105a's stop on `ff2-arrow-destructured`), R-3c-3 (FF6 at FastFunctionScope
  and the statement visitors), and under Q-155-99 options 2 or 3 FF4's non-arrow part with V010 and `ff4/0002`.
- **3e**: R-3a-7 (L101's lexical flag, `3a-41`), the Annex B arrow sites, `3a-48`/`3a-49` (a body eval's `var` under
  parameter expressions, `1:1` against node's `2:1`, FF5/RS2's matter).
- **3g**: CI-1/CI-2 still carried (no 3x commit reads the goal so far).
- **The records commit R4**: name FF1's corrections and FF4's arrow and function-name corrections in 3c's cut-over note.
- **Re-plan corrections** (c1169db4, 3.1): the bridge's parameter-name filter (BridgeScopes L238-248) contradicts "DE2's
  names ... where the lowering reads them"; FF2's "nothing left" misses NumericLocalAnalysis L356, L573-582 (a policy);
  the nearest snippets include `3a-48`, `3a-49`, `3a-41` (all predicted unmoved).
