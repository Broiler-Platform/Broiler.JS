# RB-24 designer, paper only: restates check-step-v13.py load_allow's form checks (5 fields; step d; a d| key; answers
# different; a design reference; each (step, key, prev) once) on the allow draft, and checks each row's previous answer
# against b1/c3e-g/d/rows.tsv and its new answer against admit-v13.tsv's exact answer. Run (cwd rb24/work/design):
#   python3 -I -B check_allow_form.py <allow draft> <c3e-g d rows.tsv> <admit-v13.tsv>
import sys
allow, rows, admit = sys.argv[1:4]
prev = {}
for l in open(rows, encoding="utf-8"):
    f = l.rstrip("\n").split("\t")
    prev[f[0]] = f[1]
adm = {}
for n, l in enumerate(open(admit, encoding="utf-8"), start=1):
    f = l.rstrip("\n").split("\t")
    if len(f) >= 4 and f[0] == "d":
        adm[f[1]] = (f[3], n)
seen, ok = set(), True
for n, l in enumerate(open(allow, encoding="utf-8"), start=1):
    if not l.strip() or l.startswith("#"):
        continue
    f = l.rstrip("\n").split("\t")
    st, key, pa, na, ref = f if len(f) == 5 else (None,) * 5
    bad = []
    if len(f) != 5: bad.append("fields %d" % len(f))
    elif st != "d" or not key.startswith("d|"): bad.append("step/key")
    elif pa == na: bad.append("answers equal")
    elif not ref.strip(): bad.append("no reference")
    elif (st, key, pa) in seen: bad.append("duplicate")
    else:
        seen.add((st, key, pa))
        if prev.get(key) != pa: bad.append("prev %r != 3e %r" % (pa, prev.get(key)))
        a = adm.get(key)
        if not a or a[0] != "exact:" + na: bad.append("not admitted exact:%s (%r)" % (na, a))
    ok = ok and not bad
    print("%d %s %s %s -> %s: %s" % (n, st, key, pa, na, "OK (admit L%d)" % adm[key][1] if not bad else "BAD " + "; ".join(bad)))
sys.exit(0 if ok else 1)
