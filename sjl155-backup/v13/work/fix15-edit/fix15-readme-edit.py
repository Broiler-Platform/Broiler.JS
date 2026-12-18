"""v13 fix 15 (2026-12-18): dated notes in v13/scripts/README.md, six exact single-occurrence insertions.

Run once by `env -C <v13/work> python3 -I -B <this file> <README.md>`; each old text must occur exactly once.
"""
import sys

path = sys.argv[1]
text = open(path, encoding="utf-8").read()

FIX15 = (
    "\n**v13 fix 15 (2026-12-18, answers 165a, 169a and 170a; ruling (cvii)).** Before commit 4a's candidate stage, three\n"
    "owner answers, each made in `lib-v13.sh` only (`config-v13.sh`, `run-step-v13.sh`, `check-step-v13.py`,\n"
    "`prestart-v13.sh`, `devcheck-v13.py`, `commit-candidate-v13.sh` and the admission table unchanged): (1) 165a (\"Split\n"
    "into 4a-4d\"): `B1REF_COMMIT_ORDER_165A` = config's 12 ids then `4a 4b 4c 4d 5 6 7 8 9 10 11`, set over config's\n"
    "constant as 161a's order was (over the exact 12 ids, or over 161a's or 165a's order already set); 4 is not made, so it\n"
    "is outside the order (`b1ref-list-for 4` rc 2, `b1ref-ext-check 4` refused, run-step's step d of a commit-id 4 rc 2)\n"
    "and is refused by `docs_hops` over R4; `to-commit *` is still commit 11; 4a to 4d take 3e's B1REF route (140a's list,\n"
    "pin, base and proof) as 4 did; 1 to 3g read exactly as before (dated text `../docs/split-4-165a-2026-12-18.md`). (2)\n"
    "169a (\"One hop for 5-11\") with 165a: `DOCS_HOP_ONE_IDS=\"3c 4a 5 6 7 8 9 10 11\"`, `DOCS_HOP_ONE_ANSWER_OF` 3c 130a, 4a\n"
    "160a (moved from 4 by 165a), 5 to 11 169a, read with a default text (fix 14 close MN-2); each may stand over at most\n"
    "one docs-only commit, never a merge, no `STEP_INPUT_PATHS`, nothing outside `docs/`, by id and count; 4b, 4c and 4d\n"
    "have no hop (each stands on the one before); the id refusal names 169a's and 4a's allowances with 3c's clause last\n"
    "(dated text `../docs/docs-hop-169a-2026-12-18.md`). (3) 170a (\"Add 4a-4d now\"): rows 4a, 4b, 4c and 4d in the\n"
    "per-commit step-c owner table, each 170a with `../docs/stepc-owner-170a-2026-12-18.md` at its pin, prior list `-`\n"
    "(none: a lettered commit's seven steps run under one list; commit-candidate reads a row's prior list only for a step\n"
    "taken under another list, and no `env.txt` names `-`), fix 15, ruling (cvii); each needs its listed record before d;\n"
    "both takings failing, another stop key, a missing, unlisted or other-figures record and another answer are refused,\n"
    "each by its own branch; 3c's and 3e's rows unchanged. (4) Ruling (cvii)(4), design-4 7.3's switch\n"
    "`BROILER_JS_SHARED_JOIN` (read once by the compiler under test): no guard is added, because it cannot reach a gated\n"
    "step's compiler: every dotnet, node and test262-runner process of a step starts under `lib-v13.sh` `dotnet_env`\n"
    "(`env -i` with `DOTNET_PASS_NAMES`, `PATH`, `DOTNET_ASSIGN` and the call's own NAME=VALUE list only; run-step names\n"
    "only `BROILER_VECTORS_REPORT`, `PROGRAM` and `PROBE_SECONDS`), every python3 call under `clean_env`, and the compile,\n"
    "dev and diag command files call `lib-v13.sh dotnet-env`; only a listed command file that names it in its own command\n"
    "sets it. Self-test 2m (by hand) and 16a5 (run-step's build and dotnet test) prove it. Also taken from fix 14's close:\n"
    "lib's comments name the six dated texts of fixes 14 and 15 (RS-2); R-36's \"devcheck read one order\" reads: devcheck\n"
    "takes `--b1ref-order` by hand from `lib-v13.sh b1ref-order` (RN-1). Self-test 19s and 19t (165a, 169a), 9y0, 9y9,\n"
    "9y15 and 9z (170a), 28p and 28r (165a), 2m and 16a5 (the switch). Not taken: a lib override of `NOT_MADE_IDS` for 4\n"
    "(its refusal names 92a); a run-step refusal or a `clean_env` drop of the switch (nothing reaches the compiler to\n"
    "drop); a prior list naming the superseded list `fc9c0684` (no 4a step can be taken under it); config edits. Carried:\n"
    "M-3 (run-step's header, which also does not name 4a's or 5-11's hop), check-step's and devcheck's order docstrings,\n"
    "commit-candidate's L16-L18 comment naming only the 3c and 3e rows, MN-1, RN-3, SN-1 to SN-3. Pre-fix copies under\n"
    "`../work/pre-fix-15/`; edits and harness under `../work/fix15-edit/` and `../work/fix15-harness/`; the dry reading under\n"
    "`../work/fix15-dry/`. The list `fc9c0684` is superseded (`../work/list-fc9c0684.txt`).\n"
)

REPLACEMENTS = [
    (
        "`../work/fix14-dry/`. The list `a325089e` is superseded (`../work/list-a325089e.txt`).\n",
        "`../work/fix14-dry/`. The list `a325089e` is superseded (`../work/list-a325089e.txt`).\n" + FIX15,
    ),
    (
        "(selftest only, the old-code harness) as `../work/list-7de40f14.txt` and `../work/list-f0a8420d.txt`, built the same\n   way.)\n",
        "(selftest only, the old-code harness) as `../work/list-7de40f14.txt` and `../work/list-f0a8420d.txt`, built the same\n"
        "   way. Rebuilt again by v13 fix 15 (2026-12-18, answers 165a, 169a, 170a); `fc9c0684` is superseded and kept as\n"
        "   `../work/list-fc9c0684.txt`, the fixer's intermediate `4777bd65` (selftest only, the old-code harness) as\n"
        "   `../work/list-4777bd65.txt`, built the same way.)\n",
    ),
    (
        "config's constant, or commit 4 and later are refused as outside the order; from 4 the list is 140a's, as from 3e.)*\n",
        "config's constant, or commit 4 and later are refused as outside the order; from 4 the list is 140a's, as from 3e.)*\n"
        "  *(2026-12-18, v13 fix 15, answer 165a: 4 is replaced by 4a, 4b, 4c and 4d; a lettered commit's devcheck is given\n"
        "  `--b1ref-list \"$(bash lib-v13.sh b1ref-list-for 4a)\" --b1ref-order \"$(bash lib-v13.sh b1ref-order)\" --commit-id\n"
        "  4a` (4b to 4d likewise); 4 is refused as outside the order.)*\n",
    ),
    (
        "  merge, no step input, nothing outside `docs/`; 5 and later still refused; self-test 19s.)*\n",
        "  merge, no step input, nothing outside `docs/`; 5 and later still refused; self-test 19s.)*\n"
        "  *(2026-12-18, v13 fix 15, answers 165a and 169a: `DOCS_HOP_ONE_IDS=\"3c 4a 5 6 7 8 9 10 11\"`: 160a's hop moved\n"
        "  from 4 to 4a, and 5 to 11 one hop each in the same form; 4, 4b, 4c, 4d and 12 refused (4b to 4d stand on the\n"
        "  one before); self-test 19s, 19t.)*\n",
    ),
    (
        "- **R-36 (v13 fix 14, answers 160a-162a, 2026-12-17).**",
        "- **R-37 (v13 fix 15, answers 165a, 169a, 170a, 2026-12-18).** 165a's order replaces 161a's id 4 by 4a-4d in the same\n"
        "  lib override, so no site changes and 4 is refused everywhere the order is read; it is not added to `NOT_MADE_IDS`\n"
        "  (config, 92a's text), so a step a, b, c or e of a folder naming 4 is refused by `docs_hops` over R4, and its step d\n"
        "  by the order. 169a's hop is by id and count: a records commit may sit before any of 5 to 11 once, not before 4b,\n"
        "  4c or 4d. 170a's rows carry prior list `-`: a v13 change between a lettered commit's step c and its step d would\n"
        "  need its own row change (a new text and list), as fixes 11 and 13 made. The switch `BROILER_JS_SHARED_JOIN` is\n"
        "  checked by name only (2m, 16a5); config-v13.sh is not read, and whatever it sets, `dotnet_env` passes no name\n"
        "  outside lib's allowlist. Correction of R-36 (fix 14 close RN-1): devcheck does not read lib's order itself; it\n"
        "  takes `--b1ref-order` by hand from `lib-v13.sh b1ref-order`.\n"
        "- **R-36 (v13 fix 14, answers 160a-162a, 2026-12-17).**",
    ),
    (
        "| 7 self-test items 1-28 | `selftest-v13.sh` sections \"== 1.\" to \"== 28.\" (v13 fix 14,",
        "| 7 self-test items 1-28 | `selftest-v13.sh` sections \"== 1.\" to \"== 28.\" (v13 fix 15, answers 165a, 169a, 170a and"
        " ruling (cvii)(4): 19s at 4a and 4 refused, 19t 5 to 11 one hop, 4b none, 12 refused; 9y0, 9y9, 9y15 the table's"
        " six ids, 9z rows 4a-4d by 170a's record and 4a's refusals each by its own branch; 28p the order with 4a-4d, 28r 4"
        " and 4e refused, 4a-4d on 3e's route; 2m and 16a5 the switch BROILER_JS_SHARED_JOIN absent from every dotnet and"
        " python3 call; v13 fix 14,",
    ),
]

for old, new in REPLACEMENTS:
    assert text.count(old) == 1, old[:60]
    text = text.replace(old, new)
with open(path, "w", encoding="utf-8") as f:
    f.write(text)
print("README edits: %d" % len(REPLACEMENTS))
