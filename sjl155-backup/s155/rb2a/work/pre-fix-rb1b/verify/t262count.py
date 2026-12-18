import tarfile, re, sys, collections, json
T='/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/work/t262.tar.gz'
tf=tarfile.open(T)
root='test262-ccaac100ff49d81e9ff47a75ff4c60e0bd3f262e/'
subs={'e-eval':['test/language/eval-code/'],'e-annexb':['test/annexB/'],'e-class':['test/language/statements/class/elements/','test/language/expressions/class/elements/']}
files=collections.defaultdict(dict)
for m in tf:
    if not m.isfile() or not m.name.endswith('.js'): continue
    p=m.name[len(root):]
    if '_FIXTURE' in p: continue
    for k,ps in subs.items():
        if any(p.startswith(x) for x in ps):
            files[k][p]=tf.extractfile(m).read().decode('utf-8','replace')
out={}
for k,d in files.items():
    neg=collections.Counter(); excl=0; flagsN=collections.Counter()
    for p,s in d.items():
        meta=re.search(r'/\*---(.*?)---\*/', s, re.S); md=meta.group(1) if meta else ''
        if re.search(r'\$262\.agent|IsHTMLDDA|AbstractModuleSource', s): excl+=1
        mm=re.search(r'negative:\s*\n\s*phase:\s*(\w+)', md)
        if mm: neg[mm.group(1)]+=1
    out[k]={'files':len(d),'neg':dict(neg),'excl_pattern':excl}
    if k=='e-eval':
        out[k]['direct']=sum(1 for p in d if '/direct/' in p); out[k]['indirect']=sum(1 for p in d if '/indirect/' in p)
    if k=='e-class':
        out[k]['split']=[sum(1 for p in d if p.startswith(x)) for x in subs['e-class']]
print(json.dumps(out,indent=1))
