import sys
steps={'a','b','c','d','e-eval-neg','e-annexb-neg','e-class-neg'}
seen=set();n=0;bad=[]
for i,l in enumerate(open(sys.argv[1],encoding='utf-8').read().split('\n'),1):
    if not l or l.startswith('#'): continue
    f=l.split('\t')
    if len(f)!=5: bad.append((i,'fields',len(f))); continue
    s,k,p,q,r=f
    if s not in steps: bad.append((i,'step'))
    if not k.startswith(s.split('-')[0]+'|') : bad.append((i,'key'))
    if p==q: bad.append((i,'same'))
    if not r.strip(): bad.append((i,'ref'))
    if (s,k,p) in seen: bad.append((i,'dup'))
    seen.add((s,k,p)); n+=1
print('rows',n,'bad',bad)
