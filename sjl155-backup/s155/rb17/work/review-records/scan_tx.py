import json, re, sys
pats = {
 'procsub': re.compile(r'[<>]\('),
 'devnull': re.compile(r'/dev/(null|stdout|stdin|shm)|/proc/self/fd'),
 '2>&1': re.compile(r'2>&1'),
 'sed-i': re.compile(r'\bsed\s+(-[a-zA-Z]*i|--in-place)'),
 'kill': re.compile(r'\b(pkill|killall)\b'),
 'env': re.compile(r'(^|[;&|\s])(env|printenv|set)(\s*$|\s*[|;&])|\bexport\s+-p|\bdeclare\s+-[px]'),
 'fetch': re.compile(r'git\s+(\S+\s+)*fetch|\bcurl\b|\bwget\b'),
 'tmpext': re.compile(r'\.(tmp|new|x)\b'),
 'dotnet': re.compile(r'\bdotnet\b|run\.sh'),
 'gitmut': re.compile(r'\bgit\s+(-C\s+\S+\s+)?(commit|checkout|switch|reset|branch|merge|rebase|push|stash|add|tag|worktree)\b'),
 'secret': re.compile(r'TOKEN|SECRET|PASSWORD|CREDENTIAL|EMAIL|\bAUTH', re.I),
}
for fn in sys.argv[1:]:
    with open(fn) as f:
        for ln, line in enumerate(f, 1):
            try: o = json.loads(line)
            except Exception: continue
            msg = o.get('message') or {}
            c = msg.get('content')
            if not isinstance(c, list): continue
            for b in c:
                if b.get('type') != 'tool_use': continue
                name = b.get('name'); inp = b.get('input', {})
                if name == 'Bash':
                    cmd = inp.get('command', '')
                    hits = [k for k, p in pats.items() if p.search(cmd)]
                    # git status/rev-parse without GIT_OPTIONAL_LOCKS=0
                    for m in re.finditer(r'(\S*)\s*git\s+(?:-C\s+\S+\s+)?(status|rev-parse)\b', cmd):
                        pre = cmd[max(0, m.start()-40):m.start()+5]
                        if 'GIT_OPTIONAL_LOCKS=0' not in cmd: hits.append('gitlock')
                    if re.search(r'\bpython3?\b', cmd) and not re.search(r'python3\s+-I\s+-B|python3\s+-B\s+-I', cmd): hits.append('py-noIB')
                    if re.search(r'\bpython3\b|\bnode\b', cmd):
                        mcd = re.match(r'\s*cd\s+(\S+)', cmd)
                        if not mcd or 'rb17/work' not in mcd.group(1): hits.append('interp-cwd?')
                    for m in re.finditer(r'(?<![<>&0-9])>{1,2}\s*([^\s;&|)]+)', cmd):
                        t = m.group(1)
                        if '&' in t: continue
                        if 'sjl-rest2' not in t and not t.startswith('$'): hits.append('redir:'+t[:60])
                    if hits:
                        print(f'{fn.split("/")[-1][:23]} L{ln} {sorted(set(hits))} :: {cmd[:300]!r}')
                elif name in ('Write', 'Edit', 'NotebookEdit'):
                    p = inp.get('file_path', '')
                    if '/sjl-rest2/s155/rb17/' not in p and 'RB-17-actions.log' not in p:
                        print(f'{fn.split("/")[-1][:23]} L{ln} WRITE-OUTSIDE {p}')
