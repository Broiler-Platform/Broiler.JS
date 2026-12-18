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
                exported = 'export GIT_OPTIONAL_LOCKS=0' in cmd
                for m in re.finditer(r'(?:^|[;&|(\s$])git\s+(\S+)', cmd):
                    pre = cmd[max(0, m.start()-40):m.start()+1]
                    if 'GIT_OPTIONAL_LOCKS=0' in pre: continue
                    if exported and cmd.find('export GIT_OPTIONAL_LOCKS=0') < m.start(): continue
                    print(path[-23:], f"#{n}", 'git', m.group(1), '::', cmd[max(0,m.start()-60):m.start()+80].replace('\n',' '))
