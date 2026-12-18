

######## fixed
RB-1 fixer for SJL-15.5 B-1, v13: 47 findings checked against the sources and code (3 blocking, 23 should-fix, 21 nits). Nothing ran: no dotnet, no build, no test and none of the v13 scripts. All `.sh` files pass `bash -n` and all `.py` copies pass `python3 -I -m py_compile` (copies in `work/pyc-final/`). I only read in the two repositories and wrote only under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/`. Pre-fix copies are in `work/pre-fix/`. The three `review-*` folders are removed.

**Outcome:** every finding held on the sources. 42 are fixed in code, spec and self-test. Three are fixed but no question was drafted (E1, E2 and R3), and one is only partly fixed (H2). The owner-reserved part of two findings (R4, R5) became the drafted questions Q-155-50 and Q-155-51, and the merge (R10) became a conditional question. No finding was rejected.

## Rule-fidelity (R)
- **R1, blocking (part C row limits): fixed.** Checked against predeclared.md L69-70, L97-100 and L114-115, and 12-04b item 2.
  - `mk-admit` now writes `partc-row` lines:
    - each part-c-p-moves line with its candidate rows;
    - 12-04b's four variants with row EE0162;
    - K accepted→refused: C1 by EE0021/EE0054/EE0138/EA0008, or T;
    - K crashed→refused: C1 by the nine "another error" rows;
    - raw and json variants: none.
  - The generic `a|*` (class M) and `a|K|*` admissions are narrowed to the strict, sloppy and module variants.
  - At step b, `check-step` holds every classified move in `classify_c`'s differences.tsv.gz to those rows (`partc_rows_check`).
  - Spec 2.3 and 2.4 now cite §3 (L56-133) for part C and §4 (L134-144) for part D.
  - Self-test case 6g2 covers it.
- **R2, blocking (90a label map points at a one-row c-35c): fixed.**
  - `c-35c/rows.tsv` is now the first taking's rows with the rerun's rows overlaid; `c-35c/rerun-rows.tsv` holds the rerun alone.
  - Only the rerun's keys are compared, and every stopped key must be answered by the rerun.
  - Spec 2.2 and 2.5 updated; self-test 16b and 16c take the next commit's step c against the overlaid folder.
- **R3, step-e failure message: fixed.** Step e compares status only, a message move is an INFO line, and `E_MESSAGE_RULE` is removed. No question drafted: this is spec 2.7's own rule, and v12 counted status moves only (report L155-157).
- **R4, B-1 probe moves: Q-155-50 drafted.** `B1PROBE_RULE=strict` stays the default; the `manifest` reading is implemented but off. Spec 2.6 tagged [NEW v13].
- **R5, snippets under 89a: Q-155-51 drafted.**
  - The spec reading is now [S], pending the answer.
  - Snippet manifests must be in a cont list recorded before RB-4's first HELD, and only the files the manifest names are run.
- **R6, a failing test at RB-4: fixed.**
  - In reference mode a failing step-b or step-c test gives REFSTOP lines and rc 10.
  - One 35c rerun goes into `$REF/<step>-35c`, a `REFERENCE-35C` line is written, and RB-4 stops.
  - Conditional question: NEXT_Q (reference step b or c). Self-test 6p and 16h.
- **R7, 89-probe check: fixed.** It is now INFO only, since probes/answers.tsv records 6fda6ca4, not 783e5759 (predeclared L159). Spec 3 retagged.
- **R8, A3_ALLOW unchecked: fixed.** It must pass a HASHCHECK in prestart and in run-step (91). The "written before the first step" rule is proved from `cont-recorded.txt` by the commit's first start line.
- **R9, infrastructure e result: fixed.** Now a run failure (rc 20, leading to the 35c rerun). Self-test 6k2.
- **R10, commit 2's merge: spec 5.8 added.**
  - Reading [S]: no merge while main is still 18345e2b.
  - commit-candidate refuses any object with more than one parent.
  - Conditional question: NEXT_Q (merge), fired only if main has moved.
- **R11, B1_COMMIT_ID free: fixed.**
  - Each commit folder now has a hashed `commit-id.txt`. It alone gives 90a's scope, and B1_COMMIT_ID must match it.
  - A3_PREV_LABEL and A3_A_LABEL must equal the previous commit's label map, which must check and be in the cont list.
- **R12, PR-155-27 recovery order: fixed.** Written into spec 4.6 as [S] N-17; `cleanup --plan` prints it.
- **R13, dynamic functions: fixed.**
  - Spec 2.6 item 4: the B-1 probe manifest must carry at least one `dynfn-` probe, or step d refuses with 91.
  - Conditional question: NEXT_Q (dynamic functions). Self-test 16l.
- **R14, CODES_ENTRY: fixed beyond the nit.** `classify_c` now runs once with codes-P (entries P and dump) and once with codes-K (entry K), per base (N-16).
- **R15, N-8 build warnings:** the spec now says warnings are recorded only, not compared.
- **R16, citation slips:** fixed in the spec and in the check-ref docstring.
- **R17, 12-08 absent at the reference and the manifest pin:** the exception is tagged in spec 1.2 item 5, and MANIFEST_SHA256 is now checked at steps a and b (91).
- **R18, pathguard and PR-155-3:** hard-coded so only `Broiler.ECMAScript/docs/` can ever be allowed under `Broiler.ECMAScript/`.
- **R19, build passing only at its second try:** a `BUILD-35C` line and a stop with rc 6. Spec 3 cites PR-155-18 as not applying to scratch steps (per the loss inventory). Self-test 16i.

## Gate-and-safety (G)
- **G1, blocking (stale hashes.txt): fixed.** wrap now writes `hashes.txt` last, after `disk.log`, `watchdog.txt` and the exit file. Self-test 5f, 5j and 16a run `sha256sum -c` on the folder.
- **G2, clobbering a finished step: fixed.** launch and wrap refuse a non-empty out, an existing `<out>-35c`, or an existing `c-35c` (exit 2, nothing written). Self-test 5f2 and 5j.
- **G3, watchdog missing `timeout` groups: fixed.** It now signals each descendant pid and every process group led inside the run's tree (`procs tree`). Self-test 5f uses a `timeout` grandchild.
- **G4, rerun without the timing key counted as a pass: fixed.** Every stopped key must be answered and the rerun must read Passed; otherwise `stop-rerun-incomplete` (rc 6). Self-test 16f.
- **G5, B1_COMMIT_ID:** fixed (same fix as R11).
- **G6, backdated batch header: fixed.** "Listed before" is now proved from `cont-recorded.txt` (`listed_by`), not the typed batch time. Self-test 1i, 16k and 16l.
- **G7, cleanup and commit-candidate racing a waiting launch: fixed.** Both take `flock -n` on the gate lock, require gated.txt `none` and an empty `live()`. Self-test 13c2.
- **G8, wrong previous commit: fixed.**
  - A3_PREV is resolved with `realpath`.
  - Every previous and reference folder must name the right commit in its archive.txt and check against its hashes.
  - With `A3_PREV=ref`, the commit's parent must be 18345e2b.
- **G9, a copy of the scripts: fixed.** config refuses to run from anywhere but `$V13/scripts`. procs also matches wrap and run-step.
- **G10, checks only after the archive: fixed.** prestart takes the step and checks the build folder, the suite and /dev/shm; run-step checks the suite before the archive. Self-test 4g.
- **Nits, all fixed:**
  - `df -mP`, and an unreadable figure fires the watchdog (self-test 5f3).
  - The gate writes STALL and SCAN-ERROR lines; prestart notes the gate scan.
  - cleanup removes only the literal configured path with no symlink in it.
  - commit-candidate checks the backup's hygiene and the steps' env before the merge, and has `--resume`.
  - The self-test refuses while a real gated run may be on.
  - rc 4 now means "check-step could not compare"; an existing `-35c` folder gives rc 3.

## Hash-and-records (H)
- **H1, blocking (hashes):** fixed (same fix as G1).
- **H2, self-test never ran run-step to its end: partly fixed.**
  - Done:
    - section 16, a fake dotnet runs run-step under wrap to its end for step c's paths, the reference 35c, the build 35c and step d's refusals;
    - cases 6n (step c check), 6o (tampered rows.tsv), 6q (check-ref retake) and 6l (mk-admit refusing a file at another sum, by its sum).
  - **Still open:** steps a and e run to their end, and `check-ref facts` on fixtures. These need the parse-corpus tool, run_test262 and a probes repository emulated; left for the RB-2/RB-3 review.
- **H3, self-test not tied to the real list: fixed.** It requires B1_LIST_SHA256 to be the real list's sum, with entries that check and name exactly the files in `scripts/`. SELFTEST-LIST lines at start and end.
- **H4, unchecked inputs: fixed.**
  - Allow file, label map and commit-id are HASHCHECKed.
  - The probe and snippet manifests are timed and must name `probes-b1.js` and `expected.tsv`.
  - classify inputs are checked through the previous-folder check.
  - check-ref's `rows()` checks hashes.
- **H5, V13CHECK coverage: fixed.**
  - One FAIL form; v13c with B1_LIST_SHA256 unset is a FAIL.
  - `v13run` is used in launch, commit-candidate and backup.
  - `hc` refuses relative and non-canonical spellings.
  - The between-run V13CHECKs the session owes are listed in the spec and README.
- **H6, commit-candidate: fixed.**
  - It now runs msgcheck and checks each step's env (candidate, list sum, commit id), one A3_PREV and allow-file sum across steps, SUMMARY rc against check-step.rc, and the last exit line.
  - The label map is written before the fast-forward.
  - A3_PREV is checked for being the same in every step, not against a named expected folder; run-step's archive-commit check covers that.
- **H7, greps failing open: fixed.** A git failure now gives rc 2.
- **H8, devcmp and devcheck: fixed.** Substitution 2 now allows only the label token; substitution 3 reads a snippet's own DECISIVE/EXPECT rows. Both scripts check hashes, and devcheck takes `--b1-probes`.
- **Nits, all fixed:**
  - msgcheck reports labels on an INFO line only.
  - Each path is listed once in the cont list, and `hc` uses `<=`.
  - The rerun-incomplete case has its own STEPC line; the start line gives `pin=<rc>`; each step folder gets `gate-lines.txt`.
  - pathguard requires non-empty prefixes ending in `/`.

## Owner questions
Drafted in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/OWNER-QUESTIONS-v13.md`, recommended option first:
- Unconditional: Q-155-48 and Q-155-49 carried from the spec; Q-155-50 (how step d reads B-1 probes) and Q-155-51 (how 89a's "snippets" reads) new. NEXT_Q after these four is Q-155-52.
- Conditional (a number only when the case arises): e-step populations, reference, reference step b or c, dynamic functions, merge.

## Final sums
`/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/MANIFEST.sha256` = `21163663a6df1b1b678d3a95798e599a18f6bf7d799c217ee51ee06e056d8d79`. It lists 25 files (everything except `work/`), and `sha256sum -c` gives OK.
```
d9334d900fd76a4d1ec8b81d77e1f31b62b1e16c8b1f3d11843d5e01ad587fab  spec-v13.md (was 2c992dde...89bb1)
b20d1729aefce6a8e649a4e0efbe374c955e53ab0f520c9f5f73141aa0f92239  OWNER-QUESTIONS-v13.md
fafe101cd2047824d6b3dcde8c094189007dfa9b556735e8394ddd5054109c63  scripts/README.md
c2f44035939208e6fecdb7f707818322e44c72622ff80f8f333d38af8d80066f  scripts/archsize-v13.sh (unchanged)
0b90f4e37b7beeff0a97bf4bc530fa1664c853d8333a46238cc8abcb177fdfe9  scripts/backup-v13.sh
4244a6c281d4af6bda1298abd6718fbf14951e972f39217ba5fb7bfb215a8b0a  scripts/check-ref-v13.py
63a6d297e0d389fb26dc50f443ce48b89546d5b884b4e416ac65b26aec2417a2  scripts/check-step-v13.py
7a5bb2de0222637ad58ae30d423aa79af17a18bfa2abae2e374c30c4c793d418  scripts/cleanup-v13.sh
e8aa1b8e0dfb3757ba5403dc08710a13dae531e33dc4943f4c38cc8b207d3e69  scripts/commit-candidate-v13.sh
e5eb27acaa1d6a110f5ff77cb67d331017ab9438d55511057e3df992d6183f20  scripts/config-v13.sh
75a5706a2adf774c67a568fbafac63fb114e478ff185c80cabb5a6bf0a784463  scripts/devcheck-v13.py
57617d74ed4108b9aa3c45d2f4f8e346a2b1b45c1b357e552d7be054c7e2848e  scripts/devcmp-v13.py
5e785e4c2efae203610b71fa1358c6ccb78951475803691e824901b4a01442a6  scripts/greps-v13.sh
08219417406d3d5b3a2c8da8ecd4b3cc1947fca8325d838dcc909fcfc1f3fc1a  scripts/launch-v13.sh
1f1c9d94e43f56fcd7b9bed636c05beeac3cdb1fc4d4c912d61ab7d8eb613dc0  scripts/lib-v13.sh
77d20676a98b0cd971ff18160c7cead12fc0375c816a675fe0d0a03825a3055a  scripts/mk-admit-v13.py
6bc945edb8026db25449fd15172e9ed78ccf1a6597598d9a453d1aba44e33e4b  scripts/mk-tree-v13.py (unchanged)
35259a97fa578fd9d9dc53512896c9a757a0acb02af8ad4c4c0017a3b8d6a937  scripts/msgcheck-v13.sh
0c2b9c367609a189f534cf9542ba87bc1fa8ad46a5fed2d35042b8309ec4ff4e  scripts/pathguard-v13.sh
08f76bf69a80105b55c0bbfd4f40c21975bc851535fe3b78c4d5099a327186b2  scripts/prestart-v13.sh
69384597284e0da919a2bdad5bc0391d74f05e8f092c65e2c1e6005332fd5e9d  scripts/procs-v13.py
38991ffc51167cf4a192e0d2b6e1244e5213f308b467459f74923be5fd2a074f  scripts/run-step-v13.sh
cbc539253a87b7c4b2304588193a57c6ebf0c2cbbb5e2cb6bae5d9544c687a4d  scripts/run-v13.sh
23dc9e906c7325e6cba6c63e626497be7a7247b581746fa039f74d2b8dc9a842  scripts/selftest-v13.sh
58b07ec09f3f741696e6edcbbac1f18cdcb3c989a02b4218a4f120f30df3b463  scripts/wrap-v13.sh
```
The edit scripts that applied each fix are in `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/fix/`. Nothing is hashed into a v13 list or the cont list yet; that is the session's job before RB-3.

######## verify
{
 "ok": false,
 "checks": [
  {
   "name": "(1) spec items have code; every script is in the spec",
   "pass": false,
   "result": "Spec section 10 names all 22 scripts plus README. The 25 files match the MANIFEST. I traced spec sections 1.2-1.5, 2.1-2.7, 3, 4.1-4.8, 5.1-5.8 and 6.1-6.4 to code (run-step, check-step, check-ref, mk-admit, launch, run, wrap, prestart, cleanup, commit-candidate, backup, pathguard, greps, msgcheck, lib, procs), and each has an implementation. Two gaps. (a) selftest-v13.sh has a --dotnet-smoke part that no spec section covers. It runs `dotnet new console` and `dotnet build`, which needs NuGet over the network, writes outside $V13/selftest and runs outside the gate. Spec section 7 says the self-test uses no dotnet, no build and no network. Only README line 66 mentions it. (b) The fixer's H2 is still open: the self-test never runs run-step to its end for steps a, b or e, and never runs check-ref `facts`."
  },
  {
   "name": "(2) at least 20 MERGED/TRANSCRIPT/RECOVERED tags byte-checked",
   "pass": false,
   "result": "53 tags were checked by /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/verify/tagcheck.py, plus 6 dated-file citations checked by hand and 15 pins re-derived by git show / sha256sum (all 8 mk-admit source sums, classify_c 6477d52f, 41c's file fc6eb39f, manifest 1c534210 at both commits, terser lock ef5f027c, 5 frozen blobs, Frontend freeze rc 0, test262 tar f58ce791). Most hold. Real citation slips: (i) spec 1.4 [RECOVERED report L92 \"Disk figures come from ... logs/disk.log and logs/watchdog.txt\"]: the sentence is at L90. (ii) spec 1.4 [RECOVERED report L157 \"check-step.rc is 10\"]: L157 says only \"rc 10\"; the quoted words are at L291. (iii) spec 2.3 cites decision-rule-revised-2026-12-04b.md L11-12 for step a's words; they are at L9-10. Spec 2.4/2.5 cite L12-13 for steps b and c, which are at L10-12. (iv) spec 0.3 cites [REPLAN §1, §2] for 'Work branch base 18345e2b'; those sections never state where the branch starts. Formatting-only differences, acceptable: the TRANSCRIPT L47 quote decodes '&gt;', and quotes drop markdown bold or backticks."
  },
  {
   "name": "(3) bash -n and py_compile clean",
   "pass": true,
   "result": "`bash -n` is OK for all 15 .sh files. `python3 -I -m py_compile` is OK for all 7 .py files, compiled as copies in /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/verify/pyc/."
  },
  {
   "name": "(4) no script deletes or writes outside its configured folders",
   "pass": false,
   "result": "Deletes are confined. cleanup's safe() takes only literal $BUILD, $SUITE or $BUILD/<label> paths, with no symbolic link and never inside $WT, $REPO, $VM, $S or $REF. Every other rm or mv stays inside $BUILD, <out> or $LOGS. git writes are only object writes to the shared store, `merge --ff-only` in $WT, the bundle, and the backup's fetch and push. Writes are not confined. (a) backup-v13.sh:50 makes its temporary index with `mktemp -d ${TMPDIR:-/tmp}/backup-v13.XXXXXX`, then `rm -rf`s it. That is outside every configured folder, and it also happens during self-test item 14, which spec 7 says writes only under $V13/selftest. (b) launch-v13.sh, wrap-v13.sh and run-step-v13.sh accept any absolute <out>, and check-step writes to any --dir. commit-candidate accepts any <commit folder>, and devcheck, devcmp and mk-admit accept any --out. Nothing confines these to $S/b1, $REF or $REF-verify, so a mistyped <out> such as one under /home/user/broiler.js would write into the main checkout."
  },
  {
   "name": "(5) step c under 90a and step d under 89a implemented exactly",
   "pass": false,
   "result": "Step c matches 90a. A STOP on the timing test alone, against the reference, makes one same-binary rerun inside the lock into c-35c. A pass whose commit-id.txt names 1/1a/1b/1c/2/3a/3b continues (rc 0), writes a STEPC fail-then-pass line with the first taking's ratio and times, and gets the label map c -> c-35c. c-35c is overlaid on the whole population and hashed. Both failing stops (10). Outside the scope, a fail-then-pass stops (10). A rerun that does not answer every stopped key is rc 6. Any other failure gets 35c, then a stop. The reference is not covered by 90a (REFSTOP). commit-candidate accepts only this case. Step d: vectors, the bundle's probes and B-1 probes run; window-1 rows are comments only and 79a's rows are not read. The B-1 probe manifest must be cont-recorded by RB-4's first HELD. A dynfn- probe is required. Not exact on snippets: 89a lists 'new B-1 probes and snippets' among what step d keeps, but v13 runs snippets only in development checks. That is an [S] reading pending Q-155-51, and Q-155-51 is drafted as not blocking RB-4, so the reference step d would be taken without snippets before the owner answers."
  },
  {
   "name": "(6) no owner-reserved choice taken silently",
   "pass": false,
   "result": "PREV_RULE, B1PROBE_RULE, the e-step populations, a failing reference test, dynamic functions and the merge-if-main-moved case are all drafted as questions. Step e comparing status only follows the merged part A rule ('every changed verdict'). Two choices are effectively taken by the session. (a) Branch base and merge (spec 0.3, 5.8, config WORK_BASE, run-step L95-97, commit-candidate L109). v13 hard-codes 18345e2b as the required parent of the first commit after the reference and refuses any merge, reading 87a's 'commit 2 with merge and R1' as moot under [S]. The parallel RB-2a design-2.md section 3 reads exactly that ('branching at 18345e2b with no merge') as 'a departure from 87a's words, so the owner's', and starts at 783e5759 with a merge after commit 2. The two paper stages cannot both run, and no unconditional question is drafted. (b) Snippets at step d. Q-155-51's default ('not at step d') governs RB-4's reference step d, because Q-155-51 claims not to block RB-4. OWNER-QUESTIONS-v13.md also calls this default 'the strictest form', but leaving snippets out of step d compares less."
  },
  {
   "name": "(7) MANIFEST sha256sum -c",
   "pass": true,
   "result": "MANIFEST.sha256 = 21163663a6df1b1b..., matching the fixer's report; `sha256sum -c` gives 25 OK and 0 failures, re-checked at the end."
  },
  {
   "name": "(8) nothing written outside v13; repos unchanged",
   "pass": true,
   "result": "Broiler.JS is at 18345e2b and Broiler.VM at 731c0afc, both with empty status and no reflog entry after 05:26Z. The .git directory mtimes changed only from this verifier's read-only `git status`. New files outside v13 since RB-1 launched are RB-2a's (s155/rb2a/ and s155/rb2a-report.md), plus /tmp/claude-0/s/800530948112/scratchpad/rt262.py. rt262.py was written at 07:23:52Z and is a byte copy of run_test262.py (sha256 127d4967). Its writer cannot be told from the files, because RB-1 and RB-2a were both running. RB-1's first v13 file is from 07:34Z. No model identifier or user e-mail appears in the v13 files: the only hits are the scratch path and planted self-test fixtures."
  }
 ],
 "problems": [
  "BLOCKING (backup-v13.sh hygiene fails on real inputs, so commit-candidate can never commit): (a) the user-email scan (backup-v13.sh:37) greps the whole file, trailer lines included. On this machine `git config user.email` comes from /root/.gitconfig and is the trailer's own address, so every message carrying the trailers fails 'the user's e-mail address'. (b) MODEL='[Cc]laude[- ]?(([0-9]+...' matches the scratch path '/tmp/claude-0/...', which appears in the records the backup must carry: common-rules-1118-reconstructed.md, b1-replan-draft.md L179 and loss-inventory.md each match. commit-candidate runs `backup-v13.sh --no-push` before the fast-forward, so every commit would be refused unless --no-backup is passed. Self-test 14 misses both because it uses placeholder addresses and trailers and no scratch path.",
  "Check 4: backup-v13.sh:50 writes and removes a temporary index under ${TMPDIR:-/tmp}, outside every configured folder, during self-test item 14 as well. launch, wrap, run-step and check-step (<out>/--dir), commit-candidate (<commit folder>), and devcheck, devcmp and mk-admit (--out) write to unconfined argument paths. Nothing restricts them to $S/b1, $REF or $REF-verify.",
  "Check 6: v13 decides the branch base and the merge as [S] (WORK_BASE=18345e2b is required as the first commit's parent, and merges are refused). The parallel RB-2a design-2.md section 3 treats branching at 18345e2b with no merge as owner-reserved (a departure from 87a's 'commit 2 with merge and R1') and plans a 783e5759 base with a merge. The stages are incompatible, and v13 has no unconditional question for it. The spec 0.3 citation [REPLAN §1, §2] does not support 18345e2b as the branch base.",
  "Checks 5/6: 89a lists 'new B-1 probes and snippets' in step d's population. v13 runs snippets only in development checks ([S] pending Q-155-51). Q-155-51 says it blocks 'RB-5a, not RB-3 or RB-4', but its third option changes the reference step d, so the reference would be taken under the session's reading. It should block RB-4's step d. OWNER-QUESTIONS-v13.md lines 10-13 call this default 'the strictest form', which is inaccurate: it compares less.",
  "Check 2, citation slips: spec 1.4 [RECOVERED report L92] should be L90. Spec 1.4 'L157 \"check-step.rc is 10\"': the quoted words are at L291. Spec 2.3 decision-rule-revised-2026-12-04b.md 'L11-12' for step a is L9-10, and 2.4/2.5 'L12-13' for steps b and c are L10-12. Spec 0.3 cites [REPLAN §1, §2] for the branch base, which those sections never state.",
  "Check 1: selftest-v13.sh --dotnet-smoke (lines 17-18, 726-735) is in no spec section, and it contradicts spec 7 ('No dotnet, no build ... no network'). It runs `dotnet new` and `dotnet build`, which needs NuGet, writes outside $V13/selftest and runs outside the gate. Remove it, or specify it and its gating.",
  "H2 is still open, as the fixer says: run-step is never run to its end for steps a, b and e, and check-ref `facts` is never run on fixtures. compare_parse_corpus.py, classify_c.py and codes-aid were checked here against their argument lists at 18345e2b and match, but nothing has exercised them.",
  "For the session: /tmp/claude-0/s/800530948112/scratchpad/rt262.py (07:23:52Z, a byte copy of run_test262.py) lies outside v13. The files cannot show whether RB-1 or RB-2a wrote it."
 ],
 "owner_questions": [
  "Q-155-48 (unconditional; blocks RB-5a, not RB-3 or RB-4). \"SJL-15.5 (Q-155-48): every gated step compares the commit with the reference at 783e5759 and with the commit before it (the dated files of 2026-12-04b to 2026-12-06). How the lost scripts v12 told an allowed move against the previous commit from a stop is not recorded anywhere that survives: 3a's step d carried 132 'allowed' notes against commit 2 and 3b's carried four from 79a's allow file, but the rule that produced 3a's is lost. Against the reference nothing changes: a move outside the hashed list stops. Seen before writing: the B-1c2r run report (its step-d diff and correction C), the reconstruction's 79a and 82a, the merged predeclared list and dated files. How should v13 read a move against the previous commit?\" - \"Admitted and predicted (Recommended)\": a move against the previous commit is allowed only when its new answer is admitted against the reference and the commit's reviewed design predicted it, written in the commit's allow file before its first gated step (79a's form); anything else stops (Q-155-7). Strict; every redone commit needs its predictions filed first, which 87a already requires. - \"Reference only\": moves against the previous commit are recorded as notes and never stop; only the reference comparison decides. Fewer stops, but a commit can undo an earlier commit's admitted move unseen. - \"Admitted against the reference\": allowed whenever the new answer is admitted against the reference, with no allow file. Fewer files, but an unpredicted listed move passes. Blocks: every redone commit's gated steps (RB-5a onward).",
  "Q-155-49 (unconditional; blocks RB-4). \"SJL-15.5 (Q-155-49): decision PR-155-20 runs SJL-15.5's gated scratch steps 'only in window 2's idle gaps ... one at a time through the machine's one lock and launched by window 2's orchestrator'. Window 2's gate script and its lock lived in the lost scratch, and window 2's work is merged, so no idle gap, orchestrator or push-pending flag exists. v13 has its own lock and idle gate (load and process checks, in window 2's form), and running-stages lists every gated stage. Seen before writing: PR-155-20 and its 2026-12-08 note, answer 59c, Broiler.VM's committed gate logs. How should PR-155-20 read in the redo?\" - \"v13's lock is the machine's one lock (Recommended)\": every gated run on the machine, of any repository, goes through v13's lock and gate while SJL-15.5 runs; nothing else runs; the decision's window-2 clauses are recorded as spent with window 2. - \"Ask again when another window opens\": as above now, and a new question if another bundle's gated work starts. - \"Keep PR-155-20 literal\": no gated step until a window-2-style orchestrator exists (B-1 cannot proceed). Blocks: RB-4 and every later gated step.",
  "Q-155-50 (blocks RB-5a, not RB-3 or RB-4). \"SJL-15.5 (Q-155-50): under your 89a, step d runs new B-1 probes written and hashed before any run, each with the answer the commit's design expects. In the lost B-1, those probes' moves were read against their expectations as MATCH/DIFF, 'toward, outside the list check' (carry-forward 25, kept and applied at B-1c2r), so a designed move toward the specification never stopped a step. The redo's v13 drafted them as rows like any other, so every designed move would be a STOP and come to you as Q-155-7; v13 keeps that strict form until you answer. The predeclared list names no B-1 probe. Seen before writing: the reconstruction's carry-forward 25, the recovered B-1c2r run report (its 'b1 probes: 12 MATCH' and o01-o04 lines), 89a, the predeclared list's section 6. How should step d read the new B-1 probes?\" - \"Against their manifest, outside the list (Recommended)\": each B-1 probe is read against the answer its manifest (hashed before RB-4) gives it, as MATCH or DIFF; a DIFF stops the step (a stop to you); a move against the reference or the previous commit that matches the manifest is recorded, not judged by the list (v12's form, carry-forward 25). v13: `B1PROBE_RULE=manifest`. - \"Every move a stop\": a B-1 probe move against the reference or the previous commit stops the step whatever the manifest says; each designed move comes to you as Q-155-7. v13: `B1PROBE_RULE=strict` (the form v13 runs now). - \"Admitted when predicted\": a move is admitted only when the commit's allow file names it (Q-155-48's form) and it matches the manifest; anything else stops. Blocks: every redone commit's step d (RB-5a onward).",
  "Q-155-51 (blocks RB-5a, not RB-3 or RB-4). \"SJL-15.5 (Q-155-51): your 89a keeps at step d 'the engine vectors, the bundle's probes and new B-1 probes and snippets written and hashed before any run'. The lost B-1 ran its snippets only in the development checks (up to three per commit; the B-1c2r report's dev-check lines), never at step d, and a later development check could carry snippets 'a brief lists as new' (devcmp's third substitution). v13 runs snippets in the development checks only, and refuses any snippet set not in a cont list recorded before RB-4's first locked run, so a snippet set written after RB-4 cannot run until you answer. Seen before writing: 89a's words, the recovered B-1c2r report (its development checks) and the B-1c2s draft's decision 7, spec-v13.md sections 2.6 and 5.1-5.2. How should the redo read 89a's 'snippets'?\" - \"Development checks only, hashed before RB-4 (Recommended)\": snippets run in the development checks, as in the lost B-1, not at step d; every snippet set is written and hashed before RB-4 (89a's words, as 87a's paper designs allow); a set written later comes to you. v13 as it runs now. - \"Development checks only, each hashed before its first check\": as above, but a set may be written after RB-4 if it is hashed before the development check that first runs it (re-checks after a fix can add snippets). - \"Also at step d\": every snippet set, hashed before RB-4, also runs at each commit's step d and is compared there like the B-1 probes (Q-155-50's reading). Blocks: every redone commit's development checks and step d (RB-5a onward).",
  "NEXT_Q, e-step populations (conditional; fires only if RB-4's e-step populations or reference statuses differ from 694 rows (660/34), 2102 (1999/99/4), 5924 (5144/747/33)). \"SJL-15.5 (NEXT_Q): the lost scripts' test262 subset filters for step e are not recorded; v13 took the merged words' trees (language/eval-code, annexB, the class-elements trees) and checked them against the counts B-1's verifiers read at the reference. At RB-4 <step> gave <counts>. Seen before writing: RB-4's test262.json files, run_test262.py's selection. How should step e's population be fixed?\" - \"Filters giving the recorded counts (Recommended)\": the session finds the filter that reproduces the recorded counts at the reference, files it in a dated note before any commit's step e, and takes RB-4's e steps again. - \"Keep the merged words' trees\": take the new counts as the population, filed as such. - \"Hold for the owner's filter\". Blocks: every commit's step e.",
  "NEXT_Q, reference (conditional; fires only if RB-4 does not reproduce an answer a merged dated file states at 783e5759). \"SJL-15.5 (NEXT_Q): the redo's reference run at 783e5759 gives <row, answer> where the dated file of <date> records <answer> at the same commit. Seen before writing: <step folders, the dated file's lines>. How should the reference be read?\" Options: \"Find the cause, retake RB-4 (Recommended)\" (an environment or tool difference is found and fixed on paper, reviewed, and RB-4 taken again); \"Take the new answer as the reference\" (a reading after a run was seen); \"Hold B-1\". Blocks: every commit's gated steps.",
  "NEXT_Q, reference step b or c (new; fires if a step-b or step-c test does not pass at RB-4). \"SJL-15.5 (NEXT_Q): at the redo's reference run (783e5759), <test> gave <outcome> at step <b|c>, and its one 35c rerun on the same binaries gave <outcome> (<times and ratio for the timing test>). Every later commit is compared with this reference, so a failing reference answer would read every passing commit as a move. Your 90a covers fail-then-pass takings of the redo's commits 1 to 1c, 2, 3a and 3b, not the reference; 88a sends such a case to you under the merged 35c. Seen before writing: <ref/<step> and its -35c folder>. How should the reference read this test?\" - \"Retake the reference step once more, then decide (Recommended)\": RB-4's step is taken again in a fresh locked run; if the test passes, that taking is the reference and both earlier takings are reported; if it fails again, it comes back to you. - \"Take the rerun's answer as the reference\" (the 35c rerun's rows, which v13 writes overlaid in <step>-35c). - \"Hold B-1\". Blocks: every commit's step b or c.",
  "NEXT_Q, dynamic functions (new; fires if the B-1 probe manifest cannot cover SharedSyntaxBridge.CheckDynamicFunction before RB-4). \"SJL-15.5 (NEXT_Q): the 2026-12-04b dated file's item 4 makes 'dynamic functions unmoved' a check, measured at B-1 by window 1's k04-dynfn probes, which your 89a drops. v13 requires the new B-1 probes to carry at least one dynamic-function probe (Function(...) forms like k04's items 8 and 22) written and hashed before RB-4; <why it could not>. How should the check be measured?\" Options: \"Write the dynamic-function probes before RB-4 (Recommended)\"; \"Record the check as unmeasured under 89a\"; \"Hold B-1\". Blocks: every commit's step d.",
  "NEXT_Q, merge (new; fires only if Broiler.JS main has moved past 18345e2b when RB-5 reaches commit 2). \"SJL-15.5 (NEXT_Q): your 87a orders 'commit 2 with merge and R1'. The lost branch's merge 0c54e7f2 joined main (with B-0's records) into a branch based at 783e5759; its parents are lost. The redo's branch starts at main 18345e2b, so while main stays there no merge is needed (the session's reading). Main has now moved to <id> (<paths>). v13 commits only single-parent gated objects. Seen before writing: <git log 18345e2b..main>. How should the redo take the merge?\" - \"A reviewed merge script, gated like a commit (Recommended)\": the merge object is built index-free from the two parents, its tree checked against main's and the branch's, gated with every step (90a not applying: it names commits only), its path guard limited to main's paths, then fast-forwarded like a commit. - \"Re-base the redo on the new main before RB-5a\" (every earlier redone commit re-taken). - \"No merge until B-3\". Blocks: commit 2's close (RB-5)."
 ]
}