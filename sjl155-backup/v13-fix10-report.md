# SJL-15.5 B-1 redo: v13 fix 10 (answer 130a), fixer's report

Paper only. No gated run, build, launch, commit, branch move, push or fetch was made; `config-v13.sh` was never read by
hand (hashing only). The worktree, the main checkouts, `b1/r3`, `b1/c3b-r`, `b1/c3b-g`, `b1/c3a-r` and `$REF` were not
written. Paths are relative to `sjl-rest2/s155/` unless they start with `/`. "Log line N" means a line of
`b1/notes/v13-fix10-actions.log`; "actions L" means a line of `b1/notes/actions-v13.log`.

## 0. Result

- **New `B1_LIST_SHA256` = `d2705d115d80b35012950a0617ff9c7edb262970156ca68a1fab719beca1adb6`.** It has 26 entries and
  `-c` gives 26 OK. MANIFEST is `b246c5f034cff4c8004d72997e510baaf8a68856ada2a57918ef94fdb3c0542b` (44 OK). The old list
  `91cb181a` is kept as `v13/work/list-91cb181a.txt` (log line 31).
- **130a's change** was made in `lib-v13.sh` only. `docs_hops` now lets commit id 3c stand over **at most one** docs-only
  commit, which may not be a merge and must touch no `STEP_INPUT_PATHS`. 3a and 3b behave exactly as before, and any
  other id is still refused. `config-v13.sh` is unchanged, so the brief's STOP did not arise and **no Q-155-95 is
  drafted** (section 2).
- **Deferred v13 nits:** all of them are applied: fix 8's list plus fix 9's M-1 and S-1..S-3 (section 3). None is
  carried and none is open.
- **Self-test:** a new block **19r** (14 cases) is in section 19. By hand it gave **9 PASS / 5 FAIL on the old lib**
  `e241fd1c` and **14 PASS / 0 FAIL on the new lib** `e8e4b48b`, as predicted. The nit cases (6m, 26, 27) gave **82 PASS,
  0 FAIL**, as predicted. The full self-test was not run; the Close runs it.
- **Dry reading:** `docs_hops /home/user/js-sjl155 f711a2b0… 541ebb42… 3c` gives **rc 0 with exactly one hop line**
  `hop f711a2b02da8036ccb28cb61110dc5f4b7db6e76 docs-only (parent 541ebb420a0f28a27d2f58e04be6d204b8badc87)`. Under the
  old list the same call gave rc 1 (`b1/r3/docs-hops-r3.txt` 977f6837).
- **Cont list** is now `c7ab3a9b3cb0632dd3333776c4f6aa07a22dff4075c916f96f88548690a2363f` (1210 entries), after two
  batches. The backup is unchanged at f1b09a87; this stage pushed nothing.

## 1. Re-entry and the first cont batch (log lines 1-6)

- **State at re-entry** matched the brief (log line 2):
  - main 18345e2b, Broiler.VM 731c0afc, both with porcelain 0;
  - the worktree's `sjl-15-5` = R3 f711a2b0 (parent 541ebb42), clean;
  - the backup at f1b09a87 (ls-remote); gated `none 2026-12-15T13:11:49Z`; running-stages b58bc155;
  - list 91cb181a (26 OK); MANIFEST e014fa8d (44 OK); cont list 20f61e46 (1193); live empty.
- **Copies:** the S-7 copy `b1/notes/v13-fix10-running-stages-b58bc155.txt` was made first. Dated copies were made of
  `b1/notes/plan.md` (3fe53ad4), `sjl-rest2/plan.md` (b7b6e57d) and the records file (14510f84). Each is mode 0444 and
  cmp-equal to its source (log line 3).
- **running-stages.txt** was rewritten as the header plus one row, first column `v13-fix10`, text `v13 fix 10 (130a)`.
  Its sum is 7790e7a0 and it is left in-stage (log line 4).
- **First batch** (2026-12-15T14:32:40Z, (lxxi)(5)) listed seven entries:
  - `RB-12-actions.log` 4e5ad281 and `RB-12-report.md` 323aedcf;
  - the dated copy of `b1/notes/plan.md` and the S-7 copy;
  - `rb12-wf-output.md` c8eb175d (out of backups);
  - the dated copies of plan.md and the records file.
  The cont list went to 8c20bfd1 (1200), and HASHCHECK was OK 8 of 8 (log line 5).
- **READING:** `rb12-wf-output-paper.md` bba692b1 was already listed (RB-12's first batch, L1283). It is therefore not
  listed twice, and its HASHCHECK is OK (log line 6).

## 2. 130a's change (item 1)

### 2.1 How it worked before (log line 7)

- **Where docs_hops is called.** `docs_hops` (lib-v13.sh L287-L321 at e241fd1c) is called only by `run-step-v13.sh` L132,
  in the step head outside the reference: rc 2 becomes 91, any other non-zero rc becomes 2, and each hop is written to
  `env.txt`. `commit-candidate-v13.sh` does not call it (grep: 0 lines).
- **Where the constants live.** `DOCS_HOP_IDS`, `DOCS_HOPS_MAX` and `STEP_INPUT_PATHS` are set in `config-v13.sh`, which
  `lib-v13.sh` sources at L14. This is inferred without reading config:
  - none of the 25 other listed files assigns them (grep of every assignment form: 0);
  - spec 5.8 lists them among "v13's constants";
  - README calls config the single file of constants;
  - the old run printed `only 3a 3b`.
- **Hop count per id:** there was none. One counter, against `DOCS_HOPS_MAX` = 3, applied to every id in `DOCS_HOP_IDS`.
- **How a hop is checked.** "Docs only" is `git diff --quiet <p1> <hop> -- . ':(exclude)docs'`. "No step input" is the
  same diff, run for each path of `STEP_INPUT_PATHS`. A 3-parent hop must be the recorded merge.

### 2.2 The mechanism chosen (log lines 8, 16, 17; `v13/work/fix10-edit/lib.diff` cba5637b, 14 added / 8 removed)

- **The new constant.** Before `docs_hops`, `DOCS_HOP_ONE_IDS="3c"` is added with a two-line comment naming v13 fix 10
  and 130a. It sits in lib, not in config, as lib's own `DOTNET_PASS_NAMES`, `DOTNET_SYS_PATH` and `CLEAN_PASS_NAMES`
  already do.
- **How docs_hops uses it.** A second id loop sets `ok=1 one=1 max=1` for an id in that list. The step bound reads `$max`,
  which stays `DOCS_HOPS_MAX` for 3a and 3b, so their messages and behaviour are byte-identical. The merge branch now
  begins `[ "$one" = 0 ] || { echo "docs-hops FAIL: $c is a merge; commit $id may stand over one docs-only commit only
  (130a)"; return 1; }`. The docs-only and step-input checks are unchanged and run for 3c's hop as for any other.
- **The refusal for other ids** keeps its old prefix (`docs-hops FAIL: commit <id> may not stand over docs-only commits
  (only 3a 3b: the merge and R1 before 3a, R2 before 3b; 87a, 97a`), and now ends `; and 3c over one docs-only commit, R3
  before 3c; 130a)`. 19q's pattern still matches it.
- **Comment and texts** were updated, each with a dated note naming 130a:
  - the `docs_hops` comment;
  - spec 1.2 item 8, 5.8 (after the constants, near the old L1107) and N-23 (both cells);
  - README R-26, the 1.2 items 7-9 row, the self-test row and a fix 10 history paragraph;
  - spec's fix 10 header paragraph.
  Log lines 27 and 29; diffs `readme.diff` d207da64 and `spec.diff` 8c14558a.

**Alternatives not taken:**
- (a) `DOCS_HOP_IDS="3a 3b 3c"` with a per-id hop count table in `config-v13.sh` (e.g. `3a:3 3b:3 3c:1`). This follows
  (lxx)'s words to the letter and keeps every hop id in one file. It needs `config-v13.sh` edited, which this stage may
  not read or edit, so it would have been the STOP and Q-155-95.
- (b) A general per-id table held in lib: more machinery than one id needs.
- (c) Putting 3c under `DOCS_HOPS_MAX`: three hops, wider than 130a's "at most that one".

## 3. The deferred v13 nits (item 2; (lxviii)(2))

| # | Nit (source) | Change | Shown by |
|---|---|---|---|
| 1 | fix 8 M-1 = S-1 and fix 9 M-1: mk-admit L9 and L81 (was L78) say rc 2; the refusals are `sys.exit(<str>)`, rc 1 (v13-fix8-report.md L511, L541; v13-fix9-report.md L451, L478) | "rc 1, with the reason" at L9 and L81 (comment and docstring only) | `mk-admit.diff` 516f0e1f; 26h and 27g assert rc 1 (harness, 82 PASS) |
| 2 | fix 8 S-3: 26h loads the copy without `-B` (fix8 L521, L543) | `python3 -I -B` in both R125 calls | harness: no `__pycache__` under its ROOT (log line 35) |
| 3 | fix 8 M-3: no 6m `cmp` (fix8 L513, L544) | 6m gains a byte-for-byte `cmp` of the written list with the listed `admit-v13.tsv` (runs only with `--read-merged-lists`) | harness 6m: 3 PASS; README step 1 reproduces fec84c53 from 18345e2b |
| 4 | fix 8 S-2: 26b not tied to 95a4e21b (fix8 L520, L545) | 26b gains the sum of the real list less 125a's and 129a's rows, from line 2 on: `6a542083…`, which equals pre-fix-8's 95a4e21b from line 2 on | harness 26b PASS; computed from `v13/work/pre-fix-8/scripts/admit-v13.tsv` (log line 21) |
| 5 | fix 8 S-4 (a): which keys are away; (b) a reference-side miss; (c) 26h's own printf (fix8 L522, L546) | (a) 26c checks the 6 away keys by name; (b) new 26i: the reference's 3a-24 answer is replaced and 3a's is kept, so it stops on both sides; (c) answered by item 3's 6m `cmp` | harness: 26c PASS; 26i 5 PASS, `f26-now-i-check-step.txt` 0e29cedc (`SUMMARY d stop=2 note=56 rows=30 rc=10`) |
| 6 | fix 8 R-6: the admit header names only Broiler.JS (fix8 L519, L545) | mk-admit's header line also names the two dated texts. `admit-v13.tsv` was regenerated by README step 1, 50e926de -> fec84c53, **line 1 only** (`admit-diff.txt` 03e2e172: `1c1`); `tail -n +2` of old and new hash the same | log line 25; 6m `cmp`; check-step `load_admit` skips `#` lines (L524), so no verdict can move |
| 7 | fix 8's open documentation items (fix8 L212-L213, L547-L549): README's per-fix history paragraph, step 5's list history, spec's header paragraph, an N-row | README gains paragraphs for fixes 8, 9 and 10 and step 5's history for fixes 8-10; spec gains header paragraphs for fixes 8-10 and rows N-36 (125a) and N-37 (129a) | `readme.diff`, `spec.diff` (log lines 27, 29) |
| 8 | fix 8: selftest L2 says "items 1-18" (fix8 L550) | "items 1-27" | `selftest.diff` b8ec202c |
| 9 | fix 9 S-1: no case for mk-admit's both-texts refusal (fix9 L458, L481; reviews L131-L138) | new 27i: `show`, `dated_125a` and `dated_129a` are stubbed to share one key, and `main()` runs on the copy under `$M27` with `--out` set to the copy's own `admit-v13.tsv` | harness 27i: 3 PASS (rc 1, the refusal text, nothing written) |
| 10 | fix 9 S-2: no 26g-like case in 27 (fix9 L459, L481; reviews L140-L147) | new 27h: the real list with no allow file | harness 27h: 2 PASS, `f27-now-h-check-step.txt` c4f2b1cf (`SUMMARY d stop=4 note=4 rows=5 rc=10`) |
| 11 | fix 9 S-3: 27f's diff count, 27g's "nothing returned", 27a's rc (fix9 L460, L482; reviews L149-L156) | the three asserts were added | harness: 27a, 27f and 27g PASS |

**Not applied, carried or open:** none. No nit changes what a step compares, a reference row or an admit row. Item 6
changes `admit-v13.tsv`'s bytes, and so its sum, in its comment line only. That sum is the one 3c's step heads will
print. Session item 2 covers it.

## 4. New v13 list and MANIFEST (item 3; log lines 14, 24, 31)

- **Intermediate lists.** Both are kept and listed:
  - `9b0f97bf` (log line 14): only the self-test changed. It served the old-lib harness, whose lib is e241fd1c.
  - `b320e1b4` (log line 24): lib, mk-admit and the self-test changed. It served the admit regeneration.
- **Final list `d2705d11`.** Against 91cb181a, five sums differ:
  - README.md 051fe4a0 -> a714c3ee
  - admit-v13.tsv 50e926de -> fec84c53
  - lib-v13.sh e241fd1c -> e8e4b48b
  - mk-admit-v13.py e73f7447 -> 9deef5bb
  - selftest-v13.sh 5c717ec2 -> b79ad48d
- **MANIFEST** went e014fa8d -> b246c5f0: those five files and spec-v13.md 0787320a -> 0439a6b6.
- **Unchanged:** `config-v13.sh` b80deee2, check-step, run-step, launch, commit-candidate and every other file.

## 5. Self-test (item 4)

- **Section:** 19, where `docs_hops` is tested (19k-19q). Block **19r** is selftest-v13.sh L2576-L2605 in b79ad48d,
  between 19q's last cleanup and section 19's closing `unset`.
- **How it reads the real commits.** `$ROOT/st19r.git` is a throwaway bare store whose `objects/info/alternates` names
  `/home/user/broiler.js/.git/objects`. Only objects are read: no ref, no checkout, and the worktree is not used. Objects
  are written only into the throwaway store.
- **Cases:**
  - the four real commits are readable;
  - 19r1: 3c over R3 to 3b gives rc 0 and exactly one hop line;
  - 19r2: 3d is refused;
  - 19r3: 3b over R2 to 3a gives rc 0 and one hop;
  - 19r4: 3c over two docs-only commits is refused (`not reached within 1 first-parent steps`);
  - 19r5: 3b over the same two passes with two hops;
  - 19r6: 3c over one commit that changes the probe harness is refused (`a step input`);
  - 19r7: 3c over a merge is refused.
- **Harness results:**
  - **old lib** e241fd1c: 9 PASS, 5 FAIL (19r1 x2, 19r4/6/7 reasons); `harness-old.out` e0b3fc3f; log line 15.
  - **new lib**: 14 PASS, 0 FAIL; `harness-new.out` 1fcddd8d; log line 32.
- **Unchanged cases:** 19k-19q are not changed. The new lib keeps their texts (section 2.2), and the Close's full run
  takes them.
- **Nit harness:** 6m, section 26 (39) and section 27 (40) gave 82 PASS, 0 FAIL; `harness-nits.out` 0cf23b86; log
  line 35.
- **t calls** went from 719 to 749: 14 in 19r and 16 for the nits. Predicted full run: **806 passed, 0 failed**. That is
  fix 9's 777 plus 29: the new 6m line does not run without `--read-merged-lists`.

## 6. Dry reading (item 5; log line 37)

| Call | List | Output | rc |
|---|---|---|---|
| `docs_hops /home/user/js-sjl155 f711a2b0… 541ebb42… 3c` | d2705d11 (new) | `hop f711a2b02da8036ccb28cb61110dc5f4b7db6e76 docs-only (parent 541ebb420a0f28a27d2f58e04be6d204b8badc87)` (`v13/work/fix10-dry/docs-hops-r3-3c.txt` b396205b) | 0 |
| the same (RB-12) | 91cb181a (old) | `docs-hops FAIL: commit 3c may not stand over docs-only commits (only 3a 3b: …)` (`b1/r3/docs-hops-r3.txt` 977f6837, read only) | 1 |

## 7. Cont batches and scan (log lines 5, 38, 40)

- **Batch 2** (2026-12-15T14:50:25Z) listed 10 entries:
  - the lists 91cb181a, 9b0f97bf and b320e1b4;
  - the file lists of pre-fix-10, fix10-edit, fix10-harness and fix10-dry;
  - the final list and MANIFEST builds;
  - the dry reading.
  The cont list went to c7ab3a9b (1210), and HASHCHECK was OK 10 of 10.
- **Not listed** (left for the Close): this report, the log, and the throwaway stores `v13/work/fix10-st/` (89 files,
  6.8M).
- **Scan** of the 125 new files: 0 secret values (names only); 0 model-shaped tokens. The only address-shaped lines are
  selftest-v13.sh's 5 pre-existing fixture lines; none is in the added lines.

## 8. Departures and slips (all recorded in the log)

- **Planned, by `lib dep` at the time:** the three by-hand harnesses (actions L9703, L9726, L9745).
- **Late DEPARTUREs**, both read-only and writing nothing:
  - log line 33: a stray `<(true) 2>/dev/null` trailing command;
  - log line 39: a stray `2>&1 | head -0`.
- **CORRECTIONs:**
  - log line 19 (an approximate stamp);
  - log lines 23, 28, 30 (counts and wording in edit lines);
  - log line 36 (6m's line numbers);
  - log line 41 (two minute-only stamps).
- **Note:** log line 12 records the `sec19r.sh.in` write late; its reading line is the predictions line 11.

## 9. For the session (recommendation first)

1. **130a's mechanism is lib-held.** (lxx) reads "DOCS_HOP_IDS gains 3c", but `DOCS_HOP_IDS` lives in `config-v13.sh`.
   - Recommended: rule that 3c's one-hop allowance in `lib-v13.sh` (`DOCS_HOP_ONE_IDS`) meets 130a and (lxx). The owner's
     words ("lets 3c sit on top of at most that one docs-only commit, which touches no test input") are met exactly, and
     config stays untouched.
   - Alternative not taken: the config route (section 2.2 (a)), with an owner question Q-155-95 and a config edit under a
     named exception.
2. **admit-v13.tsv's sum moved** (50e926de -> fec84c53) for its header line only.
   - Recommended: record it. 3c's step heads will print fec84c53. No admission or allow row changes, and b1/c3b-r's
     records stand.
   - Alternative not taken: carry R-6 again and keep 50e926de.
3. **19r reads the real `$REPO` object store.** It does so read only, through an alternates file. Its header and the
   spec say so.
   - Recommended: accept it. Sections 26 and 27 already read real records.
   - Alternative not taken: a fake chain only, which would not show R3 itself.
4. **Throwaway stores in `v13/work/fix10-st/`** (6.8M; their two index files hold R3's tree).
   - Recommended: keep them out of the backup and out of the cont list.
   - Alternative not taken: remove them at the close.
5. **The two late DEPARTUREs** (read-only stray forms).
   - Recommended: accept them as late departures, with no retake.
6. **For 3c's planning:** `B1_LIST_SHA256` = d2705d11. `docs_hops WT <3c's parent R3> 541ebb42 3c` gives rc 0 with one
   hop. A3_PREV is b1/c3b-r (label map ec12c563).
7. **running-stages.txt** is left in-stage (v13-fix10, 7790e7a0) for the review and the Close. This log and this report
   are not listed yet.

## 10. Owner question drafts

None. `config-v13.sh` needed no edit and nothing outside v13 changed, so no Q-155-95 was drafted. New owner questions
still start at Q-155-95; Q-155-78, -81 and -84 remain drafted and unasked.

## 11. Every file of this round, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (347 lines) | e8e4b48b008627a93accac91d70e1ffa99874055b0e0cfead6078a1c0b320cdb |
| v13/scripts/mk-admit-v13.py (318 lines) | 9deef5bb6869662c9a7a0ae00207f79d53b0a27e17fbc876303943f67219e734 |
| v13/scripts/selftest-v13.sh (2655 lines) | b79ad48d7e17d7f7df38f3f5b17ca831b89d50aff139a2a3802710ded63202d5 |
| v13/scripts/README.md (577 lines) | a714c3eecae63647c00f51c9bdfbe9fab76c2fe3c1ffbc550ae7940d3ccf8d60 |
| v13/scripts/admit-v13.tsv (2336 lines) | fec84c53424b19943461e7f4055037c621c655690cbeae49b2f9a16b90181b45 |
| v13/spec-v13.md (1653 lines) | 0439a6b66147042c36fb4b2e6509c61acd632dc6710c65bc7e4c91ccf52ab8c7 |
| v13/scripts-sha256-v13.txt = fix10-edit/list-final-build.txt | d2705d115d80b35012950a0617ff9c7edb262970156ca68a1fab719beca1adb6 |
| v13/MANIFEST.sha256 = fix10-edit/MANIFEST-final-build.sha256 | b246c5f034cff4c8004d72997e510baaf8a68856ada2a57918ef94fdb3c0542b |
| v13/work/list-91cb181a.txt | 91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672 |
| v13/work/list-9b0f97bf.txt = fix10-edit/list-intermediate-1-build.txt | 9b0f97bf55ee674460e989128252bd0fd641944531498975c27af0d22dcf14ce |
| v13/work/list-b320e1b4.txt = fix10-edit/list-intermediate-2-build.txt | b320e1b4dbcc5d0d41cab85f73c3f362b28d429a4be33d477257067e771cf42f |
| v13/work/pre-fix-10-files.sha256 (29) | 5b2a2ed6c6bb9bb7a7b5d09db749083d7253a202e6c4675837f36f2f84285426 |
| v13/work/fix10-edit-files.sha256 (12) | 9dfa2ea7c1b88cacebcfdcd3b3ae56f3285831e1749948df2e6deadc337ace80 |
| v13/work/fix10-harness-files.sha256 (5) | 8b6c836e6dddafc390765bd4f3b133f29b4a5c85d3767e3ab6e66b290f0d298a |
| v13/work/fix10-dry-files.sha256 (1) | 21a03a613899a8d120065741a4da1417bfccdb033a823cbff05380918556bd52 |
| v13/work/fix10-dry/docs-hops-r3-3c.txt | b396205b1a970efa42f9cf6958117e9d8a50218ea183567ab7a692fd1bc1bec3 |
| v13/work/fix10-edit/lib.diff | cba5637bd0b23ae1c67abcbb185160bdccc2b05083f6f9c500a1601df186b4a8 |
| v13/work/fix10-edit/mk-admit.diff | 516f0e1fb9d8b7eb63216750d36bf5c52b54cce96370e62a2c0f0021a543e1c7 |
| v13/work/fix10-edit/selftest.diff | b8ec202c7395252dfd69097ae62f9b36e1feea01b79c36ff741265be1ab27793 |
| v13/work/fix10-edit/readme.diff | d207da64623bf1528494189d1a7d326c26253260ebe92ae7ab04ee52df6e9ae7 |
| v13/work/fix10-edit/spec.diff | 8c14558abb385beeb0d1006310d416e4c9e707f56b646b75226409cb0ee3782c |
| v13/work/fix10-edit/admit-diff.txt | 03e2e172162722011bdb8e6749974a43475bbb59fc76faf1bd939caf4cf53336 |
| v13/work/fix10-edit/regen.out | 60b752d6fee5aac4cef6c8a643abde83d35e9e97ef728174ee77b855d158aca9 |
| v13/work/fix10-edit/sec19r.sh.in | 750cdb4f496bcc70485dc3585103a02ecf33162e2187659899147325bfa469a2 |
| v13/work/fix10-harness/harness-old.out | e0b3fc3f755a7330fe7f41f3ac235612ae5d3cf9aa415314ae57bf1a95109a9c |
| v13/work/fix10-harness/harness-new.out | 1fcddd8d155416de26b958a29b211e19de272bdcdb0538ea440f8a036bceba7c |
| v13/work/fix10-harness/harness-nits.out | 0cf23b869f55988f30ac5295dceada82229225b99fca6343d0c6494da8adaaee |
| v13/work/fix10-harness/f26-now-i-check-step.txt | 0e29cedcd25ce39a2a8e8af5adcfe5b8034e3321c7fb9f3ec97abf46deb1f473 |
| v13/work/fix10-harness/f27-now-h-check-step.txt | c4f2b1cfb1eb93f4422d8dcc3ae3998201b2c3d5785a51ca89e3a3c627f30698 |
| b1/notes/v13-fix10-running-stages-b58bc155.txt (S-7) | b58bc1552e431d8fc39222b38bca634985df94935125ec1e448dd2b4d67e99fc |
| b1/notes/v13-fix10-notes-plan-3fe53ad4.md | 3fe53ad41bae0325188e12d31d6c793fc498d4499570b22af8a30f89ffe83bdc |
| b1/notes/v13-fix10-plan-b7b6e57d.md | b7b6e57d562d1e2c640292add27bdeab7776da65e1b36b33a06fc6d4e6be3252 |
| b1/notes/v13-fix10-records-14510f84.md | 14510f8403259b8b6b4f433dcd738bb4155c7b7db4a93b578cf26c5dded6a6e2 |
| sjl-rest2/running-stages.txt (in-stage) | 7790e7a0bec5a1cc5b829482a522ffcdc419fe5c3474f2eef74f4ca839f41024 |
| b1/scripts/scripts-sha256-cont.txt (1210) | c7ab3a9b3cb0632dd3333776c4f6aa07a22dff4075c916f96f88548690a2363f |
| b1/notes/v13-fix10-actions.log, this report | in the log's last line (still written) |

`v13/work/pre-fix-10/` holds the pre-fix copies: 25 scripts (config excluded), spec, OWNER-QUESTIONS, MANIFEST and the
list.

## 12. Review and close

Written by the closer of v13 fix 10. Every action of the close has a UTC line in `b1/notes/v13-fix10-actions.log`, from
line 44 (CLOSE START). The close's V13CHECK lines are in `b1/notes/actions-v13.log` from L9854. The three review lenses
(mechanism, records, selftest) are kept as data in `b1/notes/v13-fix10-reviews.md` (sha256
`90c858df163c65f50c3d1ddf93eb445819eb6b0d343e7426968a3d960d2b71d2`, 214 lines), with the closer's IDs M-1 to M-3, R-1 to
R-6 and S-1 to S-5.

The close fixed all four should-fix findings (M-1, R-1, R-2, S-1) and answered every nit. Four findings in the self-test
case (M-1, M-2, S-4 and S-5's first part) and R-1/R-4 (in the texts) changed v13 files, so **the list changed at
the close** and the fixer's items (3) (list and MANIFEST) and (5) (dry reading) were redone. `lib-v13.sh` (130a's
mechanism), `mk-admit-v13.py`, `admit-v13.tsv` and `config-v13.sh` did not change at the close.

**Nothing gated ran.**
- There was no launch-v13, run-step, wrap, build, dotnet or node by hand. The self-test's own fake-mode calls are README
  step 6's procedure (reading (xix)).
- There was no push before the closing backup, and no fetch (ls-remote only). `config-v13.sh` was not read by hand: it was
  hashed only (the list's `sha256sum -c`, `lib-v13.sh v13c`, the MANIFEST build), and the close's bash -n loop left it out.
- `b1/r3`, `b1/c3b-r`, `b1/c3b-g`, `b1/c3a-r` and `$REF` were not written. The main checkouts and the worktree were only
  read (git reads with `GIT_OPTIONAL_LOCKS=0`).
- At the start (log line 46): gated.txt `none 2026-12-15T13:11:49Z`; no dotnet, node, MSBuild or VBCSCompiler process;
  live() empty; the worktree at R3 f711a2b0 (porcelain --ignored 0), main at 18345e2b and Broiler.VM at 731c0afc
  (porcelain 0); the backup tip f1b09a87 (ls-remote); list d2705d11 (26 OK); MANIFEST b246c5f0 (44 OK); the cont list
  c7ab3a9b (1210 entries).

### 12.1 Result

- **Final B1_LIST_SHA256 = `c67f0b3d9b035e58a1a049848e50bb39ac560633858021096143fa33d2d90407`** (26 entries, -c 26 OK).
  Against the fixer's d2705d11 two sums differ: `selftest-v13.sh` b79ad48d -> `cb39e80d`, `README.md` a714c3ee ->
  `97f997e0`. MANIFEST `525163c4b2e86f98c0f7e4e1b35a4cbb26298769a65b8fd5bb4e03b02df413d9` (-c 44 OK), which also takes
  `spec-v13.md` 0439a6b6 -> `7638a510`. The fixer's list is kept as `v13/work/list-d2705d11.txt` (log lines 55-57).
- **Self-test (README step 6):** `B1_LIST_SHA256=c67f0b3d... bash v13/scripts/selftest-v13.sh` gave **rc 0, 809 passed,
  0 failed** (log line 60), as predicted (the fixer's 806 plus the close's 3 new lines).
  - It ran right after the pair lib-v13.sh, selftest-v13.sh (actions-v13.log L9861-L9862, OK).
  - **The 17 PASS lines named 19r were checked by name** (S-2): 19r, 19r1 x2, 19r2 x3, 19r3 x2, 19r4 x2, 19r5, 19r6 x2,
    19r7 x2, 19r8 x2. Section 19 66 PASS, section 26 39 PASS, section 27 40 PASS. 0 FAIL lines.
  - SELFTEST-LIST start and end both read `c67f0b3d... 26 OK`. planted.log has 229 `absent` lines and the 3 controls
    `present`. stderr was empty.
  - Transcript: `v13/selftest/selftest-v13-c67f0b3d-close.out`, sha256
    `d6c7f0503a47a8e1e3b041162dd9b351557695771be3db7e1067c0551215d9c7` (843 lines), byte-identical to the console
    (`v13/work/fix10-close/st-run/console.out`) and to the run copy. The run folder
    `v13/selftest/run-20261215T151011Z-14118` is kept, as fixes 7-9's closes kept theirs.
  - The cont-listed `v13/selftest/selftest-v13.out` was side-copied before the run and restored after it, to 8e162b49.
- **The real repository's store was not written by the self-test** (S-1): `count-objects -v` (count 2440, in-pack 47361,
  packs 3, garbage 0), `for-each-ref` (7 refs, its output hashing to baac4f8b) and `cat-file -e` (19r's blobs b540ab7e,
  a9e5c882 and the new 32b76cb0 all absent) were the same right before and right after the run
  (`st-run/real-store-before.txt` 3d0f9d8d, `real-store-after.txt` 352949c3), and nothing under its objects, refs or logs
  is newer than 14:31:00. They were also the same at the close's pre-check and at the selftest reviewer's 14:57:32Z read.
- **Dry reading redone under c67f0b3d** (log line 58): `docs_hops /home/user/js-sjl155 f711a2b0… 541ebb42… 3c` gives rc 0
  and the one line `hop f711a2b02da8036ccb28cb61110dc5f4b7db6e76 docs-only (parent 541ebb420a0f28a27d2f58e04be6d204b8badc87)`;
  `v13/work/fix10-close/docs-hops-r3-3c.txt` is byte-equal to the fixer's b396205b (lib unchanged).
- **Secret-value scan, cont batch and backup:** their results are in the action log's lines after this section was
  written. This report is itself in the batch, so it cannot carry the cont list's sum after the batch or the backup tip.

### 12.2 Findings and outcomes

| # | Finding (severity) | Outcome |
|---|---|---|
| M-1 | 19r reads the real store in every default run; under `set -euo pipefail` a missing object would stop the whole self-test; the path comment says `$REPO` but the line does not use it (should-fix) | **Fixed** (fix 10's own case, so in scope rather than carried). The readability count is kept in `N19R`; 19r1-19r8 run only when it is 4, else each records one FAIL line and the script runs on: no unguarded git call is left in 19r. The path stays written out, as 6m's is, and its comment now says it is the real repository of spec 0.2. Spec section 7 item 19 and the README self-test row now say every default run reads the real object store, read only. Run: 809/0. |
| M-2 | No 19r case for 3c over one hop that changes a path outside `docs/` (nit) | **Fixed:** new 19r8. Commit Z (R3's tree plus `x19r8.txt` at the root, parent 3b, made in the throwaway store) is refused, rc 1, reason `changes paths outside docs/ against its first parent`. PASS x2. |
| M-3 | run-step's header comment (L9, L13) still says hops are for the merge and R1 only (nit) | **Holds; carried, not changed.** run-step is unchanged under (lxxi)(6) (128f03b2). Carried as a wording nit to the next v13 change that touches run-step (12.3 item 6). |
| R-1 | (lxx) reads "DOCS_HOP_IDS gains 3c"; the fixer put 3c in a lib-held `DOCS_HOP_ONE_IDS` and left config's `DOCS_HOP_IDS` unchanged; the texts state this as settled (should-fix) | **Fixed in the texts; the ruling is the session's** (12.3 item 1). README and spec gain dated close notes: a close paragraph read with every fix 10 note (README: the fix 10 paragraph, step 1, step 5, the 1.2 items 7-9 row, the self-test row, R-26; spec: 1.2 item 8, 5.8, 7 item 19, N-23), plus notes in R-26 and spec 1.2 item 8. They say the lib form is the fixer's reading of (lxx), pending the session's ruling, and that the config route would need an owner question and a named exception. The close did not wait for the ruling: the brief directs the close, the STOP condition (a needed config edit) did not arise, and nothing gated can use the list before the session plans 3c. 3c's first gated step should follow the ruling. A contingent owner draft is in 12.4. |
| R-2 | Three harness calls restated rc_of with `2>&1` and were not disclosed (should-fix) | **Fixed (records).** Log line 48 is a late DEPARTURE naming the three calls and their exact times (14:40:44Z, 14:48:00Z, 14:49:22Z; transcript #76, #144, #152, checked by the closer's own scan of the transcript). Each wrote only into `last.out` under its harness ROOT in sjl-rest2. The same line corrects section 8's count: the fixer's stray forms are five (log lines 33 and 39 and these three), plus R-3 and R-5. |
| R-3 | The fixer's `bash -n` loop over `scripts/*.sh` parsed `config-v13.sh`; (lv) names hashing only (nit) | **Recorded and put to the session.** Log line 50 is a late DEPARTURE (14:47:40Z, #142), pending a session reading; fixes 8 and 9 did the same. The close's own bash -n loop left config out. 12.3 item 4. |
| R-4 | The allowance is by id and count, not pinned to R3; the texts' parenthesis and section 9 item 1 read as if it were (nit) | **Fixed in the texts and put to the session.** The close notes say the allowance is by id and count, as 3a's and 3b's are, and R3 is the case it was made for, not an id it checks. 12.3 item 2. No code change. |
| R-5 | The admit regeneration's chain was lib, lib, lib, mk-admit, then clean-env, one check fewer than R2's chain (nit) | **Recorded:** log line 49, a late DEPARTURE (14:45:12Z, #116). Read only of listed bytes; every V13CHECK OK; fec84c53 is reproduced byte for byte by 6m's cmp in the fixer's nit harness. No retake (12.3 item 3). |
| R-6 | Log line 26 and the first README edit share the second 14:46:00Z; lines 33 and 39 lack exact times (nit) | **Corrected:** log line 51 states the shared second (#119 result 14:46:00.834Z, #120 issued 14:46:00.806Z) and gives line 33's times (14:48:19Z-14:48:21Z, #147) and line 39's (14:50:51Z, #161). The edits are wording only and are not retaken. |
| S-1 | No read of the real store's refs and objects before and after the 19r harnesses; log line 10 names no read (should-fix) | **Fixed (records and the close's run).** Log line 53 corrects line 10 with the reads that show it (the selftest reviewer's at 14:57:32Z and the close's pre-check at 15:04:44Z, log line 46). The close recorded `count-objects -v`, `for-each-ref | sha256sum` and `cat-file -e` absences right before and right after its full self-test, both before backup-v13.sh: equal (12.1). |
| S-2 | The 19r harness did not run in the self-test's own environment (nit) | **Answered:** the close's full run is that evidence, and all 17 19r PASS lines (14 of the fixer's, 3 new) were checked by name. |
| S-3 | 6m's new cmp line runs only with `--read-merged-lists` (nit) | **Recorded, not run:** M-3's coverage (fix 8's) rests on the fixer's nit harness (`harness-nits.out` 0cf23b86, 6m 3 PASS) and README step 1's reproduction of fec84c53. The close did not run the self-test a second time with the flag (12.3 item 6). |
| S-4 | Header L5 says the self-test "never touches the real $REPO" (nit) | **Fixed:** L5 now says it never writes to the real `$REPO` (19r, and 6m with `--read-merged-lists`, read its objects only); three close lines after fix 10's header lines name 19r's read and its guard. |
| S-5 | 19r2 checks only the old prefix; 3c's hop is not run through run-step (nit) | **First part fixed:** 19r2 also asserts the refusal ends `; and 3c over one docs-only commit, R3 before 3c; 130a)`. **Second part answered:** run-step is unchanged; its rc mapping and env.txt hop line are covered by 19k, 19l and 19q. |
| Disclosures | The reviewers' own slips: the mechanism reviewer's three `*.sh` greps read `config-v13.sh` (one printed a config line); the records reviewer's two `2>&1` reads; the selftest reviewer's note of the worktree admin folder's mtime (14:55:24Z) | **Recorded for the session** by log line 52, a late DEPARTURE with the window after 14:53:23Z and before 15:00:41Z (the mechanism reviewer's "about 14:3x" is withdrawn as a stamp). Each wrote nothing. The closer does not repeat or use the config line. The 14:55:24Z mtime is recorded unattributed (log line 46). |

The close's own slip: a `find / -name <transcript name> ... 2>&1 | grep -v ...` while locating the fixer's transcript,
recorded at once as a late DEPARTURE (log line 45; the call ended 15:03:44Z). It read directory names only and wrote
nothing.

### 12.3 For the session (not owner points; recommendation first)

1. **R-1 and the fixer's section 9 item 1: where 3c's one-hop allowance lives.** Recommended: rule that
   `DOCS_HOP_ONE_IDS="3c"` in `lib-v13.sh`, beside `docs_hops`, carries out (lxx)'s "DOCS_HOP_IDS gains 3c". It gives
   130a's "at most that one docs-only commit, which touches no test input" exactly in effect (with item 2's reading),
   leaves config untouched, and is reviewed and self-tested (809/0, 19r1-19r8). 3c's first gated step should follow
   this ruling.
   - Alternative not taken: the config route (`DOCS_HOP_IDS="3a 3b 3c"` with a per-id hop count in `config-v13.sh`). It
     follows (lxx)'s words to the letter but needs a hand edit of config under a named exception, so an owner question
     (the contingent draft Q-155-95 in 12.4) and a v13 fix 11 (new list, self-test, review) before 3c's first gated step.
2. **R-4: by id and count.** Recommended: record that 3c's allowance is by id and count, like 3a's and 3b's (any one
   non-merge docs-only commit touching no `STEP_INPUT_PATHS`), not pinned to R3's id; R3 is the case it was made for.
   - Alternative not taken: pin R3's id (a lib change, a fix 11), which neither 3a's nor 3b's hops have.
3. **The stage's slips as late departures, no retake:** the fixer's five stray forms (log lines 33, 39, 48), R-5's
   regeneration chain (line 49), the reviewers' slips including the mechanism reviewer's config greps (line 52), and the
   closer's `2>&1` (line 45). None wrote anything outside sjl-rest2's harness folders; no result depends on them; the
   close's full self-test retook 19r and sections 26-27 in the self-test's own text.
   - Alternative not taken: retake the harnesses and the regeneration in the full forms. They would read the same bytes.
4. **R-3: `bash -n` over the listed shell scripts.** Recommended: rule that a syntax-only `bash -n`, which shows,
   sources and runs nothing, falls within (lv)'s reading for fixes 8-10's past loops, and that later briefs leave
   `config-v13.sh` out of such loops, as this close did.
   - Alternative not taken: keep fixes 8-10's loops as departures only (log line 50 already records fix 10's).
5. **The fixer's other section 9 items, as recommended there:** (2) `admit-v13.tsv`'s sum moved 50e926de -> fec84c53 for
   its `#` header line only: record it; 3c's step heads print fec84c53; no admission or allow row changes. (3) 19r reads
   the real store, read only: accept it, now guarded (M-1). (4) `v13/work/fix10-st/` (6.8M, the fixer's throwaway stores)
   stays out of the backup and the cont list, as do the close's self-test run folder and `fix10-close/pre/selftest-v13.sh`
   and `selftest-v13.sh.cb39e80d` in the backup (their fixture addresses fail backup-v13.sh's hygiene; held by their
   sums). Alternatives not taken: carry R-6 again; a fake chain only; removing the stores.
6. **Carried nits:** M-3 (run-step's header comment) to the next v13 change that touches run-step. S-3: no extra
   `--read-merged-lists` run; a later close that runs the self-test may run it once with the flag. Alternative not
   taken: change run-step now (wider than (lxxi)(6)).
7. **The worktree admin folder** `/home/user/broiler.js/.git/worktrees/js-sjl155` has mtime 14:55:24Z, inside the
   reviewers' window; its index, HEAD and logs are unchanged and the worktree is clean. Recommended: record it
   unattributed, as (lxvii) did for the sjl-rest2 mtime.
8. **For 3c's planning, once item 1 is ruled:** `B1_LIST_SHA256` = c67f0b3d; `docs_hops WT <R3> 541ebb42 3c` gives rc 0
   with one hop; A3_PREV b1/c3b-r (label map ec12c563); 90a's step-c leniency ends at 3c.
9. **What the backup carries:** this report, the log up to its staging line, the reviews, the S-7 copy, this stage's
   log up to its staging line (the fixer's lines 1-43 and the close's), the dated copies of the fixer's first batch, the list, MANIFEST, spec,
   README, lib, mk-admit and admit-v13.tsv, the transcript and every listed file of `fix10-edit`, `fix10-harness`,
   `fix10-dry` and `fix10-close` but the two self-test copies; not `s155/*-wf-output*.md`, `selftest-v13.sh`, the run
   folders, `fix10-st/` or `pre-fix-10/`. This stage's log is listed by a snapshot (its lines up to the batch); the next
   stage lists the whole log and `b1/notes/plan.md` by a dated copy, since backup-v13.sh appends to it.

### 12.4 Owner question drafts

**None is needed if the session takes 12.3 item 1 as recommended.** NEXT_Q stays none pending; new owner questions start
at Q-155-95; Q-155-78, Q-155-81 and Q-155-84 remain drafted and unasked.

**Contingent draft, Q-155-95** (to be asked only if the session declines 12.3 item 1; otherwise withdrawn and the number
stays free):

> *Where should commit 3c's one-hop allowance live?* Your answer 130a lets 3c sit on top of at most the one docs-only
> commit R3. v13 fix 10 put this in `lib-v13.sh` (`DOCS_HOP_ONE_IDS="3c"` beside `docs_hops`), reviewed and self-tested
> (809 passed); the ruling's words were "DOCS_HOP_IDS gains 3c", a constant in `config-v13.sh`, which the stages may not
> edit by hand.
> 1. **Keep it in lib-v13.sh (Recommended).** No further change; 3c's planning can start. The allowance is by id and
>    count (any one non-merge docs-only commit touching no test input), as 3a's and 3b's are.
> 2. **Move it into config-v13.sh.** `DOCS_HOP_IDS="3a 3b 3c"` with a per-id hop count, under a named exception for a
>    hand edit of `config-v13.sh`. Cost: one more v13 change stage (new list, self-test, review), no test run, before
>    3c's first gated step.

### 12.5 The cont batch

One batch, between runs. Before it: a cont-check, `sha256sum -c` of the fixer's four file lists, and a HASHCHECK of the
fixer's entries the close relies on (the final list and MANIFEST builds, the dry reading, the superseded list
91cb181a), each after its pair lib, lib. After it: a cont-check and a HASHCHECK of every new entry, each after its pair
lib, lib. Its entries, none listed before (31):
1. `v13/selftest/selftest-v13-c67f0b3d-close.out` (d6c7f050), the self-test transcript;
2. this report, `s155/v13-fix10-report.md` (as finally written, with this section);
3. `b1/notes/v13-fix10-reviews.md` (90c858df);
4. `b1/notes/v13-fix10-close-running-stages-7790e7a0.txt` (S-7, before the rewrite to none);
5. a snapshot of this stage's log, `b1/notes/v13-fix10-actions-snapshot-close.log` (its lines up to the batch);
6. `v13/work/list-d2705d11.txt` (d2705d11, the fixer's list, superseded);
7. `v13/work/fix10-close/`: `list-close-build.txt` (c67f0b3d), `MANIFEST-close-build.sha256` (525163c4),
   `docs-hops-r3-3c.txt` (b396205b), the final changed files by sum (`lib-v13.sh.e8e4b48b`, `mk-admit-v13.py.9deef5bb`,
   `admit-v13.tsv.fec84c53`, `README.md.97f997e0`, `selftest-v13.sh.cb39e80d`, `spec-v13.md.7638a510`), the diffs
   (`selftest-close.diff` 609b54a3, `readme-close.diff` 20d8a625, `spec-close.diff` 965c3c21), `v13-fix10-report.fixer.md`
   (b3d12010), `report-section-12.md` (this section's source), `st-run/{console.out, console.err, rc.txt,
   real-store-before.txt, real-store-after.txt, selftest-v13.out.8e162b49}`, and `pre/{selftest-v13.sh, README.md,
   spec-v13.md, MANIFEST.sha256, scripts-sha256-v13.txt}` (the fixer's final texts).

The fixer's dry reading (`fix10-dry/docs-hops-r3-3c.txt`) and builds (`fix10-edit/list-final-build.txt`,
`MANIFEST-final-build.sha256`) were listed by the fixer and are not listed again (a path is listed once); the batch
HASHCHECKs them.

### 12.6 Files of the close, with sha256

| file | sha256 |
|---|---|
| `v13/scripts-sha256-v13.txt` = `fix10-close/list-close-build.txt` (B1_LIST_SHA256) | `c67f0b3d9b035e58a1a049848e50bb39ac560633858021096143fa33d2d90407` |
| `v13/MANIFEST.sha256` = `fix10-close/MANIFEST-close-build.sha256` | `525163c4b2e86f98c0f7e4e1b35a4cbb26298769a65b8fd5bb4e03b02df413d9` |
| `v13/scripts/selftest-v13.sh` (2671 lines, 752 t calls) | `cb39e80d380055f9becea3a71e1609a776bc3e3998ef52ba600c161d6afa4d22` |
| `v13/scripts/README.md` | `97f997e0d6e84fda9611e51e2184262c1aee17bdfe37a6a5e02c44ef65ed64d5` |
| `v13/spec-v13.md` | `7638a5100f268e779a856a21f8b39c4e506c941d733ca25fa3aa5a0fe2267f36` |
| `v13/scripts/lib-v13.sh` (unchanged at the close) | `e8e4b48b008627a93accac91d70e1ffa99874055b0e0cfead6078a1c0b320cdb` |
| `v13/selftest/selftest-v13-c67f0b3d-close.out` (809/0) | `d6c7f0503a47a8e1e3b041162dd9b351557695771be3db7e1067c0551215d9c7` |
| `v13/selftest/selftest-v13.out` (cont-listed, restored) | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `v13/work/fix10-close/docs-hops-r3-3c.txt` | `b396205b1a970efa42f9cf6958117e9d8a50218ea183567ab7a692fd1bc1bec3` |
| `v13/work/fix10-close/selftest-close.diff` | `609b54a3d880ede85577e39b99838607b9ca64d7f42e9370ecfb4c5e5a4b932f` |
| `v13/work/fix10-close/readme-close.diff` | `20d8a625151f4be56b0919c6d74711d20f6879ad8af4b454e3f8b678374a92e6` |
| `v13/work/fix10-close/spec-close.diff` | `965c3c210d028fabd8495c5adfbc09056940805a8aa8569504ef58287916b1aa` |
| `v13/work/fix10-close/st-run/real-store-before.txt` | `3d0f9d8d6ea01fc863752f2cdffc2a575285252b3be3be6f7ed71d79b1a75c96` |
| `v13/work/fix10-close/st-run/real-store-after.txt` | `352949c322bc7ada6bda5fc5a36ca009d7b65e7cb61d122a509ccf794aa82552` |
| `v13/work/fix10-close/v13-fix10-report.fixer.md` (the fixer's text) | `b3d1201021552335daf29c29f7a512048e31aebb612f00cc72946d8d4550d8f0` |
| `v13/work/list-d2705d11.txt` | `d2705d115d80b35012950a0617ff9c7edb262970156ca68a1fab719beca1adb6` |
| `b1/notes/v13-fix10-reviews.md` | `90c858df163c65f50c3d1ddf93eb445819eb6b0d343e7426968a3d960d2b71d2` |
| `b1/notes/v13-fix10-close-running-stages-7790e7a0.txt` | `7790e7a0bec5a1cc5b829482a522ffcdc419fe5c3474f2eef74f4ca839f41024` |
| `report-section-12.md`, this report, the log snapshot | in the batch line of the action log |
