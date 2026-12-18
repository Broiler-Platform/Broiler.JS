#!/usr/bin/env python3
"""gen.py (python3 -I): writes the B-1 probe set of the SJL-15.5 B-1 redo from defs.py, with node v22's answers.

Writes, under the b1probes folder (this script's parent's parent):
  probes/probes-b1.js   one tt(id, source) line per probe (bundle sjl-15-001's probe form; run_probes.sh PROGRAM=)
  probes/expected.tsv   id TAB expected (the answer line after "<id> => ", as run_probes.sh's answers.tsv holds it)
  manifest.tsv          name, kind, expected, expected from, purpose, required by
  held-q155-57/         the probes held for Q-155-57 (edition's answer where node v22 departs): probes-held.js,
                        expected-held.tsv, manifest-held.tsv
[S] 2026-12-11 (RB-2c, answer 100a): a run-set probe named in defs.IN_SET_EDITION takes the edition's answer (node
22's beside it in manifest.tsv, as a held probe's); every other run-set probe takes node 22's answer.
  work/node-answers.tsv every probe's node v22 answer line and the oracle's exit code
Each probe is run alone (prelude.js + its tt line + epilogue.js) by node v22 in a process of its own
(work/oracle-b1.js, vm.runInThisContext), as run_probes.sh runs one shell process per probe line.
"""
import json, os, re, subprocess, sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
sys.path.insert(0, HERE)
import defs  # noqa: E402

PRELUDE = open(os.path.join(HERE, "prelude.js"), encoding="utf-8").read()
EPILOGUE = open(os.path.join(HERE, "epilogue.js"), encoding="utf-8").read()
ID_RE = re.compile(r"^[a-z0-9][a-z0-9-]*$")


def tt_line(i, src):
    return "tt(%s, %s);" % (json.dumps(i), json.dumps(src))


def node_answer(i, line):
    one = os.path.join(HERE, "tmp", "one.js")
    with open(one, "w", encoding="utf-8") as w:
        w.write(PRELUDE + line + "\n" + EPILOGUE)
    pr = subprocess.run(["node", os.path.join(HERE, "oracle-b1.js"), one], capture_output=True, text=True, timeout=60,
                        env={"PATH": os.environ.get("PATH", "/usr/bin:/bin"), "TZ": "UTC"})
    got = None
    for l in pr.stdout.split("\n"):
        m = re.match(r"(\S+) => (.*)$", l)
        if m and m.group(1) == i:
            got = m.group(2)
            break
    return got, pr.returncode, pr.stdout


def main():
    ids = [d[0] for d in defs.P]
    assert len(ids) == len(set(ids)), "duplicate id"
    lines, rows, man, nodes = [], [], [], []
    hlines, hrows, hman = [], [], []
    for i, src, purpose, basis, exp, held in defs.P:
        assert ID_RE.match(i), i
        assert src.startswith("__reached = true; "), i
        assert "\t" not in src and "\n" not in src, i
        line = tt_line(i, src)
        assert line.startswith('tt("%s"' % i)
        got, rc, raw = node_answer(i, line)
        assert got is not None, (i, raw)
        nodes.append("%s\t%s\t%d" % (i, got, rc))
        if exp == "node":
            assert not held, i
            assert i not in defs.IN_SET_EDITION, i
            want, frm = got, "node 22"
        else:
            assert held or i in defs.IN_SET_EDITION, i
            assert not (held and i in defs.IN_SET_EDITION), i
            want = exp[len("edition:"):]
            assert want != got, (i, "node agrees; no need to hold")
            frm = "the edition (node 22 answers %s%s)" % (got, "; " + defs.FROM[i] if i in getattr(defs, "FROM", {}) else "")
        (hlines if held else lines).append(line)
        (hrows if held else rows).append("%s\t%s" % (i, want))
        (hman if held else man).append("\t".join([i, "script", want, frm, purpose, basis]))
    head = ("// SJL-15.5 B-1 redo: new B-1 probes (answer 89a), written 2026-12-11 at stage RB-1b, paper, before any run.\n"
            "// Run as bundle sjl-15-001's probes are: prelude.js + one tt(id, source) line + epilogue.js per probe, by\n"
            "// run_probes.sh with PROGRAM=probes-b1.js (the stage scripts' run_b1_probes). Expected answers: expected.tsv.\n"
            "// [S] 2026-12-11, RB-2c: de3-param-initialiser-var-arguments added by answer 100a (Q-155-57) at the edition's\n"
            "// answer \"SyntaxError\" (node 22 answers \"2\"; manifest.tsv). Every other probe's expected answer is node 22's.\n")
    hhead = ("// SJL-15.5 B-1 redo: B-1 probes HELD for owner question Q-155-57 (drafted 2026-12-11, not asked, not decided).\n"
             "// Not in the run set. Each records the edition's answer where node 22 departs from it; added to probes/ before\n"
             "// the set is hashed only if Q-155-57 is answered so.\n"
             "// [S] 2026-12-11, RB-2c: Q-155-57 answered 100a (\"Add the pinned one\"): de3-param-initialiser-var-arguments\n"
             "// moved to probes/; these five stay out (K14's arrow read before its block function unchecked at step d).\n")
    os.makedirs(os.path.join(ROOT, "held-q155-57"), exist_ok=True)
    for d, hd, ls, rs in ((os.path.join(ROOT, "probes"), head, lines, rows), (os.path.join(ROOT, "held-q155-57"), hhead, hlines, hrows)):
        name = "probes-b1.js" if d.endswith("probes") else "probes-held.js"
        with open(os.path.join(d, name), "w", encoding="utf-8") as w:
            w.write(hd + "\n".join(ls) + "\n")
        with open(os.path.join(d, "expected.tsv" if d.endswith("probes") else "expected-held.tsv"), "w", encoding="utf-8") as w:
            w.write("id\texpected\n" + "\n".join(rs) + "\n")
    hdr = "name\tkind\texpected\texpected from\tpurpose\trequired by\n"
    with open(os.path.join(ROOT, "manifest.tsv"), "w", encoding="utf-8") as w:
        w.write(hdr + "\n".join(man) + "\n")
    with open(os.path.join(ROOT, "held-q155-57", "manifest-held.tsv"), "w", encoding="utf-8") as w:
        w.write(hdr + "\n".join(hman) + "\n")
    with open(os.path.join(HERE, "node-answers.tsv"), "w", encoding="utf-8") as w:
        w.write("id\tnode v22 answer\toracle rc\n" + "\n".join(nodes) + "\n")
    print("probes: %d run set, %d held" % (len(lines), len(hlines)))


if __name__ == "__main__":
    main()
