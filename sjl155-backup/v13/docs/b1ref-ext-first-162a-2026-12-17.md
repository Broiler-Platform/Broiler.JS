# Answer 162a: an unresolvable base or start line refused by name (M-1); dated text of the v13 fix 14 close, 2026-12-17

Written at the close of v13 fix 14. Ruling (civ) asks for "dated texts quoting 160a-162a verbatim"; the fixer wrote
160a's (`docs-hop-160a-2026-12-17.md`) and 161a's (`b1ref-order-161a-2026-12-17.md`), and this one completes the set
(review finding: mechanism and records lenses). Every quoted line below is copied by program from the session's
records `sjl-rest2/common-rules-1118-reconstructed.md` (sha256 prefix 24845151), lines 1190 and 1191, and checked to
occur there. Pinned by nothing but its listing in the cont list. `lib-v13.sh` (bb902250) names none of the three dated
texts in a comment; naming them is carried to the next lib change.

## 1. The answer, verbatim

The records line opens: "- Owner answers (2026-12-17T21:51:06Z, AskUserQuestion, VERBATIM option labels):"

> 162a Q-155-131 (M-1): "Refuse unresolved base (Recommended)" - the library refuses with a named reason when a start line or the base cannot be resolved; a self-test case; no step input changes.

## 2. The ruling, verbatim

> Ruling (civ) (2026-12-17T21:51:06Z), under the standing direction and 160a-164a: next stage V13-FIX-14 in fix 13 form (lib-level route, config-v13.sh untouched; a config edit would stop and ask): (1) DOCS_HOP_ONE_IDS gains 4 (one docs-only hop over R4; never a merge; no STEP_INPUT_PATHS) per 160a; (2) a lib-held B1REF commit order extended with 4 5 6 7 8 9 10 11 per 161a, with a dated text stating what the 1 * reference and 3a * manifest rows then cover; (3) M-1: b1ref_ext_first refuses with a named reason on an unresolved start line or base per 162a; (4) no merge rules (163a); STEPC_OWNER_IDS stays 3c 3e; M-3 rides the next run-step change; dated texts quoting 160a-162a verbatim; spec and README dated notes; self-test cases (old harness and new; 3a-3g behaviour proved unchanged); new list and MANIFEST; dry reading (docs_hops WT R4 o3g 4 then passes); cont batch; report; review; close with backup; verify. Then RB-32 = commit 4 paper design. Budgets per commit: compile <=6, dev <=3, diag 0, modules 0 unless granted.

## 3. What the library does (`lib-v13.sh` bb902250, `b1ref_ext_first` and `b1ref_ext_check`)

- With `launch-events.log` present, `b1ref_ext_first` prints one named reason and returns rc 1 when:
  - the base `B1REF_EXT_BASE` (34e40da4a6091e5935650fb0a2aa585e0d5e4225) cannot be resolved in `$REPO`: "the base B1REF_EXT_BASE ... cannot be resolved
    in <repo>, so the first launch of a commit after it cannot be found (answer 162a: refused, not skipped)"; or
  - a start line read before the first launch of a commit after the base names a commit that cannot be resolved in
    `$REPO`: "launch-events.log's start line at <t> names commit=<c>, which cannot be resolved in <repo>, so ...
    (answer 162a: refused, not skipped)".
- `b1ref_ext_check <id>` with no `<UTC>` refuses with that reason ("b1ref-ext REFUSED: <reason>"), and run-step's step d
  turns the refusal into rc 91 through its existing branch. No step input changes.
- The reading of "a start line": only the start lines up to the first launch of a commit after the base are judged,
  in the log's order. A later line cannot change the limit (the first such launch is already found), so it is not
  judged. Start lines naming the base itself are passed over, as before.
- Unchanged: an absent log still means "now" (rc 0, nothing printed). With a given `<UTC>`, `b1ref_ext_check` does
  not call `b1ref_ext_first`, so the refusal applies only with no `<UTC>`.
- Not taken: a warning in place of the refusal (162a's option 2).

## 4. The start lines it judges today

- `b1/logs-v13/launch-events.log` (28a700e2, 405 lines) holds 127 start lines (read into `v13/work/fix14-starts-read.txt`,
  ca72582a). The first launch of a commit after the base is 2026-12-16T15:46:57Z (o3e). The 102 start lines before it
  name 12 distinct commits, and all 12 resolve in `/home/user/broiler.js` today.
- Four of the 12 are on no ref (`git for-each-ref --contains`: 0 refs, read at the close at 2026-12-17T22:31:34Z;
  `v13/work/fix14-close/prelimit-refs.txt`):
  - `b0717087a6af0a3124cad6d7f59825695991bf35` (one start line, 2026-12-14T02:09:51Z)
  - `c51323ad00bb8560111b627aa5a2937fb5dec2b9` (one start line, 2026-12-14T16:01:53Z)
  - `f1460ed061b3c0f95a1f056f5504eaae5f09091e` (one start line, 2026-12-14T16:19:56Z)
  - `6c3c48ac39ed6240845daf5752eea439bd8a7a9e` (one start line, 2026-12-15T04:50:14Z)
- The other 8 are each on 2 or 4 refs. `gc.auto` is 0 in `/home/user/broiler.js`, so nothing prunes them
  automatically. But a manual `git gc` or `git prune` that dropped any of the four would make step d of every commit
  from 3e to 11 refuse (91) by this reason, and since `launch-events.log` is a record that is not edited, only a lib
  change could undo that. Keeping them reachable (a keep ref or a bundle, by a stage allowed to write refs) and no gc
  or prune in `/home/user/broiler.js` meanwhile is a session item for commit 4's planning.

## 5. Corrections to v13 fix 14's records carried here

- `docs-hop-160a-2026-12-17.md` line 5 says "`lib-v13.sh` `DOCS_HOP_ONE_IDS` names it in a comment". It does not:
  lib's fix 14 comment beside `DOCS_HOP_ONE_IDS` names answer 160a and ruling (civ) only. README.md and spec-v13.md
  name that text and 161a's. The 160a text is not edited.
- `spec-v13.md` (9d0b0fe4) L220-L221, the fix 14 paragraph, cite "(2.6 item 3, N-34)" for 162a. N-34 is "Answer 105a
  beyond step d"; read N-41 (fix 14's row), with the B1REF route of fix 12's N-39. The spec is not edited at the close.

## 6. What reads it

- `lib-v13.sh` `b1ref_ext_first` and `b1ref_ext_check`; run-step's step d at every commit from 3e (rc 91 on a refusal).
- Self-test 28q (fake mode): 28q1 the base unresolvable with the log present (also through run-step, 91), 28q2 an
  unresolvable start line before the first launch after the base, 28q3 and 28q4 controls (a resolvable log; an
  unresolvable line after that launch, not judged).
- The dry reading of v13 fix 14 (`v13/work/fix14-dry/`): `b1ref-ext-check 4` and `b1ref-ext-check 3g` are OK by
  2026-12-16T15:46:57Z.
