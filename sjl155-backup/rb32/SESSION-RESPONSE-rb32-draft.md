# SESSION-RESPONSE (DRAFT), stage RB-32 of the SJL-15.5 B-1 redo: commit 4 (the expressions family on the shared tree)

**Written 2026-12-17 by the designer and revised 2026-12-18 by the stage's fixer and closer after four review lenses
(the RB-32 log `b1/notes/RB-32-actions.log`; design-4.md section 14 lists every finding and its outcome); paper only,
after SJL-15.5's 3a to 3g runs were seen; reviewed and fixed, not yet accepted.** It proposes the session decisions
RB-32's design package needs, each with its recommendation first and the alternative not taken, points to the owner
questions the design drafts (Q-155-134 to Q-155-139), and reports what bears on later stages. It records nothing and asks
nothing. Nothing was built; no dotnet, `run.sh`, gated script, launch, commit or branch move; no repository working file
was changed (read-only `git show`, `git grep`, `git rev-parse`, `git status`, `git ls-tree` at R4 `4234139b` (code = o3g
`0d446088`) and Broiler.JS `18345e2b`, with `GIT_OPTIONAL_LOCKS=0`).

**What ran** (fix R-7): node v22.23.5 in the design stage (`work/design/forms-4.js` `a5056bd3` -> `forms-4-node.tsv`
`1be1b294`, cwd `rb32/work/design`) and at review (`work/design/forms-4-review.js` `5e338d48` -> `forms-4-review-node.tsv`
`e9aefbb9`, same cwd); `python3 -I -B` for `work/design/qlen.py` three times (cwd `rb32/work/design`, `B1_LIST_SHA256`
exported: 23:29:14Z, 23:30:33Z and at review into `qlen.txt`); one `python3 -I -B -c` at about 23:30:09Z with cwd outside
`rb32/work` and no export, which corrected four bridge line citations (a DEPARTURE); at review one `python3 -I -B`
splice (`work/fix/splice.py`, cwd `rb32/work/fix`, exported); the tests-and-moves reader's node and python3 runs under
`rb32/work/read-tests-and-moves` (and one `python3 -I -B -c` with cwd `/home/user`, a late DEPARTURE); the lenses' node and
python3 runs under `rb32/work/review-*`. Nothing was written into `s155/b1/inputs`, `s155/b1probes` or `s155/v13`
(the fixer and closer wrote only lib-made lines to `actions-v13.log` and the cont list, and `b1/notes` records).
config-v13.sh was neither read nor hashed by hand. The pinned test262 tar was not extracted (two readers streamed it).
No model identifier and no e-mail address appears in any package file; the message draft carries a placeholder where the
trailers go.

## The package

All paths are under `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb32/`. Their sums are in `MANIFEST.sha256`.

| File | What it is |
|---|---|
| `design-4.md` | commit 4's design in design-3g's section form (0-14; 14 the changes at review) |
| `allow-prev-4.draft.tsv` | the allow draft under 98a against 3g: header only (no predicted move), not filed |
| `SESSION-RESPONSE-rb32-draft.md` | this text |
| `work/design/` | `forms-4.js`, `forms-4-node.tsv` (25 forms); `forms-4-review.js`, `forms-4-review-node.tsv` (15 forms added at review: M1-M7, R1-R4); `qlen.py`, `qlen.txt` (the owner-question limits) |
| `work/fix/` | the fixer's `tail-12-14.md` (sections 12-14 as spliced) and `splice.py` |
| `work/pre-fix-rb32/` | the package as the designer left it (design `1a9b8e3c`) |
| `work/read-tests-and-moves/`, `work/review-*/` | the tests-and-moves reader's and three lenses' scratch, as they left it |

No `snippets-4/` (design 7.1: no snippet is needed or drafted).

## Session decisions (recommendation first; alternative not taken)

1. **Scope** (design 0, 1, 2): commit 4 owes the expressions family's share of SC1's "4-9 (lowering on the shared tree)"
   and of RS1's "4-9 (storage stays the lowering's)", with field 5 read for all 29 rows. Reading (u) is recorded "for
   commits 3c-3g"; its use for 4 rests on 164a and the RB-32 brief, and the literal reading of "4-9" was made after runs
   were seen, so the owner confirms it through Q-155-134. *Alternative*: read SC1's "4-9" narrowly, so that 4 keeps the
   bridged visitors and only adds the pairing (Q-155-134 option 3; one wording, fix R-11d).
2. **Form** (design 3.0, Q-155-134): **ask now; recommend the split into 4a-4d**, this reviewed design serving all four,
   each part its own candidate and seven gated steps against the one before, compile <=6 and dev <=3 each, one records
   commit after 4d, a v13 fix before 4a's candidate stage. *Alternative*: one commit as 164a (a development-budget stop
   is likely at this size: 3a used all 3 checks for 1,239 lines).
3. **The pairing** (design 3.1, rewritten at review): an ordered pairing in the bridge's own build order, builder by
   builder (the shorthand, rest, AssignmentPattern, elision, decorator, StaticBlock and specifier rules mirrored), the
   bridged walk in `ForLoopPreparation.Preparer`'s form, before the for-loop pass, in two identity maps outside every
   bridged node, filled with `TryAdd`; the whole compile falls back on any difference. *Alternatives not taken*: a span
   key (would pair a rebuilt node with its original); a pairing made by the bridge (outside the compiler folder, 83a).
4. **The fallback** (design 3.2): the bridged expression visitors stay whole; each ported override gains one entry line;
   `SharedLowers` is a pure function of the library node; no port calls `Visit(PartnerOf(self))`. *Alternative*: rewrite
   the bridged bodies as shims over the ports (impossible for nodes with no library node).
5. **Rule H** (design 3.1 step 4): every expression in a `for` head stays bridged until 5 if 5 ports the pass, else 10.
   *Alternative*: a rename overlay over the library nodes (the pass also mutates head patterns in place).
6. **The family boundaries** (design 2, 3.2): the direct-eval call branch to 8; super calls, function, arrow and class
   expressions, object-literal methods to 6 (the frontier, by partner); `import()` and `import.meta` to 7; numeric
   speculation read by partner (9); the destructuring engine for a pattern target by partner (5/6).
7. **The library's expression nodes stay reachable past the constructor** (R-4-3), because deferred bodies compile later;
   FastCompiler.cs L102's statement is restated in the field comment. *Alternative*: re-parse for each deferred body.
8. **The stack guard** (design 3.2, rewritten at review): the library path has no guard of its own; every child is
   entered through its partner, so the bridged base's guard alone segments. *Alternatives not taken*: a thread-static
   library guard (withdrawn: it let the bridged anchor span two stacks); one shared guard (private in the Ast library, 83a).
9. **Type tests through `BridgedView`** (design 3.2, added at review): every type, operator or flag test on a child sees
   through parentheses and the bridge's merged classes, as o3g's bridged tests do. *Alternative*: test the library node
   directly (would answer `""` or throw where o3g names or reads).
10. **Templates** (design 3.5, rewritten at review): the tagged template's raw text from the source text with o3g's exact
    trims, never `TemplateElement.Raw`; the strings object keyed by the first element's offset. *Alternative*: `Raw`
    (moves every answer after a leading `}` toward the specification: Q-155-138).
11. **Public surface unchanged** (design 3.0). *Alternative*: retype the overrides to library nodes now.
12. **The diagnosis switch** (design 7.3): `SharedJoin.Mode` (`BROILER_JS_SHARED_JOIN`), unset in every gated step;
    `check` makes a dropped pairing throw; `off` keeps every expression on the bridged bodies, the forms' baseline.
    *Alternatives*: no switch (R-4-4 unmeasured until 10); an o3g rebuild for a baseline (a second build).
13. **Placements** (design 5.1, Q-155-135, ask now): as drafted there, with 3g's Recorded leftovers (to 9; the two stale
    comments to 120a's cleanup, unchanged at 4) and 3f's two items outside the compiler folder left the owner's (83a).
    *Alternative*: fix the nits at 4 (Q-155-135 option 2).
14. **No snippet, no B-1 probe** (design 7, 8); the 58 forms are oracle evidence only: the specification's answers, o3g's
    not recorded, backing no step prediction. A new input is Q-155-136 option 3 (not recommended).
15. **Allow file**: header-only draft; `A3_ALLOW` unset (3d's and 3g's precedent). *Alternative*: file the header-only
    copy.
16. **Step c** (design 6): no leniency; Q-155-137 pre-drafted in Q-155-127's form, on-stop form recommended for one
    commit; **under Q-155-134 option 1, ask Q-155-137's up-front form with it** (four takings: a stop about 4 in 5).
17. **Budgets** (ruling (cv)): compile <=6, dev <=3, **diag 0** (one run per commit, or per lettered commit, only if
    Q-155-136 is granted), **modules 0**. Per lettered commit under the split only as Q-155-134's answer ratifies.
18. **The v13 fix under the split** (design 8, 10): before 4a's candidate stage (its D1 devcheck), not only before its
    gated steps: the order `... 3g 4a 4b 4c 4d 5 ...`, the hop moved from 4 to 4a (160a), self-test cases, a dated text,
    a new list and MANIFEST; with Q-155-137's up-front form and Q-155-139 if asked together.
19. **Departures** (stage log; actions-v13.log L43979-L44006 and later own lines): the fix-14 verifier's slips with its
    read-only-role write (cont-listed, not removed); the designer's refused Artifact publish attempt, its `python3 -c`
    outside `rb32/work` and its backquote slip; the three readers' and four lenses' slips; the fixer and closer's own.
    Accept with no retake (recommended).
20. **Reader corrections** (design finding 2): the model is a constructor local, not kept; the library's tree id
    differs between two readers and is not relied on.

## Owner questions drafted (design 12)

| Number | Header | Ask when | Blocks |
|---|---|---|---|
| Q-155-134 | `4 form` | now | commit 4's candidate (option 1: a v13 fix before 4a's candidate stage) |
| Q-155-135 | `4 placements` | now | the next records commit's wording (option 2 adds to the candidate) |
| Q-155-136 | `4 diag` | before candidate | commit 4's first gated step (option 1) |
| Q-155-137 | `4 step c` | on stop (up-front form with Q-155-134 under its option 1) | 4's step d (up-front: 4a's first gated step) |
| Q-155-138 | `4 raw text` | now | the next records commit's wording (option 2: 4c's candidate and an allow row) |
| Q-155-139 | `5 docs hop` | with Q-155-134 under its option 1; else at commit 5's planning | commit 5's first gated step |

NEXT_Q after these: **Q-155-140**; Q-155-106 reserved.

## What bears on later stages

- **This stage's records**: the first cont batch is made (2026-12-17T23:58:31Z, 21 entries); the close batch lists this
  package, `RB-32-actions.log` and the report; the S-7 copies of `running-stages.txt` are made before each rewrite.
- **A keep bundle before any ref-writing stage** ((cv)): `6c3c48ac`, `b0717087`, `c51323ad`, `f1460ed0` reachable; no
  gc, no prune.
- **The next records commit** (after 4, or after 4d; none between 4a and 4d): RB-31 SI-1's README corrections in place;
  R-4-1..R-4-9; the answers to Q-155-134..Q-155-139; 5.1's placements. If Q-155-136 option 1 is not taken, it says the
  move's reach is unmeasured until 10.
- **Commit 5** needs an owner answer and a v13 hop change to stand over that records commit (Q-155-139).
- **The first-stage checks for 4** (design 9.1): export `fc9c0684`; `commit-id.txt` before the first step; `lib docs_hops
  WT R4 o3g 4` rc 0; `lib b1ref-ext-check 4` after the first launch; devcheck with `--b1ref-list`, `--b1ref-order`,
  `--commit-id 4`. Under the split, after the v13 fix, with the lettered ids (`docs_hops WT R4 o3g 4a`).
