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
