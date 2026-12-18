import os, re, sys
pat = re.compile(r'\bfor\s*\(\s*const\b')
def heads(src):
    for m in pat.finditer(src):
        i = src.index('(', m.start()); depth = 0; j = i
        while j < len(src):
            c = src[j]
            if c in '([{': depth += 1
            elif c in ')]}':
                depth -= 1
                if depth == 0: break
            j += 1
        head = src[i+1:j]
        # top-level ';' split
        d=0; parts=[]; cur=''
        for c in head:
            if c in '([{': d+=1
            elif c in ')]}': d-=1
            if c==';' and d==0: parts.append(cur); cur=''
            else: cur+=c
        parts.append(cur)
        if len(parts)==3 and re.search(r'function|=>|class\b', parts[1]+parts[2]):
            yield head[:160].replace('\n',' ')
n=0
for root in sys.argv[1:]:
    for dp, dn, fn in os.walk(root):
        for f in fn:
            if not f.endswith(('.js','.mjs','.txt')): continue
            p=os.path.join(dp,f)
            try: s=open(p,encoding='utf-8',errors='replace').read()
            except Exception: continue
            n+=1
            for h in heads(s):
                print(p+'\t'+h)
print('files', n, file=sys.stderr)
