#!/usr/bin/env python3
"""xxxvii-check.py (v13 fix 7, ruling (xxxvii)): each answer-pattern family mk-admit-v13.py writes, read against a real
row of the reference ($REF) or of commit 1's first taking (b1/c1), with check-step-v13.py's own matcher (imported from
the listed file, never run as a step). Where no real row of the moved side exists, the side is built from the writer's
code at 783e5759 (marked 'code form'). Read-only; prints a TSV table."""
import gzip, importlib.util, sys
S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155"
spec = importlib.util.spec_from_file_location("cs", S + "/v13/scripts/check-step-v13.py")
cs = importlib.util.module_from_spec(spec); spec.loader.exec_module(cs)
admit = cs.load_admit(sys.argv[1])
def rows(p):
    d = {}
    for l in open(p, encoding="utf-8"):
        f = l.rstrip("\n").split("\t"); d[f[0]] = f[1]
    return d
R = {s: rows("%s/ref/%s/rows.tsv" % (S, s)) for s in "abd"}
C = {s: rows("%s/b1/c1/%s/rows.tsv" % (S, s)) for s in "abd"}
def row_of(step, key, src):
    m = [x for x in admit if x[0] == step and x[1] == key and x[4].startswith(src)]
    if not m:
        m = [x for x in admit if x[0] == step and cs.fnmatch.fnmatchcase(key, x[1]) and x[4].startswith(src)]
    assert m, (step, key, src)
    return m[0]
out = [("family", "rows", "list row (where)", "reference pattern", "answer pattern", "real ref", "real now", "origin", "match")]
def fam(name, n, step, key, src, ref, now, origin):
    r = row_of(step, key, src)
    ok = cs.pair_ok(r[2], r[3], ref, now)
    out.append((name, str(n), r[5], r[2], r[3], ref, now, origin, "yes" if ok else "NO"))
# the 698 part-c-p-moves rows (a, b), 12-04b's (a, b), K and P class M, K accepted/crashed, 12-05, 41c, vectors, probes
k = "a|P|J000916|strict"; fam("a P accepted->refused (part-c-p-moves.tsv)", 698, "a", k, "part-c-p-moves", R["a"][k], C["a"][k], "real: ref/a, b1/c1/a")
k = "b|dump|J000916|strict"; fam("b dump accepted->refused (part-c-p-moves.tsv)", 698, "b", k, "part-c-p-moves", R["b"][k], C["b"][k], "real: ref/b, b1/c1/b")
k = "a|P|J000916|strict"; fam("a P accepted->refused with type and message (12-04b)", 4, "a", k, "predeclared-addendum-2026-12-04b", R["a"][k], C["a"][k], "real: ref/a, b1/c1/a")
k = "b|dump|J000916|strict"; fam("b dump accepted->refused (12-04b)", 4, "b", k, "predeclared-addendum-2026-12-04b", R["b"][k], C["b"][k], "real: ref/b, b1/c1/b")
k = "a|P|T041624|module"; fam("a P refused =M (3.2)", 3, "a", k, "predeclared.md 1, 3.2", R["a"][k], C["a"][k], "real: ref/a, b1/c1/a")
k = "a|K|J000916|strict"; fam("a K refused =M (3.2/3.3)", 3, "a", k, "predeclared.md 1, 3.2", R["a"][k], C["a"][k], "real: ref/a, b1/c1/a")
k = "a|K|J000011|strict"; fam("a K accepted->refused (3.3)", 3, "a", k, "predeclared.md 3.3: K accepted", R["a"][k], C["a"][k], "real: ref/a, b1/c1/a")
kc = sorted(x for x in R["a"] if x.startswith("a|K|") and R["a"][x].startswith("crashed|"))[0]
fam("a K crashed->refused (3.3)", 3, "a", kc, "predeclared.md 3.3: K crashed", R["a"][kc], "refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|x",
    "ref real (%s); now code form (Entries.cs Outcome(Refused, type, message))" % kc)
k12 = [x for x in admit if x[0] == "a" and x[4].startswith("predeclared-addendum-2026-12-05")][0][1]
fam("a K refused->accepted (12-05)", 2, "a", k12, "predeclared-addendum-2026-12-05", R["a"][k12], "accepted|-|-", "ref real (%s); now the real accepted form (ref/a)" % k12)
ku = [x for x in admit if x[0] == "b" and x[1].startswith("b|unclassified|K|")][0][1]
fam("b unclassified K refused->accepted (12-05)", 2, "b", ku, "predeclared-addendum-2026-12-05",
    "refused Broiler.JavaScript.Runtime.JSException:SyntaxError", "accepted -", "code form (classify_c.py 6477d52f L312: ' '.join(x[:2]) of each side)")
kd = "b|dump|J000001|strict"
h = R["b"][kd].split("|")
fam("b dump pass column =PASSABSENT (41c)", 1, "b", kd, "predeclared.md 3.4", R["b"][kd], "%s|%s|absent|-" % (h[0], h[1]),
    "ref real; now code form (Program.cs DumpOne L216 'absent', '-')")
k = "d|vec|semantics/arguments/ee0130/0005"; fam("d vec classified-divergence->match (part-e.tsv)", 34, "d", k, "part-e.tsv", R["d"][k], C["d"][k], "real: ref/d, b1/c1/d")
k = "d|vec|syntax/functions-and-classes/ee0097/0001"
fam("d vec classified-divergence->match (12-06, 53a)", 3, "d", k, "predeclared-addendum-2026-12-06", R["d"][k],
    "match (divergence no longer holds)|value: f64:0x4000000000000000", "ref real; now code form (VectorRun.Report; commit 2 moves it)")
k = "d|probe|T004-EE0018-top" if "d|probe|T004-EE0018-top" in C["d"] else None
k = [x for x in admit if x[0] == "d" and x[1].startswith("d|probe|") and x[3].startswith("glob:THROWS (template)") and C["d"].get(x[1]) != R["d"].get(x[1])][0][1]
fam("d probe -> THROWS (template) SyntaxError* (probes.tsv)", 83, "d", k, "probes.tsv", R["d"][k], C["d"][k], "real: ref/d, b1/c1/d")
k = "d|probe|V046-EA0006"; fam("d probe -> THROWS SyntaxError* (probes.tsv)", 1, "d", k, "probes.tsv", R["d"][k], C["d"][k], "real: ref/d, b1/c1/d")
for k, now in (("d|probe|V010-FF4", '"2,1"'), ("d|probe|V015-FF5", "1"), ("d|probe|V039-NE1", '"f"'), ("d|probe|V041-NE1", '"a"'), ("d|probe|V042-NE1", '"x"')):
    fam("d probe -> exact answer (probes.tsv)", 1, "d", k, "probes.tsv", R["d"][k], now, "ref real (string quoted / number bare, prelude.js show/q); now the specification's answer in that form (commit 3 moves it)")
k = "d|probe|V047-EA0007"; fam("d probe THROWS =MSG (probe-msgs.tsv)", 39, "d", k, "probe-msgs.tsv", R["d"][k], C["d"][k], "real: ref/d, b1/c1/d")
# part C row limits (step b): the real classify_c differences against the list's partc-row lines
lim = cs.partc_limits(admit)
def pc(name, n, f, origin):
    entry, i, v, kind, base, after, cls, basis = f[0], f[1], f[2], f[3], f[4], f[5], f[10], f[11]
    ev = "%s|%s|%s" % (entry, i, v)
    import re
    m = re.match(r"row (\S+)", basis); row = m.group(1) if m else "?"
    rules = [(spec, w) for kg, mv, spec, w in lim if spec != "none" and mv == "%s->%s" % (base, after) and cs.fnmatch.fnmatchcase(ev, kg)]
    ok = any(cs.partc_spec_ok(spec, cls, row) for spec, _ in rules)
    out.append((name, str(n), ";".join(w for _, w in rules)[:60], "%s->%s" % (base, after), ";".join(s for s, _ in rules)[:60], ev, "%s %s row %s" % (kind, cls, row), origin, "yes" if ok else "NO"))
def diffs(p):
    return [l.split("\t") for l in gzip.open(p, "rt", encoding="utf-8").read().split("\n")[1:] if l]
dP = diffs(S + "/b1/c1/b/classify-ref/differences.tsv.gz"); dK = diffs(S + "/b1/c1/b/classify-ref-k/differences.tsv.gz")
pc("partc-row P accepted->refused, rows (part-c-p-moves.tsv)", 698, [f for f in dP if f[0] == "P" and f[3] == "outcome" and f[10] == "E"][0], "real: b1/c1/b/classify-ref")
pc("partc-row P accepted->refused, row EE0162 (12-04b)", 4, [f for f in dP if f[0] == "P" and f[1] == "J000916" and f[2] == "strict"][0], "real: b1/c1/b/classify-ref")
pc("partc-row K accepted->refused, C1 rows or T (3.3)", 1, [f for f in dK if f[0] == "K" and f[3] == "outcome" and f[10] == "C1"][0], "real: b1/c1/b/classify-ref-k")
pc("partc-row K accepted->refused, T (3.3)", 1, [f for f in dK if f[0] == "K" and f[3] == "outcome" and f[10] == "T"][0], "real: b1/c1/b/classify-ref-k")
pc("partc-row K crashed->refused, C1 another-error rows (3.3)", 1, ["K", "T000000", "strict", "outcome", "crashed", "refused", "-", "-", "-", "-", "C1", "row EE0076 by the library's code X"],
   "code form (classify_c.py 6477d52f L310 and by_row: frm crashed, class C1)")
nr = [x for x in lim if x[2] == "none"]
out.append(("partc-row raw/json none (3.5)", "2", ";".join(x[3] for x in nr), "*", "none", "P|<id>|raw, K|<id>|json", "no raw or json line in either real differences file: %d" % sum(1 for f in dP + dK if f[2] in ("raw", "json")),
            "real: b1/c1/b/classify-ref(-k); key form 'entry|id|variant' (check-step L497)", "yes" if all(cs.fnmatch.fnmatchcase("P|X|raw", x[0]) or cs.fnmatch.fnmatchcase("K|X|json", x[0]) for x in nr) else "NO"))
for r in out:
    print("\t".join(r))
