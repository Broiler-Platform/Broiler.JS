######## fixed
RB-1b fixer stage finished: every finding was checked, 17 held and were fixed, 1 needed no change (the probes nit about the format-check copy). The confined self-test passed 469, failed 0. I drafted no new owner question.

**Outcomes, answers-fidelity review**
1. 92a's warning stop was missing (also v13-regress blocking): **fixed**. `check-step-v13.py warnings` now compares each step's `build-warnings.txt` with the reference's same step. Line and column are ignored, so a warning on a moved line is the same warning. A warning the reference lacks writes a WARNSTOP line, a last `SUMMARY ... rc=10` and `check-step.rc` 10. `run-step-v13.sh` calls it at every step outside the reference, before step c's timing rule. Spec 1.2 item 4, N-8, new N-27 and section 9 are rewritten. Self-test cases 6v and 16v cover it.
2. Two Q-155-57s: **fixed**. v13's OWNER-QUESTIONS and spec section 9 now name Q-155-57 as drafted by RB-1b, not asked. NEXT_Q is Q-155-58 and the conditional questions take numbers from Q-155-58.
3. 99a at the reference: **fixed**. Spec 2.6 item 3 and section 3 now state, labelled as the session's reading, that a B-1 probe DIFF at the reference is recorded, not a STOP. Reference mode at step d now writes REFDIFF, REFERENCE-B1PROBES and FLAG lines (self-test 6u). design-1-1c cites this, and the conditional question carries the reading to the owner.
4. Merge id rc 91 against rc 2: **fixed**. `docs_hops` returns 2 for that hash failure and run-step maps it to 91. Self-test 19o now expects 91.
5. `docs_hops` reach (also v13-regress should-fix): **fixed**. Hops are allowed only for commits 3a and 3b (`DOCS_HOP_IDS`). A hop that changes a step input is refused (`STEP_INPUT_PATHS`); main 18345e2b changes none of these paths. Self-test 19p and 19q cover it.
6. 1b and 1c in the id lists: **fixed**. `MERGE_BEFORE_IDS="1 1a 2"`. A `commit-id.txt` naming 1b or 1c is refused with rc 2 (`NOT_MADE_IDS`, self-test 16x).
7. Records cited at 50d2412b: **fixed by citation**. Backup commit 132d34cf holds exactly that blob; I checked it from the scratch clone's loose objects without git. Nothing was pushed (no network).
8. Snippets cover commits 1 and 2 only: **fixed**. The session response, design-1-1c 8.1 and design-2 now require RB-2b's and RB-2c's probes and snippets to be merged into the one set before it is hashed for RB-4, or a record that 3a and 3b add none.
9. Q-155-57 recommendation departing from 95a: **fixed** with probes finding 3 below.

**Outcomes, probes review**
1. Snippet row `fk-closure-in-default` (FF4's shape): **fixed**. The row is dropped and the snippets were regenerated with node v22 (71 rows). Making it DIAG would not have been enough, because step d hashes each snippet's whole output. I checked every other row against FF4, FF5, NE1, DE3/V046 and EE1 and found no other hit.
2. Step-c message `glob:*SyntaxError*` would never match: **fixed**. Read from code at 783e5759, the failure reaches the test as a JSException whose message is only the error text, with no "SyntaxError" in it. The list's message is now `glob:*'super' keyword unexpected here*`, EE0075's text, which only the bridge renders. v13 pins it as `STEPC_ADMIT_MSG` and requires the list to match it exactly (self-test 6t, 6t2, 16). The dated text states this as the session's reading. This is from reading code, not from a run; if the real message has another shape, commit 1's step c stops, which is the safe side.
3. Q-155-57's heritage source and recommendation: **fixed**. Node v22 refuses the static form test262 pins and accepts only the eval form. The probes are regrouped: one pinned by test262 (parameter initialiser), two from answer 32's merged words (the arrow probes), three from the specification's text. The recommended option is now "Add the pinned one", which keeps 95a. The option adding the two arrow probes says they would likely DIFF at the reference and at every commit (BridgeScopes.cs L29, an inference). `manifest-held.tsv`'s "expected from" column mirrors this.
4. Numbering: **fixed**, as answers-fidelity finding 2.
5. Window-1 dated text: **fixed**. The Written paragraph now says the text was fixed after answers 91a to 99a were given and seen.
6. Step-c dated text labels and citations: **fixed**. The 98a clause is quoted exactly and labelled, item 3's sentence is labelled, and the records are cited as `132d34cf:` paths.
7. V046-kind probes: **fixed**. design-1-1c 8.1 step d names the three probes plus `msg-ea0007-indirect-let`. The conditional question now fires on a probe "that commit 1's design does not move".
8. Indirect twins: **fixed** by recording the partial coverage as a departure in decision 9.
9. Format-check copy differs in a comment: **no change needed**; a note is added at `b1probes/work/sim/NOTE.txt`.

**Outcomes, v13-regress review**
1. The warning stop (blocking): **fixed**, as answers-fidelity finding 1.
2. RB-4's inputs checked only after the fact: **fixed**. `prestart-v13.sh` now refuses (91) any `ref-*` launch before the lock unless `B1_PROBES`, `B1_SNIPPETS`, `B1_DEV_SNIPPETS` when set, and the step-c list are in the cont list and of their form. Self-test 16s covers this; 16t and 16u cover sets listed too late.
3. No probe reading at reference step d: **fixed**, as answers-fidelity finding 3.
4. `docs_hops` path guard: **fixed**, as answers-fidelity finding 5.
5. Numbering: **fixed**, as answers-fidelity finding 2.
6. 1b and 1c in the id lists: **fixed**, as answers-fidelity finding 6.
7. Stale `verify/` snapshot: **fixed**. `v13/verify/README.txt` labels it as an earlier verifier's snapshot.

**Self-test**
- Run confined under `v13/selftest/fixer-rb1b/`, built with `work/rb1b-harness/mk.sh`, with placeholder trailers written at run time and removed afterwards.
- Result: **469 passed, 0 failed**. SELFTEST-LIST start and end both OK at list sum 6ccdbdcc90f97ed53d761360061dfcc1921cb7dad7d5e422097e34ac1092432c (24 files).
- Compared with RB-1b's 431, no case was dropped; only the 19o and 6t2 message-pattern cases were renamed.
- The transcript is kept at `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/work/rb1b-fix-harness/harness.out` (sha256 587ae367…). The `v13/selftest/` folder is removed.

**Housekeeping**
- Pre-fix copies are under each package's `work/pre-fix-rb1b/`. Edit scripts are in `v13/work/rb1b-fix-edit/` and `rb2a/work/edit-rb1b-fix-*.py`.
- Both `review-rb1b-*` folders are removed.
- The hygiene grep of every changed file found no model identifier and no e-mail address.

**Final sums**
| File | SHA-256 |
|---|---|
| `v13/MANIFEST.sha256` (42 entries) | 8b4bddb28c7df17539f4e3a18e00264672813abc0a43b24e71b4236308e2924d |
| `rb2a/MANIFEST.sha256` (9 entries) | 30bb89e4baecc9a601de3240b3642c025da6a403557fc77830ce5b36e1e93de4 |
| `b1probes/MANIFEST.sha256` (41 entries, `work/pre-fix-rb1b` left out) | b194cf2115af5f236f75122aeb8373d96ca1d699301247f50656b2239c7c0e4f |
| `b1probes/SHA256SUMS` | 5c83905df6dfeaa7dcecd5657bc70e5477ad8e437bb45cfc736cf3afc47d7d32 |
| `rb2a/dated-2026-12-11-commit1-stepc/SHA256SUMS` | 32b5482ea72da66a5858fe1a545d0c2570de25ac32ab254dbb1b1cd5d5e616aa |
| `spec-v13.md` | 2369037e76df8713df1dfe3f9b07618891631251f06422bc8c2290113f1a757a |
| step-c dated text (`.md`) | b97e8787577c542fbdabee58ce09f085b64a2e268a447456cf08dfa36518759b |
| step-c list (`.tsv`) | 2489a7e7acdbe44d8f1e3751f140261dfd0d4cde924e3697281718896b4b673d |
| `snippets-1-2/MANIFEST.sha256` | 502dda701689ff40a28673b27e78bdda2e219091b97ea552468c83e7fcd4a54a |
| `probes/MANIFEST.sha256` | 56d4488807d34db8a4de03c6645849f270f6149a224a0d749d38eee3deb2c8c2 (unchanged) |
| `held-q155-57/manifest-held.tsv` | 382e7f250185f8c24e653b4928486cd335a094e0e7ae27afcf0d844d6946eb87 |

The probe set itself is unchanged: `probes-b1.js` is 8ee621cc…, `expected.tsv` 2d284333… and `manifest.tsv` a5ef81c0….

**Owner questions:** none new. Q-155-57 (RB-1b's draft) was revised and is still not asked; NEXT_Q is Q-155-58.

######## verify
{
 "ok": true,
 "checks": [
  {
   "name": "91a (one lock)",
   "pass": true,
   "result": "config-v13.sh L145-146 records 91a. run-v13.sh L21-24 takes an exclusive flock on $LOGS/gate.lock before the gate. cleanup-v13.sh L46, commit-candidate-v13.sh L50 and merge-v13.sh L63 take the same lock with flock -n. No s2-gate path remains in scripts/. Spec 4.2 quotes the 91a record exactly."
  },
  {
   "name": "92a (recorded order; warning stop; 1b/1c not made)",
   "pass": true,
   "result": "check-step-v13.py L920-962 (cmd_warnings): (line,col) positions are removed; a warning the reference lacks writes WARNSTOP, a last SUMMARY rc=10 and check-step.rc 10; the reference's file is checked at its hashes. run-step-v13.sh L506-517 calls it outside the reference, before the timing rule; dev steps exit earlier at L486. Every step builds (L236-243). run-step L85 refuses NOT_MADE_IDS with rc 2. config L76 sets MERGE_BEFORE_IDS=\"1 1a 2\" and L87 NOT_MADE_IDS=\"1b 1c\". design-1-1c L172 (no second Eval overload) and section 6.1 (1b and 1c not made, with reasons) agree."
  },
  {
   "name": "93a (one-row step-c admission at commit 1)",
   "pass": true,
   "result": "config L134-143 sets STEPC_ADMIT_COMMIT=1, the key and STEPC_ADMIT_MSG. check-step L560-612 (read_stepc_list/stepc_reading) requires exactly one row, commit 1, step c, Passed->Failed and the exact message glob; at another commit it stops. L747-753 apply it. run-step L417-430 requires the list at commit 1, HASHCHECK OK, and listed by RB-4's first HELD. prestart L102-105 checks it before the reference lock. The .tsv has a header and exactly one row. The code reading holds at 783e5759 (read-only git show): BridgeMessages.cs L94-96 is the only source of \"'super' keyword unexpected here\"; CoreScript.cs L109-111, CoreScriptCoreExtensions.cs L21-22 and JSException.cs L54-69 are as cited."
  },
  {
   "name": "94a (snippets at step d)",
   "pass": true,
   "result": "config SNIPPETS_RULE=dev-and-d. run-step L431-434 requires B1_SNIPPETS at step d. check-step L728 skips snippet rows only under dev-only, so under dev-and-d they are compared like any row. prestart L100 requires the set before RB-4."
  },
  {
   "name": "95a (new K14/dynfn probes, merged words only)",
   "pass": true,
   "result": "prestart L94-98 keeps the at-least-one dynfn- rule; the set has 9 dynfn- probes. My rerun of a copy of window1-check.py on the current files (after the fixer's 11:30 changes; output in verify-rb1b/w1) found 0 hits over 13 files, with the same 231-token name set. Q-155-57's recommended option ('Add the pinned one') keeps 95a. The test262@ccaac100 pins were checked: the parameter-initialiser file asserts SyntaxError, and the heritage file pins only the static form, which node v22 refuses (checked with vm.runInThisContext)."
  },
  {
   "name": "96a (routes outside the compiler folder)",
   "pass": true,
   "result": "No v13 change is needed: the path guard reads each commit's declared list (spec 9). design-1-1c L172 lists the JSContext.cs members (CompileDirectEvalCodeAt, EvaluateIndirectEvalCode)."
  },
  {
   "name": "97a (base 783e5759, merge after 2, 12-08 absent before the merge)",
   "pass": true,
   "result": "config L62-87: WORK_BASE_RULE=ref-783e5759, MERGE_RULE=after-commit-2, MERGE_MAIN=18345e2b, DOCS_HOP_IDS=\"3a 3b\", STEP_INPUT_PATHS. run-step L100-101 requires the first commit's parent to be WORK_BASE. lib-v13.sh freeze_at allows the 12-08 file to be absent only at REF_BASE, or before the merge at MERGE_BEFORE_IDS, on a branch based at REF_BASE that does not contain MERGE_MAIN. docs_hops limits hops to 3a/3b, refuses a hop that changes a step input, and returns 2 on a merge-id hash failure, which run-step maps to 91. merge-v13.sh exists with its checks. Read-only git confirms 783e5759..18345e2b changes 0 paths outside docs/ and none of STEP_INPUT_PATHS, and the 12-08 file is absent at 783e5759 and at ba2023f7 on main."
  },
  {
   "name": "98a (admitted and predicted, allow file against the previous commit)",
   "pass": true,
   "result": "config PREV_RULE=admitted-and-predicted. check-step L855-873 (prev_judge): a NOTE only when the move is admitted against the reference AND an allow-file row names it with both answers; otherwise a STOP. run-step L139-147 requires A3_ALLOW at HASHCHECK OK, of its form, and listed by the commit's first launch; L444 passes --prev-rule."
  },
  {
   "name": "99a (B-1 probes against their manifest)",
   "pass": true,
   "result": "config B1PROBE_RULE=manifest. check-step L762-787: DIFF is a STOP, an unread probe row is a STOP, and moves are recorded as INFO, not judged by the list. At the reference, L700-711 write REFDIFF, REFERENCE-B1PROBES and FLAG; spec 2.6 item 3 labels this as the session's reading, and a conditional question is drafted."
  },
  {
   "name": "Confined self-test (copy approach)",
   "pass": true,
   "result": "Harness built by v13/verify-rb1b/mk.sh (copy of selftest-v13.sh pointed at the real scripts). Root under v13/selftest/verify-rb1b/, as config-v13.sh requires; TMPDIR under it. Fake-shaped trailers were written with printf and removed after the run. Result: 469 passed, 0 failed, rc 0 (11:38:02Z-11:39:24Z). SELFTEST-LIST start and end OK at 6ccdbdcc90f97ed53d761360061dfcc1921cb7dad7d5e422097e34ac1092432c (24 files). The case list is identical to the fixer's transcript apart from run-dependent hashes; 6t, 6t2, 6u, 6v, 14e-14g, 16s-16x and 19o-19q all pass. The run folder v13/selftest was removed afterwards. Transcript: /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/verify-rb1b/harness.out (sha256 da51e318...)."
  },
  {
   "name": "Probes and snippets re-run with node v22.23.5",
   "pass": true,
   "result": "probes-b1.js was run one process per tt line (bundle prelude/epilogue, identical to 18345e2b's) through oracle-b1.js: 78/78 equal expected.tsv, and manifest.tsv's expected column equals expected.tsv for all 78. Held set: node's 6 answers equal those recorded in manifest-held.tsv's 'expected from' column. Snippets: 4 files, 71 rows, 0 mismatches; outputs are byte-equal to work/snippet-node-outputs; fk-closure-in-default is absent. Outputs are in verify-rb1b/probes and verify-rb1b/snippets."
  },
  {
   "name": "No window-1 name or text reused",
   "pass": true,
   "result": "Rerun on current files: SUMMARY window-1 hits=0 (verify-rb1b/w1/window1-check.out)."
  },
  {
   "name": "Dated texts: house form, byte-exact quotes",
   "pass": true,
   "result": "Both texts follow the merged 2026-12-04b skeleton: H1 'Bundle SJL-15-001's ...', Written, Owner/Reviewer, When fixed, Whose decision, What this file is, then sections Why, What changed, What it does not admit, How it reads, What it decides. Quote blocks: step-c text 5 of 5 byte-exact (records 132d34cf = 50d2412b blob L927/L932/L933; merged 12-04b L52 and L226-235). Window-1 text 7 of 7 exact against the 3beedd4f blobs (read with Python zlib from the clone's loose objects) and merged files. Inline citations hold: decision-rule.md:81-83, L930 heading time 10:26:56Z, the 98a clause. The window-1 Written paragraph states the text was fixed after 91a-99a were given and seen."
  },
  {
   "name": "Numbering / owner-reserved",
   "pass": true,
   "result": "Q-155-57 is drafted by RB-1b, not asked, not decided. NEXT_Q is Q-155-58 consistently in OWNER-QUESTIONS-v13.md L11-13 and L30, spec L7-9 and section 9, SESSION-RESPONSE L270, and design-1-1c L643-645. Conditional questions are unnumbered until they fire."
  },
  {
   "name": "Hygiene",
   "pass": true,
   "result": "MODEL_RE over v13, rb2a and b1probes (text and binary) hits only three files from earlier stages, before RB-1b (08:04, 08:52, 09:23): planted fake shapes in pre-fix selftest copies and the RB-1 fixer's m3.txt fixture, which RB-1's verifier already classed as planted fixtures. There are none in files RB-1b or its fixer wrote, and none in my folder. The user's global git e-mail address appears nowhere (compared by exact string, never printed). The e-mail-shaped hits are the test262 copy's author headers and self-test example.invalid placeholders."
  },
  {
   "name": "MANIFESTs -c",
   "pass": true,
   "result": "v13 (42), rb2a (9), b1probes (41), b1probes/probes, b1probes/snippets-1-2, b1probes/SHA256SUMS and the step-c SHA256SUMS all check. Every sum the fixer reported matches: 8b4bddb2..., 30bb89e4..., b194cf21..., 5c83905d..., 32b5482e..., spec 2369037e..., step-c .md b97e8787... and .tsv 2489a7e7..., snippets 502dda70..., probes 56d44888..., manifest-held 382e7f25..., probes-b1.js 8ee621cc..., expected 2d284333..., manifest.tsv a5ef81c0...)."
  },
  {
   "name": "Nothing written outside the allowed folders",
   "pass": true,
   "result": "Since RB-1b's launch, outside v13, rb2a and b1probes, new files exist only in s155/rb2b (the parallel RB-2b stage, still writing at 11:42). Two directory mtimes changed with no file changed: scratchpad/bk/.git (10:56) and the scratchpad root (11:26). With RB-2b running concurrently, neither can be pinned on RB-1b's fixer, and no file at the scratchpad root is newer than 10:29. The bk objects and refs are unchanged since 10:29. My own writes are only under v13/verify-rb1b/ plus the temporary v13/selftest/ (removed)."
  },
  {
   "name": "Repos unchanged",
   "pass": true,
   "result": "Broiler.JS: main at 18345e2b, empty status, last reflog 05:26Z, no new objects. Broiler.VM: claude/busy-lamport-m3yprr at 731c0afc, empty status, last reflog 05:25Z, no new objects."
  }
 ],
 "problems": [
  "Not a defect of this stage. RB-2b's parallel package (s155/rb2b/*.md) labels its own drafted question 'Q-155-57+ (RB-2b, provisional number)'. RB-1b now holds Q-155-57, so RB-2b's question must take Q-155-58 or later when the session numbers it.",
  "Disclosure (my own departure): to confirm the 132d34cf records blob, I ran three read-only git commands in the scratch clone /tmp/claude-0/s/800530948112/scratchpad/bk (cat-file -t, rev-parse, hash-object without -w). The task allowed read-only git only in the two repositories. No object, ref or index there changed (objects dir mtime still 10:29, .git mtime still 10:56). Every later read of the clone used Python zlib on the loose objects."
 ],
 "owner_questions": []
}