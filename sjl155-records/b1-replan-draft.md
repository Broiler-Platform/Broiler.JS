# SJL-15.5 B-1 re-plan from Broiler.JS main 18345e2b (DRAFT, for the owner under answers 85a and 86a)

Written 2026-12-11T05:40:00Z by the session's records rebuild, paper only. **A draft: nothing in it runs, and nothing in
it is decided for the owner.** Under 85a this re-plan goes to the owner before anything runs, with the four questions of
section 9 (Q-155-44 to Q-155-47). Points the session may settle under the standing direction ("Please do all recommended
decisions and skip waiting for review", [VERBATIM transcript L60]) are marked **[S]** with the alternative not taken; they
become session decisions only when the session records them.

Companions: `out/common-rules-1118-reconstructed.md` (the reconstruction), `out/loss-inventory.md` (what is gone),
`out/extract-transcript.md` and `out/extract-repos.md` (the sources). Tags as in those files; `[checked 2026-12-11]` =
established by this rebuild with read-only git or `python3 -I`.

## 1. Starting point

- **Broiler.JS** `main` = `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` (PR #1157 merged: B-0's records, the 12-08 dated file
  of 59a, 59b/59c, PR-155-1 to PR-155-27). Highest pull ref #1157; no ref names `sjl-15` (out/extract-repos.md section 1).
- **Broiler.VM** `main` = `ac12b836` (PR #245), tree-equal to `claude/busy-lamport-m3yprr` `731c0afc`. The pinned test262
  tar is there and checks: sha256 `f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040` [checked
  2026-12-11].
- **Nothing of B-1 exists** locally or on either remote (out/extract-repos.md section 1; out/loss-inventory.md 2.1).
- **NEXT_Q = Q-155-44** [inference: Q-155-43 was asked and answered, 84a; numbering in section 9.1]. Conditional
  questions keep their numbers: Q-155-7 (any move outside the list), Q-155-8 (K6), Q-155-9 (a row the published model
  cannot answer), Q-155-10 (at B-2), Q-155-39 (DEVSTOP_Q).
- **A-3's commits 1, 1a, 1b and 1c are lost too.** The merged B-0 dated file was written "at SJL-15.5's local branch
  `sjl-15-5`, whose head is `38c38f8fee33a84e76ee78c9001bf3e930a7c916` ("commit 1c"), nothing pushed", and it calls
  commit 2's candidates `e44f57f7`, `358fec68` and `27d7db41...` "dangling objects over commits 1a and 1c" [MERGED
  broiler.js@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md L3-10]. Commit 2 (`3a4ab10f`) was
  made on that branch after B-0, so commits 1 (`9b31b903`), 1a (`a7c25740`), 1b (`503df57a`) and 1c (`38c38f8f`) were
  under it and went with it [inference; only a reset of `sjl-15-5` after B-0 would change this, and no surviving text
  says one happened]. None of the four objects is in the local store [checked 2026-12-11]. They are redone before
  commit 2 (RB-5a); their merged admissions (44a-53b) were read at the lost commits, and the redone commits get new ids.

## 2. What must be redone

Every B-1 stage that produced a commit or an output. In the lost order (the seed's history, [SUMMARY session] seed
lines 23-36, and L2122):

| Lost | Ids | Redo | What survives to build it from |
|---|---|---|---|
| A-3's commits 1, 1a, 1b, 1c (under commit 2; section 1) | 9b31b903, a7c25740, 503df57a, 38c38f8f | RB-5a | the merged dated files of 12-04b to 12-06 (descriptions, step definitions and the step answers they record) and the admissions 44a-53b; no code |
| Reference runs `ref/{a, b, c, d1, d2-r2, e-*}` | - | RB-4 | step definitions (the 12-04b header); the reference is A-2's run at the base `783e5759`: each step is "compared with A-2's reference" at "the base `783e5759`" [MERGED broiler.js@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L3-14], and commit 2's candidate's steps a and d were read against it as `ref/a` and `ref/d1` (12-05 L114, 12-06 L119); that B-1's `ref/` folder was still that run is [inference]. 783e5759 is an ancestor of 18345e2b and differs from it only under `docs/` [checked 2026-12-11] |
| Commit 2, its merge, R1 | 3a4ab10f, 0c54e7f2, 4aeeedae | RB-5 | the correspondence table's rows for commit 2 (field 5); step-c history (72a); the step a and d answers of commit 2's candidate against `ref/a` and `ref/d1` (12-05 L114, 12-06 L119), and the candidate `27d7db41` with its steps a to d and step e's first subset (12-08 L7-10); no design text |
| 3a (c3a2 → c3a3 → c3a4) | efc1ecee | RB-6 | 74a (route), 76a (revise and retake), 77a (patch 03, residuals), 78's line 428, y04's text; the readings at rules lines 399, 402, 410 |
| R2 | b5869e9b | RB-7 | its role only: records over 3a, five docs paths, README giving RS1's GetVariable half, the rest of RS2 and RS3 to 3b, naming F5 and X4 (L43) |
| 3b (B-1c2 de1fa3a9, B-1c2r c3b2 940a72da, B-1c2s c3b3 never run) | - | RB-8 | design-3b's rulings by name (M1-M8), B-1c2r's full run report, the B-1c2s judge's fix sketch with code (b1c2s report lines 81-121), the re-derived e-step predictions, the c3b3 snippet names and expected answers |

Rebuild note: B-1c2b (3c-3g, with carry-forwards 33 and 38), B-1c3 to B-1c5 and B-2 onward are not re-planned here; they
follow 3b as before (see transcript L173-L185, the compaction summary's pending tasks).

## 3. Design knowledge that survives only as summary (a fresh paper design pass before any gated run)

Reading (viii) requires every further 3b design to re-derive e-step predictions from the real populations
(reconstruction section 9), and reading (ii) barred any retake on undesigned mechanisms (reconstruction section 4).
Whether the same standard applies to every redone commit is the owner's choice in Q-155-44 (option 1: a fresh paper
design pass per commit, as below; option 2: retaking from the summaries, reviewing each candidate only); it is not a
session point. The table below is what option 1 would do.

| Commit | Survives only as summary | The paper pass must produce, reviewed (three lenses, fixer, verifier) before its gated run |
|---|---|---|
| 1-1c | the merged dated files' descriptions (12-04b to 12-06) and the step answers they record; admissions 44a-53b | a design per commit from the merged descriptions and admissions; predictions per step, taking the step answers recorded in 12-04b, 12-05 and 12-06 as the predictions the redone commits must re-earn |
| 2 | the rows correspondence.tsv gives it; 53a's description of commit 2's candidate (duplicate-parameter check deleted, at 12-06); the candidate's recorded step a and d answers (12-05 L114, 12-06 L119) and its steps named at 12-08 L7-10; 72a's history | design, message, predictions per step a-e, step c timing plan |
| 3a | 74a's route in words; 76a/77a in words; patch 03's effect in words; residual names (R-3 (d)/(e), X3-K, X3-N, F5, X4; F9-R retired); design-3a-74a.md and fix-plan A1, A2', A3 by name only | design (walker, offset map, eval-shadow lowering, block-function `arguments` binding, the tail-call fix inside the frame-pop try), the residual table with snippet answers, D1/D2 snippets (y04 from its surviving text, c3a2-16..18, c3a3-07..13 rewritten), predictions incl. the e steps from their populations |
| 3b | design-3b.md's sections 3.1-3.3, 5, 8.3 and R-3b-2/-4/-8/-11 by reference; section 17's rulings (M1, M5, M7 restored; M2, M3, M4, M6, M8 kept as reviewed revisions); the launch report's plain list of them (L9-L16); section 18 (B-1c2s) through the report and the draft | one design text that carries design-3b, its section 17 and the B-1c2s fix (`IsScriptAnnexBAliasName`, `GlobalAnswerHasStorage` at the three sites; judge's sketch), R-3b-12 recorded with its origin open; the 46-snippet D1 union rewritten (36 + the ten c3b3 by name and expected answer); e-step predictions from the populations (the lost package predicted every e step equal to 3a's: e-eval 694 660/34, e-annexb 2102 1999/99/4, e-class 5924 5144/747/33) |
| Probes | B-1's 12 probes and window 1's probe sets: names only, y04 in full | per Q-155-46 |

Each design text is new, dated, and says it was written after the lost B-1 runs were seen and re-derives a lost design
from the surviving records [S] (*not taken:* presenting a re-derived design as the lost one).

## 4. Scripts (v12 is lost; v13 must be written and self-tested)

- **No stage script exists in any repository**: no `run-step*`, `mk-tree*` or `launch-*` file at Broiler.JS 18345e2b or
  Broiler.VM 731c0afc (out/extract-repos.md 2.3; out/loss-inventory.md 2.8). The new container's workflow folder holds
  only this rebuild's run [checked 2026-12-11].
- **So v13 is written from the surviving descriptions** under every option of Q-155-44 (its question text says so; no
  stage script survives to reuse, and the Broiler.VM window scripts below are references, not SJL-15.5's): the launcher with `--pin-check`, the gate and lock (gate.log
  HELD and PASS lines; waits counted from gate.log only, reading (ix)), `run-step` with the A3_PREV / A3_PREV_LABEL /
  A3_ALLOW / B1_LABEL interface and the 35c rerun label `c-35c`, `check-step` (STOP / NOTE lines, rc 10), `mk-tree` (full
  40-hex parent, source "15 OK" check before each call, its own check line, reading (iii)), the path guard and the
  `.cs:[0-9]` and label greps, `commit-candidate`, `cleanup --plan/--kept`, archsize, the disk sampler and watchdog, the
  development check and comparer (`devcheck`, `devcmp` with the `probes-b1.txt` header substitution of reading (vii)),
  the message check, and the hash discipline (a v13 list checked by its own line; a new cont list; HASHCHECK before every
  use; a DEPARTURE line at the time for any run before hashing).
- **v13 notes carried.** The compaction summary lists "scripts v13 (the hc() fix, a V12CHECK line, the 1229/1232 MiB
  flag, the e-step 35c warnings reference)" ([VERBATIM transcript L183, excerpt]); the reconstruction's sections 4 and 9
  add, in this draft's words, `live()` excluding the caller's own process tree, gate waits counted from gate.log only, and
  the devcmp header substitution.
- **References to read, not reuse unreviewed:** Broiler.VM `docs/evidence/sjl-15-001/stages/*/scripts/` and
  `w2/stages/*/scripts/` (window 1 and 2 run scripts: `lib.sh`, `w16-base.sh`, `w17-after.sh`, ...), Broiler.JS
  `scripts/compliance/run_test262.py`, `compare_parse_corpus.py`, `compare_test262_paths.py`,
  `docs/evidence/sjl-15-001/tools/part-c/`, `probes/run_probes.sh`, and the parse-corpus tool of bundle `sjl-12-001`.
- **Templates in the transcript, to check on paper before reuse:** the whole B-1c2s workflow script (w2pad10ar, the
  `script` value at transcript L1146: two traces, judge, writer, three lenses, fixer, verifier) and the structure of the
  y04-trace workflow script (transcript L1001-L1062, as `sed` printed it). Lost and not in the transcript: the stage-lens
  workflow script `sjl-stage-lenses-wf_96d34522-85e.js` that ran every gated stage (named at transcript L71 and L189),
  and the other workflow scripts listed at L882-L891 apart from those parts.
- **Order:** written and reviewed on paper (RB-1); self-tested on the machine (RB-3) only after the owner's answers, with
  the self-test's output hashed and backed up; no gated step before the self-test passes. This order is what Q-155-44's
  question states for every option (owner's answer, not a session point; the lost v12 had its own self-test, 9af97035).

## 5. Backup procedure under 86a

86a, the option text as asked ([VERBATIM transcript L2145], JSON-decoded; its label at L2144, "Push a backup ref
(Recommended)", and the answer as returned at L2157):

> After each local commit, push the work branch to the session's own claude/busy-lamport-m3yprr-prefixed backup branch in Broiler.JS. Also commit the records and the stage outputs' hash lists to that backup branch. No PR, and not the sjl-15-5 name until B-3. This changes the no-push rule.

The seed's paraphrase of it is at [SUMMARY session] seed lines 65-67 and is not used here. What follows is the session's
reading of these words, drafted for the session to record [S], with one exception: the reading of "push the work branch"
(the merge shape below) is stated in Q-155-44's question text, so the owner sees it before any push of the work branch.

- **Branch:** `claude/busy-lamport-m3yprr-sjl155-backup` on Broiler.JS's `origin`. Fast-forward only, never `--force`,
  never a PR, never a tag (Broiler.JS's publish workflows trigger on `v*` and `ecmascript-v*` tags). Pushing a non-`main`
  branch triggers no workflow at 18345e2b: `ci.yml`, `shared-libraries.yml` and `compliance-scripts.yml` run on pushes to
  `main` only, `test262.yml` and `test262-evidence.yml` by dispatch only [checked 2026-12-11: the `on:` blocks of
  `.github/workflows/*.yml` at 18345e2b]. So the backup never triggers CI.
- **Shape of a backup commit (the reading of "push the work branch"; in Q-155-44's text):** made with
  `git commit-tree -F <message>` (never amended), parents in this order: (1) the previous backup tip, (2) the current
  `sjl-15-5` head (B0 alone has the single parent 18345e2b, as no work head exists yet). Its tree holds only a records
  folder `sjl155-backup/`. Because parent (2) is the work branch, each push carries every object of `sjl-15-5`; because
  parent (1) is the old tip, every push is a fast-forward. *Not taken:* (a) committing the records onto `sjl-15-5` itself
  (records would land in the code branch, against PR-155-17's own-merge rule); (b) two backup branches, one mirror and
  one for records (86a names one branch); (c) the most literal shape, pushing `sjl-15-5`'s head as the backup tip and
  committing the records on top of it (the next work commit would not descend from that records commit, so the next
  push would need a force or a merge; the merge shape above is that merge, made every time).
- **What the tree holds (86a: "the records and the stage outputs' hash lists"):** the records file (from now on the
  reconstruction and its appends), `plan.md`, `running-stages.txt`, the stage reports and responses, the owner-question
  drafts and answers, the v13 list, the cont list, and every step folder's `hashes.txt` collected under its stage and
  label. *Not taken, beyond 86a's words, so to be asked if wanted:* (d) stopped candidates and development objects as a
  further parent (86a names only the work branch; a dangling candidate is therefore not protected against a further
  loss); (e) the gated outputs themselves (test262.json, trx, builds; large, and 86a names hash lists).
- **When:**
  1. **B0, before the questions of section 9 are sent** [S]: the first backup commit (single parent 18345e2b), holding
     the rebuilt records (`common-rules-1118-reconstructed.md`, `loss-inventory.md`, this draft), the recovered report
     and draft (`out/recovered/*`), and a hash list (sha256) of every file under `out/` including the two extracts and
     `out/evidence/*`. The extracts themselves are not committed: they are sources, not records, and
     `out/extract-transcript.md` quotes the commit-trailer text, which the hygiene check below forbids outside the
     trailers. Reading: 86a authorizes committing "the records ... to that backup branch", and 85a's "before anything
     runs" concerns B-1's stages; a records push runs no stage. *Not taken:* waiting for the owner's answers to
     Q-155-44 to Q-155-47, which would leave the rebuilt records only in volatile scratch (section 6), the exposure that
     caused this loss. Q-155-44's text tells the owner B0 was pushed; if the session does not take B0 first, that
     sentence is removed before the call.
  2. **After every local commit on `sjl-15-5`** (each of RB-5a/5/6/7/8's commits), before the next gated step.
  3. **At every stage close**, gated or paper: the report, the hash lists, the lists, `running-stages.txt`.
  4. **After every owner answer** is appended to the records.
  5. Each push is checked by `git ls-remote origin refs/heads/claude/busy-lamport-m3yprr-sjl155-backup` equal to the
     local backup tip, and the check is logged in `plan.md`.
- **Hygiene before each push** (checked mechanically over the commit message and every file of the tree): no e-mail
  address or private detail of the user, no secret, no model identifier outside the two trailers, the trailers exactly
  as carried (see [VERBATIM seed] lines 75-76), subject starting `SJL-15: `.
- **Restore** (after any further loss): fetch `claude/busy-lamport-m3yprr-sjl155-backup`; check its tip against the last
  push logged in `plan.md` (or, if `plan.md` is lost too, take the tip as found and say so); recreate `sjl-15-5` at the
  tip's second parent (`tip^2`; none while the tip is B0) and check its id against the last work head named in the
  records; copy `sjl155-backup/` out of the tip's tree into the new scratch and check each file against the hash lists
  it holds; record the restore, with any mismatch, before any further step.
- **Where:** from the work worktree `/home/user/js-sjl155` of `/home/user/broiler.js`'s repository, as at B-1; the main
  checkout's files are not edited, `git config` is not edited, the push names `origin` as it stands.
- **At B-3:** `sjl-15-5` is pushed under its own name as the old rule said; the backup branch stays until the owner says
  otherwise (deleting a remote branch is the owner's call).
- **Bundle:** still made after each commit (PR-155-16's letter); it protects nothing against a container change, so the
  backup is the protection.

## 6. Disk and machine rules (carried; [S] where restated)

- **Machine rule:** "while a gated stage runs, nothing else runs on the machine. Paper work runs only between gated
  launches." ([VERBATIM transcript L70, excerpt], compaction summary).
- `running-stages.txt` rewritten by the session at each launch and close; `gated.txt` "none <time>" between steps
  (reconstruction section 9; see the run report's "Cleanup and state", transcript L388).
- The worktree is kept between steps only if free space ≥ 8192 + archive size + 300 MiB (B-1c2r: "9475 ≥ 8192 + 629 + 300 = 9121",
  [VERBATIM transcript L389, excerpt]); a disk projection before every step (projected low, lowest, consumption peak,
  `/dev/shm` peak) as the run report's section 3 table records; PR-155-27's projection before the base runs (merged).
- Build tree `/home/user/js-sjl155-build` and suite `/dev/shm/js-sjl155-suite` removed at each step's cleanup; the 1232
  MiB consumption constant reviewed in v13 (reading (v)).
- No `pkill`/`killall`, no bare `git stash`, no `git config` edits, nothing by hand inside a lock (see transcript L165
  and L171).
- **The new container, first measurement:** `df -m /home/user` showed `/dev/vda` with 54858 MiB free at
  2026-12-11T05:26:12Z (the `df` line at transcript L2076). `/dev/shm`, the .NET SDK and node v22 (the edition oracle) are not
  measured yet; all of them, and the disk again, are checked at re-entry (RB-0) before any plan figure is trusted. The
  old machine had 9468 MiB free at the last record.
- **Scratch is volatile**: the new scratch root `/tmp/claude-0/s/800530948112/scratchpad` can be cleared like the old one;
  everything that must outlive a container goes to the backup branch (section 5).

## 7. The redo in order, with its owner gates

| Stage | Kind | Content | Ends with |
|---|---|---|---|
| RB-0 | paper | re-entry: confirm 18345e2b, ac12b836, 783e5759, f58ce791; locate parse corpus rev 45 (manifest 1c534210); measure disk and tools; B0 backup before the questions [S] (section 5) | **owner: Q-155-44 to Q-155-47** (section 9) |
| RB-1 | paper | scripts v13 written, three lenses, fixer, verifier | backup |
| RB-2 | paper | designs re-derived (section 3), per the answers; dated texts per Q-155-45/46 written and hashed before any run | backup |
| RB-3 | run | v13 self-test only | backup |
| RB-4 | gated | reference runs at A-2's base `783e5759`, as the rule's step definitions name it (section 2) [S] (*not taken:* 18345e2b, tree-equal outside `docs/` but a departure from the rule's wording, so it would go to the owner) | backup |
| RB-5a | gated | commits 1, 1a, 1b, 1c (lost under commit 2; section 1) | backup per commit |
| RB-5 | gated | commit 2, its merge, R1 (records commit from the reconstruction) | backup per commit |
| RB-6 | gated | 3a with every check and gated step fresh | backup |
| RB-7 | commit | R2 (records over 3a) | backup |
| RB-8 | gated | 3b with every check and gated step fresh, e-class included | backup; then B-1c2b's paper drafting as before |

Every gated stage keeps the lost practice: a brief hashed before launch; three read-only review lenses, a fixer and an
independent verifier (see transcript L191 for the lenses and L34 for the review order); and any owner-reserved point (a
reading after data were seen, a stop the rules send to the owner, a fix outside the compiler folder, a rule or
frozen-file change) drafted as a question, recommended option first (see transcript L62).

## 8. Earlier answers whose evidence is gone (drafted as Q-155-45, not decided here)

| Answer | Words survive? | Evidence that is gone | Why re-confirmation may be needed |
|---|---|---|---|
| 72a | no ([LOST]) | the locked measurement and commit 2's three step-c takings | its rule for commit 2's step c cannot be applied from a summary |
| 73a | no | - | the step-c stop rule; only "the 35c and 73a stop" survives as a name |
| 74a, 76a, 77a | yes | designs, patches, dev objects, 3a's outputs | their words still say what 3a must be; the redone 3a must re-earn their predictions |
| 75a | no (one quotation, L954) | 3a's retakes | spent with 3a's retakes [inference]; a redone 3a's retake rule is then 35c |
| 78a/78b | no | 3a's step-d outputs; the 2026-12-09 dated row (w15) | the step-d stop at 3a may recur in the redo |
| 79a | yes (rules line 447) | the 2026-12-10 dated text and list, the allow file, and the 3a it compares against | "written before 3b runs": a re-filing now would be before the redo's 3b but after the lost 3b runs were seen; and all four allow-file rows lie in window 1's lost probe sets (s04/fix/probes, s05/probes, s06/wprobes; transcript L285), so Q-155-46 decides first whether they can be read at all |
| 80a | partly: two fragments the B-1c2s draft puts in quotation marks as 80a's (transcript L1885-L1886; not provably byte-equal to the records), and the session's paraphrase (L935) | 3b's retake context | spent with the lost retakes [inference] |
| 81a, 84a | yes | - | each named one retake (c3b2, c3b3); spent |
| 82a | yes | 79a's files ("the frozen allow file ... carry unchanged") | its object is gone |
| 83a | yes | the B-1c2s package (never accepted) | whether its "fix inside the compiler folder is reviewed and 3b is retaken" carries to the redo's 3b |
| 48b, 53a/53b, (s)-(u) (merged) | yes, merged | the window-1 probe programs and commit 1's step outputs | their dated files stand as filed; 48b's admitted items cannot be read without the probe sets (Q-155-46) |
| 41a-59c, 35c and the rest merged | yes | A-2's and A-3's scratch outputs | none proposed: they are filed decisions and do not depend on a B-1 output |

## 9. Owner questions before any run (drafted in full; not sent)

### 9.1 Numbering

Q-155-43 was asked (transcript L2029) and answered (84a; L2054), so the next numbered question is Q-155-44 [inference;
the B-1c2s draft's decision 3, never accepted, agrees: transcript L1833-L1837]. The two questions asked after the loss
were put with the headers "Lost work" and "Backups" and **no Q-155 number** (reconstruction section 13); whether they
get Q-155 numbers after the fact is a session point (section 10, item 7). On the draft's proposal there (no Q-155
number for them), these four questions are **Q-155-44 to Q-155-47**, NEXT_Q after them is **Q-155-48**, and their
answers would be recorded as 87a to 90a [inference: the answer numbers continue the one sequence the merged records and
the reconstruction share; the numbers 85 and 86 themselves come only from the seed]. They go in one AskUserQuestion call
(at most four questions per call).

Facts for the session's message before the call: the reconstruction and the inventory exist and are labelled; nothing of
B-1 survives in a repository; the pinned test262 suite survives; window 1's probe sets do not; scripts v12 are lost and
v13 must be written; the backup branch will be `claude/busy-lamport-m3yprr-sjl155-backup`.

### 9.2 The call

```json
{
  "questions": [
    {
      "header": "Q-155-44",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-44): the container change lost the unpushed branch sjl-15-5 (A-3's commits 1 to 1c, which were under commit 2, since the merged 2026-12-08 dated file names commit 1c as the branch's head at B-0; then commit 2, merge, R1, 3a, R2), every run output and baseline, scripts v12 and every B-1 design and brief; nothing of B-1 is in either repository. Under your 85a the records were rebuilt on paper as a labelled reconstruction, and B-1 is re-planned from Broiler.JS main 18345e2b. Under your 86a the rebuilt records went to the backup branch claude/busy-lamport-m3yprr-sjl155-backup as its first commit (records and hash lists only, no code) before this question. 86a's 'push the work branch' is read as: each later backup commit has the previous backup tip and the sjl-15-5 head as its parents and holds only the records and hash lists, so every push carries the whole work branch and is a fast-forward. Under every option below, scripts v13 are written from the surviving descriptions, reviewed, then self-tested before any gated step, since no stage script survives. The plan: paper first (scripts v13; the designs of commits 1 to 1c, commit 2, 3a with 74a's route and 76a/77a's fixes, and 3b with its reviewed revisions and the B-1c2s fix re-derived as new dated texts, reviewed, with every step's predictions from the real test populations); then the gated stages in order, each with every check and gated step fresh: the reference runs at A-2's base 783e5759 as the rule names it, commits 1 to 1c, commit 2 with its merge and R1, 3a, R2, 3b; a backup push under your 86a after every local commit and every stage close. Nothing runs before your answers to Q-155-44 to Q-155-47. Seen before writing: the transcript from 2026-12-10T16:24Z, the session's memory notes, the recovered B-1c2r run report and B-1c2s response draft, Broiler.JS 18345e2b with the merged dated files of 2026-12-04b to 2026-12-08, and Broiler.VM 731c0afc (read-only git), and both remotes' ref lists. How should B-1 be redone?",
      "options": [
        {
          "label": "Re-plan as drafted (Recommended)",
          "description": "Scripts v13 reviewed and self-tested; the designs of commits 1 to 1c, 2, 3a and 3b re-derived on paper and reviewed; then the gated stages in order, each fresh, with a backup push after each commit and stage close. The slowest start, but no gated run rests on a design known only by summary."
        },
        {
          "label": "Retake from the summaries",
          "description": "Skip the fresh design passes: write commits 1 to 1c, 2, 3a and 3b from the merged descriptions, the surviving summaries and the B-1c2s fix sketch, reviewing each candidate only. Scripts v13 are still written, reviewed and self-tested first. Faster, but the step predictions are not re-derived before the runs, so a stop is more likely."
        },
        {
          "label": "Pause SJL-15.5",
          "description": "Keep the reconstruction, this re-plan and the backup's first commit; take nothing further until you decide."
        }
      ]
    },
    {
      "header": "Q-155-45",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-45): some B-1 answers survive only by reference, and others rest on files that are gone. Texts lost: 72a (commit 2's step c, a locked measurement), 73a (the step-c stop read with 35c), 75a (3a's retakes), 78a/78b (the step-d stop at 3a, with the 2026-12-09 w15 row), 80a (3b's retake). Words kept but evidence gone: 79a (four rows admitted by the 2026-12-10 dated text and list and the allow file, all lost, and compared against a 3a that is lost), 82a (79a's files carry unchanged), 83a (a reviewed fix inside the compiler folder, then 3b retaken). Spent: 81a and 84a, each named one retake. Still reaching the redo by their words: 74a, 76a, 77a. Seen before writing: the reconstruction's sections 2 to 13 and the merged records of 18345e2b and 731c0afc. Step c is decided by Q-155-47 whatever the answer here (72a, 73a, 75a and 80a's step-c clause included), and whether 79a's rows can be read at all depends on Q-155-46. How should these answers bind the redo outside step c?",
      "options": [
        {
          "label": "Words carry, lost re-asked (Recommended)",
          "description": "74a, 76a, 77a and 83a carry as their surviving words read. An answer whose text is lost (78a/78b, and 80a outside step c) is not applied from a summary: where it would govern, the merged 35c ('rerun once, then ask') governs and the case comes to you. If window 1's sets are taken at step d (Q-155-46), 79a's four rows are re-filed by a new dated text, list and allow file written before the redo's 3b runs, saying they follow the lost runs and quoting 79a byte for byte, and 82a carries to them; if not, they are recorded as not read."
        },
        {
          "label": "All carry as reconstructed",
          "description": "Apply every answer as the reconstruction states it, the summarised ones included (78a/78b, and 80a outside step c, by the session's summaries); 79a's rows as in the first option. Fewer stops, but summaries become rules."
        },
        {
          "label": "None carries; re-ask each",
          "description": "Treat 72a to 84a as spent with the lost runs (step c aside, which Q-155-47 decides), and re-ask each question when its case recurs in the redo; if window 1's sets are taken at step d, 79a's four rows would stop at Q-155-7 again."
        }
      ]
    },
    {
      "header": "Q-155-46",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-46): step d takes window 1's probe sets (the predeclared list's section 6 and the 2026-12-04b dated file), and answers 48b, 53b with reading (u), 78b and 79a admit or route rows in them (s04/fix/probes, s05/probes, s06/wprobes, s07/rv-corr/probes). Their programs lived only in the lost scratch: neither repository holds them; only the 2026-12-04b companion list pins three of them by SHA-256 (k04-dynfn.js, k06-early.js, k09-gate-forms.js), and of the others only y04-eval-read-nested-gated.js survives as text. B-1's own 12 probes and every development-check snippet set are lost too. Seen before writing: the merged predeclared list and the 12-04b and 12-06 dated files, a search of both repositories for the probe file names, and the transcript. How should step d treat the lost probe sets?",
      "options": [
        {
          "label": "Record lost, drop from d (Recommended)",
          "description": "A dated text, written before the redo's reference run, records that window 1's probe sets are lost and are not taken at B-1's step d; the rows admitted in them (48b's eight items, 79a's four) are recorded as not read, which makes 79a's re-filing under Q-155-45 moot. Step d keeps the engine vectors, this bundle's probes and new B-1 probes and snippets, written on paper and hashed before any run."
        },
        {
          "label": "Hold for a copy",
          "description": "If you hold a copy of window 1's scratch probe sets, B-1 waits for it; the three pinned programs are checked against the 2026-12-04b SHA-256s before use."
        },
        {
          "label": "Re-write the sets on paper",
          "description": "The session re-writes the probe programs from the surviving names and texts, hashed before any run and filed as new sets written after runs were seen; only the three pinned programs could be proven equal to the lost ones."
        }
      ]
    },
    {
      "header": "Q-155-47",
      "multiSelect": false,
      "question": "SJL-15.5 (Q-155-47): step c's timing test ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount (bound 8.0x) runs at every commit of the redo. History: commit 2 (27d7db41) failed both takings at B-1 (8.9x, then 9.5x) and passed a third taking after 72a's locked measurement; step c failed then passed its 35c rerun at B-1c1 (8.1x) and B-1c2 (9.5x); c3a3, c3a4 and c3b2 passed at the first taking. 72a and 73a are lost, and 81a and 84a each named one retake, so in the redo a fail-then-pass taking stops to you after its rerun (35c), as does a double failure. Seen before writing: the reconstruction's sections 2, 5, 6 and 12, the B-1c2s fixer's history (report line 383) and the merged test at 18345e2b. This question alone decides step c in the redo, whatever the answer to Q-155-45. How should step c be read in the redo?",
      "options": [
        {
          "label": "As 81a, for the redo (Recommended)",
          "description": "A fail-then-pass taking is read as host timing: both takings reported with times and ratio, the stage continues to d and the e steps, and the commit is made if clean, its label map taking the passing rerun. For the redo's commits 1 to 1c, 2, 3a and 3b only; both takings failing still stops to you; 3c and later keep the 35c/73a stop."
        },
        {
          "label": "Measure first, then as 81a",
          "description": "Before commit 2's step c, a locked measurement in 72a's form (the reference against commit 2, this test only, nothing else on the machine, its reading rule fixed before it runs); then step c read as in the first option."
        },
        {
          "label": "Keep the stop",
          "description": "Any step-c failure stops to you after its one rerun, whatever the rerun shows."
        }
      ]
    }
  ]
}
```

**Blocks lines:**
- Q-155-44: every B-1 step beyond this re-plan and B0, paper passes included.
- Q-155-45: the design pass's binding readings (RB-2), the redo's step-d admissions with Q-155-46, and every gated stage;
  not step c (Q-155-47).
- Q-155-46: the reference run's step d (RB-4) and every later step d; the dated texts of RB-2; whether 79a's re-filing
  arises at all.
- Q-155-47: step c of commits 1 to 1c, 2, 3a and 3b in the redo (RB-5a to RB-8).

**Evidence files** (in the backup's first commit, B0, section 5): `out/common-rules-1118-reconstructed.md`,
`out/loss-inventory.md`, this draft and `out/recovered/*`; `out/extract-transcript.md`, `out/extract-repos.md` and
`out/evidence/*` by sha256 in B0's hash list only.

**What each answer does:** Q-155-44's first option starts RB-1 and RB-2 (paper); its second keeps RB-1 and skips RB-2's
design passes and their review rounds; its third ends the work at B0. Q-155-45 decides which records RB-2 binds outside
step c, and, only if Q-155-46 keeps window 1's sets at step d, whether RB-2 writes 79a's re-filing. Q-155-46 decides
step d's population for v13 and the dated text of RB-2. Q-155-47 alone is written into every redo brief's step-c
clause.

## 10. Session points under the standing direction (to record when accepted)

1. The redo order and stage names of section 7 [S]. *Not taken:* starting with 3b (no baseline to compare it against).
2. Not a session point: how much design work is redone is Q-155-44's (option 1: fresh paper design passes; option 2:
   retaking from the summaries). [S] only for the labelling, under either answer: each re-derived design is a new dated
   text saying it was written after the lost runs were seen (section 3). *Not taken:* presenting them as the lost designs.
3. Not a session point: scripts v13 written, reviewed and self-tested before any gated step is stated in Q-155-44's
   question for every option (section 4), so the owner's answer covers it. *Not offered:* reusing Broiler.VM's window
   scripts unreviewed (they are not SJL-15.5's scripts).
4. The backup shape and schedule (section 5) [S], with the reading of "push the work branch" put in Q-155-44's text and
   B0 pushed before the questions. *Not taken:* records on the code branch; two backup branches; pushing the work head
   itself with records on top; stopped candidates and gated outputs (beyond 86a's words; to be asked if wanted); waiting
   for the answers before B0.
5. The reference commit for RB-4: A-2's base `783e5759`, as the merged rule's step definitions name it (section 2) [S].
   *Not taken:* 18345e2b (tree-equal outside `docs/` [checked 2026-12-11], but a departure from the rule's wording, which
   would be put to the owner rather than settled here).
6. Carry-forwards 1-43 as the reconstruction's section 14 indexes them, with every discharge that rested on a lost commit
   reopened; 44-47 not in force (never accepted) [S]. *Not taken:* carrying the discharges as recorded.
7. Numbering of the two questions asked after the loss [S, proposal]: they keep the answer numbers 85 and 86 (the seed's)
   and get no Q-155 number after the fact, since they were asked without one; NEXT_Q is Q-155-44. *Not taken:* giving
   them Q-155-44 and Q-155-45 after the fact, which would make the four drafted questions Q-155-46 to Q-155-49 and
   NEXT_Q after them Q-155-50.
