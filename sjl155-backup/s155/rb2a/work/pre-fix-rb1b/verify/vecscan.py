import subprocess, re
R='/home/user/broiler.js'
fs=subprocess.run(['git','-C',R,'ls-tree','-r','--name-only','18345e2b','conformance/vectors'],capture_output=True).stdout.decode().split()
pat=re.compile(r'(async\s+function\s*\*?|function\s*\*)\s*[\w$]*\s*\(([^()]*)\)')
n=0
for f in fs:
    if not f.endswith('.vectors'): continue
    t=subprocess.run(['git','-C',R,'show','18345e2b:'+f],capture_output=True).stdout.decode('utf-8','replace')
    for blk in t.split('\nid: ')[1:]:
        vid=blk.split('\n',1)[0]; n+=1
        for m in pat.finditer(blk):
            ps=[x.strip() for x in m.group(2).split(',') if x.strip()]
            if ps and all(re.fullmatch(r'[A-Za-z_$][\w$]*',x) for x in ps) and len(set(ps))<len(ps):
                op=re.search(r'\nop: (\S+)',blk); strict='use strict' in blk
                print(vid, op.group(1) if op else '?', 'strict-text' if strict else '', m.group(0)); break
print('vectors',n)
