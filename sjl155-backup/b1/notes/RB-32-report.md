# RB-32 report: commit 4's paper design (the expressions family), reviewed and fixed

Stage RB-32 (B1_STAGE=RB-32) of the SJL-15.5 B-1 redo, under answer 164a's map (commit 4 = expressions, the first commit
of B-1c3). Written 2026-12-18 by the stage's fixer and closer, before the close batch and the backup; not edited
afterwards. The stage log is `b1/notes/RB-32-actions.log`; the close batch, the backup push and the final state follow
this report there. Paper only: no build, dotnet, `run.sh`, gated script, launch, mk-tree, commit or branch move; node
v22.23.5 and `python3 -I -B` only under `s155/rb32/work`; config-v13.sh hashed only.

## 1. The package

`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb32/`, its `MANIFEST.sha256`
`08441828b8dea3e92dedaf86a7f8e0e693f6d9b3f63f0137395cf9331e3b7e07` (41 entries, `-c --quiet` 0 lines):

- `design-4.md` `150eebb9939e674fad4367bb854796255e33258d605daa3bb7f4cd6302a32a71` (1062 lines; sections 0-14; the
  designer's draft was `1a9b8e3c`, kept in `work/pre-fix-rb32/`);
- `SESSION-RESPONSE-rb32-draft.md` `c0fc1a7a86fa9b982fcc2d68a3f03e733d28ba9a72c2549b0f232a0180a00e42`;
- `allow-prev-4.draft.tsv` `f4fed44d` (header only, unchanged);
- `work/design/`: `forms-4.js` `a5056bd3` -> `forms-4-node.tsv` `1be1b294`; `forms-4-review.js` `5e338d48` ->
  `forms-4-review-node.tsv` `e9aefbb9` (added at review); `qlen.py` `09a4f27b`, `qlen.txt` `6c8ebc1c` (0 TOO LONG);
- `work/fix/` (`tail-12-14.md` `c8763ff9`, `splice.py` `c4368de0`), `work/pre-fix-rb32/` (8 files), the reader's and
  three lenses' scratch (22 files).

## 2. What the design says (after the fix)

Commit 4 owes the expressions family's share of SC1's and RS1's field-5 "4-9" (no other row's field 5 reaches 4; all 29
rows re-read). The expression visitors lower the library's `Expression` nodes, each paired once per compile with the
bridged node the bridge made from it, before the for-loop pass, in two identity maps outside the bridged nodes. The
pairing follows the bridge's own build order builder by builder (shorthand, rest, AssignmentPattern, elision,
decorator, StaticBlock and specifier rules mirrored); the bridged walk is in `Preparer.Walk`'s form; any difference
drops the join for the whole compile, so every expression keeps today's bridged lowering. The bridged visitors stay whole
as the fallback (one entry line each); for-loop heads stay bridged (Rule H); the eval branch, super calls, the
function/class frontier, `import` and speculation stay with 8, 6, 7 and 9. The library path enters every child through
its partner, so the bridged base's stack guard alone segments. Type tests go through `BridgedView` (parentheses
transparent, the bridge's merged classes). A tagged template's raw text keeps o3g's exact trims (a known divergence
after a leading `}`, R-4-9, Q-155-138). **No move is predicted at any step**, against 3g or `$REF`; the allow draft is
header only and `A3_ALLOW` stays unset. Size: 31 files, about 5,500-7,000 new lines; the split into 4a-4d is
recommended through Q-155-134.

## 3. Finding outcomes (32: 2 blocking, 18 should-fix, 12 nits; design-4.md section 14)

| Lens | Findings | Outcome |
|---|---|---|
| model soundness | MS-1 (blocking: raw text), MS-2 (blocking: the join's walks), MS-3 (the guard), MS-4 (site key), MS-5 (type tests); nits MS-6, MS-7 | all FIXED or ANSWERED; MS-1's toward fix DRAFTED as Q-155-138 |
| predictions | P-1 (row d's list), P-2 (the forms check nothing), P-3 (speculation classes), P-4 (untagged cells); nits P-5, P-6, P-7 | all FIXED |
| records | R-1 (3f's items outside the folder), R-2 (3g's leftovers), R-3 (field 5), R-4 (Q-155-134), R-5 ((u)'s scope), R-6 (declared files), R-7 (what ran; log lines), R-8 (reader slips); nits R-9, R-10, R-11 | all FIXED or ANSWERED |
| feasibility | F-1 (declared list), F-2 (v13 fix before the candidate), F-3 (budget evidence); nits F-4, F-5, F-6, F-7 | all FIXED or ANSWERED; F-4 DRAFTED as Q-155-139 |

No finding was rejected. Every prediction, the allow draft, the B1REF route and the budgets are unchanged by the fix.

## 4. Owner questions (drafted, none asked; NEXT_Q after them Q-155-140; Q-155-106 reserved)

| Number | Header | Ask when | Recommended |
|---|---|---|---|
| Q-155-134 | `4 form` | now | Split into 4a-4d |
| Q-155-135 | `4 placements` | now | Place as drafted |
| Q-155-136 | `4 diag` | before the candidate | Grant run and switch |
| Q-155-137 | `4 step c` | on stop (up-front form with Q-155-134 under its option 1) | Host timing, continue (up-front: Add 4a-4d now) |
| Q-155-138 | `4 raw text` | now | Keep and record |
| Q-155-139 | `5 docs hop` | with Q-155-134 under its option 1, else at commit 5's planning | One hop for 5-11 |

Texts, options and limits are in design-4.md section 12 (qlen.txt: every question at most 1,000 characters, headers at
most 12, labels at most 5 words with "(Recommended)" counted).

## 5. v13 changes needed before commit 4's gated steps

None under Q-155-134 option 2 (one commit). Under option 1, a v13 fix in fix 14's form **before 4a's candidate stage**:
the order `... 3g 4a 4b 4c 4d 5 ...`, `DOCS_HOP_ONE_IDS` `3c 4a` with `[4a]=160a`, self-test cases, a dated text, a new
list and MANIFEST; with it, if asked together, Q-155-137's up-front rows for 4a-4d and Q-155-139's hop for 5-11.
Contingent: a stepc_owner row on a step-c stop (Q-155-137); Q-155-138 option 2 (an allow row and a new input). Nothing
in config-v13.sh.

## 6. Records made by this stage (before this report)

- Re-entry: every value equal to the brief (log line 16).
- S-7 copy `b1/notes/RB-32-running-stages-d67202da.txt` and the dated plan copy `b1/notes/RB-32-notes-plan-321b3c0d.md`.
- Late DEPARTUREs by lib dep, before the first batch: actions-v13.log L43979 (the fix-14 verifier, bounds
  2026-12-17T22:45:37Z-22:50:58Z, with its write `v13/work/fix14-verify-q1.txt` `e2e0a44c`), L43982 (designer), L43985,
  L43988, L43991 (the three readers), L43994, L43997, L44000, L44003 (the four lenses); own L44006 and L44079.
- The first cont batch 2026-12-17T23:58:31Z (cont L10827-L10848, 21 entries: the sixteen `v13-fix14-backup` records,
  `fix14-verify-q1.txt` (cont-listed under (cv), not removed), `v13-fix14-actions.log` `5caa883a`, the plan copy, the
  S-7 copy, `fix14-wf-output.md` `15d3f5f2`); cont list `fa33bdab`, 10570 entries; HASHCHECK 21 of 21 OK.
- `running-stages.txt` rewritten to the RB-32 row at 2026-12-17T23:59:01Z (`0d5fe07c`) after the S-7 check.
- The designer's two unlogged Writes late-logged and log line 8's stamp corrected (23:23:34Z).

## 7. Session points (recommendation first; alternative not taken)

1. Accept design-4.md `150eebb9` as commit 4's reviewed paper design, subject to Q-155-134 to Q-155-136 and Q-155-138
   (alternative: a second review round before asking).
2. Ask Q-155-134, Q-155-135 and Q-155-138 now; with Q-155-134 option 1 also Q-155-137's up-front form and Q-155-139
   (alternative: ask Q-155-134 alone first).
3. The fixer's departures and every late DEPARTURE above are accepted with no retake (alternative: retake the reads).
4. The next stage's first cont batch lists `RB-32-actions.log` as it finally stands and a dated copy of
   `b1/notes/plan.md` as it then stands (with backup-v13.sh's line), and `s155/rb32-wf-output.md` if one is written (out
   of backups); this report and the package are listed in this stage's close batch.
5. The four start-line commits on no ref stay reachable: no gc, no prune; a keep bundle before any ref-writing stage.
