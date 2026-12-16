# SJL-15.5's B-1 redo, commit 3e: the admission under answers 140a and 141a (dated text of 2026-12-16)

Written by v13 fix 12 on 2026-12-16, under rulings (lxxxiii) and (lxxxiv) (records `common-rules-1118-reconstructed.md`
L1148 and L1151), after design-3e (`rb20/design-3e.md` dbd571f5) was accepted and before commit 3e's candidate is made
(no 3e build, development check, diag run or gated step has run). It is pinned by its SHA-256 in `v13/scripts/mk-admit-v13.py`
(`DATED_140A`) and listed in the cont list; it is not edited: a change is a new text at a new path, a new pin and a new
v13 list. Paths are relative to `sjl-rest2/s155/`.

## 1. The answers (records L1150, cut mechanically; the option labels are the owner's words)

> 140a Q-155-107 (the arrow corrections, 137a): "Correct all at 3e (Recommended)" - all four corrections; one v13 admission stage before 3e's candidate: two admit rows, two allow rows, a new D1 expected file, the new reference list and the change to the 'written before commit 1' proof.

> 141a Q-155-108 (3e's other answer changes): "List all (Recommended)" - 3e takes FF3, FF5's scans (read through DirectEvalOrWithWithin, decision 2) and the alias reads whole; one dated text admits 3a-10, 3a-21, 3a-41 and s12-offset-key, allow rows for those and 3b-17, the D1 file's EXPECT values.

Their questions are design-3e section 12 (Q-155-107, Q-155-108). Answer 144a (two diag runs) and the budgets of (lxxxiv)
belong to 3e's candidate stage, not to this text.

## 2. The six admission rows (step d, against the reference)

Each row's reference answer is `$REF/d/rows.tsv`'s and equals commit 3d's (`b1/c3d-g/d/rows.tsv`); each new answer is
the SHA-256 form check-step writes (`sha256:` and the SHA-256 of the normalised output) of node v22.23.5's full output,
`rb20/work/design/predicted-outputs/<name>.3e.out.txt` (design-3e 7.3), equal to the recorded node answer
(`rb20/work/read-tests-and-moves/snip82-node.tsv`). Every move is toward node and the edition. No row is an away move.

| Key | Answer | Reference and 3d answer | New answer (node's) | Node's answer, the moved lines | Reason |
|---|---|---|---|---|---|
| `d\|snippet\|s12-function-kinds` | 140a | `sha256:9a59c7844bde3dcd71d3300d71233a0a6cb278ba1e784d345a5b29caa4412563` | `sha256:42ca4934995075a42b7d1e97404ffcfe36a1944a01b83361a3bf3d8643bfb10e` | fk-arrow-simple, fk-arrow-non-simple, fk-async-arrow `undefined,undefined` -> `1,number`; the other 24 lines unchanged | design-3e 3.3, 3.4 (the fk-arrow rows: the model's Annex B entry lists give a block function named like an arrow's parameter no alias; K1) |
| `d\|snippet\|3a-38-param-named-arguments` | 140a | `sha256:770d06a5fa38893100c8ffef1ff6760bb99d2a5679906a320068fadab80b85cd` | `sha256:a4c247b05f8b8b6d47a79b177cfb33d4517f0e149f3eace9397c05e164ba34db` | `undefined` -> `number` | design-3e 3.4 (R-3a-6, 121a: the model's entry list in place of the bridge's; K1) |
| `d\|snippet\|3a-10-arrow-at-program` | 141a | `sha256:73044121e1cd1c159f6009f2c3f592e38668142fc969a7440e6d922dae0b9b0f` | `sha256:459260f6da37df5ae63e61ebdb197be1f1afabddc52302f9834d490e04836bf2` | `function\|object` -> `function\|undefined` | design-3e 3.1 item 1 (R-3a-5: a Script has no arguments object) |
| `d\|snippet\|3a-21-arrow-param-eval` | 141a | `sha256:139f8e3959ee54d337988367c6bcffa0d89f25e3299c28c10a17064b0442405c` | `sha256:8cecb1e0dc3aee2ebc556f1a031f9fec93df3f78f03601fd80fd6ce8618108c4` | `param\|object` -> `param\|undefined` | design-3e 3.1 item 1 (R-3a-5) |
| `d\|snippet\|3a-41-nonsimple-var-arguments` | 141a | `sha256:62e6d259f5621c6754eaad0625792505979414620bf42e71b72f52f2e02dac32` | `sha256:88af83a2bbd8f6c823bfed6a016b1941dcd6197a5b2f85c3370120b7db733dff` | `object\|object` -> `object\|function` | design-3e 3.3 (a) (R-3a-7: the copy-out sets the body's var; K14) |
| `d\|snippet\|s12-offset-key` | 141a | `sha256:5f5ba20ac450a966473f2a0554579d15579b0a7b37b55e4c56636479f7d502dd` | `sha256:1a08351afa1c98bd55b8f6da5b1d2cbeb9ddb733597c11da462a8edc9ed4937f` | key-in-heritage `THROWS ReferenceError` -> `heritage`; the other 19 lines unchanged | design-3e 3.2 (FF5's scans read through DirectEvalOrWithWithin; key-in-heritage) |

The block below is what `mk-admit-v13.py`'s `dated_140a()` reads (key, reference answer, new answer, direction, answer),
and appends to the admission table after 129a's rows, each as `d TAB <key> TAB exact:<reference answer> TAB exact:<new
answer> TAB <this file>:<line> (<answer>; toward)`. The rows carry no commit id, as 125a's and 129a's do (rulings (lv) R-1,
(lxviii)(4)); against the previous commit a move still needs its allow row (98a), so only a commit whose allow file names
the row with both answers takes it: commit 3e's (section 5). Commit 3d is made and is not retaken; a move of these keys at
3d (no allow file, as RB-19 ran) stops.

```admit-140a-141a
d|snippet|s12-function-kinds	sha256:9a59c7844bde3dcd71d3300d71233a0a6cb278ba1e784d345a5b29caa4412563	sha256:42ca4934995075a42b7d1e97404ffcfe36a1944a01b83361a3bf3d8643bfb10e	toward	140a
d|snippet|3a-38-param-named-arguments	sha256:770d06a5fa38893100c8ffef1ff6760bb99d2a5679906a320068fadab80b85cd	sha256:a4c247b05f8b8b6d47a79b177cfb33d4517f0e149f3eace9397c05e164ba34db	toward	140a
d|snippet|3a-10-arrow-at-program	sha256:73044121e1cd1c159f6009f2c3f592e38668142fc969a7440e6d922dae0b9b0f	sha256:459260f6da37df5ae63e61ebdb197be1f1afabddc52302f9834d490e04836bf2	toward	141a
d|snippet|3a-21-arrow-param-eval	sha256:139f8e3959ee54d337988367c6bcffa0d89f25e3299c28c10a17064b0442405c	sha256:8cecb1e0dc3aee2ebc556f1a031f9fec93df3f78f03601fd80fd6ce8618108c4	toward	141a
d|snippet|3a-41-nonsimple-var-arguments	sha256:62e6d259f5621c6754eaad0625792505979414620bf42e71b72f52f2e02dac32	sha256:88af83a2bbd8f6c823bfed6a016b1941dcd6197a5b2f85c3370120b7db733dff	toward	141a
d|snippet|s12-offset-key	sha256:5f5ba20ac450a966473f2a0554579d15579b0a7b37b55e4c56636479f7d502dd	sha256:1a08351afa1c98bd55b8f6da5b1d2cbeb9ddb733597c11da462a8edc9ed4937f	toward	141a
```

## 3. 3b-17: an allow row only

141a lists `3b-17-bridge-only-alias-global-eval` among the allow rows. Its predicted 3e answer is the reference's own
(`sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f`, `function:2`, node's), so it needs no admission row (check-step's `ref_ok`); 129a's admission row of its 3b
answer (`sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b`, the admitted TypeError, admit-v13.tsv L2336) stays and is no longer used once 3e answers as the
reference does. Its allow row names `sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b -> sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f` against 3d.

## 4. The B-1 probe ff2-arrow-destructured (140a: the new reference list and the proof)

105a's list `b1/notes/dated/b1probe-ref-2026-12-12.tsv` (`adc48e8769393a4b1e67b66462d103413685fdaad4fd345b7724320c040f0096`, config-v13.sh `B1REF_LIST`) reads ff2-arrow-destructured against the reference
at every commit (`ff2-arrow-destructured 1 * reference`). 140a's correction R-3d-1 moves it `undefined` -> `5` (node's,
its manifest's) at 3e. The new list `v13/docs/b1probe-ref-2026-12-16-140a.tsv` (`d4a690f47914466414df25538bcc20b401e69045b836a85abad5c78bf76e9a28`) holds 105a's rows but that one, split into
`ff2-arrow-destructured 1 3d reference` and `ff2-arrow-destructured 3e * manifest`. Config is not edited (ruling
(lxxxiv)'s session decision): `lib-v13.sh` holds the list's path and pin (`B1REF_EXT_LIST`, `B1REF_EXT_SHA256`) and
`B1REF_EXT_FROM=3e`; a commit's step d from 3e on (and the development checks, through `lib-v13.sh b1ref-list-for`)
reads the new list in place of config's; before 3e config's list governs, as before. The 'written before commit 1' proof
becomes a proof per list: config's list keeps 105a's (in a recorded cont list by the first launch of any commit), and
the new list must be at its pin, at HASHCHECK OK, of 105a's form and in a recorded cont list by the first launch of a
commit after commit 3d (`B1REF_EXT_BASE`, o3d 34e40da4, on which 3e sits): written before commit 3e. With the new list
the probe at 3e is read against its manifest; at 3e's step d its move from the reference and 3d is an INFO line.

## 5. The development expected file and the allow file

- D1: `b1/c3e/expected-snippets-3e-dev.tsv` (`d35b286c5da5d79cc30f389c135b2b2faf41bc8a50255e447902b86937142a99`), a new path; `b1/c3b/expected-snippets-3b-dev.tsv` (43e835d5) is not edited. Four
  EXPECT rows change, each to node's answer: 3a-38 `number` (140a), 3a-10 `function|undefined`, 3a-21 `param|undefined`,
  3a-41 `object|function` (141a), replacing the values 121a and 122a recorded (and 3a-41's).
- Allow file (98a), against 3d: `v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` (`269123623f8d2e62440f31ff2f97a60913c8f98fbdf8133efd26ae96bccb8f62`), 7 rows (the six keys above and 3b-17),
  checked by `check-step-v13.py allow-check` and the (xlv) key-form check; it is filed by byte copy as
  `b1/c3e-g/allow-prev.txt` and listed in the cont list before 3e's first gated launch into `b1/c3e-g` (run-step's
  `A3_ALLOW` proof). Development, compile and diag launches do not count.

## 6. Scope, and what this text does not do

- Scope: commit 3e and every later commit. Nothing is re-read for 1 to 3d (made, not retaken).
- No other answer is admitted. Any other move at any step of 3e stops (131a; Q-155-7's pattern), and so does one of
  these keys at another answer, at the reference or against 3d.
- Not changed: config-v13.sh (b80deee2), check-step-v13.py's comparisons, 105a's dated text and list, the B-1 probe
  manifest, the reference, `DOCS_HOP_ONE_IDS`, `STEPC_OWNER_IDS`, `B1REF_COMMIT_ORDER` (3e is already in it).
- 142a (R-3a-4 (i)/(ii), R-3b-14, CI-14's limit and R-3e-9 to 3g), 143a (the declared architecture test) and 144a (the
  diag runs) are 3e's candidate stage's; this text admits nothing for them.
