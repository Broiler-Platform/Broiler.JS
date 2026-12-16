# Correction-1 of o3e's source (RB-21): finding F1 of the pre-build review.
# Replaces two texts in src's Resolutions file, each asserted found exactly once; LF file, no BOM (line-ends-o3e.txt).
# Run with python3 -I -B, cwd b1/c3e. Writes only src/<Resolutions path>.
import hashlib
import sys

PATH = "src/Broiler.JS/Broiler.JavaScript.Compiler/Syntax/FastCompiler.Resolutions.cs"
BEFORE = "b122661a99d2f478aaa694645587377c277cc4416f2a332a6f32ad4526bf64d7"

EDITS = [
    (
        "    /// object, a Script having none, and at eval code's top level nothing but an eval-level binding. Each arrow eval-shadow\n"
        "    /// boundary crossed on the way gets its shadow of\n",
        "    /// object, a Script having none (a root given host argument names keeps its object, which the chain never takes),\n"
        "    /// and at eval code's top level nothing but an eval-level binding. Each arrow eval-shadow boundary crossed on the\n"
        "    /// way gets its shadow of\n",
    ),
    (
        "                // Row FF3 (commit 3e; answer 141a): a Script's program root makes no arguments object, so a binding of the\n"
        "                // name there is one the model names (a var or an Annex B alias), which the chain forwards to.\n"
        "                outer = own;\n",
        "                // Row FF3 (commit 3e; answer 141a): a root the compiler was given host argument names for (a module\n"
        "                // wrapper compiled as a Script) keeps its arguments object, which is no binding the model names: the\n"
        "                // chain never takes it, and an arrow reads it by its own static lookup, as before this commit.\n"
        "                if (current.Function == null && current.Parent == null && !isDirectEvalCompilation && hostArgumentNames != null)\n"
        "                    break;\n"
        "\n"
        "                // Row FF3 (commit 3e; answer 141a): any other Script's program root makes no arguments object, so a\n"
        "                // binding of the name there is one the model names (a var or an Annex B alias), which the chain\n"
        "                // forwards to.\n"
        "                outer = own;\n",
    ),
]

with open(PATH, "rb") as f:
    data = f.read()
assert hashlib.sha256(data).hexdigest() == BEFORE, "src Resolutions is not the RB-21 source writer's"
assert not data.startswith(b"\xef\xbb\xbf") and b"\r" not in data
text = data.decode("utf-8")
for i, (old, new) in enumerate(EDITS, 1):
    n = text.count(old)
    assert n == 1, "edit %d: old text found %d times" % (i, n)
    text = text.replace(old, new, 1)
    for line in new.split("\n"):
        if line.lstrip().startswith("//"):
            assert len(line) <= 120, "edit %d: comment line over 120 columns: %r" % (i, line)
out = text.encode("utf-8")
with open(PATH, "wb") as f:
    f.write(out)
print("edits", len(EDITS), "written", PATH, hashlib.sha256(out).hexdigest())
sys.exit(0)
