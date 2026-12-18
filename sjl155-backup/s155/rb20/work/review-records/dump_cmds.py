import json, sys
path = sys.argv[1]; want = set(int(x) for x in sys.argv[2].split(','))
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
            if n in want:
                print(f"=== #{n} ts={d.get('timestamp')}")
                print(c['input'].get('command', '')[:int(sys.argv[3]) if len(sys.argv)>3 else 1500])
