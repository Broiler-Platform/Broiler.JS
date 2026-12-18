import zlib, os, sys, hashlib
G = "/tmp/claude-0/s/800530948112/scratchpad/bk/.git/objects"
def obj(h):
    p = os.path.join(G, h[:2], h[2:])
    d = zlib.decompress(open(p, "rb").read())
    hdr, _, body = d.partition(b"\0")
    assert hashlib.sha1(d).hexdigest() == h
    return hdr.split()[0].decode(), body
def tree(body):
    out = {}; i = 0
    while i < len(body):
        sp = body.index(b" ", i); nul = body.index(b"\0", sp)
        name = body[sp+1:nul].decode(); out[name] = body[nul+1:nul+21].hex(); i = nul + 21
    return out
def path_blob(commit, path):
    t, b = obj(commit); assert t == "commit"
    tr = b.split(b"\n")[0].split()[1].decode()
    for part in path.split("/"):
        t, b = obj(tr); tr = tree(b)[part]
    return tr
c = sys.argv[1]
for p in sys.argv[2:]:
    bl = path_blob(c, p); t, body = obj(bl)
    out = os.path.join(os.path.dirname(os.path.abspath(__file__)), "bk-" + c[:8] + "-" + os.path.basename(p))
    open(out, "wb").write(body)
    print(c[:8], p, bl, hashlib.sha256(body).hexdigest())
