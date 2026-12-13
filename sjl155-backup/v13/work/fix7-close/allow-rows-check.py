# allow-rows-check.py (v13 fix 7 close; review 1 finding 1): for each allow-file row the later commits' designs call for
# (design-2 4.1, rb2b/allow-prev-3a.draft.tsv), the exact answers in the form the report writes, checked with
# check-step-v13.py's own load_admit/admitted() against the listed admit-v13.tsv (98a: "its new answer is admitted against
# the reference"), and, where a $REF row exists, its reference answer equal to $REF's rows.tsv text. Read only.
import importlib.util, sys
sc, ref_rows, ref_a = sys.argv[1], sys.argv[2], sys.argv[3]
spec = importlib.util.spec_from_file_location("cs", sc + "/check-step-v13.py")
cs = importlib.util.module_from_spec(spec); spec.loader.exec_module(cs)
admit = cs.load_admit(sc + "/admit-v13.tsv")
ref = {}
for line in open(ref_rows, encoding="utf-8"):
    f = line.rstrip("\n").split("\t")
    if len(f) >= 2 and f[0].startswith("d|vec|"):
        ref[f[0]] = f[1]
for line in open(ref_a, encoding="utf-8"):
    f = line.rstrip("\n").split("\t")
    if len(f) >= 2 and f[0] in ("a|K|J000072|sloppy", "a|K|J001979|sloppy"):
        ref[f[0]] = f[1]
M = "match (divergence no longer holds)|"
DUP = "refused|Broiler.JavaScript.Runtime.JSException:SyntaxError|Duplicate parameter name not allowed in this context"
rows = [
    ("a", "commit 2 (design-2 4.1)", "a|K|J000072|sloppy", DUP, "accepted|-|-", "real"),
    ("a", "commit 2 (design-2 4.1)", "a|K|J001979|sloppy", DUP, "accepted|-|-", "real"),
    ("d", "commit 2 (design-2 4.1)", "d|vec|syntax/functions-and-classes/ee0097/0001", "classified-divergence|error: SyntaxError", M + "value: f64:0x4000000000000000", "real"),
    ("d", "commit 2 (design-2 4.1)", "d|vec|syntax/functions-and-classes/ee0111/0001", "classified-divergence|error: SyntaxError", M + 'value: str:"function"', "real"),
    ("d", "commit 2 (design-2 4.1)", "d|vec|syntax/functions-and-classes/ee0147/0001", "classified-divergence|error: SyntaxError", M + 'value: str:"function"', "real"),
    ("d", "commit 3a (rb2b allow-prev-3a draft)", "d|vec|semantics/scopes/ff5/0004", "classified-divergence|value: f64:0x4000000000000000", M + "value: f64:0x3FF0000000000000", "real"),
    ("b", "commit 2 (design-2 4.1, [open] step-b row)", "b|unclassified|K|J000072|sloppy", "refused Broiler.JavaScript.Runtime.JSException:SyntaxError", "accepted -", "code form"),
    ("b", "commit 2 (design-2 4.1, [open] step-b row)", "b|unclassified|K|J001979|sloppy", "refused Broiler.JavaScript.Runtime.JSException:SyntaxError", "accepted -", "code form"),
    # controls: the pre-fix form and a plain match must not be admitted
    ("d", "control", "d|vec|syntax/functions-and-classes/ee0097/0001", "classified-divergence|error: SyntaxError", "match|value: f64:0x4000000000000000", "control"),
    ("d", "control", "d|vec|semantics/scopes/ff5/0004", "classified-divergence|value: f64:0x4000000000000000", "difference|value: f64:0x3FF0000000000000", "control"),
]
print("kind\tcommit\tkey\tprevious/reference answer\tnew answer\tref form\tref answer equals $REF rows.tsv\tadmitted against the reference (admitted())")
for kind, who, key, a, b, form in rows:
    eq = ("yes" if ref.get(key) == a else "NO (%r)" % ref.get(key)) if kind in ("a", "d") else "n/a (unclassified.tsv, not rows.tsv)"
    src = cs.admitted(admit, kind, key, cs.esc(a), cs.esc(b))
    print("\t".join([kind, who, key, a, b, form, eq, src or "NOT ADMITTED"]))
