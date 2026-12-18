#!/usr/bin/env python3
"""gen_probes3b.py (python3 -I), RB-2c, paper only, 2026-12-11 [S]: the B-1 probes commit 3b's design proposes, written
from the merged words of rows RS1, RS2 and RS3 (correspondence.tsv at 18345e2b) and the merged step-c test
Issue921EvalWithOrderingTests, never from a window-1 probe's name or text (answer 95a; the 89a dated text). Each is run
alone, as RB-1b's gen.py and RB-2b's gen_probes3a.py run theirs: RB-1b's prelude.js + one tt(id, source) line +
epilogue.js, by RB-1b's oracle-b1.js under node v22 (read from s155/b1probes/work/, not changed). A probe runs as
indirect eval code (tt), so none reaches the Script-alias half of RS3 (isDirectEvalCompilation is set there); each
twins a snippet of snippets-3b/. Writes under rb2c/b1probes-3b/: probes-3b.js, expected-3b.tsv, manifest-3b.tsv.
Revised 2026-12-11 by RB-2c's review fixer [S]: rs3-host-argument-names renamed rs1-function-ctor-params-static and
re-labelled a Static-parameter control (the Function constructor passes no argsList: JSFunction.CreateDynamicFunction
compiles a whole function expression). Pre-fix copy: rb2c/work/pre-fix-rb2c/work/gen_probes3b.py.
Run: python3 -I gen_probes3b.py <s155/b1probes/work> <rb2c/b1probes-3b> <rb2c/work/tmp>
"""
import json, os, re, subprocess, sys

B1, OUT, TMP = sys.argv[1], sys.argv[2], sys.argv[3]
os.makedirs(OUT, exist_ok=True)
os.makedirs(TMP, exist_ok=True)
PRELUDE = open(os.path.join(B1, "prelude.js"), encoding="utf-8").read()
EPILOGUE = open(os.path.join(B1, "epilogue.js"), encoding="utf-8").read()
P = [
    ("rs1-function-ctor-params-static",
     "__reached = true; var h = new Function('a', 'undefined', 'return a + \":\" + typeof undefined;'); h(1, 2)",
     "the Function constructor's parameters, undefined among them, are real parameters of the function it compiles (Static answers; undefined not folded)",
     "RS1 (Static resolution); JSFunction.CreateDynamicFunction (no argsList); design-3b 3.1, 3.2; not IsHostArgumentName's reach; twin 3b-09", "high"),
    ("rs2-with-closure-reads-with-object",
     "__reached = true; function m(x) { with ({ x: 9000 }) return function (y) { return x + y; }; } m(3)(10)",
     "a closure made in a with reads the with object's binding (the run-time with lookup stays)",
     "RS2 (With); Issue921EvalWithOrderingTests.ClosureInWithWithoutEvalIsUnaffected; design-3b 3.4; twin 3b-12", "high"),
    ("rs1-eval-own-var-nested-reader",
     "__reached = true; var e = 'outer'; function g() { var e = 'e'; eval(''); return (function () { return e; })(); } g()",
     "a binding the eval-boundary function declares itself, read from a nested function, is Static: no eval shadow",
     "RS1 (Static resolution); RS2 (SloppyDirectEval); design-3b 3.3 (M1 restored); twin 3b-06", "high"),
]
lines, rows, mrows = [], [], []
for i, src, purpose, req, conf in P:
    assert re.match(r"^[a-z0-9][a-z0-9-]*$", i)
    line = "tt(%s, %s);" % (json.dumps(i), json.dumps(src))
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
    lines.append(line)
    rows.append("%s\t%s" % (i, got))
    mrows.append("\t".join([i, "script", got, "node v22", purpose, req + "; base answer equal to node's: " + conf + " [inference]"]))
hdr = ("// SJL-15.5 B-1 redo: B-1 probes proposed by commit 3b's design (RB-2c, 2026-12-11, paper), to be added to\n"
       "// s155/b1probes/ before the set is hashed, before RB-4. Written from the merged words of rows RS1, RS2 and RS3 and\n"
       "// the merged test Issue921EvalWithOrderingTests (answer 95a): no window-1 name or text. Expected answers: node v22's\n"
       "// (expected-3b.tsv); each expected not to move at any commit (99a).\n")
open(os.path.join(OUT, "probes-3b.js"), "w", encoding="utf-8").write(hdr + "\n".join(lines) + "\n")
open(os.path.join(OUT, "expected-3b.tsv"), "w", encoding="utf-8").write("id\texpected\n" + "\n".join(rows) + "\n")
open(os.path.join(OUT, "manifest-3b.tsv"), "w", encoding="utf-8").write(
    "name\tkind\texpected\texpected from\tpurpose\trequired by\n" + "\n".join(mrows) + "\n")
print("\n".join(rows))
