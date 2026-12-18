# mk-devcheck.py <template> <check-step-v13.py> <out>: devcheck-v13.py with check-step's read_b1ref_list and b1ref_row
# copied as their exact source text (v13 fix 6; self-test 24i compares them).
import ast, sys
tpl, cs, out = sys.argv[1:4]
src = open(cs, encoding="utf-8").read()
tree = ast.parse(src)
seg = {n.name: ast.get_source_segment(src, n) for n in tree.body if isinstance(n, ast.FunctionDef) and n.name in ("read_b1ref_list", "b1ref_row")}
t = open(tpl, encoding="utf-8").read()
t = t.replace("@@READ_B1REF_LIST@@", seg["read_b1ref_list"]).replace("@@B1REF_ROW@@", seg["b1ref_row"])
assert "@@" not in t
open(out, "w", encoding="utf-8").write(t)
