# Reconciliation fixer, 2026-12-11: exact replacements in qdata.py, each asserted to occur once.
p = 'qdata.py'; s = open(p).read()
def rep(old, new):
    global s
    assert s.count(old) == 1, old[:70]; s = s.replace(old, new)
# Q-155-48: "running-stages" (questions nit 13.1), labels (nit 7), the note (nit 8)
rep('''"running-stages lists every gated stage.''', '''"a stage file lists every gated stage.''')
rep('''[("v13's lock is the machine's one lock (Recommended)",''', '''[("v13 lock is the one lock (Recommended)",''')
rep('''   ("Ask again when another window opens",''', '''   ("Ask again on another window",''')
rep('''  ["Was RB-1's Q-155-49 (spec-v13.md section 9). Text unchanged but for the number, the smoke and the spec "
   "sections in the seen line; the Blocks line now names RB-3's smoke, which the v13 fixer made a gated item.",''',
'''  ["Was RB-1's Q-155-49 (spec-v13.md section 9). Reworded from RB-1's draft: the number, the sentence on RB-3's "
   "smoke and RB-4, the spec sections in the seen line and the stage file's description in the question; the first "
   "option now says 'nothing else runs gated beside it', the second and third say when a new question comes and what "
   "cannot proceed, and the labels are shorter. The Blocks line now names RB-3's smoke, which the v13 fixer made a "
   "gated item.",''')
# Q-155-49 option 2 (questions 3 and 9)
rep('''"adds the map and 48d's test (unless Q-155-50 moves it into commit 1); 1b narrows the extent by a second Eval "
    "overload, with four warnings; 1c qualifies the crefs.''', '''"adds the map and 48d's test (unless Q-155-50 moves it into commit 1); 1b narrows the extent by a second Eval "
    "overload in JSContext.cs (as the four crefs suggest), with four warnings; 1c qualifies the crefs.''')
# Q-155-50 label
rep('''[("Admit it at commit 1, revise at 1a (Recommended)",''', '''[("Admit at 1, revise at 1a (Recommended)",''')
rep('''  ["Was RB-2a's Q-155-50 (same number and options; the text is shortened, names v13's missing step-c admission "
   "and says when it is moot)."])''', '''  ["Was RB-2a's Q-155-50 (same number and options; the text is shortened, names v13's missing step-c admission "
   "and says when it is moot; the first label is shortened)."])''')
# Q-155-51 option 1 (questions 5)
rep('''"included; each output is compared like any row, so a move outside the list stops. Compares more than the lost "
    "B-1 did. v13's current setting."),''', '''"included; each output is compared like any row, so a move outside the list stops: a snippet a commit is designed "
    "to move stops that step and comes to you as Q-155-7, since the list names no snippet. Compares more than the "
    "lost B-1 did. v13's current setting."),''')
# Q-155-52 labels and note (questions 6)
rep('''[("New probes from the merged words (Recommended)",''', '''[("New probes, merged words only (Recommended)",''')
rep('''   ("Write them; you read the list first",''', '''   ("Write them; you read first",''')
rep('''"none of their names is used, and no surviving text of one is read. spec-v13.md 2.6 item 4 cited k04's items 8 and "
   "22 as examples of the dynamic-function forms; under this question's first option the probes are written from "
   "12-04b item 4's merged words, not from those items."])''', '''"none of their names is used, and no surviving text of one is read. spec-v13.md 2.6 item 4 once cited k04's items "
   "8 and 22 as examples of the dynamic-function forms; it now says the dynfn- probes are written from 12-04b item "
   "4's merged words alone, never from window 1's k04 items, their names or their texts (reconciliation fixer)."])''')
# Q-155-53 question (questions 3) and options (questions 4)
rep('''"JSGlobal.cs's eval calling the latter. In-folder routes cost: a copy of the pieces in Compiler/Syntax/ beside the "
  "bridge's; a compiler-held holder for the direct eval's records; for the indirect eval, a compiler copy of Eval's "
  "body (JSGlobal.cs still changes) or the extent held through evaluation (reading (n) given up). Seen before "''',
'''"JSGlobal.cs's eval calling the latter. The in-folder routes' costs are in the options. Under Q-155-49's second "
  "option, 1b's second Eval overload changes JSContext.cs whatever the route; under its first, the third route below "
  "gives up the compile-only extent it names. Seen before "''')
rep('''"(Bridge/BridgeMessages.cs changes); a compiler-held holder for the direct eval's records; a compiler copy of "
    "Eval's body for the indirect eval. Engine unchanged; JSGlobal.cs still changes; two copies to keep equal."),''',
'''"(Bridge/BridgeMessages.cs changes); a compiler-held holder for the direct eval's records; a compiler copy of "
    "Eval's body for the indirect eval. Engine unchanged; JSGlobal.cs still changes; two copies to keep equal; keeps "
    "the bridge's copy, which may read as short of PR-155-5's 'out of Bridge/' (a reading, yours)."),''')
rep('''"or new parser file, but reading (n) is given up (1a's extent).")],''', '''"or new parser file, but reading (n) is given up (1a's extent), and the empty list may reach compiles that eval "
    "code starts while running, such as a Function constructor's body (not traced).")],''')
# Q-155-54 label, option 2 and note (questions 1)
rep('''[("783e5759, merge main after commit 2 (Recommended)",''', '''[("Base 783e5759, merge after 2 (Recommended)",''')
rep('''"merge' read as met by containment. Each comparison with the reference also spans 258 docs paths; whether a step "
    "reads docs from the candidate's tree is not checked.")],''', '''"merge' read as met by containment. Each comparison with the reference also spans 258 docs paths, none of which "
    "a step reads from the candidate's tree (checked by read-only git: v13 takes the part-C tools and records under "
    "docs/ from a pinned commit, and no code outside docs/ reads these paths).")],''')
rep('''   "The first option is recommended because it follows 87a's words and the recorded branch shape, and keeps each "
   "comparison with the reference free of the docs difference (the bundle's probe runner, for one, lives under "
   "docs/, so the candidate's docs could matter [inference; not checked]). Its cost is two v13 changes, both on "
   "paper and self-tested before they are used.",''', '''   "The first option is recommended because it follows 87a's words and the recorded branch shape, and keeps commit "
   "1's parent tree equal to the reference's. A docs-read risk is not among its reasons: by read-only git (`git diff "
   "--name-status 783e5759 18345e2b`: 255 added, 3 modified, all 258 under docs/), none of the paths v13 reads from "
   "a candidate's own tree (the probe runner run_probes.sh with prelude.js and epilogue.js, closure-suites.txt, the "
   "parse-corpus tool's folder) is among them; the part-C tools (classify_c.py, codes-aid/), 41c's dated file and the "
   "lists, which are among them, v13 takes from PARTC_COMMIT by git show or git archive; and outside docs/ `git grep "
   "sjl-15-001 18345e2b` finds the bundle named only in comments, a generator script's text and conformance/vectors' "
   "notes, none reading these paths (reconciliation fixer). Its cost is two v13 changes, both on paper and "
   "self-tested before they are used.",''')
# Q-155-55 option 1 and note (questions 8)
rep('''"Strict; RB-2 writes the predicted rows at acceptance, as 87a's design pass already requires."),''',
'''"Strict; 87a requires the predictions, and this option files them as allow rows, written at RB-2's acceptance."),''')
rep('''  ["Was RB-1's Q-155-48 (spec-v13.md section 9). Text unchanged but for the number and the seen line.",''',
'''  ["Was RB-1's Q-155-48 (spec-v13.md section 9). The question is RB-1's but for the number and the seen line; the "
   "options are RB-1's, condensed, the first option's last sentence reworded to say how the predictions 87a requires "
   "are filed (as allow rows, at RB-2's acceptance).",''')
# Q-155-56 label
rep('''[("Against their manifest, outside the list (Recommended)",''', '''[("Against the manifest (Recommended)",''')
open(p, 'w').write(s)
