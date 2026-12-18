import os, re, sys
pat = re.compile(r'\bfor\s*\(\s*const\b')
c=0; three=0; ex=[]
for root in sys.argv[1:]:
    for dp, dn, fn in os.walk(root):
        for f in fn:
            if not f.endswith(('.js','.mjs')): continue
            s=open(os.path.join(dp,f),encoding='utf-8',errors='replace').read()
            for m in pat.finditer(s):
                c+=1
                i=s.index('(',m.start()); d=0; j=i
                while j<len(s):
                    if s[j] in '([{': d+=1
                    elif s[j] in ')]}':
                        d-=1
                        if d==0: break
                    j+=1
                head=s[i+1:j]
                dd=0; semis=0
                for ch in head:
                    if ch in '([{': dd+=1
                    elif ch in ')]}': dd-=1
                    elif ch==';' and dd==0: semis+=1
                if semis==2:
                    three+=1
                    if len(ex)<8: ex.append(os.path.join(dp,f).split('t262/')[-1][-90:]+' :: '+head[:100].replace('\n',' '))
print('const-for heads', c, 'c-style', three)
print('\n'.join(ex))
