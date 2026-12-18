# Reader scratch (RB-14, code-sites): stream the pinned test262 tar from stdin, print the test files whose text matches
# each named pattern (no extraction to disk).
import re
import sys
import tarfile

PATTERNS = {
    'paren-use-strict': re.compile(r'\(\s*["\']use strict["\']\s*\)'),
    'var-shadows-param-with-default': re.compile(r'function\s*\w*\s*\(([^)]*=[^)]*)\)\s*\{[^}]*\bvar\b'),
}

with tarfile.open(fileobj=sys.stdin.buffer, mode='r|gz') as tar:
    for member in tar:
        if not member.isfile() or not member.name.endswith('.js') or '/test/' not in member.name:
            continue
        data = tar.extractfile(member).read().decode('utf-8', 'replace')
        for name, pattern in PATTERNS.items():
            if name == 'paren-use-strict' and pattern.search(data):
                print(name + '\t' + member.name.split('/test/', 1)[1])
