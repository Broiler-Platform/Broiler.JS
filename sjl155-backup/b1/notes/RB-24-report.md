# SJL-15.5 B-1 redo, stage RB-24: the paper design of commit 3f (NamedEvaluation names, row NE1), fixer's and closer's report

Paper only, 2026-12-16 to 2026-12-17. No build, run, gated step, launch, mk-tree, commit or branch move; no dotnet;
node v22.23.5 and `python3 -I -B` (3.13.18) only under `s155/rb24/work`; no v13 script but lib-v13.sh's functions
(V13CHECK, HASHCHECK, live, cont-check, dep) and backup-v13.sh; no fetch (ls-remote only); config-v13.sh never read by
hand (hashed only, by the v13 list's `sha256sum -c`). Paths are relative to `sjl-rest2/s155/` unless they start with
`/`. "Log line N" is a line of `b1/notes/RB-24-actions.log`; "AL Ln" a line of `b1/notes/actions-v13.log`.

## 0. Result

- **Design (final):** `rb24/design-3f.md`, 853 lines,
  `f05dd7a5` (full sum in the log's FIX line and the MANIFEST). The designer's text `cdc3d9be` is kept as
  `rb24/work/pre-fix-rb24/design-3f.md`; section 14 lists every finding and its outcome.
- **Package:** `rb24/MANIFEST.sha256` `b9ab3f299d858965f6903dec900f5ab519e997ef2daff27a7df33dfe5d604db9` (4594 files,
  every file under rb24 but itself, `work/t262` included as the designer's rule had it; `sha256sum -c` 0 not OK).
- **Others:** `SESSION-RESPONSE-rb24-draft.md` `ccdb4d24` (decisions 1-19); `allow-prev-3f.draft.tsv` `f728a177`
  (header restated; the three data rows unchanged, `d32ceeb7` before and after); `snippets-3f/MANIFEST.sha256`
  `717c7bfa` (17 drafts; node `work/design/node-answers-3f-r2.tsv` `fe70d7b2`, 17 of 17 equal);
  `work/design/predictions-3f.tsv` `8b6c8004` (the diag runs' expected rows).
- **Outcomes:** 1 blocking fixed, 12 should-fix fixed, 7 nits answered; **no new owner question**. The most
  consequential: the predictions lens's blocking finding, a function's non-captured `var` and parameters held as plain
  `JSValue` locals that never infer, so 3f's explicit name changes ordinary function code (`(function () { var f =
  function () {}; return f.name; })()` from `""` to `"f"` by inference) - an unlisted change under 131a that the design
  had called unchanged. It and four more families (a direct eval inside a function, the for-loop pass's temporaries,
  the eval shadow's conditional case, and one move away: a static `name` field of `""`) are now design 3.9's list and
  Q-155-116's text. **Gated predictions unchanged**: step d `stop=0 note=200 rows=111716` (V039, V041, V042 move,
  admitted and allowed), INFO 97; every other step equal to 3e; no review class reaches a name-reading gated input.
- **Owner questions drafted (none asked):** Q-155-115 (contingent, on a step-c timing stop), Q-155-116, Q-155-117,
  Q-155-118. NEXT_Q after them **Q-155-119**; Q-155-106 reserved.
- **State:** worktree `/home/user/js-sjl155` HEAD = `refs/heads/sjl-15-5` = o3e `9c7a5dda` (commit 3e; never
  pushed), clean; nothing gated; no v13 change needed before 3f's gated steps under the recommended answers.

## 1. Re-entry, S-7, departures, the dated copy and the first cont batch (log lines 16-24)

- Re-entry read only (log line 17): v13 list `a325089e`, -c 0 lines; live 0 bytes; cont-check OK `304865f8` 5345
  (AL L25898-L25902); gated.txt `none 2026-12-16T22:32:58Z`; launch-events.log 350 lines; running-stages `dcf4e431`;
  backup `aaf69564`; worktree clean at o3e; broiler.js `18345e2b` clean.
- S-7 (log line 18): `b1/notes/RB-24-running-stages-dcf4e431.txt` and the dated plan copy
  `b1/notes/RB-24-notes-plan-14cb3241.md`, both 0444, cmp-equal.
- **Late DEPARTUREs by lib dep before the first batch** (log line 19; ruling (lxxxix)(6)): AL L25905 and L25908 (the
  RB-23 verifier's two slips, cited from `fix13-rb23-wf-output.md` e432e77d L377/L384); L25911 (designer), L25914
  (code-sites reader), L25917 (row-and-model reader), L25920 (tests-and-moves reader, with a process substitution the
  records lens had not named), L25923, L25926, L25929, L25934 (the four review lenses). The fix-13 verifier's denied
  call is already held at **AL L25400** (RB-23's start), so it was not recorded again. 0 FAIL or REFUSED (one dep
  refused on stderr before writing and retried).
- **CORRECTION** (log line 20; (lxxxix)(6)): RB-23 report L274 and RB-23-actions.log line 47 read 324 V13CHECK over AL
  L25393-L25808, not 319 (re-counted: 324 V13CHECK, 88 HASHCHECK, 4 DEPARTURE).
- **Dated no-at-sign copy** (log line 21; (lxxxix)(3)): `b1/notes/dated/v13-fix13-actions-2026-12-16-noat.log`
  `c0fd8730` by `rb24/work/fix/noat.py`; diff shows one hunk `49c49`, and line 49 of the source with its at-sign
  deleted equals the copy's; `0afddce6` and its snapshot `aa7f607c` unedited. The copy keeps line 28's diff hunk
  header (`@@ ... @@`), which the ruling does not name.
- **First cont batch 2026-12-17T00:09:26Z** (log line 22; (lxxxix)(7)): RB-23-actions.log `38927d36` (78 lines),
  RB-23-report.md `ec1efb98` (329 lines), the dated plan copy `14cb3241`, the S-7 copy `dcf4e431`, the no-at-sign copy
  `c0fd8730`, `fix13-rb23-wf-output.md` `e432e77d` (out of backups); cont L5566-L5572; after: cont list OK
  `23764896f2e439760a0997884488e2f05508ace99db1413d39edd7f03bd561c0` 5351 entries; HASHCHECK OK 6 of 6 (AL
  L25935-L25959). The fix-13 records of fverify item 4 were all listed already (cont L5505, L5510-L5522).
- running-stages.txt rewritten to the RB-24 row at 2026-12-17T00:09:46Z (`b45b4dd4`; log line 24).
- The lateness of all of this against (lxxxix)(6)/(7)'s "at RB-24's start" is a DEPARTURE (AL L25962; records lens
  should-fix 6).

## 2. Findings and outcomes (full rows in design-3f.md 14)

- **Model soundness** (2 should-fix, 1 nit): MS1 the for-loop pass's temporaries (fixed: 3.1, 3.2, 3.6, 3.9 L6, draft
  3f-14); MS2 `HasPlaceholderName` and a static `name` field (fixed: R-3f-7, 3.9 A1, draft 3f-17, risk 3, Q-155-116's
  away case); nit: auto-accessor fields traced (3.5, risk 6).
- **Predictions** (1 blocking, 3 should-fix, 1 nit): PR1 scalar `JSValue` locals (fixed: 3.2/3.3 Effect, 3.9 L4,
  draft 3f-15, 7.3's SC classes); PR2 a direct eval inside a function (fixed: traced, 3.2's contradiction removed, 3.9
  L3, draft 3f-16, `work/fix/evfn-superset.txt` `cccb3f4a`); PR3 3f-05 (re-classed DIAG, 3.9 L7); PR4 the terser rows
  (section 9 carries design-3e L735's premise); nit: spec-v13.md L771 cited for the B1REF order.
- **Records** (6 should-fix, 2 nits): RC1 the re-plan's four sites read (3.0, Q-155-117); RC2 development checks (7.4);
  RC3 Q-155-115's wording; RC4 Q-155-116 quotes NE1's field 4; RC5 slips recorded by lib dep, decision 16 widened and
  corrected; RC6 the start records done late, with a DEPARTURE; nits: static blocks (3.5), the two glob citations named.
- **Feasibility** (1 should-fix, 3 nits): FE1 development checks (7.4); nits: the diag runs' expected rows and reading
  rule (7.2), the allow copy's equal bytes (10; the draft's header), the re-plan's four sites (3.0).

## 3. Session points (recommendation first; alternative not taken)

1. What 3f replaces: the model's name at declarators and identifier assignments, the model's yes/no at object data
   entries and fields; methods and accessors keep the shape test; *not taken:* the model at every site (moves K7 and
   an e-class-neg row: Q-155-117 option 2).
2. Explicit names as value wrappers wherever the model answers one, with every resulting change listed (design 3.9:
   L1-L7 toward the specification, A1 away) under Q-155-116 option 1; *not taken:* the declarator and logical arms
   only (option 2).
3. No clear added or removed; *not taken:* clear wherever the model answers none (moves S01-S03, no row).
4. CreateClass.cs unchanged; the re-plan's and (lxxxix)(8)'s CreateClass site read as met through its two inputs, so
   the five declared files differ from the re-plan's four; the session rules on that reading and Q-155-117 tells the
   owner; *not taken:* CreateClass reads the model (the e-class-neg row moves, a stop).
5. Literal-key strings stay the compiler's (R-3f-3); *not taken:* the model's `KeyName`.
6. The class map keyed by the class's end offset; *not taken:* the start offset, a walk callback, folding it into
   `MapScopeDeclarations`.
7. Module.cs unchanged (R-3f-5); *not taken:* a sixth file.
8. Five files, one commit; *not taken:* map and sites split.
9. No new step-d snippet and no B-1 probe; 17 drafts for diag runs only, `predictions-3f.tsv` their expected rows
   (Q-155-118 option 1); *not taken:* no diag run.
10. The allow file filed by fix 12's route before c3f-a, fields 1-4 byte-equal; *not taken:* `A3_ALLOW` naming the
    staged path.
11. Step c's question in the on-stop form (Q-155-115); *not taken:* the up-front form.
12. No v13 change under the recommended answers; M-1 stays with the next v13 change.
13. R-3f-1..R-3f-3 placed by the owner (Q-155-117); R-3f-4..R-3f-7 recorded for R4.
14. Budgets: compile <=6, development <=3 (7.4), diag 0 (two under Q-155-118 option 1), modules 0.
15. The readers' corrections: step-d NOTE 200 (not 204), INFO 97; 5 declared files (not 6).
16. Every slip of this run recorded late by lib dep, no retake; *not taken:* retaking any read.
17. (lxxxix)(6)/(7)'s start records done by the fixer, late, with a DEPARTURE.
18. D1 under the existing 3e D1 expected file; *not taken:* a new expected file.
19. 3f-05 re-classed DIAG; *not taken:* keeping it EXPECT.

## 4. Owner questions (texts in design-3f.md 12; nothing asked)

| Id | Header | Ask | Recommended | Other options | Blocks |
|---|---|---|---|---|---|
| Q-155-115 | `3f step c` | on a timing-only step-c stop (contingent) | "Host timing, continue (Recommended)" | "Host timing, 3f and 3g"; "Measure first" | 3f's step d |
| Q-155-116 | `3f changes` | before the candidate | "List all (Recommended)" | "Probes' arms only"; "Hold 3f" | 3f's mk-tree |
| Q-155-117 | `NE1 rest` | before the candidate | "With NE1's commit 6 (Recommended)" | "Take at 3f"; "Record open for R4" | R4's wording or 3f's design |
| Q-155-118 | `3f diag` | before the candidate | "Diag runs on both (Recommended)" | "Candidate only"; "No diag run" | 3f's first gated step |

Question lengths (qlen.py): 684 (Q-155-115 on-stop), 433 (its up-front form, not recommended), 929, 810, 637.

## 5. v13 changes needed before 3f's gated steps (drafted; nothing written into v13, b1/inputs or b1probes)

- **None under the recommended answers**: no admit row (V039/V041/V042 admitted at admit L2260-L2262); no snippet; no
  B-1 probe; no B1REF change (140a's list through `B1REF_EXT_FROM=3e`); 3f in `B1REF_COMMIT_ORDER`; no docs hop;
  `deleted.txt` empty. The allow file is a cont-list filing at 3f's gated stage, not a list change.
- **Contingent**: Q-155-115 option 1 or 2 (a stepc_owner row for 3f, and 3g, in lib-v13.sh's per-commit table, a
  dated text, a new list and MANIFEST, fix-13-style self-test cases and a carry of 3f's a-c; a new stepc_owner row is
  owner-reserved); Q-155-117 option 2 (an e-path admission for `class-name-static-initializer-default-export.js`, a
  change to what step e compares, owner-reserved).
- **Unchanged and carried**: M-1's lib refusal to the next v13 change ((lxxxix)(5)).

## 6. Slips and departures

- Recorded late by lib dep: AL L25905-L25934 (ten, section 1) and L25962 (the start records' lateness).
- **This fixer's own**: (1) the call stamped 2026-12-17T00:13:27Z ended its dep retry loop with `; echo "dep=$d"`, a
  status-only print; recorded at the time by lib dep (AL L25965). (2) Read-only calls that sent `2>&1` into a real
  pipe whose output was read (a `find / ... | grep -v`, one `cmp` against a mistyped path in the allow-header call
  at 2026-12-17T00:18:59Z, which printed 'No such file'); allowed by the brief, noted. (3) One `find /` over the
  filesystem to locate the transcript folder (read only). No `/dev/null`, process substitution, `| cat`, `sed -i`,
  dot-file or `.tmp` file; no config-v13.sh read; no environment value printed; no fetch.

## 7. Files written by this stage's fixer and closer

- `b1/notes/RB-24-running-stages-dcf4e431.txt`, `b1/notes/RB-24-notes-plan-14cb3241.md`,
  `b1/notes/dated/v13-fix13-actions-2026-12-16-noat.log` (0444, listed).
- `rb24/design-3f.md`, `SESSION-RESPONSE-rb24-draft.md`, `allow-prev-3f.draft.tsv`, `snippets-3f/` (four new drafts
  and the regenerated MANIFEST), `work/design/gen_snippets3f.py`, `predictions-3f.tsv`, `node-answers-3f-r2.tsv`,
  `manifest-paths.txt`, `work/pre-fix-rb24/*`, `work/fix/*`, `MANIFEST.sha256`.
- `b1/notes/RB-24-actions.log` (lines 16 onward), this report; the close's records follow (log).
- Not written: any repository file, `b1/inputs`, `b1probes`, `v13`, `ref`, `b1/c3e-g`.
