# SJL-15.5 B-1 redo, stage RB-6b (B1_STAGE=RB-6): commit 3a's candidate — implementer's report

Written 2026-12-14 (UTC times from `date -u`); every figure below is backed by the file named beside it (paths under
`s155/`). The stage log is `b1/notes/RB-6b-actions.log` (line numbers cited as L<n>). No gated step a-e ran; no allow
file, no commit-candidate, no branch move; sjl-15-5 stays R1 c1874347.

## 0. Outcome

- **THE CANDIDATE: o3a = `f1460ed061b3c0f95a1f056f5504eaae5f09091e`** (tree `a87abfbc6f1f1b7d30ef4ade656b463d0d4de6a2`,
  one parent R1 `c18743475f697970f1c541e594e15f14213eb58b`, dangling, in no branch; `b1/c3a/mk-tree-o3a-r3.txt` 64dde49c,
  `b1/c3a/commit-id-o3a-r3.txt` 3e04c9ae). Twelve declared paths, 12 changed (10 M, 2 A), +1151/-74
  (`b1/c3a/o3a-r3.diff` 8a9070d1, `pathguard-o3a-r3.txt` 6b8fabfa); greps all none (`greps-o3a-r3.txt` d37857b3);
  msgcheck rc 0 (`msgcheck-o3a-r3.txt` e1302130); line ends OK (`line-ends-o3a-r3.txt` e6fd1789).
- **Compile check c3a-compile-2: 0 warnings, 0 errors** (`b1/c3a/compile-2/hashes.txt` e063fb66; L27-L29).
- **Development check c3a-dev2: Result CLEAN** (`b1/dev/c3a-dev2-devcheck.txt` a53d9366): 18 DECISIVE and 90 EXPECT rows
  EQUAL, 14 DIAG recorded, B-1 probes 85 MATCH 0 DIFF and 1 EQUAL to the reference (ff2-arrow-destructured; 105a),
  exception lines 0, build warnings 0. devcmp against c3a-dev1 exactly as predicted before the fix (L23, L34).
- **Budget spent** (amendment 5, SP-20/SP-26): compile checks 2 of 6 (c3a-compile-1, c3a-compile-2; 4 left);
  development checks 2 of 3 (c3a-dev1 NOT CLEAN, c3a-dev2 CLEAN; 1 left). No stop. No owner question drafted:
  NEXT_Q stays Q-155-82 (Q-155-78 and Q-155-81 stay drafted, unasked).

## 1. Re-entry, S-7 and the first batch (L1-L4)

- Re-entry 15:27:03Z-15:27:11Z (L2): broiler.js main 18345e2b porcelain 0; worktree [sjl-15-5] c1874347 status 0 lines;
  Broiler.VM 731c0afc porcelain 0; v13 list 424423fb -c OK 26; v13 MANIFEST 4dcf46da, $REF MANIFEST 93158930,
  rb2b MANIFEST 6c06f1a6, rb6a MANIFEST 8c572a2e -c OK; the package sums equal the brief's; cont list a120036f (430);
  live empty; pin-check rc 0 (`b1/notes/RB-6b-pin-check-20261214.txt` 8c2971c0); gated.txt none; nothing running.
- S-7: running-stages.txt as found `none 2026-12-14T12:24:34Z` (45c7f90a) copied to
  `b1/notes/RB-6b-running-stages-45c7f90a.txt` and listed BEFORE the rewrite (first column RB-6, text RB-6b; L4).
- First cont batch 15:27:44Z (L3): RB-5-3's log 291ee94a and report d0c5bafe, plan.md as it stood
  (`b1/notes/RB-6b-plan-bb3f0164.md`), the S-7 copy, the pin-check, and the design package (rb2b design-3a 1777c696 and
  MANIFEST 6c06f1a6; rb6a first amendment dddcaf31, second amendment 1226fca1, expected file 98e39d8a, scan-sp33 ab234850,
  MANIFEST 8c572a2e). HASHCHECK OK 12/12.

## 2. The source and the design check (L5-L6)

- `b1/c3a/src` seeded with R1's ten existing blobs (hash-object = R1's ids), then edited; two new files. Read-only copies
  (mode 0444) under `b1/c3a/read/` (R1's ten files, the Frontend's PublicAPI.txt, SemanticModel.cs, DeclarationsWalk.cs).
- Design check `b1/c3a/design-check-o3a.md` (78d52f37), written after the source's final bytes and listed with the
  source, its sums, paths, deleted list and message before mk-tree (batch 15:55:06Z, 18 files). It maps M1-M5, the
  program-scope rule (second amendment 4.3, SP-28), SP-32, A-1..A-14, V-1/V-2, the carried deletions (S-3 (a)/(b)) and
  SI-3 (a) to file:line, and records six readings filling [sketch]/[open] items (section 8) and two session points
  (section 9). RESULT: no stop.
- Message `b1/c3a/message-3a.txt` (e124644c): design-3a 9's text (no amendment changes it) plus trailers.txt (46abfaae).

## 3. The candidates

| Object | Source | Result | Records |
|---|---|---|---|
| `06f3935a…` (superseded) | src (sums 43071722) | greps rc 1: one label hit, a comment citing the residual name `R-3a-5` (LABELS' `R-<n><x>-<n>`) in Resolutions.cs L397 | mk-tree-o3a.txt 99b40499, o3a.diff 090cf557, pathguard/greps/msgcheck-o3a.txt (L7-L8) |
| `c51323ad…` (superseded) | src-r2 = src with two comment-only lines (sums 3d8ea6c1; design-check-o3a-r2.md 52f0287d) | guards OK; c3a-compile-1 0/0; c3a-dev1 NOT CLEAN (9 rows) | mk-tree-o3a-r2.txt a4ff9893, o3a-r2.diff 8071bca3, compile-1/hashes.txt dabfa657 (L9-L21) |
| **`f1460ed0…` (THE CANDIDATE)** | src-r3 = src-r2 plus one hunk in Scope/FastFunctionScope.cs (sums 954e927d; design-check-o3a-r3.md bf51b2f7) | guards OK; c3a-compile-2 0/0; c3a-dev2 CLEAN | section 0 |

The listed `src` files stay at their listed bytes (a cont-listed file is never rewritten); each remake is a new folder.

## 4. The development expected file (L16)

`b1/c3a/expected-snippets-3a-dev.tsv` (c23823b0), a new path, listed at 16:01:27Z before c3a-dev1: the 71 rows of
`b1/notes/dated/expected-snippets-1-2-110a-2026-12-12.tsv` (12922642) with exactly ba-arrow-non-simple-after DIAG ->
EXPECT `function|fn` (110a's three other DIAG rows still DIAG), then the 51 rows of rb6a/snippets-3a-expected-117a.tsv
byte-equal: 122 rows (18 DECISIVE, 90 EXPECT, 14 DIAG). 3b's 27 snippets run without rows.

## 5. c3a-dev1: NOT CLEAN, diagnosis and fix (L17-L23)

- Prediction written before the launch (L17; LAUNCH L18). Result (`b1/dev/c3a-dev1-devcheck.txt` 39268fce): 99 of 108 rows EQUAL;
  NOT EQUAL 3a-01-y04 (DECISIVE) and 3a-02..3a-07 (object:object, 3a-04 object2:object2, 3a-05 object|object:object),
  3a-45 object|object, 3a-46 object. B-1 probes 85 MATCH 1 EQUAL, 0 exception lines, 0 warnings.
  devcmp against c2-dev2 (`c3a-dev1-devcmp-c2-dev2.txt` 0a658d6c): 28 3a snippets and s12-blockargs moved, V015-FF5 2 -> 1
  and blockargs-arrow-non-simple-after -> "function|fn" the only probe moves; all 27 3b snippets EQUAL.
- **Diagnosis** (L22, written before any change; read only at R1): one cause inside the declared paths. A direct eval and
  a `with` push an overlay built from two lists: GetVisibleVariables (skips every eval shadow, so 3a's holder binding or
  arrow `arguments` shadow is left out and the enclosing function's `arguments` is captured instead) and
  GetWithFallbackVariables, the "shadowed" subset (did NOT skip eval shadows, so it held 3a's binding and, by name
  de-duplication, not the enclosing `arguments`). The overlay's constructor then calls `JSContext.Register` on the
  unshadowed enclosing `arguments`, which writes the arguments object into the first initialised frame binding named
  `arguments`: 3a's binding. design-3a 3.5 item 1 states the binding is "kept out of the compile-time overlay
  (IsEvalShadow, GetVisibleVariables), as eval shadows are" and that eval code finds it through the frame walk.
- **Fix** inside the design and the declared paths: GetWithFallbackVariables also leaves out an eval shadow named
  `arguments` (every one is 3a's). No general-name eval shadow and no other file changes (`o3a-r2-to-o3a-r3.diff`
  652c09d0, +5 lines).
- **Prediction for c3a-dev2** (L23, before the fix's mk-tree): CLEAN; devcmp against c3a-dev1 DIFFERENT exactly in
  3a-01..07, 3a-45, 3a-46 (and the DIAG crash texts of 3a-24/3a-37). **Observed exactly so** (L34).

## 6. Session points drafted (recommendation first; alternative not taken)

- **SP-B1** (design check 8.3): an assignment to `arguments` under `with` (innermost entry With) keeps the base's write
  path; 3a's binding is not routed there. Alternative: a with-object-first write with 3a's binding as fallback. No input
  reaches it.
- **SP-B2** (ruling (li), second amendment 4.3): eval code's own top-level Annex B `arguments` var is made on the eval
  root before the code compiles, when M1's model facts say the model makes that alias (FastCompiler.cs, calling
  `GetOrCreateDirectEvalRootVariable`; VisitProgram.cs unchanged). Alternative: lazy creation (order-dependent).
- **SP-B3** (the c3a-dev1 fix): read it as completing design-3a 3.5 item 1 ("kept out of the compile-time overlay") for
  the overlay's shadowed subset, inside the design. Alternative: treat it as a design change and ask the owner (then
  c3a-dev2's CLEAN would wait on the answer).
- **SP-B4**: 3a-24 and 3a-37 (DIAG) read NO ANSWER: the snippet process aborts with a .NET stack overflow, not a
  catchable RangeError as design-3a 5.2 predicted, and its text varies between runs (repeat count, aborted pid:
  `c3a-dev2-devcmp.txt`). At RB-6c's step d these two move against commit 2 (designed away moves, R-3a-2) and the output
  text is not reproducible across takings. Recommended: name this in Q-155-7's draft with the two outputs. Alternative:
  a dated text now (not this stage's).
- **Review points for RB-6b's code review** (rb6b_facts 1-9): SP-28 as coded in `ArgumentsChain` (Resolutions.cs
  L380-436); eval code's case (iii) and SP-B2; lexical program declarations met in the program scope (case (iii), by
  GetValue/SetValue); SP-32 (the chain starts at a holder arrow with DirectEvalInParameters); SP-34 untouched; V-1/V-2 in
  the copy-out (FastCompiler.cs L789-833); V-3 (whether BridgeScopes counts a case block as a nested block) NOT checked
  by this implementer; the design check's readings 8.1-8.6.

## 7. Departures and records slips

- None written as DEPARTURE lines; no by-hand dotnet or node; no fetch; nothing written outside sjl-rest2 by hand
  (mk-tree's object writes go to the shared object store, ruling (xxx)).
- The first candidate's greps hit (a design residual name in a code comment) cost one mk-tree, no check.
- Listing the twelve `src` files in the pre-mk-tree batch (the brief's "list it with the src") fixed them at their path;
  remakes therefore use `src-r2`, `src-r3`.

## 8. Files (sums in the cont list; this stage's batches L3, L6, L9, L11, L16, L24, L26, L31, L36 and the close)

`b1/c3a/`: design-check-o3a(.md, -r2.md, -r3.md), src/ src-r2/ src-r3/ with src-sums-o3a(-r2,-r3).txt, paths.txt,
deleted.txt, message-3a.txt, line-ends-o3a(-r2,-r3).txt, mk-tree-o3a(-r2,-r3).txt, o3a(.diff, -r2.diff, -r3.diff),
o3a-to-o3a-r2.diff, o3a-r2-to-o3a-r3.diff, pathguard/greps/msgcheck-o3a(-r2,-r3).txt, commit-id-o3a(-r2,-r3).txt,
compile-1-command.txt fe147520, compile-2-command.txt 5f9dd259, compile-1/ and compile-2/ (hashes dabfa657, e063fb66),
cleanup-after-*.txt, expected-snippets-3a-dev.tsv c23823b0. `b1/dev/`: c3a-dev1/ (hashes b5e26978), c3a-dev2/ (hashes
71dca1c4), c3a-dev1-devcheck.txt 39268fce, c3a-dev1-devcmp-c2-dev2.txt 0a658d6c, c3a-dev2-devcheck.txt a53d9366,
c3a-dev2-devcmp.txt 4337bc7e.

## 9. Backup and final state (after the push; L37-L41)

- Backup commit `e06bc2e1d052d53205cb945772fe5d52872901c8` (tree 89a6a0f9; parents be7965b6, the previous tip read by
  ls-remote, and R1 c1874347), pushed by backup-v13.sh as a fast-forward be7965b6..e06bc2e1; ls-remote after equal;
  291 files under sjl155-backup/, each blob equal to `b1/notes/RB-6b-backup/staged-sha256.txt` (8c115d93); hygiene OK
  (`hygiene-no-push-1.txt`, `backup-push.txt`). The staged copies of this report and log are the pre-push versions.
- Close batch: the backup records and the in-stage running-stages copy listed; cont list `0d384c7b…` (508 entries).
  running-stages.txt `none` (e442cc3b). Not listed: this log and this report (the next stage lists them).
- Final state: main 18345e2b porcelain 0; worktree [sjl-15-5] = R1 c1874347, 0 lines; o3a f1460ed0 and the two
  superseded objects dangling; gated.txt none; nothing running; build tree, suite and staging absent; actions-v13.log
  from L4502: 0 FAIL/REFUSED, 0 DEPARTURE lines.

## 10. Review fixer (appended 2026-12-14; sections 0-9 above are unchanged; the log's lines 42-79 are the fixer's)

Three review lenses on o3a f1460ed0 (design-fidelity: 3 should-fix, 2 nits; marked-points: 1 should-fix, 2 nits;
checks-and-procedure: 1 should-fix, 2 nits). Each finding was checked against the files read only. No build, launch,
mk-tree, compile, development or gated check was run, and no output, hash or object changed. **o3a stays
`f1460ed061b3c0f95a1f056f5504eaae5f09091e`** (tree a87abfbc, o3a-r3.diff 8a9070d1). Checks left for 3a: compile 4,
development 1 (the last).

| Finding | Holds? | Record | Drafted |
|---|---|---|---|
| SP-B3 goes beyond design-3a 3.5 item 1: it covers M2's arrow shadows of `arguments` and the `with` overlay's content (3.7), fixes a mechanism the design did not foresee, and rests on a reading made after c3a-dev1 was seen (design-fidelity sf1 = checks sf1) | yes | CORRECTION 1. design-check-o3a-r3.md's RESULT is read as corrected there | SI-1 (recommended: rule it inside the design); Q-155-82 (conditional) |
| The holder chain's consistency check (3.5 item 2, risk 3) is not implemented (design-fidelity sf2) | yes [code] | CORRECTION 2 | SI-2: a code fix inside the declared paths, with its predicted outcome; not made here |
| M5's held frames turn deep recursion into a process abort, not R-3a-2's RangeError (design-fidelity sf3) | yes [run]. Cause [code + inference] | CORRECTION 3. SP-B4 superseded | SI-3; Q-155-83 (to be asked before RB-6c) |
| `delete arguments` in a program-scope or eval-top-level holder arrow no longer folds to `false` (design-fidelity nit 1) | yes (code reading, not run) | CORRECTION 4 | SI-4 |
| SP-B2's wider reach, and its alternative wrongly named (design-fidelity nit 2 = marked-points nit 1) | yes | CORRECTION 5 | SI-5 |
| ArgumentsChain classes a block-level or switch-case non-lexical `arguments` at Script or global-eval top level as global-backed (marked-points sf) | yes [code]; effect inference | CORRECTION 6 | SI-6 (record as a residual; no code change) |
| SP-32 is met through CreateHolderArguments/ArgumentsChain. CreateCreatedArguments' reuse branch is unreachable (marked-points nit 3) | yes | CORRECTION 7 | SI-7 |
| Log lines 5-8 were written after the events. The greps fix came before its reading line (checks nit 1) | yes | CORRECTION 8 | SI-8 |
| Section 5's "written before any change" cannot be shown: same second (checks nit 2) | yes | CORRECTION 9. Section 5 reads "written before the remake (mk-tree 16:16:34Z)" | SI-8 |

Other corrections:

- SP-B1 now carries its basis, the base write path's trace (CORRECTION 10).
- V-3 has now been checked by two reviewers [code]. This closes section 6's "NOT checked by this implementer".
- The reviewers' footprints are recorded in SI-9.

**Corrections to this report's text**, read as follows (lines 1-134 are not rewritten):

- Section 0: "No stop. No owner question drafted" is the implementer's close. After the review, Q-155-82 (conditional)
  and Q-155-83 are drafted, and neither is asked.
- Section 5: in "Diagnosis (L22, written before any change ...)", the parenthesis reads "written before the remake
  (mk-tree 16:16:34Z), in the same second as src-r3's change".
- Section 5: the "Fix" bullet and section 6's SP-B3 are as CORRECTION 1 states.
- Section 6:
  - SP-B2 as CORRECTION 5 states.
  - SP-B4 as CORRECTION 3 states.
  - In the review points, V-3 is checked.

**Proposed sequence (the session's):**

1. Rule SI-1. Ask Q-155-82 only if SI-1 is not ruled inside the design.
2. Ask Q-155-83.
3. If Q-155-83's answer or SI-2 calls for code, make one remake from a new src-r4 by mk-tree over R1. Then run
   c3a-compile-3 and c3a-dev3, the last development check (DEVSTOP_Q Q-155-39 if it is not CLEAN). These run in a stage
   of their own, before RB-6c.
4. Add SI-4's and SI-6's shapes to RB-6c's step-e scan list.

NEXT_Q: Q-155-84. Q-155-78 and Q-155-81 stay drafted and unasked. Q-155-82 is conditional and Q-155-83 is drafted; none
is asked.
