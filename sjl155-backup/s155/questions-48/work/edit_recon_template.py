# Reconciliation fixer, 2026-12-11: exact replacements in template.md and build.py, each asserted to occur once.
# (Applied once to the pre-fix files of work/pre-fix-recon/; it cannot be applied twice.)
def edit(p, pairs):
    s = open(p).read()
    for old, new in pairs:
        assert s.count(old) == 1, (p, old[:70]); s = s.replace(old, new)
    open(p, 'w').write(s)
edit('template.md', [
 ('''| Q-155-52 | new probes of K14's shapes and of dynamic functions | **RB-4** (the B-1 probe manifest is hashed before its first locked step) | RB-2a decision 9(e) | v13 requires a `dynfn-` probe; no K14 probe drafted | 2 |''',
  '''| Q-155-52 | new probes of K14's shapes and of dynamic functions | **RB-4** (the B-1 probe manifest is hashed before its first locked step) | RB-2a decision 9(e) | no B-1 probe manifest is hashed until answered (the session's hold; nothing in v13 enforces it); v13's `dynfn-` requirement stands meanwhile | 2 |'''),
 ('''| Recorded order, defects not re-made (rec.) | Admit it at commit 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |''',
  '''| Recorded order, defects not re-made (rec.) | Admit at 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |'''),
 ('''**Q-155-49 with Q-155-53:** under Q-155-49's second option the indirect eval's extent is the lost 1b's
(`JSContext.cs`, a second `Eval` overload) whatever Q-155-53 says; Q-155-53 then governs the pieces' home and the
direct eval's records only.''',
  '''**Q-155-49 with Q-155-53:** under Q-155-49's second option the indirect eval's extent is the lost 1b's
(`JSContext.cs`, a second `Eval` overload) whatever Q-155-53 says; Q-155-53 then governs the pieces' home and the
direct eval's records only, and its second and third options' "Engine unchanged" and "no engine ... file" do not hold
for commit 1b. Under Q-155-49's first option with Q-155-53's third ("Only recorded paths outside"), commit 1 cannot
carry the compile-only extent Q-155-49's first option names: the indirect eval's list is held through evaluation (1a's
extent, reading (n) given up), so the two answers together change a recorded reading, which is the owner's to do;
the design would then write commit 1 with 1a's extent (`design-1-1c.md` 3.1a, route (e2)). Q-155-53's question
states both combinations, and Q-155-49's second option names `JSContext.cs`.'''),
 ('''{{FILES}}
''', '''{{FILES}}

## 9. Reconciliation fixer's changes (2026-12-11, after the two reviews of this set and of the v13 fixes)

Pre-fix copies are under each folder's `work/pre-fix-recon/`; the edit scripts are
`s155/questions-48/work/edit_recon_qdata.py`, `edit_recon_template.py` and `edit_recon_rb2a.py`. Nothing gated ran; the
v13 self-test's fixture parts ran once, confined to `s155/v13/selftest/recon-harness/` (337 passed, 0 failed; moved
after the run to `s155/v13/work/recon-harness/`).

{{FIXFILES}}
'''),
])
edit('build.py', [
 ('''def render(files_text):''', '''def render(files_text, fix_text=None):'''),
 ('''.replace('{{FILES}}', files_text)''', '''.replace('{{FILES}}', files_text).replace('{{FIXFILES}}', fix_text if fix_text is not None else open('fixfiles.md').read().rstrip('\\n'))'''),
])
