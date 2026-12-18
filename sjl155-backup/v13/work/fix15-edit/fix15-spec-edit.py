"""v13 fix 15 (2026-12-18): dated notes in v13/spec-v13.md, exact single-occurrence insertions.

Run once by `env -C <v13/work> python3 -I -B <this file> <spec-v13.md>`; each old text must occur exactly once.
"""
import sys

path = sys.argv[1]
text = open(path, encoding="utf-8").read()

PARA = (
    "\n*Fixed again on 2026-12-18 by v13 fix 15 (the owner's answers 165a, 169a and 170a to Q-155-134, -139 and -137;\n"
    "ruling (cvii)), between runs, before commit 4a's candidate stage; pre-fix text `work/pre-fix-15/spec-v13.md`. All in\n"
    "`lib-v13.sh`; `config-v13.sh`, `run-step-v13.sh`, `check-step-v13.py`, `prestart-v13.sh`, `devcheck-v13.py`,\n"
    "`commit-candidate-v13.sh`, the admission table and the reference are unchanged. 165a: commit 4 is split into 4a, 4b,\n"
    "4c and 4d and is not made; the lib-held B-1 order is config's 12 ids then `4a 4b 4c 4d 5 6 7 8 9 10 11`\n"
    "(`B1REF_COMMIT_ORDER_165A`), set over config's constant as 161a's was; 4 is outside it and refused; `to-commit *` is\n"
    "still 11; 4a to 4d take 3e's B1REF route (2.6 item 3; `docs/split-4-165a-2026-12-18.md`). 165a and 169a:\n"
    "`DOCS_HOP_ONE_IDS=\"3c 4a 5 6 7 8 9 10 11\"` (130a; 160a moved from 4 to 4a; 169a), at most one docs-only commit each,\n"
    "never a merge, none of `STEP_INPUT_PATHS`, nothing outside `docs/`; 4b, 4c and 4d none (1.2 item 8;\n"
    "`docs/docs-hop-169a-2026-12-18.md`). 170a: rows 4a, 4b, 4c and 4d of the per-commit owner table (2.5 item 3), each\n"
    "170a, `docs/stepc-owner-170a-2026-12-18.md` at its pin, prior list `-` (none: their steps run under one list),\n"
    "fix 15, ruling (cvii); 3c's and 3e's rows unchanged. Ruling (cvii)(4): design-4 7.3's switch `BROILER_JS_SHARED_JOIN`\n"
    "cannot reach a gated step's compiler (every dotnet, node and test262-runner call of a step under `dotnet_env`'s\n"
    "`env -i` allowlist, every python3 call under `clean_env`; 1.2 item 4); no guard added; self-test 2m and 16a5. Self-test\n"
    "19s, 19t, 9y0, 9y9, 9y15, 9z, 28p, 28r, 2m, 16a5 (7 items 2, 9, 16, 19, 28; N-42). Not taken: a lib override of\n"
    "`NOT_MADE_IDS`; a run-step refusal of the switch; a prior list naming `fc9c0684`; config edits. Correction (fix 14\n"
    "close RN-2): the fix 14 paragraph's \"N-34\" for 162a reads N-41. A new v13 list follows (6.1); the list `fc9c0684` is\n"
    "superseded (`work/list-fc9c0684.txt`).*\n"
)

N42 = (
    "| N-42 | Commit 4 split into 4a-4d; one hop for 4a and for 5 to 11; step c's owner rows for 4a-4d; the diagnosis switch"
    " [v13 fix 15, answers 165a, 169a, 170a, ruling (cvii); 2026-12-18] | `lib-v13.sh` only: `B1REF_COMMIT_ORDER_165A`"
    " (config's 12 ids then 4a 4b 4c 4d 5 to 11) set over config's unchanged constant, 4 refused; `DOCS_HOP_ONE_IDS=\"3c"
    " 4a 5 6 7 8 9 10 11\"` with `DOCS_HOP_ONE_ANSWER_OF` (130a, 160a, 169a), read with a default text; `stepc_owner_row`"
    " 4a-4d (170a, prior list `-`); `BROILER_JS_SHARED_JOIN` left to `dotnet_env`'s and `clean_env`'s `env -i`"
    " allowlists, proved by self-test 2m and 16a5 (1.2 items 4 and 8, 2.5 item 3, 2.6 item 3) | `NOT_MADE_IDS` gaining 4"
    " (a config edit; its refusal text names 92a); a run-step refusal or a `clean_env` drop of the switch (nothing reaches"
    " the compiler to drop); a prior list naming the superseded list `fc9c0684` (no 4a step can be taken under it); a"
    " per-id hop table in config |\n"
)

REPLACEMENTS = [
    (
        "every later commit; a warning in place of the refusal. A new v13 list follows (6.1); the list `a325089e` is superseded\n(`work/list-a325089e.txt`).*\n",
        "every later commit; a warning in place of the refusal. A new v13 list follows (6.1); the list `a325089e` is superseded\n(`work/list-a325089e.txt`).*\n" + PARA,
    ),
    (
        "   the merge refusal names the id's answer (130a for 3c, 160a for 4); 5 and every later id are still refused; self-test\n   19s.)*\n",
        "   the merge refusal names the id's answer (130a for 3c, 160a for 4); 5 and every later id are still refused; self-test\n   19s.)*"
        " *(2026-12-18, v13 fix 15, answers 165a and 169a, ruling (cvii): `DOCS_HOP_ONE_IDS=\"3c 4a 5 6 7 8 9 10 11\"`;\n"
        "   160a's hop moves from 4 to 4a (4 is not made); each of 5 to 11 may stand over at most one docs-only commit under\n"
        "   the same checks, the merge refusal naming 169a; 4, 4b, 4c, 4d and 12 are refused; self-test 19s, 19t.)*\n",
    ),
    (
        "     skipped them; `b1ref_ext_check` refuses with it (run-step 91).)*",
        "     skipped them; `b1ref_ext_check` refuses with it (run-step 91).)* *(2026-12-18, v13 fix 15, answer 165a: the order\n"
        "     read is config's 12 ids then `4a 4b 4c 4d 5 6 7 8 9 10 11`; 4 is outside it (run-step's step d rc 2); `to-commit`\n"
        "     `*` is still 11; 4a to 4d read 140a's list as 4 did.)*",
    ),
    (
        "over it at lib's load; the constants here are unchanged.)*\n",
        "over it at lib's load; the constants here are unchanged.)*\n"
        "*(2026-12-18, v13 fix 15, answers 165a and 169a: `B1REF_COMMIT_ORDER_165A` in `lib-v13.sh` (4 replaced by 4a-4d) set\n"
        "over the same constant; `DOCS_HOP_ONE_IDS=\"3c 4a 5 6 7 8 9 10 11\"`; the constants here are unchanged.)*\n",
    ),
    (
        "    unresolvable line after that launch, read as before.)*\n",
        "    unresolvable line after that launch, read as before.)* *(2026-12-18, v13 fix 15, answer 165a: 28p reads the order\n"
        "    with 4a-4d (4a in place of 4 at 28p4, 28p6, 28p7 and 28q1's run-step half); 28r: 4 and 4e refused by\n"
        "    `b1ref-list-for`, 4 by `b1ref_ext_check` and by run-step's step d; 4a-4d on 3e's route.)*\n",
    ),
    (
        "    allowance with 3c's last; 3c's merge text still names 130a.)*\n",
        "    allowance with 3c's last; 3c's merge text still names 130a.)* *(2026-12-18, v13 fix 15, answers 165a and 169a: 19s\n"
        "    at 4a (4a over R4 passes; 4 over R4 refused, the text naming 169a's and 4a's allowances with 3c's last); 19t: 5\n"
        "    over one docs-only commit passes, over two, a merge, a step input or a path outside `docs/` refused; 11 passes;\n"
        "    12 refused; 4b over R4 refused, 4b on its previous gated commit no hop. 9 (170a): 9y0, 9y9 and 9y15 read the\n"
        "    table's six ids; 9z rows 4a-4d, 4a to 4d by a listed 170a record, 4a's refusals each by its own branch, 4 and 5\n"
        "    by the id branch, 4a's a-c under another list refused at a. 2m and 16a5 (ruling (cvii)(4)): the switch\n"
        "    `BROILER_JS_SHARED_JOIN` set by a caller reaches no dotnet or python3 call, by hand or through run-step.)*\n",
    ),
    (
        "| N-30 | RB-4's inputs checked before the lock [RB-1b fixer] |",
        N42 + "| N-30 | RB-4's inputs checked before the lock [RB-1b fixer] |",
    ),
]

for old, new in REPLACEMENTS:
    assert text.count(old) == 1, old[:60]
    text = text.replace(old, new)
with open(path, "w", encoding="utf-8") as f:
    f.write(text)
print("spec edits: %d" % len(REPLACEMENTS))
