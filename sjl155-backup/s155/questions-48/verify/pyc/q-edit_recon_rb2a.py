# Reconciliation fixer, 2026-12-11: exact replacements in the rb2a package, each asserted to occur once.
# (Applied once to the files of rb2a/work/pre-fix-recon/; it cannot be applied twice.)
R = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb2a/'
def edit(p, pairs):
    s = open(R + p).read()
    for old, new in pairs:
        assert s.count(old) == 1, (p, old[:70]); s = s.replace(old, new)
    open(R + p, 'w').write(s)
edit('design-1-1c.md', [
 ('''Q-155-50 "Admit it at commit 1, revise at 1a" (both recommended;''', '''Q-155-50 "Admit at 1, revise at 1a" (both recommended;'''),
 ('''| **none** (the home is [S], above; `code-map-1-2.md` D-1 recommended the compiler folder) |''',
  '''| **none** (the home as drafted, above, and not chosen: Q-155-53; `code-map-1-2.md` D-1 recommended the compiler folder) |'''),
])
edit('design-2.md', [
 ('''  v13's steps read their lists from `PARTC_COMMIT`, and the product tree outside `docs/` is equal [checked]; whether any
  build, test or step reads a `docs/` path from the candidate's own tree was not checked here [open], so the
  predictions of section 4 and of `design-1-1c.md` section 8 are written for the product tree and hold under either
  route only if none does.''',
  '''  v13's steps read their lists from `PARTC_COMMIT`, and the product tree outside `docs/` is equal [checked]. None of
  the 258 paths is one a step reads from the candidate's own tree [checked 2026-12-11 by the reconciliation fixer,
  read-only git: `git diff --name-status 783e5759 18345e2b` gives 255 added and 3 modified paths, all under `docs/`;
  v13 reads from the candidate's tree `run_probes.sh`, `prelude.js`, `epilogue.js`, `closure-suites.txt` (a frozen
  blob) and the parse-corpus tool's folder, none among them, and takes the part-C tools, 41c's dated file and the
  lists from `PARTC_COMMIT`; outside `docs/`, `git grep sjl-15-001 18345e2b` finds the bundle named only in comments,
  a generator script's text and `conformance/vectors` notes], so the predictions of section 4 and of
  `design-1-1c.md` section 8, written for the product tree, hold under either route.'''),
])
edit('SESSION-RESPONSE-rb2a-draft.md', [
 ('''4. **PR-155-5's home.** The request builder, regular-expression validator, message table, parse-thread hop and refusal
   move to `Broiler.JavaScript.Parser/SharedSyntax/` (internal, outside `Bridge/`), the bridge forwarding to them, and''',
  '''4. **PR-155-5's home.** As drafted (not chosen: Q-155-53), the request builder, regular-expression validator, message
   table, parse-thread hop and refusal move to `Broiler.JavaScript.Parser/SharedSyntax/` (internal, outside
   `Bridge/`), the bridge forwarding to them, and'''),
 ('''    `message-merge.txt`, `message-r1.txt`), the placeholder replaced by the two trailers exactly, last, from''',
  '''    `message-merge.txt` (under Q-155-54's first option only), `message-r1.txt`), the placeholder replaced by the two
    trailers exactly, last, from'''),
 ('''| Recorded order, defects not re-made (rec.) | Admit it at commit 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |''',
  '''| Recorded order, defects not re-made (rec.) | Admit at 1, revise at 1a (rec.) | 1, 1a, 2 | one admitted failure |'''),
 ('''`WORK_BASE_RULE` and the conditional NEXT_Q (main moved)), 4 and 6.
''', '''`WORK_BASE_RULE` and the conditional NEXT_Q (main moved)), 4 and 6.

## Reconciliation fixer after the two reviews (2026-12-11)

Two read-only reviews (the v13 fixes; the question set) were checked and the findings that held were fixed, before
anything gated ran; pre-fix copies are in `rb2a/work/pre-fix-recon/`. In this package: decision 4 now opens "As
drafted (not chosen: Q-155-53)"; decision 13 marks `message-merge.txt` as used under Q-155-54's first option only;
"How the answers combine" carries Q-155-50's shortened first label ("Admit at 1, revise at 1a"), and the
Q-155-49 × Q-155-53 combinations are in `s155/questions-48/QUESTIONS.md` section 5; `design-1-1c.md`'s path table no
longer labels the home [S] (it is drafted, Q-155-53), and its sections 2, 7 and 9 carry the shortened label;
`design-2.md` route (B) states the docs-read check (none of the 258 paths is read from a candidate's tree), which the
first text left open. `facts-1-2.md` is unchanged (RB-2a's verifier recorded its sum, `c24cc5fc...`; its section 13
drafts keep their first numbers, mapped in `QUESTIONS.md` section 2). The trailer finding on `rb2a/work/` was checked:
every exact first trailer line there had already been replaced by a marker by the RB-2a fixer
(`rb2a/work/pre-fix/SUMS-before-redaction.txt`); only the session-link trailer line remains in six work files, and it
holds no model identifier and no e-mail address. `s155/rb2a-report.md` line 6 (outside this package) quotes a model
identifier and an address; it is the session's to redact.
'''),
])
# second pass: the two other places design-1-1c.md quotes Q-155-50's first label
edit('design-1-1c.md', [
 ('''**needed only if Q-155-50 is answered "Admit it at commit 1, revise at 1a"**''', '''**needed only if Q-155-50 is answered "Admit at 1, revise at 1a"**'''),
 ('''recommended "Admit it at commit 1,
  revise at 1a".''', '''recommended "Admit at 1, revise at
  1a".'''),
])
