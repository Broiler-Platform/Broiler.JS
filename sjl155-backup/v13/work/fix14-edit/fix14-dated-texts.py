import hashlib, sys
rec, d160, d161 = sys.argv[1:4]
data = open(rec, "rb").read()
assert hashlib.sha256(data).hexdigest().startswith("24845151"), "records sum"
lines = data.decode("utf-8").split("\n")
L1190, L1191 = lines[1189], lines[1190]
assert L1190.startswith("- Owner answers (2026-12-17T21:51:06Z, AskUserQuestion, VERBATIM option labels): 160a Q-155-129")
assert L1191.startswith("- Ruling (civ) (2026-12-17T21:51:06Z)")
head = "- Owner answers (2026-12-17T21:51:06Z, AskUserQuestion, VERBATIM option labels): "
i160 = L1190.index("160a Q-155-129"); i161 = L1190.index(" 161a Q-155-130"); i162 = L1190.index(" 162a Q-155-131")
a160 = L1190[i160:i161]; a161 = L1190[i161 + 1:i162]
assert a160.endswith("a new list hash.") and a161.endswith("new list hash and MANIFEST.")
civ = L1191[2:]
R4 = "4234139bc75864900745949abe419917fef956fa"; G3 = "0d4460883911a0fed2708ecb2187071aa5168d23"
t160 = f"""# Answer 160a: commit 4 over one docs-only commit (R4); dated text of v13 fix 14, 2026-12-17

Written by v13 fix 14 (ruling (civ)). Every quoted line below is copied by program from the session's records
`sjl-rest2/common-rules-1118-reconstructed.md` (sha256 prefix 24845151), lines 1190 and 1191, and checked to occur
there. Pinned by nothing but its listing in the cont list; `lib-v13.sh` `DOCS_HOP_ONE_IDS` names it in a comment.

## 1. The answer, verbatim

The records line opens: "{head.strip()}"

> {a160}

## 2. The ruling, verbatim

> {civ}

## 3. Scope: commit 4 only

- `lib-v13.sh` `DOCS_HOP_ONE_IDS` was "3c" (v13 fix 10, answer 130a) and is now "3c 4". Commit 4 (its folder's
  `commit-id.txt` naming id 4) may stand over at most one docs-only commit between its parent and its previous gated
  commit: by plan R4 {R4} over o3g {G3}.
- The hop is checked as 3c's is: never a merge (a two-parent commit is refused by its own text, naming 160a); nothing
  outside `docs/` changed against its first parent; none of `STEP_INPUT_PATHS` changed; at most one first-parent step.
- By id and count, as ruling (lxxii)(2) read 130a for 3c: the allowance is not pinned to R4's id.
- Commits 5 to 11 are not covered: 160a is commit 4's alone, and every id outside `DOCS_HOP_IDS` and
  `DOCS_HOP_ONE_IDS` is still refused ("may not stand over docs-only commits"). 160a's option 2 (one hop for every
  later commit) was not taken.
- 3c's allowance (130a) is unchanged. `config-v13.sh` is not edited: its `DOCS_HOP_IDS` ("3a 3b") and `DOCS_HOPS_MAX`
  stay as they are.

## 4. What reads it

- `lib-v13.sh` `docs_hops <repo> <parent> <previous gated commit> <id>`, called by `run-step-v13.sh`'s head at every
  gated step of a commit (an "docs-only hop" line in the step's `env.txt`).
- Self-test 19s (fake mode, real R4 and o3g objects read through the store's alternates).
- The dry reading of v13 fix 14 (`v13/work/fix14-dry/`): `docs_hops WT R4 o3g 4` gives rc 0 and one hop line;
  `docs_hops WT R4 o3g 5` is refused.
"""
t161 = f"""# Answer 161a: the B-1 commit order held in the tool library, extended to commits 4 to 11; dated text of v13 fix 14, 2026-12-17

Written by v13 fix 14 (ruling (civ)). Every quoted line below is copied by program from the session's records
`sjl-rest2/common-rules-1118-reconstructed.md` (sha256 prefix 24845151), lines 1190 and 1191, and checked to occur
there.

## 1. The answer, verbatim

The records line opens: "{head.strip()}"

> {a161}

## 2. The ruling, verbatim

> {civ}

## 3. The order

- `config-v13.sh` `B1REF_COMMIT_ORDER` is not edited: "1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g" (spec 2.6 item 3).
- `lib-v13.sh` holds `B1REF_COMMIT_ORDER_161A` = "1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4 5 6 7 8 9 10 11" (164a's map: 4
  expressions, 5 statements and for-loop lowering, 6 functions and classes, 7 modules, 8 eval, 9 deferral and tiering,
  10 the bridge out, 11 tests and records). At lib's load, when config's value is exactly the 12 ids above (or already
  the extended order), `B1REF_COMMIT_ORDER` is set to it, so every script that sources lib reads it: run-step's step d
  (the id check, both lists' form checks, check-step's `--b1ref-order`), prestart's form check, and lib's
  `b1ref_ext_governs`, `b1ref_list_for` and `b1ref_ext_check`. Any other config value is left as it is (4 to 11 then
  stay outside the order and are refused). This is the form ruling (lxxii)(1) ruled for fix 10's list: held in lib,
  config untouched. 161a's option 2 (a config edit under a named exception) was not taken.
- `bash lib-v13.sh b1ref-order` prints the order read; `devcheck-v13.py --b1ref-order` and any by-hand
  `check-step-v13.py b1ref-check` take it from there, not from config's constant.

## 4. What the '*' rows then cover

`to-commit *` means the order's last id, so it now means **commit 11** (it meant 3g).

- Answer 105a's list (config's `B1REF_LIST`, `b1/notes/dated/b1probe-ref-2026-12-12.tsv`, sha256 adc48e87):
  - `ff2-arrow-destructured 1 * reference` (its line 10) now reaches 1 to 11;
  - `blockargs-arrow-non-simple-after 3a * manifest` (its line 12) now reaches 3a to 11;
  - `blockargs-arrow-non-simple-after 1 2 reference` is unchanged.
  This list is still form-checked at every commit's launch (prestart) and step d (run-step), but from 3e on it is not
  the list read: `b1ref_ext_governs` gives answer 140a's list for 3e and every later id.
- Answer 140a's list (`v13/docs/b1probe-ref-2026-12-16-140a.tsv`, sha256 d4a690f4, pinned in lib):
  - `ff2-arrow-destructured 3e * manifest` (its line 10) now reaches 3e to 11;
  - `blockargs-arrow-non-simple-after 3a * manifest` (its line 12) now reaches 3a to 11;
  - `ff2-arrow-destructured 1 3d reference` and `blockargs-arrow-non-simple-after 1 2 reference` are unchanged.
- So at commits 4 to 11 step d and the development checks read both probes against their manifests (99a's rule, as at
  3e to 3g); no `reference` row reaches 4 to 11 in the list read there.

## 5. The routes for commits 4 to 11

Read in lib-v13.sh as it stood at b2ef6fe9 for 3g and kept for 4 to 11:
- `b1ref_list_for <id>`: 4 to 11 come after `B1REF_EXT_FROM` (3e) in the order, so it prints answer 140a's list, as for
  3f and 3g.
- `b1ref_ext_check <id>`: the same branches as 3g: the id in the order; at or after 3e; the list present, at its pin
  d4a690f4, at HASHCHECK OK, of 105a's form (now checked against the extended order); in a recorded cont list by the
  first launch of a commit after `B1REF_EXT_BASE` (34e40da4, o3d) - today 2026-12-16T15:46:57Z, 3e's first launch. Since
  v13 fix 14 (answer 162a) an unresolvable base or start line before that launch is refused by name.
- `B1REF_EXT_FROM` stays 3e; the pin, the base and the proof are unchanged. No new list is written for 4 to 11.
- Commits 1 to 3g read exactly as before: their places in the order, the list each is given and the rows check-step finds
  for them are the same; only the reach of the '*' rows past 3g is new.
- An id outside the extended order (for example 12) is refused: `b1ref-list-for` rc 2, `b1ref-ext-check` and run-step's
  step d naming the order.

## 6. What reads it

- `lib-v13.sh` (`B1REF_COMMIT_ORDER_161A`, `b1ref-order`), run-step, prestart, check-step through them.
- Self-test 28p (fake mode).
- The dry reading of v13 fix 14 (`v13/work/fix14-dry/`): `b1ref-order`, `b1ref-list-for 4`, `b1ref-ext-check 4`.
"""
for path, text, quoted in ((d160, t160, [a160, civ]), (d161, t161, [a161, civ])):
    for q in quoted:
        assert text.count(q) == 1 and q in data.decode("utf-8")
    with open(path, "x", encoding="utf-8") as f:
        f.write(text)
    print(hashlib.sha256(text.encode("utf-8")).hexdigest(), path)
