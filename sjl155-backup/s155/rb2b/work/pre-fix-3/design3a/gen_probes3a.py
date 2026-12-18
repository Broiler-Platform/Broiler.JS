#!/usr/bin/env python3
"""gen_probes3a.py (python3 -I), RB-2b, paper only, 2026-12-11: the B-1 probes commit 3a's design proposes, written from
the merged words (rows RS2 and FF5 of correspondence.tsv, K14's entry of the predeclared list, the model's
DynamicReason text), never from a window-1 probe's name or text (answer 95a). Each is run alone, as RB-1b's gen.py runs
its probes: RB-1b's prelude.js + one tt(id, source) line + epilogue.js, by RB-1b's oracle-b1.js under node v22 (read
from s155/b1probes/work/, not changed). Writes under rb2b/b1probes-3a/: probes-3a.js, expected-3a.tsv, manifest-3a.tsv.

Revised by RB-2b's fixer (2026-12-11, after the three-lens review; [S]): every probe twins a snippet of snippets-3a/, so a
probe adds only the risk of a stop at commit 1 (99a); only the four whose commit-2 answer equal to node's is "high" are
proposed (probes-3a.js, expected-3a.tsv, manifest-3a.tsv); the other five are held, with their reason, under
held-3a/ (probes-held-3a.js, expected-held-3a.tsv, manifest-held-3a.tsv), for the session to add only after the
reference's and commit 2's step d have read their twins (design-3a.md section 6).
"""
import json, os, re, subprocess, sys

B1 = sys.argv[1]      # s155/b1probes/work
OUT = sys.argv[2]     # rb2b/b1probes-3a
TMP = sys.argv[3]     # rb2b/work/design3a/tmp
os.makedirs(OUT, exist_ok=True)
os.makedirs(TMP, exist_ok=True)
PRELUDE = open(os.path.join(B1, "prelude.js"), encoding="utf-8").read()
EPILOGUE = open(os.path.join(B1, "epilogue.js"), encoding="utf-8").read()

P = [
    ("rs2-arrow-block-arguments-enclosing",
     "__reached = true; function f() { var g = () => { { function arguments() {} } return typeof arguments; }; var r = g(); return r + '|' + typeof arguments; } f(1)",
     "an arrow's block function arguments sets a binding of the arrow, not the enclosing function's arguments",
     "K14 (predeclared list section 7); RS2 (Dynamic, BlockFunction); design-3a 3.5; answer 95a", "medium-high"),
    ("rs2-arrow-block-arguments-program",
     "__reached = true; var r = (() => { { function arguments() {} } return typeof arguments; })(); r + '|' + typeof globalThis.arguments",
     "the same arrow in global code: no property arguments is made on the global object (read by property, so that the base's own lowering of a global-code arguments read is not measured)",
     "K14; RS2; design-3a 3.5 (the holder's outer binding at program scope); answer 95a", "medium"),
    ("rs2-function-block-arguments-eval",
     "__reached = true; function f() { { function arguments() {} } return typeof arguments + '|' + eval('typeof arguments'); } f()",
     "a simple function's copy-out of a block function arguments, read directly and by its direct eval (Static, answer 53b)",
     "K14; AB1 (53b's alias test); design-3a 3.5; answer 95a", "high"),
    ("rs2-strict-arrow-eval-var",
     "__reached = true; function f() { 'use strict'; var g = () => { eval('var z = 1'); return typeof z; }; return g(); } f()",
     "strict eval code in an arrow keeps its own variable environment (no Dynamic answer)",
     "RS2 (SloppyDirectEval only); FF5; design-3a 3.3", "high"),
    ("rs2-arrow-param-eval-arguments",
     "__reached = true; var f = (p = eval(\"var arguments = 'param'\"), q = () => arguments) => arguments; f() + '|' + typeof globalThis.arguments",
     "an arrow's parameter eval declares arguments in the arrow's environment; the global object gains no property arguments",
     "FF5 (per function and arrow); RS2 (an arrow's arguments under its own sloppy direct eval, 74a); design-3a 3.3, 3.4", "high"),
    ("rs2-with-direct-eval",
     "__reached = true; var o = { x: 'o' }; function f() { var x = 'f'; with (o) { return eval('x'); } } f()",
     "a direct eval under with reads the object environment first (with stays the run-time lookup at 3a)",
     "RS2 (With); probe V018's row; design-3a 3.7", "high"),
    ("rs2-arrow-eval-shadowed-var",
     "__reached = true; function f() { var x = 1; var g = () => { eval('var x = 2'); return x; }; return g() + ':' + x; } f()",
     "an arrow naming x in its own code: its eval's var x is the arrow's, the enclosing x keeps 1",
     "FF5 (the arrow's eval, row FF5's text); design-3a 3.3", "medium"),
    ("rs2-arrow-eval-closure",
     "__reached = true; function f() { var g = () => { eval('var y = 3'); return () => y; }; var k = g(); return k() + ':' + typeof y; } f()",
     "a closure over an arrow's eval-declared var keeps it after the arrow returned; it is not visible outside the arrow",
     "FF5; RS2 (SloppyDirectEval); design-3a 3.3", "medium"),
    ("rs2-for-let-direct-eval",
     "__reached = true; var r = []; for (let i = 0; i < 3; i++) { r.push(() => eval('i')); } r.map(function (g) { return g(); }).join()",
     "a direct eval reads a for-let iteration binding (the for-loop pass's temporaries share a real token's offset: the map's key rule)",
     "74a (the offset map, throwing on collision); design-3a 3.2 (H-1)", "medium-high"),
]


def tt_line(i, src):
    return "tt(%s, %s);" % (json.dumps(i), json.dumps(src))


HELD = {
    "rs2-arrow-block-arguments-enclosing": "medium-high only: whether the base's arrow Annex B var leaves the enclosing arguments untouched is read, not run; twin 3a-09",
    "rs2-arrow-block-arguments-program": "medium only (the base's program-scope route); twin 3a-10",
    "rs2-arrow-eval-shadowed-var": "the base most likely answers 2:2 (the eval's var reaches the enclosing x through the overlay; review of 2026-12-11), a DIFF at the reference and commit 1; twin 3a-32, a designed move",
    "rs2-arrow-eval-closure": "the base most likely answers 3:number (the eval's var takes the global path), a DIFF at the reference and commit 1, and 3a moves it again (residual R-3a-1); twin 3a-18",
    "rs2-for-let-direct-eval": "medium-high only (the for-loop pass's temporaries); twin 3a-29",
}
rows, mrows, lines = [], [], []
hrows, hmrows, hlines = [], [], []
for i, src, purpose, req, conf in P:
    assert re.match(r"^[a-z0-9][a-z0-9-]*$", i)
    line = tt_line(i, src)
    one = os.path.join(TMP, "one.js")
    with open(one, "w", encoding="utf-8") as w:
        w.write(PRELUDE + line + "\n" + EPILOGUE)
    pr = subprocess.run(["node", os.path.join(B1, "oracle-b1.js"), one], capture_output=True, text=True, timeout=60,
                        env={"PATH": os.environ.get("PATH", "/usr/bin:/bin"), "TZ": "UTC"})
    got = None
    for l in pr.stdout.split("\n"):
        m = re.match(r"(\S+) => (.*)$", l)
        if m and m.group(1) == i:
            got = m.group(2)
    assert got is not None and pr.returncode == 0, (i, pr.stdout, pr.stderr)
    if i in HELD:
        hlines.append(line)
        hrows.append("%s\t%s" % (i, got))
        hmrows.append("\t".join([i, "script", got, "node v22", purpose, req + "; base answer equal to node's: " + conf + " [inference]; HELD: " + HELD[i]]))
        continue
    lines.append(line)
    rows.append("%s\t%s" % (i, got))
    mrows.append("\t".join([i, "script", got, "node v22", purpose, req + "; base answer equal to node's: " + conf + " [inference]"]))

hdr = ("// SJL-15.5 B-1 redo: B-1 probes proposed by commit 3a's design (RB-2b, 2026-12-11, paper), to be added to\n"
       "// s155/b1probes/ before the set is hashed, before RB-4 (four, after the fixer held five: held-3a/). Written from the merged words of rows RS2, FF5 and K14's entry\n"
       "// (answer 95a): no window-1 name or text. Expected answers: node v22's (expected-3a.tsv); each expected not to move.\n")
open(os.path.join(OUT, "probes-3a.js"), "w", encoding="utf-8").write(hdr + "\n".join(lines) + "\n")
open(os.path.join(OUT, "expected-3a.tsv"), "w", encoding="utf-8").write("id\texpected\n" + "\n".join(rows) + "\n")
open(os.path.join(OUT, "manifest-3a.tsv"), "w", encoding="utf-8").write(
    "name\tkind\texpected\texpected from\tpurpose\trequired by\n" + "\n".join(mrows) + "\n")
HD = os.path.join(OUT, "held-3a")
os.makedirs(HD, exist_ok=True)
hhdr = ("// SJL-15.5 B-1 redo: B-1 probes drafted by commit 3a's design (RB-2b, 2026-12-11, paper) and HELD by its fixer [S]: not\n"
        "// proposed for the set hashed before RB-4 (manifest-held-3a.tsv gives each reason). Written from the merged words of rows\n"
        "// RS2, FF5 and K14's entry (answer 95a): no window-1 name or text. Expected answers: node v22's.\n")
open(os.path.join(HD, "probes-held-3a.js"), "w", encoding="utf-8").write(hhdr + "\n".join(hlines) + "\n")
open(os.path.join(HD, "expected-held-3a.tsv"), "w", encoding="utf-8").write("id\texpected\n" + "\n".join(hrows) + "\n")
open(os.path.join(HD, "manifest-held-3a.tsv"), "w", encoding="utf-8").write(
    "name\tkind\texpected\texpected from\tpurpose\trequired by\n" + "\n".join(hmrows) + "\n")
print("\n".join(rows)); print("held:"); print("\n".join(hrows))
