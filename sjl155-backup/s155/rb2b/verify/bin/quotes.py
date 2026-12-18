import re,sys,glob
S='/tmp/claude-0/s/800530948112/scratchpad'
srcs=[S+'/sjl-rest2/common-rules-1118-reconstructed.md',S+'/rebuild/src/transcript-extract.txt',S+'/sjl-rest2/b1-replan-draft.md',S+'/sjl-rest2/s155/rb2a/dated-2026-12-11-window1-lost.md',S+'/sjl-rest2/s155/rb2b/facts-3a.md']+glob.glob(S+'/rebuild/out/recovered/*')+glob.glob(S+'/sjl-rest2/s155/rb2b/verify/src/*')
def norm(t): return re.sub(r'\s+',' ',t.replace('**','').replace('`',''))
corpus={p:norm(open(p,encoding='utf8',errors='replace').read()) for p in srcs}
d=open(sys.argv[1],encoding='utf8').read()
d=re.sub(r'\n> ?','\n',d)
qs=re.findall(r'"([^"\n]{0,400}(?:\n[^"\n]{0,400}){0,4})"',d)
found=miss=0
for q in qs:
    n=norm(q).strip()
    if len(n)<18: continue
    hits=[p.split('/')[-1] for p,t in corpus.items() if n in t]
    # also try with escaped quotes
    if hits: found+=1
    else:
        miss+=1; print('MISS:',n[:160])
print('found',found,'miss',miss)
