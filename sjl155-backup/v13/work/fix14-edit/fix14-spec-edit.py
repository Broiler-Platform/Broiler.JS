import sys
p = sys.argv[1]
t = open(p, encoding="utf-8").read()
def rep(old, new):
    global t
    assert t.count(old) == 1, old[:70]
    t = t.replace(old, new)
rep("(`work/list-18728330.txt`); pre-close text `work/fix13-close/pre/spec-v13.md`.*\n",
    "(`work/list-18728330.txt`); pre-close text `work/fix13-close/pre/spec-v13.md`.*\n\n"
    "*Fixed again on 2026-12-17 by v13 fix 14 (the owner's answers 160a, 161a and 162a to Q-155-129, -130 and -131; ruling\n"
    "(civ)), between runs, after 3g and its records commit R4 (4234139b, docs only, over o3g 0d446088) and before commit 4's\n"
    "first gated step; pre-fix text `work/pre-fix-14/spec-v13.md`. All three in `lib-v13.sh`; `config-v13.sh`,\n"
    "`run-step-v13.sh`, `check-step-v13.py`, `prestart-v13.sh`, `devcheck-v13.py`, the admission table and the reference are\n"
    "unchanged. 160a: `DOCS_HOP_ONE_IDS=\"3c 4\"`: commit 4 may stand over at most one docs-only commit (R4), never a merge,\n"
    "none of `STEP_INPUT_PATHS`, nothing outside `docs/` (1.2 item 8; `docs/docs-hop-160a-2026-12-17.md`). 161a: the B-1\n"
    "commit order is held in lib, config's 12 ids then `4 5 6 7 8 9 10 11` (`B1REF_COMMIT_ORDER_161A`), set over config's\n"
    "constant at lib's load when that constant is exactly the 12 ids; `to-commit *` is now commit 11; commits 4 to 11 take\n"
    "answer 140a's list by 3e's route (2.6 item 3; `docs/b1ref-order-161a-2026-12-17.md`). 162a (fix 12 close M-1):\n"
    "`b1ref_ext_first` refuses an unresolvable base or start line by a named reason instead of skipping it (2.6 item 3,\n"
    "N-34). Self-test 19s, 28p, 28q (7 items 19 and 28; N-41). Not taken: a config edit under a named exception; one hop for\n"
    "every later commit; a warning in place of the refusal. A new v13 list follows (6.1); the list `a325089e` is superseded\n"
    "(`work/list-a325089e.txt`).*\n")
rep("awaits the session's ruling, fix 10 report 12.3 item\n   1.)*\n",
    "awaits the session's ruling, fix 10 report 12.3 item\n   1.)* *(2026-12-17, v13 fix 14, answer 160a \"One hop for 4\", ruling (civ): `DOCS_HOP_ONE_IDS=\"3c 4\"`; commit 4\n"
    "   may stand over at most one docs-only commit (R4 4234139b over o3g 0d446088), never a merge, under the same checks;\n"
    "   the merge refusal names the id's answer (130a for 3c, 160a for 4); 5 and every later id are still refused; self-test\n"
    "   19s.)*\n")
rep("`--b1ref-list`, `--b1ref-order`, `--b1ref-probes` and `--commit-id` to check-step.",
    "`--b1ref-list`, `--b1ref-order`, `--b1ref-probes` and `--commit-id` to check-step. *(2026-12-17, v13 fix 14, answer\n"
    "     161a \"Library-held order\": the order read is `lib-v13.sh`'s, config's 12 ids then `4 5 6 7 8 9 10 11`, set over\n"
    "     config's constant (unchanged) when it is exactly those 12 ids; `to-commit` `*` is now commit 11, so 105a's\n"
    "     `ff2-arrow-destructured 1 * reference` and `blockargs-arrow-non-simple-after 3a * manifest` and 140a's\n"
    "     `ff2-arrow-destructured 3e * manifest` and `blockargs-arrow-non-simple-after 3a * manifest` reach 11; from 3e on\n"
    "     140a's list is the one read, so at 4 to 11 both probes are read against their manifests; 1 to 3g read as before.\n"
    "     Answer 162a: `b1ref_ext_first` refuses, by a named reason, a base that does not resolve in `$REPO` (the log\n"
    "     present) or a start line before the first launch after the base whose commit does not resolve, where it\n"
    "     skipped them; `b1ref_ext_check` refuses with it (run-step 91).)*")
rep("`DOCS_HOP_IDS=\"3a 3b 3c\"` with a per-id hop count here, which would edit `config-v13.sh`.)*\n",
    "`DOCS_HOP_IDS=\"3a 3b 3c\"` with a per-id hop count here, which would edit `config-v13.sh`.)*\n"
    "*(2026-12-17, v13 fix 14, answers 160a and 161a: `DOCS_HOP_ONE_IDS=\"3c 4\"` in `lib-v13.sh` (4 over R4, one hop); and\n"
    "`B1REF_COMMIT_ORDER_161A` in `lib-v13.sh`, the order these constants' `B1REF_COMMIT_ORDER` extended to commit 11, set\n"
    "over it at lib's load; the constants here are unchanged.)*\n")
rep("there, 19r1-19r8 each record a FAIL and the script runs on; 19r2 also checks the refusal's 130a suffix; 19r8, 3c over\n    one commit that changes a path outside `docs/`, refused.)*\n",
    "there, 19r1-19r8 each record a FAIL and the script runs on; 19r2 also checks the refusal's 130a suffix; 19r8, 3c over\n    one commit that changes a path outside `docs/`, refused.)* *(2026-12-17, v13 fix 14, answer 160a, 19s: R4 4234139b and\n"
    "    3g 0d446088 read through the same store; 4 over R4 passes with one hop; 4 over two docs-only commits, over a merge,\n"
    "    over a commit changing a step input or a path outside `docs/` is refused; 5 over R4 is refused, the text naming 4's\n"
    "    allowance with 3c's last; 3c's merge text still names 130a.)*\n")
rep("now); 28o3, a commit after the base launched after the list was recorded sets the limit and the list passes by it.)*\n",
    "now); 28o3, a commit after the base launched after the list was recorded sets the limit and the list passes by it.)*\n"
    "    *(2026-12-17, v13 fix 14, answer 161a, 28p: `b1ref-order` prints config's 12 ids then 4 to 11, config's constant\n"
    "    unchanged; `b1ref-list-for` over that order gives config's list to 3d and 140a's from 3e to 11; 12 refused naming\n"
    "    the order; `b1ref_ext_check` 4 and 11 pass by 3e's route; check-step under it reads 140a's `*` rows at 4 and 11 and\n"
    "    105a's `1 * reference` row at 11; both real lists keep their form; run-step's commit-4 step d passes both lists'\n"
    "    checks. Answer 162a, 28q: an unresolvable base (the log present) and an unresolvable start line before the first\n"
    "    launch after the base are each refused by their own reason, also through run-step (91); a resolvable log, and an\n"
    "    unresolvable line after that launch, read as before.)*\n")
old_n40 = [l for l in t.split("\n") if l.startswith("| N-40 |")]
assert len(old_n40) == 1
rep(old_n40[0] + "\n", old_n40[0] + "\n"
    "| N-41 | Commit 4 over R4; the B-1 order past 3g; an unresolvable base or start line [v13 fix 14, answers 160a, 161a, 162a, ruling (civ); 2026-12-17] | `lib-v13.sh` only: `DOCS_HOP_ONE_IDS=\"3c 4\"` (4 over one docs-only commit, never a merge, no step input; by id and count); `B1REF_COMMIT_ORDER_161A` (config's 12 ids then 4 to 11) set over config's unchanged constant at lib's load when it is exactly those 12 ids, `b1ref-order` printing it, `to-commit *` = 11, commits 4 to 11 on 3e's route; `b1ref_ext_first` refusing an unresolvable base or start line by name (1.2 item 8, 2.6 item 3) | a config edit under a named exception (161a's option 2); one hop for every later commit (160a's option 2); a warning in place of the refusal (162a's option 2); a second lib order read beside config's at each site (run-step and prestart edits) |\n")
open(p, "w", encoding="utf-8").write(t)
print("ok")
