import json, sys
# show_calls.py <jsonl> <max chars> <n>...: print the given Bash calls (1-based) with their timestamps
path, mx = sys.argv[1], int(sys.argv[2])
want = set(int(x) for x in sys.argv[3:])
n = 0
for line in open(path, encoding="utf-8"):
    try:
        o = json.loads(line)
    except Exception:
        continue
    c = (o.get("message") or {}).get("content")
    if not isinstance(c, list):
        continue
    for part in c:
        if isinstance(part, dict) and part.get("type") == "tool_use" and part.get("name") == "Bash":
            n += 1
            if n in want:
                print("#%d %s :: %s" % (n, o.get("timestamp", "")[:19], (part.get("input") or {}).get("command", "")[:mx].replace("\n", " \\n ")))
