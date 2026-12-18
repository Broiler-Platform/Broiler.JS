# SJL-15.5 B-1 redo: specification of the v13 stage scripts (RB-1, paper)

Written 2026-12-11 (stage RB-1 of the B-1 redo, under answers 87a to 90a), paper only: nothing was built, run, tested,
launched or self-tested to write it; the only commands were reads (read-only git, file reads). **This is a
specification, not the scripts.** It decides nothing the owner reserves: where the surviving records do not settle
what a step compares, the point is drafted as a question in section 9 (NEXT_Q = Q-155-48), recommended option first.
(Those questions are now answered, 91a to 99a, and set in v13 by RB-1b. RB-1b also drafted Q-155-57, on the B-1 probes
where node v22 departs from the edition, in `rb2a/SESSION-RESPONSE-rb2a-draft.md`, not asked; so NEXT_Q = Q-155-58, and
the conditional questions of section 9 take numbers from Q-155-58 when they fire. RB-1b's fixer set the review findings
of RB-1b on 2026-12-11; its pre-fix text is `work/pre-fix-rb1b/spec-v13.md`.)
Points the session settles under the standing direction are marked **[S]** with the alternative not taken; they become
session decisions only when the session records them.

*Revised the same day by RB-1's fixer on the three reviews (rule fidelity, gate and safety, hash and records), before
anything ran; the pre-fix text is kept as `work/pre-fix/spec-v13.md`. The owner questions are drafted in
`OWNER-QUESTIONS-v13.md`; section 9 points there.*

*Revised again the same day by the SJL-15.5 B-1 v13 fixer (RB-1's verify problems, reconciled with RB-2a), before
anything gated ran; the pre-fix text is `work/pre-fix-rb1v2/spec-v13.md`. Changed: the backup hygiene rule (5.5), its
temporary index, the output confinement (1.2 item 10), the dotnet smoke moved out of the self-test into 7.1, four
citation slips (0.3, 1.4, 2.3-2.5), the self-test's items 14 and 16-18, and two owner-reserved matters made
configurable with the strict default and left to the questions writer: the snippets reading (2.6) and the work
branch's base with commit 2's merge (5.8).*

*Cross-references renumbered the same day by the questions writer (`s155/questions-48/QUESTIONS.md`, one set of
owner questions Q-155-48 to Q-155-56 for RB-1 and RB-2a); section 9 is now a pointer with the number map, and no
rule, step or constant changed. Pre-edit text: `work/pre-q/spec-v13.md`.*

*Fixed the same day by the reconciliation fixer on two reviews (v13 fixes; the questions), before anything gated ran;
pre-fix text `work/pre-fix-recon/spec-v13.md`. Changed: the model-identifier pattern's version forms (5.5), the
watchdog's start-time check and fire ordering (4.5 item 3), the greps' hit locations (5.6), `--pa-blob` confined to the self-test (7
item 18), the self-test's snippet, version-form and refusal cases and its exit trap (7), the smoke's `TMPDIR` (7.1),
the confinement roots' wording (1.2 item 10), 2.6 item 4's probe source (Q-155-52), and 5.8 and the 0.3 row (a
docs-only merge takes no gated step; `design-2.md` 3.0 now chooses neither route).*

*Set to the owner's answers 91a and 93a to 99a the same day by RB-1b (the v13 updater), on paper with the confined
self-test only; pre-edit text `work/pre-rb1b/spec-v13.md`. Changed: 0.3's work branch base (`WORK_BASE_RULE=ref-783e5759`,
97a); 1.2 items 5 and 8 (the 12-08 file absent only before the merge; docs-only commits between a step and its previous
commit); 2.1 and 2.2 (`PREV_RULE=admitted-and-predicted`, 98a, with the allow file's form checked); 2.5 item 6 (93a's
step-c admission, new); 2.6 (`B1PROBE_RULE=manifest`, 99a; `SNIPPETS_RULE=dev-and-d`, 94a; the probes of 95a); 4.2
(91a); 5.4 and 5.8 (`MERGE_RULE=after-commit-2`, 97a: `merge-v13.sh`, new); 7 (items 6, 16 and the new 19); 8; 9 (every
question answered); 10. Each answer's own words are in RECORDS "Records after the loss", answers 91 to 99.*

*Fixed on 2026-12-11 by the v13 fixer after RB-3's dotnet smoke (`s155/rb3-report.md`, the smoke verifier's problems),
before RB-4; pre-fix text `work/pre-fix-stopservers/spec-v13.md`. `run-v13.sh`'s stop-servers line had run
`dotnet build-server shutdown` in the session's own environment (telemetry on, `TMPDIR=/tmp`): it wrote
`/root/.cache/deviceid`, three MachineId/IsDockerContainer caches and four queued telemetry files under `/root/.dotnet`
(addressed to `dc.services.visualstudio.com`, not NuGet's host) and `/tmp/NuGetScratchroot`. Changed: one dotnet
environment, `lib-v13.sh` `dotnet_env`, for every dotnet invocation of the scripts (1.2 item 4), stop-servers in it
(4.2), the machine record's sdk line in it (1.2 item 6), 7.1's command environment and NuGet's own writes recorded,
and the self-test's items 2 and 16 (the environment a fake dotnet records). A new v13 list follows (6.1); the list
`f47884eb` the self-test and the smoke were taken with is superseded.*

*Fixed again on 2026-12-11 by v13 fix 2 (on the verifier's problems in `s155/v13-fix1-report.md`), before RB-4;
pre-fix text `work/pre-fix-env2/spec-v13.md`. The self-test's fake dotnet had written its whole calling environment
into the kept run folder, the session's tokens, a user address variable and other secrets with it (the session
deleted those files), and `dotnet_env` still passed the rest of the session's environment, tokens included, to every
dotnet call, with `TMP` and `TEMP` left at the session's. Changed: `dotnet_env` starts its command under `env -i`
with an explicit allowlist, `TMP` and `TEMP` equal to `TMPDIR`, and node's folder on `PATH` only for step e's runner
(1.2 item 4); the self-test's fake dotnet records an allowlist of names and values only, never the whole environment,
and a planted token-named variable is checked absent from every recorded call and its value from every file of the
run folder (7 items 2, 16, 18 and the new 20). A new v13 list follows (6.1); the list `1a4c754b` is superseded.*

*Fixed again on 2026-12-11 by v13 fix 3 (on the verifier's one problem in `s155/v13-fix2-report.md`), before RB-4;
pre-fix text `work/pre-fix-env3/spec-v13.md`. Twelve python3 calls of `run-step-v13.sh` still ran with the session's
whole environment, tokens included, among them the code of a repository tree (`compare_parse_corpus.py` from the
candidate tree, the pinned `classify_c.py`). Changed: one cleared environment, `lib-v13.sh` `clean_env`, for every
python3 call of the scripts but `procs-v13.py measure`, which starts the step itself (1.2 item 4); the self-test's fake
`compare_parse_corpus.py` and `classify_c.py` record whether the planted name is set, and the stage scripts are read for
a python3 call outside the cleared environment (7 items 2, 18, 20 and the new 21). A new v13 list follows (6.1); the
list `24ef011f` is superseded.*

*Fixed again on 2026-12-12 by v13 fix 4 (on two defects RB-4's reference runs at 783e5759 showed under the list
`62c97c31`, `b1/notes/RB-4-actions.log` L75-76 and L124-125, `RB-4-interim-report.md` section 2), between runs, after the
recovery from the container restart; pre-fix text `work/pre-fix-4/spec-v13.md`. (a) ref-b ended rc 5: run-step built the
codes aid inside the archived tree (`$TREE/.partc/codes-aid`), where MSBuild imported the tree's root
`Directory.Build.props` (783e5759 L169, a version-less `Microsoft.Net.Compilers.Toolset` reference whose version is set
centrally) into a project that turns central versions off: `NU1015` at restore, both builds; it would have failed every
commit's step b the same way. Changed: the aid is built outside the archived tree, as its own header says (2.4). (b)
ref-c ended rc 10 with 45 `REFSTOP` lines although all 7621 results passed: xunit theory cases whose display names are cut
with `···` share one key, whose outcome list then holds 2 to 5 `Passed`, and check-step read a test as passing only when
its list was exactly `['Passed']`; and a taking's own keys were compared raw while every earlier folder's are read back
escaped (608 of 7552 keys hold a backslash), so the c-35c overlay added 14 twin keys and every commit's step c would have
stopped on 1216 rows. Changed: a key passes when every one of its results passed, two takings compare outcome multisets,
and keys compare escaped (2.1, 2.4, 2.5, 3). Self-test item 22, from the real failing inputs copied as fixtures (7). A new
v13 list follows (6.1); the list `62c97c31` is superseded (`work/list-62c97c31.txt`), and every reference folder taken
under it is retaken under the new one (`b1/notes/RB-4-retake-plan.md`).*

*Fixed again on 2026-12-12 by v13 fix 5 (the owner's answer 105a to Q-155-62, "Read against the reference"), between
runs, before RB-4's retake; pre-fix text `work/pre-fix-5/spec-v13.md`. RB-4's first taking recorded 11 B-1 probes that DIFF
from their manifest at the reference (`REFDIFF`, `FLAG`; N-28); commit 1's design moves nine of them, but
`ff2-arrow-destructured` (reference `undefined`, manifest `5`) is moved by no design, and `blockargs-arrow-non-simple-after`
(reference `THROWS TypeError: undefined is not a function`, manifest `"function|fn"`) only by 3a's; under 99a each would stop
commit 1's step d, the first every later one. 105a: "a dated text written before commit 1 reads ff2-arrow-destructured
against the reference's answer at every commit, and blockargs-arrow-non-simple-after against the reference's answer until
3a and against its manifest from 3a; any other move stops ... Departs from 99a for these two probes only." Changed: the
dated text `b1/notes/dated/dated-2026-12-12-b1probes-reference.md` and its companion list `B1REF_LIST`
(`b1/notes/dated/b1probe-ref-2026-12-12.tsv`) with the constants `B1REF_PROBES` and `B1REF_COMMIT_ORDER`; check-step's
per-probe reading at a commit's step d (2.6 item 3), `b1ref-check`; prestart refusing a commit's launch (4.4) and run-step a
commit's step d without the list; self-test item 23 (7); N-33 (8); the 9 row of Q-155-56. A new v13 list follows (6.1);
the list `0e8f4607` is superseded (`work/list-0e8f4607.txt`). The first taking's `ref` and `ref-verify` trees are kept as
records under `$S/ref-list62c97c31-20261212` and `$S/ref-verify-list62c97c31-20261212` (session reading (xxii)); no script
reads them.*

*Fixed again on 2026-12-12 by v13 fix 6 (fix 5's review, should-fix 2, 4 and 5), between runs, before RB-4's retake;
pre-fix text `work/pre-fix-6/spec-v13.md`. (a) `devcheck-v13.py` still needed every B-1 probe to MATCH for `CLEAN`, so
commit 1's development checks would be NOT CLEAN on 105a's two probes, a certain DEVSTOP after the third (Q-155-39): it now
reads 105a's list exactly as check-step does at a commit's step d, against the retaken reference's step d (5.1). (b)
Nothing checked mechanically that the retaken reference answers 105a's two probes as the dated text records:
`check-ref-v13.py facts` now compares them with a recorded-answers file (`B1REF_RECORDED`), a difference a `REF105A-DIFF`
line and rc 10, and refuses any `--ref`/`--verify` but the real `$S/ref`/`$S/ref-verify` (the first taking's kept trees
included) or a self-test folder (3). (c) The dated text's item 4 fence was indented while its rows were not, so Markdown
rendered the rest as code: a corrected copy `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md` (the old text kept;
the list `B1REF_LIST` does not move) (2.6 item 3). Self-test item 24 (7); N-34 (8). A new v13 list follows (6.1); the list
`b35620e6` is superseded (`work/list-b35620e6.txt`).*

*Fixed again on 2026-12-13 by v13 fix 7 (the owner's answer 111a to Q-155-68, "Fix the list's pattern, retake commit 1's
steps"; ruling (xxxvii)), between runs, after RB-5a-1r's stop and before commit 1's retake; pre-fix texts
`work/pre-fix-7/spec-v13.md` (of 8c9058dd) and `work/pre-fix-7c/spec-v13.md` (of the fixer's e93d85b0). Commit 1's step d
stopped on 32 engine vectors that moved as listed: the admission table's answer `glob:match|*` cannot match a report row
of a vector carrying a divergence field, which `VectorRun.Report` writes `match (divergence no longer holds)|<rendered>`.
`mk-admit-v13.py` now writes that form for the 37 listed vector rows (2.6 item 1); every other `glob:` pattern it writes
was reread against the real report forms at 783e5759, with no other mismatch. 112a's dated text amends design-1-1c 8.1 a
(no script reads it). Self-test item 25 (7); N-35 (8). A new v13 list follows (6.1); the lists `8c9058dd` and the fixer's
`e93d85b0` are superseded (`work/list-8c9058dd.txt`, `work/list-e93d85b0.txt`).*

*Fixed again on 2026-12-14 by v13 fix 8 (the owner's answer 125a to Q-155-7 at commit 3a's step d, "Admit all 29,
retake"); pre-fix text `work/pre-fix-8/spec-v13.md`. (Paragraph written at v13 fix 10, one of fix 8's deferred items.)
`mk-admit-v13.py` reads the 29 rows of 125a's dated text (`rb6a/design-3a-amendment-2026-12-14-125a.md`, pinned) and
appends them to the admission table, `exact:` at the reference's answer and at commit 3a's observed output, no commit id
(2.1, 2.6). Self-test item 26 (7); N-36 (8). A new v13 list follows (6.1); the list `424423fb` is superseded
(`work/list-424423fb.txt`).*

*Fixed again on 2026-12-15 by v13 fix 9 (the owner's answer 129a to Q-155-86 at commit 3b's step d, "Admit four,
retake"); pre-fix text `work/pre-fix-9/spec-v13.md`. (Paragraph written at v13 fix 10.) The same for 129a's 4 rows
(`rb9c/design-3b-amendment-2026-12-15-129a.md`, pinned), after 125a's; a key in both texts is refused (2.1, 2.6).
Self-test item 27 (7); N-37 (8). A new v13 list follows (6.1); the list `4fc1838b` is superseded
(`work/list-4fc1838b.txt`).*

*Fixed again on 2026-12-15 by v13 fix 10 (the owner's answer 130a to Q-155-94, "Add 3c, R3 now"; rulings (lxx) and
(lxxi)(6)), between runs, after R3 and before commit 3c's first gated step; pre-fix text `work/pre-fix-10/spec-v13.md`.
R3 (f711a2b0, docs only) stands on commit 3b (541ebb42), so 3c's steps reach their previous gated commit through one
docs-only commit, which `docs_hops` refused for every id but 3a and 3b. `lib-v13.sh` now holds `DOCS_HOP_ONE_IDS="3c"`:
3c may stand over at most one docs-only commit, never a merge, touching no `STEP_INPUT_PATHS`; `DOCS_HOP_IDS`,
`DOCS_HOPS_MAX` and `config-v13.sh` are unchanged (1.2 item 8, 5.8, N-23). Not taken: `DOCS_HOP_IDS="3a 3b 3c"` with a
per-id hop count in `config-v13.sh`. With it, the deferred v13 nits of fixes 8 and 9 (ruling (lxviii)(2)): wording in
`mk-admit-v13.py` (rc 1) and the admission table's header line (it names the two dated texts; no row moves); self-test
cases in items 6, 19, 26 and 27 (7); these three paragraphs; N-36 and N-37 (8). A new v13 list follows (6.1); the list
`91cb181a` is superseded (`work/list-91cb181a.txt`).*

*Close of v13 fix 10 (2026-12-15), read with each fix 10 note (1.2 item 8, 5.8, 7 item 19, N-23): that
`DOCS_HOP_ONE_IDS`, held in `lib-v13.sh`, carries out ruling (lxx)'s words "DOCS_HOP_IDS gains 3c" is the fixer's
reading, and the session's ruling on it is pending (fix 10 report, section 12.3 item 1); if it is not taken, the config
route needs an owner question and a named exception for `config-v13.sh`. The allowance is by id and count, as 3a's and
3b's are, not pinned to R3's id. Self-test item 19 gains 19r8 and 19r2's suffix check, and 19r no longer stops the
script when the real objects cannot be read (7). The list `d2705d11` is superseded (`work/list-d2705d11.txt`).*

*Fixed again on 2026-12-15 by v13 fix 11 (the owner's answer 136a to Q-155-101, "Host timing, continue"; ruling
(lxxvii)), between runs, after commit 3c's step c stopped on the timing test alone (9.4x, 2956 ms against 315 ms) with
its same-binary 35c rerun passing, and before 3c's step d; pre-fix text `work/pre-fix-11/spec-v13.md`. 136a reads that
taking as host timing for 3c only: the label map takes c -> c-35c and the stage goes on. `lib-v13.sh` now holds
`STEPC_OWNER_IDS="3c"` beside `DOCS_HOP_ONE_IDS`, the dated text `docs/stepc-owner-136a-2026-12-15.md` at its pinned sum,
`stepc_owner_expect` and `stepc_owner`; `commit-candidate-v13.sh` maps c -> c-35c, as for 90a's fail-then-pass, for a
listed commit whose folder holds the owner record `stepc-owner.txt` of that taking's figures, listed by step d's first
launch there (2.2, 2.5 item 3, 5.4, 7 item 9, N-38); on that route steps a, b and c may name the list this fix
supersedes (`STEPC_OWNER_PRIOR_LIST`, `c67f0b3d`, under which they were taken) in place of the current one (5.4).
`STEPC_90A_COMMITS`, `config-v13.sh`, `check-step-v13.py`, the
admission table and the reference are unchanged; run-step's comments only. Not taken: a retake folder `b1/c3c-r`;
widening `STEPC_90A_COMMITS`. A new v13 list follows (6.1); the list `c67f0b3d` is superseded (`work/list-c67f0b3d.txt`).*

*Close of v13 fix 11 (2026-12-15), read with the paragraph above, 5.4 and 7 item 9: commit-candidate finds step d's
first launch by `out=` in any spelling or by d's label and refuses a folder holding a step d with no start line, so the
record's limit never falls back to "now" once d exists; the exit rc 10 needs `c/check-step.rc` 10 too; self-test 9t-9x,
9p2, 9p3. The list carry (5.4, N-38) rests on this text, the README and lib's comments, not on the dated text
`docs/stepc-owner-136a-2026-12-15.md`, whose section 5 was written before the carry was found. `lib-v13.sh` and the
dated text are unchanged. The list `3c875fdd` is superseded (`work/list-3c875fdd.txt`).*

*Fixed again on 2026-12-16 by v13 fix 12 (the owner's answers 140a to Q-155-107, "Correct all at 3e", and 141a to
Q-155-108, "List all"; rulings (lxxxiii) and (lxxxiv)), between runs, after design-3e was accepted and before commit 3e's
candidate; pre-fix text `work/pre-fix-12/spec-v13.md`. The dated text `docs/admit-3e-140a-141a-2026-12-16.md` (pinned)
admits six step-d snippet rows, each at the reference's answer and node's, all toward (s12-function-kinds and 3a-38
under 140a; 3a-10, 3a-21, 3a-41 and s12-offset-key under 141a); `mk-admit-v13.py` reads them with `dated_140a()` after
129a's (2.1, 2.6, N-39). Answer 140a's B-1 reference list `docs/b1probe-ref-2026-12-16-140a.tsv` (pinned in
`lib-v13.sh`) is read in place of config's `B1REF_LIST` from commit 3e on, at step d and in the development checks; the
'written before commit 1' proof is made per list (2.6 item 3, 5.1, N-33, N-34). `config-v13.sh`, `check-step-v13.py`,
`devcheck-v13.py`, `prestart-v13.sh` and the reference are unchanged; run-step's step-d block gains the per-list check.
Self-test item 28 (7); N-39 (8). Not taken: a config edit of `B1REF_LIST` (owner-reserved); a two-list reader. A new
v13 list follows (6.1); the list `512ac15c` is superseded (`work/list-512ac15c.txt`).*

*Close of v13 fix 12 (2026-12-16), read with the paragraph above: 2.1 and 2.6's "Snippets at step d" carry the six rows'
notes, and N-33 says that the unchanged check-step names answer 105a in its INFO and STOP text for whichever list it
reads, the `file:line` naming the list. This text only; the v13 list `ce7bddb5` stands (no script changed at the close).*

*Fixed again on 2026-12-16 by v13 fix 13 (the owner's answer 147a to Q-155-110, "Host timing, continue"; ruling
(lxxxviii)), between runs, after commit 3e's step c stopped on the timing test alone (9.2x, 5068 ms against 554 ms) with
its same-binary 35c rerun passing (00:00:17.5100000), and before 3e's step d; pre-fix text `work/pre-fix-13/spec-v13.md`.
147a reads that taking as host timing for 3e only. Fix 11's single owner answer becomes a per-commit table in
`lib-v13.sh` (`stepc_owner_row <id> <answer> <dated text> <pin> <prior list> <fix> <ruling>`): 3c's row is fix 11's
values (136a, `docs/stepc-owner-136a-2026-12-15.md`, `c67f0b3d`), unchanged in effect; 3e's row is 147a's
(`docs/stepc-owner-147a-2026-12-16.md` 164c6e92, prior list `ce7bddb5`, under which RB-22 took 3e's a, b, c and c-35c).
`stepc_owner` reads the id's row and refuses a record naming another answer than its row's by its own branch;
commit-candidate's carry and step-c line read the commit's own row (2.2, 2.5 item 3, 5.4, 7 item 9, N-38, N-40). Ids
outside the table (3d, 3f, 3g) keep 90a's end. `config-v13.sh`, `STEPC_90A_COMMITS`, `check-step-v13.py`, `run-step-v13.sh`,
the admission table and the reference are unchanged. Self-test 9y0-9y14; 28o3 and 28o4 (fix 12 close R-5, carried). Not
taken: a second constant beside the first; a retake folder `b1/c3e-r`; 3f and 3g (147a is 3e only). A new v13 list
follows (6.1); the list `ce7bddb5` is superseded (`work/list-ce7bddb5.txt`).*

*Close of v13 fix 13 (2026-12-16): three self-test cases (7 item 9: 9y15-9y17) and dated README lines; `lib-v13.sh`,
`commit-candidate-v13.sh` and every rule above unchanged. The fixer's list `18728330` is superseded
(`work/list-18728330.txt`); pre-close text `work/fix13-close/pre/spec-v13.md`.*

*Fixed again on 2026-12-17 by v13 fix 14 (the owner's answers 160a, 161a and 162a to Q-155-129, -130 and -131; ruling
(civ)), between runs, after 3g and its records commit R4 (4234139b, docs only, over o3g 0d446088) and before commit 4's
first gated step; pre-fix text `work/pre-fix-14/spec-v13.md`. All three in `lib-v13.sh`; `config-v13.sh`,
`run-step-v13.sh`, `check-step-v13.py`, `prestart-v13.sh`, `devcheck-v13.py`, the admission table and the reference are
unchanged. 160a: `DOCS_HOP_ONE_IDS="3c 4"`: commit 4 may stand over at most one docs-only commit (R4), never a merge,
none of `STEP_INPUT_PATHS`, nothing outside `docs/` (1.2 item 8; `docs/docs-hop-160a-2026-12-17.md`). 161a: the B-1
commit order is held in lib, config's 12 ids then `4 5 6 7 8 9 10 11` (`B1REF_COMMIT_ORDER_161A`), set over config's
constant at lib's load when that constant is exactly the 12 ids; `to-commit *` is now commit 11; commits 4 to 11 take
answer 140a's list by 3e's route (2.6 item 3; `docs/b1ref-order-161a-2026-12-17.md`). 162a (fix 12 close M-1):
`b1ref_ext_first` refuses an unresolvable base or start line by a named reason instead of skipping it (2.6 item 3,
N-34). Self-test 19s, 28p, 28q (7 items 19 and 28; N-41). Not taken: a config edit under a named exception; one hop for
every later commit; a warning in place of the refusal. A new v13 list follows (6.1); the list `a325089e` is superseded
(`work/list-a325089e.txt`).*

*Fixed again on 2026-12-18 by v13 fix 15 (the owner's answers 165a, 169a and 170a to Q-155-134, -139 and -137;
ruling (cvii)), between runs, before commit 4a's candidate stage; pre-fix text `work/pre-fix-15/spec-v13.md`. All in
`lib-v13.sh`; `config-v13.sh`, `run-step-v13.sh`, `check-step-v13.py`, `prestart-v13.sh`, `devcheck-v13.py`,
`commit-candidate-v13.sh`, the admission table and the reference are unchanged. 165a: commit 4 is split into 4a, 4b,
4c and 4d and is not made; the lib-held B-1 order is config's 12 ids then `4a 4b 4c 4d 5 6 7 8 9 10 11`
(`B1REF_COMMIT_ORDER_165A`), set over config's constant as 161a's was; 4 is outside it and refused; `to-commit *` is
still 11; 4a to 4d take 3e's B1REF route (2.6 item 3; `docs/split-4-165a-2026-12-18.md`). 165a and 169a:
`DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"` (130a; 160a moved from 4 to 4a; 169a), at most one docs-only commit each,
never a merge, none of `STEP_INPUT_PATHS`, nothing outside `docs/`; 4b, 4c and 4d none (1.2 item 8;
`docs/docs-hop-169a-2026-12-18.md`). 170a: rows 4a, 4b, 4c and 4d of the per-commit owner table (2.5 item 3), each
170a, `docs/stepc-owner-170a-2026-12-18.md` at its pin, prior list `-` (none: their steps run under one list),
fix 15, ruling (cvii); 3c's and 3e's rows unchanged. Ruling (cvii)(4): design-4 7.3's switch `BROILER_JS_SHARED_JOIN`
cannot reach a gated step's compiler (every dotnet, node and test262-runner call of a step under `dotnet_env`'s
`env -i` allowlist, every python3 call under `clean_env`; 1.2 item 4); no guard added; self-test 2m and 16a5. Self-test
19s, 19t, 9y0, 9y9, 9y15, 9z, 28p, 28r, 2m, 16a5 (7 items 2, 9, 16, 19, 28; N-42). Not taken: a lib override of
`NOT_MADE_IDS`; a run-step refusal of the switch; a prior list naming `fc9c0684`; config edits. Correction (fix 14
close RN-2): the fix 14 paragraph's "N-34" for 162a reads N-41. A new v13 list follows (6.1); the list `fc9c0684` is
superseded (`work/list-fc9c0684.txt`).*

*Closed on 2026-12-18 (close of v13 fix 15, on its three reviews; ruling (cvii)); pre-close text
`work/fix15-close/pre/spec-v13.md`. `lib-v13.sh` `stepc_owner_row` holds a prior list `-` as an empty value, so
`commit-candidate-v13.sh` (unchanged) carries nothing for 4a-4d, whatever an `env.txt` names (selftest review
should-fix 1; N-43). Dated notes name rows 4a-4d at 2.2, 2.5 item 3 and the carry note (records review should-fix
2), and the self-test at 7 items 2, 9, 16 and 19 (9z0, 9z10, 9z11; 19t4-6 to 19t4-11, 19t7-6 to 19t7-10, 19t9; 2m;
16a5). A new v13 list follows (6.1); the list `8a59813e` is superseded (`work/list-8a59813e.txt`).*

## 0. Conventions

### 0.1 Source tags (every statement carries one or more)

- `[MERGED <repo>@<commit> <path> Lx]`: merged text, read by `git show` at Broiler.JS `18345e2b` ("JS") or Broiler.VM
  `731c0afc` ("VM"; tree-equal to VM `main` `ac12b836`).
- `[TRANSCRIPT Lx]`: `rebuild/src/transcript-extract.txt` (sha256 `5a3b4c3a...`), line x.
- `[RECOVERED report Lx]`: `rebuild/out/recovered/b1c2r-run-report.md` (b4dd1ef9..., the B-1c2r run report with its
  reviews, fixer and verifier), line x. `[RECOVERED c2s-draft Lx]`: `rebuild/out/recovered/SESSION-RESPONSE-c2s-draft.md`.
- `[RECORDS <section>]`: `sjl-rest2/common-rules-1118-reconstructed.md` (the reconstruction, incl. "Records after the
  loss"). `[REPLAN §n]`: `sjl-rest2/b1-replan-draft.md` (its session points 1 and 4-7 accepted at 07:06:07Z).
- `[VM-REF <path>]`: a Broiler.VM window script or log, read as a reference only (not SJL-15.5's script, never reused
  unreviewed; `REPLAN §4`).
- `[NEW v13]` with its reason: decided by this specification because no surviving source states it. Every `[NEW v13]`
  that is not purely mechanical is listed again in section 8 or 9.

### 0.2 Paths (from the task; all absolute)

| Name | Path |
|---|---|
| `REPO` | `/home/user/broiler.js` (main checkout; never edited; its object store is read and the worktree hangs off it) [TRANSCRIPT L170] |
| `WT` | `/home/user/js-sjl155` (worktree, branch `sjl-15-5`) |
| `BUILD` | `/home/user/js-sjl155-build` (one step's clean `git archive`, built; removed at each step's cleanup) [RECOVERED report L212] |
| `SUITE` | `/dev/shm/js-sjl155-suite` (the pinned test262 suite extracted for a step; removed at cleanup) [RECOVERED report L212] |
| `S` | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155` |
| `NOTES` | `$S/b1` (stage notes: `b1/notes`, `b1/scripts`, commit folders `b1/<c>`, dev folders `b1/dev/<c>-dev<k>`) |
| `REF` | `$S/ref` (reference outputs, RB-4) |
| `LOGS` | `$S/b1/logs-v13` (lock file, `gate.log`, `launch-events.log`, `gated.txt`, prestart log) |
| `V13` | `$S/v13` (this spec, the v13 scripts, `scripts-sha256-v13.txt`, `selftest/`) |
| `RS` | `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/running-stages.txt` |
| `VM` | `/home/user/Broiler.VM` (read-only; the pinned test262 tar is read from its object store) |

### 0.3 Fixed inputs and their pins

| Input | Pin | Source |
|---|---|---|
| Base of the reference | `783e57592d09ac4410a169de6300fb8b7c9e7400` | [MERGED JS@18345e2b docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L3-14]; [REPLAN §10 point 5] |
| Work branch base | `783e57592d09ac4410a169de6300fb8b7c9e7400` (`WORK_BASE_RULE=ref-783e5759`): the first commit after the reference (`A3_PREV=ref`) must have it as its parent; main `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` (`MERGE_MAIN`, docs only against 783e5759) is merged after commit 2 by 5.8's procedure, R1 on top | [RECORDS "Records after the loss", 97a (Q-155-54): "the redo's branch starts at 783e5759; main (docs only) is merged after commit 2, R1 on top"]; main is `18345e2b`: [REPLAN §1 L15; checked 2026-12-11 by read-only git, `refs/heads/main`] |
| test262 suite tar | `VM:src/tests/conformance/pins/test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e.tar.gz`, sha256 `f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040` | [TRANSCRIPT L1541]; loss-inventory 2.10 |
| Parse corpus | `conformance/parse/corpus.manifest`, blob `2419aa2a`, sha256 `1c5342104766f14d...` (revision 45) at 783e5759 and 18345e2b [checked 2026-12-11 by `git show`] | [RECOVERED report L25] |
| Frozen blobs (checked at every commit) | `docs/evidence/sjl-15-001/decision-rule.md` 0ea0ace2, `decision-rule-revised-2026-11-17.md` e97aa70b, `inputs/closure-suites.txt` 8a8cf6c7, `.github/workflows/test262-evidence.yml` fc382297, `decision-rule-revised-2026-12-08.md` ba2023f7 [paths checked 2026-12-11 by `git ls-tree`] | [RECOVERED report L24, L539] |
| Frontend freeze | `git diff --quiet 159fd811 <c> -- 'Broiler.ECMAScript/Broiler.ECMAScript.Frontend*'` rc 0 | [RECOVERED report L22, L539]; [MERGED JS@18345e2b docs/roadmap/SharedLibraries.md L5046] (PR-155-3) |
| Step-c timing test | `Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs`, `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount`, bound `quadraticWouldExceed = 8.0`, baseline 500, wide 2000; sha256 a9357e81... at both 783e5759 and 18345e2b [checked 2026-12-11] | [MERGED JS@18345e2b that file L45-L89] |
| Terser for the minified variant | `.github/actions/run-test262-shard/terser/package-lock.json` at 783e5759 | [NEW v13]: no surviving text names how B-1 installed Terser; the repository's own lock is the only pin (section 8, N-9) |

---

## 1. What every gated step shares

### 1.1 One step = one locked run [MERGED VM@731c0afc docs/evidence/sjl-15-001/README.md L835] (PR-31, "One run, one lock")

Each step of a commit (labels `a`, `b`, `c`, `d`, `e-eval-neg`, `e-annexb-neg`, `e-class-neg`
[RECOVERED report L145-161; TRANSCRIPT L47]) and each development check is one invocation of `launch-v13.sh`, which runs
`run-v13.sh` (gate and lock) around `wrap-v13.sh` (script check, disk sampler, watchdog) around `run-step-v13.sh <step>`.
Nothing else runs on the machine while it runs [TRANSCRIPT L70]. Steps run "one at a time, from a clean `git archive`
of the commit" and each is "compared with A-2's reference ... and with the commit before it" [MERGED JS@18345e2b
docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md L12-20].

### 1.2 The common head of `run-step-v13.sh` (before any step's own work)

1. Read the environment interface (1.3); refuse (rc 91) if `B1_LIST_SHA256` is unset or not the sha256 of
   `$V13/scripts-sha256-v13.txt` [TRANSCRIPT L47: "B1_LIST_SHA256"; RECOVERED report L291: "All 7 runs went through
   run-step-v12.sh with B1_LIST_SHA256=86daa821..."].
2. **Archive** [VM-REF docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/scripts/lib-w2.sh L54-73]: `archsize` of the commit
   (section 4.8) gives the tree size; free disk on `/home/user` must be ≥ 8192 + tree MiB before the archive and ≥ 8192
   after it, else exit 88 (section 4.7). `git -C $REPO archive --format=tar <commit40> | tar -xf - -C $BUILD`; the
   archive is the whole commit, `docs/` included [VM-REF same file L54-66; MERGED JS@18345e2b
   decision-rule-revised-2026-12-04b.md L8-9 "each from a clean `git archive`"]. `archive.txt` records commit, mode,
   command, time, `du -sm` and the archsize line. At steps a and b the archive's `conformance/parse/corpus.manifest` must
   be at its pinned sha256 (0.3), else exit 91 ("the manifest digest" is unmoved, [MERGED ... predeclared.md L114-115]).
3. **Suite** (steps a, b, e only; [RECOVERED report L92-100]: `/dev/shm` peak 238 MiB at a, b and the e steps, 0 at c and d):
   check `/dev/shm` free ≥ 2 × the extracted size recorded at RB-4 (until then 600 MiB) else exit 90 [NEW v13: the
   floor is lost; a tmpfs shortfall must stop before extraction]; `git -C $VM cat-file blob 731c0afc:<tar path>` piped
   to a file under `$BUILD/.pin/`, its sha256 checked against `f58ce791...` (else exit 91), extracted to `$SUITE`;
   `suite.log` records the expected and the found sum and the file count [TRANSCRIPT L1541: "the sum the steps'
   suite.log expects"; VM-REF lib-w2.sh L97-101].
4. **Build** [NEW v13; the v12 build command is lost]: `dotnet build -c Release --disable-build-servers -nologo` of the
   projects the step needs, inside `$BUILD`, environment as `run_probes.sh` sets it (`DOTNET_CLI_TELEMETRY_OPTOUT=1`,
   `DOTNET_NOLOGO=1`) plus `MSBUILDDISABLENODEREUSE=1 DOTNET_CLI_USE_MSBUILD_SERVER=0 UseSharedCompilation=false`
   [VM-REF lib-w2.sh L16]. **The dotnet environment** [NEW v13, v13 fixer after RB-3's smoke]: every dotnet invocation
   of the scripts, direct or through a tool (the builds, `dotnet test`, the step-a tool, the codes aid, the vectors,
   `run_probes.sh`, the snippets, `run_test262.py`; the machine record's sdk line, item 6; `run-v13.sh`'s stop-servers,
   4.2), runs through one function, `lib-v13.sh` `dotnet_env <folder> [--node]`, and so in exactly one environment,
   which it starts with `env -i` and an explicit allowlist [v13 fix 2], so nothing else of the session's environment
   (no token, key, credential, address or session variable) reaches a build, a test, node or NuGet:
   - passed from the caller when set, by name: `HOME`, `USER`, `LOGNAME`, `SHELL`, the proxy (`HTTPS_PROXY`,
     `HTTP_PROXY`, `NO_PROXY`, each also in lower case) and the CA files (`SSL_CERT_FILE`, `SSL_CERT_DIR`,
     `NODE_EXTRA_CA_CERTS`, `REQUESTS_CA_BUNDLE`, `CURL_CA_BUNDLE`), which the package restore needs to reach its source;
   - `PATH` rebuilt: `DOTNET_ROOT_DIR`, then `/usr/local/bin:/usr/bin:/bin` (python3, git, bash, timeout, env: what
     `run_probes.sh` and `run_test262.py` call besides dotnet), then, with `--node` only (step e's `run_test262.py`,
     for Terser and the reference engine), the folder of `NODE_BIN` as the caller's `PATH` finds it (rc 2 when it is
     not found);
   - set: `DOTNET_ROOT` to `DOTNET_ROOT_DIR`, `DOTNET_CLI_TELEMETRY_OPTOUT=1`, `DOTNET_NOLOGO=1`,
     `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, the three above, `TMPDIR`, `TMP` and `TEMP` all `<folder>`,
     `NUGET_SCRATCH=<folder>/NuGetScratch` (NuGet's scratch, else `<TMPDIR>/NuGetScratch<user>`), `TZ=UTC`.

   Nothing else passes: `LANG`, `LANGUAGE`, every `LC_*` and `BROILER_*` are absent (run_probes.sh's `clean()`) unless
   the call names one in its own `NAME=VALUE` list (step d's `BROILER_VECTORS_REPORT`, the probes' `PROGRAM` and
   `PROBE_SECONDS`). The folder is `$BUILD/.tmp-<label>` (`dotnet_tmp <label>`), and `dotnet_env` refuses (rc 2) one
   not strictly under `$BUILD`. So dotnet, MSBuild and NuGet write no scratch under `/tmp`, queue no telemetry and
   write no first-run files; NuGet's restore keeps its own folders (7.1).

   **The python environment** [v13 fix 3]: every python3 call of the scripts runs through `lib-v13.sh`
   `clean_env <folder|->`, the same `env -i` without the dotnet settings, the proxy or the CA files: `HOME`, `USER`,
   `LOGNAME` and `SHELL` passed when set, by name; `PATH=/usr/local/bin:/usr/bin:/bin`; `TZ=UTC`; with a folder (strictly
   under `$BUILD`, refused otherwise, rc 2) `TMPDIR`, `TMP` and `TEMP` all that folder, with `-` none of them; nothing
   else. In `run-step-v13.sh` it is `pyclean()`, `clean_env $BUILD/.tmp-<label>`, and runs the code of a repository
   tree, step a's `compare_parse_corpus.py` from the candidate tree and step b's pinned `classify_c.py` under
   `$TREE/.partc` (step e's `run_test262.py` runs in `dotnet_env --node`, as cleared), and v13's own: the seven
   `check-step-v13.py` calls and the two inline `python3 -c`. The other scripts' python3 calls run in `clean_env -`:
   `listed_by`'s inline `python3 -c`, `live()`, the machine record's process line, prestart's two `check-step-v13.py`
   calls and gate scan, the gate's scans in `run-v13.sh`, wrap's process-tree snapshot. The one exception is
   `run-v13.sh`'s `procs-v13.py measure`, which starts the step itself and so passes on its environment interface
   (1.3); every python call inside the step is cleared on its own. None of these programs reads a variable (checked by
   name: no `os.environ`, `getenv` or `tempfile` use in `check-step-v13.py`, `procs-v13.py`'s scans, or
   `compare_parse_corpus.py` and `classify_c.py` at `PARTC_COMMIT`); all they need is an argument, so no variable is
   passed beyond the four. So no token, key, credential, address, proxy or session variable reaches python. git, which
   runs no code of a tree, runs outside both with the step's exported `TMPDIR`, `TMP`, `TEMP` and `NUGET_SCRATCH`. A failed build is kept and built once more in the same tree (35c); failing twice is exit 5
   and a stop to the owner [VM-REF lib-w2.sh L117-122; MERGED VM@731c0afc README L1350-1355 (35c)]. The build's
   warning lines are kept as `build-warnings.txt` (sorted, folder-normalised) [VM-REF lib-w2.sh L124]. **Reading (o)'s
   warning stop, from commit 1** [RECORDS "Records after the loss", 92a: "reading (o)'s warning stop applies from commit
   1"; reading (o), `rb2a/design-1-1c.md` L94: "every A-3 step also fails on any new build warning against the
   reference"]: outside the reference, after the step's own check, `check-step-v13.py warnings` compares the step's
   `build-warnings.txt` with the reference's same step (`$REF/<step>`, at its `hashes.txt`), each line keyed with its
   `(line,col)` positions removed (a warning on a moved line is the same warning [NEW v13]); a warning the reference
   does not have is a `WARNSTOP` line, appended to `check-step.txt` with a last `SUMMARY ... rc=10` and `check-step.rc`
   10, and the step ends rc 10 (a stop, Q-155-7's family; before step c's timing rule, so 90a does not continue over
   it); one the reference has and the step lacks is an INFO line; `warnings-check.txt` records the comparison; a
   reference file missing or off its hashes is rc 4. At every step label of every commit, 1 onwards; the reference
   records and compares nothing; the development checks keep devcheck's "build warnings 0" (5.1).
5. **Freeze re-read**: the five frozen blobs and the Frontend freeze of 0.3 at the commit under test; any change is
   exit 91 and a stop [RECOVERED report L22-24, L163]. The 12-08 dated file is absent at `783e5759` (filed later), so
   at the reference it is read as "absent at the reference" [NEW v13: checked 2026-12-11 by `git ls-tree`]; and, by
   answer 97a ("allows the 2026-12-08 frozen file to be absent before the merge"), at a commit **before the merge**: one
   that contains `REF_BASE`, does not contain `MERGE_MAIN`, and whose id (its folder's `commit-id.txt`) is one of
   `MERGE_BEFORE_IDS` (`1 1a 2`: 1b and 1c are recorded as not made by 92a; a development object, which has no id, by
   ancestry alone), while
   `MERGE_RULE=after-commit-2` and `WORK_BASE` = `REF_BASE`. At the merge and at every commit after it the file is
   **required** at its blob like the other four (a 3a made without the merge lacks it and stops, 91). One function,
   `lib-v13.sh` `freeze_at <repo> <commit> <id>`, is read by run-step, commit-candidate and the merge (5.8); its lines are
   `frozen OK`, `frozen absent-at-reference`, `frozen absent-before-the-merge` and `frozen FAIL`. [97a; the id rule is
   NEW v13: ancestry alone would let a 3a made without the merge pass, which 97a's "required after" does not allow.]
6. **Machine record** before and after the step (`machine-before.txt`, `machine-after.txt`: time, `/proc/loadavg`,
   nproc, sdk version (read in the dotnet environment of item 4, the step's folder), OS, `df -m /home/user` and `/dev/shm`, matching processes) [VM-REF
   docs/evidence/sjl-15-001/first-takings/after/gate/w17-after.machine.txt].
7. **The commit's id** [NEW v13]: outside the reference and the development checks, the commit folder's
   `commit-id.txt` (one line, `<brief id> TAB <commit40>`, written and cont-listed before the commit's first gated step)
   must HASHCHECK OK and name the commit under test; it alone gives answer 90a's scope (2.5). `B1_COMMIT_ID`, if set,
   must equal it (a free variable left from an earlier launch can no longer widen 90a). An id in `NOT_MADE_IDS`
   (`1b 1c`: 92a, "1b and 1c recorded as not made") is refused (rc 2) [RB-1b fixer]. Refused: rc 2 or 91.
8. **The previous commit's folders** [NEW v13]: `A3_PREV` is resolved with `realpath -m` and must lie under `$S`. Outside
   the reference, every folder the check will read (`$REF/<step>`, the previous commit's `<step>` by its label map, and
   for step b both `a` folders) must name in `archive.txt` the commit it belongs to (`783e5759` for `$REF`; for the
   previous commit's, the commit its folder's `commit-id.txt` names, at HASHCHECK OK) and check at its `hashes.txt`. With
   `A3_PREV=ref` the commit's parent must be the work branch base `WORK_BASE` (`783e5759`, 97a; 0.3, 5.8; with
   `WORK_BASE_RULE=pending` there is none and the step is refused, rc 2). Otherwise the commit's parent must be that
   previous commit, or reach it along first parents through **docs-only commits** only (`lib-v13.sh` `docs_hops`:
   only for a commit whose id is in `DOCS_HOP_IDS` (`3a 3b`: 87a's "commit 2 with merge and R1, 3a, R2, 3b" puts the
   merge and R1 before 3a and R2 before 3b; any other commit's parent must be its previous gated commit) [RB-1b fixer];
   each hop changes nothing outside `docs/` against its first parent and none of `STEP_INPUT_PATHS` (what a step reads
   from its tree under `docs/`: the step-a tool's folder, the probe harness `docs/evidence/sjl-15-001/probes`, the
   corrections tables and `inputs/closure-suites.txt`; main's `18345e2b` changes none of them, read-only `git diff` of
   2026-12-11) [RB-1b fixer]; a two-parent one must be the recorded merge, second parent `MERGE_MAIN`,
   `$MERGE_DIR/merge-id.txt` at HASHCHECK OK naming it; at most `DOCS_HOPS_MAX` = 3), each hop written to `env.txt` as a
   `docs-only hop` line; anything else is refused (rc 2, or 91 for a merge id not at its listed sum: `docs_hops` returns 2
   for it and run-step maps that to 91, as for the other hash refusals)
   [97a: "merged after commit 2, R1 on top", so 3a's parent is R1 and its previous gated commit is commit 2; the lost
   3a was compared "against commit 2" (RECOVERED report L253); NEW v13 for the mechanism, N-23]. The previous commit's `label-map.txt` must check at its `label-map.sha256` and HASHCHECK
   OK; `A3_PREV_LABEL` and `A3_A_LABEL`, if set, must equal its rows. Refused: rc 2 or 91.
   *(2026-12-15, v13 fix 10, answer 130a ("Add 3c, R3 now"): a commit whose id is in `DOCS_HOP_ONE_IDS` (`3c`, held in
   `lib-v13.sh` beside `docs_hops`, not in `config-v13.sh`) may also stand over docs-only commits, at most one (R3
   f711a2b0 over commit 3b 541ebb42), never a merge, under the same two checks (nothing outside `docs/`, none of
   `STEP_INPUT_PATHS`); `DOCS_HOP_IDS` (`3a 3b`) and `DOCS_HOPS_MAX` are unchanged, and any other id (3d and later) is
   still refused; self-test 19r.)* *(2026-12-15, close of v13 fix 10: by id and count, not pinned to R3's id; whether
   this lib-held list carries out (lxx)'s "DOCS_HOP_IDS gains 3c" awaits the session's ruling, fix 10 report 12.3 item
   1.)* *(2026-12-17, v13 fix 14, answer 160a "One hop for 4", ruling (civ): `DOCS_HOP_ONE_IDS="3c 4"`; commit 4
   may stand over at most one docs-only commit (R4 4234139b over o3g 0d446088), never a merge, under the same checks;
   the merge refusal names the id's answer (130a for 3c, 160a for 4); 5 and every later id are still refused; self-test
   19s.)* *(2026-12-18, v13 fix 15, answers 165a and 169a, ruling (cvii): `DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"`;
   160a's hop moves from 4 to 4a (4 is not made); each of 5 to 11 may stand over at most one docs-only commit under
   the same checks, the merge refusal naming 169a; 4, 4b, 4c, 4d and 12 are refused; self-test 19s, 19t.)*
9. **Folders that must not exist** [NEW v13]: `<out>` must be empty (bar `logs/`), and `<out>-35c`, `$BUILD/<label>`
   and (steps a, b, e) `$SUITE` absent, all checked before the archive (rc 2 or 3); launch and prestart check them too.
10. **Output confinement** [NEW v13, from RB-1's verify, check 4]: every output argument (`<out>` of `launch-v13.sh`,
   `wrap-v13.sh` and `run-step-v13.sh`; `--dir` of `check-step-v13.py check` and `timing`; `<commit folder>` of
   `commit-candidate-v13.sh`; `--out` of `devcheck-v13.py`, `devcmp-v13.py`, `check-ref-v13.py` and `mk-admit-v13.py`)
   must be absolute and resolve strictly under one of the configured roots `$S/b1`, `$REF`, `$REF-verify` or
   `$V13/selftest` (`CONFINE_ROOTS` in `config-v13.sh`, built from `$S` and `$REF`; in self-test mode these are the
   rebased ones, which the self-test's own overrides file could reassign, and outside it no override is read; the
   Python scripts derive four roots of their own from their folder `$V13/scripts`: the real `$S/b1`, `$S/ref`,
   `$S/ref-verify` and `$V13/selftest` in every mode, so in self-test mode they differ from the shell's but still hold
   every self-test output, all of which lie under `$V13/selftest`; in real mode the two sets are equal, and both accept
   an output under `$V13/selftest`), with no symbolic link below the root:
   the path's `realpath` must equal the root's `realpath` plus the path's own lexical tail. `mk-admit-v13.py` also
   accepts exactly `$V13/scripts/admit-v13.tsv`, the admission table's configured place. Anything else is refused with
   one `CONFINE-REFUSED` line and rc 2 before the first write (a mistyped `<out>` under `/home/user/broiler.js` can no
   longer write into the main checkout). In self-test mode `$S`, `$REF` are rebased under `$V13/selftest/`.

### 1.3 The environment interface of `run-step-v13.sh` (names from v12)

| Variable | Meaning | Source |
|---|---|---|
| `B1_LIST_SHA256` | sha256 of the v13 list; the step refuses any other | [TRANSCRIPT L47]; [RECOVERED report L291] |
| `A3_PREV` | the previous commit's step folder root (e.g. `b1/c3a4`), compared at every step; for the first commit after the reference, `A3_PREV` is `ref` | [RECOVERED report L145; TRANSCRIPT L47] |
| `A3_PREV_LABEL` | this step's label inside `A3_PREV`, read from the previous commit's label map (`c` or `c-35c` for step c); the label map decides, and a value that differs from its row is refused (1.2 item 8) | [RECOVERED report L145, L291 "A3_PREV_LABEL follows 3a's map"] |
| `A3_A_LABEL` | the label of step a inside `A3_PREV` (step b's classifier takes the previous commit's step-a report as its "base c") | [RECOVERED report L145] name; use [NEW v13], from `classify_c.py`'s usage `<base c> <after c> <base d1> <after d1>` [MERGED JS@18345e2b docs/evidence/sjl-15-001/tools/part-c/classify_c.py L98] |
| `A3_ALLOW` | absolute path of this commit's allow file (section 2.2), logged in full with its sha256 in the prestart log; HASHCHECKed at prestart and at the step (91), and proved listed in a cont list recorded by the commit's first launch (6.3); unset means "no allow file" | [RECOVERED report L109, L291 "A3_ALLOW given in full as an absolute path"]; checks [NEW v13] |
| `B1_LABEL` | an output label other than the step's own (development checks `c<id>-dev<k>`; the reference's labels) | name [RECOVERED report L145, "B1_LABEL unset"]; meaning [NEW v13] (v12's lost) |
| `B1_DEV_SNIPPETS` | a development check's snippet folder with its manifest | [RECOVERED c2s-draft L105-L109] |
| `B1_SNIPPETS` | step d's snippet folder with its manifest, required at step d under `SNIPPETS_RULE=dev-and-d` (2.6) | [NEW v13]: 89a's "new B-1 probes and snippets" at step d; answer 94a ("At step d as well") |
| `B1_PROBES` | the folder of the new B-1 probes (89a) with its manifest | [NEW v13]: under 89a the probe population is new (section 2.6) |
| `B1_COMMIT_ID` | optional; if set, must equal the commit folder's `commit-id.txt` id (1.2 item 7), which alone gives 90a's scope | [NEW v13] |

### 1.4 What every step folder holds

`archive.txt`, `suite.log` (a, b, e), `build.log.gz`, `build-warnings.txt`, the step's outputs (below),
`check-step.txt`, `check-step.rc`, `logs/` (`disk.log`, `watchdog.txt`, `gate-lines.txt`, `<label>.out.txt`,
`<label>.err.txt`, `<label>.exit.txt`, `machine-before.txt`, `machine-after.txt`), and `hashes.txt` (`sha256sum` of every
file in the folder but itself, written last) [RECOVERED report L90 "Disk figures come from each step's `logs/disk.log` and
`logs/watchdog.txt`", L157 "rc 10", L291 "check-step.rc is 10"; L543-545 "sha256sum -c hashes.txt in ... every b1/c3b2 step folder"].
"Written last" means by the folder's last writer: `wrap-v13.sh` writes `hashes.txt` after `run-step-v13.sh` has exited
and after its own `disk.log` sample, `watchdog.txt` and exit file, so every figure the report quotes is covered
[NEW v13: the reviewed draft hashed in `run-step`, before `wrap`'s last writes, and every folder would have failed its
`sha256sum -c`]. A 35c folder (`<out>-35c`) gets a copy of `archive.txt` and its own `hashes.txt` from `run-step`.

### 1.5 Return codes

| rc | Meaning | Source |
|---|---|---|
| 0 | step ran and `check-step` found no STOP | [RECOVERED report L147-156] |
| 10 | `check-step` wrote one or more STOP lines (`check-step.rc` = 10) | [RECOVERED report L157, L563] |
| 3, 5, 7 | a folder that must not exist exists, or the archive failed (the floors are 88, 4.7) / build failed twice / script check failed | [VM-REF lib-w2.sh L59, L122; wrap-w2.sh L11]; 3's floor meaning moved to 88 [NEW v13] |
| 2, 4, 6 | usage or a refused input / check-step could not compare / a run failure after its one 35c rerun, or a build that passed only at its 35c second build (a stop to the owner either way) | [NEW v13]; 6 from 35c [MERGED VM@731c0afc README L1350-1355] |
| 87, 88, 90, 91 | watchdog and launcher ends (section 4.7) | numbers [RECOVERED report L102]; meanings [NEW v13] |

---

## 2. The gated steps

### 2.1 `check-step-v13.py`: the comparison every step ends with

Inputs: this step's outputs; `$REF/<step>` (the reference, A-2's base `783e5759`, re-taken at RB-4); `$A3_PREV/$A3_PREV_LABEL`;
the hashed list; the allow file; the dated lists in force. Output: `check-step.txt` (one line per difference, then one
summary line), `check-step.rc`.

- **Rows.** Each step defines its rows (2.3-2.7): a key and an answer. Two folders are compared row by row after
  folder-name normalisation (the step folder's own path and the build folder's label are replaced by fixed tokens)
  [RECOVERED report L549 "once folder names are mapped", L551]. Keys and answers are compared in the form `rows.tsv`
  writes them (backslash, tab, CR and LF escaped), the step's own taking as every earlier folder's [v13 fix 4: the
  taking's own keys were compared raw and an earlier folder's escaped, so a key with a backslash never met its twin].
- **Against the reference.** A row whose answer differs from `$REF`'s is **NOTE** when the hashed list names that row at
  that answer, and **STOP** otherwise. "A difference outside it stops the step and is reported" [MERGED JS@18345e2b
  docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md L17-21]. The hashed list is `predeclared.md` with
  its tables and the addenda of 2026-12-04b, 2026-12-05 and 2026-12-06, read from their filed, merged copies under
  `docs/evidence/sjl-15-001/cutover/predeclared/a0/` at 18345e2b, each checked against the SHA-256 its dated file names
  [MERGED JS@18345e2b docs/evidence/sjl-15-001/cutover/predeclared/README.md L1-30]; and the dated rule files' row
  admissions (12-04b items, 12-05 item 1, 12-06 item 1, 12-08's two J rows) [MERGED ... decision-rule-revised-2026-12-05.md
  L108-114; -2026-12-06.md L112-119]. A row under a K entry marked **no row** is a STOP and conditional Q-155-7
  [MERGED ... predeclared.md L192-193].
  *(2026-12-14, v13 fix 8, answer 125a: the hashed list also holds 29 `d|snippet` rows from 125a's dated text
  `rb6a/design-3a-amendment-2026-12-14-125a.md`, each `exact:` at the reference's answer and at commit 3a's observed
  output (the sha256 form of 2.6's "Snippets at step d"); `mk-admit-v13.py` writes them after every other row. They
  read no commit id: the move against the previous commit still needs the commit's allow file (2.2, 98a).)*
  *(2026-12-15, v13 fix 9, answer 129a: it also holds 4 `d|snippet` rows from 129a's dated text
  `rb9c/design-3b-amendment-2026-12-15-129a.md`, each `exact:` at the reference's answer and at commit 3b's observed
  output, after 125a's rows; read the same way, with no commit id.)*
  *(2026-12-16, v13 fix 12 and its close, answers 140a and 141a: it also holds 6 `d|snippet` rows from the dated text
  `docs/admit-3e-140a-141a-2026-12-16.md` (pinned in `mk-admit-v13.py`, `dated_140a()`), each `exact:` at the
  reference's answer (= commit 3d's) and at node's answer for commit 3e (s12-function-kinds and 3a-38 under 140a; 3a-10,
  3a-21, 3a-41 and s12-offset-key under 141a; all toward), after 129a's rows; read the same way, with no commit id
  (3e's allow file is their scope, 98a). 3b-17's return to the reference's answer needs no row (N-39).)*
- **Not read (89a).** The scratch dated lists of 2026-12-09 and 2026-12-10 and `b1/c3b/allow-prev.txt` are lost, and
  under 89a the rows they admit (48b's eight items, 79a's four) are recorded as not read; v13 has no code path for
  window-1 keys (`d-w1 ...`) [RECORDS "Records after the loss", 89a; RECOVERED report L109, L153].
- **Against the previous commit.** A row whose answer differs from `$A3_PREV/$A3_PREV_LABEL`'s is written as
  `NOTE ... against the previous commit, allowed (<source>)` or as STOP [RECOVERED report L153-155, L253]. **How v12
  decided between the two is lost** (3a's 132 "allowed" previous-commit NOTEs against commit 2 came from a rule or file
  no surviving text quotes, [RECOVERED report L253, L413]). The owner answered **98a** (Q-155-55, "Admitted and
  predicted"): "a move against the previous commit is allowed only when its new answer is admitted against the
  reference and the commit's reviewed design predicted it, in an allow file written before the commit's first gated
  step; anything else stops (Q-155-7)" [RECORDS "Records after the loss", 98a]. v13 sets the hashed constant
  `PREV_RULE=admitted-and-predicted`: a previous-commit difference is NOTE only if the current answer is admitted
  against the reference (equal to it, or NOTE above, 93a's step-c NOTE included) **and** the row is named, with both
  answers, in `A3_ALLOW` (2.2; 79a's form, [RECORDS §3, 79a]); otherwise STOP, its line saying which half failed
  ("the new answer is not admitted against the reference" or "no allow-file row names it with both answers"). The other
  values (`strict`, `admitted`, `reference-only`) stay in `check-step-v13.py` for its self-test only; the value name
  `admitted-predicted` of the earlier text is refused (rc 2).
- **Line forms** [NEW v13; v12's exact forms are lost, these keep the elements the reports quote]:
  `STOP <step> <key> ref=<a> now=<b> (not in the list)`; `STOP <step> <key> prev=<a> now=<b> (against the previous
  commit, not allowed)`; `NOTE <step> <key> ref=<a> now=<b> (<list file>:<line or row>)`; `NOTE <step> <key> prev=<a>
  now=<b> (against the previous commit, allowed (<allow-file>:<line>))`; for test outcomes `<answer>` is the outcome
  list, e.g. `['Passed'] -> ['Failed']` [TRANSCRIPT L1554 quotes "a STOP for DeclarationDenseSourceTests.
  ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount ['Passed'] -> ['Failed']"]; last line `SUMMARY <step>
  stop=<n> note=<m> rows=<r> rc=<0|10>` [RECOVERED report L563 "32 STOP lines plus the summary line"].
- **INFO lines** [NEW v13] record what is read but not judged, never counted as NOTE or STOP: a step-e failure message
  that moved with the status unchanged (2.7), each B-1 probe's MATCH reading and each B-1 probe move that matches its
  manifest (2.6, 99a), and an allow-file row of the step that no move used (2.2).
- **rc** 10 if any STOP, else 0; written to `check-step.rc` [RECOVERED report L157].
- **A list stop is not a run failure** (B-1c2r's reading, departure 5): a row moved by the commit is a STOP and goes to
  the stop rules; it never triggers a 35c rerun. Only a run failure (a tool's non-zero exit that is not its by-design
  answer, an incomplete report) takes the 35c rerun [RECOVERED report L204; MERGED VM@731c0afc README L1350-1355].
  Step c's timing test is the one test-level exception (2.5).

### 2.2 Allow files, dated lists and label maps

- **Allow file** (`b1/<c>/allow-prev.txt`): one row per admitted previous-commit move: `<step>\t<key>\t<prev answer>\t
  <now answer>\t<design reference>`; written before the commit's first gated step, hashed into the cont list, referenced
  by absolute path as `A3_ALLOW`, frozen [RECOVERED report L109; RECORDS §7 82a "the frozen allow file"; RECORDS §3 79a
  "The session writes 3b's allow file with the same four rows against 3a"]. The rule is 98a's (2.1): the rows are the
  commit's reviewed design predictions, written at RB-2's acceptance. **Its form, checked** [NEW v13, 98a]: each
  non-comment line exactly five tab-separated fields; the step one of `a b c d e-eval-neg e-annexb-neg e-class-neg`
  (a row of step `c` also answers `c-35c`); the key of that step's kind (`<kind>|...`, the keys of 2.1's row list); the
  two answers as `rows.tsv` writes them (escaped) and different; a design reference that is not empty; each (step, key,
  previous answer) once. `check-step-v13.py allow-check --allow <file>` prints `ALLOW OK <file> rows=<n> sha256=<sum>`
  (rc 0) or `ALLOW-REFUSED <reason>` (rc 2); prestart and run-step refuse a file of any other form before any work (91),
  and `check` refuses to compare with one (rc 2), so nothing is ever read as allowed from it. The session runs `allow-check` before it lists the file. A row of the
  step that no move used is an INFO line. Checked as before [NEW v13]: HASHCHECK at prestart and at the step; "written
  before the commit's first gated step" proved from `cont-recorded.txt` (a recorded cont list, at or before the
  commit's first `start` line in `launch-events.log`, covers its listing; 6.3), not from the batch header's text;
  commit-candidate requires every step under the same allow-file sum, and the file still at it. A commit with no
  predicted previous-commit move needs no allow file (every such move then stops).
- **Dated lists**: a dated rule file or companion list may admit rows only as the merged rule allows (PR-155-22, written
  and hashed before the step it names) [MERGED JS@18345e2b SharedLibraries.md L5065]; a list written after a run was
  seen is the owner's (Q-155-7's "Admit by row, dated" option) [RECORDS §10].
- **Label map** (`b1/<c>/label-map.txt`, written at commit before the fast-forward, hashed into `label-map.sha256`, and
  listed by the session in the cont list before the next commit's first step): `<step>\t<label taken>`; step c maps to
  `c` or, when 90a's case arises, `c-35c` [TRANSCRIPT L47 "label map c -> c-35c"; RECORDS "Records after the loss" 90a].
  The next commit's labels come only from this file [RECOVERED report L291]; `A3_PREV_LABEL` is a check of it.
  *(2026-12-15, v13 fix 11, answer 136a: step c also maps to `c-35c` for a commit in `lib-v13.sh` `STEPC_OWNER_IDS`
  (3c) whose timing-only stop outside 90a is answered by the owner record `stepc-owner.txt` in its folder (2.5 item 3).)*
  *(2026-12-16, v13 fix 13, answer 147a: and for commit 3e, the ids being the rows of `lib-v13.sh`'s per-commit owner
  table, each with its own answer (2.5 item 3).)*
  *(2026-12-18, v13 fix 15 and its close, answer 170a: and for commits 4a, 4b, 4c and 4d, rows of the same table,
  each 170a (2.5 item 3).)*
  **What `c-35c` holds** [NEW v13]: 90a's "its label map taking the passing rerun" replaces the timing answer, not the
  step's population, so `c-35c/rows.tsv` is the first taking's rows with the rerun's rows overlaid (the whole
  population), and `c-35c/rerun-rows.tsv` the rerun alone; the next commit's step c compares with the overlaid rows.
  (The reviewed draft wrote the rerun's one row as `rows.tsv`, so the next commit would have read every other test as
  absent and stopped.)
- **Commit id** (`b1/<c>/commit-id.txt`, 1.2 item 7) [NEW v13].
- **The dated one-row step-c list** (93a; 2.5 item 6): `$S/b1/notes/dated/stepc-admit-2026-12-11.tsv`
  (`STEPC_ADMIT_LIST`), hashed before the reference run.

### 2.3 Step a: the parse corpus at P and K

- **Runs** the parse-corpus tool of bundle `sjl-12-001`, built from the archive's
  `docs/evidence/sjl-12-001/tools/parse-corpus/parse-corpus.csproj` with `--artifacts-path` under `$BUILD/art`:
  `env -u LANG TZ=UTC dotnet $T --manifest conformance/parse/corpus.manifest --test262 $SUITE --out a/parse-corpus-c.tsv.gz`
  (every `LC_*` and `BROILER_*` unset; the tool refuses otherwise; exit 2 is a refused environment) [MERGED JS@18345e2b
  decision-rule-revised-2026-12-04b.md L9-10 "step a, the parse-corpus tool of bundle sjl-12-001 at the configurations
  P and K"; MERGED JS@18345e2b docs/evidence/sjl-12-001/tools/parse-corpus/README.md L96-L139].
- **Rows**: (input id, variant, configuration P|K) → outcome, exception type, message.
- **check-step**: against `$REF/a` and the previous commit's `a`; listed moves are part C's (`predeclared.md` §3,
  `part-c-p-moves.tsv`, addendum 12-04b item 2 (EE0162 four variants), 12-05 item 1 (`J000072`, `J001979` at K),
  12-08's two rows) [MERGED ... predeclared.md L56-L133; decision-rule-revised-2026-12-04b.md L149; -2026-12-05.md
  L108-114]. Step a reads outcomes only, so it admits by key: a P move of a `part-c-p-moves.tsv` line, a K move
  accepted or crashed to refused, and a refusal whose message moved (class M), each for the strict, sloppy and module
  variants only (no raw or json variant moves, §3.5); the row of each such move is held to the list at step b (2.4).
  Also runs
  `scripts/compliance/compare_parse_corpus.py acceptance` (outcome list) as a cross-check written beside it, deciding
  nothing [MERGED JS@18345e2b SharedLibraries.md L5068 (PR-155-25)].

### 2.4 Step b: the dump, the codes aid, part C's classifier and the closure-sensitive test classes

- **Runs** (one locked run): (1) the same tool `--dump --order manifest` → `b/parse-corpus-d1.tsv.gz`; (2) the codes
  reading aid `docs/evidence/sjl-15-001/tools/part-c/codes-aid/` built and run at P and K over the inputs the commit
  refuses, built **outside the archived tree** in `$BUILD/.aid-<label>/codes-aid`, as the aid's own header says
  ("scratch, outside any repository tree", `codes-aid.csproj` at `PARTC_COMMIT`) [v13 fix 4: built inside the tree,
  `$TREE/.partc/codes-aid`, it imported the tree's root `Directory.Build.props`, whose version-less
  `<PackageReference Include="Microsoft.Net.Compilers.Toolset" PrivateAssets="all" />` (783e5759 L169; its version is
  set centrally in `Directory.Packages.props`) met the aid's `ManagePackageVersionsCentrally=false`: `NU1015` at restore,
  both builds, RB-4's ref-b rc 5]; no folder from the aid's folder up to `/` may hold a file MSBuild, NuGet or the SDK
  reads from a parent folder (`Directory.Build.props`, `Directory.Build.targets`, `Directory.Build.rsp`,
  `Directory.Packages.props`, `global.json`, `NuGet.config`, any case), else the step is refused before the build (rc 2);
  its restore reads the published packages (`Broiler.ECMAScript.Frontend` 0.1.0-preview.13, `Broiler.Unicode.*` and
  `Broiler.Regex` 0.1.0-preview.6) through the user-level NuGet configuration and the session's proxy, the allowed
  restore of 7.1; its warnings enter `build-warnings.txt` with its folder written `.aid/`; (3) `classify_c.py <records root> <manifest> <base c> <after c> <base d1> <after d1> <out dir>`, once with the
  reference (`$REF/a`, `$REF/b`) as base and once with `$A3_PREV/$A3_A_LABEL` and `$A3_PREV/$A3_PREV_LABEL` as base;
  (4) `dotnet test` of the closure-sensitive classes: the 19 classes of `inputs/closure-suites.txt` (blob 8a8cf6c7)
  plus `DirectEvalStrictnessAndHeritageTests` (PR-155-15), by `--filter` on their fully qualified names, in each
  project they live in, `--logger trx` [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L10-11; MERGED
  JS@18345e2b docs/evidence/sjl-15-001/tools/part-c/README.md L1-L22; classify_c.py L98; SharedLibraries.md L5058;
  predeclared.md L134-144 (part D)].
- **Each entry by its own request's codes** [NEW v13; N-16]: the codes aid writes K and P lines, which differ for a
  module ("Two requests, since the tool's two entry points differ for a module", [MERGED JS@18345e2b
  docs/evidence/sjl-15-001/tools/part-c/codes-aid/Program.cs header]), and `classify_c.py --codes` takes one file keyed
  by input and variant only. So `classify_c.py` runs twice per base: with `codes-P.tsv` (`classify-ref`,
  `classify-prev`: entries P and dump are read from it) and with `codes-K.tsv` (`classify-ref-k`, `classify-prev-k`:
  entry K is read from it). *Not taken:* one run with the P codes for both entries (the draft's `CODES_ENTRY=P`), which
  would read a module's K move by P's request.
- "its `--dump`" is read as the one run in manifest order, the `d1` the classifier takes [NEW v13: the merged word is
  singular and the classifier's usage names `d1`; section 8, N-4].
- **Rows**: per input/variant the parser-tree hash and the for-loop pass column; the classifier's class rows; per test
  name the trx outcomes, read as 2.5 reads them (a sorted list of every result's outcome; it passes when every result
  passed) [v13 fix 4].
- **check-step**: listed moves are part C's classes **by row** [MERGED ... predeclared.md L56-L133 (§3)] and part D's
  rule "every test passes at both commits, none deleted" [MERGED ... predeclared.md L134-144 (§4)], read per key as
  "every result of the key passed" (2.5's rows); K6
  (FreeNameScanTests) is conditional Q-155-8 [same L144]. Against the reference, each move `classify_c.py` classifies
  (its `differences.tsv.gz`) is also held to the rows the list names, from the `partc-row` lines `mk-admit-v13.py`
  writes from the hashed list: a P accepted-to-refused move must be a `part-c-p-moves.tsv` line with its first
  diagnostic's row among that line's candidate rows, or one of 12-04b item 2's four variants with row EE0162 ("A P move
  outside these 698 lines, or a first diagnostic outside the line's candidates, is a stop", L69-70); a K accepted-to-
  refused move must be C1 by EE0021, EE0054, EE0138 or EA0008, or T; a K crashed-to-refused move C1 by one of the nine
  "another error" rows (L97-100); class M (message only) is admitted at P and K; any move of a raw or json variant
  stops (L114-115); every other classified move stops. The dump's pass column stays 41c's (§3.4: "every input variant
  accepted at P at both commits"), read by `classify_c.py --rev-pass-absent`; a parser-tree hash move is unclassified
  and stops. Every unclassified row stops unless the 12-05/12-08 J rows admit it by row.
- **Disk flag (reading (v))**: step b's consumption peak was 1229 MiB against the 1232 constant
  [RECOVERED report L96, L103]; see section 4.6.

### 2.5 Step c: the compiler, parser and integration test projects, with step c's timing rule

- **Runs**: `dotnet test -c Release --no-build --logger "trx;LogFileName=<project>.trx"` of
  `Broiler.JS/Broiler.JavaScript.Compiler.Tests`, `Broiler.JS/Broiler.JavaScript.Parser.Tests`,
  `Broiler.JS/Broiler.JavaScript.Integration.Tests` [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L12
  "step c, the compiler, parser and integration test projects"]; no `/dev/shm` suite [RECOVERED report L97].
- **Rows**: (project, the trx `testName`) → the outcomes of every trx result with that name, as a sorted list
  (`['Passed']`; `['Passed', 'Passed']` when two results share the name), with the first non-passing result's message
  (normalised, at most 300 characters) kept beside it in `rows.tsv`'s third column and never compared [NEW v13, for
  item 6's "with a SyntaxError"]. **A key of several results** [v13 fix 4; RB-4's ref-c]: xunit writes a theory case's
  `testName` with its arguments cut at a fixed length and marked `···`, so two or more cases can share one name, and
  one key holds all their results (at 783e5759, 45 keys of 2 to 5 results, every one `Passed`). The merged rule compares
  step c "with A-2's reference ... and with the commit before it" (MERGED JS@18345e2b decision-rule-revised-2026-12-06.md
  L15-19, the steps of 2026-12-04b) and part D expects "every test passes at both commits, none deleted" (predeclared.md §4); so a key
  **passes** when its list is not empty and every outcome is `Passed`, and two takings compare the key's **outcome
  multiset**: a result that changes its outcome, appears or disappears moves the row (a STOP outside the list, as any
  move), while the order xunit wrote the results in is not an answer and is not compared (`rows.tsv` holds the sorted
  list; an earlier folder's list is read back sorted). *Not taken:* the document-order list (an order change alone would
  be a move); exactly `['Passed']` as the only pass (every multi-result key would be read as not passing: ref-c's 45
  REFSTOP lines); one key per result (the cut names give no stable way to tell the results apart). Plus `timing.txt`: the timing test's outcome,
  duration and, when it fails, the two times and the ratio parsed from its assertion message (`"{wide} top-level
  declarations took {wideMs} ms against {baselineMs} ms for {baseline} ({ratio}x ...)"`) [MERGED JS@18345e2b
  DeclarationDenseSourceTests.cs L86-L89]. "a pass prints no times or ratio" [RECOVERED report L149].
- **check-step**: as 2.1 (expected: every test as at the reference and the previous commit).
- **The timing rule** [TRANSCRIPT L47 (B-1c2r's launch text); RECORDS "Records after the loss" 90a, 88a;
  MERGED VM@731c0afc README L1350-1355 (35c)]:
  1. If the **only** STOP of step c is the timing test `['Passed'] -> ['Failed']` ("timing-only"), `run-step-v13.sh`
     reruns that one test once on the **same binaries**, inside the same locked run, into the sibling folder
     `c-35c` (its own trx, `timing.txt`, `check-step.txt`) [TRANSCRIPT L47 "takes its one 35c same-binary rerun";
     RECOVERED c2s-draft L210 "b1/c3b/c-35c/check-step.txt"]. [NEW v13: inside the same lock, so "same binaries" holds
     without keeping a build between launches; PR-31.] The rerun's rows are written overlaid on the first taking's
     (2.2); every stopped key must be answered by the rerun, and for 90a's continue the rerun's `timing.txt` must read
     `outcome=Passed`; otherwise `STEPC rerun-incomplete`, a run failure of the rerun (rc 6), never a pass [NEW v13].
  2. **90a scope** = the redo's commits 1, 1a, 1b, 1c, 2, 3a, 3b, as 90a's words name them (constant `STEPC_90A_COMMITS`;
     1b and 1c are not made under 92a, and a `commit-id.txt` naming one is refused, 1.2 item 7; the commit's id is read
     from its folder's hashed `commit-id.txt`, 1.2 item 7, and logged): **fail then pass** → `STEPC fail-then-pass
     first=<ratio> (<wideMs>/<baselineMs>) rerun=passed (<duration>)` in `check-step.txt`, both takings reported with
     times and ratio, the stage continues to d and the e steps, and the commit's label map takes `c -> c-35c`
     [RECORDS 90a]; **both fail** → `STEPC both-failed` and the launch stops: a stop to the owner at NEXT_Q [RECORDS 90a].
  3. **Outside 90a's scope** (3c and later): a fail-then-pass taking also stops after the rerun ("the 35c/73a stop")
     [RECORDS 90a "3c and later keep the 35c/73a stop"; RECORDS §6 81a].
     *(2026-12-15, v13 fix 11, answer 136a "Host timing, continue", ruling (lxxvii): for commit 3c only
     (`lib-v13.sh` `STEPC_OWNER_IDS`), that stop is answered by an owner record the session files in the commit folder,
     `stepc-owner.txt`, four TAB lines (`stepc_owner_expect` prints them): `commit <id> <commit40>`; `answer 136a <the
     dated text docs/stepc-owner-136a-2026-12-15.md> <its pinned sum>`; `first c outcome= duration= wideMs= baselineMs=
     ratio=` from `c/timing.txt`; `rerun c-35c outcome= duration= check-step.rc=` from `c-35c`. It is listed in the
     cont list before step d's first launch in the folder. Run-step itself is unchanged: it still writes the stop
     (`c/STEPC.txt` 'stop', rc 10), and it reads nothing of its own folder's step c, so d and the e steps launch after
     it. `commit-candidate-v13.sh` then takes `c -> c-35c` when `lib-v13.sh` `stepc_owner` accepts the folder: the id
     listed; the timing key the only stop key; c-35c passed at its hashes with this item's stop line for the id; the
     dated text at its pin; the record byte-equal to the expected one, at HASHCHECK OK and listed by d's first launch.
     Both takings failing, any other stop key, an id not listed (3d-3g keep 90a's end) and a record missing, unlisted,
     listed late or naming other figures are each refused. 90a's scope and `STEPC_90A_COMMITS` are unchanged.)*
     *(2026-12-16, v13 fix 13, answer 147a "Host timing, continue", ruling (lxxxviii): the same for commit 3e, by
     `lib-v13.sh`'s per-commit owner table (`stepc_owner_row`; 3c 136a, 3e 147a): the record's answer line names the
     id's row's answer (`answer 147a <docs/stepc-owner-147a-2026-12-16.md> <its pinned sum>` for 3e) and the record is
     checked against that row's text and pin; a record naming another answer (136a in 3e's folder) is refused by its own
     branch. 3d, 3f and 3g are not rows: their timing-only stop keeps 90a's end.)*
     *(2026-12-18, v13 fix 15 and its close, answer 170a "Add 4a-4d now", ruling (cvii): rows 4a, 4b, 4c and 4d of
     the same table (`stepc_owner_row`; 3c 136a, 3e 147a, 4a-4d 170a), the record's answer line
     `answer 170a <docs/stepc-owner-170a-2026-12-18.md> <601188f4...>`; prior list `-`, held empty by
     `stepc_owner_row` (no carry: a step taken under another list, `-` itself included, is refused at that step);
     fix 15. Both takings failing still stops. 4 (not made, 165a) and 5 to 11 are not rows: their timing-only stop
     keeps 90a's end.)*
  4. **Any other step-c STOP** (a test other than the timing test, or the timing test together with others): no
     90a reading applies; the failing tests are rerun once on the same binaries into `c-35c` (35c), recorded, and the
     launch stops; the case comes to the owner whether or not it repeats (Q-155-7 when it repeats as a move outside the
     list) [MERGED VM@731c0afc README L1350-1355; RECORDS 88a "the merged 35c ('rerun once, then ask') applies"].
     [NEW v13: v12's handling of a non-timing step-c failure is lost; this is 35c's own wording.]
  5. A third taking (commit 2's `c-3` after 72a's measurement, [RECOVERED c2s-draft L211]) is never taken by v13 on
     its own; only an owner answer can order one [RECORDS §2 72a lost; 88a].
  6. **Answer 93a's step-c admission** [RECORDS "Records after the loss", 93a (Q-155-50, "Admit at 1, revise at 1a"):
     "a dated one-row list, hashed before the reference run, admits exactly that SyntaxError failure of
     PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype at commit 1's step c; 1a revises the
     test as 48d says; that test failing at 1a or later stops; v13 gains a reviewed step-c admission reading before
     RB-4"; `design-1-1c.md` 9.1 for the list's outline]. The reading:
     - **The list** (`STEPC_ADMIT_LIST`, written by the session with 93a's dated text): `#` comment lines, the header
       `commit TAB step TAB key TAB reference answer TAB answer TAB message TAB source`, and **exactly one** data row
       `1 TAB c TAB <STEPC_ADMIT_KEY> TAB exact:['Passed'] TAB exact:['Failed'] TAB <STEPC_ADMIT_MSG> TAB <the dated text
       and 93a>`, where `STEPC_ADMIT_MSG` is `glob:*'super' keyword unexpected here*` and `STEPC_ADMIT_KEY` is
       `c|Broiler.JavaScript.Compiler.Tests|Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype`
       (the test's key as step c's rows name it; namespace checked 2026-12-11 at 783e5759 by `git show`) and
       `STEPC_ADMIT_COMMIT` = `1` (constants of `config-v13.sh`). Design 9.1's five columns gain the commit
       column, since the admission is commit 1's alone, and the message column, since it is a SyntaxError's alone.
       **The message pattern** [RB-1b fixer; the session's reading of 93a's "that SyntaxError failure", read from code
       at `783e5759` by `git show`, not run]: the failure message step c reads is the trx's `ErrorInfo/Message`. The
       test calls `context.Eval(source)`; `JSContext.Eval` compiles through `CoreScript.Compile`, whose `catch
       (FastParseException)` throws `JSEngine.NewSyntaxError(ex.Message, ...)` (`CoreScript.cs` L109-111,
       `CoreScriptCoreExtensions.cs` L21-22), a `JSException` whose `Message` is the error object's `message` property
       alone (`JSException.cs` L54-69), so the CLR type's name and that text are what the test runner prints
       (`Broiler.JavaScript.Runtime.JSException : <text>` [inference: xunit's form]) and **the word "SyntaxError"
       is in neither**; the bridge renders EE0075's refusal (`super.property.outside-method`, the row the revision of
       2026-12-04b reads for this test) as `'super' keyword unexpected here` (`BridgeMessages.cs` L94-96), a text no
       other code of the engine renders. The pattern is that text, so it matches the SyntaxError 93a names and no
       other failure of the test; RB-1b's `glob:*SyntaxError*` would have matched no trx message, and the admission
       would never have applied. `stepc-admit-check` and `check` take `--stepc-admit-msg <STEPC_ADMIT_MSG>` and
       require the list's message field to be exactly it.
       `check-step-v13.py stepc-admit-check` checks every field exactly (`STEPC-ADMIT OK`, rc 0; `STEPC-ADMIT-REFUSED`,
       rc 2). It is not in `admit-v13.tsv`: `mk-admit-v13.py` translates merged files only, and this list is a dated
       text of the redo, filed at R1 [NEW v13].
     - **Hashed before the reference run**: at commit `1`'s step c, `run-step-v13.sh` requires the list (absent: 91), at
       HASHCHECK OK (91), proved in a cont list recorded at or before RB-4's first `lock ref-* HELD` (`listed_by`, as
       2.6's probes; 91), and of the form above (91); `env.txt` records a `STEPC_ADMIT` line. At any other commit's step
       c the list is checked the same way whenever it exists, and passed for the STOP line's reason.
     - **At commit 1**: that one test moving `['Passed'] -> ['Failed']` against the reference, its failure message
       matching the row's pattern, is a NOTE `(<list>:<line>: <source>; answer 93a: commit 1's step c only;
       message=...)`; any other answer of it, a message that does not match, or any other test is a STOP as before.
       The NOTE is not a STOP, so step c's timing rule (items 1-4) reads the other stops alone (90a unchanged).
     - **At 1a or later**: the same failure is a STOP whose line names the list ("answer 93a's step-c admission ... is
       commit 1's alone; at commit <id> this test's failure stops"), and goes to item 4 (35c rerun, then the owner).
       1a's revision makes the test pass again: against commit 1 that is a previous-commit move, allowed only by 1a's
       allow file (2.1, 98a; `design-1-1c.md` 8.2 predicts it).

### 2.6 Step d: engine vectors, the bundle's probes, new B-1 probes and snippets (89a's population)

- **Population under 89a**: "step d keeps the engine vectors, the bundle's probes and new B-1 probes/snippets written
  and hashed before any run"; window 1's probe sets are not taken [RECORDS "Records after the loss" 89a; MERGED
  JS@18345e2b decision-rule-revised-2026-12-04b.md L12-13 for the step as first defined]. v13 has no `probes-w1` part
  (B-1c2r's `probes-w1/answers.tsv`, 422 lines, is not reproduced) [RECOVERED report L124].
- **Runs** (one locked run, under `TZ=UTC`, `LANG`/`LANGUAGE`/`LC_*`/`BROILER_*` unset but for the report variable):
  1. **Engine vectors**: `BROILER_VECTORS_REPORT=<abs>/d/engine-vectors.tsv dotnet test
     Broiler.JS/Broiler.JavaScript.Vectors.Tests -c Release --no-build --filter Category=EngineCorpus` (one worker),
     the corpus at revision 45 [MERGED JS@18345e2b conformance/vectors/README.md L45-L52]. Rows: vector id → verdict,
     rendered value. Listed moves: part E's 34 vectors and 12-06's three syntax vectors [MERGED ... predeclared.md
     L146-155; decision-rule-revised-2026-12-06.md L112-119].
     *(2026-12-13, v13 fix 7, answer 111a: a listed move's new answer is read in the form the report writes for it,
     `match (divergence no longer holds)|<rendered>` [JS@783e5759 Broiler.ECMAScript/Broiler.ECMAScript.Conformance/VectorRun.cs,
     `Report`: a match of a vector carrying a divergence field for the engine]; `mk-admit-v13.py` writes
     `glob:match (divergence no longer holds)|*` for these 37 rows, where it wrote `glob:match|*`, which no such row matches.)*
  2. **The bundle's probes**: `bash docs/evidence/sjl-15-001/probes/run_probes.sh js <BroilerJS.dll> d/probes-bundle`
     (writes `program.js`, `transcript.txt`, `answers.tsv`) [MERGED JS@18345e2b docs/evidence/sjl-15-001/probes/run_probes.sh
     L1-L19]. Rows: probe id → answer. Listed moves: `predeclared.md` §6 (89 to the specification's answer; 39 with
     message-only moves, class M's form) [MERGED ... predeclared.md L157-171].
  3. **New B-1 probes** (`B1_PROBES`): run through the same `run_probes.sh` with `PROGRAM=` the new program, into
     `d/probes-b1` [MERGED run_probes.sh L7 "PROGRAM names the probe program"]; their expected answers (the design's,
     with the edition's from node) are in their manifest, so check-step also reads them as `MATCH`/`DIFF` lines for
     information [RECOVERED report L119 "b1 probes: 12 MATCH"]. They are **not** in the hashed list. The owner
     answered **99a** (Q-155-56, "Against the manifest"): "each B-1 probe is read against its hashed expected answer as
     MATCH or DIFF; a DIFF stops the step; a move that matches the manifest is recorded, not judged by the list
     (carry-forward 25)" [RECORDS "Records after the loss", 99a]. v13 sets `B1PROBE_RULE=manifest`: the `d|b1probe`
     rows are left out of both comparisons; each `probes-b1.txt` line is read: DIFF a STOP, MATCH an INFO line; a
     `d|b1probe` row with no MATCH/DIFF reading is a STOP [NEW v13: a probe the manifest does not answer is not
     "read against its hashed expected answer"]; and each move against the reference or the previous commit is an
     INFO line naming its manifest reading ("recorded, not judged by the list"). `strict` stays for the self-test.
     **At the reference run (RB-4)** [RB-1b fixer; the session's reading of 99a, which the owner may overturn]: the
     reference is the basis every commit is compared on, not a step judged against the list, so a B-1 probe DIFF there
     is **recorded, not a STOP**: `check-step --reference` at step d reads `probes-b1.txt` and writes an INFO line per
     MATCH, a `REFDIFF` line per DIFF and per probe row with no reading, one `REFERENCE-B1PROBES d match=<m> diff=<n>
     noread=<k>` line, and a `FLAG` line when any DIFF or unread row is found; the session brings each flagged probe to
     the owner before RB-5 (the conditional question drafted in `rb2a/SESSION-RESPONSE-rb2a-draft.md` for a probe no
     redo design moves). At a commit's step d every DIFF stops (99a). The designs' probes of V046's kind, built to
     DIFF at the reference and MATCH from commit 1 (`rb2a/design-1-1c.md` 8.1 step d), rest on this reading.
     **Answer 105a, for two probes only** [RECORDS "Records after the loss", 105a; v13 fix 5]: "a dated text written
     before commit 1 reads ff2-arrow-destructured against the reference's answer at every commit, and
     blockargs-arrow-non-simple-after against the reference's answer until 3a and against its manifest from 3a; any other
     move stops; ff2-arrow-destructured is recorded as a base-engine residual (a failed design prediction of the commit 1
     and 2 designs) for later work. Departs from 99a for these two probes only." The dated text is
     `b1/notes/dated/dated-2026-12-12-b1probes-reference-r2.md` (v13 fix 6: a corrected copy, item 4's fence mended, of
     `dated-2026-12-12-b1probes-reference.md`, which is kept); its companion list is `B1REF_LIST`
     (`b1/notes/dated/b1probe-ref-2026-12-12.tsv`): comment lines, the header `probe TAB from-commit TAB to-commit TAB
     read-against`, and one row per probe and range, `read-against` `reference` or `manifest`, the commit ids read in the
     order `B1REF_COMMIT_ORDER` (`1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`; `to-commit` `*` is its last id) [S: 87a's order with
     92a's 1b and 1c and B-1c2b's 3c-3g]; a `reference` row only for a probe `B1REF_PROBES` names (105a's two), no two rows
     of one probe overlapping, at least one `reference` row (`check-step-v13.py b1ref-check`; any other form refused, 2).
     Its three rows: `ff2-arrow-destructured 1 * reference`, `blockargs-arrow-non-simple-after 1 2 reference`,
     `blockargs-arrow-non-simple-after 3a * manifest`. **At a commit's step d** `run-step-v13.sh` requires the commit's id
     (its `commit-id.txt`) in `B1REF_COMMIT_ORDER` (2 otherwise: the list cannot place it) and the list at HASHCHECK OK, of
     its form, and in a cont list recorded (`cont-recorded.txt`) by the first launch of any commit other than the
     reference's (`launch-events.log`'s first `start` line whose `commit=` is not `REF_BASE`; this run's time if none)
     [NEW v13: 105a's "written before commit 1", proved from the recorded list] (91 otherwise), and passes
     `--b1ref-list`, `--b1ref-order`, `--b1ref-probes` and `--commit-id` to check-step. *(2026-12-17, v13 fix 14, answer
     161a "Library-held order": the order read is `lib-v13.sh`'s, config's 12 ids then `4 5 6 7 8 9 10 11`, set over
     config's constant (unchanged) when it is exactly those 12 ids; `to-commit` `*` is now commit 11, so 105a's
     `ff2-arrow-destructured 1 * reference` and `blockargs-arrow-non-simple-after 3a * manifest` and 140a's
     `ff2-arrow-destructured 3e * manifest` and `blockargs-arrow-non-simple-after 3a * manifest` reach 11; from 3e on
     140a's list is the one read, so at 4 to 11 both probes are read against their manifests; 1 to 3g read as before.
     Answer 162a: `b1ref_ext_first` refuses, by a named reason, a base that does not resolve in `$REPO` (the log
     present) or a start line before the first launch after the base whose commit does not resolve, where it
     skipped them; `b1ref_ext_check` refuses with it (run-step 91).)* *(2026-12-18, v13 fix 15, answer 165a: the order
     read is config's 12 ids then `4a 4b 4c 4d 5 6 7 8 9 10 11`; 4 is outside it (run-step's step d rc 2); `to-commit`
     `*` is still 11; 4a to 4d read 140a's list as 4 did.)* There, for a listed probe at a
     commit inside one of its `reference` rows, the `probes-b1.txt` reading is not judged against the manifest: the
     probe's answer is compared with the reference's answer in the reference folder this step is compared on (its
     `rows.tsv`, checked at its `hashes.txt`: `d|b1probe|<id>`), equal an `INFO ... read against the reference (105a)`
     line naming the row, a move a STOP naming the row (whatever the manifest reads: 105a's "any other move stops"; stops
     row side `reference-105a`), the reference folder holding no answer for it a STOP, and the probe with no row and no
     reading a STOP. Outside every `reference` row the manifest rule (99a) applies as above, its lines naming a `manifest`
     row when one covers the commit. A probe the list does not name is read as 99a reads it. **The reference run itself**
     is read as before (`REFDIFF`, `REFERENCE-B1PROBES`, `FLAG`): run-step passes no list there, and check-step given one in
     reference mode notes it in the head as not read. `prestart-v13.sh` refuses (91) every commit's launch (commit not
     `REF_BASE`: the reference's steps, their retakes and the smokes take `REF_BASE`) while the list is missing, not at
     HASHCHECK OK or not of its form (4.4) (N-33). **The development checks** read the list the same way (5.1; v13 fix
     6), and **`check-ref-v13.py facts`** checks that the retaken reference answers the two probes as the dated text
     records (3; `B1REF_RECORDED`) (N-34). **From commit 3e** [v13 fix 12, answer 140a: "the new reference list and the change to
     the 'written before commit 1' proof"]: the step d of a commit whose id is 3e or a later id of `B1REF_COMMIT_ORDER`
     reads answer 140a's list `docs/b1probe-ref-2026-12-16-140a.tsv` in place of `B1REF_LIST`: 105a's rows but
     `ff2-arrow-destructured`'s, split into `ff2-arrow-destructured 1 3d reference` and `ff2-arrow-destructured 3e *
     manifest`, so from 3e that probe is read against its manifest (99a) and its move from the reference is an INFO line.
     `lib-v13.sh` holds its path, its pinned SHA-256, `B1REF_EXT_FROM=3e` and `B1REF_EXT_BASE` (commit 3d, o3d); config's
     list is unchanged and stays the list of every commit before 3e. The proof is per list: run-step checks config's list
     at every commit's step d exactly as above, and for an id from 3e also answer 140a's list (`b1ref_ext_check`): present,
     at its pin (an edited copy refused), at HASHCHECK OK, of the form above, and in a recorded cont list by the first
     launch of a commit after commit 3d (`launch-events.log`'s first `start` line whose `commit=` descends from o3d and is
     not it; this run's own time if none) (91 otherwise); it then passes answer 140a's list to check-step, whose reading is
     unchanged. The development checks of a commit from 3e read the list `lib-v13.sh b1ref-list-for <id>` names.
  4. **Dynamic functions** [NEW v13]: the 12-04b dated file's item 4 makes "dynamic functions unmoved" the check
     (`SharedSyntaxBridge.CheckDynamicFunction`) [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L217-224 and its "What it does not admit", L249 on], and
     B-1 measured it by window 1's `k04-dynfn` probes, which 89a drops. The owner answered **95a** (Q-155-52, "New
     probes, merged words only"): the session writes K14-shaped and dynamic-function probes "from the merged words
     alone (no window-1 name or text), with node v22's answers, hashed with the other B-1 probes before RB-4; each
     expected not to move; v13 keeps its at-least-one dynamic-function probe rule" [RECORDS "Records after the loss",
     95a]. So the B-1 probe manifest must carry at least one dynamic-function probe (ids beginning `dynfn-`), and
     without one step d refuses (91) and the case goes to the owner as conditional NEXT_Q (dynamic functions). Each
     such probe's expected answer is its unmoved answer, so under 99a a move of one is a DIFF and stops.
- **Prestart condition (89a's "before any run")**: `run-step-v13.sh d` refuses (rc 91) unless the `B1_PROBES` manifest
  checks, lists `probes-b1.js` and `expected.tsv`, and was in a cont list recorded (`cont-recorded.txt`, 6.3) at or
  before the first `lock ref-* HELD` line of RB-4 in `gate.log` [NEW v13: makes 89a's "written and hashed before any
  run" mechanically checkable; proved from the recorded list, not from a batch header's text]. Since that HELD line
  never changes once written, a set listed too late could never be mended; so `prestart-v13.sh` also refuses (91)
  every reference launch (label `ref-*`) **before the lock** unless `B1_PROBES` and `B1_SNIPPETS` (and
  `B1_DEV_SNIPPETS` when set) are folders whose `MANIFEST.sha256` is at HASHCHECK OK and checks (B1_PROBES listing
  `probes-b1.js` and `expected.tsv` with at least one `dynfn-` probe, each snippet folder naming every `.js` it holds),
  and 93a's step-c list is at HASHCHECK OK and of its form; launch then records the cont list before the lock, so each
  is in a list recorded by RB-4's first HELD (4.4) [RB-1b fixer].
- **Snippets at step d**: the owner answered **94a** (Q-155-51, "At step d as well"): "snippets hashed before RB-4
  run in the development checks and at each step d, the reference's included; each output compared like any row; a
  snippet a commit is designed to move stops that step and comes to the owner as Q-155-7 (the list names no snippet)"
  [RECORDS "Records after the loss", 94a]. `SNIPPETS_RULE=dev-and-d` (v13's earlier strict default, now the answer):
  step d requires `B1_SNIPPETS` (rc 91
  otherwise), whose manifest passes the same "hashed before any run" check as the B-1 probes (in a cont list recorded
  by RB-4's first HELD) and names every `.js` file it holds (an unnamed one is refused, 91); each named snippet runs
  under `timeout SNIPPET_SECONDS` into `d/snippets/<name>.out.txt` and is a row `d|snippet|<name>` (the SHA-256 of its
  normalised text), compared like any row (a move outside the list is a STOP). `dev-only`: step d runs no snippets
  and `check-step --snippets-rule dev-only` leaves every `d|snippet` row out of both comparisons (94a's option not
  taken; kept for the self-test). The development checks (5.1) run `B1_DEV_SNIPPETS` under either value.
  *(2026-12-14, v13 fix 8: Q-155-7 at commit 3a's step d was answered 125a; the list now names 3a's 29 designed snippet
  moves, each at its exact observed output (2.1); every other snippet move, and any other output at those 29 keys, still
  stops.)*
  *(2026-12-15, v13 fix 9: Q-155-86 at commit 3b's step d was answered 129a; the list also names 3b's 4 snippet moves
  (3b-02, 3b-08, 3b-14 toward; 3b-17 away, its stack text with line numbers in the normalised sum), each at its exact
  observed output (2.1); every other snippet move, and any other output at those 4 keys, still stops.)*
  *(2026-12-16, v13 fix 12 and its close: answers 140a and 141a, before commit 3e's candidate; the list also names 3e's
  6 designed snippet moves (s12-function-kinds, 3a-38, 3a-10, 3a-21, 3a-41, s12-offset-key, all toward), each at node's
  exact output (2.1); 3b-17's return to the reference's answer needs no row; every other snippet move, and any other
  output at those 6 keys, still stops.)*

### 2.7 Steps e-eval-neg, e-annexb-neg, e-class-neg: three test262 subsets with negative tests, both variants

- **Runs**: `python3 scripts/compliance/run_test262.py --all-script-host-verifiable --subset '<subset>'
  --include-negative --suite-ref ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e --suite-root $SUITE --broiler-dll
  <BroilerJS.dll> --minifier terser --terser-module <pinned terser> --output e-*/test262.json --no-summary-stdout`
  [MERGED JS@18345e2b decision-rule-revised-2026-12-04.md L11-13 "three subsets of test262 (eval code, class elements,
  annexB) with `scripts/compliance/run_test262.py`, in both variants, without and with negative tests"; -2026-12-04b.md
  L13 "step e, three subsets of test262 with negative tests, in both variants"; RECOVERED report L232 "includeNegative=True
  and requestedPaths=[]"; MERGED JS@18345e2b scripts/compliance/run_test262.py L3260-L3400 (options)].
- **Subsets** [NEW v13: the v12 strings are lost; these are the merged words' trees, checked by population counts]:
  `e-eval-neg` = `test/language/eval-code/`; `e-annexb-neg` = `test/annexB/`; `e-class-neg` =
  `test/language/statements/class/elements/;test/language/expressions/class/elements/`. **Population check**: at RB-4 the
  reference must give 347 files / 694 rows (660 passed, 34 skipped), 1051 / 2102 (1999/99/4) and 2962 / 5924
  (5144/747/33), with 6, 18 and 706 negative results [TRANSCRIPT L1698 (B-1c2s verifier); RECOVERED report L390-392,
  L563]. If any count differs, RB-4 stops before any commit's step e and NEXT_Q (e-step populations) (conditional) is put.
- **Rows**: (path, variant) → status (`passed`, `failed`, `skipped`, `timedOut`); the failure message is kept beside
  the status and never compared: a message that moved with the status unchanged is an INFO line [NEW v13: the reviewed
  draft made it a STOP by default, with a session switch; the lost B-1 counted status moves only, "32 STOP lines" at
  e-annexb = 16 against the reference + 16 against 3a, RECOVERED report L155-157].
- **check-step**: no test262 path is listed for SJL-15.5 at B-1 ("Paths: none can be named now", [MERGED ...
  predeclared.md L46-55]), so **any** status change against the reference or the previous commit is a STOP, whatever
  its direction (Q-155-7) [RECOVERED c2s-draft L137-140 decision 9]. A runner failure (exit ≠ 0 with no complete
  summary, or `ok` false for a reason other than test verdicts) is a run failure: 35c rerun once on the same binaries
  into `<label>-35c`, then a stop to the owner [MERGED VM@731c0afc README L1350-1355; RECOVERED report L204]. A result
  `run_test262.py` marks `"infrastructure": true` (its `_infrastructure_failure_result`, status `failed`, reason
  "infrastructure error (...)", [MERGED JS@18345e2b scripts/compliance/run_test262.py L2481-2497]) is such a run
  failure, not a test verdict [NEW v13]. This is the v13 note "the e-step 35c warnings reference" as v13 reads it
  (section 8, N-8).
- **Every e step is taken** (e-class-neg included, reading (viii) and 83a); the stage's brief decides whether a STOP at
  one e step ends the launch before the next [RECORDS §9 (viii); RECOVERED report L205].

---

## 3. The reference runs (RB-4) at 783e5759

- **What**: one locked run per step label `a`, `b`, `c`, `d`, `e-eval-neg`, `e-annexb-neg`, `e-class-neg`, each from a
  clean `git archive` of `783e57592d09ac4410a169de6300fb8b7c9e7400`, into `$REF/<step>` (launch labels `ref-<step>`)
  [MERGED JS@18345e2b decision-rule-revised-2026-12-04b.md L3-14; REPLAN §7 RB-4, §10 point 5]. `A3_PREV` is unset;
  check-step runs in "reference mode": no comparison, only the row extraction and the population counts (2.7), written
  as `check-step.txt` with `REFERENCE <step> rows=<n> ...` and rc 0. At step d it also reads the B-1 probes against
  their manifest and records each DIFF (`REFDIFF`, `REFERENCE-B1PROBES`, `FLAG`; 2.6 item 3, the session's reading of
  99a at the reference), which the session brings to the owner before RB-5. Each reference step also keeps its
  `build-warnings.txt`, the basis of reading (o)'s warning stop (1.2 item 4).
- **A test that does not pass at the reference** (step b's part D classes or any step-c test, the timing test
  included; a key passes when every one of its results passed, 2.5 "Rows" [v13 fix 4]) is not taken silently as the
  reference answer [NEW v13; 88a: "where it would govern, the merged 35c
  ('rerun once, then ask') applies and the case comes to the owner"; 90a covers the redo's commits only]: check-step
  writes `REFSTOP` lines and rc 10; `run-step-v13.sh` reruns those tests once on the same binaries into `$REF/<step>-35c`
  (rows overlaid as in 2.2), writes `REFERENCE-35C`, and RB-4 stops to the owner (conditional NEXT_Q, reference step b
  or c, `OWNER-QUESTIONS-v13.md`).
- **Labels**: the lost reference had `ref/{a, b, c, d1, d2-r2, e-*}` [RECOVERED report L37]. Under 89a the redo's step
  d has one part set, so its label is `d` [NEW v13: `d1`/`d2` split the lost step d, `d2` presumably window 1's sets
  ([inference]); 12-06 read vectors from `ref/d1` (MERGED JS@18345e2b decision-rule-revised-2026-12-06.md L117-118)].
- **Reference checks against merged facts** [NEW v13]: `check-ref-v13.py` confirms answers the merged dated files state
  "at `783e5759`": the four EE0162 variants accepted at P (12-04b item 2); `J000072`/`J001979` refused at K with the
  stated type and message (12-05 item 1, 12-08); the three syntax vectors `error: SyntaxError` (12-06 item 1); the
  step-e counts of 2.7. Any mismatch stops RB-4 (conditional NEXT_Q (reference)): it would mean the redo's reference is
  not A-2's. **For information only** [NEW v13]: the 89 listed probes against `probes/answers.tsv`'s `broiler_js`
  column (blob 8df1d114), INFO MATCH/DIFF, never a mismatch: that column records the answers at `6fda6ca4`, not at
  `783e5759` ("89 probes whose Broiler.JS answer at `6fda6ca4` differs", [MERGED ... predeclared.md L159]). Every
  `rows.tsv` it reads must be at its folder's `hashes.txt`. **Answer 105a's two probes** [v13 fix 6; the dated text: a
  retaken reference answering either otherwise "is brought to the session before commit 1, and this text is not read as
  admitting the new answer by itself"]: `facts --b1ref-recorded "$B1REF_RECORDED" --b1ref-probes "$B1REF_PROBES"`
  (both required) compares the retaken `$REF/d`'s `d|b1probe|<id>` answer of each probe with the recorded-answers file
  `b1/notes/dated/b1probe-ref-recorded-2026-12-12.tsv` (`#` comments, the header `probe TAB recorded-answer`, each
  probe of `B1REF_PROBES` once and no other, answers as `rows.tsv` writes them: `undefined`; `THROWS TypeError: undefined
  is not a function`, the corrected dated text's table, read from the first taking): equal an `OK ... REF105A` line; a
  difference or no answer a `REF105A-DIFF` line and rc 10, so RB-4 stops to the session, which brings it to the owner
  before commit 1; a file not of that form `REF105A-REFUSED`, rc 2. The file is listed in the cont list before RB-4's
  retake (the session's batch). `facts` and `retake` refuse (`REF-PATH-REFUSED`, rc 2, nothing written) any `--ref` but
  the real `$S/ref` and any `--verify` but the real `$S/ref-verify` (no symbolic link), unless the folder lies under
  `$V13/selftest`: the first taking's kept trees cannot be passed by mistake [v13 fix 6].
- **Hashing**: each `$REF/<label>/hashes.txt` (1.4); then `$REF/MANIFEST.sha256` over every `hashes.txt` and
  `check-step.txt`; both into the cont list in one batch after the last reference step (between runs), and into the
  backup's hash lists (86a) [REPLAN §5 "the stage outputs' hash lists"; RECOVERED report L36-40 (`sha256sum -c` of
  `ref/...` at re-entry)]. Every later launch re-checks `$REF/*/hashes.txt` at its re-entry (Part 0).
- **Retake** [S]: as A-2's reference had ("A verifier took each step again ... and found the same answers", [MERGED JS@18345e2b
  decision-rule-revised-2026-12-04.md L13-14]), the RB-4 verifier retakes each reference step into `$REF-verify/<step>`
  (launch labels `refv-<step>`) through the same launcher and compares rows (timing figures excepted); *not taken:*
  read-only verification (no determinism evidence for a reference every commit is compared against). PR-155-18 ("An
  independent verifier retakes each locked run", [MERGED JS@18345e2b SharedLibraries.md L5061]) reaches the bundle's
  locked runs, not B-1's scratch steps ("n/a for scratch steps", loss-inventory, PR-155-18's row); this retake is the
  session's [S] beyond it, and v13 retakes no commit's scratch step.
- **The base measurement**: RB-4 also gives the measured consumption peaks that set `CONSUMPTION_MIB` (4.6).

---

## 4. Launcher, gate, lock, prestart, watchdog, disk, cleanup

### 4.1 `launch-v13.sh`

- `launch-v13.sh --pin-check`: checks `sha256sum $V13/scripts-sha256-v13.txt` = `B1_LIST_SHA256`, then `sha256sum -c` of
  the list (every entry OK), the test262 tar blob's sum, the terser lock's digest, and that `$REF/*/hashes.txt` check
  (after RB-4); rc 0 or 91; launches nothing [RECOVERED report L47 "`launch-v12.sh --pin-check` returned rc 0"; NEW v13
  for the list of checks].
- `launch-v13.sh <label> <step> <commit40> <out>`: refuses a short commit id, an `<out>` that exists and is not an
  empty folder, an existing `<out>-35c` (and at step c `<commit folder>/c-35c`), and a V13CHECK FAIL of prestart, run,
  wrap or run-step (91) [NEW v13]; runs the prestart (4.4); then starts
  `run-v13.sh <label> $LOGS ... -- bash wrap-v13.sh <label> bash run-step-v13.sh <step>` detached (`setsid`, its own
  process group, pid recorded) and returns; writes `launch-events.log` lines: `<UTC> start <label> launcher=<pid>
  run=<pid> B1_LIST_SHA256=<sum> pin=<the PIN-CHECK rc prestart saw> A3_PREV=... A3_PREV_LABEL=... A3_A_LABEL=... A3_ALLOW=<abs> <sha256>
  B1_LABEL=...`, `<UTC> gate passed <label> (gate.log: <PASS line>)`, `<UTC> exit <label> rc=<n>` [RECOVERED report
  L94-100 (launcher / run.sh pids), L273 ("launcher's 'gate passed' lines in launch-events.log"), L291 ("the pin logged in
  launch-events.log"); NEW v13 for the line forms].
- The session waits for the exit line (never inside the lock by hand) [TRANSCRIPT L171 "nothing by hand inside a lock"].

### 4.2 `run-v13.sh`: lock and gate

- **Lock**: `flock` on `$LOGS/gate.lock`, held from before the gate until the command exits [VM-REF
  docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/scripts/go-w26.sh L2-3 ("its lock ... held from before the gate until it
  exits")]. Lines in `$LOGS/gate.log` [VM-REF docs/evidence/sjl-15-001/first-takings/after/gate/gate.log;
  .../stages/w1-8-controls/gate/c-e/gate.log]:
  `<UTC> lock <label> WAIT` (asked), `<UTC> lock <label> HELD` (taken).
- **Gate** (after HELD): every 10 s read `/proc/loadavg` and the heavy-process list (`dotnet`, `MSBuild`, `VBCSCompiler`,
  `node`, `run_test262`, any other launcher or `run-v13.sh`, excluding this run's own process tree); `PASS` when
  `load1 ≤ 1.00` and no process matches; else `WAIT` logged at the first check and then at most once a minute:
  `<UTC> gate <label> WAIT load1=<x> procs=<list|none>`, `<UTC> gate <label> PASS load1=<x> procs=none checks=<n>`
  [VM-REF the gate.log files above: WAIT at load1 1.08-3.68, PASS at 0.86-1.00, checks counting 10-s polls (c-e: 82 s,
  checks=8)]; **gate waits are counted from `gate.log` only** (HELD to PASS) [RECORDS §9 (ix); RECOVERED report
  L419-427]. The gate has no ceiling; after `GATE_STALL_S` (1800 s) it writes one `<UTC> gate <label> STALL ...` line
  for the session (the run is not stopped), and a scanner that fails writes `gate <label> SCAN-ERROR` and counts as a
  WAIT [NEW v13]. The wrap copies the label's lock and gate lines into the step folder's `logs/gate-lines.txt`, so the
  wait is hashed with the step.
- After the command: `<UTC> stop-servers: done, remaining: <list>` (`dotnet build-server shutdown`, then the matching
  processes still alive listed, never killed by name) [VM-REF same gate.log files; TRANSCRIPT L165 "no pkill/killall"].
  The shutdown runs in the dotnet environment of 1.2 item 4 with the run's label (`dotnet_env $BUILD/.tmp-<label>`,
  the folder run-step's dotnet used), never in the session's environment [NEW v13, v13 fixer: RB-3's smoke-1 ran it
  with telemetry on and `TMPDIR=/tmp`, which queued telemetry files under `/root/.dotnet`, wrote
  `/root/.cache/deviceid` and made `/tmp/NuGetScratchroot`].
- `commands.log` and `runs.tsv` (`<label>\trc=<n>\twall=<s>\tmaxrss=<MB>\tstarted=..\tended=..`) [VM-REF
  first-takings/after/gate/commands.log, runs.tsv].
- **One gated run at a time** follows from the one lock; the machine rule (nothing else on the machine) from the gate
  and the session's practice [TRANSCRIPT L70]. **The machine's one lock (answer 91a)**: "every gated run on the
  machine, of any repository, goes through v13's lock and gate while SJL-15.5 runs, nothing else gated beside it;
  PR-155-20's window-2 clauses are recorded as spent with window 2" [RECORDS "Records after the loss", 91a (Q-155-48);
  MERGED JS@18345e2b SharedLibraries.md L5063, L5077 for PR-155-20]. So `$LOGS/gate.lock` with this gate is the
  machine's only gated lock: a gated run of another repository while SJL-15.5 runs is launched through
  `launch-v13.sh`/`run-v13.sh` too (its own label, its own out folder under the confinement roots), never beside them;
  PR-155-20's "window 2's idle gaps", "window 2's orchestrator" and its push-pending flag are spent and read nowhere.
  The between-runs scripts (`cleanup-v13.sh`, `commit-candidate-v13.sh`, `merge-v13.sh`) take the same lock with
  `flock -n`.

### 4.3 `gated.txt` and `running-stages.txt`

- `$LOGS/gated.txt`: `run-v13.sh` writes `<label> <pid> <UTC>` after HELD and `none <UTC>` after its exit; between
  steps it reads `none <time>` [RECOVERED report L212 "gated.txt reads 'none 2026-12-10T17:32:45Z'"; NEW v13 for who
  writes it].
- `$RS` is the session's alone: "the session rewrites it at each launch and completion; stages read it, never write
  it"; columns `stage | repo | uses the gate? | holds a locked judged run, control or verifier of a bundle? | tree(s)
  and size`; `none <UTC>` when nothing runs [TRANSCRIPT L838-L840, L134].

### 4.4 Prestart (`prestart-v13.sh`, before every launch)

Writes one block to `$S/b1/notes/<stage>-prestart.log`: `$RS` has exactly one non-comment row and it names this launch
[RECOVERED report L291 "the one running-stages row"]; `gated.txt` is `none`; **`live()`** finds no launcher, `run-v13.sh`,
`dotnet` or `run_test262.py` process outside the caller's own process tree (the ancestors and descendants of `$$`,
computed from `/proc/<pid>/stat`, are excluded, and processes are matched on their exact script path in argv, not a
substring; launch, run, wrap and run-step are all matched) [RECORDS §9 (ix); RECOVERED report L280-281 (the v12
`pgrep -f` self-match), L440]; the v13 list (`launch-v13.sh --pin-check`) and the cont list (`sha256sum -c`, each path
listed once, append-only prefix check, 6.3) OK; `A3_ALLOW` in full with its sha256, a HASHCHECK OK and
`check-step-v13.py allow-check` OK (98a's form, 2.2; 91; run-step checks the form again inside the lock); the gate's
own scan, noted; for a reference launch (label `ref-*`), RB-4's inputs hashed before the reference run: `B1_PROBES`,
`B1_SNIPPETS` (and `B1_DEV_SNIPPETS` when set) at HASHCHECK OK and checking, and 93a's step-c list at HASHCHECK OK and
of its form (91; 2.6 [RB-1b fixer]); for a commit's launch (commit not `REF_BASE`), answer 105a's list `B1REF_LIST` at
HASHCHECK OK and of its form (`b1ref-check`; 91; 2.6 item 3 [v13 fix 5]); with the step, `$BUILD/<label>` and `$SUITE` absent and (a, b, e) `/dev/shm` free
at least the suite floor (90) [NEW v13]; free disk and `/dev/shm`; the disk projection (4.6). Any failure: no launch.

### 4.5 `wrap-v13.sh`: script check, disk sampler, watchdog

[VM-REF docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/scripts/wrap-w2.sh L1-L20]
0. `<out>` must be absent or an empty folder and `<out>-35c` absent; else exit 2 with nothing written (a finished step's
   records are never overwritten) [NEW v13].
1. Every file of the v13 list checked (`v13c`, 6.2) → `logs/script-check.txt`; any FAIL is exit 7 and nothing runs.
2. **Disk sampler**: every 5 s, `<UTC> home=<df -m /home/user avail> shm=<df -m /dev/shm avail>` into `logs/disk.log`
   (the development checks too: carry-forward 23 found "the dev sampler records no /dev/shm peak", [RECOVERED report
   L94, L449]).
3. **Watchdog** (same loop): if `home` < `FLOOR_LOW` (6144 MiB), or the figure is unreadable (not a number; `df -mP`),
   it stops the run: TERM to the run's own process group, to every process group led by a process of the run's tree
   (GNU `timeout` puts itself in its own group, and `run_probes.sh` runs `timeout ... dotnet`), and to each descendant
   pid, read from `/proc` by ppid; KILL to the same set after 30 s; never by name; the set is listed in
   `watchdog.fired`, each pid with its start time (`/proc/<pid>/stat` field 22), and a pid is waited on or signalled
   only while its start time still matches, a group only while its leader's does or the leader is gone (a pid
   recycled during the grace period is never taken for the run's); the run's own group is signalled last, and wrap lets a
   fire finish (TERM, the grace wait, KILL) before it writes its records [NEW v13, the reconciliation fixer: in its
   confined run a wrap that stopped the watchdog as soon as the root died left a `timeout` grandchild alive, case 5f];
   the wrap exits 87; if `shm` < `SHM_FLOOR` (64 MiB) or unreadable, likewise, exit 90 [NEW v13: v12's
   watchdog conditions are lost; the floor value is PR-W2-15's and the B-1c2r gate lens's "6G floor", MERGED
   VM@731c0afc README L2089; RECOVERED report L291].
4. At the end `logs/watchdog.txt`: `free-before=<MiB> archive=<MiB> projected-low=<MiB> lowest=<MiB>
   consumption-peak=<free-before - lowest> shm-peak=<MiB> floor=6144 rc=<n>` and, when `consumption-peak ≥
   CONSUMPTION_MIB - 16`, a line `FLAG near-constant peak=<p> constant=<c>` [RECOVERED report L92-100 (the columns),
   L103 (1229 against 1232 = reading (v)); NEW v13 for the flag line]; then `logs/<label>.exit.txt`.
5. Last, `<out>/hashes.txt` over every file of `<out>` (1.4).

### 4.6 Disk projection and floors

- Before the archive: free ≥ 8192 + tree; after it: free ≥ 8192 [VM-REF lib-w2.sh L57-73; MERGED VM@731c0afc README
  L2089 (PR-W2-15)].
- **Projected low** = free-before − archsize − `CONSUMPTION_MIB` − 300; it must be ≥ 6144, else no launch (exit 88)
  [derived from RECOVERED report L94-100: every row satisfies projected = free − 629 − 1532, i.e. 1232 + 300; 6144 from
  PR-W2-15 and the gate lens, RECOVERED report L291; MERGED JS@18345e2b SharedLibraries.md L5070 (PR-155-27)].
- **`CONSUMPTION_MIB`** (reading (v), "the 1229/1232 MiB peak is a v13 flag" [RECORDS §4]): v12's 1232 was within 3 MiB
  of step b's measured peak twice [RECOVERED report L96, L103]. v13 sets it to 1600 until RB-4, then to the largest
  consumption peak RB-4 measures × 1.25, rounded up to a multiple of 64, written in a dated session note and hashed
  before RB-5a [S] [NEW v13; *not taken:* keeping 1232 (no margin) or a lower value (would weaken a floor)].
- **Keeping the worktree between steps**: only if free ≥ 8192 + archsize + 300 [RECOVERED report L213; REPLAN §6].
- **Recovery order needing no owner** [S] (PR-155-27: "A disk projection before the base runs, with a recovery order
  needing no owner", [MERGED JS@18345e2b SharedLibraries.md L5070]; PR-W2-15: "completed scratch folders are compressed
  next", [MERGED VM@731c0afc README L2089]): when a projection or floor refuses, between runs only and re-measuring
  after each: (1) `cleanup-v13.sh` (`$BUILD`, `$SUITE`); (2) each kept build, `cleanup-v13.sh --plan --kept <label>`
  then `--kept <label>`; (3) completed step folders of commits older than the next launch's `A3_PREV` (never `$REF`),
  each after its `hashes.txt` checks, compressed to a tar whose sha256 goes to the cont list, the folder removed only
  after the tar lists every file of its `hashes.txt`; (4) still short: a stop to the session. `cleanup-v13.sh --plan`
  prints this order. *Not taken:* removing anything under `$S` automatically.

### 4.7 Exit codes 87, 88, 90, 91

v12's meanings are lost: the report says only "No exit 87, 88, 90 or 91 occurred" [RECOVERED report L102]. v13 keeps
the four numbers for the same family of ends (launcher and watchdog, never a step's own answer) with these meanings
[NEW v13]:

| Code | v13 meaning |
|---|---|
| 87 | watchdog: free disk on `/home/user` fell under 6144 MiB during the run; the run's process group stopped |
| 88 | prestart or archive refusal: projected low under 6144, or a 8192-plus-tree floor not met; nothing built |
| 90 | `/dev/shm`: under the suite floor before extraction (prestart or run-step), or under 64 MiB, or unreadable, during the run |
| 91 | hash or pin refusal: `B1_LIST_SHA256` mismatch, a `V13CHECK` FAIL, the test262 tar's sum, the manifest's sum, a frozen blob or the Frontend freeze, a HASHCHECK FAIL (allow file, commit id, label map), a `B1_PROBES` or snippet manifest hashed too late or incomplete, `B1_PROBES` (or, under `SNIPPETS_RULE=dev-and-d`, `B1_SNIPPETS`) missing at step d, 93a's step-c list missing at commit 1, not at its listed sum, hashed after RB-4's first HELD or not of its form, the 12-08 file absent at or after the merge, a docs-only hop's `merge-id.txt` not at its listed sum, RB-4's inputs not hashed or not of their form at a reference launch (prestart) |

Each is a stop for the session, reported with its log; none is retried by v13. "73b removal" (a removal the lost answer
73b allowed after such an end, [RECOVERED report L102]) is not implemented: 73b's text is lost [RECORDS §15]. The
recovery order of 4.6 is PR-155-27's, taken by the session between runs, not by v13 during one.

### 4.8 `archsize-v13.sh` and `cleanup-v13.sh`

- `archsize-v13.sh <commit40>`: `git archive` streamed to `tar -t`/byte count, prints `<MiB> <files> <bytes>` with the
  command line and the cut list, saved at `$S/b1/notes/<stage>-archsize-<c8>.txt` before the keep decision [RECOVERED
  report L291 "with the command line, the cut list and '629 7052 658657280'"; L213].
- `cleanup-v13.sh --plan` prints what it would remove (`$BUILD`, `$SUITE`, a kept build named by `--kept <label>`),
  removes nothing; `cleanup-v13.sh` (after each step) removes `$BUILD` and `$SUITE`; `cleanup-v13.sh --kept <label>`
  removes a build kept after a stop, only under `$BUILD` [RECOVERED report L104, L587 "removed with cleanup-v12.sh
  --plan, then --kept"]. It refuses any path outside `$BUILD`, `$SUITE`, never touches `$WT`, `$REPO` or `$VM`.
  [NEW v13] Removing needs `gated.txt` `none`, `$LOGS/gate.lock` taken with `flock -n` and held until the removal ends
  (a launch waiting at the gate leaves `gated.txt` at `none`), and an empty `live()`; a target is removed only by its
  literal configured path, with no symbolic link in it. `--plan` also prints 4.6's recovery order.

---

## 5. Development checks, tree making, commit, guards

### 5.1 Development check: `devcheck-v13.py` (reading) and the run

- A development check builds a **development object**: `mk-tree-v13.py` over the pinned source folder gives a dangling
  commit object; `launch-v13.sh` runs step `dev` with `B1_LABEL=<c>-dev<k>` into `b1/dev/<c>-dev<k>`: the snippets of
  `B1_DEV_SNIPPETS` (`<name>.out.txt` each), the bundle's probes, the new B-1 probes; under the gate like a step
  [RECOVERED report L94, L111-127]. Up to three checks; still not clean after the third is DEVSTOP_Q Q-155-39
  [TRANSCRIPT L47; L76].
- `devcheck-v13.py` writes `<c>-dev<k>-devcheck.txt`: decisive controls first, every expected-rows row `EQUAL` or not,
  DIAG rows recorded (never deciding), B-1 probes `MATCH`, exception lines 0, build warnings 0, `Result: CLEAN` or
  `NOT CLEAN` [RECOVERED report L115-119]. Its full argument list is logged (B-1c2 did not log it; B-1c2r had to prove
  it, departure 6) [RECOVERED report L206]. No window-1 rows (89a). [NEW v13] It reads the dev folder only at its
  `hashes.txt`; `--b1-probes <B1_PROBES folder>|none` is required: with a folder, `probes-b1.txt` must exist with every
  probe of that folder's `expected.tsv` MATCH and none DIFF; `expected.tsv` rows may carry a fourth column naming the
  snippet that answers them (devcmp's substitution 3 needs it).
- **Answer 105a in the development checks** [v13 fix 6; 105a reads the two probes "at every commit", and a development
  check precedes each commit's steps]: `devcheck-v13.py ... --b1ref-list "$B1REF_LIST" --b1ref-order "$B1REF_COMMIT_ORDER"
  --b1ref-probes "$B1REF_PROBES" --commit-id <the candidate's id> --ref "$REF/d"` (all five or none; with `--b1-probes
  none`, refused) reads the list with check-step's own `read_b1ref_list` and `b1ref_row` (the same source text; self-test
  24i2): its form checked and the commit id in the order (rc 2 otherwise); a probe of `probes-b1.txt` at a commit inside
  one of its `reference` rows is compared with the retaken reference's `d|b1probe|<id>` answer in `$REF/d/rows.tsv`
  (checked at its `hashes.txt`; the dev answer escaped as `rows.tsv` writes it, no path normalisation): equal, `EQUAL`,
  counted toward "b1 probes required" in place of a MATCH; a move, no reference answer, or no reading, NOT CLEAN; outside
  the `reference` rows the MATCH rule above, a DIFF line naming a `manifest` row when one covers the commit. `--ref` must be
  the real `$S/ref/d` with no symbolic link, or a folder named `d` under `$V13/selftest` (`B1REF-REF-REFUSED`, rc 2).
  Without the options every B-1 probe must MATCH, as before; the session passes them at every development check from
  commit 1 (scripts/README.md). From commit 3e the list passed is answer 140a's (`--b1ref-list "$(lib-v13.sh b1ref-list-for
  <id>)"`, after `lib-v13.sh b1ref-ext-check <id>` gives its OK line; v13 fix 12, 2.6 item 3). Usage errors and a bad `expected.tsv` row are rc 2, as the docstring always said.

### 5.2 `devcmp-v13.py` (a check against an earlier development check)

Byte comparison of every output file of `b1/dev/<this>` against `b1/dev/<earlier>`, with **exactly these
substitutions** and nothing else normalised: (1) the build-folder label `dev-<earlier>` read as `dev-<this>` in the
snippet outputs; (2) `probes-b1.txt` line 1's folder path read as this check's (reading (vii), ratified departure 3):
earlier's line 1 with the same `dev-<earlier>` to `dev-<this>` token must equal this check's line 1 [NEW v13: the draft
accepted any line 1]; plus (3) the snippet outputs a brief lists as new, each read against its own DECISIVE and EXPECT
rows (the snippet column of `expected.tsv`), every one answered and EQUAL, DIAG rows not read [NEW v13 for the reading];
both folders read only at their `hashes.txt` [RECORDS §9 (vii); RECOVERED report
L121-127, L239, L464; RECOVERED c2s-draft L122-L129 decision 7]. Any other difference is a stop to the session (not a
reason for another check). Output `DEVCMP EQUAL` / `DEVCMP DIFFERENT` with one line per file. The substitution list is a
hashed constant of the script, not an argument [NEW v13: reading (vii)'s "(or v13's comparer strips the folder path,
reviewed and hashed)"].

### 5.3 `mk-tree-v13.py`: index-free tree and commit object

- `mk-tree-v13.py --repo $WT --parent <40-hex> --src <pinned folder> --sums <src sums file> --paths <declared list>
  --deleted <deleted.txt> --message <file>`: refuses a parent that is not 40 hex or not `HEAD` [RECOVERED report L140,
  L291 "full 40-hex parent"]; checks `sha256sum -c <sums>` (all N OK) itself and the caller has done the same check in
  the same second before the call [RECOVERED report L140 "15 OK just before each mk-tree-v12.py call"]; writes each
  source file with `git hash-object -w`, builds the new tree from the parent's tree by `git ls-tree`/`git mktree` level by
  level (no index file, no worktree write; `GIT_INDEX_FILE` never set); makes the object with `git commit-tree <tree>
  -p <parent> -F <message>`; prints `<commit40> <tree40>`; the caller records both [NEW v13 for the mechanism; the
  object-and-tree outcome is RECOVERED report L113, L138].
- A `V13CHECK` line for `mk-tree-v13.py` precedes each call; it is never checked through `hc()` (reading (iii))
  [RECORDS §4 (iii); RECOVERED report L466, L479].

### 5.4 `commit-candidate-v13.sh`

After every gated step of the candidate is rc 0 (or 90a's case) and the second path guard, greps and the Frontend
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
`HEAD` is already the candidate and the label map checks. Every v13 script it calls is V13CHECKed first. The freeze at
the candidate is `freeze_at` with the commit's id (1.2 item 5: the 12-08 file absent only before the merge); a candidate
with more than one parent is refused under either `MERGE_RULE` (the merge is 5.8's procedure alone). *(2026-12-15,
v13 fix 11, answer 136a: a step c at rc 10 whose `c/STEPC.txt` reads 'stop' (its run's exit rc 10, then accepted for
step c only) is taken as `c-35c` when `lib-v13.sh stepc_owner <commit folder> <id> <step d's first launch, else now>`
accepts it (2.5 item 3); else `REFUSED step c: <its refusal line>`. On that route only, steps a, b and c may name
`lib-v13.sh` `STEPC_OWNER_PRIOR_LIST` (`c67f0b3d`, the list fix 11 superseded, under which they were taken) where every
step otherwise names the current `B1_LIST_SHA256`; d and the e steps name the current one.)* *(Close of v13 fix 11:
step d's first launch is the earliest `launch-events.log` `start` line naming `<commit folder>/d` by `out=` in any
spelling (`realpath -m -s`) or by d's label (`d/env.txt`); a folder holding a step d with no such line is refused at
step c; "now" only when the folder holds no step d. The exit rc 10 is accepted for step c only with `c/check-step.rc`
10 as well.)* *(2026-12-16, v13 fix 13, answer 147a: the carry is per commit, from the commit's own row of `lib-v13.sh`'s
owner table: 3c's a, b and c may name `c67f0b3d` (fix 11, 136a, (lxxvii)), 3e's `ce7bddb5` (fix 13, 147a, (lxxxviii)), each
with a line naming its row's fix, answer and ruling; another commit's prior list, or any other list, is refused at the
step.)* *(2026-12-18, v13 fix 15 and its close, answer 170a: 4a, 4b, 4c and 4d carry nothing: their rows'
prior list `-` is held empty, so a step taken under another list is refused at that step (self-test 9z10, 9z11).)*
[NEW v13: `commit-candidate-v8.sh`'s body is lost (named at RECOVERED report L163); the
fast-forward keeps "gated tree = committed tree" exact. *Not taken:* `git commit -F` of the same tree (a second object
whose id differs from the gated candidate's).]

### 5.5 `backup-v13.sh` (86a)

`git commit-tree -F <msg>` with parents (1) the previous backup tip, (2) the `sjl-15-5` head; tree = only
`sjl155-backup/` (records and hash lists); push to `claude/busy-lamport-m3yprr-sjl155-backup` fast-forward only, never
`--force`; check `git ls-remote` equals the local tip and log it in `plan.md`; hygiene check before the push (no e-mail
address of the user, no secret, no model identifier outside the two trailers, the trailers exactly as carried, subject
`SJL-15: `) [REPLAN §5, accepted as session point 4; RECORDS "Records after the loss" (B0 pushed as 75ab7695)].
`--no-push` stops after the hygiene check and writes nothing to any object store [NEW v13].

The hygiene rule, exactly [NEW v13, from RB-1's verify (blocking): the reviewed form flagged the trailer's own address,
which is the user's `git config user.email` on this machine, and matched the scratch path `/tmp/claude-0/...` that the
records carry, so every commit would have been refused]:
- **Message files the rule names**: the backup's `<message file>`, `$TRAILERS_FILE`, and under `$BACKUP_SRC` a relative
  path matching `BACKUP_MSG_RE` (`message-<name>.txt`, `backup-message.txt`, `trailers.txt`, in any folder; RB-2a's
  decision 13 names the message files `message-1.txt`, `message-1a.txt`, `message-2.txt`, `message-merge.txt`,
  `message-r1.txt`). Only in these are the two exact trailer lines (`grep -vxF` of the two lines of `$TRAILERS_FILE`)
  exempt from the e-mail and model checks; in any other file a trailer line is a hit like any other line.
- **E-mail**: every e-mail-shaped token (`EMAIL_RE`) outside the exempt lines is a failure; the user's address
  (`git config user.email`) is held only as its SHA-256 and each token is compared by its SHA-256, so the script never
  prints or stores an address; a FAIL line names the file and "the user's e-mail address" or "an e-mail address".
- **Model identifier**: `MODEL_RE` in `config-v13.sh`, anchored on model-name tokens: a model family name as a whole
  word or right after the vendor word (written there letter by letter, so the pattern names no identifier), an old
  "instant"-tier id, or the vendor word with a version not inside a path: a space, a hyphen or nothing, then a version
  starting 1-9 with any `.<n>` or `-<n>` parts (the space-separated, run-together and multi-part forms included), not
  preceded by `/`, a letter, a digit, `_`, `.` or `-` and not followed by `/`, a letter or a digit. A scratch path
  such as `/tmp/claude-0/s/...` or `/tmp/claude-1/...` never matches, nor does the session trailer's key word
  [reconciliation fixer: the v13 fixer's narrowed form had lost the space-separated and multi-part version forms]. `msgcheck-v13.sh` and `greps-v13.sh` read the same
  pattern and print locations only (msgcheck a line number, greps `<path>:<new line number>`), never the matched text.
- **Secrets**: the secret-shaped patterns over the whole file, trailer lines included.
- The temporary index is made under `$V13_TMP` (`$V13/tmp`; in self-test mode `<selftest root>/tmp`), never under
  `${TMPDIR:-/tmp}`, and removed on exit.

### 5.6 `pathguard-v13.sh` and `greps-v13.sh`

- **Path guard**: `git diff --name-status <parent> <candidate>`: the changed paths equal the declared list (e.g. "15
  changed, 15 declared"), every path under `Broiler.JS/Broiler.JavaScript.Compiler/` for commits that the brief limits
  to the compiler folder, nothing under `Broiler.ECMAScript/` (PR-155-3), `conformance/`, `scripts/`, `docs/`, `.github/`
  unless the brief declares it, deletions only as `deleted.txt` lists them; rc 0 or 1; taken before the first gated step
  and again before the commit [RECOVERED report L141, L163, L533]. [NEW v13] `--folder` and `--allow-prefix` must be
  non-empty and end in `/` (rc 2); under `Broiler.ECMAScript/` only `Broiler.ECMAScript/docs/` can ever be allowed,
  whatever `--allow-prefix` says (PR-155-3, [MERGED JS@18345e2b SharedLibraries.md L5046]).
- **Greps** over the added lines (`+++` headers excluded) and over the compiler folder's comment lines: `\.cs:[0-9]`;
  scratch labels (step and folder labels, `dev-`, `b1/`, scratch paths, review labels such as `R-3b-`); model identifiers
  outside commit trailers; each `none` or the hits, rc 0 or 1 [RECOVERED report L141, L339 (lens notes), L533]; an
  added-line hit is located as `<path>:<new line number>` from the diff's headers (a model hit by location only) [NEW
  v13, the reconciliation fixer]; rc 2
  when a git command fails or the repository does not hold both ids (never read as `none`) [NEW v13].
- The message label grep is reported for information only (carry-forward 42) [RECOVERED report L134].

### 5.7 `msgcheck-v13.sh`

Over the commit message: (1) subject starts `SJL-15: `; (2) the two trailers exactly as carried, each once, the last two
lines after a blank line; (3) no model identifier elsewhere; (4) no `.cs:N`, no scratch path; (5) every records line
the message quotes is `cmp`-equal to its records line and present once (v12 checked 79a's line this way) [RECOVERED
report L129-133, L339; TRANSCRIPT L161]. rc 0 only if all hold. Step and development labels (`dev-...`, `c-35c`) are an
INFO line only, never a failure (carry-forward 42; 5.6).

### 5.8 The work branch's base and commit 2's merge (87a: "commit 2 with merge and R1"; answer 97a)

**The answer** [RECORDS "Records after the loss", 97a (Q-155-54), "Base 783e5759, merge after 2"]: "the redo's branch
starts at 783e5759; main (docs only) is merged after commit 2, R1 on top; v13 first gains, reviewed and self-tested, a
merge procedure and allows the 2026-12-08 frozen file to be absent before the merge". The question's first option
added "(docs only, no gated step)" [s155/questions-48/QUESTIONS.md, Q-155-54]. The lost branch had this shape (merge
`0c54e7f2`, parents lost) [loss-inventory §2 row "Branch sjl-15-5"]. Facts [checked 2026-12-11, read-only git at
Broiler.JS]: `refs/heads/main` is `18345e2b`, a merge whose first parent is `783e5759`; `git ls-tree` of the two roots
differs in the `docs` entry alone; `git diff --name-status 783e5759 18345e2b` is 255 A and 3 M, all under `docs/`; the
12-08 file is absent at `783e5759` and blob `ba2023f7` at `18345e2b`.

v13's constants: `WORK_BASE_RULE=ref-783e5759` (`WORK_BASE` = `REF_BASE`); `MERGE_RULE=after-commit-2`;
`MERGE_MAIN=18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d`, read at `MERGE_MAIN_REF=refs/heads/main` in `$REPO`;
`MERGE_AFTER_ID=2`; `MERGE_BEFORE_IDS="1 1a 2"` (92a: 1b and 1c not made); `MERGE_PREFIX=docs/`; `MERGE_DIR=$S/b1/merge`;
`MERGE_ID_FILE=merge-id.txt`; `DOCS_HOPS_MAX=3`; `DOCS_HOP_IDS="3a 3b"`; `STEP_INPUT_PATHS` (1.2 item 8) [RB-1b fixer]. (`refuse` and `main-18345e2b` remain values for the self-test: under
`refuse` the merge script refuses and no 12-08 absence is allowed but at the reference.)
*(2026-12-15, v13 fix 10, answer 130a: and, in `lib-v13.sh` beside `docs_hops`, not among these constants,
`DOCS_HOP_ONE_IDS="3c"`: 3c may stand over at most one docs-only commit, never a merge (1.2 item 8). Not taken:
`DOCS_HOP_IDS="3a 3b 3c"` with a per-id hop count here, which would edit `config-v13.sh`.)*
*(2026-12-17, v13 fix 14, answers 160a and 161a: `DOCS_HOP_ONE_IDS="3c 4"` in `lib-v13.sh` (4 over R4, one hop); and
`B1REF_COMMIT_ORDER_161A` in `lib-v13.sh`, the order these constants' `B1REF_COMMIT_ORDER` extended to commit 11, set
over it at lib's load; the constants here are unchanged.)*
*(2026-12-18, v13 fix 15, answers 165a and 169a: `B1REF_COMMIT_ORDER_165A` in `lib-v13.sh` (4 replaced by 4a-4d) set
over the same constant; `DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"`; the constants here are unchanged.)*

**The procedure, `merge-v13.sh <commit-2 folder> <message file> [--plan] [--no-backup] [--resume]`** [NEW v13 for every
mechanism; each step mirrors commit-candidate's (5.4) or mk-tree's (5.3)]:
1. **Between runs only**, like commit-candidate: `$LOGS/gate.lock` taken with `flock -n` for the whole run, `gated.txt`
   `none`, `live()` empty; `MERGE_RULE=after-commit-2` and `WORK_BASE` = `REF_BASE`, else refused. It launches nothing:
   **no gated step is taken on the merge** (the question's "(docs only, no gated step)"; 90a names no merge; a docs-only
   tree builds and compares nothing a step reads, `design-2.md` 3.0).
2. **Commit 2 closed and the head**: the commit folder's `commit-id.txt` at HASHCHECK OK, one line, id `MERGE_AFTER_ID`;
   its `label-map.txt` checking at `label-map.sha256` and HASHCHECK OK (commit-candidate wrote it, so commit 2's steps
   passed and it was fast-forwarded); `HEAD` = that commit on `$BRANCH`; `git status --porcelain --ignored` empty;
   `GIT_INDEX_FILE` unset.
3. **Main unmoved**: `MERGE_MAIN_REF` in `$REPO` is `MERGE_MAIN` (read-only; another commit there refuses with
   "main moved": the conditional NEXT_Q (main moved), whose recommended option keeps `18345e2b`); the merge base of
   commit 2 and `MERGE_MAIN` is `WORK_BASE`; `MERGE_MAIN` is not already in commit 2.
4. **Docs only on main's side, none on the branch's**: `git diff --quiet WORK_BASE MERGE_MAIN -- . ':(exclude)docs'`
   and every root entry but `docs` equal; commit 2's `docs` tree equal to `WORK_BASE`'s (the redo's commits 1 to 2 change
   no `docs/` path; R1 carries the records after the merge, `design-2.md` 3.0). A main with a product change, or a
   branch that changed `docs/`, is refused: that merge is not this procedure's.
5. **The tree, index-free**: commit 2's root tree (`git ls-tree`) with its `docs` entry replaced by `MERGE_MAIN`'s, made by
   `git mktree` (no index file read or written, no worktree write). **Checked to be the union where docs only differ**:
   `git diff --quiet <commit 2> <tree> -- . ':(exclude)docs'`; `git diff --quiet MERGE_MAIN <tree> -- docs`; the
   name-status of commit 2 → tree equal to that of `WORK_BASE` → `MERGE_MAIN` (main's change exactly); the paths of
   `MERGE_MAIN` → tree equal to those of `WORK_BASE` → commit 2 (the branch's change exactly).
6. **The message**: `msgcheck-v13.sh` on the message file (design-2.md 3.0's draft, written to `message-merge.txt`:
   subject `SJL-15: `, the two trailers exact), so no default "Merge branch ..." subject.
7. **The object**: `git commit-tree <tree> -p <commit 2> -p MERGE_MAIN -F <message>`; its parents in that order, its tree,
   its message `cmp`-equal to the file.
8. **The path guard, limited to main's paths under `docs/`**: `pathguard-v13.sh <commit 2> <merge>` with the declared list
   and `deleted.txt` written from `WORK_BASE..MERGE_MAIN` (`merge-paths.txt`, `merge-deleted.txt`), `--folder docs/
   --allow-prefix docs/`: the merge's changed paths equal main's, all under `docs/`, deletions only as main's. The greps
   of 5.6 are not run: they read the redo's own added lines, and the merge adds main's merged text only. The freeze at
   the merge (`freeze_at`): all five frozen blobs, the 12-08 file **required** from here; the Frontend freeze.
9. **The backup's prerequisites before anything moves** (unless `--no-backup`): `$MERGE_DIR/backup-message.txt` and
   `backup-v13.sh --no-push`. `--plan` stops here ("MERGE-PLAN OK <merge40>", nothing moved).
10. **Fast-forward like a commit**: `merge-id.txt` written (`merge TAB <merge40>`), then `git -C $WT merge --ff-only
    <merge40>`, so the merge object is the checked object (never remade), `HEAD` checked; the bundle remade and
    verified (PR-155-16); **the backup after** (`backup-v13.sh`, 86a: parents the previous backup tip and the merge);
    `hashes.txt` of `$MERGE_DIR` last. `--resume` takes only the bundle and the backup when `HEAD` is the merge
    `merge-id.txt` names.

After the merge the session lists `merge-id.txt` in the cont list before the next gated step; that step (3a, whose
parent is R1) reaches commit 2's folders through `docs_hops` (1.2 item 8). How R1 itself is made and whether it takes
gated steps is RB-2's design and RB-5's brief, not v13's (v13 reads R1 only as a docs-only commit between 3a and
commit 2).

*Not taken:* `git merge --no-ff` in the worktree (it writes the index and the worktree before any check, and makes an
object v13 has not checked); a gated step on the merge (the answer's question said none); deciding R1's gating here.

---

## 6. Hash discipline

### 6.1 The v13 list

`$V13/scripts-sha256-v13.txt`: `sha256sum` lines (absolute paths) of every v13 script, constant file and fixture the
gated runs read; its own sha256 is `B1_LIST_SHA256`, recorded in the records and the backup before RB-3 [RECOVERED report
L47 (v12: 95 entries, list sha 86daa821); TRANSCRIPT L47]. A change to any listed file makes a new list and a new
`B1_LIST_SHA256`, and the self-test is taken again before the next gated step (87a) [RECORDS "Records after the loss" 87a].

### 6.2 `V13CHECK` lines (reading (iii); the "hc() fix")

- Every use of a v13-list file is preceded by `v13c <abs path>`, which appends to the actions log:
  `V13CHECK <UTC> <abs path> <sha256, 64 hex> <list abs path> <list sha256, 64 hex> OK` or, in one form,
  `V13CHECK <UTC> <abs path> <listed sum|unlisted> <list abs path> <list sum|none> FAIL <found sum|missing> <reason>`
  [RECOVERED report L291: v12's lines were "each well-formed: an absolute path, a full sum, the list path and 86daa821...,
  and every file-and-sum line is in the v12 list"; NEW v13 for the field order]. `B1_LIST_SHA256` unset is a FAIL.
  Scripts that call other v13 scripts do so through `v13run` (a V13CHECK, then the call): launch (prestart, run, wrap,
  run-step), commit-candidate (msgcheck, path guard, greps, backup), backup (msgcheck); wrap checks the whole list. A
  copy of the scripts outside `$V13/scripts` refuses to run (`config-v13.sh`). Between runs the session owes a
  `v13c` line before each script it calls by hand (mk-tree, devcheck, devcmp, check-ref, archsize, cleanup, mk-admit,
  msgcheck, commit-candidate, backup) [NEW v13].
- `hc()` (the cont-list check, 6.3) **refuses** a path that is in the v13 list, by its spelling or its canonical
  (`realpath -e`) path, and any path that is not absolute: it prints `HASHCHECK-REFUSED <path> (...)` and returns 2
  [NEW v13, the "hc() fix": B-1c2's HASHCHECK-FAIL for `mk-tree-v12.py` came from checking a v12-list file through the
  cont list, and was overridden (departure (a)), RECOVERED report L466; RECORDS §4 (iii)].
- A FAIL of either kind is a stop; no override exists in v13 [NEW v13].

### 6.3 The cont list and `HASHCHECK` lines

- `$S/b1/scripts/scripts-sha256-cont.txt`: append-only; each batch is a header `# batch <UTC> <reason>` followed by
  `sha256sum` lines; never written while a launcher or `run-v13.sh` is alive [RECOVERED report L50, L74, L575 ("Its first
  370 lines hash to the launch value ... so it was only appended to")]. The redo starts a new cont list [loss-inventory §3
  last row].
- At each launch the session records the cont list's sha256 and entry count; prestart checks that the file's first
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
  cont list still hashes to the recorded sum (`listed_by`), never the batch header's typed time.
- Edit scripts and helpers are hashed and HASHCHECKed before they run, and written only between runs [TRANSCRIPT L47].

### 6.4 `DEPARTURE` lines

`DEPARTURE <UTC> <what is done outside the rules> | why | the alternative not taken`, written **before** the unhashed
run or other departure, never afterwards [RECOVERED report L287 (quoting the brief: "at the time, never afterwards"), L463, L474;
L288 ("log any DEPARTURE before the unhashed run")]. v13's `dep()` refuses to write a line whose event time (an argument)
is earlier than now [NEW v13: B-1c2r's three lines were seconds late, RECOVERED report L463].

---

## 7. The self-test (RB-3): `selftest-v13.sh`

Runs only after the owner's answers and the review of RB-1, writes only under `$V13/selftest/` (one exception, only
if a confinement refusal of item 17 fails: its probe path `$V13/selftest-confine-probe-<pid>`, a sibling of
`selftest/` outside every root; an EXIT/INT/TERM trap removes it, and item 14's copies of the exact trailers with
their link and message files, on any exit, a kill or a timeout included), uses a throwaway git
repository it creates there, its own lock path, its own `gate.log`, fake `df`/`loadavg`/process sources (each script
reads them through `DF_CMD`, `LOADAVG_FILE`, `PROC_ROOT` overrides that are honoured only when `V13_SELFTEST=1`), and
never touches `$REPO`, `$WT`, `$VM`, `$LOGS`, `$RS`, `$BUILD`, `$SUITE` or the real lock [REPLAN §4 "self-tested on the
machine (RB-3) only after the owner's answers"; RECORDS 87a]. No `dotnet`, no build, no `run_test262.py` run, no
network (section 18 runs only the fixture repository's fake `run_test262.py`; the dotnet smoke is 7.1). Its transcript `selftest-v13.out` is hashed into the cont list and the backup (the lost v12 had its own,
`9af97035`, RECOVERED report L48). It must exercise, each with an expected result written in the test:

1. **Lists and hashes**: `v13c` OK and FAIL lines (well-formed, 64-hex fields); `hc()` OK, FAIL, and REFUSED for a
   v13-list path; cont-list append-only check passing after an append and failing after an edit of an earlier line;
   `dep()` refusing a backdated event; `launch-v13.sh --pin-check` with a matching and a mismatching `B1_LIST_SHA256`
   (rc 0, 91).
2. **Lock and gate**: two `run-v13.sh` invocations with a `sleep` command: the second logs `lock WAIT` and `HELD` only
   after the first's exit; fake loadavg 1.50 then 0.90 gives `gate WAIT` then `PASS ... checks=<n>` with the right n;
   a fake heavy process gives `procs=<name>`; the waits computed from `gate.log` alone; `stop-servers` line present.
   [v13 fixer:] a run started with a session-shaped environment (`LANG`, `LANGUAGE`, `LC_*`, `BROILER_*`, another
   `TZ`, telemetry and logo on, `TMPDIR` and `NUGET_SCRATCH` elsewhere): the fake dotnet records stop-servers'
   environment, which has telemetry off, `DOTNET_NOLOGO=1`, `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1`, `DOTNET_ROOT` and
   the three build-server settings, `TMPDIR=$BUILD/.tmp-<label>` with `NUGET_SCRATCH` under it, `TZ=UTC`, no locale
   or `BROILER_*` variable and `PATH` led by the dotnet folder; nothing is written in the caller's `TMPDIR` (2h, 2i);
   `dotnet_env` refuses a folder outside `$BUILD` (2j). [v13 fix 2:] the fake dotnet records an allowlist only, never
   the whole environment: the values of `DOTNET_*`, `MSBUILD*`, `UseSharedCompilation`, `TMPDIR`, `TMP`, `TEMP`,
   `NUGET_*` and `TZ`, `PATH`'s first element, the names alone of `LANG`, `LANGUAGE`, `LC_*`, `BROILER_*` and
   `FAKE_TEST_*`, and a count of the names outside `dotnet_env`'s allowlist; `FAKE_TEST_TOKEN`, with a fake value made
   at run time and never printed, is set for the whole run. Stop-servers' environment has `TMP` and `TEMP` equal to
   `TMPDIR`, no `FAKE_TEST_TOKEN` and no name outside the allowlist, while a control call of the fake outside
   `dotnet_env` sees both; the by-hand `lib-v13.sh dotnet-env` the same; `--node` with `NODE_BIN` not on the `PATH`
   refused (2) (2k). [v13 fix 3:] `clean_env` by hand (`lib-v13.sh clean-env`) runs a python recorder that writes the
   values of `TMPDIR`, `TMP`, `TEMP`, `TZ` and `PATH`, whether `FAKE_TEST_TOKEN` is set and a count of the names
   outside `clean_env`'s set (and `LC_CTYPE`, which python3 sets itself): with a label the label's folder for all
   three, `TZ=UTC`, `PATH=/usr/local/bin:/usr/bin:/bin`, the planted name absent, no other name; with `-` none of the
   three; a control call outside it sees the planted name and other names; a folder outside `$BUILD`, a `..` part and
   no command refused (2), nothing made (2l).
   *(2026-12-18, v13 fix 15 and its close, ruling (cvii)(4): 2m1-2m4, a caller's `BROILER_JS_SHARED_JOIN` absent
   from `dotnet-env` and `clean-env` by hand, a control call outside `dotnet_env` that sees it, and a command naming
   it in its own NAME=VALUE list that passes it.)*
3. **`live()`**: a process started by the caller whose argv names `launch-v13.sh` is excluded; one started outside
   the caller's tree (via a separate `setsid` started before, from the test's own parent) is found.
4. **Prestart**: `running-stages` with zero, one matching, one other and two rows; `gated.txt` not `none`; each refused
   except the one-matching case. [RB-1b:] a listed `A3_ALLOW` not of 98a's form refused (91, its log line), one of
   the form passing (4f2, 4f3).
5. **Disk and watchdog**: projected low computed as 4.6 from fake figures; under 6144 → 88; free falling under 6144
   during a `sleep` run → the process group stopped and 87; `/dev/shm` shortfall → 90; `watchdog.txt` fields and the
   near-constant flag line.
6. **check-step on synthetic folders** for every step kind (a, b, c, d, e): equal → rc 0; a listed move against the
   reference → NOTE; an unlisted one → STOP rc 10; previous-commit differences under each `PREV_RULE` value; a K "no
   row" move → STOP; e-step `passed → failed` → STOP (no 35c); an e-step runner failure → the 35c path; the summary
   line counts. Step d's snippet rows (`d|snippet|<name>`, 2.6) on fixture `snippets/<name>.out.txt` files in a
   reference and a commit folder: equal outputs pass; a changed output is a STOP under `--snippets-rule dev-and-d` and
   no row under `dev-only`; a snippet the reference lacks is a STOP (`ref=<absent>`); an unknown rule value is rc 2; a
   path normalised through `--norm` gives the same SHA-256 from two build folders [reconciliation fixer].
   [RB-1b, the answers:] `PREV_RULE=admitted-and-predicted` (98a) with and without its allow row, its two STOP reasons,
   the old value name refused; `allow-check` on a good file and on six malformed ones (rc 2), `check` refusing a
   malformed one, an unused allow row's INFO line (6f, 6f2); under `B1PROBE_RULE=manifest` (99a) a matching move
   recorded as INFO and not a STOP (a STOP under `strict`), a probe row with no reading a STOP (6l3, 6l4); 93a's
   step-c list: the admitted failure at commit 1 a NOTE, the message kept in `rows.tsv`, the same failure at 1a a STOP
   naming the list, another message a STOP, another failing test a STOP beside the NOTE, no list a STOP,
   `stepc-admit-check` passing the one row and refusing two rows, another key, commit, answer or message pattern (rc
   2), `check` refusing a malformed list, and 1a's passing test against commit 1 stopped without and allowed with 98a's
   allow row (6t, 6t2, 6t3). [RB-1b fixer:] the list's message is `STEPC_ADMIT_MSG` and the fixture trx message the
   form 2.5 item 6 reads from code (`JSException : 'super' keyword unexpected here`, no "SyntaxError"); the earlier
   `glob:*SyntaxError*` and a wildcard-only configured pattern refused (6t2); at the reference, a B-1 probe DIFF and an
   unread probe row recorded (rc 0, `REFDIFF`, the count line, `FLAG`), an all-MATCH reference with no `FLAG` (6u);
   `warnings`: a new warning a STOP (rc 10, `WARNSTOP`, a last `SUMMARY ... rc=10`, `check-step.rc` 10), the same
   warning on a moved line and a warning only the reference has passing (0), a reference file off its hashes refused
   (2) (6v).
7. **Step c's timing rule** on fixture trx files: timing-only fail then pass inside 90a's scope → continue, `STEPC
   fail-then-pass` with both ratios, label map `c -> c-35c`; both fail → stop; fail then pass outside the scope → stop;
   a non-timing failure → rerun and stop.
8. **mk-tree** in the throwaway repo: the tree equals `git write-tree` of the same content built with a separate
   `GIT_INDEX_FILE`; the repo's own index file and worktree are byte-unchanged; a short parent, a non-HEAD parent and a
   failing sums file are refused.
9. **commit-candidate** in the throwaway repo: refuses a wrong parent, a tree mismatch, a message mismatch and a dirty
   worktree; a correct call fast-forwards and the head equals the candidate. *(2026-12-15, v13 fix 11, answer 136a:
   9g-9p, folders holding a step-c stop outside 90a, called with a wrong parent so that nothing moves: 3c with its
   filed, listed owner record passes the step loop with `c -> c-35c` (refused only at HEAD), the record equal to
   `stepc-owner-expect`; no record, an unlisted record, other figures, a record listed after step d's first launch,
   both takings failed, another stop key and commit 3d are each refused by their own branch; 3b's 90a fail-then-pass
   needs no record; run-step reads no `STEPC.txt`; 9q-9s: steps a-c under the superseded list pass on the owner route,
   under another list, or on 90a's route, are refused.)* *(Close of v13 fix 11: 9t-9x, 9p2, 9p3: every reachable
   `stepc_owner` branch by its own text (2, 3 and 9 by direct calls); a record naming another commit; a stop whose only
   key is another test; an exit rc 10 at check-step.rc 0; 3d under the superseded list; under STEPS_ALL a b c d, step d's
   first launch found by `out=` in any spelling or by d's label, a step d with no start line refused, d never under the
   superseded list; run-step's `STEPC.txt` mentions its writes only, none in launch, prestart, wrap or run-v13.)*
   *(2026-12-16, v13 fix 13, answer 147a: 9y0-9y14, `lib-v13.sh`'s per-commit owner table: its ids 3c 3e and 3c's row
   equal to fix 11's values; 3e with its listed 147a record takes `c -> c-35c` (refused only at HEAD, the record equal to
   `stepc-owner-expect ... 3e`), and with a-c under its prior list `ce7bddb5` and d under the current list after the
   record the step loop passes a-d with the carry line naming fix 13, 147a and (lxxxviii); for 3e no record, an unlisted
   record, other figures, a record naming 136a, both takings failed and another stop key are each refused by their own
   branch; 3d, 3f and 3g with a valid-looking 147a record by the id branch (the text naming the table); 3e under 3c's
   prior list or another list, and 3c under 3e's, refused at step a; 147a's pin by a direct call; 3c with a 147a record by
   the answer branch. 9t6's override names the table's map `STEPC_OWNER_TEXT_SHA256_OF[3c]`.)*
   *(2026-12-16, close of v13 fix 13: 9y15, `stepc-owner-expect` for an id outside the table (3d) gives rc 2 and one
   stderr line naming the table, nothing else; 9y16, 3e's record listed after step d's start line is refused by the
   listing branch; 9y17, 3e's record naming another commit is refused by the figures branch.)*
   *(2026-12-18, v13 fix 15 and its close, answer 170a: 9y0, 9y9 and 9y15 read the table's six ids; 9z0 rows 4a-4d
   (170a, the text at its pin, prior list `-` held empty, fix 15, (cvii)); 9z1-9z2 4a to 4d by a listed 170a record;
   9z3-9z8 4a's refusals each by its own branch; 9z9 4 and 5 by the id branch; 9z10 (a control) a-c under the
   superseded list `fc9c0684` and 9z11 a-c naming `-` itself, each refused at a.)*
10. **Path guard and greps**: an undeclared path, a deleted file, a path outside the folder, a `.cs:12` and a label in an
    added line, each caught, the label hit located as `<path>:<new line number>`; a model-identifier-shaped text in
    an added line (built at run time) caught and located, its text never printed; a clean fixture passes.
11. **devcheck and devcmp**: equal folders; the two named substitutions accepted; any third difference (one byte
    elsewhere in `probes-b1.txt`, a snippet output) → `DEVCMP DIFFERENT`.
12. **msgcheck**: each of its five checks failing once on a fixture, and passing on a good one (fixtures use a
    placeholder trailer text, and the model-identifier-shaped text is built at run time, so no real identifier is
    written); a model hit is reported by line number only; the version forms (`<vendor> 3.7`, `<vendor>-3-7`,
    `<vendor> 2`, `<vendor>2`, `<vendor><family>`, built at run time) each fail (3); a real-shaped scratch path and a
    `/tmp/<vendor>-1/` path fail (4), not (3).
13. **cleanup and archsize**: `--plan` removes nothing; `--kept` removes only the named folder under a selftest
    `BUILD`; a path outside is refused; archsize on the throwaway repo prints the three figures.
14. **backup-v13.sh** in dry mode against a local bare repository in the selftest folder: parents in order, the
    fast-forward, the hygiene check failing on a planted e-mail address; the temporary index made and removed under
    the self-test's `V13_TMP`. On real inputs [NEW v13, from RB-1's verify (blocking)]: the session's
    `$S/b1/notes/trailers.txt` (the exact trailers; copied at run time into the self-test's `TRAILERS_FILE`, never
    printed; missing is a FAIL, so the session writes it before RB-3) in the backup message and in a named message file
    `messages/message-1.txt`, with a record holding a real-shaped scratch path, passes with the global
    `git config user.email` read as the real run reads it; the same trailer lines in a file the rule does not name fail
    as a model identifier and an e-mail address; no address is printed; the copies are removed and no exact trailer
    line is left in the self-test's folder. A run-time-built identifier in a record fails, named by file only, and so
    does each of item 12's version forms; scratch paths `/tmp/<vendor>-1/...` and `/tmp/<vendor>-0/...` in a record
    pass; a fixture user address is recognised by its SHA-256 and never printed.
15. **Syntax**: `bash -n` of every shell file and `python3 -I -m py_compile` of every Python file of the list.

16. **A step to its end** [NEW v13, from the reviews]: with a fake `dotnet` (fixture trx files; `DOTNET_ROOT_DIR`
    rebased in self-test mode), `run-step-v13.sh` under `wrap-v13.sh` to its end: the folder's `hashes.txt` checking
    after wrap and covering `disk.log`, `watchdog.txt` and the exit file; step c's 90a fail-then-pass (rc 0, the STEPC
    line with the first taking's times and ratio, `c-35c` overlaid), the next commit's step c against that `c-35c`
    (rc 0), a wrong `A3_PREV_LABEL` refused, outside 90a's scope (10), both failing (10), a rerun that does not answer
    the timing test (6), a wrong `B1_COMMIT_ID` (2), a test failing at the reference (10, `REFERENCE-35C`), a build
    passing only at its 35c second build (6), and step d's refusals (no `B1_PROBES`; listed after RB-4's first HELD;
    no dynamic-function probe; no `B1_SNIPPETS` under `SNIPPETS_RULE=dev-and-d`: 91), step d asking for no snippet
    set under `dev-only`, and `A3_PREV=ref` refused while `WORK_BASE` is unset (2). [v13 fixer:] run-step's build
    and stop-servers' shutdown run in one environment, the label's folder apart (16a2), and the machine record's sdk
    line is read in it (16a3). [v13 fix 2:] run-step's build and its `dotnet test` have `TMP` and `TEMP` equal to
    `TMPDIR`, no `FAKE_TEST_TOKEN` and no name outside the allowlist (16a4). [RB-1b:] commit 1's step c reading
    93a's list (its `STEPC_ADMIT` line), the admitted failure end to end (rc 0, the NOTE), the same failure at 1a (10),
    and commit 1's step c without the list or with the list off its listed sum (91) (16b, 16p-16r). [RB-1b fixer:]
    `B1_SNIPPETS` listed after RB-4's first HELD (91, 16t); prestart at a reference launch refusing (91) without
    `B1_PROBES`, without `B1_SNIPPETS`, with a snippet manifest not in the cont list, with no `dynfn-` probe and
    without the step-c list, passing with all of them, and not asking them of a launch that is not the reference's
    (16s); a step-c list listed after RB-4's first HELD (91, 16u); a build warning the reference's step c lacks at
    commit 1's step c (10, the `WARNSTOP` line, the last `SUMMARY` rc 10, `warnings-check.txt` hashed; the reference
    compares none) (16v); a `commit-id.txt` naming 1b (2, 16x).
    *(2026-12-18, v13 fix 15, ruling (cvii)(4): 16a5, 16a's reference step c run with `BROILER_JS_SHARED_JOIN`
    exported by the caller: run-step's build and dotnet test records exist and hold no such name (2m2 its control).)*
17. **Output confinement** [NEW v13, from RB-1's verify, check 4] (1.2 item 10): an `<out>` outside the roots refused
    (rc 2, a `CONFINE-REFUSED` line) by launch, wrap and run-step; a symbolic link below a root and a relative path
    refused; check-step `--dir` (check and timing), commit-candidate's `<commit folder>`, and the `--out` of devcheck,
    devcmp, mk-admit and check-ref refused; nothing written outside; a path under `$S/b1` and `$REF-verify` accepted, a
    root itself and a root's sibling refused. The outside probe path is `$V13/selftest-confine-probe-<pid>` (a sibling of
    `$V13/selftest`, outside every root), so even a failing case writes nowhere but `$V13`, and the EXIT trap removes
    it.
18. **Steps a, b and e to their end, and `check-ref facts` on fixtures** [NEW v13, from RB-1's H2]: the fake `dotnet`
    also emulates the parse-corpus tool (`--out`, `--dump`: fixture reports) and the codes aid (empty codes files); the
    fixture repository carries a fake `classify_c.py` (with its sum as `CLASSIFY_SHA256`, at `PARTC_COMMIT`), the codes
    aid's project, 41c's file, the records `classify_c.py` reads, `closure-suites.txt`, a fake
    `compare_parse_corpus.py` and a fake `run_test262.py` (copying a fixture `test262.json`); a fake Terser tree with its
    digest. Under `wrap-v13.sh`: the reference's steps a, b and e-eval-neg (rc 0, `REFERENCE` lines with their counts);
    a commit's steps a (with the cross-check written beside), b (codes aid, both `classify_c` runs, part C's rows) and
    e-eval-neg against them (rc 0); an unlisted step-a move and an e `passed → failed` (10). `check-ref-v13.py facts` on
    a fixture repository and reference folder: every stated answer held (0; the fixture blob passed with `--pa-blob`,
    which RB-4 never passes), the pinned blob required without it (10), a population that differs (10), a changed
    answer not at its hashes (2) and at its hashes (10, its MISMATCH line); `--pa-blob` with a `--ref` outside
    `$V13/selftest` refused (2, a `PA-BLOB-REFUSED` line, nothing written): `check-ref-v13.py` honours `--pa-blob`
    only when both `--ref` and `--out` resolve under `$V13/selftest` [reconciliation fixer]. [v13 fix 2:] the fake
    `run_test262.py` finds the run folder from its own place in the archived tree (no `V13_SELFTEST_ROOT` reaches it
    through `env -i`) and records `TMPDIR`, `TMP`, `TEMP`, `TZ` and `PATH`'s last element: at step e the label's folder
    for all three, `TZ=UTC`, node's folder last (`clean --node`), and no `FAKE_TEST_TOKEN` (18n). [v13 fix 3:] the
    fixture's fake `compare_parse_corpus.py` (the candidate tree's) and `classify_c.py` (the pinned tool) add one line
    per call to `fake/planted.log`, whether `FAKE_TEST_TOKEN` is set (its name only): step a's and step b's calls are
    there (classify twice or more) and none saw it, while a by-hand control call of each outside `clean_env` does (18o).
19. **The merge after commit 2, the 12-08 file, docs-only commits** [RB-1b; answer 97a; 5.8, 1.2 items 5 and 8]: in the
    throwaway repository a docs-only "main" (a late frozen file standing for the 12-08 file, at
    `refs/heads/selftest-main`) and one with a path outside `docs/`. `freeze_at`: absent before the merge at commit 1
    (0, its `absent-before-the-merge` line), absent at a 3a without the merge (1), absent at the reference (0), present
    at main (0), absent after the merge (1), absent at commit 1 under `MERGE_RULE=refuse` (1). `merge-v13.sh` refused
    (1) when main moved, when main changes a path outside `docs/`, when commit 2 changed `docs/`, for a folder whose id
    is not 2, for a default merge message, while the gate lock is held, under `MERGE_RULE=refuse`; `--plan` makes and
    checks the object and moves nothing; the merge to its end: `HEAD` the merge, parents commit 2 then main, its tree
    commit 2's outside `docs/` and main's `docs/`, the path guard over main's two paths, the late file present, the
    bundle verifying, the backup after (parents: the previous tip, the merge), the folder at its `hashes.txt`, no
    launch; `--resume`; a second merge refused. Then run-step's head: a 3a over R1 over the merge with `A3_PREV` commit
    2's folder (0, both `docs-only hop` lines, the late file at its blob), a commit between that changes a path outside
    `docs/` (2), a 3a without the merge (91, its `frozen FAIL` line), a commit 1 before the merge with the file absent
    (0), and a `merge-id.txt` off its listed sum (91, a hash refusal [RB-1b fixer; it read 2]). [RB-1b fixer:] an R1
    that changes the probe harness under `docs/` (a step input) refused (2, 19p); a 1a over a docs-only commit
    refused (2: hops are 3a's and 3b's only, 19q). *(2026-12-15, v13 fix 10, answer 130a, 19r: `docs_hops` on the real
    commits, read through a throwaway bare store in the run folder whose alternates file names `$REPO`'s object store
    (nothing written there or to the worktree): 3c over R3 f711a2b0 to 3b 541ebb42 passes with exactly one hop line; 3d
    over R3 refused; 3b over R2 52425115 to 3a passes with one hop; 3c over two docs-only commits refused (one first-parent
    step only) while 3b over the same two passes; 3c over one commit that changes the probe harness refused; 3c over a
    merge refused.)* *(2026-12-15, close of v13 fix 10: every default run reads the real repository's object store, read
    only, through that alternates file (6m reads it only with `--read-merged-lists`); if R3, 3b, R2 or 3a cannot be read
    there, 19r1-19r8 each record a FAIL and the script runs on; 19r2 also checks the refusal's 130a suffix; 19r8, 3c over
    one commit that changes a path outside `docs/`, refused.)* *(2026-12-17, v13 fix 14, answer 160a, 19s: R4 4234139b and
    3g 0d446088 read through the same store; 4 over R4 passes with one hop; 4 over two docs-only commits, over a merge,
    over a commit changing a step input or a path outside `docs/` is refused; 5 over R4 is refused, the text naming 4's
    allowance with 3c's last; 3c's merge text still names 130a.)* *(2026-12-18, v13 fix 15, answers 165a and 169a: 19s
    at 4a (4a over R4 passes; 4 over R4 refused, the text naming 169a's and 4a's allowances with 3c's last); 19t: 5
    over one docs-only commit passes, over two, a merge, a step input or a path outside `docs/` refused; 11 passes;
    12 refused; 4b over R4 refused, 4b on its previous gated commit no hop. 9 (170a): 9y0, 9y9 and 9y15 read the
    table's six ids; 9z rows 4a-4d, 4a to 4d by a listed 170a record, 4a's refusals each by its own branch, 4 and 5
    by the id branch, 4a's a-c under another list refused at a. 2m and 16a5 (ruling (cvii)(4)): the switch
    `BROILER_JS_SHARED_JOIN` set by a caller reaches no dotnet or python3 call, by hand or through run-step.)*
    *(Close of v13 fix 15, 2026-12-18: read the last sentence as: 2m shows `dotnet_env` and `clean_env` drop the
    switch by hand and 16a5 that run-step's build and dotnet test records do not hold it; every other process rests on
    the code lines cited in 1.2 item 4 (records review nit). 19t4-6 to 19t4-11, 6 to 11 over the merge, each naming
    169a; 19t7-6 to 19t7-10, 6 to 10 over R4, one hop each; 19t9, an id added to `DOCS_HOP_ONE_IDS` with no answer,
    refused with '(no answer mapped)'; 19t1b (any id on its previous gated commit) is a control.)*
    What stays for RB-3/RB-4 with the real tools (no fake can show it): the real parse-corpus tool's, codes aid's,
    `classify_c.py`'s, `compare_parse_corpus.py`'s and `run_test262.py`'s own argument handling and outputs (their
    argument lists were checked on paper against 18345e2b by RB-1's verifier), step d to its end (`run_probes.sh`, the
    vectors report and snippets under the real `BroilerJS.dll`), and `check-ref facts` against the real 89 probes and
    blob `8df1d114`; RB-4's own run is their first exercise, and its verifier's retake (N-13) their check.
20. **No planted secret in a call or a file** [v13 fix 2]: the fake dotnet and the fake runner each add one line per
    call to `fake/planted.log` (the call's kind and whether `FAKE_TEST_TOKEN` was set: its name only): at least 20
    calls, the runner's among them, and none saw it (20a); `grep -rlF` of the planted value over the run folder finds
    no file, and finds the one scratch file it is written to as a control, removed at once (20b). [v13 fix 3:] the fake
    `compare_parse_corpus.py` and `classify_c.py` add their lines too, and 20a leaves out every control kind.
21. **Every python3 call in the cleared environment** [v13 fix 3]: the stage scripts (every `.sh` but the self-test)
    are read: a python3 call (`python3` and a flag, on a line that is not a comment) must follow `clean_env <folder|->`,
    `pyclean` or `clean --node` on its line, `procs-v13.py measure` excepted: at least 20 calls, none outside them;
    run-step's `compare_parse_corpus.py` and `classify_c.py` calls through `pyclean`; and a copy of run-step with a bare
    call planted gives one finding (the control).
22. **RB-4's two defects, from the real failing inputs** [v13 fix 4]: three fixtures copied verbatim and held to their
    sums: lines 1 and 168-171 of `Directory.Build.props` at 783e5759, `codes-aid.csproj` at `PARTC_COMMIT`, and 14
    results of ref-c's trx files (keys of 1, 2 and 5 results, keys with a backslash). The fake dotnet's build emulates
    MSBuild's import of the first `Directory.Build.props` above a project as far as `NU1015` needs it. (a) A commit whose
    tree holds those lines takes step a and step b to their end (rc 0) with the real `codes-aid.csproj` at a fixture
    `PARTC_COMMIT`, the aid built outside the tree (`env.txt`; no `NU1015` in the build log); a control build of the aid
    laid out inside such a tree, by hand through `dotnet_env`, gives ref-b's `NU1015` line (rc 1); a
    `Directory.Build.props` in a parent of the aid's folder is refused before the build (rc 2). (b) The reference's step
    c on ref-c's results ends rc 0 with no `REFSTOP` and no 35c folder, the five-result key one sorted row, keys with a
    backslash written escaped; on folders of those results: reference mode rc 0; a commit's taking of the same results
    against that reference rc 0, no row read as absent; a reference with one of two results failed `REFSTOP`s, its stops
    file holding the key as `rows.tsv` writes it; the same two outcomes in the other document order compare equal; one
    result failing, or one of five gone, stops; the 35c rerun of the stopped key's method answers it, rc 0, and its
    overlaid `rows.tsv` adds no twin key; and step b's part D key of two passed results reads as a pass.
23. **Answer 105a's per-probe reading** [v13 fix 5]: step-d folders whose B-1 probes are 105a's two, with the answers RB-4's
    first taking gave, and one probe no list names. Reference mode given the list: rc 0, both `REFDIFF`, the `FLAG`, the
    head naming the list as not read. At a commit: both at the reference's answers at commit 1 and 2, rc 0 with the
    `read against the reference (105a)` INFO lines, and without the list 99a's two STOPs (the control); ff2 moved to its
    manifest answer at 1a, and blockargs to its manifest answer at 2, each a STOP naming the row; blockargs at its
    manifest answer at 3a a MATCH naming the list's manifest row, at the reference's answer at 3b 99a's STOP, ff2 still
    read against the reference there; the unnamed probe's DIFF still a STOP; a listed probe unanswered, or absent from the
    reference folder, a STOP; a commit id outside the order, no `--commit-id`, `--b1probe-rule strict` or a step other
    than d with the list, refused (2); `b1ref-check` on the fixture list and on the real dated list (rc 0), and eleven
    malformed lists refused (2). End to end: prestart refusing a commit's launch while the list is missing, unlisted or
    malformed (91) and passing when it is listed and of its form, a reference launch not held to it; run-step refusing a
    commit's step d while the list is missing, unlisted, listed but unrecorded by the first launch of a commit (also with
    a commit launched before it was recorded), or malformed (91), or the commit id is outside the order (2), and going
    past the list's checks when it is listed and recorded (its `env.txt` line); a reference step d not held to it.
24. **Answer 105a in the development checks and the REF105A check** [v13 fix 6]: devcheck on dev folders whose B-1 probes
    are 105a's two and one probe no list names, against a reference step-d fixture with the first taking's answers: both at
    the reference's answers at commits 1, 1a and 2 CLEAN (the required line counting them as EQUAL), and without the list
    NOT CLEAN (the control); ff2 moved to its manifest answer, blockargs at its manifest answer at 2, the unnamed probe's
    DIFF, a listed probe unanswered or absent from the reference, each NOT CLEAN; blockargs at its manifest answer at 3a
    CLEAN and at the reference's answer at 3b NOT CLEAN with the manifest row named; a commit id outside the order, the
    options incomplete, `--b1-probes none`, a malformed list, a `--ref` not named `d`, the kept first-taking tree, a
    symbolic link, and a reference `rows.tsv` off its hashes, each refused (2) with nothing written; devcheck's
    `read_b1ref_list`, `b1ref_row` and `B1REF_HEADER` check-step's text for text. check-ref facts: the recorded answers
    equal (rc 0, two `OK ... REF105A` lines); a recorded answer differing, and a reference with no answer, `REF105A-DIFF`
    and rc 10; no `--b1ref-recorded` and six malformed recorded files refused (2), nothing written; `--ref` or `--verify` the
    kept trees, or a self-test folder through a symbolic link, `REF-PATH-REFUSED` (2). The real files: config's
    `B1REF_RECORDED` read by facts with config's `B1REF_PROBES` (rc 0 on the first-taking fixture); its answers equal the
    corrected dated text's table; the corrected text equal to the superseded one but for its note and item 4's indented
    rows, which equal `B1REF_LIST`'s rows.
25. **The vector rows' answer in the report's form** [v13 fix 7, answer 111a]: fixtures built from RB-5a-1r's 32 real
    engine-vector rows (the reference's and commit 1's `engine-vectors.tsv` lines, their `rows.tsv` lines and commit 1's
    32 STOP lines, each held to its sum): the reference fixture reads in reference mode and its rows equal the real ones;
    the real `admit-v13.tsv` holds the 37 `d|vec` rows in the new form and none in the old; the same list with those cells
    set back gives rc 10 and exactly the 32 real STOP lines; the real list gives rc 0 and 32 NOTEs, each by its part-e.tsv
    row and carrying the report's form, an unmoved normative match no line; a plain `match|*` fixture row admits a plain
    match (the control); under the real list a move to another error, to `difference`, or a plain match of a part-E
    vector still stops.
26. **Answer 125a's 29 snippet rows** [v13 fix 8]: fixtures built from RB-6c's real step-d snippet rows (30 outputs of
    `b1/c3a/d/snippets`, their reference and commit-3a `rows.tsv` lines and the 58 real STOP lines, each held to its sum):
    the list without 125a's rows, with an allow file naming the 29, gives exactly the 58 real STOP lines; the real list
    holds exactly the 29 rows, `exact:` on both sides, last in the file, at the real answers; with it and the allow file
    rc 0 and 58 NOTEs, the unmoved control no line; another output at one of the 29, or a move outside them, still stops
    on both sides; without an allow row the 29 still stop against the previous commit, and with `--prev-is-ref` they are
    admitted (the rows read no commit id); mk-admit's `dated_125a()` reads a copy of the real text as the list's last 29
    lines and refuses a text one byte off by its sum. *(2026-12-15, v13 fix 9: the 29 rows are read by their 125a source,
    since 129a's 4 rows now follow them; "last 29" reads "the last 29 before 129a's rows".)* *(2026-12-15, v13 fix 10,
    fix 8's deferred nits: the real list less both dated texts' rows is fix 8's pre-fix list 95a4e21b from line 2 on (its
    sum); the 6 away keys by name; `dated_125a()` read under `python3 -I -B`; a reference-side miss (the reference folder's
    3a-24 answer replaced, 3a's kept) stops on both sides. Item 6's 6m, run only with `--read-merged-lists`, compares the
    written list with the listed `admit-v13.tsv` byte for byte.)*
27. **Answer 129a's 4 snippet rows** [v13 fix 9]: fixtures built from RB-10's real step-d snippet rows (5 outputs of
    `b1/c3b-g/d/snippets`, the 4 and the unmoved control 3b-10; their reference, commit-3a and commit-3b `rows.tsv` lines
    and the 8 real STOP lines, each held to its sum; 3b-17 normalised with run-step's `--norm`): the list without 129a's
    rows, with an allow file naming the 4, gives exactly the 8 real STOP lines; the real list holds exactly the 4 rows,
    `exact:` on both sides, last in the file, at the real answers, 3 toward and 3b-17 away; with it and the allow file rc 0
    and 8 NOTEs, the control no line; 3b-17 at another output (a stack line number moved), or a move of the control,
    still stops on both sides; mk-admit's `dated_129a()` reads a copy of the real text as the list's last 4 lines and
    refuses a text one byte off by its sum. *(2026-12-15, v13 fix 10, fix 9's deferred nits: the allow-check's rc; the
    control's one changed output; the refusal returns nothing; with no allow file the 4 are NOTEs against the reference
    and STOPs naming the missing allow row; `main()` refuses a key in both dated texts (its readers stubbed), writing
    nothing.)*
28. **Answers 140a and 141a: commit 3e's admission** [v13 fix 12]: fixtures of 8 snippet outputs (node's for the six
    admitted keys, the reference's for 3b-17, 3d's for the control 3a-39) and their 16 `rows.tsv` lines from `$REF/d` and
    `b1/c3d-g/d`, each held to its sum, with an allow file of the 7 moved keys whose 6 admitted rows are the dated text's
    block: under the list without fix 12's rows the 6 stop on both sides; the real list holds exactly the 6 rows, `exact:`
    on both sides, last in the file, 2 by 140a and 4 by 141a; with it and the allow file (commit 3e) rc 0 and 13 NOTEs;
    with no allow file (as 3d ran) 7 STOPs; one at another output still stops; `dated_140a()` reads a copy of the real text
    as the list's last 6 lines, refuses a text one byte off by its sum, and `main()` refuses a key in 140a's text and an
    earlier one. Answer 140a's list: `b1ref-list-for` names it from 3e and `B1REF_LIST` before (4z refused); its pin,
    `b1ref-check` and rows; check-step reads ff2-arrow-destructured against its manifest at 3e and 3g and against the
    reference at 3c and 3d; `b1ref_ext_check` refuses an id outside the order, an id before 3e, a missing list, an edited
    list, an unlisted list, a malformed list and a list not recorded by the limit, each by its own branch, and passes once
    recorded; run-step refuses a 3e step d on the unlisted and unrecorded branches (91), and passes both lists' checks
    once they hold (its `env.txt` naming config's list, then answer 140a's), while a 3d step d reads config's list alone;
    a launch of the base itself does not set the limit, a launch of a commit after it does. 26b, 26c, 27c and 27g read
    125a's and 129a's rows by their sources (fix 12's rows are now last). *(2026-12-16, v13 fix 13, fix 12 close R-5,
    carried by ruling (lxxxv): 28o4, a launch of a commit not descending from the base does not count (the limit stays
    now); 28o3, a commit after the base launched after the list was recorded sets the limit and the list passes by it.)*
    *(2026-12-17, v13 fix 14, answer 161a, 28p: `b1ref-order` prints config's 12 ids then 4 to 11, config's constant
    unchanged; `b1ref-list-for` over that order gives config's list to 3d and 140a's from 3e to 11; 12 refused naming
    the order; `b1ref_ext_check` 4 and 11 pass by 3e's route; check-step under it reads 140a's `*` rows at 4 and 11 and
    105a's `1 * reference` row at 11; both real lists keep their form; run-step's commit-4 step d passes both lists'
    checks. Answer 162a, 28q: an unresolvable base (the log present) and an unresolvable start line before the first
    launch after the base are each refused by their own reason, also through run-step (91); a resolvable log, and an
    unresolvable line after that launch, read as before.)* *(2026-12-18, v13 fix 15, answer 165a: 28p reads the order
    with 4a-4d (4a in place of 4 at 28p4, 28p6, 28p7 and 28q1's run-step half); 28r: 4 and 4e refused by
    `b1ref-list-for`, 4 by `b1ref_ext_check` and by run-step's step d; 4a-4d on 3e's route.)*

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
gated runs before RB-3's self-test passes") [RECORDS "Records after the loss", session record of 07:06:07Z].

### 7.1 The dotnet smoke: a gated item of RB-3, not a self-test part [NEW v13, from RB-1's verify, check 1]

`selftest-v13.sh` has no dotnet part (the reviewed `--dotnet-smoke` is removed: it ran `dotnet new` and `dotnet build`
outside the gate, needed NuGet over the network and wrote outside `$V13/selftest`). RB-3 takes one separately
specified smoke, after the self-test passes and before RB-4, and only through the gate:
- **Launch**: by hand, `bash $V13/scripts/run-v13.sh smoke-1 -- bash $V13/scripts/wrap-v13.sh smoke-1 $S/b1/smoke-1
  bash -c '<command>'`, each script V13CHECKed first, with `gated.txt` `none`, `running-stages.txt` naming the stage and
  `live()` empty (the same between-runs conditions as a step; the out folder is confined, 1.2 item 10).
- **Command**: in a clean `git archive` of `REF_BASE` under `$BUILD/smoke-1` (made inside the command), with run-step's
  environment (`DOTNET_ROOT`, `MSBUILDDISABLENODEREUSE=1`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, `UseSharedCompilation=false`,
  `TMPDIR=$BUILD/smoke-1/.tmp`, created inside the command as run-step creates its `$BUILD/.tmp-<label>`, so dotnet,
  MSBuild and NuGet write no scratch under `/tmp`, and the clean `TZ=UTC`/`LANG`/`LC_*`/`BROILER_*` environment): `dotnet --version`, then `dotnet build
  Broiler.JS/Broiler.JavaScript -c Release -nologo --disable-build-servers`, then `dotnet build-server shutdown`; package
  restore uses whatever source RB-4's builds use (no new host). [v13 fixer:] run-step's environment is now
  `lib-v13.sh` `dotnet_env` (1.2 item 4), which adds `DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1` and
  `NUGET_SCRATCH=<TMPDIR>/NuGetScratch` and puts `TMPDIR` at `$BUILD/.tmp-<label>`; a smoke taken after this fix runs
  each dotnet command as `bash $V13/scripts/lib-v13.sh dotnet-env <label> dotnet ...` (the same function, since v13
  fix 2 also its `env -i` allowlist, so no token or credential of the session reaches the smoke's dotnet; folder
  `$BUILD/.tmp-<label>`, the one `run-v13.sh`'s stop-servers then uses), or writes the same assignments out in its
  command line. `run-v13.sh`'s stop-servers after the smoke runs in that environment too (4.2). **Writes outside
  `$BUILD` that the restore itself makes** are recorded, not refused: the package folder `/root/.nuget/packages`, NuGet's
  `http-cache` and `Migrations` under `/root/.local/share/NuGet`, and `/root/.nuget/NuGet/NuGet.Config`; the network
  is the restore's source only (smoke-1: nuget.org through the session's proxy). Output: the three commands' logs and rcs in
  `$S/b1/smoke-1`, hashed by wrap; then `cleanup-v13.sh`.
- **Reading**: rc 0 and an sdk version recorded; any other result stops before RB-4 and is brought to the session (a
  machine fault, not a comparison). It compares nothing and decides no step. Its command line, the `TMPDIR` setting
  included, is written into the stage's notes and cont-listed before it runs.
- **smoke-1's record** [v13 fixer]: smoke-1 (RB-3, 16:17-16:19Z, rc 0, sdk 10.0.405) was taken with the v13 list
  `f47884eb`, whose `run-v13.sh` ran stop-servers in the session's environment; its writes outside `$BUILD`
  (`/root/.cache/deviceid`, `/root/.dotnet/{MachineId.v1,10.0.405_MachineId,10.0.405_IsDockerContainer}.dotnetUserLevelCache`,
  four `/root/.dotnet/TelemetryStorageService/20261211161905_*.trn` files the session deleted, `/tmp/NuGetScratchroot`)
  are the session's to record. Whether smoke-1 stands for the fixed list or is taken again is the session's decision
  (the smoke's own command is unchanged by this fix; its stop-servers is what changed).

---

## 8. What cannot be recovered, and what the session decides [S] [NEW v13]

Lost with v12 and not stated by any merged or surviving text, decided here for the session to record (each a procedure
choice of the session's own scripts that compares nothing new, or makes a check stricter):

| # | Point | v13 decision | Not taken |
|---|---|---|---|
| N-1 | Every script body (launcher, run.sh's gate, run-step, check-step, mk-tree, commit-candidate, cleanup, helpers) | written anew from sections 1-7, the VM window scripts as references | reusing the VM scripts unreviewed (they are not SJL-15.5's, REPLAN §10 point 3) |
| N-2 | Lock path and gate | `$LOGS/gate.lock`, gate as 4.2 (VM-REF's load1 ≤ 1.00, 10-s polls); the machine's only gated lock by answer 91a | `/dev/shm/s2-gate.lock` of window 2's lost `run.sh` (that holder is gone) |
| N-3 | Exit codes 87/88/90/91 | meanings of 4.7 | guessing v12's meanings |
| N-4 | Step b's `--dump` | one run, `--order manifest` (the classifier's `d1`) | the three determinism runs of `sjl-12-001` part D (not named by "its `--dump`") |
| N-5 | Build commands, test filters, line forms | 1.2, 2.3-2.7, 2.1 | - |
| N-6 | `CONSUMPTION_MIB` | 1600 until RB-4, then measured × 1.25 (4.6) | 1232 |
| N-7 | Reference labels | `d` (no `d1`/`d2`) | `d1` with no `d2` |
| N-8 | "The e-step 35c warnings reference" (a v13 note whose text is lost, TRANSCRIPT L183) | read as: at the e steps a test verdict move is a list STOP, a runner failure (an `infrastructure` result included) takes the 35c rerun (B-1c2r departure 5, verified correct by its verifier); build warnings are recorded per step (`build-warnings.txt`); **answered for warnings by 92a** ("reading (o)'s warning stop applies from commit 1"): from commit 1 a warning the reference's same step lacks stops the step (1.2 item 4, N-27); devcheck counts them in the development checks | warning changes as NOTE lines (92a's words make them a stop) |
| N-9 | Terser | installed once (`npm ci` from 783e5759's lock) into `$S/tools/terser`, its tree digest recorded at RB-3 and checked by `--pin-check` before every e step | installing per step (version drift risk), any other version |
| N-10 | `B1_LABEL`, `B1_PROBES` | as 1.3 | - |
| N-11 | Step-c rerun inside the same lock | 2.5 item 1 | a second launch with a kept build |
| N-12 | Non-timing step-c failure | 35c: rerun once, then stop to the owner (2.5 item 4) | continuing on a passing rerun (90a names the timing test only) |
| N-13 | RB-4 retake | the verifier retakes each reference step (section 3) | read-only verification |
| N-14 | 73b | not implemented (text lost) | implementing a removal rule from a name |
| N-15 | commit-candidate | fast-forward to the gated object (5.4) | `git commit -F` making a second object |
| N-16 | Which codes the part C classifier reads | each entry by its own request's codes: two `classify_c.py` runs per base (2.4) | one run with the P codes for both entries |
| N-17 | PR-155-27's recovery order | 4.6's order, between runs, printed by `cleanup-v13.sh --plan` | removing anything under `$S` automatically |
| N-18 | A build that passed only at its 35c second build | recorded (`BUILD-35C`) and a stop to the owner, rc 6 (35c: "recorded and brought to the owner before judgement", PR-W2-16) | continuing on the second build silently |
| N-19 | 90a's scope per commit | the commit folder's hashed `commit-id.txt` (1.2 item 7) | a free launch variable |
| N-20 | The work branch's base and commit 2's merge | answered 97a: `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `merge-v13.sh` (5.8): index-free union tree, docs-only checks, path guard over main's paths, no gated step, fast-forward, backup after | `git merge --no-ff` in the worktree; a gated step on the merge |
| N-22 | Output confinement | every output argument under `$S/b1`, `$REF`, `$REF-verify` or `$V13/selftest`, realpath-checked (1.2 item 10) | trusting the argument |
| N-21 | Step e's failure messages | recorded as INFO, never compared (2.7) | a STOP by default with a session switch (the draft) |
| N-23 | Docs-only commits between a step's commit and its previous gated commit (97a's merge and R1) | `docs_hops`: for 3a and 3b only (`DOCS_HOP_IDS`, 87a's order), first parents, each docs-only and touching no step input (`STEP_INPUT_PATHS`), a merge only the recorded one, at most 3, each logged (1.2 item 8) [narrowed by RB-1b's fixer] *(2026-12-15, v13 fix 10, answer 130a: and for 3c over at most one docs-only commit, never a merge (R3 over 3b), `DOCS_HOP_ONE_IDS` in `lib-v13.sh`; self-test 19r)* | requiring every commit (the merge, R1) to be gated before 3a can be compared (the merge takes no gated step by 97a's question); a docs-only commit anywhere in the chain (wider than 87a's merge, R1, R2); a docs-only commit that moves what a step reads from its tree; *(130a)* `DOCS_HOP_IDS="3a 3b 3c"` with a per-id hop count in `config-v13.sh` (an edit of the configuration file; a table for one id); 3c under `DOCS_HOPS_MAX` (three hops, wider than 130a's one) |
| N-24 | 93a's list form and where it is read | a 7-column one-row list (design 9.1's five plus commit and message), checked exactly, its message exactly `STEPC_ADMIT_MSG` (EE0075's text, the SyntaxError's own; 2.5 item 6), read by `check-step-v13.py` and `run-step-v13.sh`, not by `mk-admit-v13.py` | the 5-column row in `admit-v13.tsv` (it cannot say "commit 1 only" or "a SyntaxError"); `glob:*SyntaxError*` (no trx message holds the word) |
| N-25 | The 12-08 file "before the merge" | ancestry (not containing `MERGE_MAIN`) and the commit's id among `MERGE_BEFORE_IDS` (1.2 item 5) | ancestry alone (a 3a made without the merge would pass) |
| N-26 | A B-1 probe row with no manifest reading under 99a | a STOP (2.6 item 3) | ignoring it (it would be read against nothing) |
| N-27 | Reading (o)'s warning stop under 92a [RB-1b fixer] | from commit 1, every step label: a warning the reference's same step lacks, keyed without its line and column, a STOP (rc 10) after the step's check, before step c's timing rule (1.2 item 4) | warnings recorded only (contradicts 92a); keying with the line (a moved line would stop); a required CLEAN devcheck as the only enforcement (procedural, not checked by run-step) |
| N-28 | A B-1 probe DIFF at the reference run [RB-1b fixer; the session's reading of 99a] | recorded (`REFDIFF`, `FLAG`), not a STOP; brought to the owner before RB-5 (2.6 item 3, 3) | a STOP at RB-4 (the probes built to DIFF there, of V046's kind, would stop the reference); reading nothing at the reference (a DIFF first seen at commit 1) |
| N-29 | 93a's message condition [RB-1b fixer] | `STEPC_ADMIT_MSG` = EE0075's text, read from code at 783e5759 (2.5 item 6) | `glob:*SyntaxError*` (the trx message never holds the word, so 93a's admission would never apply); reading the error's name from the stack (not in the trx's message, and the frames below the throw are not in a CLR stack) |
| N-31 | A test key holding several trx results (xunit theory cases whose cut display names are equal) [v13 fix 4] | the key passes when every result passed; two takings compare the outcome multiset (a sorted list); keys compared escaped (2.1, 2.5, 3) | exactly `['Passed']` as the only pass (RB-4's 45 false REFSTOPs); the document-order list; one key per result |
| N-32 | Where the codes aid is built [v13 fix 4] | outside the archived tree, `$BUILD/.aid-<label>/codes-aid`, with no MSBuild, NuGet or SDK parent file from its folder up to `/` (2.4) | inside the tree (`NU1015`, RB-4's ref-b rc 5); building it in the tree with MSBuild's imports switched off by property (the aid's header names a build outside any tree) |
| N-33 | Answer 105a's per-probe reading [v13 fix 5] | a dated list (`B1REF_LIST`) of probe, commit range and `reference`/`manifest`, read at a commit's step d by commit id in `B1REF_COMMIT_ORDER`; a listed probe in a `reference` range compared with the reference folder's `rows.tsv` answer, a move a STOP; outside it 99a; the reference run as N-28; prestart refusing a commit's launch and run-step a commit's step d while the list is missing, unlisted, not of its form, or (step d) not recorded by the first launch of a commit; only `B1REF_PROBES` (105a's two) may take a `reference` row (2.6 item 3, 4.4); from commit 3e [v13 fix 12, answer 140a] answer 140a's list (`lib-v13.sh`, pinned) in place of `B1REF_LIST`, ff2-arrow-destructured read against its manifest from 3e, its own proof in a recorded cont list by the first launch of a commit after 3d (`b1ref_ext_check`), config's list and its proof unchanged; check-step (unchanged) writes "answer 105a's list reads it ..." in its INFO and STOP lines for whichever list it is given, and the `file:line` it names is the list read (`b1probe-ref-2026-12-16-140a.tsv:<line>` from 3e) [close of v13 fix 12] | comparing with the first taking's answers as written in the dated text (the reference is retaken whole, reading (xxii)); a row per commit id (a later id would need a new list); editing the manifest's expected answers (89a: hashed before any run); reading the list at the reference |
| N-34 | Answer 105a beyond step d [v13 fix 6] | the development checks read `B1REF_LIST` as step d does (devcheck `--b1ref-list ... --commit-id --ref "$REF/d"`, check-step's two functions copied text for text); `check-ref-v13.py facts` compares the retaken `$REF/d`'s two answers with `B1REF_RECORDED` (`REF105A-DIFF`, rc 10: to the session, then the owner, before commit 1); `facts`/`retake` refuse any `--ref`/`--verify` but the real `$S/ref`/`$S/ref-verify` or a self-test folder; the dated text corrected at a new path, the list unmoved (5.1, 3, 2.6 item 3); from commit 3e [v13 fix 12] devcheck given the list `lib-v13.sh b1ref-list-for <id>` names (answer 140a's) | devcheck requiring every probe MATCH (a certain DEVSTOP at commit 1, contradicting 105a's "at every commit"); a session reading in place of a script; devcheck importing check-step at run time (a second script outside its V13CHECK); comparing the retaken answers by hand only (README R-31's paper guard); a new companion list with a `recorded` column (check-step's reader and the listed list would change) |
| N-35 | The answer form of a listed engine-vector move [v13 fix 7, answer 111a] | `glob:match (divergence no longer holds)\|*`, the text `VectorRun.Report` writes at 783e5759 for a match of a vector carrying a `divergence.<engine>` field (every listed vector reads `classified-divergence` at the reference, so carries one); the 37 rows only, regenerated by `mk-admit-v13.py` (2.6 item 1) | `glob:match\|*` (no real row matches it: RB-5a-1r's 32 STOPs); `glob:match*` (would also admit a plain match, a form the writer never gives these vectors); admitting the 32 by row in a dated text (answer 111a's alternative not taken) |
| N-36 | Commit 3a's 29 snippet moves [v13 fix 8, answer 125a; row written at v13 fix 10] | 29 `d\|snippet` rows in the admission table from 125a's dated text (pinned in `mk-admit-v13.py`), `exact:` at the reference's answer and at 3a's observed output, no commit id; the commit's allow file stays its scope (98a) (2.1, 2.6) | the 93a/105a dated-list reader (a check-step option, run-step and config changes); a glob or a second output (an answer nobody has seen) |
| N-37 | Commit 3b's 4 snippet moves [v13 fix 9, answer 129a; row written at v13 fix 10] | 4 rows the same way from 129a's dated text, after 125a's; a key in both texts refused (2.1, 2.6) | the dated-list reader; one shared reader replacing `dated_125a()`; a line-number-free form of 3b-17's answer |
| N-38 | Commit 3c's timing-only step-c stop, continued [v13 fix 11, answer 136a, ruling (lxxvii); 2026-12-15] | `lib-v13.sh` `STEPC_OWNER_IDS="3c"` and the owner record `stepc-owner.txt` (four TAB lines, byte-equal to `stepc_owner_expect`, listed by step d's first launch), read by `commit-candidate-v13.sh` for `c -> c-35c`; on that route steps a-c may name the list fix 11 superseded (`STEPC_OWNER_PRIOR_LIST`); run-step unchanged (2.2, 2.5 item 3, 5.4) | a retake folder `b1/c3c-r` (all seven steps again; a new timing taking could fail again); `STEPC_90A_COMMITS` widened to 3c in `config-v13.sh` (an owner question and a config edit; 136a does not widen 90a); a run-step gate holding d until the record is filed (v13 never held d after c) *(2026-12-16, v13 fix 13, answer 147a: now one row of the per-commit owner table, N-40)* |
| N-39 | Commit 3e's admission [v13 fix 12, answers 140a and 141a; 2026-12-16] | six `d\|snippet` rows in the admission table from the dated text `docs/admit-3e-140a-141a-2026-12-16.md` (pinned in `mk-admit-v13.py`, `dated_140a()`), `exact:` at the reference's answer and node's, no commit id (3e's allow file is their scope, 98a); 3b-17's return to the reference needs no row (`ref_ok`); answer 140a's list held in `lib-v13.sh` (`B1REF_EXT_*`), read in place of config's `B1REF_LIST` from 3e under its own proof, run-step's step-d block checking both (2.1, 2.6 item 3, 5.1) | editing `config-v13.sh`'s `B1REF_LIST` (a config edit; owner-reserved); a list of the two ff2 rows alone (a reader of two lists in check-step and devcheck); commit-scoped admission rows (rulings (lv) R-1, (lxviii)(4)); prestart also checking the new list |
| N-40 | Commit 3e's timing-only step-c stop, continued; the owner route per commit [v13 fix 13, answer 147a, ruling (lxxxviii); 2026-12-16] | `lib-v13.sh`'s per-commit owner table, one `stepc_owner_row <id> <answer> <dated text> <pin> <prior list> <fix> <ruling>` per commit: 3c (136a, fix 11's values, unchanged in effect) and 3e (147a, `docs/stepc-owner-147a-2026-12-16.md`, prior list `ce7bddb5`); `stepc_owner` reads the id's row and refuses a record naming another answer by its own branch; commit-candidate's carry and step-c line read the commit's own row; ids outside the table (3d, 3f, 3g) keep 90a's end; run-step and `config-v13.sh` unchanged (2.2, 2.5 item 3, 5.4) | a second constant `STEPC_OWNER_IDS_147A` beside the first (two parallel routes, each check written twice); a retake folder `b1/c3e-r` (all seven steps again; a new timing taking could fail again); widening to 3f and 3g (147a is 3e only); a wrong answer caught by the byte compare alone (read as other figures) |
| N-41 | Commit 4 over R4; the B-1 order past 3g; an unresolvable base or start line [v13 fix 14, answers 160a, 161a, 162a, ruling (civ); 2026-12-17] | `lib-v13.sh` only: `DOCS_HOP_ONE_IDS="3c 4"` (4 over one docs-only commit, never a merge, no step input; by id and count); `B1REF_COMMIT_ORDER_161A` (config's 12 ids then 4 to 11) set over config's unchanged constant at lib's load when it is exactly those 12 ids, `b1ref-order` printing it, `to-commit *` = 11, commits 4 to 11 on 3e's route; `b1ref_ext_first` refusing an unresolvable base or start line by name (1.2 item 8, 2.6 item 3) | a config edit under a named exception (161a's option 2); one hop for every later commit (160a's option 2); a warning in place of the refusal (162a's option 2); a second lib order read beside config's at each site (run-step and prestart edits) |
| N-42 | Commit 4 split into 4a-4d; one hop for 4a and for 5 to 11; step c's owner rows for 4a-4d; the diagnosis switch [v13 fix 15, answers 165a, 169a, 170a, ruling (cvii); 2026-12-18] | `lib-v13.sh` only: `B1REF_COMMIT_ORDER_165A` (config's 12 ids then 4a 4b 4c 4d 5 to 11) set over config's unchanged constant, 4 refused; `DOCS_HOP_ONE_IDS="3c 4a 5 6 7 8 9 10 11"` with `DOCS_HOP_ONE_ANSWER_OF` (130a, 160a, 169a), read with a default text; `stepc_owner_row` 4a-4d (170a, prior list `-`); `BROILER_JS_SHARED_JOIN` left to `dotnet_env`'s and `clean_env`'s `env -i` allowlists, proved by self-test 2m and 16a5 (1.2 items 4 and 8, 2.5 item 3, 2.6 item 3) | `NOT_MADE_IDS` gaining 4 (a config edit; its refusal text names 92a); a run-step refusal or a `clean_env` drop of the switch (nothing reaches the compiler to drop); a prior list naming the superseded list `fc9c0684` (no 4a step can be taken under it); a per-id hop table in config |
| N-43 | A prior list `-` held empty [close of v13 fix 15, answer 170a, ruling (cvii); 2026-12-18] | `lib-v13.sh` `stepc_owner_row` holds a 5th field `-` as an empty `STEPC_OWNER_PRIOR_LIST_OF` value, so `commit-candidate-v13.sh`'s carry test is false for 4a-4d and no `env.txt` line, `B1_LIST_SHA256=-` included, is carried (self-test 9z0, 9z11; 2.5 item 3) | rows naming an empty field (the 170a text says `-`); a check of the field's form in commit-candidate (unchanged) |
| N-30 | RB-4's inputs checked before the lock [RB-1b fixer] | prestart refuses a reference launch (label `ref-*`) unless `B1_PROBES`, `B1_SNIPPETS` (and `B1_DEV_SNIPPETS`) and 93a's list are hashed and of their form (4.4) | the after-the-fact checks alone (a set listed too late fails only at step d or commit 1's step c, and can never be mended since RB-4's first HELD line stays) |

Lost and **not** decided here (they would change what a step compares, so they are the owner's): the exact e-step
subset strings if the counts do not reproduce (NEXT_Q (e-step populations)), a reference that does not reproduce the
merged answers (NEXT_Q (reference)), a test failing at the reference (NEXT_Q (reference step b or c)), a dynamic-function
probe that cannot be written (NEXT_Q (dynamic functions)), a main that moved (NEXT_Q (main moved)). Answered by the owner
and set in v13 (section 9): the previous-commit rule (98a), the gate after window 2 (91a), the B-1 probes' reading
(99a), 89a's snippets (94a), the work branch's base and commit 2's merge (97a), the K14 and dynamic-function probes
(95a), commit 1's step-c test (93a), two B-1 probes read against the reference (105a, N-33, N-34). Also lost and left out entirely: the
2026-12-09/12-10 dated lists and 79a's allow file (89a: not read), window 1's probe sets (89a), 72a's measurement
procedure (a third step-c taking only by owner answer, 2.5 item 5).

## 9. Owner questions Q-155-48 to Q-155-56: answered (91a to 99a), and what v13 now reads

The questions writer's set (`s155/questions-48/QUESTIONS.md`) was asked and answered, every question by its
recommended option, at or before 2026-12-11T10:27:57Z [RECORDS "Records after the loss", answers 91 to 99, session
record of 10:27:57Z]. RB-1b drafted Q-155-57 (B-1 probes where node v22 departs from the edition;
`rb2a/SESSION-RESPONSE-rb2a-draft.md`, not asked), so NEXT_Q is Q-155-58. The pre-answer table is in
`work/pre-rb1b/spec-v13.md`; RB-1b's in `work/pre-fix-rb1b/spec-v13.md`.

| Q | Answer | What v13 reads now | Where |
|---|---|---|---|
| Q-155-48 | 91a "v13's lock is the only lock" | `$LOGS/gate.lock` and the gate are the machine's only gated lock; PR-155-20's window-2 clauses spent | 4.2, N-2 |
| Q-155-49 | 92a "Recorded order, defects not re-made" | reading (o)'s warning stop from commit 1: a build warning the reference's same step lacks stops the step (`check-step-v13.py warnings`); 1b and 1c not made: `NOT_MADE_IDS` refused, `MERGE_BEFORE_IDS` `1 1a 2`; `STEPC_90A_COMMITS` keeps 90a's words (1b, 1c refused before it is read) [RB-1b fixer; RB-1b read "no v13 change"] | 1.2 items 4, 5, 7; 2.5 item 2; N-8, N-27 |
| Q-155-50 | 93a "Admit at 1, revise at 1a" | the dated one-row step-c list, commit 1 only, its message `STEPC_ADMIT_MSG` (EE0075's text; the session's reading); prestart checks it before RB-4's lock | 2.5 item 6, 4.4, N-24, N-29, N-30 |
| Q-155-51 | 94a "At step d as well" | `SNIPPETS_RULE=dev-and-d` | 2.6 |
| Q-155-52 | 95a "New probes, merged words only" | the `dynfn-` requirement kept; the probes are the session's, hashed before RB-4 | 2.6 item 4 |
| Q-155-53 | 96a "As drafted" | no v13 change (the path guard reads each commit's declared list) | 5.6 |
| Q-155-54 | 97a "Base 783e5759, merge after 2" | `WORK_BASE_RULE=ref-783e5759`, `MERGE_RULE=after-commit-2`, `merge-v13.sh`, the 12-08 rule, `docs_hops` (3a and 3b only, no step input touched; a merge id off its sum 91) | 0.3, 1.2 items 5 and 8, 5.8, N-20, N-23, N-25 |
| Q-155-55 | 98a "Admitted and predicted" | `PREV_RULE=admitted-and-predicted`, the allow file's form checked | 2.1, 2.2 |
| Q-155-56 | 99a "Against the manifest" | `B1PROBE_RULE=manifest`, moves recorded as INFO; at the reference a DIFF recorded (`REFDIFF`, `FLAG`), not a STOP (the session's reading); for two probes departed from by 105a (Q-155-62, v13 fix 5): `B1REF_LIST`, `B1REF_PROBES`, `B1REF_COMMIT_ORDER` | 2.6 item 3, 3, 4.4, N-26, N-28, N-33 |

Conditional questions (no number until they fire; each then takes NEXT_Q, from Q-155-58; full texts in
`QUESTIONS.md` section 6): NEXT_Q (e-step populations), NEXT_Q (reference), NEXT_Q (reference step b or c), NEXT_Q
(dynamic functions), NEXT_Q (main moved; `merge-v13.sh` refuses when `refs/heads/main` is not `MERGE_MAIN`), NEXT_Q (step
c both failing, 90a), and RB-1b's NEXT_Q (a B-1 probe that DIFFs at the reference and that no redo design moves;
`rb2a/SESSION-RESPONSE-rb2a-draft.md`). Carried unchanged by number: Q-155-7 (a move outside the list, a snippet move under 94a, a
previous-commit move not allowed under 98a, a B-1 probe DIFF under 99a), Q-155-8 (K6), Q-155-9 (a row the published model
cannot answer), Q-155-39 (DEVSTOP_Q) [REPLAN §1; RECORDS 90a].

## 10. The v13 file set (names; written at RB-1's next step, reviewed, then self-tested at RB-3)

`launch-v13.sh`, `run-v13.sh`, `wrap-v13.sh`, `prestart-v13.sh`, `lib-v13.sh` (`v13c`, `hc`, `dep`, `live`, the
constants `FLOOR_LOW=6144`, `CONSUMPTION_MIB`, `KEEP_MARGIN=300`, `SHM_FLOOR`, `PREV_RULE`, `STEPC_90A_COMMITS`),
`run-step-v13.sh`, `check-step-v13.py`, `check-ref-v13.py`, `devcheck-v13.py`, `devcmp-v13.py`, `mk-tree-v13.py`,
`commit-candidate-v13.sh`, `backup-v13.sh`, `pathguard-v13.sh`, `greps-v13.sh`, `msgcheck-v13.sh`, `archsize-v13.sh`,
`cleanup-v13.sh`, `merge-v13.sh` (5.8, answer 97a; RB-1b), `selftest-v13.sh` with `selftest/fixtures/`, and `scripts-sha256-v13.txt`. Written with three more:
`config-v13.sh`, `procs-v13.py`, `mk-admit-v13.py` (scripts/README.md); the self-test writes its fixtures at run time.
The constants `E_MESSAGE_RULE` and `CODES_ENTRY` of the reviewed draft are gone (N-21, N-16); `B1PROBE_RULE`
(Q-155-56), `GATE_STALL_S`, `DYNFN_PREFIX` and `COMMIT_ID_FILE` are added; after RB-1's verify, `SNIPPETS_RULE`,
`WORK_BASE_RULE`, `MERGE_RULE`, `MODEL_RE` (with `MODEL_FAM`), `EMAIL_RE`, `BACKUP_MSG_RE`, `V13_TMP` and
`CONFINE_ROOTS`, and the variable `B1_SNIPPETS`; by RB-1b (the answers), `MERGE_MAIN`, `MERGE_MAIN_REF`,
`MERGE_AFTER_ID`, `MERGE_BEFORE_IDS`, `MERGE_PREFIX`, `MERGE_ID_FILE`, `MERGE_DIR`, `DOCS_HOPS_MAX`, `STEPC_ADMIT_LIST`,
`STEPC_ADMIT_COMMIT` and `STEPC_ADMIT_KEY`, with `lib-v13.sh`'s `freeze_at` and `docs_hops`; by v13 fix 5 (answer 105a),
`B1REF_LIST`, `B1REF_PROBES` and `B1REF_COMMIT_ORDER`; by v13 fix 6, `B1REF_RECORDED`.
