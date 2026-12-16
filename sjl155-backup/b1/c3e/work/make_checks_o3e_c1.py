# Correction-1 (RB-21): writes design-check-o3e-c1.md and rescan-o3e-c1.md as new files from the source writer's
# design-check-o3e.md (b6c86a82) and rescan-o3e.md (3f8af301), which are read only. Each old text is asserted found
# exactly once. Run with python3 -I -B, cwd b1/c3e.
import hashlib

def build(src, dst, before, edits):
    data = open(src, "rb").read()
    assert hashlib.sha256(data).hexdigest().startswith(before), src + " is not the text corrected here"
    text = data.decode("utf-8")
    for i, (old, new) in enumerate(edits, 1):
        n = text.count(old)
        assert n == 1, "%s edit %d: old text found %d times" % (src, i, n)
        text = text.replace(old, new, 1)
    with open(dst, "xb") as f:
        f.write(text.encode("utf-8"))
    print(dst, len(edits), "edits", hashlib.sha256(text.encode("utf-8")).hexdigest())

DC = [
    ("# Design check of o3e's source (commit 3e, stage RB-21)\n\n",
     "# Design check of o3e's source (commit 3e, stage RB-21), correction-1\n\n"
     "Correction-1 (2026-12-16, RB-21, the source writer after the pre-build review): this file is\n"
     "`design-check-o3e.md` (`b6c86a82`, kept as written) with the three review findings applied: F1 (should-fix) keeps\n"
     "`ArgumentsChain`'s program-root guard at a root given host argument names (RS L651-L655), the session's reading of\n"
     "decisions 20 and 21 together; F2 (nit) records the R-3e-9 shape's unmapped object (section 9); F3 (nit) adds one\n"
     "sentence on the architecture test to the message (`message-3e-c1.txt`). The Resolutions lines after RS L619 move\n"
     "by +1 (the chain's doc) and after RS L650 by +8 in all; every other file and line is as before.\n\n"),
    ("| `b1/c3e/src-sums-o3e.txt` (the 14 src files) | a223edce |\n"
     "| `b1/c3e/src-vs-o3d.diff` (diff -u per file, 1191 lines, +338/-290) | d86dd98f |\n"
     "| `b1/c3e/work/make_src_o3e.py` (the 70 edits, each asserted once) | dc548e57 |\n",
     "| `b1/c3e/src-sums-o3e-c1.txt` (the 14 src files, correction-1) | 2bf4345e |\n"
     "| `b1/c3e/src-vs-o3d-c1.diff` (diff -u per file, 1197 lines, +344/-288) | 73b942f9 |\n"
     "| `b1/c3e/work/make_src_o3e.py` (the 70 edits, each asserted once) | dc548e57 |\n"
     "| `b1/c3e/work/make_src_o3e_c1.py` (correction-1: 2 edits in RS, each asserted once) | 79ee51e0 |\n"),
    ("| Item 1: a root with host argument names keeps L548's object (decision 20) | VI L395 (`hostArgumentNames == null` in the exit's test), so such a root reaches VI L398-L442 as at o3d |\n",
     "| Item 1: a root with host argument names keeps L548's object (decision 20) | VI L395 (`hostArgumentNames == null` in the exit's test), so such a root reaches VI L398-L442 as at o3d; and the chain never takes that object (RS L651-L655, correction-1 F1) |\n"),
    ("| Item 1 / decision 21: `ArgumentsChain`'s program-root guard deleted with the root's object | RS L642-L657 (o3d L605-L608 removed; RS L650-L651 the comment in its place); the chain's doc restated RS L619-L621 |\n",
     "| Item 1 / decision 21: `ArgumentsChain`'s program-root guard deleted with the root's object | RS L643-L665: o3d L605-L608 replaced by RS L651-L655, the guard kept only where the root's object is kept (`hostArgumentNames != null`, decisions 20 and 21 read together, correction-1 F1); every other function-less root outside eval code forwards its binding, RS L657-L664; the chain's doc restated RS L619-L622 |\n"),
    ("- RS 3: L659, L702, L722 (`HoldsFrameBindings` reads `facts.IsArrow` of the facts it is passed, its then unused\n"
     "  function parameter dropped, RS L717; its one caller CF L496).\n",
     "- RS 3: L667, L710, L730 (`HoldsFrameBindings` reads `facts.IsArrow` of the facts it is passed, its then unused\n"
     "  function parameter dropped, RS L725; its one caller CF L496).\n"),
    ("| Keeping the program-root guard (decision 21's alternative) | RS L642-L657 has no guard |\n",
     "| Keeping the program-root guard (decision 21's alternative) | RS L643-L665 keeps it only at a root given host argument names (RS L654), whose object decision 20 keeps; no guard for any other root |\n"),
    ("| A residual label, a step label, a scratch path or a `<file>.cs:<line>` in a comment | greps-v13.sh L18/L20's patterns over the 338 added lines and the 2668 comment lines of the 13 src compiler files: 0, 0; model-name tokens 0 |\n",
     "| A residual label, a step label, a scratch path or a `<file>.cs:<line>` in a comment | greps-v13.sh L18/L20's patterns over the 344 added lines (`added-lines-o3e-c1.txt`) and the 2673 comment lines of the 13 src compiler files (`work/comment-lines-o3e-c1.txt`): 0, 0; model-name tokens 0 |\n"),
    ("## 9. For the pre-build review (seen; no change made; none needs a design change or a 15th path)\n\n"
     "- O-1 (r5): with the guard deleted (decision 21), a root with host argument names whose top-level `arguments` reached\n"
     "  the kept object first (decision 20) offers that object to an arrow's eval-shadow chain as a global-object-backed\n"
     "  binding (`Function == null`, not lexical: RS L652-L655). Neither decision discusses the pair; no step input is a\n"
     "  CommonJS module (modules budget 0), so reach 0 on every gated input. The reviewers may weigh it.\n"
     "- O-2: design 11's message names no change to AT, which 143a adds to the commit; the message is section 11's text\n"
     "  with its one placeholder filled.\n"
     "- O-3: the diff removes 290 lines against design 3.0's estimate of 200 to 265 (an \"about\" figure): the fold of the two\n"
     "  alias reads counts 41 removed lines and the scans 114; the added 338 are inside +290 to +420.\n",
     "## 9. The pre-build review's findings and the observations (none needs a design change or a 15th path)\n\n"
     "- O-1 (r5), review finding F1 (should-fix), fixed by correction-1: with the guard deleted for every root (decision\n"
     "  21), a root with host argument names (a CommonJS module wrapper) whose top-level `arguments` reached the kept\n"
     "  object first (decision 20) offered that object to an arrow's eval-shadow chain as a global-object-backed binding\n"
     "  (`Function == null`, not lexical), so the arrow read the global object's `arguments` (`undefined`, or a\n"
     "  ReferenceError on a checked read) where node and o3d answer `object`: a move away from node the design does not\n"
     "  predict. Design 3.1 item 1 deletes the guard \"with the root's object\", and decision 20 keeps a host root's object\n"
     "  under every option; read together (the session's reading, recorded in RB-21-actions.log), the guard goes only\n"
     "  where the root's object goes. RS L651-L655 keeps the break for a function-less root outside eval code with\n"
     "  `hostArgumentNames != null`, so the chain returns null there and the arrow branch's static lookup (VI L398-L407)\n"
     "  finds the root's object, o3d's path. Predicted outcome without a run: o3d's answer for such a root (node's\n"
     "  `object`); reach 0 on gated inputs (no step input is a CommonJS module; modules budget 0); every other root is as\n"
     "  the source writer wrote it, so no prediction of design 7-9 changes.\n"
     "- Review finding F2 (nit), recorded, no code change: design 3.1 item 3 says an arguments object built but not needed\n"
     "  is unobservable once unmapped; the R-3e-9 shape is a counterexample.\n"
     "  `function f(a){ var g = () => { var arguments; return arguments; }; var x = g(); a = 2; return x[0]; } f(1)`:\n"
     "  VisitBlock (o3d VB L108-L136, src L108-L137, unchanged but the Kind read) makes f's object for the arrow's\n"
     "  `var arguments` (RootScope.Function is f); the arrow's read reaches it by the arrow branch's static lookup; the\n"
     "  model resolves the read to the arrow's own var, so f's `ArgumentsNeeded` and `ArgumentsMapped` are false and\n"
     "  `MaterializeArgumentsBinding` builds the object unmapped (VI L527-L533). o3d answers 2, 3e answers 1, node throws a\n"
     "  TypeError (`x` is undefined): both answers away from node, reach 0 (ARGARV reaches only `3a-39`, whose block\n"
     "  function gives the arrow its own binding). With `ArgumentsVarInCells` false f's `a` may be scalar, and an unmapped\n"
     "  object reads no cell, so nothing crashes. Placed with R-3e-9 at 3g under 142a.\n"
     "- O-2, review finding F3 (nit), fixed by correction-1: design 11's message named no change to AT, which 143a adds\n"
     "  to the commit; `message-3e-c1.txt` adds after the Direct eval bullet's text \"The architecture test names the fact\n"
     "  the storage gate reads.\" (otherwise section 11's text with its one placeholder filled, as `message-3e.txt`).\n"
     "- O-3: the diff removes 288 lines against design 3.0's estimate of 200 to 265 (an \"about\" figure): the fold of the two\n"
     "  alias reads counts 41 removed lines and the scans 114; the added 344 are inside +290 to +420.\n"),
    ("- O-4: the CI-11..CI-14 rescan of this diff is `rescan-o3e.md`.\n",
     "- O-4: the CI-11..CI-14 rescan of this diff is `rescan-o3e-c1.md` (correction-1 of `rescan-o3e.md`).\n"),
]

RS = [
    ("# CI-11..CI-14 rescan of commit 3e's candidate source (b1/c3e/src) against its diff from o3d\n\n",
     "# CI-11..CI-14 rescan of commit 3e's candidate source (b1/c3e/src) against its diff from o3d, correction-1\n\n"
     "Correction-1 (2026-12-16, RB-21, after the pre-build review): this file is `rescan-o3e.md` (`3f8af301`, kept as\n"
     "written) restated for correction-1's source, whose only change is `ArgumentsChain`'s program-root guard kept at a\n"
     "root given host argument names (src RS L651-L655) with its comments; the diff is now `b1/c3e/src-vs-o3d-c1.diff`\n"
     "(`73b942f9`), whose hunks keep the same o3d line ranges. The population cross (section 2) reads only the class\n"
     "files, which have not changed, so `rescan-o3e-cross.txt` (`7393e2d5`) stands and was not rerun.\n\n"),
    ("As design 3.1 item 1 and decision 21 take it, the guard (o3d L605-608) is deleted, so an arrow's eval-shadow chain forwards to a Script's alias binding of `arguments`; a Script root no longer holds a materialised object (src VI L389-L396). |",
     "As design 3.1 item 1 and decision 21 take it, the guard (o3d L605-608) is deleted for a Script's root, so an arrow's eval-shadow chain forwards to a Script's alias binding of `arguments`; a Script root no longer holds a materialised object (src VI L389-L396). At a root given host argument names, whose object decision 20 keeps, the guard stays (src RS L651-L655, correction-1): o3d's path, no module input. |"),
    ("`ArgumentsChain`: the guard's deletion (CI-12 above) and the Kind read at L617 (value-equal);",
     "`ArgumentsChain`: the guard's deletion at every root but one given host argument names (CI-12 above; kept there by correction-1) and the Kind read at L617 (value-equal);"),
    ("only where design 3.1 item 1 and decision 21 say (the\n"
     "program-root guard, with the Script's materialised object gone),",
     "only where design 3.1 item 1 and decision 21 say (the\n"
     "program-root guard, with the Script's materialised object gone; kept at a root given host argument names, whose\n"
     "object stays, correction-1),"),
    ("the\n"
     "pre-build review weighs observation O-1 of `design-check-o3e.md` (a host-argument root's object and the chain).\n",
     "the\n"
     "pre-build review's finding on observation O-1 (a host-argument root's object and the chain) is fixed by\n"
     "correction-1 (`design-check-o3e-c1.md` section 9).\n"),
]

build("design-check-o3e.md", "design-check-o3e-c1.md", "b6c86a82", DC)
build("rescan-o3e.md", "rescan-o3e-c1.md", "3f8af301", RS)
