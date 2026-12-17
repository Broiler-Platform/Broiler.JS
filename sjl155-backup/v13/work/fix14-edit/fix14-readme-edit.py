import sys
p = sys.argv[1]
t = open(p, encoding="utf-8").read()
def rep(old, new):
    global t
    assert t.count(old) == 1, old[:60]
    t = t.replace(old, new)
rep("130a, v13 fix 10: `DOCS_HOP_ONE_IDS` in `lib-v13.sh`)",
    "130a, v13 fix 10: `DOCS_HOP_ONE_IDS` in `lib-v13.sh`; 160a, v13 fix 14: 4 in it, `DOCS_HOP_ONE_ANSWER_OF`)")
rep("answer 140a's list from 3e (v13 fix 12) |",
    "answer 140a's list from 3e (v13 fix 12); the B-1 order to commit 11 held in lib (v13 fix 14, 161a); an unresolved base or start line refused (v13 fix 14, 162a) |")
rep("`b1ref_ext_first`, `b1ref_ext_check`;",
    "`b1ref_ext_first`, `b1ref_ext_check`; `B1REF_COMMIT_ORDER_161A` and `b1ref-order` (v13 fix 14);")
rep('sections "== 1." to "== 28." (',
    'sections "== 1." to "== 28." (v13 fix 14, answers 160a-162a: 19s commit 4 over R4 and its refusals, 28p lib\'s B-1 order to 11, 28q b1ref_ext_first\'s refusals; ')
rep("ruling (fix 10 report 12.3 item 1); self-test 19r8 refuses 3c over one commit that changes a path outside `docs/`.)*\n",
    "ruling (fix 10 report 12.3 item 1); self-test 19r8 refuses 3c over one commit that changes a path outside `docs/`.)*\n"
    "  *(2026-12-17, v13 fix 14, answer 160a: 4 joins `DOCS_HOP_ONE_IDS` (R4 4234139b over o3g 0d446088), one hop, never a\n"
    "  merge, no step input, nothing outside `docs/`; 5 and later still refused; self-test 19s.)*\n")
rep("- **R-35 (v13 fix 13, answer 147a, 2026-12-16).**",
    "- **R-36 (v13 fix 14, answers 160a-162a, 2026-12-17).** 161a's order is set over config's constant at lib's load, not\n"
    "  read beside it at each site, so run-step, prestart, check-step and devcheck read one order and none of them changes;\n"
    "  lib sets it only when config's value is exactly the 12 ids 161a extends, so a different config value is left as it\n"
    "  is and 4 to 11 stay refused (fail safe), and `b1ref-order` shows which. 160a's hop is commit 4's alone (5 over a\n"
    "  records commit is refused), by id and count as 3c's. 162a's refusal covers the base and the start lines up to the\n"
    "  first launch after it; a later line cannot change the limit and is not judged; a missing log still means now.\n"
    "- **R-35 (v13 fix 13, answer 147a, 2026-12-16).**")
open(p, "w", encoding="utf-8").write(t)
print("ok")
