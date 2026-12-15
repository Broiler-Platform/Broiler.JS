
## 12. Review and close

Written by the closer of v13 fix 9 (B1_STAGE=RB-11). Every action of the close has a UTC line in
`b1/notes/v13-fix9-actions.log`, from line 38 (CLOSE START). The V13CHECK lines are in `b1/notes/actions-v13.log`
from L8703. The three review lenses (mechanism, records, selftest) are kept as data in `b1/notes/v13-fix9-reviews.md`
(sha256 `09a480819e439e7cd62939c8472e39f98c759a7f68c1ffe276d2cfcf093858a6`, 168 lines), with the closer's IDs M-1,
R-1 to R-6 and S-1 to S-3.

The close fixed both should-fix findings (R-1, R-2; both are records of this stage) and answered every nit. **No
finding needed a change to a v13 file, so the list did not change at the close**: the fixer's items (3) and (6) stand
and were not redone.

**Nothing gated ran.**
- There was no launch-v13, run-step, wrap, build, dotnet or node by hand. The self-test's own fake-mode calls are README
  step 6's procedure (reading (xix)).
- There was no push before the closing backup, and no fetch (ls-remote only). config-v13.sh was not read by hand (it was
  hashed only, by the list's `sha256sum -c` and by `lib-v13.sh v13c`).
- `b1/c3b-g`, `b1/c3a-r`, `b1/c3b` and `$REF` were not written. The main checkout and the worktree were only read.
- At the start (log line 39): gated.txt `none 2026-12-15T08:41:58Z`; no dotnet, node, MSBuild, VBCSCompiler or v13 run
  process; live() empty; the worktree at R2 52425115 (porcelain --ignored 0), main at 18345e2b (porcelain 0), o3b-r2
  541ebb42 dangling, the backup tip 8662eaab (ls-remote); the cont list c3e5596b (1059 entries).

### 12.1 Result

- **Final B1_LIST_SHA256 = `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672`** (unchanged from the
  fixer; 26 entries, -c 26 OK). MANIFEST `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` (-c 44 OK).
- **Self-test (README step 6):** `B1_LIST_SHA256=91cb181a... bash v13/scripts/selftest-v13.sh` gave **rc 0, 777
  passed, 0 failed** (log line 53).
  - It ran right after the pair lib-v13.sh, selftest-v13.sh (actions-v13.log L8712-L8713, OK).
  - **Section 26: 32 PASS** and **section 27: 32 PASS** (the new case), 0 FAIL lines in the whole transcript. 777 =
    fix 8's 745 plus section 27's 32 single-call cases, as predicted (log line 52).
  - The SELFTEST-LIST start and end lines both read `91cb181a... 26 OK`. planted.log has 229 `absent` lines and the 3
    controls `present`.
  - Transcript: `v13/selftest/selftest-v13-91cb181a-close.out`, sha256
    `b67050788d69d7afdcd83a4f85b85bd9deb5cbe994eef4cfe7be316910d204c1` (811 lines). It is byte-identical to the console
    (`v13/work/fix9-close/st-run/console.out`) and to the run copy. The run folder
    `v13/selftest/run-20261215T094942Z-6406` is kept, as fix 7's and fix 8's closes kept theirs.
  - The cont-listed `v13/selftest/selftest-v13.out` was side-copied before the run and restored after it, to 8e162b49.
- **Second draft allow file (R-6):** `v13/work/fix9-close/allow-prev-3b-retake-draft-2.txt`, sha256
  `85aa484b2b1e67f0ebba3fdb5cb4932359d83b21f53eabe2ee151fb209137584` (4 rows). Its fields 1-4 are byte-equal to the
  fixer's draft d9f102e5 (`cut -f1-4` of both hashes to 1b94454b); only the design-reference column changes.
  allow-check, after lib, lib, lib, check-step-v13.py (L8708-L8711): rc 0, `ALLOW OK ... rows=4 sha256=85aa484b...`
  (`allow-check-draft-2.txt` cb6786f9). check-step prints an allow row only as `<path>:<line>` (prev_judge), so the dry
  readings' verdicts hold for it unchanged. The fixer's draft d9f102e5 stays as the dry readings' input.
- **The 129a dated text** (bae9fbbd) needed no correction: no finding concerns it, and the records lens checked it line
  by line. No dated CORRECTION file is written beside it.
- **Secret-value scan, cont batch and backup:** their results are in the action log's lines after this section was
  written. This report is itself in the batch, so it cannot carry the cont list's sum after the batch or the backup tip.

### 12.2 Findings and outcomes

| # | Finding (severity) | Outcome |
|---|---|---|
| M-1 | mk-admit-v13.py L81 (fix 8's comment) says a bad 125a text gives rc 2; the code gives rc 1, and fix 9's L88 says rc 1 (nit) | **Holds; recorded, not changed.** Confirmed: L81 and the pre-existing docstring L9 say rc 2; both `dated_125a()` and `dated_129a()` refuse by `sys.exit(<str>)`, rc 1. The behaviour is right and 26h/27g test it. Changing the comment changes a listed file, so the list, the self-test and the dry readings would be retaken for wording only. Carried, with L9, to the next v13 change made for another cause (12.3 item 3), where fix 8 already carried it. |
| R-1 | The harness's V13CHECKs: one lib line (L8625) before selftest-v13.sh, mk-admit-v13.py and admit-v13.tsv (L8626-L8628), while log line 30 claims three pairs (should-fix) | **Fixed (records).** Log line 42 is a CORRECTION to line 30 stating the lines as written. Log line 44 is a late DEPARTURE for the unpaired V13CHECKs of mk-admit-v13.py and admit-v13.tsv at 09:33:43Z. Every check line was OK under 91cb181a, and the close's full self-test reran sections 26 and 27 after the pair lib, selftest-v13.sh. Every by-hand v13 call of the close used the full pair form. |
| R-2 | The draft row check (L8618-L8621) and the dry readings (L8665-L8668) ran python in lib's clean-env without the lib+lib pair, and log line 34 misstates the dry readings' lines (should-fix) | **Fixed (records).** Log line 43 is a CORRECTION to lines 26 and 34 giving the actual four-line forms. Log line 44's late DEPARTURE covers both calls (09:32:49Z and 09:35:03Z). The results do not depend on it: every V13CHECK in L8569-L8702 is OK, no listed file changed since the list was built, and the mechanism reviewer reproduced the dry diff independently. Not retaken (12.3 item 1). |
| R-3 | The section 27 fixtures and sec27.sh.in were logged only after the fact (nit) | **Fixed:** log line 45 is a RECORDED-LATE line (fixtures 09:28:02Z, sec27.sh.in last written 09:30:12Z, by stat). Line 22 already covers README and spec. |
| R-4 | The mk-admit change is 47 added lines, not 45 (nit) | **Corrected:** log line 46. The diff is 47 added lines (45 non-blank, 2 blank) and 1 removed. This corrects section 0, section 2.2 (L98) and the fixer's log line 14; the body above is not edited. |
| R-5 | Report line 3's 'about 09:40Z' is an approximate stamp (nit) | **Corrected:** log line 47. The fixer's report was last written at 2026-12-15T09:39:05Z (stat mtime); line 3 is withdrawn as a stamp and not edited. |
| R-6 | The draft's design-reference column cites 126a for all four rows and does not name what allows 3b-17's previous-side move (nit) | **Answered by a second draft** (12.1): 3b-02, 3b-08 and 3b-14 cite design-3b.md 7.3 and 129a's text and line; 3b-17 cites 126a (R-3b-13, unpredicted by design-3b) and 129a (Q-155-86 option 1: 4-row allow file). The first draft is kept as listed. RB-11 files the second (12.3 item 4). |
| S-1 | mk-admit's new refusal of a key in both dated texts is not exercised by any case (nit) | **Holds; recorded gap, carried.** The guard cannot be reached through the pinned texts, which do not overlap (33 d snippet rows, 29 + 4). The stub case the lens describes is carried to the next v13 change (12.3 item 3). |
| S-2 | Section 27 has no 26g-like case for "admitted against the reference, no allow row" (nit) | **Holds; carried.** The branch is the same code path, reads no commit id, and 26g reaches it. 27h is carried (12.3 item 3). |
| S-3 | Small vacuity guards are missing in 27f, 27g and 27a (nit) | **Holds; carried.** The lens shows that none of them can pass vacuously today. Carried (12.3 item 3). |
| Disclosures | The three reviewers' own slips: a `/dev/stdin < /dev/null` read (mechanism), a `<(true)` and a `> /dev/null` (records), a `cmp -s - <(true)` (selftest) | **Recorded for the session** by log line 48, a late DEPARTURE (its time window corrected by line 49). Each wrote nothing. |

The close's own slips: two minute-only stamps written in log lines 40 and 48, each withdrawn at once by a CORRECTION
(lines 41 and 49).

### 12.3 For the session (not owner points; recommendation first)

1. **R-1 and R-2: the missing V13CHECK pairs.** Recommended: accept them as departures recorded late (log line 44),
   with no retake, as (lxvii) did for RB-10's slips. The listed bytes were read, every check line is OK, the mechanism
   reviewer reproduced the dry diff, and the close's self-test reran sections 26 and 27 in the pair form.
   - Alternative not taken: retake the row check, the harness and the dry readings in the full pair form. They would read
     the same listed bytes.
2. **The fixer's two self-reported slips** (`stat ... 2>/dev/null`; the `sha256sum -c --quiet <(true) 2>/dev/null`
   loop; log lines 28 and 31) **and the three reviewers' slips** (log line 48). Recommended: accept all as departures
   with their late lines, no retake: none wrote anything and no result depends on them.
   - Alternative not taken: none offered; there is nothing to retake.
3. **Deferred v13 nits.** Recommended: carry them all to the next v13 change made for another cause:
   - fix 8's list ((lv)): M-1/S-1 "rc 1" in mk-admit (now L9 and L81); `-B` in 26h; a `cmp` line in 6m; a sum check
     in 26b; the away-set check and a reference-side miss case; the header's second source; README's history paragraph,
     step 5's list history and spec's header paragraph; selftest L2's "items 1-18";
   - fix 9's: S-1 (a both-texts refusal case with stubbed readers), S-2 (27h: the real list with no allow file gives
     stop=4 note=4 with "no allow-file row names it with both answers"), S-3 (27f's diff-count check, 27g's "nothing
     returned" assertion, 27a's allow-check rc).
   - Alternative not taken: change them now. That changes the list again, so the self-test and the dry readings would be
     retaken, with no change to any admission.
4. **For RB-11 (3b's retake).** Recommended:
   - B1_LIST_SHA256 = 91cb181a;
   - file the second draft `v13/work/fix9-close/allow-prev-3b-retake-draft-2.txt` (85aa484b) as the new commit folder's
     allow-prev.txt (a byte copy, listed before the first launch); A3_PREV b1/c3a-r (label map c9f5ff20, c -> c-35c);
   - predicted step d: `stop=0 note=191 rows=111716 rc=0`, the 4 admitted by admit-v13.tsv:2333-2336 and allowed by the
     allow file's rows 1-4; a and b as at c3b-g; c as at c3b-g, or, under 90a, stop=1 or 2 on the timing key only
     ((lvi) SI-3); the e steps are seen for the first time, and any move there is a stop and a new owner question from
     Q-155-94.
   - Alternative not taken: file the first draft d9f102e5. Its verdicts are the same, but its reference column cites 126a
     for all four rows.
5. **The commit scope of 129a's rows (as (lv) R-1).** The 4 rows read no commit id, so at commits after 3b an output
   left at 3b's answer reads as admitted against `$REF` and unmoved against the previous commit; against the previous
   commit an allow row is still needed at 3b itself (98a). Recommended: rule it as for 125a's rows. The 129a text marks
   this as the mechanism's consequence, not 129a's words.
   - Alternative not taken: ask the owner to scope the rows to 3b alone, which needs the 93a/105a dated-list reader (a
     new check-step option, run-step and config changes, prestart and launch checks).
6. **A 3b-17 drift (as (lv) M-2).** The normalised sum keeps `JSUndefined.cs` line 74, the snippet's line 7 and column
   1, the frame names, the message and the exit. Recommended: each later commit's design predicts 3b-17 unmoved; a drift
   at the retake or later is an unpredicted step-d STOP on both sides and goes to the owner as a new question from
   Q-155-94 at that time.
   - Alternative not taken: admit a line-number-free or glob form now. That would admit an answer nobody has seen,
     against 129a's "admit four" at their observed outputs.
7. **Records outside closed packages.** The 129a text sits in rb9c but not in `rb9c/MANIFEST.sha256` (closed). It is
   held by the cont list (batch 09:25:25Z) and by mk-admit's pin.
8. **What the backup carries.** Following fix 7's and fix 8's backups, it does not carry `selftest-v13.sh` (its fixture
   addresses fail backup-v13.sh's hygiene; it is held by the list's sum, and section 27's text by
   `fix9-edit/sec27.sh.in` 8d56b145), the self-test run folder or `pre-fix-9/`. It does not carry `s155/*-wf-output*.md`
   ((liii) SI-4).
9. **This stage's action log** is not cont-listed by the close: it is written until the close ends. The next stage lists
   it whole, with this report as it finally stands, and `b1/notes/plan.md` by a dated copy ((lvi) SI-4), since
   backup-v13.sh appends to it.

### 12.4 Owner question drafts

**None.** No finding needs an owner decision: R-1 to R-5 are records of this stage, R-6 is answered inside fix 9's
draft, the S nits and M-1 are carried test or wording items, and items 5 and 6 of 12.3 are readings the session can
rule as (lv) did. Nothing lies outside v13, and no reference row changed. New owner questions start at Q-155-94;
Q-155-78, Q-155-81 and Q-155-84 remain drafted and unasked.

### 12.5 The cont batch

One batch, between runs. Before it: a cont-check and a HASHCHECK of the entries the fixer listed that the close relies
on (the 129a text, the first draft, the fixer's four file lists and the fixer's final list, MANIFEST and admit twins),
each after its pair lib, lib. After it: a cont-check and a HASHCHECK of every new entry, each after its pair lib, lib.
Its entries, none listed before:
1. `v13/selftest/selftest-v13-91cb181a-close.out` (b6705078), the self-test transcript;
2. this report, `v13-fix9-report.md` (as finally written, with this section);
3. `b1/notes/v13-fix9-reviews.md` (09a48081);
4. `b1/notes/v13-fix9-close-running-stages-3584df31.txt` (S-7, before the rewrite to none);
5. `v13/work/fix9-close/`: `allow-prev-3b-retake-draft-2.txt` (85aa484b), `allow-check-draft-2.txt` (cb6786f9),
   `list-91cb181a.txt` (91cb181a), `MANIFEST-e014fa8d.sha256` (e014fa8d), `admit-v13.tsv.50e926de` (50e926de),
   `mk-admit-v13.py.e73f7447` (e73f7447, the generator), `v13-fix9-report.fixer.md` (bf29297c),
   `report-section-12.md` (this section's source), `st-run/console.out` (b6705078), `st-run/rc.txt` (9a271f2a) and
   `st-run/selftest-v13.out.8e162b49` (8e162b49);
6. the dry readings' outputs: `v13/work/fix9-dry/{a,b,c,d}/{check-step.txt,check-step.diff,check-step.rc,check-stops.tsv}`,
   `dry-summary.txt`, `dry-run.out`, `allow-check-draft.txt` and `allow-rows-check-draft.txt` (20 files, each at its sum
   in the listed `fix9-dry-files.sha256`).

The 129a dated text (bae9fbbd, batch 09:25:25Z) and the first draft allow file (d9f102e5, batch 09:36:03Z) were listed
by the fixer and are not listed again (a path is listed once); the batch HASHCHECKs them.

### 12.6 Files of the close, with sha256

| file | sha256 |
|---|---|
| `v13/scripts-sha256-v13.txt` (B1_LIST_SHA256, unchanged) | `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672` |
| `v13/MANIFEST.sha256` (unchanged) | `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` |
| `v13/selftest/selftest-v13-91cb181a-close.out` (777/0) | `b67050788d69d7afdcd83a4f85b85bd9deb5cbe994eef4cfe7be316910d204c1` |
| `v13/selftest/selftest-v13.out` (cont-listed, restored) | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `v13/work/fix9-close/allow-prev-3b-retake-draft-2.txt` | `85aa484b2b1e67f0ebba3fdb5cb4932359d83b21f53eabe2ee151fb209137584` |
| `v13/work/fix9-close/allow-check-draft-2.txt` | `cb6786f9083ae759e8e363fe4b6d795bf87a39f19be0c666970731913277e87b` |
| `v13/work/fix9-close/list-91cb181a.txt` | `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672` |
| `v13/work/fix9-close/MANIFEST-e014fa8d.sha256` | `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` |
| `v13/work/fix9-close/admit-v13.tsv.50e926de` (= admit-v13.tsv) | `50e926de4e6d793c06313407bb75739cf912f0bb87fede4a2d9a8c4eec6ebb1c` |
| `v13/work/fix9-close/mk-admit-v13.py.e73f7447` (= mk-admit-v13.py) | `e73f74477ef17119ab28a1cc982a8132613ac8f7993afdf320f1a14dd800392c` |
| `v13/work/fix9-close/v13-fix9-report.fixer.md` (the fixer's text) | `bf29297ca067c1937e276e561fa263bf2b306545410d757ef75c9c38d5e5aded` |
| `v13/work/fix9-close/st-run/console.out` | `b67050788d69d7afdcd83a4f85b85bd9deb5cbe994eef4cfe7be316910d204c1` |
| `v13/work/fix9-close/st-run/rc.txt` | `9a271f2a916b0b6ee6cecb2426f0b3206ef074578be55d9bc94f6f3fe3ab86aa` |
| `v13/work/fix9-close/st-run/selftest-v13.out.8e162b49` | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `b1/notes/v13-fix9-reviews.md` | `09a480819e439e7cd62939c8472e39f98c759a7f68c1ffe276d2cfcf093858a6` |
| `b1/notes/v13-fix9-close-running-stages-3584df31.txt` | `3584df31b5eaf94f0fb971e612d928ba17a607d922559a4c226ae67df9ad8edd` |
| `v13/work/fix9-close/report-section-12.md`, this report | in the batch line of the action log |
