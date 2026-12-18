import json, sys, re
fn = sys.argv[1]; pat = re.compile(sys.argv[2])
with open(fn) as f:
    for ln, line in enumerate(f, 1):
        try: o = json.loads(line)
        except Exception: continue
        c = (o.get('message') or {}).get('content')
        if not isinstance(c, list): continue
        for b in c:
            if b.get('type') == 'tool_use' and b.get('name') == 'Bash':
                cmd = b['input'].get('command', '')
                if pat.search(cmd):
                    print(f'L{ln}: ' + cmd.replace('\n', ' \\n ')[:400])
