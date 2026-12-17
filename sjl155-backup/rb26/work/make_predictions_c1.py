import hashlib, sys

# make_predictions_c1.py <predictions-3f.tsv> <predictions-3f-c1.tsv>: RB-26's restated diag column (151a, 152a; the
# addendum's section D). Same rows and columns as design-3f's frozen file; only the cells named below change, each
# asserted to hold its old value first. Columns: 1 name, 2 class, 3 node expected, 4 predicted o3e, 5 o3e basis,
# 6 predicted 3f, 7 direction, 8 node run.
src, dst = sys.argv[1], sys.argv[2]
OBS = "observed at c3f-diag-1 (b1/c3f/diag-1 hashes def95419; diag-1-reading.md c52829e5)"
changes = {
    # 3f-13 (151a): o3e as observed and traced; 3f f14|a14, moved toward (the addendum's L8)
    ("3f-13-direct-eval-global", 2): ("EXPECT", "DECISIVE"),
    ("3f-13-direct-eval-global", 4): ("f14|a14", "|"),
    ("3f-13-direct-eval-global", 5): (None, OBS + "; traced (addendum A.1): the calling Script declares r14, so the eval runs inside a captured-binding scope (directEvalDepth 1), its new vars are not published to globalVars and the context index store infers no name; the vectors ne1/0019-0021 name because their Scripts declare nothing (depth 0)"),
    ("3f-13-direct-eval-global", 7): ("unchanged", "toward (moved: addendum L8, a direct eval at the Script's top level, a var new to the Script)"),
    # 3f-17 (151a, 152a): o3e's two calls as observed and traced; column 6 holds (no call added at a declarator)
    ("3f-17-static-name-field", 4): ('["",""]|1|object', '["",""]|2|object'),
    ("3f-17-static-name-field", 5): (None, OBS + "; traced (addendum A.3): C18's Script store calls HasPlaceholderName twice (the GlobalValue setter's inference, JSVariable L376-L378, then the registered JSVariable's Value setter through the context indexer, L400-L402 and JSContext L1439-L1441)"),
    ("3f-17-static-name-field", 7): (None, "away at the logical arm only (A1 restated under 152a): a18 named against the specification; the toString count equals o3e's 2 (a class at a declarator gets no wrapper)"),
    # the open rows the base run decided (150a; diag-1-reading.md section 3)
    ("3f-05-eval-shadow", 4): ("h5|h6 (medium; the base run decides)", "h5|h6"),
    ("3f-05-eval-shadow", 5): (None, OBS + "; the forwarded write infers"),
    ("3f-05-eval-shadow", 7): (None, "unchanged"),
    ("3f-10-store-inference", 4): ("[open]", "|a11|"),
    ("3f-10-store-inference", 5): (None, OBS + "; the binding setter names a11 (R-3f-4)"),
    ("3f-10-store-inference", 6): ("= o3e", "|a11|"),
    ("3f-12-literal-keys", 4): ("[open]", "1000,16,0.5,1000,10,16"),
    ("3f-12-literal-keys", 5): (None, OBS + "; the compiler's literal-key strings equal node's on these keys (R-3f-3)"),
    ("3f-12-literal-keys", 6): ("= o3e", "1000,16,0.5,1000,10,16"),
    ("3f-14-for-head-temps", 4): ("[open: a loop temporary's name]", "0:1|0:2/0:2|0:3"),
    ("3f-14-for-head-temps", 5): (None, OBS + "; every field a for-loop temporary's name"),
    ("3f-16-direct-eval-in-function", 4): ("[open]", "f17|a17"),
    ("3f-16-direct-eval-in-function", 5): (None, OBS + "; the eval uses the function's local var environment, whose binding infers"),
    ("3f-16-direct-eval-in-function", 7): (None, "unchanged (o3e gives no empty name here; L3's root-variable route is not taken)"),
}
lines = open(src, encoding="utf-8").read().split("\n")
assert lines[-1] == ""
rows = [l.split("\t") for l in lines[:-1]]
n = len(rows[0])
assert all(len(r) == n for r in rows)
done = set()
for r in rows[1:]:
    for (name, col), (old, new) in changes.items():
        if r[0] == name:
            if old is not None:
                assert r[col - 1] == old, (name, col, r[col - 1])
            assert "\t" not in new and "\n" not in new
            r[col - 1] = new
            done.add((name, col))
assert done == set(changes), set(changes) - done
out = "\n".join("\t".join(r) for r in rows) + "\n"
with open(dst, "x", encoding="utf-8") as f:
    f.write(out)
print(hashlib.sha256(out.encode("utf-8")).hexdigest(), dst, "cells changed:", len(changes))
