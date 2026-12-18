import re, subprocess, sys
F = sys.argv[1]
L = open(F, encoding="utf-8").read().split("\n")
TR = "/tmp/claude-0/s/800530948112/scratchpad/rebuild/src/transcript-extract.txt"
SEED = "/tmp/claude-0/s/800530948112/scratchpad/rebuild/src/session-context-seed.md"
RECON = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md"
def gl(repo, c, p): return subprocess.run(["git","-C",repo,"show",f"{c}:{p}"],check=True,capture_output=True).stdout.decode().split("\n")
def fl(p): return open(p,encoding="utf-8").read().split("\n")
n=ok=0; i=0
while i < len(L):
    if L[i].startswith("~~~~~text"):
        tag = L[i-2]; j = i+1
        while L[j] != "~~~~~": j += 1
        body = "\n".join(L[i+1:j]); n += 1
        m = re.match(r"\[(MERGED|VERBATIM|SUMMARY|RECORDS-AFTER-LOSS) (?:session )?(\S+?)(?:@(\w+))? L(\d+)(?:-L?(\d+))?(, excerpt|, field (\d+)[^\]]*)?\]", tag)
        assert m, tag
        kind, path, c, a, b, ex, fld = m.groups(); a=int(a); b=int(b or a)
        if kind=="MERGED":
            if path.startswith("Broiler.VM:"): src = gl("/home/user/Broiler.VM", c, path[len("Broiler.VM:"):])
            else: src = gl("/home/user/broiler.js", c, path)
        elif kind=="VERBATIM": src = fl(TR)
        elif kind=="SUMMARY": src = fl(SEED)
        else: src = fl(RECON)
        if "CRLF" in tag: src = [x.rstrip("\r") for x in src]
        if ex and ex.startswith(", excerpt"): good = body in src[a-1]
        elif fld: good = src[a-1].split("\t")[int(fld)-1] == body
        else: good = "\n".join(src[a-1:b]) == body
        assert good, (tag, body[:80]); ok += 1; i = j
    i += 1
print(f"{ok}/{n} quotes verified")
