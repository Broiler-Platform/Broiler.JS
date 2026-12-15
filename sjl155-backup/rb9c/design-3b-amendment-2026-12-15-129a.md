# Dated text under answer 129a: commit 3b's 4 step-d snippet moves admitted against the reference (design-3b 7.3; 126a; 129a)

Written 2026-12-15T09:25:06Z by the v13 fix 9 fixer (SJL-15.5 B-1 redo, B1_STAGE=RB-11), between runs (gated.txt "none 2026-12-15T08:41:58Z"), before any
retake of commit 3b's steps. A new file; it is not edited after its listing (a correction is a new file at a new path). Paths are
relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute. Its form follows the 125a text (rb6a/design-3a-amendment-2026-12-14-125a.md 1b5d3f24).

**Whose decision.** The owner's answer 129a to Q-155-86 (asked at 3b's step-d stop, RB-10, c3b-d stop=8), quoted byte for
byte from the records file (`common-rules-1118-reconstructed.md` dff0badb, line 1106):

> - Owner answer 129a (2026-12-15T09:16:33Z), to Q-155-86 (how commit 3b's four step-d moves are admitted: 3b-02 true:fn afa2b6db, 3b-08 number 01e90b26, 3b-14 number 0d996fd7 toward the edition; 3b-17 TypeError exit 1 normalised a7787e43 under 126a), VERBATIM: "Admit four, retake (Recommended)" - Write a dated admission text and add all four rows to the admit list (new list hash, reviewed self-test). Then retake all seven steps in a new commit folder (~2.9 h); the e steps are seen for the first time there. 3b-17 becomes the second admitted known wrong answer.

For 3b-17, the owner's answer 126a to Q-155-87, quoted byte for byte from the same file, line 1094:

> - Owner answer 126a (2026-12-15T06:01:53Z), to Q-155-87 (3b-17: bridge-admitted, model-refused Annex B alias then a global-level direct eval; reference/3a/edition function:2, 3b TypeError; paper check: 3b follows its design), VERBATIM: "Model only, admit (Recommended)" - Keep the design. Step d then stops on 8 lines (3b-02, 3b-08, 3b-14, 3b-17), and 3b-17's TypeError is admitted as a second known wrong answer (an exception exit). No gated test reaches the shape.

**What this text does.** It names the 4 `d|snippet` rows 129a admits, each at its observed output at commit 3b (o3b-r2
541ebb42, first taking `b1/c3b-g/d`, c3b-d stop=8, each output equal to c3b-dev2's) in the sha256 form check-step-v13.py writes
(`sha256:` and the SHA-256 of the normalised `snippets/<name>.out.txt`; check-step-v13.py L392-394, with run-step-v13.sh L497's
`--norm` pairs), against the reference's answer, which for each of the 4 equals commit 3a's (b1/c3a-r/d). Section 2 is the
block `mk-admit-v13.py` reads (v13 fix 9): each row becomes one `admit-v13.tsv` row
`d TAB <key> TAB exact:<reference answer> TAB exact:<answer at 3b> TAB design-3b-amendment-2026-12-15-129a.md:<line> (129a; <direction>)`.
Nothing else is admitted.

## 1. The 4 keys (3 toward, 1 away)

Readable answers are the snippet outputs' first line after `=> ` (3b-17 at 3b: its first line). Every 3a output ends
`# exit=0`; at 3b, 3b-02, -08 and -14 end `# exit=0` and 3b-17 ends `# exit=1`. "Direction" is against commit 3a (= the reference
for these 4), per design-3b (rb2c/design-3b.md b78c9cae) and its amendments. The sha256 columns name the row's line in that
rows.tsv; each 3a answer equals `$REF/d/rows.tsv`'s same line, and the 8 lines of b1/c3b-g/d/check-stops.tsv are exactly these
4 keys against the reference and against commit 3a at these answers.

| # | key | 3a (= reference) | 3b | sha256 at 3a (b1/c3a-r/d/rows.tsv) | sha256 at 3b (b1/c3b-g/d/rows.tsv) | direction; source |
|---|---|---|---|---|---|---|
| 1 | `d\|snippet\|3b-02-eval-call-under-with-this` | `false:undefined` | `true:fn` | `sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986` (L310) | `sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7` (L310) | toward; design-3b.md 7.3 L539 (`false:undefined` -> `true:fn`; RS2 With: the eval callee with a With entry binds the with object as `this`; edition and node `true:fn`) |
| 2 | `d\|snippet\|3b-08-eval-declares-undefined` | `undefined` | `number` | `sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100` (L316) | `sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da` (L316) | toward; design-3b.md 7.3 L545 (`undefined` -> `number`; the `undefined` fold read from the model, M5 restored, M6 revised; edition and node `number`) |
| 3 | `d\|snippet\|3b-14-arrow-eval-arguments-captured-with` | `object` | `number` | `sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976` (L322) | `sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0` (L322) | toward; design-3b.md 7.3 L551 (`object` -> `number`; eval code's Inherited arguments, M3/M7, gate restated on offsets: rb8/design-to-code.md D-18, rb8/predictions-vs-commit3a.md L50; edition and node `number`) |
| 4 | `d\|snippet\|3b-17-bridge-only-alias-global-eval` | `function:2` | `Uncaught TypeError: undefined is not a function` (exit 1; a stack text follows, section 3) | `sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f` (L325) | `sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b` (L325) | away; design-3b.md 7.3 L554 (DIAG, unpredicted at 3b) and 3.5's R-3b-13 (L450); rb9b/diagnosis-3b17-2026-12-15.md: the designed route's outcome; 126a: admitted as the second known wrong answer; reference, 3a and edition `function:2` |

Toward (3): 3b-02, 3b-08 and 3b-14, design-3b's three designed moves against 3a (rb8/allow-prev-3b.tsv drafted them as
CONDITIONAL rows at these sums). Away (1): 3b-17, R-3b-13's outcome (a Script block function the bridge gives an Annex B alias
and the model does not, then a global-level direct eval): the reference, 3a and the edition print `function:2`; 129a calls its
admission "the second admitted known wrong answer" (after 125a's six: 3a-15, -18, -24, -25, -27, -37).

## 2. The rows mk-admit-v13.py reads

One row per key: key, reference answer (= commit 3a's), answer at 3b, direction; TAB-separated; nothing else in the block.

```admit-129a
d|snippet|3b-02-eval-call-under-with-this	sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986	sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7	toward
d|snippet|3b-08-eval-declares-undefined	sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100	sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da	toward
d|snippet|3b-14-arrow-eval-arguments-captured-with	sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976	sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0	toward
d|snippet|3b-17-bridge-only-alias-global-eval	sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f	sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b	away
```

## 3. 3b-17: an answer that carries a stack text and line numbers

3b-17's output at 3b (`b1/c3b-g/d/snippets/3b-17-bridge-only-alias-global-eval.out.txt`, raw sha256 a6b4fcd7) is the message
`Uncaught TypeError: undefined is not a function`, two `at <frame> in <path>:line <n>` lines, a blank line, two
`    at <frame>:<path>:<n>,1` lines, two blank lines and `# exit=1`. The frames are `InvokeFunction` in
`<TREE>/Broiler.JS/Broiler.JavaScript.Runtime/JSUndefined.cs` (line 74, `:74,1`) and `native` in the snippet file
`<TREE>/.snip-3b-17-bridge-only-alias-global-eval.js` (line 7, `:7,1`). check-step replaces only the build paths by their
tokens (`<TREE>` here); the line and column numbers, frame names, message and exit stay in the hashed text. So the normalised sum
a7787e43 **does depend on** JSUndefined.cs's line 74, the snippet's line 7 and the column 1, and **does not depend on** the step
label or build folder (c3b-dev2's raw fb30a647 and c3b-d's raw a6b4fcd7 both normalise to a7787e43, checked when this text was
written).

It is admitted at exactly this output. Any drift of it at a later commit (another line of JSUndefined.cs, a file outside the
compiler folder; another frame, message or stack form; another exit; or any other answer) gives another sum: this text does not
admit it, the step stops on both sides, and it goes to the owner as a new question from Q-155-94 (the records' next new number,
line 1105), as (lv) M-2 read a 3a-24/3a-37 drift after 3a's retake.

## 4. What it does not do

- It admits only these 4 keys, each at exactly the two answers above (`exact:` on both sides, no glob, no other key; a snippet
  key outside the 4 and outside 125a's 29 that moves still stops, as 94a reads; a different output at one of the 4 still stops).
- It changes no reference row: `$REF` (MANIFEST 93158930) and its rows stay as taken; b1/c3b-g and b1/c3a-r are not edited.
- It reads no commit id. A move against the previous commit is allowed only by that commit's allow file (98a): at 3b's retake,
  4 rows (previous = 3a's answer, new = 3b's), of which 3b-02, -08 and -14 are rb8/allow-prev-3b.tsv's CONDITIONAL rows. That
  `admit-v13.tsv` rows are read at every later commit's step d is the mechanism's consequence (as (lv) R-1 ruled for 125a's
  rows), not part of 129a's words.
- It is not an allow file and not a design change: design-3b, its amendment, corrections 1-4, rb9b's diagnosis and rb9c's remake
  text are not edited.

## 5. Sources (sha256 at writing)

- `b1/notes/v13-fix9-records-dff0badb.md` dff0badb591397a7d1f780e0860a4d65b764ddf3ddf7596a343bb032f39b9707
- `b1/c3b-g/d/check-stops.tsv` d06f98860ddafe91ae769275b3935e4420da03a2301f6a35bbf3a3d6c92d4f47
- `b1/c3b-g/d/rows.tsv` a768671a50622ef064c1229ce5635af559435c28529ccb2700906f96b169b4f8
- `b1/c3b-g/d/hashes.txt` 42cb31f257b3faef1442fdfdd9ab173e39aadeefabb9ed2cc6bf292ab5edc368
- `b1/c3a-r/d/rows.tsv` d64562beca2094188b3f80e5e2e16dbff8e2208a28a3bb82388da0699b9c32ad
- `b1/c3a-r/d/hashes.txt` 94864caeb29669c118ab9ebf0795b09221dabfe045ef7fab6efd4c92cfaeeaa9
- `ref/d/rows.tsv` 5f04ee368e9a2caa7ecc7cef8fd6cf4efdfc735687c59c4ea78d509ade58a4bc
- `ref/MANIFEST.sha256` 9315893088c43907d659a70aff5f34f8db1c64279ea1a538ce4c439dd8f523d2
- `b1/c3b-g/d/snippets/3b-17-bridge-only-alias-global-eval.out.txt` a6b4fcd7926339928ddbbacab2e6a45d44da118343676b3566e7532cb710c563
- `b1/dev/c3b-dev2/snippets/3b-17-bridge-only-alias-global-eval.out.txt` fb30a647dab3470e7dc8cb8bd5dad7e15e77176cb36dd2d3d048d63924be2c9d
- `b1/c3b-g/q-155-86-correction-2026-12-15.md` 20891d0a34eb8050496c111deee52110f72e58aaa96c1baf9dfaed2f48c62550
- `b1/notes/RB-10-report.md` 6e29ac21fade4e2974dae88ee193a79cdec1b65bc6a2eb2eccb2c30e36fbc5aa
- `rb2c/design-3b.md` b78c9cae66c95b20aaf242306acf2fb1e99918cf04015fa9f412b9629bbe4528
- `rb8/design-3b-amendment-2026-12-15.md` 65d67383c72a666d643536bd4fc5298c5b7ab28b881ac15c9f97e5701f2604bd
- `rb8/design-3b-amendment-2026-12-15-correction-1.md` 0b6ca328fdb907e401b03b583655ba8a8fc5274314f3da2072d520f19ef03ccc
- `rb8/predictions-vs-commit3a.md` 9d49c788f75e1dd1f3c63334104abda82ce8e207176d673253fb0ea9d50b746c
- `rb8/allow-prev-3b.tsv` bf149aa42dc7932a7b6833443c6f9fb15c307a745515c7e32632a16de67e9802
- `rb9b/diagnosis-3b17-2026-12-15.md` 8a17c8e4bf83ac3e154b0ae94dd5f43edf185b6d4d0006b0fbc7b3edfe5bef8c
- `rb9c/design-3b-remake-r2-2026-12-15.md` 01f9ef092e63c653ce32eb8ceb3c9e3f3998928fc3fb531330e9a749f05fb9eb
- `v13/scripts/check-step-v13.py` 5b17a0b7b089b7e029ef0af8eeb506ed70c49917e8c097aad1e8896d803ae9e8
- `v13/scripts/run-step-v13.sh` 128f03b2a87af1e6372d007c2bbcbb501bd0f93d9357cb333d87597296850070
- `<TREE>` (the 3b-17 build folders normalised: c3b-d and dev-c3b-dev2; from each step's env.txt `tree=` and run-step-v13.sh L59 `TREE=$BUILD/$LABEL`)
