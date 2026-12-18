import sys, hashlib
src, dst = sys.argv[1], sys.argv[2]
b = open(src, "rb").read()
assert hashlib.sha256(b).hexdigest() == "0a3374c55589fbb0cf9bb484f333262d4a8f2968bfbecc9a395a4bcec2b52e73"
lines = b.decode("utf-8").split("\n")
note = ("*Corrected copy (2026-12-12, v13 fix 6): it supersedes `b1/notes/dated/dated-2026-12-12-b1probes-reference.md` "
        "(SHA-256 `0a3374c55589fbb0cf9bb484f333262d4a8f2968bfbecc9a395a4bcec2b52e73`, kept unchanged), whose item 4 opened its "
        "`~~~~~text` fence at an indent of three spaces while the list's four rows sat at column 0, so Markdown ended the item "
        "there and rendered the rest of the text as code; here those four rows are indented three spaces, and nothing else "
        "differs but this note and the blank line after it.*")
assert lines[1] == "" and lines[2].startswith("**Written:**")
i = lines.index("   ~~~~~text")
assert lines[i + 5] == "   ~~~~~" and lines[i + 1].startswith("probe\tfrom-commit")
for j in range(i + 1, i + 5):
    assert not lines[j].startswith(" ")
    lines[j] = "   " + lines[j]
lines[2:2] = [note, ""]
open(dst, "wb").write("\n".join(lines).encode("utf-8"))
