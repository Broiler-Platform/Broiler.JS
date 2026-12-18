import re, subprocess, sys
REC = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md"
def src(tag):
    m = re.match(r'\[(RECORDS|MERGED) (\S+?) L(\d+)(?:-(\d+))?\]', tag)
    if not m: print("UNPARSED", tag)
    if not m: return None, None
    kind, where, a, b = m.group(1), m.group(2), int(m.group(3)), int(m.group(4) or m.group(3))
    if kind == "RECORDS":
        c, path = where.split(":", 1)
        if c == "132d34cf":
            assert path == "sjl155-records/common-rules-1118-reconstructed.md"; fn = REC
        else:
            assert c == "3beedd4f"; fn = "%s/bk-3beedd4f-%s" % (__import__("os").path.dirname(__file__), path.split("/")[-1])
        lines = open(fn, encoding="utf-8").read().split("\n")
    else:
        repo = {"Broiler.JS": "/home/user/broiler.js", "Broiler.VM": "/home/user/Broiler.VM"}[where.split("@")[0]]
        rev, path = where.split("@")[1].split(":", 1)
        lines = subprocess.run(["git", "-C", repo, "show", rev + ":" + path], capture_output=True, text=True, check=True).stdout.split("\n")
    return "\n".join(lines[a-1:b]), (kind, where, a, b)
for f in sys.argv[1:]:
    t = open(f, encoding="utf-8").read().split("\n")
    i = 0; n = ok = 0
    while i < len(t):
        m = re.match(r'^\s*(\[(?:RECORDS|MERGED) [^\]]+\])', t[i])
        if m:
            j = i + 1
            while j < len(t) and t[j].strip() == "": j += 1
            if j < len(t) and t[j].strip().startswith("~~~~~"):
                k = j + 1
                while not t[k].strip().startswith("~~~~~"): k += 1
                body = "\n".join(t[j+1:k])
                s, info = src(m.group(1))
                n += 1
                if s == body: ok += 1
                else:
                    print("MISMATCH", f.split("/")[-1], t[i][:120]);
                i = k
        i += 1
    print(f.split("/")[-1], "quote blocks", n, "exact", ok)
