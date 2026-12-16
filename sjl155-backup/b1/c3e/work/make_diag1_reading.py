"""RB-21 implementer: writes b1/c3e/diag-1-reading.md from the c3e-diag-1 outputs (read only), the design's rows and
node's answers. Run once: python3 -I -B work/make_diag1_reading.py, cwd b1/c3e. Opens the reading with mode "x"."""
import os

S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/"
rows = [l.rstrip("\n").split("\t") for l in open(S + "rb20/snippets-3e/expected-rows.tsv", encoding="utf-8")][1:]
node = {}
for l in open(S + "rb20/work/design/node-answers-r2.tsv", encoding="utf-8"):
    if l.strip():
        k, v = l.rstrip("\n").split("\t")
        node[k] = v.split(" => ", 1)[1]
D = S + "b1/c3e/diag-1/snippets/"
names = sorted(f[:-8] for f in os.listdir(D))
assert names == [r[0] for r in rows] and len(names) == 29
out = {}
for n in names:
    L = open(D + n + ".out.txt", encoding="utf-8").read().split("\n")
    assert len(L) == 3 and L[2] == "" and L[1] == "# exit=0" and L[0].startswith(n + " => "), n
    out[n] = L[0][len(n) + 4:]
inferred = {r[0]: r[4] for r in rows}

note = {
    "3e-02-script-arguments":
        "DIFFERS from the inferred o3d answer in field 1 (the program-level arrow reads `object`, not `undefined`); fields 2-3"
        " as inferred. 3e is predicted at node on all three fields (design 3.1 item 1: the arguments branch leaves a program"
        " root to the ordinary resolution), so what diag-2 must show is unchanged.",
    "3e-08-nonsimple-arrow-eval-named":
        "DIFFERS from the inferred o3d answer. outer() gives `TypeError`: the call of the undefined `eval` binding throws inside"
        " the try, so the whole first part is the error name (the inferred `undefined|TypeError` could not be printed by this"
        " draft). outer2() gives `object|function`: the edition's and the model's first field (design L579-580), where the"
        " design inferred node's `undefined`. 3e moves outer() only (the row's '3e vs 3d': toward (first part); design 3.4,"
        " R-3c-7) and none of the node-not-edition shapes (design L575-580, which names this second field), so diag-2 must"
        " show `function|fe:object|function`. The design column 'predicted 3e (recommended)' = node read outer2 at node from"
        " the wrong o3d inference; the relation it rests on is unchanged.",
    "3e-09-param-eval-vs-body":
        "DIFFERS from the inferred o3d answer in g() (`number`, not `undefined`): o3d is not at node here. The design predicts"
        " 3e unchanged against 3d (7.2 'unchanged'; L685: 'moved' against `$REF` only; mechanism: the boundary, CI-13,"
        " unchanged), so diag-2 must show o3d's `1,2|number,3`. A non-node row at 3d and 3e (as 3d-06 is), carried to the"
        " session.",
    "3e-22-later-lexical-read":
        "DIFFERS from the inferred o3d answer (`undefined`): o3d already gives node's `ReferenceError`. 3e is predicted at node"
        " (the entry list from AnnexBAlias), the same value, so this row will not move against diag-1.",
    "3e-23-if-clause-parenthesised-function":
        "OPEN (no o3d answer inferred): o3d gives `function` (the leaked binding, one of the design's two inferences); node"
        " `undefined`. 3e is predicted at node (IsIfClauseFunction, 141a): read and recorded at diag-2.",
    "3e-29-script-var-arguments-arrow-eval":
        "OPEN (no o3d answer inferred): o3d gives `e|top|set|set`, node's answer. 3e is predicted at node (the guard deleted"
        " with the root's object): read and recorded at diag-2; the same value as here.",
}
same = [n for n in names if n not in note and out[n] == inferred[n]]
assert len(same) == 23, len(same)
diff4 = [n for n in note if not n.startswith(("3e-23", "3e-29"))]
for n in diff4:
    assert out[n] != inferred[n], n
for n in ("3e-23-if-clause-parenthesised-function", "3e-29-script-var-arguments-arrow-eval"):
    assert inferred[n] == "open", n

diag2 = {}
for r in rows:
    n = r[0]
    if n.startswith("3e-08"):
        diag2[n] = "function|fe:object|function"
    elif r[9] == "unchanged":
        diag2[n] = out[n]
    else:
        assert r[7] == r[3], n
        diag2[n] = r[3]
moving = [n for n in names if diag2[n] != out[n]]
assert len(moving) == 12, moving

with open(S + "b1/c3e/diag-1-reading.md", "x", encoding="utf-8") as f:
    w = f.write
    w("# c3e-diag-1 reading: the 29 snippets-3e drafts on o3d's build (144a, the base)\n\n")
    w("Run: `b1/c3e/diag-1` (hashes.txt 5d390ccc, -c OK), of o3d 34e40da4a6091e5935650fb0a2aa585e0d5e4225 (tree c88c150b),\n")
    w("by the command file `b1/c3e/diag-1-command.txt` c3e154bf. run-v13.sh rc 0; 'c3e-diag-1 build=0 snippets=29 shutdown=0\n")
    w("warnings=0 errors=0'; diagnostics 0 lines; snippet sums 29 OK; wall 123.1 s (runs.tsv). Read by hand against node\n")
    w("v22.23.5's answers (`rb20/work/design/node-answers-r2.tsv` de8bfbd0) and the design's inferred o3d answers\n")
    w("(`rb20/snippets-3e/expected-rows.tsv` 05877666 column 5; design-3e 7.2), under the reading rule of the PREDICTION\n")
    w("(RB-21-actions.log line 34): a base answer that differs from the inferred prediction is recorded and read; it is a\n")
    w("design revision only if it changes what 3e's diag-2 must show.\n\n")
    w("Every out file holds exactly two lines, '<name> => <value>' and '# exit=0' (asserted). No Stack overflow, Aborted or\n")
    w("System.*Exception line (grep -l: 0).\n\n")
    w("## Rows\n\n")
    w("| Snippet | Class | node | inferred o3d | o3d (observed) | as inferred | 3e vs 3d (design) |\n")
    w("|---|---|---|---|---|---|---|\n")
    for r in rows:
        n = r[0]
        ok = "open" if inferred[n] == "open" else ("yes" if out[n] == inferred[n] else "NO")
        w("| %s | %s | `%s` | `%s` | `%s` | %s | %s |\n" % (n, r[1], node[n], inferred[n], out[n], ok, r[9]))
    at_node = sum(1 for n in names if out[n] == node[n])
    w("\n## Totals\n\n")
    w("- 23 rows gave the inferred o3d answer: %s.\n" % ", ".join(x[:5] for x in same))
    w("- 4 rows differ from the inferred o3d answer: %s (read below).\n" % ", ".join(x[:5] for x in diff4))
    w("- 2 open rows (no o3d answer inferred): 3e-23, 3e-29.\n")
    w("- o3d at node's answer: %d rows; away from node: %d rows.\n\n" % (at_node, 29 - at_node))
    w("## The rows read\n\n")
    for n in note:
        w("- **%s**: o3d `%s`, node `%s`. %s\n" % (n, out[n], node[n], note[n]))
    w("\n## What c3e-diag-2 must show (fixed here, before its PREDICTION)\n\n")
    w("No base answer changes a relation the design states for 3e: every row keeps its design direction (12 toward node, 15\n")
    w("unchanged, 2 open). Two predicted values follow the base instead of the design's value column, each by the design's\n")
    w("own statements: 3e-08 (outer2 at the edition's `object`, which 3e does not move, L575-580) and 3e-09 (unchanged against\n")
    w("3d, at o3d's `number`). So no design revision is needed and there is no stop. Per row, 3e's predicted answer and its\n")
    w("relation to this run:\n\n")
    w("| Snippet | predicted 3e | against c3e-diag-1 |\n|---|---|---|\n")
    for r in rows:
        n = r[0]
        w("| %s | `%s` | %s |\n" % (n, diag2[n], "equal" if diag2[n] == out[n] else "differs (toward node)"))
    w("\nCounts: 12 rows predicted to differ from c3e-diag-1 (%s), 17 predicted byte-equal (the 15\n"
      % ", ".join(x[:5] for x in moving))
    w("unchanged rows, 3e-09 included, and 3e-22 and 3e-29, already at node's answer on o3d). Every predicted 3e answer is\n")
    w("node's except 3e-08 (its outer2 field) and 3e-09 (its g field). Any other c3e-diag-2 answer is an unpredicted\n")
    w("difference (144a): diagnosed against the design before any gated step.\n")
print("same", len(same), "moving", len(moving), "at node", at_node)
