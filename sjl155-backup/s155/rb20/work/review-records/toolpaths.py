import json, sys
for path in sys.argv[1:]:
    for line in open(path):
        try: d = json.loads(line)
        except Exception: continue
        msg = d.get('message') or {}
        content = msg.get('content') if isinstance(msg, dict) else None
        if not isinstance(content, list): continue
        for c in content:
            if c.get('type') == 'tool_use' and c.get('name') != 'Bash':
                inp = c.get('input', {})
                print(path[-23:], c.get('name'), inp.get('file_path') or inp.get('path') or inp.get('pattern') or str(inp)[:100])
