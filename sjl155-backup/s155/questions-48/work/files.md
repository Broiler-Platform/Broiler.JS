| File | What changed | Before (sha256) | After (sha256) |
|---|---|---|---|
| `s155/v13/OWNER-QUESTIONS-v13.md` | rewritten as a pointer to this file: per question, the v13 constant, its strict setting, what an answer changes, what it blocks; the conditionals by name; "Considered and not asked" kept | `9cd5b51c...` | `a2ee1fa7...` |
| `s155/v13/spec-v13.md` | numbers in 0.3, 2.1, 2.2, 2.6 (with a sentence on Q-155-52), 4.2, 5.8, section 8 and 10; section 9 replaced by a pointer with the number map; a revision note at the head | `3113ed6a...` | `93681836...` |
| `s155/v13/scripts/config-v13.sh` | comments only (lines 55-56, 65, 104-105, 107, 133); `bash -n` passes; with comments stripped the file equals its pre-edit copy | `1299cf35...` | `4c8d9505...` |
| `s155/v13/scripts/README.md` | the spec's new sum; numbers in "Before RB-3" item 4, the 2.1 row, R-18 and R-19 | `472c2e52...` | `def03b3b...` |
| `s155/v13/MANIFEST.sha256` | regenerated over the same 40 files (everything but `work/`); `sha256sum -c` OK | `1e4d0b97...` | `2ec92347...` |
| `s155/rb2a/SESSION-RESPONSE-rb2a-draft.md` | decisions 2, 4, 9(e), 11, 17; package table; "How the answers combine"; owner-questions section now a pointer; "Not done here"; mapping notes above the findings tables; a closing section "Renumbering by the questions writer" | `c47c0592...` | `f63e5c77...` |
| `s155/rb2a/design-1-1c.md` | sections 0, 2, 3.1a (the offer is now Q-155-53), 3.4, 3.7, 6.1 and 9 | `25603ad0...` | `4b573fbd...` |
| `s155/rb2a/design-2.md` | sections 0, 3.0 (also two stale v13 references: the reviewed config's `WORK_BASE`, now `WORK_BASE_RULE`; the withdrawn merge conditional, now NEXT_Q (main moved)), 4 and 6 | `4fde99e4...` | `81345598...` |
| `s155/rb2a/MANIFEST.sha256` | regenerated over the same six files; `sha256sum -c` OK | `042c694c...` | `ddc407d8...` |

Not changed: `rb2a/facts-1-2.md` and `rb2a/code-map-1-2.md` (dated readings; their old numbers are mapped in section 2
and in the session response), `rb2a/dated-2026-12-11-window1-lost.md` (it cites only Q-155-44 to Q-155-47 and
Q-155-7), and every v13 script other than `config-v13.sh`'s comments. RB-2a's verifier's quote checker
(`rb2a/verify/vq.py`, run with `python3 -I`) gives the same result before and after: 142 quotes byte-equal, and the two
CRLF quotes of `facts-1-2.md` that their tags declare. The v13 fixer's confined harness pass (309/0) was taken on the
earlier bytes of `config-v13.sh` and `README.md`; their code is unchanged, and RB-3 takes the self-test on the final
list in any case.

The edit scripts (exact replacements, each asserted to occur once) and the generator of this file are in
`s155/questions-48/work/` (`edit_v13.py`, `edit_spec.py`, `edit_rb2a_designs.py`, `edit_rb2a_response.py`,
`qdata.py`, `build.py`, `template.md`, `files.md`).
