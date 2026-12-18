import sys, os, re
for fn in sorted(os.listdir(sys.argv[1])):
    blocks = open(os.path.join(sys.argv[1], fn), encoding='utf-8').read().split('\n\n')
    for b in blocks:
        kv = {}
        for line in b.split('\n'):
            m = re.match(r'^([a-z0-9.\-]+):\s?(.*)$', line)
            if m and m.group(1) not in kv: kv[m.group(1)] = m.group(2)
        if 'divergence.broiler-js' in kv:
            d = kv['divergence.broiler-js']
            row = re.match(r'row (\S+?):', d)
            print('\t'.join([kv.get('id',''), (row.group(1) if row else '-'), kv.get('op',''), kv.get('out','')[:40], (kv.get('script') or kv.get('in',''))[:90], d[d.find(':')+1:][:150]]))
