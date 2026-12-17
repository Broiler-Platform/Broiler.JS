# RB-25 report: commit 3f's candidate (SJL-15.5 B-1 redo), stopped at c3f-diag-1

Stage RB-25, B1_STAGE=RB-25. Source writer: log lines 1-19. Implementer step (this report): log lines 20 on. Log:
`b1/notes/RB-25-actions.log`. Records: `b1/c3f`. Paths are relative to `s155/` unless they start with `/`. "AL Ln" is a
line of `b1/notes/actions-v13.log`. No candidate object was made, no gated step a-e ran, no allow file was filed,
nothing was committed, no branch moved, and nothing was pushed except the closing backup (section 9).

## 0. Outcome

- **STOP before mk-tree** (the brief's STOPS; a stop is a stage close with a backup). c3f-diag-1 (150a's base run, the
  17 snippets-3f drafts on o3e's build) ran clean, but two rows changed what c3f-diag-2 must show:
  - **3f-13-direct-eval-global** (EXPECT): o3e gave `|`; the design inferred `f14|a14` and states 3f `f14|a14`,
    "unchanged". 3f must either move this row (a form design 3.9's L1-L7 and A1 do not list: 131a) or miss its EXPECT
    answer.
  - **3f-17-static-name-field** (DECISIVE): o3e gave `["",""]|2|object`; the design inferred `["",""]|1|object` and
    states 3f `["a18",""]|2|object` with "one more toString call" (A1). The count and the relation cannot both hold.
  - Under 150a and design-3f 7.2 each is a design revision before any gated step. Its fix is a design change (a dated
    addendum), not a code fix inside the 5 declared paths. Settling which way 3f goes would need a reading of code
    after the run, beyond what 150a directs. RB-21's precedent: its fixer's correction 1 (3e-08, 3e-09), ruled a stop
    under (lxxxv) and answered by 145a's dated addendum.
- **Owner question drafted, not asked:** Q-155-119 (`b1/c3f/q-155-119-draft.md` 44555e6f; section 4).
- **The source as written stands** (`b1/c3f/src`, sums `src-sums-o3f.txt` dbe14724; the pre-build review held with one
  nit, section 8). It is cont-listed; no object was made from it.
- **Checks spent for 3f:** compile 0 of 6, development 0 of 3, diag 1 of 2 (c3f-diag-1, no retake), modules 0.

## 1. The source writer (log lines 1-19; its own summary, not re-done here)

o3f's source under `b1/c3f/src` from o3e over the 5 declared files of design-3f 3.0 (+226/-39, `src-vs-o3e.diff`
55f899ec), message `message-3f.txt` cf76ffc1 (design section 11 under 148a/149a, trailers by cat), design check
`design-check-o3f.md` 3aa78b89, rescan `rescan-o3f.md` 741392b1 (cross output e0bc9d8a byte-equal to the design's),
comment rule 0 hits, key-form check of the allow draft OK (`keyform-o3f.md` 2401371f). Its late DEPARTUREs for the
RB-24 verifier's six slips: AL L39834-L39849; its own: AL L39852, L39855, L39892.

## 2. Implementer: re-entry, departures, the batch before mk-tree, running-stages (log lines 20-26)

- **READING** (line 20) then **RE-ENTRY** (line 21; 2026-12-17T06:16:55Z-06:17:00Z). Every sum as the brief states:
  records 22368abb; design f05dd7a5; response ccdb4d24; rb24 MANIFEST b9ab3f29; snippets-3f MANIFEST 717c7bfa (-c 0
  not OK); predictions-3f.tsv 8b6c8004; node-answers-3f-r2.tsv fe70d7b2; allow draft f728a177 (data rows d32ceeb7);
  v13 list a325089e (-c 0 not OK); MANIFEST a14f1e78; lib b2ef6fe9; admit 57368f73; bundle 54963ace; label map
  c9f5ff20; D1 file d35b286c; src -c 0 not OK. Live 0 bytes, cont-check OK 6979657f 9968 (AL L39896-L39900).
- **State:** worktree sjl-15-5 = o3e 9c7a5dda, status 0 lines; broiler.js 18345e2b and Broiler.VM 731c0afc clean;
  gated.txt 'none 2026-12-16T22:32:58Z'; launch-events.log 350 lines; no dotnet or node process; build tree and suite
  absent; ls-remote (no fetch): backup eeead114, main 18345e2b, no sjl-15 ref.
- **Late DEPARTUREs** (line 22): the pre-build reviewer's self-reported slips (AL L39903) and one own slip (AL
  L39906: a bare listing of the v13/scripts folder, and cd inside a compound command).
- **S-7** (line 23): `b1/c3f/read/RB-25-impl-running-stages-0d85cd9b.txt`.
- **Batch 2026-12-17T06:18:00Z** (line 24): 28 files (the S-7 copy, the 5 src files, the source writer's records,
  the 5 o3e read copies, its work files). Cont list after: 904c9e16, 9996 entries. HASHCHECK OK 28 of 28
  (AL L39914-L39997). The call ended with a status print: own DEPARTURE AL L40000.
- **running-stages.txt** rewritten with first column RB-25 naming the implementer step: e55d2b77 (line 26).

## 3. c3f-diag-1: the 17 drafts on o3e's build (150a, the base) (log lines 27-36)

- **Command file** `b1/c3f/diag-1-command.txt` 557fee8b (line 28): c3e's `diag-1-command.txt` c3e154bf with 14 of
  its 50 segments changed: the label, the out folder, the commit (o3d -> o3e), the snippet folder `rb24/snippets-3f`,
  the 17 names in MANIFEST order and the count 17. Segment view `work/d1-c3e-segments.txt` 9dab9540.
- **Batch 2026-12-17T06:19:33Z** (line 28); cont list after: e08b4930, 9998 entries.
- **PREDICTION** at line 29 (each row's inferred o3e answer from predictions-3f.tsv column 4); line 30 corrects its
  totals sentence (5 at node, 8 away, 4 with no o3e answer inferred; no per-row change).
- **Run** (launch at line 31): rc 0; gate PASS 06:20:31Z; wall 127.4 s; 'c3f-diag-1 build=0 snippets=17 shutdown=0
  warnings=0 errors=0'; diagnostics 0 lines; sums 17 OK; archive o3e 9c7a5dda, tree 92225fbd; hashes.txt def95419,
  -c OK.
- **Reading:** `b1/c3f/diag-1-reading.md` c52829e5 (100 lines; line 33, corrected by line 34 for two log line
  numbers).
  - Every out file holds two lines and ends '# exit=0'. No abort or System exception line.
  - 11 rows at the inferred o3e answer: 3f-01 `,,,`, -02 `,,`, -03 `|undefined`, -04 `|`, -05 `h5|h6`, -06, -07
    `a8|t8`, -08, -09 `|||D10`, -11, -15 `,,||e16|c16`.
  - 4 open rows, read and recorded, none in conflict with the design's 3f column: 3f-10 `|a11|` (node `||`; 3f "= o3e"),
    3f-12 node's, 3f-14 `0:1|0:2/0:2|0:3` (the loop temporaries' names; 3f predicted toward node), 3f-16 `f17|a17`
    (node's; 3f the same, byte-equal).
  - 2 rows differ from a definite inferred o3e answer: 3f-13 and 3f-17 (section 0).
  - o3e is at node's answer on 6 rows and away on 11.
- **Cleanup** by `cleanup-after-diag-1.txt` b638afe0 (line 35). Batch 2026-12-17T06:26:49Z (line 36); cont list
  after: a3b95482, 10004 entries.

## 4. The stop and Q-155-119 (log line 37)

What c3f-diag-2 must show is fixed for 15 rows by the design's own columns with the base as observed: 3f-01, -02, -03,
-04, -14, -15 move to node's answer; 3f-05, -06, -07, -08, -09, -10, -11, -12, -16 byte-equal to diag-1. It is not
fixed for 3f-13 and 3f-17. The draft (`b1/c3f/q-155-119-draft.md` 44555e6f; question block 730 characters, header
`3f diag-1`):

> Q-155-119 (SJL-15.5, commit 3f, c3f-diag-1 on o3e, 150a). Two of the 17 drafts did not give the answer the design
> inferred for o3e. 3f-13 (var and ??= inside a direct eval at the Script's top level) gave "|", not "f14|a14"; 3f-17
> (an object-valued static name field) counted 2 toString calls, not 1. On each row the design's 3f answer and its
> relation to o3e can no longer both hold (3f-13: f14|a14 yet unchanged; 3f-17: 2 calls yet one more than o3e), so
> under 150a this is a design revision, and 3f-13 may be a move design 3.9 does not list (131a). The other 15 rows
> agree with the design. The stage stopped before mk-tree: no candidate made, diag budget 1 of 2 left, compile and
> development checks unspent. How should 3f go on?

1. **"Trace, then addendum (Recommended)"**: a reviewed paper step reads o3e's and the 3f source's code for both rows
   (no run), writes a dated addendum to design-3f (frozen text unedited) restating their o3e and 3f answers, and lists
   3f-13's form as a 3f change if 3f moves it (gated reach re-counted); then the candidate resumes from mk-tree with
   c3f-diag-2 as the check.
2. **"Addendum from this run"**: the two rows restated from this run by the design's relations (3f-13 unchanged `|`,
   3f-17 three calls), no trace; c3f-diag-2 decides; if it differs again, a stop with no diag budget left.
3. **"Hold 3f"**: no 3f candidate now; NE1's 3f half placed later with its commit-6 half.

Blocks: 3f's mk-tree and every later 3f check. A note for the addendum: design 7.3 counts vectors `ne1/0019`-`0021`
(direct eval at the Script's top level) as named and matching at 3e, which 3f-13's draft does not show at o3e; the
addendum re-reads that reach. NEXT_Q after this draft: Q-155-120 (Q-155-115 held, Q-155-106 reserved).

## 5. Departures and corrections (the implementer's)

| actions-v13.log | What | Log line |
|---|---|---|
| L39903 | LATE: the pre-build reviewer's status-only prints, echo separators, a bare echo of a path, cd in compound commands | 22 |
| L39906 | OWN: a bare listing of the v13/scripts folder piped to head -50 (not by explicit names); cd in a compound command | 22 |
| L40000 | OWN: the batch call of 06:18:00Z ended with a status-only print of the exit status | 24 |

Each was recorded by lib dep after its pair lib+lib, outside any live run, and wrote nothing a result depends on.
CORRECTIONS: line 30 (the PREDICTION's totals sentence), line 34 (two log line numbers in line 33). The reading
script's first run stopped at its own assertion before writing (line 33), recorded in `work/make_diag1_reading.out`.

## 6. State at the close of the run

- sjl-15-5 = o3e 9c7a5dda (never pushed), worktree clean; no o3f object; broiler.js and Broiler.VM clean.
- gated.txt 'none 2026-12-17T06:22:39Z'; no build tree; no process left.
- Budgets left for 3f: compile 6, development 3, diag 1, modules 0.

## 7. Facts for the stage after the owner's answer (and for part B, as they stand)

- **Source:** `b1/c3f/src` (5 files; sums dbe14724), paths.txt efa84fd6 (exactly the 5 declared, all under
  `Broiler.JS/Broiler.JavaScript.Compiler/`), deleted.txt empty, message `message-3f.txt` cf76ffc1. mk-tree o3f over
  o3e 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a (single parent, dangling, index-free) is not yet run. All 5 paths lie
  inside the compiler folder, so 143a's `--allow-prefix` (3e's test path) is not needed for 3f.
- **Diag:** c3f-diag-2 is `diag-1-command.txt` with only the commit (o3e -> the candidate), the label and the out
  folder changed; its expected rows are design 7.2's as restated by the owner's answer and any addendum.
- **Development (design 7.4):** c3f-dev1 with snippets-d-82 under `b1/c3e/expected-snippets-3e-dev.tsv` d35b286c,
  b1probes-86 with 105a's options, `--commit-id 3f`, `--b1ref-list "$(lib-v13.sh b1ref-list-for 3f)"`; CLEAN needs 86
  MATCH, 0 exception lines, 0 build warnings; devcmp against `b1/dev/c3e-dev1` predicted to differ only on V039 `"f"`,
  V041 `"a"`, V042 `"x"` (probes-bundle answers.tsv and transcript.txt).
- **Part B (only after (A) verifies with no stop):** A3_PREV `b1/c3e-g` exact, label map `b1/c3e-g/label-map.txt`
  c9f5ff20 (c -> c-35c); the allow file filed from `rb24/allow-prev-3f.draft.tsv` f728a177 to `b1/c3f-g/allow-prev.txt`
  (fields 1-4 cmp-equal to the draft's, data rows d32ceeb7; header and field 5 free; key form checked OK in
  `keyform-o3f.md`), HASHCHECK-listed before c3f-a, A3_ALLOW that copy; B1_LIST_SHA256
  a325089e7e7966b0e2bcd7fcdc468951ad61a3a2ab0550a15457a6a9b3e51ec6.
- **Step predictions** (design-3f 9, as they stand; against `$REF`): a `stop=0 note=1374 rows=213926`; b `stop=0
  note=700 rows=107196`; c `stop=0 note=0 rows=7552` if the timing test passes its first taking; d `stop=0 note=200
  rows=111716` (V039, V041, V042 move, each allowed; INFO 97); e-eval-neg `stop=0 note=0 rows=694`; e-annexb-neg
  `stop=0 note=0 rows=2102`; e-class-neg `stop=0 note=0 rows=5924`. Against 3e every step equal row for row but d's
  three probe moves. Any other move stops. An addendum under Q-155-119 that lists 3f-13's form must re-read the
  vectors ne1/0019-0021 row of step d.
- **Q-155-115** (held, on-stop form, design-3f L703-L722): a step-c timing-only fail-then-pass at 3f stops (90a,
  (lxxxviii)); options "Host timing, continue (Recommended)", "Host timing, 3f and 3g", "Measure first"; blocks 3f's
  step d.

## 8. Session items (drafted; none decided here)

- **SI-1.** Send Q-155-119 (section 4). Recommended: "Trace, then addendum".
- **SI-2.** The pre-build review's nit: a class static block's plain `var` holding a function is named at 3f too (the
  block is lowered as a function); write design 3.9 L4 in the records commit (R4) and in the record of 148a's list so
  that it names a static block's plain `var`. No code change.
- **SI-3.** Accept the late and own DEPARTUREs of section 5 with no retake.
- **SI-4.** The next stage's first cont batch lists RB-25-actions.log and RB-25-report.md as they finally stand, a dated
  copy of `b1/notes/plan.md` (backup-v13.sh appends to it), its own S-7 copy, and `s155/rb25-wf-output*.md` if it
  exists (out of backups). RB-25-actions.log stays out of backups (lines 14 and 16 hold at-signs, one an at-sign token
  in its wording); its dated no-at-sign copies go in.

## 9. Backup and close (appended after the push; log lines 39-48)

- **Backup:** `backup-v13.sh`, a fast-forward from eeead114 to **6084a53c4f530b731679b4b37f45a2f103bb1588** (tree
  ad361736; parents eeead114 and o3e 9c7a5dda, the sjl-15-5 head).
  - Message: `b1/notes/RB-25-backup/backup-message.txt` 7fbd36c6 (14 lines, longest 81).
  - Contents: 78 files under `sjl155-backup/` only (list `files.txt` d855c139; staged sums `staged-sha256.txt`
    6959d0c7), with 0 wf-output files: `b1/c3f` whole (69 files), this report (sections 0-8), the dated no-at-sign copy
    of the stage log `b1/notes/dated/RB-25-actions-2026-12-17-noat-40.log` a4bce7c4 (lines 1-40, the 3 at-signs of
    lines 14 and 16 removed), the dated plan copy, the S-7 copy e6630415, the RB-24 no-at-sign log copy fe34b445, the
    c3f-diag-1 launcher output, this backup's message and list, and the cont list. Every blob equals its staged sum.
  - Hygiene: OK with --no-push first (`hygiene-no-push-1.txt` afdf42a9), then the push (`backup-push.txt` 9afb8600).
  - ls-remote before the push: eeead114 (`lsremote-before-push.txt` 39a28374). ls-remote after: 6084a53c.
  - backup-v13.sh appended its line to `b1/notes/plan.md` (now 62f433bf, 63 lines). The staging folder was removed.
- **Close batch** 2026-12-17T06:31:10Z: the six RB-25-backup records, the close S-7 copy
  `b1/c3f/read/RB-25-close-running-stages-e55d2b77.txt`, the dated log copy and its script, and the Q-155-119 draft.
  Cont list after: **e473aebeb240546f2e5c8a9748d43fb39010509713754966e311b7b1bfdbba22, 10014 entries**. HASHCHECK OK
  10 of 10.
- **running-stages.txt** is 'none 2026-12-17T06:31:23Z' (8012bc4f).
- **Final state** (log line 47): sjl-15-5 = o3e 9c7a5dda, clean, never pushed; no o3f object; broiler.js and Broiler.VM
  clean; no process left; no transient file.
- **actions-v13.log L39896-L40161** (this implementer step's): 209 V13CHECK OK, 52 HASHCHECK OK, 5 DEPARTURE, 0 FAIL
  or REFUSED. Two more own DEPARTUREs after section 5 was written: L40116 (two status-only printf words in the backup
  verification call) and L40161 (a process substitution of true with a head -0 filler and a 2>&1 into it, in the
  final-state call; read only, nothing written). Section 8's SI-3 covers them.
- **Not cont-listed:** this report and RB-25-actions.log as they finally stand, and plan.md 62f433bf. The next stage's
  first batch lists them (SI-4).

## 10. Review fixer (appended after the review; log lines 50 on)

Three read-only lenses reviewed RB-25: design-fidelity, code-soundness and checks-and-procedure. The fixer checked
each finding against the files, the design, the source, o3e (git show and git grep at 9c7a5dda), actions-v13.log
and the agents' transcripts. Every finding holds. No output, hash, object, commit, branch or gated file changed; no
build, run, mk-tree or check ran. The STOP before mk-tree stands. Log: findings line 56 and its own correction line
57; corrections lines 58-61; session items lines 62-68; NEXT_Q line 69; drafts batch line 70; backup from line 73.

- **Q-155-119 revised** (design-fidelity should-fix 1, with code-soundness should-fix 2; CORRECTION 1).
  - Under design 3.2's own mechanism, and in the source as written, the candidate names 3f-13's form at 3f: o3e
    `|` moves to `f14|a14`, toward node. o3e's route for a var new to the Script in a Script-level direct eval is a
    context index that infers nothing (o3e VisitProgram.cs L455-L468). The open point is therefore the listing
    (131a): design 3.9's L1 and L3 do not cover this form. The 3f answer itself is not in doubt.
  - Revision 1's option 2 ("3f-13 unchanged") predicted a c3f-diag-2 answer the code will not give, so it is
    replaced. The question to send is `b1/c3f/q-155-119-draft-r2.md` (4bbda7b0). Revision 1 (44555e6f) is kept,
    not edited.
- **Q-155-120 new** (code-soundness should-fix 1): `b1/c3f/q-155-120-draft.md` (e8de3c24).
  - At 3f the declarator's explicit wrapper also runs on an anonymous class that the hint has already named.
    HasPlaceholderName calls the static name's ToString before the pending test. Where o3e's store infers nothing,
    that call is new, and a throwing toString now throws from a plain declaration (by code reading).
  - Recommended: "Functions only at declarators", a remake inside the declared path (fix SI-5). By the reading it
    also gives 3f-17 `["a18",""]|2|object`, column 6 as written.
- **3f-17** (checks-and-procedure nit 4; CORRECTION 4): o3e's 2 calls conflict with A1's text, not with column 6.
  The addendum settles which holds; the stop rests on 3f-13 alone.
- **Departures** (checks-and-procedure should-fix 1-3; CORRECTIONS 2-3): recorded late by lib dep at AL
  L40180-L40200. They cover:
  - the implementer's '; echo' separators in three read calls (L40182);
  - cd inside a compound command in seven more of its calls (L40185; widened from the one call the lens named);
  - its READING (log line 45) in the same second as the rewrite (L40188);
  - the design-fidelity lens's process substitution (L40191);
  - the code-soundness and checks-and-procedure lenses' cd in compound commands (L40194, L40197);
  - the fixer's own read slips (L40200).
  Section 5's table and section 9's departure lists are not complete without them; '5 DEPARTURE' stands for
  L39896-L40161.
- **Session items:** fix SI-1 (send r2 with Q-155-120; replaces SI-1). Fix SI-2 (a static block's plain var under
  L4 in the addendum and the message, not only R4). Fix SI-3 (accept the late departures, no retake). Fix SI-4
  (carried: the src VA comment at L248-L249, AssignIdentifier's double compile, the eval-shadow parenthesised clear).
  Fix SI-5 (the remake under Q-155-120 option 1, drafted with diagnosis and prediction, not made). Fix SI-6
  (replaces SI-4: the next stage's first batch).
- **NEXT_Q:** Q-155-121 (Q-155-119 r2 and Q-155-120 drafted, not asked; Q-155-115 held; Q-155-106 reserved).
- **Budgets for 3f** unchanged: compile 6, development 3, diag 1, modules 0.
