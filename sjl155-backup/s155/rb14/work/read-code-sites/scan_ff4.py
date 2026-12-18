# Reader scratch (RB-14, code-sites): a heuristic text scan of step inputs for FF4's composition shape: a function or
# arrow whose parameter list holds an initialiser ("=" inside the parens) and whose body declares `var N` or
# `function N` for a parameter name N, or `var arguments`. Prints file, shape and the line. Heuristic: one level of
# parentheses in the parameter list, the body up to the matching brace by counting.
import re
import sys

HEAD = re.compile(r'(?:function\s*\*?\s*[\w$]*\s*\(|(?<![\w$])\()')


def matching(text, start, open_ch, close_ch):
    depth = 0
    for i in range(start, len(text)):
        c = text[i]
        if c == open_ch:
            depth += 1
        elif c == close_ch:
            depth -= 1
            if depth == 0:
                return i
    return -1


def names_of(params):
    names = []
    for part in re.split(r',', params):
        m = re.match(r'\s*(?:\.\.\.)?\s*([A-Za-z_$][\w$]*)', part)
        if m:
            names.append(m.group(1))
    return names


for path in sys.argv[1:]:
    text = open(path, encoding='utf-8', errors='replace').read()
    for m in HEAD.finditer(text):
        open_at = m.end() - 1
        close_at = matching(text, open_at, '(', ')')
        if close_at < 0:
            continue
        params = text[open_at + 1:close_at]
        if '=' not in params:
            continue
        rest = text[close_at + 1:close_at + 6]
        body_at = text.find('{', close_at)
        if body_at < 0 or not re.match(r'\s*(=>\s*)?\{', text[close_at + 1:body_at + 1]):
            continue
        body_end = matching(text, body_at, '{', '}')
        body = text[body_at:body_end + 1]
        for name in names_of(params) + ['arguments']:
            if re.search(r'\b(var|function)\s+' + re.escape(name) + r'\b', body):
                line = text.count('\n', 0, m.start()) + 1
                print(path.rsplit('/', 1)[-1] + '\t' + name + '\tL' + str(line))
