# SJL-15.5 B-1: inventory of what the container loss destroyed, and what can be recovered

Written 2026-12-11T05:40:00Z by the session's records rebuild under answer 85a (paper only). This is an inventory, not a
record of the owner's or a reading: where it says what the loss "means" for a rule, that is this rebuild's
[inference] for the owner and the session to read, and it decides nothing.

**Tags** as in `out/common-rules-1118-reconstructed.md`: `[VERBATIM transcript L<n>]` (transcript-extract.txt, sha256
`5a3b4c3a1708ac60f6f928a6948f46099cfa8d51c76dfac25d018f5993dbe32d`), `[VERBATIM seed]`, `[MERGED <repo>@<commit>:<path>]`,
`[SUMMARY session]` (the seed's paraphrase), `[LOST]`. `[checked 2026-12-11]` marks a fact this rebuild established
itself with read-only git or `python3 -I` (nothing built, run, fetched or edited). Old-root paths are written
`SCRATCH/...` (SCRATCH = the lost scratchpad) and `S155` = `SCRATCH/sjl-rest/s155`.

## 1. The loss

- **When.** The seed says the container changed "between 2026-12-10T19:5xZ and 2026-12-11T05:26Z" ([SUMMARY session],
  seed line 7). The transcript shows the old container still working later: the B-1c2s verifier ran `git status` at
  20:31:11Z ([VERBATIM transcript L1729] is its record of it), the draft's size was printed at 2026-12-10T20:40:13Z
  (L1740) and Q-155-43 was asked at 20:40:19Z (L2029). So the change came after 2026-12-10T20:40:19Z and before
  2026-12-11T05:26:08Z (the worker restart noted at L2050). Rebuild note: the seed's "19:5xZ" is read as a slip; the
  transcript governs.
- **Where.** Everything under the old scratch root and the old `/home/user` additions: SCRATCH (records, plan log,
  every S155 file), the worktree `/home/user/js-sjl155` with the local-only branch `sjl-15-5`, and
  `/home/user/sjl155-backup/sjl-15-5.bundle` ([SUMMARY session], seed lines 8-17). In the new container
  `/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/` holds no old state (only empty `started/` and the harness `tasks/` output files), and
  `/home/user` holds only the four main checkouts [checked 2026-12-11].
- **Why it was total.** The rule "sjl-15-5: no push until B-3" ([VERBATIM transcript L164]) and decision PR-155-16 ("One
  local branch for SJL-15.5's code, unpushed until its review, with a bundle after each commit", [MERGED
  broiler.js@18345e2b:docs/roadmap/SharedLibraries.md L5034-5070]) kept the branch, its bundle and every record in this
  one container. Answer 86a now changes that (reconstruction section 13).

## 2. Inventory by artifact class

Columns: **from the transcript** = text that survives byte-exact; **from the repos** = merged text at Broiler.JS 18345e2b
or Broiler.VM 731c0afc; **by re-running** = what a new run could produce (a new artifact, never the lost one);
**not recoverable** = gone for good.

### 2.1 Git objects

| Artifact | Identifiers that survive | From the transcript | From the repos | By re-running | Not recoverable |
|---|---|---|---|---|---|
| Branch `sjl-15-5`: commit 2, merge, R1, 3a, R2 | 3a4ab10f, 0c54e7f2, 4aeeedae (seed; L2122), efc1ecee4e0bfb3d48abdaf84cc904cc2d382c0e (L43), b5869e9bade3bf06c8afba5da6a25b8626c2492e (tree f4f7e4f3, parent efc1ecee; L43) | ids, R2's tree prefix and parent; "R2's five docs paths" (count only); R2's README gave the rest of RS2, RS1 and RS3 to 3b and named F5 and X4 (run report section 1, item 5, L43) | nothing: no ref tip on either remote names any of these ids, and none is in either local object store (out/extract-repos.md section 1) | new commits with new ids (commit times differ); a tree id can match only if the content is byte-identical | the commits, their trees and messages, the merge's parents |
| A-3's commits 1, 1a, 1b, 1c (9b31b903, a7c25740, 503df57a, 38c38f8fee33a84e76ee78c9001bf3e930a7c916) | named in the merged dated files of 2026-12-04b to 2026-12-06 [MERGED broiler.js@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md L3-8]; at B-0 the branch head was commit 1c: "at SJL-15.5's local branch `sjl-15-5`, whose head is `38c38f8fee33a84e76ee78c9001bf3e930a7c916` ("commit 1c"), nothing pushed", and commit 2's candidates were "dangling objects over commits 1a and 1c" [MERGED broiler.js@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md L3-10] | nothing (the transcript never names them) | their dated files and admissions (44a-53b), and the step answers those files record | as above | **the commits themselves**: commit 2 was made on `sjl-15-5` after B-0, when its head was commit 1c, so commits 1 to 1c were under commit 2 and are lost with it [inference from the 12-08 lines; only a reset of `sjl-15-5` after B-0 would change this, and no surviving text says one happened]; none of the four objects is in the local store [checked 2026-12-11] |
| Dangling candidates and dev objects | 3b de1fa3a9fa36b23d21baf69ac1cff65e90c0468b (B-1c2), 940a72dade0da153820de0b165e05c39da44c7d4 (c3b2, tree 7bd8e7edc1590edba4a588c106fb2359e4ea17f6), e46d5f53a4b99e4fa256ff26d5ed091121fdd50f (c3b2-dev1), 0f22f5c0 (c3a2 dev), e44f57f7, 358fec68 and 27d7db41c4a4d4a03ec7379e6a3b4631d7af6069 (commit 2 candidates, "dangling objects over commits 1a and 1c", [MERGED broiler.js@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md L3-10]; none in the local store [checked 2026-12-11]) | ids, trees, parents | nothing | - | the objects; the B-1c2s "probe of e46d5f53" (draft decision 13) can no longer be taken |
| Bundle | sha256 251389f96c70751a89cd98f9a0c513cad82eaccd0d5d29111b0a6db1d4b1de35, one head b5869e9b (L43) | its sum | - | a new bundle of a new branch | the file |

### 2.2 Product code (Broiler.JS/Broiler.JavaScript.Compiler/, "CMP")

| Artifact | From the transcript | From the repos | Not recoverable |
|---|---|---|---|
| Commit 2's code | its step-c history only (27d7db41: 8.9x, 9.5x, then a pass at c-3 after 72a; L1615) | the rows the correspondence table gives each commit (`docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv`, field 5, per reading (s) of 12-06 L53) | every line of code |
| 3a's code (efc1ecee; c3a4) | the route of 74a (typed walk from ParseResult.Tree in CMP, offset map throwing on collision, dev8's eval-shadow lowering, a new lowering for the block-function `arguments` binding; L816), 77a's patch 03 (2faa974b) in words (L821), y04's program text (L1024 (y04 text; L1023 for "16 CMP files at c3a")), 16 CMP files at c3a (L1024 (y04 text; L1023 for "16 CMP files at c3a")) | none | **the 3a code itself** (no hunk is quoted anywhere), patches 01-03, design-3a-74a.md (915e2baa), fix-plan.md (464e071a), r5-rev2-table.md |
| 3b's code (c3b2: 15 CMP files, 931 added lines; L719, the B-1c2r verifier) | M1-M8 rulings by name (L800, L9-L16); the c3b2 lowering path as the traces describe it (TryGetStaticIdentifierVariable, TryGetStorageByKind, TryResolveEvalShadow, the undefined fold; b1c2s report lines 27-121); **the B-1c2s fix as the judge sketched it, code included** (b1c2s report lines 81-121, L1303-L1343) | the engine at 18345e2b (the B-1c2s traces read JSContext/DirectEvalScope "at b5869e9b"; R2 changed five docs paths only (L43), 77a kept 3a inside CMP, and whether commit 2 changed an engine path is not stated [LOST]) | the 15 files, patch a97d5113, the full fix fff8cf66 (38 in, 10 out), APPLY scripts |

### 2.3 Records

| Artifact | Recovered | Not recoverable |
|---|---|---|
| `common-rules-1118.md` (480 lines; sha256 06eba644... at loss) | lines 462 (end), 463-480 byte-exact; grep hits 185, 257, 394, 399, 402, 410, 414, 417, 424, 428, 447; rebuilt as `out/common-rules-1118-reconstructed.md` | lines 1-461 apart from the hits, the beginning of 462; the original's sha256 cannot be reproduced |
| `plan.md` (927 lines at loss as far as the transcript shows) | plan lines 918 (end) to 927 (out/extract-transcript.md section 6) | plan lines 1-917 |
| `running-stages.txt`, `gated.txt` | their last forms ("none 2026-12-10T17:57:34Z"; gated "none 2026-12-10T17:32:45Z") | earlier states (none needed) |
| The harness task list (#128, #129) | #129's last subject (L1138) | the rest |

### 2.4 Owner answers and questions

| Answers | Status |
|---|---|
| up to 71a | merged (pointers in the reconstruction, section 1); 64a-68c are in no repository: **[LOST]** |
| 72a, 73a, 75a, 78a/78b, 80a | **text [LOST]**; known by reference and by the seed's summary only |
| 74a, 76a, 77a, 79a, 81a, 82a, 83a | answer text byte-exact (grep hits and the tail); questions as asked [LOST] except 83's |
| 84a (Q-155-43), 85a, 86a | question and answer byte-exact from the transcript; no records line was ever written |
| Q-155-28 to Q-155-42 as asked | [LOST] |

### 2.5 Designs, briefs, messages, responses

All [LOST] as files; what survives is their sums and quoted parts:
- design-3b.md a38f2d1f; design-3b-rev.md bcd71132 (section 17: M1, M5, M7 RESTORE; M2, M3, M4, M6, M8 REVISE; 17.8's
  complexity reading; R-3b-4 not taken, R-3b-11 carried: L98, L800); design-3b-rev2.md bfdce6cd (section 18; quoted only
  through the b1c2s report and the draft); annexb-cause.md 847e81b6; comment-rewordings.md d00f9f64.
- Briefs: brief-b1c1-2 (bc4ba016...), brief-b1c2 (d0fc55c4), brief-b1c2r (526a4843...), brief-c2s-delta (ef242ca5) with
  preview 0fddd097; earlier briefs unnamed. Only the B-1c2r brief's launch-argument summary survives (L47).
- Messages: B-1c2's 2282662d, message-3b-r.txt fe7432ae, message-3b-s.txt df4ac23e: [LOST] texts.
- Responses: SESSION-RESPONSE-c2 006d69b5 and -c2r cb433463 [LOST]; **SESSION-RESPONSE-c2s-draft.md recovered whole**
  (`out/recovered/`, sha256 8e952e61... verified).

### 2.6 Reports

- **Recovered whole:** `b1c2r-run-report.md` (b4dd1ef9..., sha256 verified).
- **Recovered in part:** `b1c2s-report.md` (93b34d87...): lines 27-500; lines 1-26 (the two traces) only as a
  truncated, HTML-escaped copy of trace 1 (L1201).
- **Lost:** b1c2-report.md (4856b2e4), b1c2r-report.md (the paper review, 49ebe7f9), b1c1-3-report.md (bec44d5a),
  b1c1-2-report.md, every B-1r and earlier B-1 report, the verifiers' scratch folders.

### 2.7 Gated outputs, baselines and logs

| Artifact | What survives | Not recoverable |
|---|---|---|
| ref/{a, b, c, d1, d2-r2, e-*} (the reference) | the folder names and that they checked at re-entry (L43); the e-step counts at the reference (e-eval 694: 660/34; e-annexb 2102: 1999/99/4; e-class 5924: 5144/747/33; L1698 verifier) | every file. The reference is named by the merged rule: each step is "compared with A-2's reference", taken at "the base `783e5759`" [MERGED broiler.js@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L3-14], and commit 2's candidate's steps a and d were read "against A-2's reference (`ref/a`)" and "(`ref/d1`)" (12-05 L114, 12-06 L119); that B-1's `ref/` folder was still that reference is [inference] (no surviving B-1 text names its commit). 783e5759 is an ancestor of 18345e2b and the two differ only under `docs/` [checked 2026-12-11: `git diff --name-only`] |
| b1/c2/{a, b, c, c-r2, c-3, d, e-*} (commit 2) | step-c ratios 8.9x, 9.5x, pass at c-3 | every file |
| b1/c3a*/ (c3a2, c3a3, c3a4 = 3a) and dev checks c3a2-dev1..3 | figures quoted in answers 76a, 77a and the B-1c2r report | every file |
| b1/c3b/{a, b, c, c-35c} (B-1c2) and b1/dev/c3b-dev1 | 9.5x (3525 ms vs 371 ms), rerun pass; D1 421/421 | every file |
| b1/c3b2/* and b1/dev/c3b2-dev1 (B-1c2r) | the whole run report: every step's result, the 16 e-annexb rows by name, disk table, gate waits | every file (test262.json, check-step.txt, trx, gate.log, disk.log, watchdog.txt, hashes.txt) |
| Actions and prestart logs, archsize notes, base answers (b1/base/b1c2r-p0-*) | sums only (actions log c30e1bf5) | the logs |

**Hashes as evidence.** The transcript keeps about 60 commit, tree and file sums (out/extract-transcript.md section 7).
After the loss most of them attest only that the session or a verifier *reported* a file with that sum; no file is left
to check them against. They still serve three purposes [inference]: (1) they identify which lost file a quoted figure
came from; (2) a recovered or merged file can be checked against them (done: b4dd1ef9, 8e952e61; ba2023f7/8665f7c3 by the
repo extractor; the pinned test262 tar below); (3) a full git tree id (e.g. c3b2's 7bd8e7edc1590edba4a588c106fb2359e4ea17f6)
would prove byte-identity if a rebuilt tree ever reproduced it, though an 8-hex prefix only weakly. They are **not**
evidence that any run happened as reported, beyond the session's records of it.

### 2.8 Scripts and tool lists

| Artifact | Identifiers | From the transcript | From the repos | Not recoverable |
|---|---|---|---|---|
| Scripts v12 (95-entry list) and v11 (84) | v12 list 86daa821c4ed7b7d2a1c165461432c4572a1a927110f8928f1945df452339987, selftest-v12.out 9af97035, v11 list 3117a33b | names (run.sh, run-step-v12.sh, launch-v12.sh with --pin-check, mk-tree-v12.py, cleanup-v12.sh --plan/--kept, commit-candidate-v8.sh, check-step) and behaviours described in the run report and the B-1c2r launch arguments (L47) | none: no `run-step*` or `mk-tree*` file exists in either tree (out/extract-repos.md 2.3); Broiler.VM's window run scripts (`docs/evidence/sjl-15-001/stages/*/scripts/`, `w2/stages/*/scripts/`) and Broiler.JS's `scripts/compliance/*.py`, `docs/evidence/sjl-15-001/tools/part-c/`, `probes/run_probes.sh` are related but are not SJL-15.5's | every script |
| Stage helpers (c2r-lib.sh b41ed5d6, c2r-p0-reentry.sh ab50be96, c2r-prestart.sh 957097c1, c2r-pathguard.sh 40f47c2f, apply-c3b-r.sh e1d45da9, c2r-devcmp.py ddbfc622; c2-devcheck.py, c2-msgcheck.sh, c2-greps.sh; fill6.py; apply_delta_n.py 24744b4d) | sums | purposes | none | every helper |
| Cont list `scripts-sha256-cont.txt` | f5ba3f36... (300) at the B-1c2r launch, 2bcb12cb... (320) after | sums and counts | none | the list |
| Workflow scripts (`/root/.claude/projects/.../workflows/scripts/*.js`), among them the stage-lens script `sjl-stage-lenses-wf_96d34522-85e.js` that ran every gated stage (L71, L189) | file names (L882-L891) | the w2pad10ar script whole (L1146) and parts of others | none | the others; the new container's `workflows/` folder holds only this rebuild's run [checked 2026-12-11] |

### 2.9 Dated scratch files and allow files

- The 2026-12-09 dated files (78's admissions; the w15 row under 78b) and the 2026-12-10 dated text faad58b8 and list
  35117dc8 (79a), with the allow file `b1/c3b/allow-prev.txt` 8d9ab527 (four d-w1 keys: [SUMMARY session], seed lines
  28-30): **[LOST]**. The B-1c2r verifier lists further frozen scratch sums (5a6fdb00, cf43c130, e9b868ae, fbe7724c,
  096f89c6, fc6eb39f, 0cde59d3; L767) without names. Whether R1 or R2 committed any of them into the branch's docs is
  not stated [LOST].
- Admission files "filed by R2's route at n+2b" (carry-forward 35): [LOST].

### 2.10 Test inputs

| Input | Status |
|---|---|
| Pinned test262 suite `test262-ccaac100....tar.gz` | **survives**: Broiler.VM@731c0afc `src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz`, sha256 f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040 (9487173 bytes), equal to the sum the step logs checked (L1541) [checked 2026-12-11 by `git show` piped to `python3 -I` hashlib]; commit 2e41affb, where the c2s verifier read it, is an ancestor of 731c0afc [checked] |
| Step c's timing test | survives: `Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs` at 18345e2b (bound 8.0x) |
| Engine vectors, this bundle's probes (`probes/run_probes.sh`), closure suites, part C's classifier | survive in Broiler.JS at 18345e2b (out/extract-repos.md 2.1) |
| Parse corpus, revision 45 (manifest 1c534210) | location not checked by this rebuild; to be established at re-entry |
| **Window 1's probe sets** (s03/verify/probes, s04/fix/probes, s05/probes, s06/wprobes, s07/rv-corr/probes; 421 rows at D1) | **[LOST]**: no repository holds them; `git grep` for their file names at both commits finds only Broiler.JS's 12-04b companion list and dated files, which pin three programs by SHA-256 (k04-dynfn.js, k06-early.js, k09-gate-forms.js) [checked 2026-12-11]; y04-eval-read-nested-gated.js survives as text (L1024 (y04 text; L1023 for "16 CMP files at c3a")) |
| B-1's own probes (`probes-b1.txt`, 12 probes, o01-o04 among them) | [LOST] |
| D1 snippet sets (3b's 36, `b1/c3b/snippets` e9293007; c3a2's incl. c3a2-16..18; c3a3-07..13; c3b3's 10, fcb6c3dc) | [LOST] texts; the c3b3 set's names, sums and expected answers survive (b1c2s report, fixer table and verifier check 3) |

## 3. What the loss means for each SJL-15.5 rule that depends on retained outputs [inference]

| Rule or answer | What it needs that is gone | What the loss means |
|---|---|---|
| "Frozen: [...] retained outputs" (binding constraint, [VERBATIM seed] line 77, elided) | B-1's retained outputs | Nothing of B-1 is left to freeze; the constraint stands for every output a redo produces. |
| PR-155-16 (one local branch, unpushed until review, a bundle after each commit) | the branch and bundle | Both gone; 86a changes the no-push part (a backup branch); the bundle can be kept as before but protects nothing against a container change. |
| PR-155-18 (an independent verifier retakes each locked run) | n/a for scratch steps | No locked run was taken in B-1; B-1's verifiers read retained outputs, and none can be re-verified now. Every B-1 result stands only as reported text. |
| PR-155-22 (dated rule files fixed and logged before the scratch steps they name) | the 2026-12-09 and 2026-12-10 dated files | The merged dated files (12-03 to 12-08) stand. The two scratch dated files and the allow file cannot be read by a list check any more; re-filing them now would be writing after runs were seen, which PR-155-22's note makes the owner's (Q-155-45 in the re-plan). |
| 35c ("Rerun once, then ask") | a kept failing build | No case is pending; it governs every redo step as merged. |
| 72a, 73a, 75a (step c) | 72a's locked measurement output; the texts | The texts are lost, so the step-c stop for the redo falls back to 35c unless the owner re-answers (Q-155-47). |
| 78a/78b, 79a, 82a (step d admissions) | the allow file and dated files; 3a's step-d outputs that 79a's rows are "against" | 79a's words survive, but its files and the 3a it compares against do not; a redone 3a must reproduce the same answers before 79a's four rows can be read "against 3a" at all, and all four rows lie in window 1's lost probe sets (s04/fix/probes, s05/probes, s06/wprobes; [VERBATIM transcript L285]). Owner re-confirmation (Q-155-46 first, then Q-155-45). |
| 74a, 76a, 77a (3a's route and fixes) | designs and patches | The rulings' words survive and still describe what 3a must do; the code and designs must be re-derived on paper and reviewed before a gated run. |
| 80a, 81a, 84a (3b's retakes) | - | 81a and 84a each named one retake (c3b2, c3b3) and are spent; 80a's text is lost. |
| 83a (model read, retake) | the read's package | The model read happened (B-1c2s, verifier ok); its package was never accepted and only partly survives; the redo's 3b must carry the fix through a fresh paper pass. |
| Step d as defined (12-04b header; predeclared list section 6) | window 1's probe sets | Step d cannot be taken as defined; 48b's eight admitted items and 79a's four rows cannot be read. A change to step d is the owner's (Q-155-46). |
| A3_PREV / reference comparisons | ref/, b1/c2, b1/c3a4 | Every comparison baseline is gone; the reference, commit 2 and 3a must be re-taken before 3b can be compared. |
| Carry-forwards discharged at lost commits or by v12 (3, 7 part, 10, 12, 13 part, 18 part, 27, 29, 34) | the commits and scripts | Their discharges rest on lost objects; the reconstruction marks them open again [inference]. |
| Reading (vii) (devcmp header) and the v13 notes | c2r-devcmp.py | Carries only as a requirement on the rewritten comparer. |
| Cont-list discipline (hash before use, HASHCHECK lines) | the cont list | A new list must be started; no earlier hash can be re-checked. |
