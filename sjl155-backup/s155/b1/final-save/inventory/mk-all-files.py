# mk-all-files.py <out tsv>: FINAL-SAVE inventory, step (1). Read only but for <out tsv>.
# One find over the two roots (sjl-rest2, pruning only this stage's own folder s155/b1/final-save, where nothing
# else is written; and the workflow scripts folder), regular files only. For each file: root tag, path relative to the
# root, size, sha256, git blob id (sha1 of "blob <size>\0" + content, the id `git hash-object --no-filters` gives,
# computed here without writing any object), mtime (UTC).
import hashlib, os, subprocess, sys, time

S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2"
W = "/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts"
PRUNE = S + "/s155/b1/final-save"
out = sys.argv[1]
assert out.startswith(PRUNE + "/")
p = subprocess.run(["find", S, W, "(", "-path", PRUNE, "-prune", ")", "-o", "-type", "f", "-print0"],
                   capture_output=True, check=True)
paths = [x.decode("utf-8", "surrogateescape") for x in p.stdout.split(b"\0") if x]
rows = []
for f in sorted(paths):
    if f.startswith(W + "/"):
        tag, rel = "W", f[len(W) + 1:]
    else:
        tag, rel = "S", f[len(S) + 1:]
    st = os.stat(f)
    h2 = hashlib.sha256(); h1 = hashlib.sha1(); h1.update(b"blob %d\0" % st.st_size)
    with open(f, "rb") as fh:
        while True:
            b = fh.read(1 << 20)
            if not b:
                break
            h2.update(b); h1.update(b)
    rows.append("\t".join([tag, rel, str(st.st_size), h2.hexdigest(), h1.hexdigest(),
                           time.strftime("%Y-%m-%dT%H:%M:%SZ", time.gmtime(st.st_mtime))]))
with open(out, "w") as o:
    o.write("#root\tpath\tsize\tsha256\tblob\tmtime\n")
    o.write("\n".join(rows) + "\n")
print(len(rows), "files;", sum(int(r.split("\t")[2]) for r in rows), "bytes")
