EDITS = [
# header note on the fixer's revision
(r'''Points the session settles under the standing direction are marked **[S]** with the alternative not taken; they become
session decisions only when the session records them.''',
 r'''Points the session settles under the standing direction are marked **[S]** with the alternative not taken; they become
session decisions only when the session records them.

*Revised the same day by RB-1's fixer on the three reviews (rule fidelity, gate and safety, hash and records), before
anything ran; the pre-fix text is kept as `work/pre-fix/spec-v13.md`. The owner questions are drafted in
`OWNER-QUESTIONS-v13.md` (Q-155-48 to Q-155-51 and the conditional ones); section 9 points there.*'''),
# 1.2 item 2: the manifest
(r'''   archive is the whole commit, `docs/` included [VM-REF same file L54-66; MERGED JS@18345e2b
   decision-rule-revised-2026-12-04b.md L8-9 "each from a clean `git archive`"]. `archive.txt` records commit, mode,
   command, time, `du -sm` and the archsize line.''',
 r'''   archive is the whole commit, `docs/` included [VM-REF same file L54-66; MERGED JS@18345e2b
   decision-rule-revised-2026-12-04b.md L8-9 "each from a clean `git archive`"]. `archive.txt` records commit, mode,
   command, time, `du -sm` and the archsize line. At steps a and b the archive's `conformance/parse/corpus.manifest` must
   be at its pinned sha256 (0.3), else exit 91 ("the manifest digest" is unmoved, [MERGED ... predeclared.md L114-115]).'''),
# 1.2 item 5: 12-08 absent at the reference; items 7-8 new
(r'''5. **Freeze re-read**: the five frozen blobs and the Frontend freeze of 0.3 at the commit under test; any change is
   exit 91 and a stop [RECOVERED report L22-24, L163].''',
 r'''5. **Freeze re-read**: the five frozen blobs and the Frontend freeze of 0.3 at the commit under test; any change is
   exit 91 and a stop [RECOVERED report L22-24, L163]. The 12-08 dated file is absent at `783e5759` (filed later), so
   at the reference alone it is read as "absent at the reference" [NEW v13: checked 2026-12-11 by `git ls-tree`].'''),
(r'''6. **Machine record** before and after the step (`machine-before.txt`, `machine-after.txt`: time, `/proc/loadavg`,
   nproc, sdk version, OS, `df -m /home/user` and `/dev/shm`, matching processes) [VM-REF
   docs/evidence/sjl-15-001/first-takings/after/gate/w17-after.machine.txt].''',
 r'''6. **Machine record** before and after the step (`machine-before.txt`, `machine-after.txt`: time, `/proc/loadavg`,
   nproc, sdk version, OS, `df -m /home/user` and `/dev/shm`, matching processes) [VM-REF
   docs/evidence/sjl-15-001/first-takings/after/gate/w17-after.machine.txt].
7. **The commit's id** [NEW v13]: outside the reference and the development checks, the commit folder's
   `commit-id.txt` (one line, `<brief id> TAB <commit40>`, written and cont-listed before the commit's first gated step)
   must HASHCHECK OK and name the commit under test; it alone gives answer 90a's scope (2.5). `B1_COMMIT_ID`, if set,
   must equal it (a free variable left from an earlier launch can no longer widen 90a). Refused: rc 2 or 91.
8. **The previous commit's folders** [NEW v13]: `A3_PREV` is resolved with `realpath -m` and must lie under `$S`. Outside
   the reference, every folder the check will read (`$REF/<step>`, the previous commit's `<step>` by its label map, and
   for step b both `a` folders) must name in `archive.txt` the commit it belongs to (`783e5759` for `$REF`; the commit's
   parent for the previous commit's) and check at its `hashes.txt`. With `A3_PREV=ref` the commit's parent must be the
   work branch base `18345e2b`. The previous commit's `label-map.txt` must check at its `label-map.sha256` and HASHCHECK
   OK; `A3_PREV_LABEL` and `A3_A_LABEL`, if set, must equal its rows. Refused: rc 2 or 91.
9. **Folders that must not exist** [NEW v13]: `<out>` must be empty (bar `logs/`), and `<out>-35c`, `$BUILD/<label>`
   and (steps a, b, e) `$SUITE` absent, all checked before the archive (rc 2 or 3); launch and prestart check them too.'''),
# 1.3 B1_COMMIT_ID, A3_ALLOW, A3_PREV_LABEL
(r'''| `A3_PREV_LABEL` | this step's label inside `A3_PREV`, read from the previous commit's label map (`c` or `c-35c` for step c) | [RECOVERED report L145, L291 "A3_PREV_LABEL follows 3a's map"] |''',
 r'''| `A3_PREV_LABEL` | this step's label inside `A3_PREV`, read from the previous commit's label map (`c` or `c-35c` for step c); the label map decides, and a value that differs from its row is refused (1.2 item 8) | [RECOVERED report L145, L291 "A3_PREV_LABEL follows 3a's map"] |'''),
(r'''| `A3_ALLOW` | absolute path of this commit's allow file (section 2.2), logged in full with its sha256 in the prestart log; unset means "no allow file" | [RECOVERED report L109, L291 "A3_ALLOW given in full as an absolute path"] |''',
 r'''| `A3_ALLOW` | absolute path of this commit's allow file (section 2.2), logged in full with its sha256 in the prestart log; HASHCHECKed at prestart and at the step (91), and proved listed in a cont list recorded by the commit's first launch (6.3); unset means "no allow file" | [RECOVERED report L109, L291 "A3_ALLOW given in full as an absolute path"]; checks [NEW v13] |'''),
(r'''| `B1_PROBES` | the folder of the new B-1 probes (89a) with its manifest | [NEW v13]: under 89a the probe population is new (section 2.6) |''',
 r'''| `B1_PROBES` | the folder of the new B-1 probes (89a) with its manifest | [NEW v13]: under 89a the probe population is new (section 2.6) |
| `B1_COMMIT_ID` | optional; if set, must equal the commit folder's `commit-id.txt` id (1.2 item 7), which alone gives 90a's scope | [NEW v13] |'''),
# 1.4 hashes by wrap
(r'''`archive.txt`, `suite.log` (a, b, e), `build.log.gz`, `build-warnings.txt`, the step's outputs (below),
`check-step.txt`, `check-step.rc`, `logs/` (`disk.log`, `watchdog.txt`, `<step>.out.txt`, `<step>.err.txt`,
`<step>.exit.txt`, `machine-before.txt`, `machine-after.txt`), and `hashes.txt` (`sha256sum` of every file in the folder
but itself, written last) [RECOVERED report L92 "Disk figures come from each step's logs/disk.log and
logs/watchdog.txt", L157 "check-step.rc is 10"; L543-545 "sha256sum -c hashes.txt in ... every b1/c3b2 step folder"].''',
 r'''`archive.txt`, `suite.log` (a, b, e), `build.log.gz`, `build-warnings.txt`, the step's outputs (below),
`check-step.txt`, `check-step.rc`, `logs/` (`disk.log`, `watchdog.txt`, `gate-lines.txt`, `<label>.out.txt`,
`<label>.err.txt`, `<label>.exit.txt`, `machine-before.txt`, `machine-after.txt`), and `hashes.txt` (`sha256sum` of every
file in the folder but itself, written last) [RECOVERED report L92 "Disk figures come from each step's logs/disk.log and
logs/watchdog.txt", L157 "check-step.rc is 10"; L543-545 "sha256sum -c hashes.txt in ... every b1/c3b2 step folder"].
"Written last" means by the folder's last writer: `wrap-v13.sh` writes `hashes.txt` after `run-step-v13.sh` has exited
and after its own `disk.log` sample, `watchdog.txt` and exit file, so every figure the report quotes is covered
[NEW v13: the reviewed draft hashed in `run-step`, before `wrap`'s last writes, and every folder would have failed its
`sha256sum -c`]. A 35c folder (`<out>-35c`) gets a copy of `archive.txt` and its own `hashes.txt` from `run-step`.'''),
# 1.5 rc
(r'''| 3, 5, 7 | archive floor refused / build failed twice / script check failed (VM window meanings, kept) | [VM-REF lib-w2.sh L59, L122; wrap-w2.sh L11] |''',
 r'''| 3, 5, 7 | a folder that must not exist exists, or the archive failed (the floors are 88, 4.7) / build failed twice / script check failed | [VM-REF lib-w2.sh L59, L122; wrap-w2.sh L11]; 3's floor meaning moved to 88 [NEW v13] |
| 2, 4, 6 | usage or a refused input / check-step could not compare / a run failure after its one 35c rerun, or a build that passed only at its 35c second build (a stop to the owner either way) | [NEW v13]; 6 from 35c [MERGED VM@731c0afc README L1350-1355] |'''),
# 2.1: e status only, INFO, b1 probes
(r'''- **rc** 10 if any STOP, else 0; written to `check-step.rc` [RECOVERED report L157].''',
 r'''- **INFO lines** [NEW v13] record what is read but not judged, never counted as NOTE or STOP: a step-e failure message
  that moved with the status unchanged (2.7), each B-1 probe's MATCH/DIFF (2.6).
- **rc** 10 if any STOP, else 0; written to `check-step.rc` [RECOVERED report L157].'''),
# 2.2 label map overlay, allow checks, commit-id
(r'''by absolute path as `A3_ALLOW`, frozen [RECOVERED report L109; RECORDS §7 82a "the frozen allow file"; RECORDS §3 79a
  "The session writes 3b's allow file with the same four rows against 3a"]. Whether a design-predicted allow file is
  the rule at all is Q-155-48.''',
 r'''by absolute path as `A3_ALLOW`, frozen [RECOVERED report L109; RECORDS §7 82a "the frozen allow file"; RECORDS §3 79a
  "The session writes 3b's allow file with the same four rows against 3a"]. Whether a design-predicted allow file is
  the rule at all is Q-155-48. Checked [NEW v13]: HASHCHECK at prestart and at the step; "written before the commit's
  first gated step" proved from `cont-recorded.txt` (a recorded cont list, at or before the commit's first `start`
  line in `launch-events.log`, covers its listing; 6.3), not from the batch header's text; commit-candidate requires
  every step under the same allow-file sum, and the file still at it.'''),
(r'''- **Label map** (`b1/<c>/label-map.txt`, written at commit, hashed): `<step>\t<label taken>`; step c maps to `c` or, when
  90a's case arises, `c-35c` [TRANSCRIPT L47 "label map c -> c-35c"; RECORDS "Records after the loss" 90a]. The next
  commit's `A3_PREV_LABEL` values come only from this file [RECOVERED report L291].''',
 r'''- **Label map** (`b1/<c>/label-map.txt`, written at commit before the fast-forward, hashed into `label-map.sha256`, and
  listed by the session in the cont list before the next commit's first step): `<step>\t<label taken>`; step c maps to
  `c` or, when 90a's case arises, `c-35c` [TRANSCRIPT L47 "label map c -> c-35c"; RECORDS "Records after the loss" 90a].
  The next commit's labels come only from this file [RECOVERED report L291]; `A3_PREV_LABEL` is a check of it.
  **What `c-35c` holds** [NEW v13]: 90a's "its label map taking the passing rerun" replaces the timing answer, not the
  step's population, so `c-35c/rows.tsv` is the first taking's rows with the rerun's rows overlaid (the whole
  population), and `c-35c/rerun-rows.tsv` the rerun alone; the next commit's step c compares with the overlaid rows.
  (The reviewed draft wrote the rerun's one row as `rows.tsv`, so the next commit would have read every other test as
  absent and stopped.)
- **Commit id** (`b1/<c>/commit-id.txt`, 1.2 item 7) [NEW v13].'''),
# 2.3 step a: citation and narrowed admissions
(r'''- **check-step**: against `$REF/a` and `$A3_PREV/$A3_PREV_LABEL`; listed moves are part C's (`predeclared.md` §3,
  `part-c-p-moves.tsv`, addenda 12-04b items 1-2 (EE0162 four variants), 12-05 item 1 (`J000072`, `J001979` at K),
  12-08's two rows) [MERGED ... predeclared.md L56-L133; decision-rule-revised-2026-12-05.md L108-114]. Also runs''',
 r'''- **check-step**: against `$REF/a` and the previous commit's `a`; listed moves are part C's (`predeclared.md` §3,
  `part-c-p-moves.tsv`, addendum 12-04b item 2 (EE0162 four variants), 12-05 item 1 (`J000072`, `J001979` at K),
  12-08's two rows) [MERGED ... predeclared.md L56-L133; decision-rule-revised-2026-12-04b.md L149; -2026-12-05.md
  L108-114]. Step a reads outcomes only, so it admits by key: a P move of a `part-c-p-moves.tsv` line, a K move
  accepted or crashed to refused, and a refusal whose message moved (class M), each for the strict, sloppy and module
  variants only (no raw or json variant moves, §3.5); the row of each such move is held to the list at step b (2.4).
  Also runs'''),
# 2.4: citation and row check, per-entry codes
(r'''  (4) `dotnet test` of the closure-sensitive classes: the 19 classes of `inputs/closure-suites.txt` (blob 8a8cf6c7)
  plus `DirectEvalStrictnessAndHeritageTests` (PR-155-15), by `--filter` on their fully qualified names, in each
  project they live in, `--logger trx` [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L12-13; MERGED
  JS@18345e2b docs/evidence/sjl-15-001/tools/part-c/README.md L1-L22; classify_c.py L98; SharedLibraries.md L5058;
  predeclared.md L134-144].''',
 r'''  (4) `dotnet test` of the closure-sensitive classes: the 19 classes of `inputs/closure-suites.txt` (blob 8a8cf6c7)
  plus `DirectEvalStrictnessAndHeritageTests` (PR-155-15), by `--filter` on their fully qualified names, in each
  project they live in, `--logger trx` [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L12-13; MERGED
  JS@18345e2b docs/evidence/sjl-15-001/tools/part-c/README.md L1-L22; classify_c.py L98; SharedLibraries.md L5058;
  predeclared.md L134-144 (part D)].
- **Each entry by its own request's codes** [NEW v13; N-16]: the codes aid writes K and P lines, which differ for a
  module ("Two requests, since the tool's two entry points differ for a module", [MERGED JS@18345e2b
  docs/evidence/sjl-15-001/tools/part-c/codes-aid/Program.cs header]), and `classify_c.py --codes` takes one file keyed
  by input and variant only. So `classify_c.py` runs twice per base: with `codes-P.tsv` (`classify-ref`,
  `classify-prev`: entries P and dump are read from it) and with `codes-K.tsv` (`classify-ref-k`, `classify-prev-k`:
  entry K is read from it). *Not taken:* one run with the P codes for both entries (the draft's `CODES_ENTRY=P`), which
  would read a module's K move by P's request.'''),
(r'''- **check-step**: listed moves are part C's classes by row and part D's rule "every test passes at both commits, none
  deleted" [MERGED ... predeclared.md L134-144]; K6 (FreeNameScanTests) is conditional Q-155-8 [same L144].''',
 r'''- **check-step**: listed moves are part C's classes **by row** [MERGED ... predeclared.md L56-L133 (§3)] and part D's
  rule "every test passes at both commits, none deleted" [MERGED ... predeclared.md L134-144 (§4)]; K6
  (FreeNameScanTests) is conditional Q-155-8 [same L144]. Against the reference, each move `classify_c.py` classifies
  (its `differences.tsv.gz`) is also held to the rows the list names, from the `partc-row` lines `mk-admit-v13.py`
  writes from the hashed list: a P accepted-to-refused move must be a `part-c-p-moves.tsv` line with its first
  diagnostic's row among that line's candidate rows, or one of 12-04b item 2's four variants with row EE0162 ("A P move
  outside these 698 lines, or a first diagnostic outside the line's candidates, is a stop", L69-70); a K accepted-to-
  refused move must be C1 by EE0021, EE0054, EE0138 or EA0008, or T; a K crashed-to-refused move C1 by one of the nine
  "another error" rows (L97-100); class M (message only) is admitted at P and K; any move of a raw or json variant
  stops (L114-115); every other classified move stops. The dump's pass column stays 41c's (§3.4: "every input variant
  accepted at P at both commits"), read by `classify_c.py --rev-pass-absent`; a parser-tree hash move is unclassified
  and stops. Every unclassified row stops unless the 12-05/12-08 J rows admit it by row.'''),
# 2.5: the timing rule rerun, overlay, rerun-incomplete, commit id
(r'''  1. If the **only** STOP of step c is the timing test `['Passed'] -> ['Failed']` ("timing-only"), `run-step-v13.sh`
     reruns that one test once on the **same binaries**, inside the same locked run, into the sibling folder
     `c-35c` (its own trx, `timing.txt`, `check-step.txt`) [TRANSCRIPT L47 "takes its one 35c same-binary rerun";
     RECOVERED c2s-draft L210 "b1/c3b/c-35c/check-step.txt"]. [NEW v13: inside the same lock, so "same binaries" holds
     without keeping a build between launches; PR-31.]
  2. **90a scope** = the redo's commits 1, 1a, 1b, 1c, 2, 3a, 3b (constant `STEPC_90A_COMMITS`, set per launch from the
     brief, logged): **fail then pass** → `STEPC fail-then-pass first=<ratio> (<wideMs>/<baselineMs>) rerun=passed
     (<duration>)` in `check-step.txt`, both takings reported with times and ratio, the stage continues to d and the e
     steps, and the commit's label map takes `c -> c-35c` [RECORDS 90a]; **both fail** → `STEPC both-failed` and the
     launch stops: a stop to the owner at NEXT_Q [RECORDS 90a].''',
 r'''  1. If the **only** STOP of step c is the timing test `['Passed'] -> ['Failed']` ("timing-only"), `run-step-v13.sh`
     reruns that one test once on the **same binaries**, inside the same locked run, into the sibling folder
     `c-35c` (its own trx, `timing.txt`, `check-step.txt`) [TRANSCRIPT L47 "takes its one 35c same-binary rerun";
     RECOVERED c2s-draft L210 "b1/c3b/c-35c/check-step.txt"]. [NEW v13: inside the same lock, so "same binaries" holds
     without keeping a build between launches; PR-31.] The rerun's rows are written overlaid on the first taking's
     (2.2); every stopped key must be answered by the rerun, and for 90a's continue the rerun's `timing.txt` must read
     `outcome=Passed`; otherwise `STEPC rerun-incomplete`, a run failure of the rerun (rc 6), never a pass [NEW v13].
  2. **90a scope** = the redo's commits 1, 1a, 1b, 1c, 2, 3a, 3b (constant `STEPC_90A_COMMITS`; the commit's id is read
     from its folder's hashed `commit-id.txt`, 1.2 item 7, and logged): **fail then pass** → `STEPC fail-then-pass
     first=<ratio> (<wideMs>/<baselineMs>) rerun=passed (<duration>)` in `check-step.txt`, both takings reported with
     times and ratio, the stage continues to d and the e steps, and the commit's label map takes `c -> c-35c`
     [RECORDS 90a]; **both fail** → `STEPC both-failed` and the launch stops: a stop to the owner at NEXT_Q [RECORDS 90a].'''),
# 2.6: B-1 probes, snippets, dynfn
(r'''     information [RECOVERED report L119 "b1 probes: 12 MATCH"]. They are **not** in the hashed list; a move against
     the reference or the previous commit is a STOP like any other (o01-o04 were "toward, outside the list check" in
     v12 [RECOVERED report L155]; how such a toward move is read is the owner's, Q-155-7).''',
 r'''     information [RECOVERED report L119 "b1 probes: 12 MATCH"]. They are **not** in the hashed list. **How a move of
     theirs is read is the owner's: Q-155-50** (unconditional, blocks RB-5a). In v12 they were read against their
     expectations, "toward, outside the list check" [RECOVERED report L155; RECORDS §14 carry-forward 25, "kept,
     applied"]. Until the answer, v13 runs the strict form [NEW v13]: `B1PROBE_RULE=strict`, a move against the
     reference or the previous commit is a STOP like any other (each designed move then comes to the owner as Q-155-7),
     and MATCH/DIFF are INFO lines. *Alternative ready, not taken until answered:* `B1PROBE_RULE=manifest` (Q-155-50's
     recommended option), the B-1 probe rows left out of both comparisons and a DIFF against the manifest a STOP.
  4. **Dynamic functions** [NEW v13]: the 12-04b dated file's item 4 makes "dynamic functions unmoved" the check
     (`SharedSyntaxBridge.CheckDynamicFunction`) [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L210-224], and
     B-1 measured it by window 1's `k04-dynfn` probes, which 89a drops. The B-1 probe manifest must therefore carry at
     least one dynamic-function probe (`Function(...)` forms such as k04's items 8 and 22; probe ids beginning
     `dynfn-`), written and hashed before RB-4 like the rest; without one, step d refuses (91) and the case goes to the
     owner as conditional NEXT_Q (dynamic functions).'''),
(r'''- **Prestart condition (89a's "before any run")**: `run-step-v13.sh d` refuses (rc 91) unless the `B1_PROBES` manifest
  is in the cont list with a batch time earlier than the first `lock ... HELD` line of RB-4 in `gate.log` [NEW v13: makes
  89a's "written and hashed before any run" mechanically checkable].
- **Development snippets** are not run at step d; they run in the development checks (section 5.1) [RECOVERED report
  L111-127].''',
 r'''- **Prestart condition (89a's "before any run")**: `run-step-v13.sh d` refuses (rc 91) unless the `B1_PROBES` manifest
  checks, lists `probes-b1.js` and `expected.tsv`, and was in a cont list recorded (`cont-recorded.txt`, 6.3) at or
  before the first `lock ref-* HELD` line of RB-4 in `gate.log` [NEW v13: makes 89a's "written and hashed before any
  run" mechanically checkable; proved from the recorded list, not from a batch header's text].
- **Development snippets** [S, pending Q-155-51]: not run at step d; they run in the development checks (section 5.1),
  as the lost B-1 ran them [RECOVERED report L111-127]. *Alternative not taken:* snippets also at step d (89a's
  sentence lists them with step d's population). Each snippet set's manifest must pass the same "hashed before any
  run" check as the B-1 probes (before RB-4's first HELD), and only the files its manifest names are run (an unnamed
  `.js` file is refused, 91). Q-155-51 asks the owner how 89a's "snippets" reads.'''),
# 2.7: status only, infrastructure
(r'''- **Rows**: (path, variant) → status (`passed`, `failed`, `skipped`, `timedOut`) and the failure message.''',
 r'''- **Rows**: (path, variant) → status (`passed`, `failed`, `skipped`, `timedOut`); the failure message is kept beside
  the status and never compared: a message that moved with the status unchanged is an INFO line [NEW v13: the reviewed
  draft made it a STOP by default, with a session switch; the lost B-1 counted status moves only, "32 STOP lines" at
  e-annexb = 16 against the reference + 16 against 3a, RECOVERED report L155-157].'''),
(r'''  its direction (Q-155-7) [RECOVERED c2s-draft L137-140 decision 9]. A runner failure (exit ≠ 0 with no complete
  summary, or `ok` false for a reason other than test verdicts) is a run failure: 35c rerun once on the same binaries
  into `<label>-35c`, then a stop to the owner [MERGED VM@731c0afc README L1350-1355; RECOVERED report L204]. This is the
  v13 note "the e-step 35c warnings reference" as v13 reads it (section 8, N-8).''',
 r'''  its direction (Q-155-7) [RECOVERED c2s-draft L137-140 decision 9]. A runner failure (exit ≠ 0 with no complete
  summary, or `ok` false for a reason other than test verdicts) is a run failure: 35c rerun once on the same binaries
  into `<label>-35c`, then a stop to the owner [MERGED VM@731c0afc README L1350-1355; RECOVERED report L204]. A result
  `run_test262.py` marks `"infrastructure": true` (its `_infrastructure_failure_result`, status `failed`, reason
  "infrastructure error (...)", [MERGED JS@18345e2b scripts/compliance/run_test262.py L2481-2497]) is such a run
  failure, not a test verdict [NEW v13]. This is the v13 note "the e-step 35c warnings reference" as v13 reads it
  (section 8, N-8).'''),
# 3: reference mode stops, check-ref retag, PR-155-18
(r'''  clean `git archive` of `783e57592d09ac4410a169de6300fb8b7c9e7400`, into `$REF/<label>` [MERGED JS@18345e2b
  decision-rule-revised-2026-12-04b.md L3-14; REPLAN §7 RB-4, §10 point 5]. `A3_PREV` is unset; check-step runs in
  "reference mode": no comparison, only the row extraction and the population counts (2.7), written as `check-step.txt`
  with `REFERENCE <step> rows=<n> ...` and rc 0.''',
 r'''  clean `git archive` of `783e57592d09ac4410a169de6300fb8b7c9e7400`, into `$REF/<step>` (launch labels `ref-<step>`)
  [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L3-14; REPLAN §7 RB-4, §10 point 5]. `A3_PREV` is unset;
  check-step runs in "reference mode": no comparison, only the row extraction and the population counts (2.7), written
  as `check-step.txt` with `REFERENCE <step> rows=<n> ...` and rc 0.
- **A test that does not pass at the reference** (step b's part D classes or any step-c test, the timing test
  included) is not taken silently as the reference answer [NEW v13; 88a: "where it would govern, the merged 35c
  ('rerun once, then ask') applies and the case comes to the owner"; 90a covers the redo's commits only]: check-step
  writes `REFSTOP` lines and rc 10; `run-step-v13.sh` reruns those tests once on the same binaries into `$REF/<step>-35c`
  (rows overlaid as in 2.2), writes `REFERENCE-35C`, and RB-4 stops to the owner (conditional NEXT_Q, reference step b
  or c, `OWNER-QUESTIONS-v13.md`).'''),
(r'''- **Reference checks against merged facts** [NEW v13]: `check-ref-v13.py` confirms answers the merged dated files state
  "at `783e5759`": the four EE0162 variants accepted at P (12-04b item 1); `J000072`/`J001979` refused at K with the
  stated type and message (12-05 item 1, 12-08); the three syntax vectors `error: SyntaxError` (12-06 item 1); the 89
  probe answers of `probes/answers.tsv` (blob 8df1d114) for the bundle's probes; the step-e counts of 2.7. Any mismatch
  stops RB-4 (conditional NEXT_Q (reference)): it would mean the redo's reference is not A-2's.''',
 r'''- **Reference checks against merged facts** [NEW v13]: `check-ref-v13.py` confirms answers the merged dated files state
  "at `783e5759`": the four EE0162 variants accepted at P (12-04b item 2); `J000072`/`J001979` refused at K with the
  stated type and message (12-05 item 1, 12-08); the three syntax vectors `error: SyntaxError` (12-06 item 1); the
  step-e counts of 2.7. Any mismatch stops RB-4 (conditional NEXT_Q (reference)): it would mean the redo's reference is
  not A-2's. **For information only** [NEW v13]: the 89 listed probes against `probes/answers.tsv`'s `broiler_js`
  column (blob 8df1d114), INFO MATCH/DIFF, never a mismatch: that column records the answers at `6fda6ca4`, not at
  `783e5759` ("89 probes whose Broiler.JS answer at `6fda6ca4` differs", [MERGED ... predeclared.md L159]). Every
  `rows.tsv` it reads must be at its folder's `hashes.txt`.'''),
(r'''- **Retake** [S]: as A-2's reference had ("A verifier took each step again ... and found the same answers", [MERGED JS@18345e2b
  decision-rule-revised-2026-12-04.md L13-14]), the RB-4 verifier retakes each reference step into `$REF-verify/<label>`
  through the same launcher and compares rows (timing figures excepted); *not taken:* read-only verification (no
  determinism evidence for a reference every commit is compared against).''',
 r'''- **Retake** [S]: as A-2's reference had ("A verifier took each step again ... and found the same answers", [MERGED JS@18345e2b
  decision-rule-revised-2026-12-04.md L13-14]), the RB-4 verifier retakes each reference step into `$REF-verify/<step>`
  (launch labels `refv-<step>`) through the same launcher and compares rows (timing figures excepted); *not taken:*
  read-only verification (no determinism evidence for a reference every commit is compared against). PR-155-18 ("An
  independent verifier retakes each locked run", [MERGED JS@18345e2b SharedLibraries.md L5061]) reaches the bundle's
  locked runs, not B-1's scratch steps ("n/a for scratch steps", loss-inventory, PR-155-18's row); this retake is the
  session's [S] beyond it, and v13 retakes no commit's scratch step.'''),
# 4.1 launch
(r'''- `launch-v13.sh <label> <step> <commit40> <out>`: refuses a short commit id; runs the prestart (4.4); then starts''',
 r'''- `launch-v13.sh <label> <step> <commit40> <out>`: refuses a short commit id, an `<out>` that exists and is not an
  empty folder, an existing `<out>-35c` (and at step c `<commit folder>/c-35c`), and a V13CHECK FAIL of prestart, run,
  wrap or run-step (91) [NEW v13]; runs the prestart (4.4); then starts'''),
(r'''  `run-v13.sh <label> $LOGS ... -- bash wrap-v13.sh <label> bash run-step-v13.sh <step>` detached (`setsid`, its own
  process group, pid recorded) and returns; writes `launch-events.log` lines: `<UTC> start <label> launcher=<pid>
  run=<pid> B1_LIST_SHA256=<sum> pin=ok A3_PREV=... A3_PREV_LABEL=... A3_A_LABEL=... A3_ALLOW=<abs> <sha256>''',
 r'''  `run-v13.sh <label> $LOGS ... -- bash wrap-v13.sh <label> bash run-step-v13.sh <step>` detached (`setsid`, its own
  process group, pid recorded) and returns; writes `launch-events.log` lines: `<UTC> start <label> launcher=<pid>
  run=<pid> B1_LIST_SHA256=<sum> pin=<the PIN-CHECK rc prestart saw> A3_PREV=... A3_PREV_LABEL=... A3_A_LABEL=... A3_ALLOW=<abs> <sha256>'''),
# 4.2 STALL
(r'''  [VM-REF the gate.log files above: WAIT at load1 1.08-3.68, PASS at 0.86-1.00, checks counting 10-s polls (c-e: 82 s,
  checks=8)]; **gate waits are counted from `gate.log` only** (HELD to PASS) [RECORDS §9 (ix); RECOVERED report
  L419-427].''',
 r'''  [VM-REF the gate.log files above: WAIT at load1 1.08-3.68, PASS at 0.86-1.00, checks counting 10-s polls (c-e: 82 s,
  checks=8)]; **gate waits are counted from `gate.log` only** (HELD to PASS) [RECORDS §9 (ix); RECOVERED report
  L419-427]. The gate has no ceiling; after `GATE_STALL_S` (1800 s) it writes one `<UTC> gate <label> STALL ...` line
  for the session (the run is not stopped), and a scanner that fails writes `gate <label> SCAN-ERROR` and counts as a
  WAIT [NEW v13]. The wrap copies the label's lock and gate lines into the step folder's `logs/gate-lines.txt`, so the
  wait is hashed with the step.'''),
# 4.4 prestart
(r'''computed from `/proc/<pid>/stat`, are excluded, and processes are matched on their exact script path in argv, not a
substring) [RECORDS §9 (ix); RECOVERED report L280-281 (the v12 `pgrep -f` self-match), L440]; the v13 list
(`launch-v13.sh --pin-check`) and the cont list (`sha256sum -c`, append-only prefix check, 6.3) OK; `A3_ALLOW` in full
with its sha256; free disk and `/dev/shm`; the disk projection (4.6). Any failure: no launch.''',
 r'''computed from `/proc/<pid>/stat`, are excluded, and processes are matched on their exact script path in argv, not a
substring; launch, run, wrap and run-step are all matched) [RECORDS §9 (ix); RECOVERED report L280-281 (the v12
`pgrep -f` self-match), L440]; the v13 list (`launch-v13.sh --pin-check`) and the cont list (`sha256sum -c`, each path
listed once, append-only prefix check, 6.3) OK; `A3_ALLOW` in full with its sha256 and a HASHCHECK OK (91); the gate's
own scan, noted; with the step, `$BUILD/<label>` and `$SUITE` absent and (a, b, e) `/dev/shm` free at least the suite
floor (90) [NEW v13]; free disk and `/dev/shm`; the disk projection (4.6). Any failure: no launch.'''),
# 4.5 wrap
(r'''[VM-REF docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/scripts/wrap-w2.sh L1-L20]
1. Every file of the v13 list checked (`v13c`, 6.2) → `logs/script-check.txt`; any FAIL is exit 7 and nothing runs.''',
 r'''[VM-REF docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/scripts/wrap-w2.sh L1-L20]
0. `<out>` must be absent or an empty folder and `<out>-35c` absent; else exit 2 with nothing written (a finished step's
   records are never overwritten) [NEW v13].
1. Every file of the v13 list checked (`v13c`, 6.2) → `logs/script-check.txt`; any FAIL is exit 7 and nothing runs.'''),
(r'''3. **Watchdog** (same loop): if `home` < `FLOOR_LOW` (6144 MiB) it stops the run's own process group (`kill -TERM
   -<pgid>` of the group it started, then `-KILL` after 30 s; never by name) and the wrap exits 87; if `shm` <
   `SHM_FLOOR` (64 MiB) likewise, exit 90 [NEW v13: v12's watchdog conditions are lost; the floor value is PR-W2-15's
   and the B-1c2r gate lens's "6G floor", MERGED VM@731c0afc README L2089; RECOVERED report L291].''',
 r'''3. **Watchdog** (same loop): if `home` < `FLOOR_LOW` (6144 MiB), or the figure is unreadable (not a number; `df -mP`),
   it stops the run: TERM to the run's own process group, to every process group led by a process of the run's tree
   (GNU `timeout` puts itself in its own group, and `run_probes.sh` runs `timeout ... dotnet`), and to each descendant
   pid, read from `/proc` by ppid; KILL to the same set after 30 s; never by name; the set is listed in
   `watchdog.fired`; the wrap exits 87; if `shm` < `SHM_FLOOR` (64 MiB) or unreadable, likewise, exit 90 [NEW v13: v12's
   watchdog conditions are lost; the floor value is PR-W2-15's and the B-1c2r gate lens's "6G floor", MERGED
   VM@731c0afc README L2089; RECOVERED report L291].'''),
(r'''   CONSUMPTION_MIB - 16`, a line `FLAG near-constant peak=<p> constant=<c>` [RECOVERED report L92-100 (the columns),
   L103 (1229 against 1232 = reading (v)); NEW v13 for the flag line].''',
 r'''   CONSUMPTION_MIB - 16`, a line `FLAG near-constant peak=<p> constant=<c>` [RECOVERED report L92-100 (the columns),
   L103 (1229 against 1232 = reading (v)); NEW v13 for the flag line]; then `logs/<label>.exit.txt`.
5. Last, `<out>/hashes.txt` over every file of `<out>` (1.4).'''),
# 4.6 recovery order
(r'''- **Keeping the worktree between steps**: only if free ≥ 8192 + archsize + 300 [RECOVERED report L213; REPLAN §6].''',
 r'''- **Keeping the worktree between steps**: only if free ≥ 8192 + archsize + 300 [RECOVERED report L213; REPLAN §6].
- **Recovery order needing no owner** [S] (PR-155-27: "A disk projection before the base runs, with a recovery order
  needing no owner", [MERGED JS@18345e2b SharedLibraries.md L5070]; PR-W2-15: "completed scratch folders are compressed
  next", [MERGED VM@731c0afc README L2089]): when a projection or floor refuses, between runs only and re-measuring
  after each: (1) `cleanup-v13.sh` (`$BUILD`, `$SUITE`); (2) each kept build, `cleanup-v13.sh --plan --kept <label>`
  then `--kept <label>`; (3) completed step folders of commits older than the next launch's `A3_PREV` (never `$REF`),
  each after its `hashes.txt` checks, compressed to a tar whose sha256 goes to the cont list, the folder removed only
  after the tar lists every file of its `hashes.txt`; (4) still short: a stop to the session. `cleanup-v13.sh --plan`
  prints this order. *Not taken:* removing anything under `$S` automatically.'''),
# 4.7 meanings + 73b
(r'''| 88 | prestart or archive refusal: projected low under 6144, or a 8192-plus-tree floor not met; nothing built |
| 90 | `/dev/shm`: under the suite floor before extraction, or under 64 MiB during the run |
| 91 | hash or pin refusal: `B1_LIST_SHA256` mismatch, a `V13CHECK` FAIL, the test262 tar's sum, a frozen blob or the Frontend freeze, a `B1_PROBES` manifest hashed too late |''',
 r'''| 88 | prestart or archive refusal: projected low under 6144, or a 8192-plus-tree floor not met; nothing built |
| 90 | `/dev/shm`: under the suite floor before extraction (prestart or run-step), or under 64 MiB, or unreadable, during the run |
| 91 | hash or pin refusal: `B1_LIST_SHA256` mismatch, a `V13CHECK` FAIL, the test262 tar's sum, the manifest's sum, a frozen blob or the Frontend freeze, a HASHCHECK FAIL (allow file, commit id, label map), a `B1_PROBES` or snippet manifest hashed too late or incomplete |'''),
(r'''Each is a stop for the session, reported with its log; none is retried by v13. "73b removal" (a removal the lost answer
73b allowed after such an end, [RECOVERED report L102]) is not implemented: 73b's text is lost [RECORDS §15].''',
 r'''Each is a stop for the session, reported with its log; none is retried by v13. "73b removal" (a removal the lost answer
73b allowed after such an end, [RECOVERED report L102]) is not implemented: 73b's text is lost [RECORDS §15]. The
recovery order of 4.6 is PR-155-27's, taken by the session between runs, not by v13 during one.'''),
# 4.8 cleanup
(r'''  removes a build kept after a stop, only under `$BUILD` [RECOVERED report L104, L587 "removed with cleanup-v12.sh
  --plan, then --kept"]. It refuses any path outside `$BUILD`, `$SUITE`, never touches `$WT`, `$REPO` or `$VM`.''',
 r'''  removes a build kept after a stop, only under `$BUILD` [RECOVERED report L104, L587 "removed with cleanup-v12.sh
  --plan, then --kept"]. It refuses any path outside `$BUILD`, `$SUITE`, never touches `$WT`, `$REPO` or `$VM`.
  [NEW v13] Removing needs `gated.txt` `none`, `$LOGS/gate.lock` taken with `flock -n` and held until the removal ends
  (a launch waiting at the gate leaves `gated.txt` at `none`), and an empty `live()`; a target is removed only by its
  literal configured path, with no symbolic link in it. `--plan` also prints 4.6's recovery order.'''),
# 5.1 devcheck
(r'''  DIAG rows recorded (never deciding), B-1 probes `MATCH`, exception lines 0, build warnings 0, `Result: CLEAN` or
  `NOT CLEAN` [RECOVERED report L115-119]. Its full argument list is logged (B-1c2 did not log it; B-1c2r had to prove
  it, departure 6) [RECOVERED report L206]. No window-1 rows (89a).''',
 r'''  DIAG rows recorded (never deciding), B-1 probes `MATCH`, exception lines 0, build warnings 0, `Result: CLEAN` or
  `NOT CLEAN` [RECOVERED report L115-119]. Its full argument list is logged (B-1c2 did not log it; B-1c2r had to prove
  it, departure 6) [RECOVERED report L206]. No window-1 rows (89a). [NEW v13] It reads the dev folder only at its
  `hashes.txt`; `--b1-probes <B1_PROBES folder>|none` is required: with a folder, `probes-b1.txt` must exist with every
  probe of that folder's `expected.tsv` MATCH and none DIFF; `expected.tsv` rows may carry a fourth column naming the
  snippet that answers them (devcmp's substitution 3 needs it).'''),
# 5.2 devcmp
(r'''substitutions** and nothing else normalised: (1) the build-folder label `dev-<earlier>` read as `dev-<this>` in the
snippet outputs; (2) `probes-b1.txt` line 1's folder path read as this check's (reading (vii), ratified departure 3);
plus (3) the snippet outputs a brief lists as new, read against their expected rows [RECORDS §9 (vii); RECOVERED report''',
 r'''substitutions** and nothing else normalised: (1) the build-folder label `dev-<earlier>` read as `dev-<this>` in the
snippet outputs; (2) `probes-b1.txt` line 1's folder path read as this check's (reading (vii), ratified departure 3):
earlier's line 1 with the same `dev-<earlier>` to `dev-<this>` token must equal this check's line 1 [NEW v13: the draft
accepted any line 1]; plus (3) the snippet outputs a brief lists as new, each read against its own DECISIVE and EXPECT
rows (the snippet column of `expected.tsv`), every one answered and EQUAL, DIAG rows not read [NEW v13 for the reading];
both folders read only at their `hashes.txt` [RECORDS §9 (vii); RECOVERED report'''),
# 5.4 commit-candidate
(r'''After every gated step of the candidate is rc 0 (or 90a's case) and the second path guard, greps and the Frontend
freeze re-read pass [RECOVERED report L163]: checks the candidate's parent = `HEAD` = the expected parent's full id, its
tree = the recorded tree, its message `cmp`-equal to the stage's message file, `git status --porcelain --ignored` empty;
then `git -C $WT merge --ff-only <candidate40>` so the committed object **is** the gated object (never amended, no new
commit made at this point); writes the label map; remakes the bundle (PR-155-16's letter); calls `backup-v13.sh`
[REPLAN §5 points 2 and 5].''',
 r'''After every gated step of the candidate is rc 0 (or 90a's case) and the second path guard, greps and the Frontend
freeze re-read pass [RECOVERED report L163]: checks the candidate's parent = `HEAD` = the expected parent's full id, its
tree = the recorded tree, its message `cmp`-equal to the stage's message file, `git status --porcelain --ignored` empty;
then `git -C $WT merge --ff-only <candidate40>` so the committed object **is** the gated object (never amended, no new
commit made at this point); remakes the bundle (PR-155-16's letter); calls `backup-v13.sh`
[REPLAN §5 points 2 and 5]. [NEW v13, from the reviews] It runs only between runs (`gate.lock` taken with `flock -n` for
its whole run, `gated.txt` `none`, `live()` empty); it also requires: the commit folder's `commit-id.txt` at HASHCHECK
OK naming the candidate; each step's `env.txt` naming the candidate, the current `B1_LIST_SHA256` and the commit id, all
steps under one `A3_PREV` and one allow-file sum (the file still at it), the last `SUMMARY` rc equal to
`check-step.rc`, and `launch-events.log`'s last `exit <label> rc=0`; `msgcheck-v13.sh` passing on the message; unless
`--no-backup`, the backup message present and its hygiene passing (`backup-v13.sh --no-push`) before anything moves.
The label map is written and hashed **before** the fast-forward; `--resume` takes only the bundle and the backup when
`HEAD` is already the candidate and the label map checks. Every v13 script it calls is V13CHECKed first.'''),
# 5.5 backup
(r'''`SJL-15: `) [REPLAN §5, accepted as session point 4; RECORDS "Records after the loss" (B0 pushed as 75ab7695)].''',
 r'''`SJL-15: `) [REPLAN §5, accepted as session point 4; RECORDS "Records after the loss" (B0 pushed as 75ab7695)].
`--no-push` stops after the hygiene check and writes nothing to any object store [NEW v13].'''),
# 5.6 pathguard, greps
(r'''  unless the brief declares it, deletions only as `deleted.txt` lists them; rc 0 or 1; taken before the first gated step
  and again before the commit [RECOVERED report L141, L163, L533].''',
 r'''  unless the brief declares it, deletions only as `deleted.txt` lists them; rc 0 or 1; taken before the first gated step
  and again before the commit [RECOVERED report L141, L163, L533]. [NEW v13] `--folder` and `--allow-prefix` must be
  non-empty and end in `/` (rc 2); under `Broiler.ECMAScript/` only `Broiler.ECMAScript/docs/` can ever be allowed,
  whatever `--allow-prefix` says (PR-155-3, [MERGED JS@18345e2b SharedLibraries.md L5046]).'''),
(r'''  outside commit trailers; each `none` or the hits, rc 0 or 1 [RECOVERED report L141, L339 (lens notes), L533].''',
 r'''  outside commit trailers; each `none` or the hits, rc 0 or 1 [RECOVERED report L141, L339 (lens notes), L533]; rc 2
  when a git command fails or the repository does not hold both ids (never read as `none`) [NEW v13].'''),
# 5.7 msgcheck
(r'''the message quotes is `cmp`-equal to its records line and present once (v12 checked 79a's line this way) [RECOVERED
report L129-133, L339; TRANSCRIPT L161]. rc 0 only if all hold.''',
 r'''the message quotes is `cmp`-equal to its records line and present once (v12 checked 79a's line this way) [RECOVERED
report L129-133, L339; TRANSCRIPT L161]. rc 0 only if all hold. Step and development labels (`dev-...`, `c-35c`) are an
INFO line only, never a failure (carry-forward 42; 5.6).

### 5.8 Commit 2's merge (87a: "commit 2 with merge and R1")

[S] The lost branch's merge `0c54e7f2` joined main (with B-0's records) into a branch based at `783e5759`; its parents
are lost [loss-inventory §2 row "Branch sjl-15-5"; RECORDS "Records after the loss" 87a]. The redo's branch starts at
main `18345e2b` [REPLAN §1-2], so while main stays at `18345e2b` the merge is already contained and none is made; the
session records `git merge-base --is-ancestor <main> <branch head>` rc 0 when RB-5 reaches commit 2. *Not taken:* an
empty merge (git makes none) or a merge of an older main. If main has moved, v13 makes no merge: `commit-candidate`
refuses any object with more than one parent and `mk-tree` takes one parent, so the case goes to the owner as
conditional NEXT_Q (merge) in `OWNER-QUESTIONS-v13.md` (a merge would need its own reviewed script, gating and path
guard; 90a names commits 1 to 1c, 2, 3a and 3b and no merge).'''),
# 6.2 v13c forms
(r'''- Every use of a v13-list file is preceded by `v13c <abs path>`, which appends to the actions log:
  `V13CHECK <UTC> <abs path> <sha256, 64 hex> <list abs path> <list sha256, 64 hex> OK` or `... FAIL <found sum>`
  [RECOVERED report L291: v12's lines were "each well-formed: an absolute path, a full sum, the list path and 86daa821...,
  and every file-and-sum line is in the v12 list"; NEW v13 for the field order].''',
 r'''- Every use of a v13-list file is preceded by `v13c <abs path>`, which appends to the actions log:
  `V13CHECK <UTC> <abs path> <sha256, 64 hex> <list abs path> <list sha256, 64 hex> OK` or, in one form,
  `V13CHECK <UTC> <abs path> <listed sum|unlisted> <list abs path> <list sum|none> FAIL <found sum|missing> <reason>`
  [RECOVERED report L291: v12's lines were "each well-formed: an absolute path, a full sum, the list path and 86daa821...,
  and every file-and-sum line is in the v12 list"; NEW v13 for the field order]. `B1_LIST_SHA256` unset is a FAIL.
  Scripts that call other v13 scripts do so through `v13run` (a V13CHECK, then the call): launch (prestart, run, wrap,
  run-step), commit-candidate (msgcheck, path guard, greps, backup), backup (msgcheck); wrap checks the whole list. A
  copy of the scripts outside `$V13/scripts` refuses to run (`config-v13.sh`). Between runs the session owes a
  `v13c` line before each script it calls by hand (mk-tree, devcheck, devcmp, check-ref, archsize, cleanup, mk-admit,
  msgcheck, commit-candidate, backup) [NEW v13].'''),
(r'''- `hc()` (the cont-list check, 6.3) **refuses** a path that is in the v13 list: it prints `HASHCHECK-REFUSED <path> (in
  the v13 list; use v13c)` and returns 2 [NEW v13, the "hc() fix": B-1c2's HASHCHECK-FAIL for `mk-tree-v12.py` came from
  checking a v12-list file through the cont list, and was overridden (departure (a)), RECOVERED report L466; RECORDS §4
  (iii)].''',
 r'''- `hc()` (the cont-list check, 6.3) **refuses** a path that is in the v13 list, by its spelling or its canonical
  (`realpath -e`) path, and any path that is not absolute: it prints `HASHCHECK-REFUSED <path> (...)` and returns 2
  [NEW v13, the "hc() fix": B-1c2's HASHCHECK-FAIL for `mk-tree-v12.py` came from checking a v12-list file through the
  cont list, and was overridden (departure (a)), RECOVERED report L466; RECORDS §4 (iii)].'''),
# 6.3 listed once, listed_by
(r'''- At each launch the session records the cont list's sha256 and entry count; prestart checks that the file's first
  bytes still hash to the last recorded value (append-only) [RECOVERED report L50, L575].
- `hc <path>` appends `HASHCHECK <UTC> <abs path> <sha256> listed <batch UTC> OK|FAIL`; a file is used only after its
  HASHCHECK line, and the listed batch time is before the use [RECOVERED report L291 "Each one's listed time equals its
  batch header, and none is listed after its use"; NEW v13 for the field order].''',
 r'''- At each launch the session records the cont list's sha256 and entry count; prestart checks that the file's first
  bytes still hash to the last recorded value (append-only) [RECOVERED report L50, L575]. `launch-v13.sh` writes these
  records (`$LOGS/cont-recorded.txt`: time, sum, byte count, entries) before each detached run [NEW v13].
- **Each path is listed once** [NEW v13]: a changed file is written under a new path, so every listing stays checkable
  by `sha256sum -c` and `hc()`'s listing is the path's only one; the cont check refuses a path listed twice.
- `hc <path>` appends `HASHCHECK <UTC> <abs path> <sha256> listed <batch UTC> OK|FAIL`; a file is used only after its
  HASHCHECK line, and the listed batch time is at or before the check (the same second allowed) [RECOVERED report L291
  "Each one's listed time equals its batch header, and none is listed after its use"; NEW v13 for the field order].
- **"Listed before" is proved from the records** [NEW v13]: where a rule needs a file hashed before an event (89a's
  "before any run" for the B-1 probes and snippets; the allow file before the commit's first gated step), the proof is
  a `cont-recorded.txt` line at or before the event whose byte count covers the file's listing and whose prefix of the
  cont list still hashes to the recorded sum (`listed_by`), never the batch header's typed time.'''),
# 7: self-test additions
(r'''The self-test passes only if every item gives its expected result; its pass is recorded before RB-4 (87a: "nothing
gated runs before RB-3's self-test passes") [RECORDS "Records after the loss", session record of 07:06:07Z].''',
 r'''16. **A step to its end** [NEW v13, from the reviews]: with a fake `dotnet` (fixture trx files; `DOTNET_ROOT_DIR`
    rebased in self-test mode), `run-step-v13.sh` under `wrap-v13.sh` to its end: the folder's `hashes.txt` checking
    after wrap and covering `disk.log`, `watchdog.txt` and the exit file; step c's 90a fail-then-pass (rc 0, the STEPC
    line with the first taking's times and ratio, `c-35c` overlaid), the next commit's step c against that `c-35c`
    (rc 0), a wrong `A3_PREV_LABEL` refused, outside 90a's scope (10), both failing (10), a rerun that does not answer
    the timing test (6), a wrong `B1_COMMIT_ID` (2), a test failing at the reference (10, `REFERENCE-35C`), a build
    passing only at its 35c second build (6), and step d's refusals (no `B1_PROBES`; listed after RB-4's first HELD;
    no dynamic-function probe: 91).

Also added to items 1-14 [NEW v13]: v13c's FAIL form, unset list and unlisted file; `hc` refusing relative and
non-canonical spellings; a path listed twice; `listed-by`; prestart refusing an unlisted `A3_ALLOW` and a leftover
build; the watchdog killing a `timeout` grandchild in its own group; wrap refusing a finished folder; an unreadable
free figure; the launch's `pin=` and `gate-lines.txt`; part C's row limits, the K run, e infrastructure and message
INFO, the B-1 probe rule, a tampered `rows.tsv`, reference-mode REFSTOP; commit-candidate's new fixture and `--resume`;
guarded paths and PR-155-3; greps failing closed; devcmp's tightened substitutions; devcheck's `--b1-probes`; msgcheck's
INFO labels; cleanup refusing while the lock is held; backup `--no-push`; `mk-admit` refusing a file at another sum by
its sum. The self-test refuses to start while a real gated run may be on (the real `gated.txt`, `gate.lock`, and
`live()`), and requires `B1_LIST_SHA256` = the real list's sum, whose entries check and name exactly the files of
`scripts/`; `SELFTEST-LIST` lines at its start and end tie the pass to that list.

The self-test passes only if every item gives its expected result; its pass is recorded before RB-4 (87a: "nothing
gated runs before RB-3's self-test passes") [RECORDS "Records after the loss", session record of 07:06:07Z].'''),
# 8: N-8 and new rows
(r'''| N-8 | "The e-step 35c warnings reference" (a v13 note whose text is lost, TRANSCRIPT L183) | read as: at the e steps a test verdict move is a list STOP, a runner failure takes the 35c rerun (B-1c2r departure 5, verified correct by its verifier); build warnings are recorded per step and compared as NOTE lines only | treating warning changes as STOPs (would change what a step compares: owner's) |''',
 r'''| N-8 | "The e-step 35c warnings reference" (a v13 note whose text is lost, TRANSCRIPT L183) | read as: at the e steps a test verdict move is a list STOP, a runner failure (an `infrastructure` result included) takes the 35c rerun (B-1c2r departure 5, verified correct by its verifier); build warnings are recorded per step (`build-warnings.txt`) and not compared; devcheck counts them | treating warning changes as STOPs, or as NOTE lines (either would change what a step compares: owner's) |'''),
(r'''| N-15 | commit-candidate | fast-forward to the gated object (5.4) | `git commit -F` making a second object |''',
 r'''| N-15 | commit-candidate | fast-forward to the gated object (5.4) | `git commit -F` making a second object |
| N-16 | Which codes the part C classifier reads | each entry by its own request's codes: two `classify_c.py` runs per base (2.4) | one run with the P codes for both entries |
| N-17 | PR-155-27's recovery order | 4.6's order, between runs, printed by `cleanup-v13.sh --plan` | removing anything under `$S` automatically |
| N-18 | A build that passed only at its 35c second build | recorded (`BUILD-35C`) and a stop to the owner, rc 6 (35c: "recorded and brought to the owner before judgement", PR-W2-16) | continuing on the second build silently |
| N-19 | 90a's scope per commit | the commit folder's hashed `commit-id.txt` (1.2 item 7) | a free launch variable |
| N-20 | Commit 2's merge | none while main is `18345e2b` (5.8); a moved main goes to the owner | an empty or older-main merge |
| N-21 | Step e's failure messages | recorded as INFO, never compared (2.7) | a STOP by default with a session switch (the draft) |'''),
(r'''Lost and **not** decided here (they would change what a step compares, so they are the owner's): v12's previous-commit
rule (Q-155-48), the exact e-step subset strings if the counts do not reproduce (NEXT_Q (e-step populations)), a reference that does not
reproduce the merged answers (NEXT_Q (reference)), the gate after window 2 (Q-155-49).''',
 r'''Lost and **not** decided here (they would change what a step compares, so they are the owner's): v12's previous-commit
rule (Q-155-48), the exact e-step subset strings if the counts do not reproduce (NEXT_Q (e-step populations)), a reference that does not
reproduce the merged answers (NEXT_Q (reference)), the gate after window 2 (Q-155-49), how step d reads the new B-1
probes (Q-155-50), how 89a's "snippets" reads (Q-155-51), a test failing at the reference (NEXT_Q (reference step b or
c)), dynamic functions left unmeasured (NEXT_Q (dynamic functions)), a merge after main moved (NEXT_Q (merge)).'''),
# 9: numbering
(r'''Numbers follow the records: NEXT_Q = Q-155-48 [RECORDS "Records after the loss", session record of 07:06:07Z].
Q-155-7 and Q-155-39 keep their numbers when they fire. The two unconditional questions, Q-155-48 and Q-155-49, go
in one call before RB-3 (NEXT_Q after them: Q-155-50); a conditional one takes the next free number only when its case
arises, so no number is spent on a question never asked.''',
 r'''Numbers follow the records: NEXT_Q = Q-155-48 [RECORDS "Records after the loss", session record of 07:06:07Z].
Q-155-7 and Q-155-39 keep their numbers when they fire. The four unconditional questions, Q-155-48 to Q-155-51, go in
one call before RB-3 (NEXT_Q after them: Q-155-52); a conditional one takes the next free number only when its case
arises, so no number is spent on a question never asked. Q-155-50 and Q-155-51 and the new conditional questions
(reference step b or c, dynamic functions, merge) are drafted in `OWNER-QUESTIONS-v13.md`, which carries Q-155-48 and
Q-155-49 by reference to the drafts below.'''),
# 10: file set
(r'''`commit-candidate-v13.sh`, `backup-v13.sh`, `pathguard-v13.sh`, `greps-v13.sh`, `msgcheck-v13.sh`, `archsize-v13.sh`,
`cleanup-v13.sh`, `selftest-v13.sh` with `selftest/fixtures/`, and `scripts-sha256-v13.txt`.''',
 r'''`commit-candidate-v13.sh`, `backup-v13.sh`, `pathguard-v13.sh`, `greps-v13.sh`, `msgcheck-v13.sh`, `archsize-v13.sh`,
`cleanup-v13.sh`, `selftest-v13.sh` with `selftest/fixtures/`, and `scripts-sha256-v13.txt`. Written with three more:
`config-v13.sh`, `procs-v13.py`, `mk-admit-v13.py` (scripts/README.md); the self-test writes its fixtures at run time.
The constants `E_MESSAGE_RULE` and `CODES_ENTRY` of the reviewed draft are gone (N-21, N-16); `B1PROBE_RULE`
(Q-155-50), `GATE_STALL_S`, `DYNFN_PREFIX` and `COMMIT_ID_FILE` are added.'''),
]
