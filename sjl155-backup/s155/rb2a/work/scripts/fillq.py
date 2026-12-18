"""RB-2a quote filler (python3 -I): replaces each line `@@Q <src> <a>-<b> | <note>@@` of a draft with a
provenance header and a ~~~~~ fence holding lines a..b of the source, cut mechanically (no byte retyped).
<src> is JS:<path> (git show 18345e2b in /home/user/broiler.js), VM:<path> (git show 731c0afc in
/home/user/Broiler.VM) or F:<absolute path>. CRLF line ends are written as LF and the header says so.
Usage: python3 -I fillq.py <draft> <out>
"""
import re
import subprocess
import sys

JS = ('/home/user/broiler.js', '18345e2b')
VM = ('/home/user/Broiler.VM', '731c0afc')
RECORDS = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md'


def source(src):
    kind, path = src.split(':', 1)
    if kind in ('JS', 'VM'):
        repo, rev = JS if kind == 'JS' else VM
        data = subprocess.run(['git', '-C', repo, 'show', rev + ':' + path], check=True, capture_output=True).stdout
        text = data.decode('utf-8')
    else:
        with open(path, encoding='utf-8', newline='') as f:
            text = f.read()
    crlf = '\r\n' in text
    return text.replace('\r\n', '\n').split('\n'), crlf


def label(src, a, b):
    kind, path = src.split(':', 1)
    if kind == 'JS':
        return '[MERGED Broiler.JS:%s@18345e2b L%d-%d]' % (path, a, b) if a != b else '[MERGED Broiler.JS:%s@18345e2b L%d]' % (path, a)
    if kind == 'VM':
        return '[MERGED Broiler.VM:%s@731c0afc L%d-%d]' % (path, a, b)
    if path == RECORDS:
        return '[RECORDS sjl-rest2/common-rules-1118-reconstructed.md L%d%s]' % (a, '' if a == b else '-%d' % b)
    return '[FILE %s L%d-%d]' % (path, a, b)


def main():
    draft, out = sys.argv[1], sys.argv[2]
    pat = re.compile(r'^@@Q (\S+) (\d+)-(\d+)(?: \| (.*))?@@$')
    res = []
    n = 0
    with open(draft, encoding='utf-8') as f:
        for line in f.read().split('\n'):
            m = pat.match(line)
            if not m:
                res.append(line)
                continue
            src, a, b, note = m.group(1), int(m.group(2)), int(m.group(3)), m.group(4)
            lines, crlf = source(src)
            body = lines[a - 1:b]
            assert body and all(x is not None for x in body), (src, a, b)
            head = label(src, a, b)
            extra = []
            if note:
                extra.append(note)
            if crlf:
                extra.append("the file's CRLF line ends written as LF")
            res.append(head + (' (' + '; '.join(extra) + ')' if extra else ''))
            res.append('')
            res.append('~~~~~text')
            res.extend(body)
            res.append('~~~~~')
            n += 1
    with open(out, 'w', encoding='utf-8') as f:
        f.write('\n'.join(res))
    print('quotes filled:', n)


main()
