import json, sys, re, os
d = sys.argv[1]
for a in sys.argv[2:]:
    for line in open(os.path.join(d, 'agent-' + a + '.jsonl'), encoding='utf-8'):
        try: o = json.loads(line)
        except Exception: continue
        c = (o.get('message') or {}).get('content')
        if not isinstance(c, list): continue
        for b in c:
            if b.get('type') == 'tool_use' and b.get('name') == 'Bash':
                cmd = b['input'].get('command', '')
                if re.search(r'\bnode\b|python3?\b', cmd):
                    py = re.findall(r'python3?[^\n|;&]{0,20}', cmd)
                    cds = re.findall(r'cd\s+(\S+)', cmd)
                    print(a[:8], o.get('timestamp','')[11:19], 'PY:', py[:3], 'CD:', cds[:3], '::', cmd[:160].replace('\n',' \\n '))
