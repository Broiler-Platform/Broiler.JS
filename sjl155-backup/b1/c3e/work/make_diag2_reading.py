"""RB-21 implementer: writes b1/c3e/diag-2-reading.md from the c3e-diag-2 and c3e-diag-1 outputs (read only), the
prediction table of diag-1-reading.md ('What c3e-diag-2 must show'), node's answers and the design's rows. Run once:
python3 -I -B work/make_diag2_reading.py, cwd b1/c3e. Opens the reading with mode "x"."""
import filecmp, hashlib, os

S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/"
E = S + "b1/c3e/"
rows = [l.rstrip("\n").split("\t") for l in open(S + "rb20/snippets-3e/expected-rows.tsv", encoding="utf-8")][1:]
node = {}
for l in open(S + "rb20/work/design/node-answers-r2.tsv", encoding="utf-8"):
    if l.strip():
        k, v = l.rstrip("\n").split("\t")
        node[k] = v.split(" => ", 1)[1]
pred, rel = {}, {}
f = 0
for l in open(E + "diag-1-reading.md", encoding="utf-8"):
    if l.startswith("## What c3e-diag-2"):
        f = 1
    elif f and l.startswith("| 3e-"):
        c = [x.strip() for x in l.strip().strip("|").split("|")]
        # the value cell may hold '|' characters inside backticks: rebuild it
        line = l.strip()[2:-2]
        name, rest = line.split(" | ", 1)
        val, r = rest.rsplit(" | ", 1)
        pred[name] = val.strip("`")
        rel[name] = r
assert len(pred) == 29, len(pred)

def answers(folder):
    out = {}
    for fn in sorted(os.listdir(folder)):
        n = fn[:-8]
        L = open(os.path.join(folder, fn), encoding="utf-8").read().split("\n")
        assert len(L) == 3 and L[2] == "" and L[1] == "# exit=0" and L[0].startswith(n + " => "), n
        out[n] = L[0][len(n) + 4:]
    return out

d1, d2 = answers(E + "diag-1/snippets"), answers(E + "diag-2/snippets")
assert sorted(d1) == sorted(d2) == [r[0] for r in rows]
same = {n: filecmp.cmp(E + "diag-1/snippets/" + n + ".out.txt", E + "diag-2/snippets/" + n + ".out.txt", shallow=False)
        for n in d2}
bad = []
for n in d2:
    if d2[n] != pred[n]:
        bad.append(n)
    if same[n] != (rel[n] == "equal"):
        bad.append(n)
assert not bad, bad

def sha(p):
    return hashlib.sha256(open(p, "rb").read()).hexdigest()[:8]

with open(E + "diag-2-reading.md", "x", encoding="utf-8") as fo:
    w = fo.write
    w("# c3e-diag-2 reading: the 29 snippets-3e drafts on 3e's candidate o3e, row by row (144a)\n\n")
    w("Run: `b1/c3e/diag-2` (hashes.txt ff56b070, -c OK), of o3e 9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a (tree 92225fbd),\n")
    w("by `b1/c3e/diag-2-command.txt` 277b7524 (diag-1's file with only the commit, the label and the out folder changed).\n")
    w("run-v13.sh rc 0; 'c3e-diag-2 build=0 snippets=29 shutdown=0 warnings=0 errors=0'; diagnostics 0 lines; snippet sums\n")
    w("29 OK; wall 100.9 s (runs.tsv). Compared with the prediction (RB-21-actions.log line 63, from the table of\n")
    w("`diag-1-reading.md` b4340fce) and with c3e-diag-1 (`b1/c3e/diag-1`, hashes.txt 5d390ccc) by cmp of each out file.\n\n")
    w("Every out file holds exactly two lines, '<name> => <value>' and '# exit=0' (asserted). No Stack overflow, Aborted or\n")
    w("System.*Exception line (grep -l: 0).\n\n")
    w("## Rows\n\n")
    w("| Snippet | Class | node | o3d (diag-1) | o3e (diag-2) | predicted | as predicted | cmp with diag-1 | o3e out sum |\n")
    w("|---|---|---|---|---|---|---|---|---|\n")
    for r in rows:
        n = r[0]
        w("| %s | %s | `%s` | `%s` | `%s` | `%s` | yes | %s | %s |\n" % (
            n, r[1], node[n], d1[n], d2[n], pred[n], "same" if same[n] else "differs", sha(E + "diag-2/snippets/" + n + ".out.txt")))
    nd = sum(1 for n in d2 if not same[n])
    at_node = sum(1 for n in d2 if d2[n] == node[n])
    w("\n## Result\n\n")
    w("- 29 of 29 rows give the predicted answer; %d differ from c3e-diag-1 and %d are byte-equal to it, exactly as\n" % (nd, 29 - nd))
    w("  predicted (the differing ones: %s).\n" % ", ".join(n[:5] for n in d2 if not same[n]))
    w("- Every differing row moves toward node: %s.\n" % ", ".join(
        n[:5] + (" (outer() only)" if n.startswith("3e-08") else "") for n in d2 if not same[n]))
    w("- o3e at node's answer: %d rows (o3d: 16); away from node: %d: 3e-08 (outer2's field, `object`, the edition's and\n" % (at_node, 29 - at_node))
    w("  the model's, design L575-580) and 3e-09 (g's field, `number`, as at o3d; unchanged against 3d).\n")
    w("- The two open rows: 3e-23 `undefined` (node; o3d `function`), 3e-29 `e|top|set|set` (node, as at o3d): read and\n")
    w("  recorded, each at its stated prediction.\n")
    w("- No unpredicted difference, so under 144a there is no design revision and no stop.\n")
print("rows", len(d2), "differ", nd, "at node", at_node)
