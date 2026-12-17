# RB-25 implementer: writes b1/c3f/diag-1-reading.md from the c3f-diag-1 outputs (o3e's build, 150a's base run), the
# design's expected rows (rb24/work/design/predictions-3f.tsv) and node's answers (node-answers-3f-r2.tsv), under
# design-3f 7.2's reading rule. Read only but the one new file (open mode x). Run: python3 -I -B make_diag1_reading.py
import hashlib, os

S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155"
PRED = S + "/rb24/work/design/predictions-3f.tsv"
NODE = S + "/rb24/work/design/node-answers-3f-r2.tsv"
MAN = S + "/rb24/snippets-3f/MANIFEST.sha256"
OUT = S + "/b1/c3f/diag-1/snippets"
DEST = S + "/b1/c3f/diag-1-reading.md"


def sha(p):
    return hashlib.sha256(open(p, "rb").read()).hexdigest()


assert sha(PRED).startswith("8b6c8004"), sha(PRED)
assert sha(NODE).startswith("fe70d7b2"), sha(NODE)
assert sha(MAN).startswith("717c7bfa"), sha(MAN)
names = [l.split()[1][:-3] for l in open(MAN, encoding="utf-8") if l.strip()]
assert len(names) == 17
rows = {}
lines = open(PRED, encoding="utf-8").read().split("\n")
head = lines[0].split("\t")
assert head[:6] == ["name", "class", "node expected", "predicted o3e", "o3e basis", "predicted 3f"], head
for l in lines[1:]:
    if l:
        f = l.split("\t")
        rows[f[0]] = f
node = {}
for l in open(NODE, encoding="utf-8"):
    if l.strip():
        n, v = l.rstrip("\n").split("\t", 1)
        assert v.startswith(n + " => ")
        node[n] = v[len(n) + 4:]
assert sorted(rows) == names and sorted(node) == names
obs = {}
for n in names:
    p = OUT + "/" + n + ".out.txt"
    t = open(p, encoding="utf-8").read().split("\n")
    assert len(t) == 3 and t[2] == "" and t[1] == "# exit=0", (n, t)
    assert t[0].startswith(n + " => "), (n, t[0])
    obs[n] = (t[0][len(n) + 4:], sha(p))
    assert node[n] == rows[n][2], n

OPEN = {"3f-05-eval-shadow", "3f-10-store-inference", "3f-12-literal-keys", "3f-14-for-head-temps",
        "3f-16-direct-eval-in-function"}


def pred_o3e(n):
    v = rows[n][3]
    if v.startswith("[open"):
        return None
    return v.split(" (")[0]


# The reading of each row: (relation of the base answer to the design's inferred o3e answer, what it means for
# c3f-diag-2 under design 7.2). Fixed here from the design's own columns; no code was traced after the run.
expect = {
    "3f-01-indirect-var-kinds": ",,,",
    "3f-02-indirect-logical": ",,",
    "3f-03-with-var": "|undefined",
    "3f-04-dynamic-logical": "|",
    "3f-05-eval-shadow": "h5|h6",
    "3f-06-unchanged-sites": ",l7,e7,w7,",
    "3f-07-k7-paren-destructuring": "a8|t8",
    "3f-08-k7-jsc238": "C9|D9|function",
    "3f-09-class-name-before-statics": "|||D10",
    "3f-10-store-inference": "|a11|",
    "3f-11-object-and-fields": "m,n,x1,[d],get g,,__proto__,#m,f,__proto__",
    "3f-12-literal-keys": "1000,16,0.5,1000,10,16",
    "3f-13-direct-eval-global": "|",
    "3f-14-for-head-temps": "0:1|0:2/0:2|0:3",
    "3f-15-function-locals": ",,||e16|c16",
    "3f-16-direct-eval-in-function": "f17|a17",
    "3f-17-static-name-field": '["",""]|2|object',
}
for n in names:
    assert obs[n][0] == expect[n], (n, obs[n][0], expect[n])

out = []
w = out.append
w("# c3f-diag-1 reading: the 17 snippets-3f drafts on o3e's build (150a, the base run)")
w("")
w("Stage RB-25 (B1_STAGE=RB-25), implementer step. Run: `b1/c3f/diag-1` (hashes.txt def95419), of o3e")
w("`9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a` (tree `92225fbd`), command file `b1/c3f/diag-1-command.txt` 557fee8b.")
w("Expected rows: `rb24/work/design/predictions-3f.tsv` 8b6c8004 (design-3f f05dd7a5 7.2; column 'predicted o3e' and")
w("column 'predicted 3f'). Node: `rb24/work/design/node-answers-3f-r2.tsv` fe70d7b2 (node v22.23.5). Reading rule")
w("(150a; design 7.2): a base answer that differs from the inferred o3e column is recorded and read, and it is a design")
w("revision only if it changes what c3f-diag-2 must show; a candidate answer that differs from the 3f column on a")
w("DECISIVE or EXPECT row is a design revision before any gated step. Written by `work/make_diag1_reading.py` (every")
w("value below asserted against the out files); read by hand before it was written. No code was traced after the run.")
w("")
w("## 1. Run form")
w("")
w("- Each of the 17 out files holds exactly two lines, `<name> => <value>` and `# exit=0` (asserted).")
w("- No Stack overflow, Aborted or System.*Exception line (grep -l: 0).")
w("- 'c3f-diag-1 build=0 snippets=17 shutdown=0 warnings=0 errors=0'; diagnostics.txt 0 lines; sums 17 OK.")
w("")
w("## 2. Row table")
w("")
w("| Draft | Class | node | predicted o3e | o3e (observed) | as inferred? | predicted 3f | design's 3f against o3e |")
w("|---|---|---|---|---|---|---|---|")
cnt = {"yes": 0, "NO": 0, "open": 0}
for n in names:
    f = rows[n]
    po = pred_o3e(n)
    o = obs[n][0]
    if po is None:
        rel = "open"
    elif po == o:
        rel = "yes"
    else:
        rel = "NO"
    if n == "3f-05-eval-shadow":
        rel = "yes (open: the base decides)"
    key = "yes" if rel.startswith("yes") else rel
    cnt[key] += 1
    w("| %s | %s | `%s` | `%s` | `%s` | %s | `%s` | %s |" % (n, f[1], f[2], f[3], o, rel, f[5], f[6]))
w("")
assert cnt == {"yes": 13, "NO": 2, "open": 2} or cnt == {"yes": 11, "NO": 2, "open": 4}, cnt
atnode = sum(1 for n in names if obs[n][0] == node[n])
w("Counts: %d rows at the inferred o3e answer (3f-05 among them, the open row the base decides), %d rows NOT at a"
  % (cnt["yes"], cnt["NO"]))
w("definite inferred o3e answer (3f-13, 3f-17), %d rows with no o3e answer inferred (3f-10, 3f-12, 3f-14, 3f-16)."
  % cnt["open"])
w("o3e is at node's answer on %d rows and away on %d." % (atnode, 17 - atnode))
w("")
w("Out file sums (sha256, first 8): " + "; ".join("%s %s" % (n[:5], obs[n][1][:8]) for n in names) + ".")
w("")
w("## 3. The open base answers (read and recorded)")
w("")
w("- **3f-05** `h5|h6`: node's, as the design inferred (medium; 'the base run decides'). The design's 3f answer is")
w("  `h5|h6`, 'unchanged, or toward if o3e's forwarded write does not infer': the write infers, so unchanged; diag-2")
w("  must show `h5|h6`, byte-equal. No conflict with the design.")
w("- **3f-10** `|a11|` (node `||`): o3e's binding setter names the anonymous function `a11 ??= arr11[0]` stores, away")
w("  from node on field 2 (R-3f-4, the store inference the design leaves). The design's 3f answer is '= o3e',")
w("  'unchanged': diag-2 must show `|a11|`, byte-equal. No conflict.")
w("- **3f-12** `1000,16,0.5,1000,10,16`: node's. The design's 3f answer is '= o3e', 'unchanged' (R-3f-3): diag-2 must")
w("  show it byte-equal. No conflict.")
w("- **3f-14** `0:1|0:2/0:2|0:3` (node `f15|C15/C15|D15`): every field is a for-loop temporary's name, the form the")
w("  design left open ('a loop temporary's name', medium-high). The design's 3f answer is `f15|C15/C15|D15`, 'toward'")
w("  (3.9 L6): diag-2 must show node's answer, differing from diag-1. No conflict.")
w("- **3f-16** `f17|a17`: node's; the design's open o3e answer named both forms (`|a17` or `f17|a17`). The design's 3f")
w("  answer is `f17|a17`, 'toward where o3e gives \"\"': o3e gives no `\"\"`, so diag-2 must show `f17|a17`, byte-equal.")
w("  No conflict. 3.9 L3's listed move is not shown by this draft at o3e (no gated reach either way).")
w("")
w("## 4. The base answers that differ from a definite inferred o3e answer (recorded and read)")
w("")
w("- **3f-13-direct-eval-global** (EXPECT): o3e gave `|`; the design inferred `f14|a14` ('RECORDED analogue: vectors")
w("  ne1/0019 and 0020 match at 3e') and node gives `f14|a14`. A direct eval at the Script's top level does not name")
w("  its `var f14 = function () {}` or its `a14 ??= () => 1` at o3e. The design states two things for c3f-diag-2 on this")
w("  row: the 3f answer `f14|a14` (predictions-3f.tsv column 6, the value 7.2's rule binds on an EXPECT row) and the")
w("  relation 'unchanged' against o3e (column 7; design 7.2 table: '3f (predicted) = same'; design 7.3: 'direct eval")
w("  at the Script's top level: match at 3e and named there already'). With o3e at `|` the two cannot both hold: either")
w("  3f moves this row (`|` -> `f14|a14`), a move design 3.9's list (L1-L7, A1) does not name (L1 is indirect-eval")
w("  code; L3 is a direct eval inside a function), or 3f keeps `|` and differs from its EXPECT answer. Either way the")
w("  base answer changes what diag-2 must show: a DESIGN REVISION (7.2's rule), and a possible unlisted answer change")
w("  (131a). Which of the two 3f does is a reading of the candidate's code after this run, beyond what 150a directs.")
w("- **3f-17-static-name-field** (DECISIVE): o3e gave `[\"\",\"\"]|2|object`; the design inferred")
w("  `[\"\",\"\"]|1|object` (medium: 'the Script var's setter calls ToString once'); node gives `[\"\",\"\"]|0|object`.")
w("  The object-valued static `name` field's toString is called twice at o3e, not once. The design states for")
w("  c3f-diag-2 the 3f answer `[\"a18\",\"\"]|2|object` and the relation 'one more ToString call per declarator or")
w("  logical arm' (3.9 A1, R-3f-7; 148a lists A1 as written). With o3e at 2 the two cannot both hold: one more call")
w("  gives 3, not the column's 2. The base answer changes what diag-2 must show: a DESIGN REVISION (7.2's rule).")
w("  Fields 1, 3 are unaffected (field 1 is o3e's `[\"\",\"\"]` as inferred).")
w("")
w("## 5. What c3f-diag-2 must show")
w("")
w("Fifteen rows are fixed by the design's own columns with the base as observed: 3f-01, -02, -03, -04, -14, -15 move")
w("toward node (to node's answer); 3f-05, -06, -07, -08, -09, -10, -11, -12, -16 byte-equal to diag-1. Two rows are")
w("not fixed: 3f-13 and 3f-17 (section 4), where the frozen design's statements for diag-2 contradict each other once")
w("the base is read. Fixing either from this run would be a reading after the run beyond what 150a directs (the")
w("RB-21 precedent: its fixer's correction 1, ruled a stop under (lxxxv) and answered by 145a's dated addendum).")
w("")
w("## 6. Result")
w("")
w("Run form AS PREDICTED. Rows: 11 at the inferred o3e answer (3f-05 among them, the open row the base decides), 4")
w("with no o3e answer inferred, read and recorded with no conflict (3f-10, -12, -14, -16), and two")
w("rows (3f-13 EXPECT, 3f-17 DECISIVE) that differ from a definite inferred o3e answer in a way that changes what")
w("c3f-diag-2 must show. Under 150a and design 7.2 this is a design revision before any gated step; its fix needs a")
w("design change (a dated addendum restating the two rows, and for 3f-13 an owner listing under 131a if 3f moves it),")
w("so under the brief's STOPS the stage stops BEFORE mk-tree: no o3f, no compile, development or diag-2 check spent.")
w("The owner question is drafted from Q-155-119 (b1/c3f/q-155-119-draft.md). Diag budget spent: 1 of 2, no retake.")
w("")
txt = "\n".join(out)
assert "@" not in txt
with open(DEST, "x", encoding="utf-8") as fh:
    fh.write(txt)
print(len(out), "lines", sha(DEST))
print("counts", cnt, "at-node", atnode)
