"""RB-32 reader (tests-and-moves): compare the bundle probes' answers at a step-d folder with the
merged answers.tsv's specification column (read from a file given on the command line).
Usage: probe_vs_spec.py <merged answers.tsv> <step-d answers.tsv> [<ref answers.tsv>]
Prints one line per probe whose answer differs from the specification's (class-level: a THROWS spec
matches a THROWS answer of the same error name)."""
import sys


def load(path, key=0):
    rows = {}
    with open(path, encoding="utf-8") as f:
        head = f.readline().rstrip("\n").split("\t")
        for line in f:
            p = line.rstrip("\n").split("\t")
            rows[p[0]] = dict(zip(head, p))
    return rows


def norm_spec(spec, ans):
    if spec.startswith("THROWS"):
        # e.g. 'THROWS (template) SyntaxError' vs 'THROWS (template) SyntaxError: msg'
        return ans.startswith(spec + ":") or ans == spec
    return spec == ans


merged = load(sys.argv[1])
now = load(sys.argv[2])
ref = load(sys.argv[3]) if len(sys.argv) > 3 else {}
same = differ = 0
for pid, m in merged.items():
    a = now.get(pid, {}).get("answer")
    spec = m.get("specification", "")
    if a is None:
        print("MISSING", pid)
        continue
    if norm_spec(spec, a):
        same += 1
    else:
        differ += 1
        r = ref.get(pid, {}).get("answer", "-")
        print("\t".join(["DIFF", pid, m.get("correspondence", ""), m.get("catalogue", ""),
                         "spec=" + spec, "now=" + a[:160], "ref=" + r[:120]]))
print("SUMMARY same=%d differ=%d" % (same, differ))
