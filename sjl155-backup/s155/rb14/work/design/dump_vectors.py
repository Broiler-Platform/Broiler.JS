# RB-14 (SJL-15.5 B-1 redo), designer, paper only: dump every engine vector's `script:` line at Broiler.JS R3 (f711a2b0)
# into one TSV (path, id, script) by `git show` (read-only), for scan3c-design.js's vector mode. Decides nothing.
# Run: python3 -I -B dump_vectors.py <worktree> <commit> <out.tsv>
import subprocess
import sys

wt, commit, out = sys.argv[1], sys.argv[2], sys.argv[3]
files = subprocess.run(['git', '-C', wt, 'ls-files', 'conformance/vectors'], capture_output=True, text=True, check=True).stdout.split()
rows = ['path\tid\tscript']
for f in sorted(x for x in files if x.endswith('.vectors')):
    text = subprocess.run(['git', '-C', wt, 'show', commit + ':' + f], capture_output=True, text=True, check=True).stdout
    vid = ''
    for line in text.split('\n'):
        if line.startswith('id: '):
            vid = line[4:].strip()
        elif line.startswith('script: '):
            rows.append(f + '\t' + vid + '\t' + line[8:].replace('\t', ' '))
with open(out, 'w', encoding='utf-8') as h:
    h.write('\n'.join(rows) + '\n')
print('vectors scripts', len(rows) - 1)
