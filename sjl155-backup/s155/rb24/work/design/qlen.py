# RB-17 designer, paper only: the length in characters of each "> " quoted question block of design-3d.md section 12
# (the owner-question limit is 1,000). Run: python3 -I -B qlen.py <design-3d.md>
import sys

lines = open(sys.argv[1], encoding='utf-8').read().split('\n')
start = next(i for i, l in enumerate(lines) if l.startswith('## 12.'))
end = next(i for i, l in enumerate(lines) if l.startswith('## 13.'))
block = []
for l in lines[start:end] + ['']:
    if l.startswith('> '):
        block.append(l[2:])
    elif block:
        text = ' '.join(block)
        print(len(text), text[:60])
        block = []
