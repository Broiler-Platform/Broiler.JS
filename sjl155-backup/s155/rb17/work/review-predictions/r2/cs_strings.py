# Reviewer's extractor: C# string literals (regular, verbatim, raw, interpolated treated as plain) from test sources at o3c,
# joined across '+' concatenations; writes JSON lines {label, src} for asv.js. Reads git objects via git show (read only).
import json, os, re, subprocess, sys
repo, rev, out = sys.argv[1], sys.argv[2], sys.argv[3]
projects = sys.argv[4:]
env = dict(os.environ, GIT_OPTIONAL_LOCKS='0')
files = []
for p in projects:
    files += [f for f in subprocess.run(['git', '-C', repo, 'ls-tree', '-r', '--name-only', rev, '--', p], capture_output=True, text=True, env=env).stdout.split('\n') if f.endswith('.cs')]
def lits(s):
    i, n = 0, len(s); res = []
    while i < n:
        c = s[i]
        if s.startswith('//', i): i = s.find('\n', i); i = n if i < 0 else i; continue
        if s.startswith('/*', i): j = s.find('*/', i + 2); i = n if j < 0 else j + 2; continue
        if c == "'":
            m = re.match(r"'(\\.|[^'\\])*'", s[i:]); i += len(m.group(0)) if m else 1; continue
        m = re.match(r'(\$*)(@?)(\$*)("{3,})', s[i:])
        if m:
            q = m.group(4); j = s.find(q, i + len(m.group(0)))
            if j < 0: break
            body = s[i + len(m.group(0)):j]
            lines = body.split('\n')
            if len(lines) > 1:
                ind = lines[-1]; lines = [l[len(ind):] if l.startswith(ind) else l for l in lines[1:-1]]; body = '\n'.join(lines)
            res.append((i, j + len(q), body)); i = j + len(q); continue
        m = re.match(r'(\$?@|@\$)"', s[i:])
        if m:
            j = i + len(m.group(0)); buf = []
            while j < n:
                if s[j] == '"':
                    if j + 1 < n and s[j + 1] == '"': buf.append('"'); j += 2; continue
                    break
                buf.append(s[j]); j += 1
            res.append((i, j + 1, ''.join(buf))); i = j + 1; continue
        m = re.match(r'\$?"', s[i:])
        if m:
            j = i + len(m.group(0)); buf = []
            while j < n and s[j] != '"' and s[j] != '\n':
                if s[j] == '\\' and j + 1 < n:
                    e = s[j + 1]; buf.append({'n': '\n', 't': '\t', 'r': '\r', '0': '\0', '"': '"', "'": "'", '\\': '\\'}.get(e, '\\' + e)); j += 2; continue
                buf.append(s[j]); j += 1
            res.append((i, j + 1, ''.join(buf))); i = j + 1; continue
        i += 1
    return res
n = 0
with open(out, 'w') as o:
    for f in files:
        s = subprocess.run(['git', '-C', repo, 'show', rev + ':' + f], capture_output=True, text=True, env=env).stdout
        L = lits(s); k = 0
        while k < len(L):
            st, en, body = L[k]; parts = [body]; j = k
            while j + 1 < len(L) and re.fullmatch(r'\s*\+\s*', s[L[j][1]:L[j + 1][0]]): j += 1; parts.append(L[j][2])
            src = ''.join(parts)
            if len(src) >= 6: o.write(json.dumps({'label': f + ':' + str(s.count('\n', 0, st) + 1), 'src': src}) + '\n'); n += 1
            k = j + 1
print(len(files), 'files', n, 'literals')
