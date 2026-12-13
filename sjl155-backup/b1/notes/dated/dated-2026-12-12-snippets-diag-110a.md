# Bundle SJL-15-001's B-1 development checks (Broiler.JS), dated 2026-12-12, written after SJL-15.5's RB-5a commit 1 stop was seen and before the next development check: four snippet rows of commits 1 and 2 recorded as DIAG (reference answers), as the owner's answer 110a names, and nothing wider

**Written:** 2026-12-12 (machine clock about 18:56Z), at milestone SJL-15 (work package SJL-15.5, the B-1 redo), stage
RB-5a commit 1 resumed. It is written **after RB-5a commit 1's stop was seen**: three development checks
`c1-dev1` to `c1-dev3` of the candidate o1 `b5e6096cef83e0429d0048ac8281abc8a9d6b62d`, each NOT CLEAN on the same four
rows of `s155/b1probes/snippets-1-2/expected.tsv` (`b1/dev/c1-dev1-devcheck.txt` `5d5f998f`,
`c1-dev2-devcheck.txt` `b8c6ff50`, `c1-dev3-devcheck.txt` `28ef21b0`), with every one of the 82 snippet outputs
byte-equal to the reference's `$REF/d/snippets` (`b1/notes/RB-5a-1-fix/snippets-vs-ref-d.tsv` `a90066c3`). It is
written **before the next development check** (`c1-dev4`) and before any gated step of commit 1. **Seen before
writing:** the stage report `b1/notes/RB-5a-1-report.md` (section 6, Q-155-66 as drafted), `rb2a/design-1-1c.md` 8.1 d,
the records file's answers 108a to 110a and rulings (xxix) to (xxxiv).

**Whose decision.** The owner's answer 110a to Q-155-66, quoted whole from the records file
(`sjl-rest2/common-rules-1118-reconstructed.md`, line 997, byte-exact):

~~~~~text
110a (Q-155-66). "Record as reference answers (Recommended)": a dated text and a corrected expected file at a new path mark the four rows DIAG (recorded only): ba-arrow-non-simple-after for commits 1 to 2 (expected again from 3a), fk-arrow-simple, fk-arrow-non-simple (no longer a decisive control) and es-parameter-against-var until a later dated text names their move (base-engine residuals, failed design predictions); checks c1-dev4 to c1-dev6 allowed; step d still stops on any move of these rows. Not taken: "Read them against the reference"; "Hold commit 1".
~~~~~

## 1. The four rows

| Row | Kind before | Kind now | Range | Answer at the reference and at o1 | Expected value kept (node 22) | Basis |
|---|---|---|---|---|---|---|
| `ba-arrow-non-simple-after` (`s12-blockargs`) | EXPECT | **DIAG** | commits 1 to 2; read as EXPECT again from 3a | `THROWS TypeError` | `function\|fn` | moved at 3a (design-3a 7.4; RB-2b F-2); the snippet twin of 105a's `blockargs-arrow-non-simple-after` |
| `fk-arrow-simple` (`s12-function-kinds`) | EXPECT | **DIAG** | until a later dated text names its move | `undefined,undefined` | `1,number` | base-engine residual; a failed design prediction of RB-1b's snippet set; no move known (design-3a 7.4, design-3b 7.3) |
| `fk-arrow-non-simple` (`s12-function-kinds`) | DECISIVE | **DIAG** | until a later dated text names its move; **no longer a decisive control** | `undefined,undefined` | `1,number` | as above |
| `es-parameter-against-var` (`s12-eval-scopes`) | EXPECT | **DIAG** | until a later dated text names its move | `1` | `4` | as above (an eval `var` over a simple parameter: a run-time binding answer) |

A DIAG row is recorded by `devcheck-v13.py` ("DIAG <id> read <answer> (design's reading <value>; recorded, not
deciding)") and never decides a development check. A row returns to EXPECT or DECISIVE only by a later dated text that
names the commit moving it; `ba-arrow-non-simple-after` returns to EXPECT from commit 3a by this text.

## 2. The corrected expected file

`b1/notes/dated/expected-snippets-1-2-110a-2026-12-12.tsv`: a copy of `b1probes/snippets-1-2/expected.tsv` (RB-1b,
SHA-256 `24a74b51a49ca30a75f13480de2a600445602d845334466e51dbbd609a463c46`, **not edited**) with a ten-line comment
header and exactly the four rows' second column changed to `DIAG`; 71 rows (13 DECISIVE, 47 EXPECT, 11 DIAG; before:
14, 49, 7). Its form is checked with `devcheck-v13.py`'s own reader before it is listed. The development checks of
commits 1 and 2 read it from `c1-dev4` on (`--expected`).

## 3. The development checks (110a: "checks c1-dev4 to c1-dev6 allowed")

Commit 1's development checks continue on o1 (answer 109a: "the candidate stays") as `c1-dev4`, `c1-dev5` and
`c1-dev6`, into `b1/dev/c1-dev<k>`, counted again from this corrected file (spec-v13 5.1's three checks); devcmp reads
`c1-dev4` against `c1-dev3` (the same object). Not clean after `c1-dev6` is Q-155-39 again; and by the session's ruling
(xxxii) the stage stops at the first check whose cause lies outside the declared paths. If clean, RB-5a takes commit 1's
seven gated steps.

## 4. What this text does not do

- **Step d is unchanged** (94a; 110a: "step d still stops on any move of these rows"): every snippet output is compared
  byte for byte with `$REF/d`'s at each step d, so a move of any of these four rows at commit 1 or 2 stops that step
  (Q-155-7).
- It changes no B-1 probe reading (99a, 105a), no admission, no allow file, no v13 script or list, and not the original
  `expected.tsv`.
- It decides nothing for commits after 2 beyond the ranges in section 1.
