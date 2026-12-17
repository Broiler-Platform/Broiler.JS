# Key-form note for commit 3f's allow file (stage RB-25, the source writer; ruling (xlv); answer 98a)

Written 2026-12-17 at RB-25, before mk-tree. Nothing is filed here: the allow file is filed at part B of this stage,
before c3f-a, by fix 12's route (design-3f section 10; SESSION-RESPONSE-rb24 decision 10; ruling (xci) part B).

## 1. The draft, checked (keyform-o3f.txt)

`keyform-o3f.txt` (`c4611a44`; one inline `python3 -I -B` run at 2026-12-17T06:02:35Z, cwd `b1/c3f/work`, read only,
output by tee) read `rb24/allow-prev-3f.draft.tsv` (`f728a177`; its three data rows `d32ceeb7`, as the brief states),
`b1/c3e-g/d/rows.tsv` (`820d8011`, 3e's step-d population) and `v13/scripts/admit-v13.tsv` (`57368f73`), and checked each
data row against `load_allow`'s form (check-step-v13.py L574-L602, read as text: 5 fields, a step label, a key of that
step's kind, previous and new answers different, a design reference, each (step, key, previous answer) once):

| Row | Form | Previous answer = 3e's rows.tsv | New answer = admit's exact answer | Result |
|---|---|---|---|---|
| `d` `d|probe|V039-NE1` | 5 fields, step d, a `d|` key | `""` = L242 | `"f"` = L2260 `exact:"f"` | OK |
| `d` `d|probe|V041-NE1` | the same | `""` = L244 | `"a"` = L2261 `exact:"a"` | OK |
| `d` `d|probe|V042-NE1` | the same | `""` = L245 | `"x"` = L2262 `exact:"x"` | OK |

RESULT OK. Fields 1-4 of the three data rows (`cut -f1-4`, comment lines dropped) hash to `68613363`.

## 2. The filing at part B (not done here)

- Write `b1/c3f-g/allow-prev.txt` from the draft: fields 1-4 of each data row byte-equal to the draft's (checked field
  by field, `cut -f1-4` of both compared by `cmp`); the header and field 5 may name the reviewed design (`f05dd7a5`),
  A3_PREV and the owner's Q-155-116 answer 148a ("List all (Recommended)"), as 3e's filing did (design 10).
- List the copy in the cont list with its HASHCHECK pairs before c3f-a; `A3_ALLOW` names that copy (an absolute path,
  run-step-v13.sh L62). run-step hashes it before the commit's first gated step and proves its listing from
  `cont-recorded.txt` (run-step-v13.sh L177-L184, read as text; design 10 cites L165-L172, a line drift).
- `A3_PREV` = `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/c3e-g` exactly (no trailing slash; label map
  `c9f5ff20`, `c -> c-35c`); PREV_RULE admitted-and-predicted; `prev_judge` (check-step-v13.py L1000-L1018, read as
  text) matches an allow row on (step, key, previous, new) only, so field 5 is free text.
- A filing in the cont list, not a v13 list change (design 10: "v13 changes 3f needs: none").

## 3. What the rows allow

Exactly the three step-d moves of design 9 against 3e (V039 `""` -> `"f"`, V041 `""` -> `"a"`, V042 `""` -> `"x"`), each
admitted against `$REF` by its `exact:` row. Any other move at any step stops (131a, K7, 98a).
