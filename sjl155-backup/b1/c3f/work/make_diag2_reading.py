"""Writes b1/c3f/diag-2-reading.md: c3f-diag-2 (o3f) read row by row against the final predictions file
(rb26/predictions-3f-c1.tsv, column 6 'predicted 3f'), node's answers and c3f-diag-1 (o3e). Run once with
python3 -I -B; the output is opened mode x. Every assertion below is a reading rule of the PREDICTION line."""
import hashlib, os, sys

S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155"
PRED = S + "/rb26/predictions-3f-c1.tsv"
NODE = S + "/rb24/work/design/node-answers-3f-r2.tsv"
D1 = S + "/b1/c3f/diag-1/snippets"
D2 = S + "/b1/c3f/diag-2/snippets"
OUT = S + "/b1/c3f/diag-2-reading.md"
WANT = {PRED: "8f8cb7fe9ec55d9f9cd9d589f61275faeb215ef4208b4003949c7e88cca75aae",
        NODE: "fe70d7b2ecf72742a17d03b08655567d8fa87a5196ec05a1d5e6834d1104dd43"}


def sha(p):
    return hashlib.sha256(open(p, "rb").read()).hexdigest()


for p, w in WANT.items():
    assert sha(p) == w, p

rows = [l.rstrip("\n").split("\t") for l in open(PRED, encoding="utf-8")]
head, rows = rows[0], rows[1:]
assert len(rows) == 17 and head[0] == "name" and head[5] == "predicted 3f", head
node = {}
for l in open(NODE, encoding="utf-8"):
    n, v = l.rstrip("\n").split("\t")
    pre = n + " => "
    assert v.startswith(pre)
    node[n] = v[len(pre):]

# the PREDICTION line's relations to c3f-diag-1
MOVE = {"3f-01", "3f-02", "3f-03", "3f-04", "3f-13", "3f-14", "3f-15", "3f-17"}
names1 = sorted(f for f in os.listdir(D1) if f.endswith(".out.txt"))
names2 = sorted(f for f in os.listdir(D2) if f.endswith(".out.txt"))
assert names1 == names2 and len(names2) == 17, (names1, names2)


def read(folder, name):
    t = open(os.path.join(folder, name + ".out.txt"), encoding="utf-8").read()
    ls = t.split("\n")
    assert len(ls) == 3 and ls[2] == "" and ls[1] == "# exit=0", (folder, name, ls)
    pre = name + " => "
    assert ls[0].startswith(pre), (name, ls[0])
    return ls[0][len(pre):], t


table, n_move, n_same, n_node2, n_node1 = [], 0, 0, 0, 0
for r in rows:
    name, cls, nodev, o3e_pred, basis, p3f = r[0], r[1], r[2], r[3], r[4], r[5]
    assert node[name] == nodev, name
    v1, t1 = read(D1, name)
    v2, t2 = read(D2, name)
    assert v1 == o3e_pred, (name, v1, o3e_pred)
    assert v2 == p3f, ("UNPREDICTED", name, v2, p3f)
    same = (t1 == t2)
    want_move = name[:5] in MOVE
    assert same == (not want_move), ("RELATION", name, same)
    n_move += (not same)
    n_same += same
    n_node2 += (v2 == nodev)
    n_node1 += (v1 == nodev)
    s2 = sha(os.path.join(D2, name + ".out.txt"))[:8]
    rel = "differs (moved)" if not same else "byte-equal"
    if not same:
        rel += ", toward node" if v2 == nodev else ", away from node"
    table.append((name, cls, nodev, v1, v2, p3f, rel, s2))

assert (n_move, n_same, n_node2, n_node1) == (8, 9, 13, 6), (n_move, n_same, n_node2, n_node1)


def cell(s):
    return "`" + s.replace("|", "\\|") + "`" if s != "" else "(empty)"


out = []
out.append("# c3f-diag-2 reading (SJL-15.5 B-1 redo, stage RB-28, commit 3f candidate o3f)")
out.append("")
out.append("Written by `b1/c3f/work/make_diag2_reading.py` (python3 -I -B, run once) after c3f-diag-2 exited.")
out.append("Inputs: the final predictions `rb26/predictions-3f-c1.tsv` (8f8cb7fe; column 6 'predicted 3f'),")
out.append("node's answers `rb24/work/design/node-answers-3f-r2.tsv` (fe70d7b2), c3f-diag-1 on o3e")
out.append("(`b1/c3f/diag-1/snippets`, hashes def95419) and c3f-diag-2 on o3f f95342dc (`b1/c3f/diag-2/snippets`).")
out.append("")
out.append("## 1. Run form")
out.append("")
out.append("c3f-diag-2 build=0 snippets=17 shutdown=0 warnings=0 errors=0 (its .out.txt); each of the 17 out files")
out.append("is exactly two lines, `<name> => <value>` and `# exit=0` (asserted here for diag-1 and diag-2).")
out.append("")
out.append("## 2. Row table")
out.append("")
out.append("| Draft | Class | node | o3e (c3f-diag-1) | o3f (c3f-diag-2) | predicted 3f (column 6) | against diag-1 | diag-2 out sha256 |")
out.append("|---|---|---|---|---|---|---|---|")
for t in table:
    out.append("| %s | %s | %s | %s | %s | %s | %s | %s |" % (t[0], t[1], cell(t[2]), cell(t[3]), cell(t[4]), cell(t[5]), t[6], t[7]))
out.append("")
out.append("## 3. Result")
out.append("")
out.append("- 17 of 17 rows at the predicted 3f answer (column 6 of predictions-3f-c1.tsv): no unpredicted difference,")
out.append("  so no design revision and no stop under 150a and design 7.2's rule.")
out.append("- Against c3f-diag-1: 8 rows differ, as predicted (3f-01, -02, -03, -04, -13, -14, -15 toward node;")
out.append("  3f-17 field 1 away from node under A1, its count 2 and `object` equal to diag-1); 9 rows byte-equal")
out.append("  (3f-05, -06, -07, -08, -09, -10, -11, -12, -16).")
out.append("- o3f at node's answer on %d rows (o3e %d); away on 4: 3f-07 and 3f-09 (kept, NE1's 6 half, 149a), 3f-10" % (n_node2, n_node1))
out.append("  (DIAG, `|a11|` = o3e, R-3f-4, as column 6 states) and 3f-17 (A1, listed under 148a and 153a/154a).")
out.append("- The PREDICTION line's totals sentence (RB-28-actions.log line 61) read 14 rows at node and 3 away; its")
out.append("  per-row answers, 3f-10 `|a11|` among them, are all met: a count slip in that sentence only, recorded by a")
out.append("  CORRECTION line, not a row difference.")
out.append("- Diag budget for 3f: 2 of 2 spent, no retake.")
out.append("")
with open(OUT, "x", encoding="utf-8") as f:
    f.write("\n".join(out))
print("written", OUT, len(out), "lines; moved", n_move, "same", n_same, "node o3f", n_node2, "node o3e", n_node1)
