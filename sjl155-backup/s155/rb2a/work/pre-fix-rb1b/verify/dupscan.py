import tarfile, re, subprocess, collections
T='/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/work/t262.tar.gz'
root='test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e/'
man=subprocess.run(['git','-C','/home/user/broiler.js','show','18345e2b:conformance/parse/corpus.manifest'],capture_output=True,check=True).stdout.decode()
rows=[]
for l in man.split('\n'):
    if not l or l.startswith('#') or l.startswith('id\t'): continue
    f=l.split('\t'); rows.append(f)
print('rows',len(rows))
sl=[r for r in rows if r[4]=='script' and 'sloppy' in r[5].split(',')]
print('sloppy script rows',len(sl), collections.Counter(r[1] for r in sl))
need={r[2] for r in sl if r[1]=='test262'}
src={}
tf=tarfile.open(T)
for m in tf:
    if m.isfile():
        p=m.name[len(root):]
        if p in need: src[p]=tf.extractfile(m).read().decode('utf-8','replace')
def text(r):
    if r[1]=='test262': return src.get(r[2])
    return subprocess.run(['git','-C','/home/user/broiler.js','show','18345e2b:conformance/parse/'+r[2]],capture_output=True).stdout.decode('utf-8','replace')
pat=re.compile(r'(async\s+function\s*\*?|function\s*\*)\s*[\w$]*\s*\(([^()]*)\)')
hits=[]
missing=0
for r in sl:
    s=text(r)
    if s is None: missing+=1; continue
    for m in pat.finditer(s):
        ps=[x.strip() for x in m.group(2).split(',') if x.strip()]
        if not ps or not all(re.fullmatch(r'[A-Za-z_$][\w$]*',x) for x in ps): continue
        if len(set(ps))<len(ps): hits.append((r[0],r[2][:80],m.group(0)[:60]))
print('missing',missing)
for h in hits: print(h)
