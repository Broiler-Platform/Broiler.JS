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
                for m in re.finditer(r'(?:>>?|\btee\s+(?:-a\s+)?|\bcp\s+(?:-\w+\s+)*\S+\s+|\bmv\s+(?:-\w+\s+)*\S+\s+|\bmkdir\s+(?:-p\s+)?|\brm\s+(?:-\w+\s+)*|\btouch\s+)(\S+)', cmd):
                    t = m.group(1)
                    if re.search(r'b1/inputs|b1probes|/v13/|js-sjl155|Broiler\.VM|/s155/ref|running-stages\.txt$|scratchpad/sjl-rest2/[^/]+$', t) or (t.startswith('/') and 'rb14' not in t and 'RB-14' not in t and not t.startswith('/dev/null')):
                        print(a[:8], o.get('timestamp','')[11:19], m.group(0)[:150])
