"""Independent re-check of facts-3a.md: every fenced quote against its tagged source. python3 -I verify_quotes.py <facts>"""
import re, sys, subprocess
SP="/tmp/claude-0/s/800530948112/scratchpad"
src={"transcript":SP+"/rebuild/src/transcript-extract.txt","seed":SP+"/rebuild/src/session-context-seed.md",
     "rec":SP+"/rebuild/out/recovered/b1c2r-run-report.md","recon":SP+"/sjl-rest2/common-rules-1118-reconstructed.md",
     "replan":SP+"/sjl-rest2/b1-replan-draft.md"}
rd=lambda p: open(p,encoding="utf-8").read().split("\n")
def git(c,p): return subprocess.run(["git","-C","/home/user/broiler.js","show",f"{c}:{p}"],check=True,capture_output=True).stdout.decode().split("\n")
L=rd(sys.argv[1]); n=0; bad=0; i=0
while i<len(L):
    if L[i]=="~~~~~text":
        j=L.index("~~~~~",i+1); q="\n".join(L[i+1:j]); tag=L[i-2]; n+=1
        m0=re.match(r"\[(\w[\w-]*) (\S+)",tag); r=re.search(r" L(\d+)(?:-L(\d+))?(, excerpt)?\]",tag)
        a=int(r.group(1)); b=int(r.group(2) or a); kind=m0.group(1); exc=r.group(3)
        if kind=="VERBATIM": S=rd(src["transcript"])
        elif kind=="SUMMARY": S=rd(src["seed"])
        elif kind=="RECOVERED": S=rd(src["rec"])
        elif kind=="RECORDS-AFTER-LOSS": S=rd(src["recon"])
        elif kind=="DRAFT":
            f=m0.group(2); S=rd(src["replan"]) if f=="b1-replan-draft.md" else rd(SP+"/sjl-rest2/s155/"+f)
        elif kind=="MERGED": p,c=m0.group(2).split("@"); S=git(c,p)
        elif kind=="CODE": p,c=m0.group(2).split("@"); S=git(c,p)
        else: raise SystemExit(tag)
        seg=S[a-1:b]
        if "grep -n" in tag:
            seg=[re.sub(r"^\d+:","",x,count=1) for x in seg]
        if "Read tool's line-number prefixes removed" in tag:
            seg=[re.sub(r"^\d+\t","",x,count=1) for x in seg]
        ok = (q in "\n".join(seg)) if exc else (q=="\n".join(seg))
        if not ok: bad+=1; print("BAD",tag[:120])
        i=j
    i+=1
print(n,"quotes,",bad,"bad")
