# SESSION-RESPONSE (DRAFT), stage RB-32 of the SJL-15.5 B-1 redo: commit 4 (the expressions family on the shared tree)

**Written 2026-12-17 by the designer (the RB-32 log `b1/notes/RB-32-actions.log` from 2026-12-17T23:13:17Z, its first
line); paper only, after SJL-15.5's 3a to 3g runs were seen; not yet reviewed, not accepted.** It proposes the session
decisions RB-32's design package needs, each with its recommendation first and the alternative not taken, points to the
owner questions the design drafts (Q-155-134 to Q-155-137), and reports what bears on later stages. It records nothing
and asks nothing. Nothing was built; no dotnet, `run.sh`, gated script, launch, commit or branch move; no repository
working file was changed (read-only `git show`, `git grep`, `git rev-parse`, `git status`, `git ls-tree` at R4 `4234139b`
(code = o3g `0d446088`) and Broiler.JS `18345e2b`, with `GIT_OPTIONAL_LOCKS=0`). **What ran**: node v22.23.5 once in the
design stage (`work/design/forms-4.js` `a5056bd3` -> `forms-4-node.tsv` `1be1b294`, cwd `rb32/work/design`);
`python3 -I -B` once (`work/design/qlen.py` -> `qlen.txt`, cwd `rb32/work/design`, `B1_LIST_SHA256` exported); the
tests-and-moves reader's node and python3 runs under `rb32/work/read-tests-and-moves` (late-logged at the stage log's line
2). Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`. config-v13.sh was neither read nor hashed by
hand. The pinned test262 tar was not extracted (the reader streamed it). No model identifier and no e-mail address appears
in any package file; the message draft carries a placeholder where the trailers go.

## The package

All paths are under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb32/`. Their sums are in `MANIFEST.sha256`.

| File | What it is |
|---|---|
| `design-4.md` | commit 4's design in design-3g's section form (0-14; 14 left for the fixer) |
| `allow-prev-4.draft.tsv` | the allow draft under 98a against 3g: header only (no predicted move), not filed |
| `SESSION-RESPONSE-rb32-draft.md` | this text |
| `work/design/` | `forms-4.js` and `forms-4-node.tsv` (25 forms at the bridge's normalisations and the model/lowering disagreement places: the answers commit 4 must not change); `qlen.py` and `qlen.txt` (the owner-question limits) |
| `work/read-tests-and-moves/` | the tests-and-moves reader's scratch as it left it (nine files; sums in the stage log's line 2) |

No `snippets-4/` (design 7.1: no snippet is needed or drafted).

## Session decisions (recommendation first; alternative not taken)

1. **Scope** (design 1, 2): commit 4 owes the expressions family's share of SC1's "4-9 (lowering on the shared tree)"
   and of RS1's "4-9 (storage stays the lowering's)", read under reading (u) for all 29 rows; no other row's field 5
   reaches 4. *Alternative*: read SC1's "4-9" at 4 as offset-keyed facts only (no tree move); that is a narrower reading
   of field 5 and is put to the owner as Q-155-134 option 3, not decided.
2. **Form** (design 3.0, Q-155-134): **ask now; recommend the split into 4a-4d** (the pairing with names, literals and
   templates; operators and assignment; members, calls, new, chains and tagged templates; array and object literals),
   each gated against the one before, one records commit after 4d, a v13 fix in fix 14's form first. *Alternative*: one
   commit as 164a (same design, same predictions, no v13 change). The design is valid either way.
3. **The pairing** (design 3.1): an ordered pairing of the library's nodes with the bridged nodes in the bridge's build
   order, before the for-loop pass, in two identity maps outside every bridged node; leaf anchors; the whole compile falls
   back on any difference. *Alternatives not taken*: a span key (would pair a rebuilt node with its original, the 3g A1
   mechanism); a pairing made by the bridge (outside the compiler folder, 83a).
4. **The fallback** (design 3.2): the bridged expression visitors stay whole; each ported override gains one entry line;
   `SharedLowers` is a pure function of the library node, so a boundary child goes back to the bridged body without a
   loop. *Alternative*: rewrite the bridged bodies as shims over the ports (impossible for nodes with no library node).
5. **Rule H** (design 3.1 step 4): every expression in a `for` head stays bridged until commit 5. *Alternative*: a rename
   overlay over the library nodes (the pass also mutates head patterns in place).
6. **The family boundaries** (design 2, 3.2): the direct-eval call branch to 8; super calls, function, arrow and class
   expressions, object-literal methods to 6 (the frontier, by partner); `import()` and `import.meta` to 7; numeric
   speculation read by partner (9); the destructuring engine for a pattern target by partner (5/6).
7. **The library's expression nodes stay reachable past the constructor** (R-4-3), because deferred bodies compile later;
   FastCompiler.cs L102's statement is restated in the field comment. The model stays a local and is dropped as today.
   *Alternative*: re-parse for each deferred body (a cost and a new failure mode).
8. **The library dispatcher's stack guard** is a thread-static `StackSegment` (design 3.2, risk 4). *Alternative*: one
   guard for both paths (the bridged one is private in the Ast library, 83a).
9. **Public surface unchanged** (design 3.0): every protected override keeps its signature; no `docs/public-api.md` row.
   *Alternative*: retype the overrides to library nodes now (exposes the library's namespace on a public class).
10. **The pairing check** (design 7.3): an off-by-default switch `SharedJoin.Checking` makes a dropped pairing throw, for
    the diag run only; off in every gated step. *Alternative*: no check (R-4-4 unmeasured until 10).
11. **Placements** (design 5.1, Q-155-135, ask now): 3d's collectors, the pass's lists and the statement pushes to 5,
    the class and FunctionName pushes to 6; the copy-out's blocking test to 5; the instruments' by-name lookup to 9;
    R-3e-9's family to 6; the double compile to 9, the shadow's missing clear to 8, the comment nits to 120a's cleanup;
    the class-kind parameters to 6; 3d-06 to 5, 3e-09 to 8. Commit 4 takes none. *Alternative*: fix the nits at 4
    (Q-155-135 option 2).
12. **No snippet, no B-1 probe** (design 7, 8); the 25 forms and the reader's 18 are oracle evidence only. A new input is
    Q-155-136 option 3 (not recommended).
13. **Allow file**: header-only draft; `A3_ALLOW` unset (3d's and 3g's precedent). *Alternative*: file the header-only
    copy.
14. **Step c** (design 6): no leniency; Q-155-137 pre-drafted in Q-155-127's form, on-stop form recommended for one
    commit; **under Q-155-134 option 1, ask Q-155-137's up-front form with it** (four takings: a stop about 4 in 5).
15. **Budgets** (ruling (cv)): compile <=6, dev <=3, **diag 0** (one run per commit, or per lettered commit, only if
    Q-155-136 is granted), **modules 0**. Under the split, the same budgets per lettered commit.
16. **Departures** (stage log): the designer's one refused Artifact publish attempt of `design-4.md` (nothing published,
    recorded at the time); the three readers' slips, late-logged at lines 3-5. Accept with no retake (recommended).
17. **Reader corrections** (design finding 2): the model is a constructor local, not kept; the library's tree id differs
    between two readers and is not relied on.

## Owner questions drafted (design 12)

| Number | Header | Ask when | Blocks |
|---|---|---|---|
| Q-155-134 | `4 form` | now | commit 4's candidate (option 1: a v13 fix first) |
| Q-155-135 | `4 placements` | now | the next records commit's wording (option 2 adds to the candidate) |
| Q-155-136 | `4 diag` | before candidate | commit 4's first gated step (option 1) |
| Q-155-137 | `4 step c` | on stop (up-front form with Q-155-134 under its option 1) | 4's step d |

NEXT_Q after these: **Q-155-138**; Q-155-106 reserved.

## What bears on later stages

- **The stage's own records** (fix 14 next_facts; (cv)): the first cont batch is the stage fixer's or closer's: the fix-14
  verifier's write `v13/work/fix14-verify-q1.txt` (`e2e0a44c`) and slips by lib dep, `v13-fix14-actions.log` (`5caa883a`),
  `v13-fix14-backup/`, a dated copy of `b1/notes/plan.md` `321b3c0d`, `fix14-wf-output.md`; then this package and
  `RB-32-actions.log`. The S-7 copy of `running-stages.txt` (`d67202da`, `none 2026-12-17T22:44:57Z`) before any rewrite.
- **A keep bundle before any ref-writing stage** ((cv)): `6c3c48ac`, `b0717087`, `c51323ad`, `f1460ed0` reachable; no gc,
  no prune.
- **The next records commit** (after 4, or after 4d): RB-31 SI-1's README corrections in place; R-4-1..R-4-8; the answers
  to Q-155-134..Q-155-137; 5.1's placements.
- **Commit 5's planning** settles whether 5 may stand over that records commit (160a is 4's alone).
- **The first-stage checks for 4** (design 9.1): export `fc9c0684`; `commit-id.txt` before the first step; `lib docs_hops
  WT R4 o3g 4` rc 0; `lib b1ref-ext-check 4` after the first launch; devcheck with `--b1ref-list`, `--b1ref-order`,
  `--commit-id 4`. Under the split, after the v13 fix, with the lettered ids.
