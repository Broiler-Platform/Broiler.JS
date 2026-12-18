import json, re, sys, os
pat = {
 'procsub': re.compile(r'<\('),
 'devnull': re.compile(r'/dev/(null|stdout|stdin)|/proc/self/fd'),
 '2>&1': re.compile(r'2>&1'),
 'echo-filler': re.compile(r';\s*echo\b|&&\s*echo\b|\|\s*cat\b|;\s*true\b|\|\s*head -0'),
 'git-nolock': re.compile(r'\bgit\b(?![^;&|]*GIT_OPTIONAL_LOCKS)'),
 'config-v13': re.compile(r'config-v13'),
 'sed-i': re.compile(r'sed\s+-i'),
 'env': re.compile(r'\benv\b|printenv|\bset\b\s*$'),
 'devshm': re.compile(r'/dev/shm'),
 'fetch': re.compile(r'git\s+fetch|curl|wget'),
 'pkill': re.compile(r'pkill|killall'),
 'python-noI': re.compile(r'python3(?!\s+-I)'),
 'dotnet': re.compile(r'\bdotnet\b|run\.sh'),
}
for path in sys.argv[1:]:
    name = os.path.basename(path)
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
                hits = []
                for k, p in pat.items():
                    if k == 'git-nolock':
                        for m in re.finditer(r'(^|[;&|(\s])git\s', cmd):
                            pre = cmd[max(0, m.start()-60):m.start()+1]
                            if 'GIT_OPTIONAL_LOCKS=0' not in pre:
                                hits.append(k); break
                    elif p.search(cmd): hits.append(k)
                if hits:
                    print(f"{name} #{n} {','.join(sorted(set(hits)))} :: {cmd[:300]!r}")
    print(f"{name} total bash {n}")
