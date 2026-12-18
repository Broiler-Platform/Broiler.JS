import json, sys, re
for path in sys.argv[1:]:
    n = 0
    for line in open(path):
        try: d = json.loads(line)
        except Exception: continue
        msg = d.get('message') or {}
        content = msg.get('content') if isinstance(msg, dict) else None
        if not isinstance(content, list): continue
        for c in content:
            if c.get('type') == 'tool_use' and c.get('name') == 'Bash':
                n += 1
                cmd = c['input'].get('command', '')
                if re.search(r'\bpython3\b|/node\b|\bnode\b', cmd):
                    cds = re.findall(r'cd ([^ ;&]+)', cmd)
                    uses = re.findall(r'(\$\(python3[^)]{0,40}|python3 [^ ]+ [^ ]+|\S*node\S* [^ ]+)', cmd)
                    print(path[-23:], f"#{n}", cds, uses[:4])
