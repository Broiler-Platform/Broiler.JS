import os, sys

# line_ends_o3g.py <c3g folder>: for each path of paths.txt, the o3f copy's and the src file's BOM, CRLF line count,
# lone CR count and final LF, and whether the CRLF lines' texts are the same lines in the same order; one line per path
# and a RESULT line. Read only; prints to stdout.
root = sys.argv[1]
paths = [p for p in open(os.path.join(root, "paths.txt")).read().split("\n") if p]


def shape(data):
    bom = data.startswith(b"\xef\xbb\xbf")
    crlf = data.count(b"\r\n")
    lonecr = data.count(b"\r") - crlf
    final = data.endswith(b"\n")
    crlf_lines = [line for line in data.split(b"\n") if line.endswith(b"\r")]
    return bom, crlf, lonecr, final, crlf_lines


ok = True
for p in paths:
    a = shape(open(os.path.join(root, "read/o3f", p), "rb").read())
    b = shape(open(os.path.join(root, "src", p), "rb").read())
    same = a[:4] == b[:4] and a[4] == b[4]
    ok = ok and same
    print(p, "o3f bom=%s crlf=%d lonecr=%d finalLF=%s" % a[:4], "src bom=%s crlf=%d lonecr=%d finalLF=%s" % b[:4],
          "crlf-lines-equal=%s" % (a[4] == b[4]), "OK" if same else "DIFFERENT")
print("RESULT", "OK" if ok else "DIFFERENT")
