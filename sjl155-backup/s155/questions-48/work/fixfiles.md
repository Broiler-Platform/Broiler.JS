**Findings and outcomes.** Lens "v13 fixes" (V1-V9) and lens "questions" (Q1-Q13), in the reviews' order.

| # | Finding (short) | Outcome |
|---|---|---|
| V1 | `MODEL_RE` lost the space-separated and multi-part version forms | **fixed**: the vendor word with a version (space, hyphen or nothing; parts `.<n>`/`-<n>`), and a family word right after the vendor word, restored; `/tmp/<vendor>-0/` and `-1/` paths and the session trailer's key word still never match; the three records have 0 hits; self-test 12d3 (five forms, one path) and 14h2/14h3 added; spec 5.5, README R-16 |
| V2 | no self-test case for step d's snippet rows | **fixed**: section 6 cases `6s` (equal, changed under `dev-and-d` and `dev-only`, a snippet the reference lacks, an unknown rule, `--norm`); spec 7 item 6 |
| V3 | `--pa-blob` honoured in a real run | **fixed**: refused (`PA-BLOB-REFUSED`, rc 2, nothing written) unless `--ref` and `--out` both resolve under `$V13/selftest`; self-test 18m; spec 7 item 18, README R-22 |
| V4 | the smoke's environment leaves out `TMPDIR` | **fixed**: spec 7.1 adds `TMPDIR=$BUILD/smoke-1/.tmp` (made inside the command) and records it in the cont-listed command line |
| V5 | the watchdog reuses an old listing | **fixed**: each listed pid carries its start time; a pid or group is waited on or signalled only while it matches (a group: its leader's, or the leader gone). The confined run then showed a race the old code hid: wrap stopped the watchdog as soon as the root died, leaving the `timeout` grandchild (5f); the root's group is now signalled last and wrap lets a fire finish. Spec 4.5 item 3, README R-20 |
| V6 | interrupted self-test leaves trailer copies and the probe | **fixed**: an EXIT/INT/TERM trap (tested once by a TERM during 14e: every copy removed, placeholders restored); the probe path is now `$V13/selftest-confine-probe-<pid>`, and spec 7 states the one exception |
| V7 | two statements on the confinement roots | **fixed** (wording): `config-v13.sh` comment and spec 1.2 item 10; the optional code change (Python reading `V13_SELFTEST_ROOT`) not made |
| V8 | greps gives model hits by position in the added text | **fixed**: each added-line hit is `<path>:<new line number>` from the diff's headers, a model hit by location only; self-test 10g, 10g2; spec 5.6, README R-21 |
| V9 | trailer lines in `rb2a/work/` | **checked, partly holds**: no exact first trailer line (the one with the model identifier and the address) is in any `rb2a/work/` file (the RB-2a fixer replaced each by a marker, `rb2a/work/pre-fix/SUMS-before-redaction.txt`); six work files keep only the session-link line, which holds neither. `s155/rb2a-report.md` line 6 quotes a model identifier and an address: outside the folders this fixer may write, so it is the session's to redact. None of these is under `$BACKUP_SRC` |
| Q1 | Q-155-54 leans on an unchecked docs-read risk | **fixed**: checked by read-only git (258 paths, all under `docs/`; none read from a candidate's tree; part-C tools and records from `PARTC_COMMIT`); option 2, the note and `design-2.md` route (B) say so, and the recommendation rests on its other grounds |
| Q2 | spec 5.8 "gating" against "no gated step" | **fixed**: spec 5.8 says a docs-only merge takes no gated step (a reviewed procedure: script, docs-only tree check, path guard, message check, backup); a moved main outside `docs/` is the conditional |
| Q3 | Q-155-49 and Q-155-53 can contradict | **fixed**: Q-155-53's question states both combinations; Q-155-49's second option names `JSContext.cs`; section 5 adds the first × third case |
| Q4 | Q-155-53's options leave out two costs | **fixed**: the bridge's copy against PR-155-5's "out of Bridge/" (option 2, so 3), and the empty list reaching compiles eval code starts (option 3, not traced) |
| Q5 | Q-155-51's first option hides its cost | **fixed**: a designed snippet move stops and comes as Q-155-7 |
| Q6 | spec 2.6 item 4 cites k04's items | **fixed**: the `dynfn-` probes are written from 12-04b item 4 alone, never from window 1's items; Q-155-52's note updated |
| Q7 | labels over the 1-5 word guidance | **fixed** where only this set and `rb2a` quote them: Q-155-48 (two), Q-155-50's first, Q-155-52 (two), Q-155-54's first, Q-155-56's first; `design-1-1c.md` sections 2, 7, 9 and the session response follow; `facts-1-2.md` and the verifiers' files keep the old wording as dated texts |
| Q8 | "text unchanged" notes inexact; 87a overstated | **fixed**: Q-155-55's first option "87a requires the predictions, and this option files them as allow rows"; the Q-155-48 and Q-155-55 notes say what changed |
| Q9 | Q-155-49 states an inference as fact | **fixed** with Q3: "(as the four crefs suggest)" |
| Q10 | rb2a labels read as decided | **fixed**: `design-1-1c.md`'s path table ("the home as drafted ... Q-155-53"), decision 4 ("As drafted (not chosen: Q-155-53)"), decision 13 (`message-merge.txt` under Q-155-54's first option only) |
| Q11 | spec's stale descriptions of `design-2.md` | **fixed**: the 0.3 row and 5.8 ("first draft ... 3.0 now chooses neither") |
| Q12 | `facts-1-2.md` section 13's old numbers | **not changed**: RB-2a's verifier recorded the file's sum (`c24cc5fc...`) and line citations into it; the numbers are mapped in section 2 above and in the session response |
| Q13 | "running-stages"; section 1's Q-155-52 hold | **fixed**: "a stage file lists every gated stage"; the row now reads as the session's hold with v13's requirement standing |

**Files changed** (sums: first 8 hex of SHA-256; full sums in each folder's `MANIFEST.sha256`):

| File | Before | After |
|---|---|---|
| `s155/v13/spec-v13.md` | `93681836` | `2a4026a1` |
| `s155/v13/scripts/config-v13.sh` | `4c8d9505` | `31447914` |
| `s155/v13/scripts/check-ref-v13.py` | `dd7e3c27` | `54e08aeb` |
| `s155/v13/scripts/selftest-v13.sh` | `532ea39c` | `0ac48024` |
| `s155/v13/scripts/wrap-v13.sh` | `8042eb65` | `981f3f44` |
| `s155/v13/scripts/greps-v13.sh` | `6c0f14e4` | `b58c3817` |
| `s155/v13/scripts/README.md` | `def03b3b` | `8a62fdf8` |
| `s155/v13/MANIFEST.sha256` (same 40 files; `sha256sum -c` OK) | `2ec92347` | `2303d18b` |
| `s155/rb2a/SESSION-RESPONSE-rb2a-draft.md` | `f63e5c77` | `1d34d722` |
| `s155/rb2a/design-1-1c.md` | `4b573fbd` | `7817f294` |
| `s155/rb2a/design-2.md` | `81345598` | `31bb930d` |
| `s155/rb2a/MANIFEST.sha256` (same six files; `sha256sum -c` OK) | `ddc407d8` | `129177b6` |
| `s155/questions-48/work/qdata.py` | `20847998` | `845a9776` |
| `s155/questions-48/work/template.md` | `c6671dbb` | `80cb8dfa` |
| `s155/questions-48/work/build.py` | `b8e78707` | `c29375ba` |
| `s155/questions-48/QUESTIONS.md` (this file, regenerated) | `26527714` | - |
| `s155/questions-48/MANIFEST.sha256` (regenerated last, over every file of the folder) | `bd10ba86` | - |

Not changed: `OWNER-QUESTIONS-v13.md` and every other v13 script (`bash -n` passes on all 15 `.sh` files and
`py_compile` on copies of the 7 `.py` files under `s155/v13/work/pyc-recon/`), `facts-1-2.md`, `code-map-1-2.md` and the
dated text. RB-2a's quote checker (`rb2a/verify/vq.py`, `python3 -I`) gives the same result as before
(`work/vq-recon.json` equals `work/vq-after.json`). The harness run kept in `s155/v13/work/recon-harness/` was taken on
the final scripts (its `list.txt` names these sums; the copy differs from `selftest-v13.sh` only in the five lines that
point it at the harness folder); RB-3 takes the self-test proper on the final list in any case. A placeholder form
(`<vendor>` followed by a family word) in two of this fixer's own texts first tripped the restored pattern and was
reworded; the pattern now has no hit in any file of `v13/scripts`, the v13 texts, `rb2a` or this folder. The review folders `review-questions/` and `review-v13-fixes/` are removed.
