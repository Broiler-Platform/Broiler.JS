import json, re, sys, os
src, out = sys.argv[1:3]
n = 0
for line in open(src, encoding='utf-8'):
    m = re.match(r'^tt\("([^"]+)", (".*")\);\s*$', line)
    if not m: continue
    code = json.loads(m.group(2))
    open(os.path.join(out, m.group(1) + '.js'), 'w', encoding='utf-8').write(code + '\n')
    n += 1
print(n)
