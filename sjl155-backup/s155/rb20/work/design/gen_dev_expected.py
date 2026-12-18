# RB-20 (SJL-15.5 B-1 redo), the designer of commit 3e, paper only: drafts the development expected file 3e's D1 would
# read under the recommended answers (Q-155-107 and Q-155-108 option 1), from b1/c3b/expected-snippets-3b-dev.tsv
# (43e835d5, the file 3c's and 3d's D1 read) with exactly four EXPECT rows changed to their predicted 3e values (each
# node's answer). Under the keep options the old file stands unchanged. Writes ../../expected-snippets-3e-dev.draft.tsv.
# Run with python3 -I -B from rb20/work/design. Nothing is written under b1/.
import hashlib, os
H = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.normpath(os.path.join(H, "..", "..", "..", "b1", "c3b", "expected-snippets-3b-dev.tsv"))
DST = os.path.normpath(os.path.join(H, "..", "..", "expected-snippets-3e-dev.draft.tsv"))
CHANGE = {"3a-10-arrow-at-program": ("function|object", "function|undefined"),
          "3a-21-arrow-param-eval": ("param|object", "param|undefined"),
          "3a-38-param-named-arguments": ("undefined", "number"),
          "3a-41-nonsimple-var-arguments": ("object|object", "object|function")}
src = open(SRC, "rb").read()
assert hashlib.sha256(src).hexdigest().startswith("43e835d5"), "source file changed"
out, done = [], set()
out.append("# DRAFT (RB-20, design-3e 7.4; revised by the fixer): commit 3e's development expected file under the recommended\n"
           "# answers. After this 4-line comment header (devcheck-v13.py skips '#' lines), its lines are b1/c3b/expected-snippets-3b-dev.tsv\n"
           "# (43e835d5) byte for byte but four EXPECT rows (3a-10, 3a-21, 3a-38, 3a-41) at their predicted 3e values (node v22's), which\n"
           "# replace the EXPECT values 121a and 122a recorded; a later stage assembles and lists the real file at a new path (110a's form).\n")
for line in src.decode("utf-8").splitlines(keepends=True):
    f = line.rstrip("\n").split("\t")
    if len(f) == 4 and f[0] in CHANGE:
        old, new = CHANGE[f[0]]
        assert f[2] == old and f[1] == "EXPECT", f
        f[2] = new
        done.add(f[0])
        line = "\t".join(f) + "\n"
    out.append(line)
assert done == set(CHANGE), done
open(DST, "w", encoding="utf-8", newline="\n").write("".join(out))
print("rows changed", len(done), hashlib.sha256("".join(out).encode()).hexdigest()[:8])
