import json, sys, re
for path in sys.argv[1:]:
    n=0
    for line in open(path):
        try: d = json.loads(line)
        except Exception: continue
        msg = d.get('message') or {}
        content = msg.get('content') if isinstance(msg, dict) else None
        if not isinstance(content, list): continue
        for c in content:
            if c.get('type') == 'tool_use' and c.get('name') == 'Bash':
                n+=1
                cmd = c['input'].get('command','')
                cmd2 = re.sub(r"<<'?EOF'?.*?\nEOF", "<<HEREDOC", cmd, flags=re.S)
                cmd2 = re.sub(r"printf '[^']*'", "printf X", cmd2)
                for m in re.finditer(r'(?<![0-9&<])(>>?)\s*([^\s;&|)]+)', cmd2):
                    t = m.group(2)
                    if t.startswith('&'): continue
                    cds = re.findall(r'cd ([^ ;&]+)', cmd2[:m.start()])
                    print(path[-23:], f"#{n}", m.group(1), t, 'cwd=', (cds[-1] if cds else '?'))
                for m in re.finditer(r'\b(cp|mv|mkdir -p|tar [^|;]*-C|rm)\s+([^;&|]+)', cmd2):
                    print(path[-23:], f"#{n}", m.group(1), m.group(2)[:160])
