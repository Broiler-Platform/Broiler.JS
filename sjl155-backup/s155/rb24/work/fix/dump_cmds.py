import json, sys
# dump_cmds.py <jsonl> <substring> [max chars]: print Bash commands of a transcript holding <substring>
path, sub = sys.argv[1], sys.argv[2]
mx = int(sys.argv[3]) if len(sys.argv) > 3 else 3000
n = 0
for line in open(path, encoding="utf-8"):
    try:
        o = json.loads(line)
    except Exception:
        continue
    m = o.get("message") or {}
    c = m.get("content")
    if not isinstance(c, list):
        continue
    for part in c:
        if isinstance(part, dict) and part.get("type") == "tool_use" and part.get("name") == "Bash":
            n += 1
            cmd = (part.get("input") or {}).get("command", "")
            if sub in cmd:
                print("#%d %s" % (n, o.get("timestamp", "")))
                print(cmd[:mx])
                print("----")
