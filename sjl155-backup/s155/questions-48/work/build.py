import json, sys, re
sys.path.insert(0, '.')
import qdata
Q = {x['num']: x for x in qdata.Q}
def block(x):
    out = [f"### Q-155-{x['num']}: {x['title']}", "", f"**Blocks:** {x['blocks']}", "", "**Question (as asked):**", ""]
    out.append("> " + x['question'])
    out.append("")
    out.append("**Options** (recommended first; each with its consequence):")
    out.append("")
    for i, (lab, desc) in enumerate(x['options']):
        lab_md = f"**\"{lab}\"**" if i == 0 else f"\"{lab}\""
        out.append(f"- {lab_md}: {desc}")
    out.append("")
    if x['extra']:
        out.append("**Notes** (not part of the question):")
        out.append("")
        for e in x['extra']:
            out.append(f"- {e}")
        out.append("")
    return "\n".join(out)
def calls():
    res = []
    for i, nums in enumerate(qdata.CALLS, 1):
        qs = []
        for n in nums:
            x = Q[n]
            qs.append({"header": f"Q-155-{n}", "multiSelect": False, "question": x['question'],
                       "options": [{"label": l, "description": d} for l, d in x['options']]})
        res.append(json.dumps({"questions": qs}, indent=2, ensure_ascii=False))
    return res
if __name__ == '__main__':
    for x in qdata.Q:
        ql = len(x['question']); ol = [len(d) for _, d in x['options']]
        print(x['num'], 'q', ql, 'opts', ol, 'labels', [len(l) for l,_ in x['options']], 'n', len(x['options']))
        assert ql <= 1100, x['num']
        assert 2 <= len(x['options']) <= 3
        assert x['options'][0][0].endswith('(Recommended)')
        assert f"(Q-155-{x['num']})" in x['question']

def render(files_text, fix_text=None):
    t = open('template.md').read()
    blocks = "\n".join(block(Q[n]) for n in sorted(Q))
    c = calls()
    t = t.replace('{{BLOCKS}}', blocks.rstrip('\n')).replace('{{CALL1}}', c[0]).replace('{{CALL2}}', c[1]).replace('{{CALL3}}', c[2]).replace('{{FILES}}', files_text).replace('{{FIXFILES}}', fix_text if fix_text is not None else open('fixfiles.md').read().rstrip('\n'))
    assert '{{' not in t
    return t
