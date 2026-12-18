import sys, difflib
# usage: linemap.py base r1 a-b [a-b ...]  -> prints mapping for each range
base=open(sys.argv[1],encoding='utf-8',errors='replace').read().split('\n')
new=open(sys.argv[2],encoding='utf-8',errors='replace').read().split('\n')
sm=difflib.SequenceMatcher(None,base,new,autojunk=False)
m={}
for tag,i1,i2,j1,j2 in sm.get_opcodes():
    if tag=='equal':
        for k in range(i2-i1): m[i1+k+1]=j1+k+1
for r in sys.argv[3:]:
    a,b=(r.split('-')+[None])[:2]; a=int(a); b=int(b) if b else a
    mapped=[m.get(i) for i in range(a,b+1)]
    gone=[i for i,x in zip(range(a,b+1),mapped) if x is None]
    ok=[x for x in mapped if x]
    if not ok: st='GONE/CHANGED-all'
    elif gone: st='PARTIAL(changed lines %s)'%(','.join(map(str,gone)))
    else: st='EQUAL'
    shift = (ok[0]-a) if ok else None
    print(f"L{a}-{b} -> {('L%d-%d'%(min(ok),max(ok))) if ok else '-'} shift={shift} {st}")
