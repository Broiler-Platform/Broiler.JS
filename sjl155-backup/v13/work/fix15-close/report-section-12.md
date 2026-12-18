
## 12. Review and close

This is the closer's section. The fixer's text above (sections 0-11) is not edited: where this section corrects it,
this section and the log's CORRECTION lines stand. "Log line N" means line N of `b1/notes/v13-fix15-actions.log`; "AL L"
a line of `b1/notes/actions-v13.log`. Finding IDs carry "15" so that they do not clash with fix 14's close IDs (MN-1,
RN-3, SN-1 to SN-3), which are still carried.

### 12.1 Result

- **Final `B1_LIST_SHA256` = `d51c22ab08510e160df612311c9557ac393c728169df6b0865a647c3c80bdb2e`** (26 entries, 0 not
  OK). MANIFEST is `67ba378776ab3707a9971212a789f43419b528b743e0161c12c16d1f9bdc1195` (44 paths, 0 not OK). The
  fixer's list `8a59813e` is superseded and kept as `v13/work/list-8a59813e.txt` (log line 35).
- **Changed at the close** (pre-close copies under `v13/work/fix15-close/pre/`, file list `pre-files.sha256` b8e1161b):
  - `lib-v13.sh` f89baf15 -> `5eacfa62bb17e852861fed5b26c3c6d9bcfc26c469e0defc1a86d4522128551c` (580 lines):
    `stepc_owner_row` holds a prior list `-` as an empty value, any other value as given (S15-S1); three comments
    made exact (R15-N3). No other line.
  - `selftest-v13.sh` 63ebbd19 -> `d4969c392550900d832ad71c8534036793dcebe1c17ac7541db02700c7642393` (3386 lines):
    9z0 expects that field empty; new 9z11; 9z10 rebased on `fc9c0684` and labelled a control; new 19t4-6 to
    19t4-11, 19t7-6 to 19t7-10 and 19t9; 19t1b and 28r2 labelled controls; comments (16a5 cites 2m2).
  - `README.md` ea652e7c -> `8d2fe45ad6bdd23c434641b7dd27d409ada67f1b1f385634089cb9a8d11a94e2` (829 lines) and
    `spec-v13.md` d438b48b -> `37f848a248eacf7cb699ba57db9c9de3de715d0efb061ca7a80034ed60a836f7` (1919 lines): dated
    notes only, inserted by one program (`v13/work/fix15-close/fix15-close-edit.py` 93d2d54f; R15-S2, R15-N4, M15-N1).
- **Unchanged:** `config-v13.sh` b80deee2 (hashed only, never read by hand), run-step 9509052a, check-step 5b17a0b7,
  admit 57368f73, commit-candidate 840fcbe3, prestart defe91dc, the three dated texts (4e87dd26, 07140737, 601188f4).
  The 170a text's section 5 still holds: rows 4a-4d read `-`; lib now stores that `-` as "none".
- **Self-test (README step 6) under d51c22ab: rc 0, 1065 passed, 0 failed** (log line 40), as predicted before the
  run (log line 31: the fixer's predicted 1052 plus 13 new t calls). `SELFTEST-LIST` start and end `d51c22ab... 26
  OK`; stderr empty. Transcript `v13/selftest/selftest-v13-d51c22ab-close.out`
  `d55bc223c8e0bb52672b39278616f68124f0cd506f0973aba2294b91ade27b44` (1100 lines). Run folder
  `v13/selftest/run-20261218T063005Z-21200` (4184 files, 28M; kept, unlisted). The real store was unchanged by it. The
  cont-listed `v13/selftest/selftest-v13.out` (8e162b49) was side-copied and restored.
- **(7) and (8) redone under d51c22ab** (log lines 36-37): the dry reading under `v13/work/fix15-close/dry/` (21
  files, `dry-files.sha256` ced285af) gives the fixer's results, with the owner row now
  `4a listed 170a <abs>/v13/docs/stepc-owner-170a-2026-12-18.md 601188f4... prior=[] 15 (cvii)` and
  `4 not-listed (STEPC_OWNER_IDS: 3c 3e 4a 4b 4c 4d)`. The paper check's items stand with the new list and one more
  rule: every step of a lettered commit runs under one list (no carry).
- Nothing gated, built, launched, committed or fetched (ls-remote only, filtered to the backup ref). The worktree is
  at R4 4234139b with `status --porcelain --ignored` 0; `sjl-15-5` never pushed. The cont batch, the backup and the
  running-stages rewrite follow this section; their figures are in the log's later lines.

### 12.2 Every finding and its outcome

No finding was blocking. IDs: M15 = mechanism lens, R15 = records lens, S15 = selftest lens; S = should-fix, N = nit;
numbered in each lens's order.

| ID | Lens, severity | Finding | Outcome |
|---|---|---|---|
| R15-S1 | records, should-fix | The fixer's transcript slips not recorded by any DEPARTURE (python3 with cwd /home/user and no list exported, separators, untested reads, the literal `/dev/null` string in the harness anchor checks) | **RECORDED** late by lib dep: AL L44394 (pair L44392-L44393), at transcript times 05:43:57Z-06:10:51Z, each confirmed by the closer's read of the fixer transcript (log lines 28-29). No retake: all read only. |
| R15-S2 | records, should-fix | Rows 4a-4d not named where the spec and README describe the owner table (spec 2.2, 2.5 item 3, the carry note; README row 2.5); notes cited at 7 items 2, 9, 16 but absent | **FIXED** by dated notes, new text only: spec 2.2, 2.5 item 3, the carry note, 7 items 2, 9, 16 and 19, a close paragraph, N-43; README rows 2.2, 2.5 and 7, R-37, step 5's list history, a close paragraph (log line 34). The list and MANIFEST were rebuilt (12.1). |
| S15-S1 | selftest, should-fix | The prior list `-` was held as a literal carry value: commit-candidate would carry a-c whose `env.txt` reads `B1_LIST_SHA256=-`; 9z10 could not tell old lib from new | **FIXED** in lib (ruling (cvii): lib only): `stepc_owner_row` holds `-` as an empty value, so `[ -n "$carry" ]` is false and nothing is carried; commit-candidate unchanged. Self-test 9z0 now reads the field empty and 9z11 (a-c naming `-`) is refused at a; under the fixer's lib f89baf15 both fail by reading (9z0 reads `-`; 9z11's a-c would be carried and the folder refused later, at HEAD), not run on it. 9z10 now names `fc9c0684` and is labelled a control. N-43. |
| M15-N1 | mechanism, nit | R-37 and the report read as if 4 is refused at every step; a 4 directly on its previous gated commit passes a, b, c and e and is refused only at d | **ANSWERED**, no code change ((cvii) asks only that 4 be shown refused): README R-37's close note gives the exact reading; 12.3 corrects the report; session item 12.5 (2): no folder names 4. commit-candidate never makes a 4 (step d stops at rc 2). |
| M15-N2 | mechanism, nit | 9z10 passes under the old lib too; 169a's map is read only for 5 and 11 | **FIXED** with S15-S1 and S15-N1: 9z11 discriminates; 9z10 is a labelled control; 19t4-6 to 19t4-11 read the map's merge text for 6 to 11 and 19t7-6 to 19t7-10 pass 6 to 10 over R4. |
| M15-N3 | mechanism, nit | The owner-row refusal line transcribed inexactly | **ANSWERED**: report section 6 (L327) and log line 21 quote `fix15-dry/stepc-owner-row-4a.txt` exactly (`4 not-listed (STEPC_OWNER_IDS: 3c 3e 4a 4b 4c 4d)`); the short form was in the fixer's handback summary only. The close's redo quotes its file exactly (12.1). |
| R15-N1 | records, nit | Log line 1 misstates the records read routes | **FIXED by CORRECTION**: log line 41. |
| R15-N2 | records, nit | Edit counts in log lines 11 and 17 | **FIXED by CORRECTION**: log line 42 (selftest 17 Edit calls; lib 9, 1 after lib.diff), from the review's count. |
| R15-N3 | records, nit | Three stale lib comments (fix 14's "still refused", the row doc's fix column, a one-phrase line) | **FIXED** in the close's lib change (no behaviour): fix 14's sentence now reads "Under fix 14 ... was refused ... (superseded by fix 15, below)"; the row doc names the fix that added a `-` row; `docs_hops`' header reflowed. |
| R15-N4 | records, nit | README and spec claim 2m and 16a5 show the switch absent from every call | **FIXED** by dated notes: README row 7 and spec item 19's close note read that 2m shows `dotnet_env` and `clean_env` drop it by hand and 16a5 that run-step's build and test records do not hold it; every other process rests on the cited code lines. The self-test header says the same. |
| R15-N5 | records, nit | The in-stage running-stages row names "the BROILER_JS_SHARED_JOIN guard" | **ANSWERED**: the row's "guard" was the plan, not the outcome (no guard was needed or added). The row is copied (S-7, `b1/notes/v13-fix15-close-running-stages-a2cf2eee.txt`) and replaced by `none`. |
| S15-N1 | selftest, nit | Only 3c, 4a and 5 of the answer map read; MN-2's default text has no case | **FIXED**: 19t4-6 to 19t4-11 (each naming 169a) and 19t9 (an id added to `DOCS_HOP_ONE_IDS` with no answer: `(no answer mapped)`). |
| S15-N2 | selftest, nit | 19t1b passes for any id; 2m, 16a5, 28r2, 9z10 pass on the old lib; not all labelled controls | **FIXED**: 19t1b ("for any id"), 28r2 and 9z10 labelled controls; 2m and 16a5 were stated by the fixer as properties with no code change (report 2.2 (4)). |
| S15-N3 | selftest, nit | 16a5 has no positive control in its own chain | **FIXED as a comment**: 16a5 cites 2m2 as its control and notes that WR scrubs no environment. No new case. |
| S15-N4 | selftest, nit | Section 28's names (BRO14, BX14, ORD14 unread) and fix 14 header comments are stale | **CARRIED** (cosmetic) to the next self-test change. |

The three lenses' own disclosed slips are **RECORDED** late by lib dep: AL L44385 (mechanism, pair L44383-L44384,
2026-12-18T06:11:34Z-06:14:54Z), L44388 (records, pair L44386-L44387, 06:11:35Z-06:18:39Z), L44391 (selftest, pair
L44389-L44390, 06:14:54Z-06:19:42Z); bounds from their transcripts' start and last write. No retake.

### 12.3 The fixer's report, corrected here

- **Section 0, 4 and 11's list `8a59813e`** and MANIFEST `6903039e` are superseded by d51c22ab and 67ba3787 (12.1).
  4a's first stage exports d51c22ab.
- **Section 0's "The full self-test was not run. Its predicted result is 1052 passed, 0 failed"** is superseded: the
  close ran it under d51c22ab, 1065 passed, 0 failed (1052 + 13 new t calls).
- **Section 2.2 (3)'s "the prior list `-` ... no carry needed" and "run-step always writes the 64-hex sum there,
  never `-`"**: true for run-step, but lib held `-` as a literal value, which commit-candidate L103-L106 would have
  accepted as a carry for a step whose `env.txt` named it (S15-S1). Lib now holds it empty.
- **Section 2.2 (1) and the handback's "4 is not made, so it is refused ... at every step over R4, `docs_hops`
  refuses 4"** reads exactly: a step a, b, c or e naming 4 is refused by `docs_hops` only when 4 stands over R4 or
  any other commit; a 4 directly on its previous gated commit passes a, b, c and e with no hop line and is refused at
  step d by the order (M15-N1).
- **Section 5's "2m and 16a5 ... prove the property"**: they show what their cases run; every other process rests on
  the cited code lines (R15-N4).
- **Section 8's own-slip list** is incomplete: AL L44394 adds the fixer's slips at 05:43:57Z-06:10:51Z (R15-S1).
- **Log lines 1, 11 and 17** are corrected by log lines 41 and 42.
- **`running-stages.txt`'s in-stage row** names a "guard" that was not made (R15-N5).

**The close's own slips** (each a DEPARTURE or a CORRECTION; read only, or a record line that says what it is worth):
1. A bare printf of a newline between four meta-file reads; Read-tool and Bash reads whose test -e ran in the call
   before (AL L44397).
2. The first run of the edit program was refused by its own assert (nothing written); in that call two diffs after
   the failed && chain ran with an unset folder variable and printed diff's errors.
3. Typed line numbers (log line 29's "L376" and "L100-L102", corrected by log lines 30 and 44), a typed read range
   (log line 37, corrected by log line 38), a typed partial time and a typed bound (log lines 28 and 29, corrected by
   log line 43).
4. A print loop over the dry files whose lines carry the words "rc" and "err" beside their data.
Items 2 and 4 are recorded by the close's last own DEPARTURE (in the log's final lines).

### 12.4 For the session (recommendation first)

1. **170a's `-` held empty (S15-S1, N-43).** Recommended: accept it as 170a's "no carry", in lib as (cvii) asks.
   Not taken: an empty field in the rows (the 170a text says `-`); a form check in commit-candidate (unchanged).
2. **4a's stage plan (RB-33).** The fixer's section 4 and log line 22, with: export
   `B1_LIST_SHA256=d51c22ab08510e160df612311c9557ac393c728169df6b0865a647c3c80bdb2e`; no folder names 4 (a 4 on its
   previous gated commit would pass a-c and e and stop only at d); every step of a lettered commit under one list; no
   records commit between 4a and 4d; `docs_hops WT R4 o3g 4a` rc 0 before the first gated step; after the first
   launch `b1ref-ext-check 4a` OK naming 2026-12-16T15:46:57Z; the four kept commits resolvable.
3. **Carried** (no v13 change here): fix 14's M-3 (run-step's header, also without 4a's and 5-11's hops),
   check-step's and devcheck's order docstrings, commit-candidate's L16-L18 comment (now also: rows 4a-4d), fix 14's
   MN-1, RN-3 and SN-1 to SN-3; S15-N4 to the next self-test change.
4. **Departures, no retake:** the lenses' (AL L44385, L44388, L44391), the fixer's unrecorded ones (L44394), the
   close's own (L44397 and the last one in the log's final lines) and the CORRECTION lines 30, 38, 41, 42, 43 and 44.
5. The fixer's two harness run folders and the close's self-test run folder stay kept and unlisted.

### 12.5 Owner question drafts

None. Every finding was fixed, recorded or answered within fix 15's scope (ruling (cvii): lib only, config
untouched), and nothing needed a config, run-step, check-step, commit-candidate or admission change. **Q-155-140 is
not drafted** and stays the next number; Q-155-106 stays reserved.

### 12.6 The close's cont batch (one batch, HASHCHECK before and after)

Planned entries (paths relative to `s155/`): `v13/selftest/selftest-v13-d51c22ab-close.out`; `v13-fix15-report.md`
(as finally written, with this section); `b1/notes/v13-fix15-close-running-stages-a2cf2eee.txt` (S-7); a snapshot of
the stage log (`b1/notes/v13-fix15-actions-snapshot-close.log`, 0444); `v13/work/list-8a59813e.txt`;
`v13/work/fix15-close/`: `pre-files.sha256` and the six `pre/` files (the fixer's lib, selftest, README, spec, list
and MANIFEST), the four changed v13 files by sum (`lib-v13.sh.5eacfa62`, `selftest-v13.sh.d4969c39`,
`README.md.8d2fe45a`, `spec-v13.md.37f848a2`), `v13-fix15-report.fixer.md` (6d75b694), `report-section-12.md`,
`fix15-close-edit.py`, `list-close-build.txt` (d51c22ab), `MANIFEST-close-build.sha256` (67ba3787), the four diffs,
`dry-files.sha256` and the 21 `dry/` files, and `st-run/` (console.out, console.err, real-store-before.txt,
real-store-after.txt, selftest-v13.out.8e162b49). Already listed by the fixer and HASHCHECKed again before the batch:
the three dated texts, `list-fc9c0684.txt`, `list-4777bd65.txt` and the four file lists. Not listed: the stage log as
a whole (written until the close ends), the backup records written after the batch, the self-test and harness run
folders.

### 12.7 Files of the close, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (580 lines) = fix15-close/lib-v13.sh.5eacfa62 | 5eacfa62bb17e852861fed5b26c3c6d9bcfc26c469e0defc1a86d4522128551c |
| v13/scripts/selftest-v13.sh (3386) = fix15-close/selftest-v13.sh.d4969c39 | d4969c392550900d832ad71c8534036793dcebe1c17ac7541db02700c7642393 |
| v13/scripts/README.md (829) = fix15-close/README.md.8d2fe45a | 8d2fe45ad6bdd23c434641b7dd27d409ada67f1b1f385634089cb9a8d11a94e2 |
| v13/spec-v13.md (1919) = fix15-close/spec-v13.md.37f848a2 | 37f848a248eacf7cb699ba57db9c9de3de715d0efb061ca7a80034ed60a836f7 |
| v13/scripts-sha256-v13.txt = fix15-close/list-close-build.txt | d51c22ab08510e160df612311c9557ac393c728169df6b0865a647c3c80bdb2e |
| v13/MANIFEST.sha256 = fix15-close/MANIFEST-close-build.sha256 | 67ba378776ab3707a9971212a789f43419b528b743e0161c12c16d1f9bdc1195 |
| v13/work/list-8a59813e.txt (the fixer's list, 0444) | 8a59813ef7f61655146f28d708a3ebf587c84375e371c3967c85d74075b7f313 |
| fix15-close/pre-files.sha256 (6) | b8e1161bb319580609cd939c65ec481e570a4d8d4ea117d137611648922d05dc |
| fix15-close/fix15-close-edit.py | 93d2d54f54286000e4ba3515bf8fe6313b4bf4d81944cd747cd58ac62335c527 |
| fix15-close/lib.diff, selftest.diff | 531ce0e4799e89a2c835ee9646c2675d2aa12363cc04d63628685a16491b531b, 6a30df491f92857d073617c26c7fba003672e7b9365a7eaf6bd472f31a8c5ed0 |
| fix15-close/README.diff, spec-v13.diff | 3db308241d3ecf7edf9c2da5d4509ce0bedfe9eb317b5eeb1981c08a88bc39f3, b43196ddae17141e14f9141665198f7799b7bc682a3c9344642bd4128c03d907 |
| fix15-close/dry-files.sha256 (21) | ced285af14e59d671beb88d3df28a0d44526dfcd8c1e7671680b3736f0fca713 |
| v13/selftest/selftest-v13-d51c22ab-close.out = st-run/console.out | d55bc223c8e0bb52672b39278616f68124f0cd506f0973aba2294b91ade27b44 |
| st-run/real-store-before.txt, real-store-after.txt, console.err | 303da393f6c8df7cc65bc275e34c7e26950bd8281f2e5e366dfb62336eb1df89, 3e12513df7fa6a27f36af6a9322623c95a8bb6750cb396b09007f2bd6b0a2ee6, e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855 |
| st-run/selftest-v13.out.8e162b49 (the side copy) | 8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b |
| fix15-close/v13-fix15-report.fixer.md (sections 0-11) | 6d75b6942b7de1633476bd0b413ce6011fd6d19709ee881a9313554af065dc83 |
| b1/notes/v13-fix15-close-running-stages-a2cf2eee.txt (S-7) | a2cf2eee9e94daac0e8eb251c6aa84656c220cf8c3cb6f149fea61467c13d3a9 |
| this section, the log snapshot, the report as finally written | in the log's lines |
