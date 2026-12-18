import json, sys, re
for path in sys.argv[1:]:
    n = 0; hits=[]
    for line in open(path):
        try: d = json.loads(line)
        except Exception: continue
        msg = d.get('message') or {}
        content = msg.get('content') if isinstance(msg, dict) else None
        if not isinstance(content, list): continue
        for c in content:
            if c.get('type') == 'tool_use':
                if c.get('name') == 'Bash':
                    n += 1
                    cmd = c['input'].get('command', '')
                    if ('js-sjl155' in cmd or 'broiler.js' in cmd or 'Broiler.VM' in cmd) and re.search(r'(^|[;&|]\s*)(sed|cat|grep|head|find|awk|ls)\b', cmd):
                        # crude: does it read worktree files without git?
                        if re.search(r'cd /home/user/js-sjl155[^;&]*?(&&|;)\s*(sed|cat|grep -r|grep -n|find|awk)', cmd) or re.search(r'(sed|cat|grep)[^|;]*/home/user/(js-sjl155|broiler\.js|Broiler\.VM)/', cmd):
                            hits.append(f"#{n}")
                elif c.get('name') in ('Read','Grep','Glob'):
                    p = json.dumps(c['input'])
                    if '/home/user/' in p: hits.append(c.get('name')+':'+p[:120])
    print(path[-23:], len(hits), hits[:40])
