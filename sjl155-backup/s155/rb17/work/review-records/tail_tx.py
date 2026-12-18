import json, sys
fn = sys.argv[1]; want = set(int(x) for x in sys.argv[2].split(','))
with open(fn) as f:
    for ln, line in enumerate(f, 1):
        if ln not in want: continue
        for b in json.loads(line)['message']['content']:
            if b.get('type') == 'tool_use':
                print(f'--- L{ln}'); print(b['input'].get('command', '')[-500:])
