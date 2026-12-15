# SJL-15.5 B-1 redo: v13 fix 9 (answer 129a), fixer's report

Written 2026-12-15 (machine clock 09:22:45Z to about 09:40Z) by the fixer. B1_STAGE=RB-11, sub-stage v13 fix 9. Nothing
gated ran: there was no launch-v13, run-step, wrap, build, dotnet or node, no push and no fetch (ls-remote only). The main
checkout and the worktree were only read (`rev-parse`, `symbolic-ref`, `status`, `cat-file`, `branch --contains`,
`ls-remote`; GIT_OPTIONAL_LOCKS=0). `b1/c3b-g`, `b1/c3a-r`, `b1/c3b` and `$REF` were not written (section 8). The action
log is `b1/notes/v13-fix9-actions.log` (36 lines at this writing); its V13CHECK, HASHCHECK and DEPARTURE lines are in
`b1/notes/actions-v13.log` L8569-L8702.

Paths are relative to `/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/` unless absolute.

## 0. Result

- **New B1_LIST_SHA256 = `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672`** (26 entries, -c 26 OK).
  It replaces 4fc1838b, kept as `v13/work/list-4fc1838b.txt`. New MANIFEST
  `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` (44 paths, -c 44 OK).
- **129a dated text:** `rb9c/design-3b-amendment-2026-12-15-129a.md`, sha256
  `bae9fbbd0b889c9a4f82e96a671f511b14cde4dc200293769d56459cd723ca18`, 107 lines, cont-listed (batch 09:25:25Z) before any
  v13 change. It carries 129a and 126a verbatim, the 4-key table, the `admit-129a` block (L49-L52) and the 3b-17 note.
- **Mechanism (fix 8's form):** `mk-admit-v13.py` gains `DATED_129A` (pinned to bae9fbbd), `DATED_129A_ROWS = 4` and
  `dated_129a()` beside `dated_125a()` (which is unchanged). README step 1's command regenerated `admit-v13.tsv`:
  d38bb7a8 -> `50e926de4e6d793c06313407bb75739cf912f0bb87fede4a2d9a8c4eec6ebb1c`, **exactly 4 added lines** (L2333-L2336),
  0 removed. check-step, run-step, config and launch are untouched. Alternative not taken: the 93a/105a dated-list reader
  (section 2.3).
- **Self-test:** section 27 added (129a's 4 real rows); section 26 adjusted so it reads 125a's rows by source. The two
  sections were run alone in a harness: **64 PASS, 0 FAIL** (26: 32, 27: 32). The full self-test was not run (the Close
  phase runs it).
- **Draft allow file:** `v13/work/fix9-dry/allow-prev-3b-retake-draft.txt`, sha256
  `d9f102e5a981f23a76f82438f037891a940f351c353e9d5eb1ff93298edbfa5f`, 4 rows; `ALLOW OK rows=4`; row check RESULT OK 4 of
  4; 3b-02, 3b-08 and 3b-14 equal rb8/allow-prev-3b.tsv's CONDITIONAL rows in key/prev/new (3 of 3).
- **Dry readings** (check-step's functions; a control reproduces the recorded files): a, b, c unchanged (0/1374, 0/700,
  0/0); **d stop=8 note=183 rc=10 -> stop=0 note=191 rc=0**, the 8 STOPs becoming NOTEs (4 by admit-v13.tsv:2333-2336
  against `$REF`, 4 by the draft's :1-:4 against b1/c3a-r), nothing else changed. As predicted.
- **Owner questions:** none drafted. Nothing needed a change outside v13 and no reference row changed. New questions still
  start at Q-155-94; Q-155-78, -81 and -84 remain drafted and unasked.

## 1. Re-entry and the first cont batch (log lines 1-6)

- **Re-entry, read 09:22:58Z-09:23:01Z** (log line 2): broiler.js at 18345e2b on main, porcelain 0; the worktree on
  [sjl-15-5] at R2 524251153003ded79b3bb84b2d83f20ff719e410, `status --porcelain --ignored` 0 lines; o3b-r2 541ebb42 a commit,
  dangling (`branch -a --contains` 0); ls-remote: backup branch 8662eaab73378f83cf9ad186d55cec78e5eb9020 (= the brief),
  main 18345e2b; gated.txt `none 2026-12-15T08:41:58Z`; list 4fc1838b -c 26 OK, MANIFEST 193e2cba -c 44 OK; cont-check
  OK 6d7cdc72 (1040); lib, procs-v13.py, lib then live empty (actions-v13.log L8569-L8573); the build tree and suite
  folder absent; no dotnet or node process.
- **(lxvii):** the sjl-rest2 directory mtime reads 2026-12-15T08:50:05Z; recorded unattributed (log line 3).
- **S-7 and dated copies** (09:23:21Z, cp -p then 0444, each cmp-equal, log line 4): running-stages.txt as found
  (`none 2026-12-15T08:59:35Z`, 718d80e5) -> `b1/notes/v13-fix9-running-stages-718d80e5.txt`; plan.md (1bce70b8) ->
  `b1/notes/v13-fix9-plan-1bce70b8.md`; the records file (dff0badb) -> `b1/notes/v13-fix9-records-dff0badb.md`;
  b1/notes/plan.md (429d8a41, appended to by v13 scripts; (lvi) SI-4) -> `b1/notes/v13-fix9-notes-plan-429d8a41.md`.
- **running-stages.txt** rewritten at 09:23:27Z in the table row form, first column `RB-11`, text "v13 fix 9" (3584df31,
  log line 5). It is left in this in-stage state for the review and Close phases.
- **First cont batch, 09:23:45Z** (log line 6): RB-10-actions.log fe129649 and RB-10-report.md 6e29ac21 as they stand
  ((lxvii) SI-4), rb10-wf-output.md aeace04b and rb10-wf-output-2.md 12c72981 (out of backups), and the four copies above;
  none listed before; after it cont-check OK e2c31a63 (1048), HASHCHECK OK 8 of 8 (L8576-L8601).

## 2. The 129a dated text and the admission (items 1 and 2)

### 2.1 The dated text (log lines 7-9)

`rb9c/design-3b-amendment-2026-12-15-129a.md` (bae9fbbd) was written by inline `python3 -I -B` in x mode at 09:25:06Z,
after the reading line of 09:24:07Z. The builder asserted every figure it wrote:

- 129a quoted byte for byte from the records copy dff0badb L1106, and 126a from L1094 (for 3b-17).
- The 4 keys are exactly the 4 distinct keys of b1/c3b-g/d/check-stops.tsv (8 lines, ref and prev), and each 3a answer
  equals `$REF/d/rows.tsv`'s same line.

| key | 3a (= reference) | 3b | sha256 at 3a (b1/c3a-r/d/rows.tsv) | sha256 at 3b (b1/c3b-g/d/rows.tsv) | direction |
|---|---|---|---|---|---|
| 3b-02-eval-call-under-with-this | `false:undefined` | `true:fn` | 10d7ff0d (L310) | afa2b6db (L310) | toward (design-3b 7.3 L539) |
| 3b-08-eval-declares-undefined | `undefined` | `number` | 26bc4aa6 (L316) | 01e90b26 (L316) | toward (L545) |
| 3b-14-arrow-eval-arguments-captured-with | `object` | `number` | 80ab6190 (L322) | 0d996fd7 (L322) | toward (L551; rb8 D-18) |
| 3b-17-bridge-only-alias-global-eval | `function:2` | `Uncaught TypeError: undefined is not a function`, exit 1 | f976bca2 (L325) | a7787e43, normalised (L325) | away (L554 unpredicted; R-3b-13 L450; 126a) |

(The text holds the full 64-hex sums.)

**3b-17's stack text (section 3 of the text).** The out file holds the message, two `at <frame> in <path>:line <n>` lines,
two `    at <frame>:<path>:<n>,1` lines and `# exit=1`; the frames are `InvokeFunction` in
`Broiler.JavaScript.Runtime/JSUndefined.cs` line 74 and `native` in the snippet file, line 7. check-step replaces only the
build paths (`<TREE>`). So the normalised sum a7787e43 **depends on** JSUndefined.cs's line 74, the snippet's line 7 and
column 1, frame names, message and exit, and **does not depend on** the step label: c3b-d's raw a6b4fcd7 and c3b-dev2's raw
fb30a647 both normalise to a7787e43 (asserted). Any drift at a later commit is a STOP that goes to the owner as a new
question from Q-155-94. Nothing else is admitted.

The text was listed in the second batch (09:25:25Z; cont list e0a44c38, 1049; HASHCHECK OK, L8602-L8608) before
mk-admit was changed.

### 2.2 The change to mk-admit-v13.py (b4d73bfd -> e73f7447; diff `v13/work/fix9-edit/mk-admit.diff` cf571882)

- Docstring: a "129a's dated text" entry (3 lines) in "What is translated", and "no snippet but 125a's 29 and 129a's 4
  (94a)" (the one changed line).
- Constants: `DATED_129A = ("rb9c/design-3b-amendment-2026-12-15-129a.md", "bae9fbbd...")` and `DATED_129A_ROWS = 4`, with
  a 4-line comment.
- `dated_129a()` after `dated_125a()`: the same checks (pinned sum; block ` ```admit-129a `; 4 fields; key form with no
  glob character; both answers `sha256:` and different; `toward|away`; each key once; exactly 4 rows). Every refusal is
  `sys.exit` with the reason, rc 1, before anything is written.
- `main()`: `d129a = dated_129a()` after `d125a`; a key in both texts is refused; the 4 rows are appended after 125a's
  loop, source `design-3b-amendment-2026-12-15-129a.md:<line> (129a; <direction>)`. No earlier line moves.
- 45 lines added, 1 removed (the docstring line). `dated_125a()` and its messages are byte-identical, so 26h's refusal
  check still holds.

### 2.3 Why this form, and the alternative not taken

This is fix 8's mechanism, extended the smallest way (log line 12). An `admit-v13.tsv` row is the only thing check-step
reads to admit a move against `$REF`; against the previous commit the allow file is still needed (98a; `prev_judge`). Only
two listed files change in effect (mk-admit and the regenerated list), plus the self-test and dated notes.

- **Not taken (a): the 93a/105a dated-list reader.** It needs a check-step option and reader, run-step passing it from
  config-v13.sh, prestart and launch checks, and self-test cases: it touches check-step, run-step and config.
- **Not taken (b): one shared reader replacing `dated_125a()`'s body.** It is fewer lines, but it rewrites fix 8's reviewed
  function. The copy keeps 125a's path byte-identical.

### 2.4 Regeneration and the diff to d38bb7a8 (log lines 15-18)

- Intermediate list `c050c1e936ccb6487744cbbb3f51cb758a42a0e5448cb57a0dad13147e3adaf9` (only mk-admit changed; kept as
  `v13/work/list-c050c1e9.txt`). Control: the built list with mk-admit's old sum restored hashes to 4fc1838b.
- Run at 09:27:23Z after pair lib, lib, mk-admit-v13.py (L8609-L8611), inside `bash lib-v13.sh clean-env -`:
  `python3 -I -B mk-admit-v13.py --repo /home/user/broiler.js --commit 18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d --out <v13>/scripts/admit-v13.tsv`
  (README step 1's command with `-B` added by the hard rule). rc 0, "2325 admissions" (2321 + 4); console
  `v13/work/fix9-edit/regen.out` ba5903f8.
- `head -2332` of the new file hashes to d38bb7a8. The diff (`v13/work/fix9-edit/admit-diff.txt` 4c5ccf39) is:

```
2332a2333,2336
> d	d|snippet|3b-02-eval-call-under-with-this	exact:sha256:10d7ff0d2055949fe7a5aefded46b616eb60b649ca019af9053a2a144bce9986	exact:sha256:afa2b6db1f4f7eb817e0321b1d241898f8e33c35c3a2b9dad86612b605da27d7	design-3b-amendment-2026-12-15-129a.md:49 (129a; toward)
> d	d|snippet|3b-08-eval-declares-undefined	exact:sha256:26bc4aa6ddcb0afd86662d767c5b8d6de00ba2fd29dee7e69dfb65fca6caf100	exact:sha256:01e90b26992ad93b07f1d5233f1c13eab438f0f5ffcf747eff423731bf1271da	design-3b-amendment-2026-12-15-129a.md:50 (129a; toward)
> d	d|snippet|3b-14-arrow-eval-arguments-captured-with	exact:sha256:80ab619050d49be19ccfdd1ecc3b40552d418e89f926674eb57b94537ce5d976	exact:sha256:0d996fd7bd37861dc65c1209e26363f9a053cecf771f383c435a629b5a26afc0	design-3b-amendment-2026-12-15-129a.md:51 (129a; toward)
> d	d|snippet|3b-17-bridge-only-alias-global-eval	exact:sha256:f976bca279720a77c06041b52789be6cb3b0458cdc17d313de7492e83104270f	exact:sha256:a7787e43c40ca9fdd45c644aff71e1c11982bcdea9b99d662153cc494fc0aa0b	design-3b-amendment-2026-12-15-129a.md:52 (129a; away)
```

- **Generator check under the final list** (log line 24): at 09:32:12Z, after pair lib, lib, mk-admit (L8612-L8614), the
  same command to a confined folder `v13/selftest/fix9-regen-20261215T093212Z` gave rc 0, "2325 admissions", and a file
  **cmp-identical** to the listed admit-v13.tsv. It is kept as `v13/work/fix9-edit/admit-regen.tsv` (50e926de), and the
  folder was removed at once.

**Pre-fix copies** (log line 10): `v13/work/pre-fix-9/` holds scripts/ (25 files: every listed script but
config-v13.sh, which fix 9 does not change and which was not copied, so that no by-hand action touched it beyond the list's
hashing), spec-v13.md, OWNER-QUESTIONS-v13.md, MANIFEST.sha256 (193e2cba) and scripts-sha256-v13.txt (4fc1838b). The 25
equal 4fc1838b's sums. File list `v13/work/pre-fix-9-files.sha256` (7c69f67e, 29 files, `./` paths, -c from inside
pre-fix-9).

## 3. New v13 list, MANIFEST, README and spec (item 3; log lines 22-23)

| file | before | after |
|---|---|---|
| `v13/scripts/README.md` | 87d5f30e | `051fe4a04e3b2a647a4ed7f8bf5c339ada7a7542ec0712a823d92eee11ee56fd` |
| `v13/scripts/admit-v13.tsv` | d38bb7a8 | `50e926de4e6d793c06313407bb75739cf912f0bb87fede4a2d9a8c4eec6ebb1c` |
| `v13/scripts/mk-admit-v13.py` | b4d73bfd | `e73f74477ef17119ab28a1cc982a8132613ac8f7993afdf320f1a14dd800392c` |
| `v13/scripts/selftest-v13.sh` | 0c1e7689 | `5c717ec2186f7cadf77d7a079458acffd9676fd04d3ac65b2218d38215767ca5` |
| `v13/spec-v13.md` (MANIFEST only) | 6a5ea3d2 | `0787320a61c2c7dd69b5c227160be2cc477c8c526fc12b391a035e8e0c80cda4` |
| `v13/scripts-sha256-v13.txt` (B1_LIST_SHA256) | 4fc1838b | `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672` |
| `v13/MANIFEST.sha256` | 193e2cba | `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` |

- The list was built as fix 8's (sha256sum over scripts/*, absolute paths, LC_ALL=C) and the MANIFEST over its own 44 paths
  in its order. Both were built in `v13/work/fix9-edit/` and copied over (no `.new` file). Every other listed file is
  unchanged, check-step, run-step, config-v13.sh and launch included.
- `bash -n` of every scripts/*.sh and `ast.parse` (python3 -I -B) of every scripts/*.py were clean. scripts/ has 26 files and
  no `__pycache__` at every check.
- **Dated notes**, only where the reading changed:
  - README step 1: one dated note after fix 8's (129a's block, `dated_129a()`, d38bb7a8 -> 50e926de, section 27,
    pre-fix-9 and list-4fc1838b);
  - README self-test row: "items 1-27" with 27's text;
  - spec 2.1: one note (129a's 4 rows);
  - spec 2.6: one note (Q-155-86 answered 129a; any other output at the 4 still stops);
  - spec section 7: a dated note in item 26 (the 29 now read by source) and a new item 27.
- These edits had no reading line before them; a RECORDED-LATE line with the files' mtimes stands in (log line 22, fix 8's
  R-3 pattern). README's history paragraph and spec's header paragraph were not written (the brief's limit).

## 4. Self-test (item 4; log lines 19-21, 29-30)

### 4.1 Section 27 (L2292-L2414 of 5c717ec2; text `v13/work/fix9-edit/sec27.sh.in` 8d56b145, 123 lines)

| fixture | what | sha256 |
|---|---|---|
| SNIP27 | 5 outputs of b1/c3b-g/d/snippets: the 4, and the unmoved control 3b-10-alias-update-delete-under-function-eval (outside the 4 and outside 125a's 29); 3b-17 raw, with its build path | b529eab6 |
| ROWS27 | 15 real rows.tsv lines: 5 of `$REF/d`, 5 of b1/c3a-r/d (equal to the reference's for these), 5 of b1/c3b-g/d | c84d33ca |
| STOP27 | the 8 STOP lines of b1/c3b-g/d/check-step.txt, verbatim | f0b67ab8 |

Each check call passes run-step's `--norm "<TREE>=/home/user/js-sjl155-build/c3b-d"`, so 3b-17's row is the real
normalised a7787e43.

- **27a:** the fixture sums; the reference and 3a lines are equal; the 4-row allow fixture passes allow-check.
- **27b:** the list without 129a's rows (the real list less 4 lines), with the allow fixture, gives rc 10 and **exactly the
  8 real STOP lines**; the fixture's 5 rows equal b1/c3b-g/d's lines.
- **27c:** the real list has exactly 4 rows by 129a's text, `exact:` on both sides; they are its last 4 lines and name the
  real (key, reference, 3b) pairs; 3 are toward and 1 away (3b-17).
- **27d:** under the real list and the allow fixture, rc 0, `stop=0 note=8`: 4 NOTEs by the 129a rows and 4 allowed; the
  NOTE keys equal the 8 STOP keys; the control gives no line.
- **27e (drift):** 3b-17 with `JSUndefined.cs:line 74` changed to `line 75` stops on both sides ("not in the list"; "not
  admitted against the reference"), and the new answer is not a7787e43: `stop=2 note=6`.
- **27f (a key outside the 4 and 125a's 29):** the control 3b-10 moved stops on both sides: `stop=2 note=8`.
- **27g:** `dated_129a()` on a copy of the real text, beside a copy of mk-admit, gives the real list's last 4 lines; a text
  one byte longer is refused (rc 1, naming the pinned sum).

Section 27 compares through files and pipes only: it uses no process substitution and no null-device redirect.

### 4.2 Section 26 (fix 8) adjusted

Once 129a's rows follow L2332, 26b ("the real list less 29 lines"), 26c ("29 d|snippet rows ... its last 29 lines") and 26h
("the real list's last 29 lines") would fail. They now read 125a's rows by their source `(125a; toward|away)`, and 26c's
"last 29" means "the last 29 lines before 129a's rows". 26b's pre-fix list is the real list less 125a's 29 (129a's 4 stay;
none is a fixture key).

Four lines also held a null-device redirect (26a) or a process substitution (26b, 26c, 26d). The stage's by-hand harness
may not run these, so they now compare through files under `$F26`, with the same comparisons. The header gains 3 comment
lines. The diff to the pre-fix copy (`v13/work/fix9-edit/selftest.diff` d2f22be8) is 137 lines added and 8 removed (the 8
section-26 lines replaced).

### 4.3 The harness check of sections 26 and 27 (not the self-test)

- **DEPARTURE first:** written by `lib dep` (event 09:33:43Z, actions-v13.log, in L8622-L8664).
- **How it ran:**
  - the text of L2040-L2414 was taken by sed into `bash -c` (no script file);
  - `set -euo pipefail` and the helpers `t`, `rc_of`, `has`, `hashf` as the script defines them;
  - a shell function `python3` adding `-B`;
  - `$CS` a function running lib, lib, check-step-v13.py (V13CHECK) and then check-step in clean-env with `python3 -I -B`;
  - ROOT `v13/selftest/fix9-harness-20261215T093343Z`, removed after (ls shows it absent);
  - pairs lib+selftest, lib+mk-admit and lib+admit before it.
- **V13CHECKs:** 42 OK (L8622-L8664, list 91cb181a).
- **Result: 64 PASS, 0 FAIL, rc 0.** Section 26 gave 32 PASS, the same 32 as fix 8; section 27 gave 32 PASS.
- No `__pycache__` was written under the ROOT.
- **Kept** in `v13/work/fix9-harness/`: harness.out (f254442c), and the check-step.txt files of 26's now-new (stop=0
  note=58) and now-old (stop=58), and 27's now-new (stop=0 note=8), now-old (stop=8), now-e (stop=2 note=6) and now-f
  (stop=2 note=8).

## 5. Draft allow file (item 5; log lines 25-28)

`v13/work/fix9-dry/allow-prev-3b-retake-draft.txt` (d9f102e5, 1035 bytes, LF only), written in x mode at 09:32:33Z, has
4 rows in rows.tsv order. Each row is in load_allow's form:

`d TAB d|snippet|<key> TAB <b1/c3a-r/d/rows.tsv answer> TAB <b1/c3b-g/d/rows.tsv answer> TAB design-3b; 126a; 129a (rb9c/design-3b-amendment-2026-12-15-129a.md)`

- **rb8's CONDITIONAL rows.** rb8/allow-prev-3b.tsv (bf149aa4) L19-L21 (3b-02, 3b-08, 3b-14), without their `# `, are
  equal to the draft's rows in key, prev and new: 3 of 3. Only the design reference differs. 3b-17's row is new: rb8
  drafted none, because 3b-17 was unpredicted at 3b.
- **allow-check** (pair lib, lib, check-step-v13.py at 09:32:49Z; `lib-v13.sh clean-env - python3 -I -B check-step-v13.py
  allow-check`): `ALLOW OK ... rows=4 sha256=d9f102e5...`, rc 0 (`allow-check-draft.txt` 5168c0c7).
- **Row check against b1/c3a-r/d** (check-step's load_allow, load_rows, load_admit and admitted; python3 -I -B in
  clean-env; L8615-L8621): **RESULT OK, 4 of 4** (`allow-rows-check-draft.txt` 481fa183). For each row:
  - prev EQUAL b1/c3a-r/d/rows.tsv and `$REF/d/rows.tsv` (L310, L316, L322, L325), read at each folder's hashes.txt;
  - new EQUAL b1/c3b-g/d/rows.tsv;
  - new admitted against the reference by admit-v13.tsv:2333-2336.
- It is a draft, not filed. No retake folder was created (RB-11 creates b1/c3b-r and lists its copy before c3b-r-a).

## 6. Dry readings (item 6; log lines 32-34)

**Prediction** (log line 33, stamped 2026-12-15T09:34:37Z, before the run at 09:35:03Z):
- a, b and c unchanged, only the dry comment line and the head's admit and allow lines differing;
- d `stop=0 note=191 rows=111716 rc=0`, the 8 STOPs becoming NOTEs in place (4 by 2333-2336, 4 by the draft's :1-:4);
- no unused-allow INFO, and nothing else changing.

**Method.** A by-hand check-step call is CONFINE-REFUSED for v13/work (fix 8, section 7), so it was not retried. As fix 8
did, check-step's own functions (`load_rows`, `load_admit`, `admitted`, `load_allow`, `prev_judge`) recompute:
- the reference loop (cmd_check L840-866);
- the previous-commit loop (L978-996), with the prev folder from b1/c3a-r and its label map c9f5ff20 (c -> c-35c);
- the unused-allow INFO lines.

Lines that read neither kind-d admit rows nor step-d allow rows are carried from the recorded file: b's part C (2 NOTEs, 2
comment lines) and d's 96 B-1 probe INFO lines. The run used python3 -I -B in clean-env, after the pairs lib+admit, lib,
lib+check-step (L8665-L8668), and wrote only under `v13/work/fix9-dry/<step>/`.

**Control.** Under the recorded inputs (admit d38bb7a8 from pre-fix-9; allow bf149aa4), the computation reproduces, by
assertion, every recorded reference-loop line (a 1374, b 698, c 0, d 187), every previous-commit line (d 4), and each
step's SUMMARY and check-stops.tsv.

**Results** (`v13/work/fix9-dry/dry-summary.txt` da031563):

| step | recorded (b1/c3b-g) | dry (list 91cb181a, admit 50e926de, draft d9f102e5) | diff to the recorded check-step.txt |
|---|---|---|---|
| a | stop=0 note=1374 rows=213926 rc=0 | the same | `0a1` (dry comment) and `3,4c4,5` (admit/allow head) only (39c8ef40) |
| b | stop=0 note=700 rows=107196 rc=0 | the same | the same (6ca23d81) |
| c | stop=0 note=0 rows=7552 rc=0 | the same | the same (065d32b0) |
| d | stop=8 note=183 rows=111716 rc=10 | **stop=0 note=191 rows=111716 rc=0** | `0a1`, `3,4c4,5`, `152,155c153,156` (the 4 ref STOPs -> NOTEs), `289,293c290,294` (the 4 prev STOPs -> NOTEs and SUMMARY) (5f8b218f); check-stops.tsv 8 lines -> empty |

d's changed lines (the hex is shortened here; the file holds it whole):

```
< STOP d d|snippet|3b-17-bridge-only-alias-global-eval ref=sha256:f976bca2... now=sha256:a7787e43... (not in the list)
> NOTE d d|snippet|3b-17-bridge-only-alias-global-eval ref=sha256:f976bca2... now=sha256:a7787e43... (admit-v13.tsv:2336: design-3b-amendment-2026-12-15-129a.md:52 (129a; away))
< STOP d d|snippet|3b-17-bridge-only-alias-global-eval prev=sha256:f976bca2... now=sha256:a7787e43... (against the previous commit, not allowed; PREV_RULE admitted-and-predicted; the new answer is not admitted against the reference)
> NOTE d d|snippet|3b-17-bridge-only-alias-global-eval prev=sha256:f976bca2... now=sha256:a7787e43... (against the previous commit, allowed (<v13/work/fix9-dry/allow-prev-3b-retake-draft.txt>:4))
< SUMMARY d stop=8 note=183 rows=111716 rc=10
> SUMMARY d stop=0 note=191 rows=111716 rc=0
```

3b-02, 3b-08 and 3b-14 change the same way (2333/:1, 2334/:2, 2335/:3). Every result is as predicted.

**Untouched folders.** b1/c3b-g/{a,b,c,d} and b1/c3a-r/{a,b,c-35c,d} hashes.txt are -c OK, and `$REF` MANIFEST 93158930 is
-c OK. No file under b1/c3b-g, b1/c3a-r, b1/c3b or `$REF` is newer than 09:22:00Z (find 0 each). File list
`v13/work/fix9-dry-files.sha256` (4f4fbe5a, 21 files).

## 7. Cont batches and the scan

| batch | entries | cont list after |
|---|---|---|
| 09:23:45Z (first; log line 6) | RB-10 log and report, rb10-wf-output.md and -2.md, the plan, records and notes-plan copies, the S-7 copy (8) | e2c31a63 (1048) |
| 09:25:25Z (second; line 9) | the 129a dated text (1) | e0a44c38 (1049) |
| 09:36:03Z (third; line 35) | list-4fc1838b.txt, list-c050c1e9.txt, the pre-fix-9, fix9-edit, fix9-dry and fix9-harness file lists, the draft allow file, list-final-build.txt (91cb181a), MANIFEST-final-build.sha256 (e014fa8d), admit-regen.tsv (50e926de) (10) | `c3e5596bf7c9805693a854119084bb97e5014d40c4617f53d5ca9d226032e4b7` (1059) |

- **Checks:** each batch had a pair lib+lib and cont-check before and after it, and a HASHCHECK of every entry after its
  pair lib+lib: 19 of 19 OK.
- **Not listed** (for the Close): this report and `b1/notes/v13-fix9-actions.log` (both still written), and the in-stage
  running-stages state (3584df31).
- **Scan** (log line 36; names only, values held in memory, never printed): 58 files written by the stage; 12 secret-named
  variables, 11 values checked; **0 value hits**.
  - Model-shaped tokens: 0 files.
  - Address-shaped: only selftest-v13.sh's 5 pre-existing fixture lines, with 0 in the lines fix 9 added.

## 8. Departures and slips of this stage (recorded in the log at the time, or late where marked)

1. **The sections 26-27 harness under v13/selftest.** Its DEPARTURE was written before it by `lib dep`. It is fix 8's
   harness form, and its ROOT was removed.
2. **The generator check's confined folder under v13/selftest** (fix 8 close's M-3 form). It was removed at once.
3. **Three approximate stamps written in log lines** (lines 10, 19, 26: "5xZ", "2[89]Z", "3[0-9]Z"). Each was withdrawn by
   an appended CORRECTION with the exact value from stat, or with bounds where no exact value was taken ((lxvii) SI-2).
   Two wording slips were also corrected by appended lines (13, 16-17).
4. **A stray `stat ... 2>/dev/null`** (in log line 26's call). This was a redirect to the null device; nothing was written.
   It is recorded late (log line 28), because lib dep refuses a past event.
5. **A stray `sha256sum -c --quiet <(true) 2>/dev/null` loop**, run four times in the call before log line 31. It was a
   process substitution (an empty /dev/fd read) plus a null-device redirect, and nothing was written. It is recorded late
   (log line 31).
6. **Not copying config-v13.sh into pre-fix-9.** This departs from fix 8's 26-file copy. It was chosen so that no by-hand
   action touched config beyond the list's hashing.
7. **`-B` added to README step 1's command** for both mk-admit runs (the hard rule). It has no effect on the output.
8. **`2>&1` disclosure.** `2>&1` appears only into a pipe or into a file under sjl-rest2 (`regen.out`,
   `allow-check-draft.txt`, `allow-rows-check-draft.txt`, `dry-run.out`, `harness.out`).

Every other by-hand v13 call had its pair immediately before it, lib twice before lib's own functions; B1_LIST_SHA256 was
exported in each call. config-v13.sh was never read by hand (hashing only). Nothing was written at the scratchpad root or
in /dev/shm.

## 9. For the session (not owner points; recommendation first)

1. **Fix 8's deferred v13 nits ((lv): "carried to the next v13 change").** These are M-1/S-1 "rc 1" in mk-admit L9/L78,
   S-3 `-B` in 26h, M-3's 6m cmp, S-2's 26b sum check, S-4's away-set check, R-6's header second source, README's history
   paragraph and spec's header paragraph. This is that next change, but the brief limited it to the smallest one, and R-6
   conflicts with "exactly 4 added lines".
   - Recommended: carry them again, to the next v13 change made for another cause.
   - Fix 9's own new lines already follow them: dated_129a()'s comment says rc 1; section 27 uses `-B` and a regen-equality
     case; 27c checks which key is away.
   - Alternative not taken: fold them in now (a further list change, and the self-test and dry readings retaken).
2. **Commit scope (as (lv) R-1).** The 4 rows read no commit id, so at commits after 3b an output left at 3b's answer
   reads as admitted against `$REF` and unmoved against the previous commit. Recommended: rule it as for 125a. The 129a
   text marks this as the mechanism's consequence, not 129a's words.
3. **3b-17 drift (as (lv) M-2).** The normalised sum depends on `Broiler.JavaScript.Runtime/JSUndefined.cs` line 74, a file
   outside the compiler folder, and on the stack form. Any later commit that moves that line, or changes the stack, message
   or exit, stops step d on both sides. Recommended: each later commit's design predicts 3b-17 unmoved, and a drift comes to
   the owner as a new question from Q-155-94.
4. **The dated text sits in rb9c but not in `rb9c/MANIFEST.sha256`** (07d34eae, a closed package). It is held by the cont
   list and by mk-admit's pin.
5. **For RB-11 (3b's retake):**
   - B1_LIST_SHA256 91cb181a;
   - copy the draft (d9f102e5) into b1/c3b-r and list it before c3b-r-a; A3_PREV b1/c3a-r (label map c9f5ff20);
   - predicted d `stop=0 note=191 rows=111716 rc=0`; a, b, c as at c3b-g; the e steps are seen for the first time
     (stop=0 predicted at 694/2102/5924 rows; any move is a stop and a new question from Q-155-94).
6. **running-stages.txt** is left in the in-stage state (RB-11, v13 fix 9; 3584df31) for the review and Close phases.

## 10. Owner question drafts

None. Neither STOP condition of the brief arose: no part of the change lies outside v13, and no reference row changed. New
questions start at Q-155-94; Q-155-78, Q-155-81 and Q-155-84 remain drafted and unasked.

## 11. Every file of this round, with sha256

| file | sha256 |
|---|---|
| `rb9c/design-3b-amendment-2026-12-15-129a.md` | `bae9fbbd0b889c9a4f82e96a671f511b14cde4dc200293769d56459cd723ca18` |
| `v13/scripts/mk-admit-v13.py` | `e73f74477ef17119ab28a1cc982a8132613ac8f7993afdf320f1a14dd800392c` |
| `v13/scripts/admit-v13.tsv` | `50e926de4e6d793c06313407bb75739cf912f0bb87fede4a2d9a8c4eec6ebb1c` |
| `v13/scripts/selftest-v13.sh` | `5c717ec2186f7cadf77d7a079458acffd9676fd04d3ac65b2218d38215767ca5` |
| `v13/scripts/README.md` | `051fe4a04e3b2a647a4ed7f8bf5c339ada7a7542ec0712a823d92eee11ee56fd` |
| `v13/spec-v13.md` | `0787320a61c2c7dd69b5c227160be2cc477c8c526fc12b391a035e8e0c80cda4` |
| `v13/scripts-sha256-v13.txt` (B1_LIST_SHA256) | `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672` |
| `v13/MANIFEST.sha256` | `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` |
| `v13/work/list-4fc1838b.txt` (old list) | `4fc1838b256d2c67c566cea2b7c6711aa89cd17ed12898cef8346ddb102c79a8` |
| `v13/work/list-c050c1e9.txt` (intermediate) | `c050c1e936ccb6487744cbbb3f51cb758a42a0e5448cb57a0dad13147e3adaf9` |
| `v13/work/pre-fix-9-files.sha256` (29) | `7c69f67e35980d39dfe596a1850d1a9f28146f191b6723a7338d3579e9947082` |
| `v13/work/fix9-edit-files.sha256` (13) | `1b5e6aa2c25db4038a53a03c18df32094a3d91b83fba3dd42a0b9b90ee9eef24` |
| `v13/work/fix9-dry-files.sha256` (21) | `4f4fbe5a59c16414a89218ad85eee91dd16f9497ce899ad5650a8d79a61cc796` |
| `v13/work/fix9-harness-files.sha256` (7) | `149627856f02dcab1b8f73f3a62d2556a080aed27db1059535dfcb0182149e8f` |
| `v13/work/fix9-edit/mk-admit.diff` | `cf571882bf04ade8d5e3838b99e66d8bf90c7703c9bac4e8e796907369ad7103` |
| `v13/work/fix9-edit/admit-diff.txt` | `4c5ccf39884a1608f7766fcead7e0cb37778aefd7db91021625c915b9acc5d0b` |
| `v13/work/fix9-edit/selftest.diff` | `d2f22be81127080b916fc7e7521c457cc0ed1ba0804627dd5d0c87e761f55287` |
| `v13/work/fix9-edit/regen.out`, `regen-final.out` | `ba5903f8421b10300819831f46599ee184912d3de453e5a1875e71247a1cdba5`, `707f6f71634e13566b7d708ae717c5193417ec2b09807205788c408ffca66360` |
| `v13/work/fix9-edit/admit-regen.tsv` (= admit-v13.tsv) | `50e926de4e6d793c06313407bb75739cf912f0bb87fede4a2d9a8c4eec6ebb1c` |
| `v13/work/fix9-edit/list-intermediate-build.txt`, `list-final-build.txt`, `MANIFEST-final-build.sha256` | `c050c1e9...`, `91cb181a...`, `e014fa8d...` (as above) |
| `v13/work/fix9-edit/sec27.sh.in`, `snip27.tsv`, `rows27.tsv`, `stop27.txt` | `8d56b1453561e7cd369405369db32fcbbe005058c12e74625e2c5ef0558ca937`, `b529eab6...`, `c84d33ca...`, `f0b67ab8...` |
| `v13/work/fix9-harness/harness.out` (64/0) | `f254442cf865ac574fbe4e18a48b8050a3bba68333f31792abaa1948b9cbedf8` |
| `v13/work/fix9-dry/allow-prev-3b-retake-draft.txt` | `d9f102e5a981f23a76f82438f037891a940f351c353e9d5eb1ff93298edbfa5f` |
| `v13/work/fix9-dry/allow-check-draft.txt`, `allow-rows-check-draft.txt` | `5168c0c7e1f7e97cf3eaefc982cc3f0ca96a1e91574a0eb3b07f3192085453be`, `481fa18326df65ab1c0c92d880fe17e6808e7666a5140288ec78e0e313c7d639` |
| `v13/work/fix9-dry/dry-summary.txt` (= `dry-run.out`) | `da0315635b4ceca7d4b01cdd83b72b26f1618a01974ccb8012c70bd200fec884` |
| `v13/work/fix9-dry/{a,b,c,d}/check-step.txt` | `7b593d62...`, `390b0640...`, `edcb10ce...`, `f733e894...` |
| `v13/work/fix9-dry/{a,b,c,d}/check-step.diff` | `39c8ef40...`, `6ca23d81...`, `065d32b0...`, `5f8b218f...` |
| `b1/notes/v13-fix9-running-stages-718d80e5.txt`, `-plan-1bce70b8.md`, `-records-dff0badb.md`, `-notes-plan-429d8a41.md` | `718d80e5...`, `1bce70b8...`, `dff0badb...`, `429d8a41...` |
| `running-stages.txt` (in-stage) | `3584df31b5eaf94f0fb971e612d928ba17a607d922559a4c226ae67df9ad8edd` |
| `b1/scripts/scripts-sha256-cont.txt` (after the third batch) | `c3e5596bf7c9805693a854119084bb97e5014d40c4617f53d5ca9d226032e4b7` (1059) |
| `b1/notes/v13-fix9-actions.log` | not final; its sum goes in the Close's batch |

## 12. Review and close

Written by the closer of v13 fix 9 (B1_STAGE=RB-11). Every action of the close has a UTC line in
`b1/notes/v13-fix9-actions.log`, from line 38 (CLOSE START). The V13CHECK lines are in `b1/notes/actions-v13.log`
from L8703. The three review lenses (mechanism, records, selftest) are kept as data in `b1/notes/v13-fix9-reviews.md`
(sha256 `09a480819e439e7cd62939c8472e39f98c759a7f68c1ffe276d2cfcf093858a6`, 168 lines), with the closer's IDs M-1,
R-1 to R-6 and S-1 to S-3.

The close fixed both should-fix findings (R-1, R-2; both are records of this stage) and answered every nit. **No
finding needed a change to a v13 file, so the list did not change at the close**: the fixer's items (3) and (6) stand
and were not redone.

**Nothing gated ran.**
- There was no launch-v13, run-step, wrap, build, dotnet or node by hand. The self-test's own fake-mode calls are README
  step 6's procedure (reading (xix)).
- There was no push before the closing backup, and no fetch (ls-remote only). config-v13.sh was not read by hand (it was
  hashed only, by the list's `sha256sum -c` and by `lib-v13.sh v13c`).
- `b1/c3b-g`, `b1/c3a-r`, `b1/c3b` and `$REF` were not written. The main checkout and the worktree were only read.
- At the start (log line 39): gated.txt `none 2026-12-15T08:41:58Z`; no dotnet, node, MSBuild, VBCSCompiler or v13 run
  process; live() empty; the worktree at R2 52425115 (porcelain --ignored 0), main at 18345e2b (porcelain 0), o3b-r2
  541ebb42 dangling, the backup tip 8662eaab (ls-remote); the cont list c3e5596b (1059 entries).

### 12.1 Result

- **Final B1_LIST_SHA256 = `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672`** (unchanged from the
  fixer; 26 entries, -c 26 OK). MANIFEST `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` (-c 44 OK).
- **Self-test (README step 6):** `B1_LIST_SHA256=91cb181a... bash v13/scripts/selftest-v13.sh` gave **rc 0, 777
  passed, 0 failed** (log line 53).
  - It ran right after the pair lib-v13.sh, selftest-v13.sh (actions-v13.log L8712-L8713, OK).
  - **Section 26: 32 PASS** and **section 27: 32 PASS** (the new case), 0 FAIL lines in the whole transcript. 777 =
    fix 8's 745 plus section 27's 32 single-call cases, as predicted (log line 52).
  - The SELFTEST-LIST start and end lines both read `91cb181a... 26 OK`. planted.log has 229 `absent` lines and the 3
    controls `present`.
  - Transcript: `v13/selftest/selftest-v13-91cb181a-close.out`, sha256
    `b67050788d69d7afdcd83a4f85b85bd9deb5cbe994eef4cfe7be316910d204c1` (811 lines). It is byte-identical to the console
    (`v13/work/fix9-close/st-run/console.out`) and to the run copy. The run folder
    `v13/selftest/run-20261215T094942Z-6406` is kept, as fix 7's and fix 8's closes kept theirs.
  - The cont-listed `v13/selftest/selftest-v13.out` was side-copied before the run and restored after it, to 8e162b49.
- **Second draft allow file (R-6):** `v13/work/fix9-close/allow-prev-3b-retake-draft-2.txt`, sha256
  `85aa484b2b1e67f0ebba3fdb5cb4932359d83b21f53eabe2ee151fb209137584` (4 rows). Its fields 1-4 are byte-equal to the
  fixer's draft d9f102e5 (`cut -f1-4` of both hashes to 1b94454b); only the design-reference column changes.
  allow-check, after lib, lib, lib, check-step-v13.py (L8708-L8711): rc 0, `ALLOW OK ... rows=4 sha256=85aa484b...`
  (`allow-check-draft-2.txt` cb6786f9). check-step prints an allow row only as `<path>:<line>` (prev_judge), so the dry
  readings' verdicts hold for it unchanged. The fixer's draft d9f102e5 stays as the dry readings' input.
- **The 129a dated text** (bae9fbbd) needed no correction: no finding concerns it, and the records lens checked it line
  by line. No dated CORRECTION file is written beside it.
- **Secret-value scan, cont batch and backup:** their results are in the action log's lines after this section was
  written. This report is itself in the batch, so it cannot carry the cont list's sum after the batch or the backup tip.

### 12.2 Findings and outcomes

| # | Finding (severity) | Outcome |
|---|---|---|
| M-1 | mk-admit-v13.py L81 (fix 8's comment) says a bad 125a text gives rc 2; the code gives rc 1, and fix 9's L88 says rc 1 (nit) | **Holds; recorded, not changed.** Confirmed: L81 and the pre-existing docstring L9 say rc 2; both `dated_125a()` and `dated_129a()` refuse by `sys.exit(<str>)`, rc 1. The behaviour is right and 26h/27g test it. Changing the comment changes a listed file, so the list, the self-test and the dry readings would be retaken for wording only. Carried, with L9, to the next v13 change made for another cause (12.3 item 3), where fix 8 already carried it. |
| R-1 | The harness's V13CHECKs: one lib line (L8625) before selftest-v13.sh, mk-admit-v13.py and admit-v13.tsv (L8626-L8628), while log line 30 claims three pairs (should-fix) | **Fixed (records).** Log line 42 is a CORRECTION to line 30 stating the lines as written. Log line 44 is a late DEPARTURE for the unpaired V13CHECKs of mk-admit-v13.py and admit-v13.tsv at 09:33:43Z. Every check line was OK under 91cb181a, and the close's full self-test reran sections 26 and 27 after the pair lib, selftest-v13.sh. Every by-hand v13 call of the close used the full pair form. |
| R-2 | The draft row check (L8618-L8621) and the dry readings (L8665-L8668) ran python in lib's clean-env without the lib+lib pair, and log line 34 misstates the dry readings' lines (should-fix) | **Fixed (records).** Log line 43 is a CORRECTION to lines 26 and 34 giving the actual four-line forms. Log line 44's late DEPARTURE covers both calls (09:32:49Z and 09:35:03Z). The results do not depend on it: every V13CHECK in L8569-L8702 is OK, no listed file changed since the list was built, and the mechanism reviewer reproduced the dry diff independently. Not retaken (12.3 item 1). |
| R-3 | The section 27 fixtures and sec27.sh.in were logged only after the fact (nit) | **Fixed:** log line 45 is a RECORDED-LATE line (fixtures 09:28:02Z, sec27.sh.in last written 09:30:12Z, by stat). Line 22 already covers README and spec. |
| R-4 | The mk-admit change is 47 added lines, not 45 (nit) | **Corrected:** log line 46. The diff is 47 added lines (45 non-blank, 2 blank) and 1 removed. This corrects section 0, section 2.2 (L98) and the fixer's log line 14; the body above is not edited. |
| R-5 | Report line 3's 'about 09:40Z' is an approximate stamp (nit) | **Corrected:** log line 47. The fixer's report was last written at 2026-12-15T09:39:05Z (stat mtime); line 3 is withdrawn as a stamp and not edited. |
| R-6 | The draft's design-reference column cites 126a for all four rows and does not name what allows 3b-17's previous-side move (nit) | **Answered by a second draft** (12.1): 3b-02, 3b-08 and 3b-14 cite design-3b.md 7.3 and 129a's text and line; 3b-17 cites 126a (R-3b-13, unpredicted by design-3b) and 129a (Q-155-86 option 1: 4-row allow file). The first draft is kept as listed. RB-11 files the second (12.3 item 4). |
| S-1 | mk-admit's new refusal of a key in both dated texts is not exercised by any case (nit) | **Holds; recorded gap, carried.** The guard cannot be reached through the pinned texts, which do not overlap (33 d snippet rows, 29 + 4). The stub case the lens describes is carried to the next v13 change (12.3 item 3). |
| S-2 | Section 27 has no 26g-like case for "admitted against the reference, no allow row" (nit) | **Holds; carried.** The branch is the same code path, reads no commit id, and 26g reaches it. 27h is carried (12.3 item 3). |
| S-3 | Small vacuity guards are missing in 27f, 27g and 27a (nit) | **Holds; carried.** The lens shows that none of them can pass vacuously today. Carried (12.3 item 3). |
| Disclosures | The three reviewers' own slips: a `/dev/stdin < /dev/null` read (mechanism), a `<(true)` and a `> /dev/null` (records), a `cmp -s - <(true)` (selftest) | **Recorded for the session** by log line 48, a late DEPARTURE (its time window corrected by line 49). Each wrote nothing. |

The close's own slips: two minute-only stamps written in log lines 40 and 48, each withdrawn at once by a CORRECTION
(lines 41 and 49).

### 12.3 For the session (not owner points; recommendation first)

1. **R-1 and R-2: the missing V13CHECK pairs.** Recommended: accept them as departures recorded late (log line 44),
   with no retake, as (lxvii) did for RB-10's slips. The listed bytes were read, every check line is OK, the mechanism
   reviewer reproduced the dry diff, and the close's self-test reran sections 26 and 27 in the pair form.
   - Alternative not taken: retake the row check, the harness and the dry readings in the full pair form. They would read
     the same listed bytes.
2. **The fixer's two self-reported slips** (`stat ... 2>/dev/null`; the `sha256sum -c --quiet <(true) 2>/dev/null`
   loop; log lines 28 and 31) **and the three reviewers' slips** (log line 48). Recommended: accept all as departures
   with their late lines, no retake: none wrote anything and no result depends on them.
   - Alternative not taken: none offered; there is nothing to retake.
3. **Deferred v13 nits.** Recommended: carry them all to the next v13 change made for another cause:
   - fix 8's list ((lv)): M-1/S-1 "rc 1" in mk-admit (now L9 and L81); `-B` in 26h; a `cmp` line in 6m; a sum check
     in 26b; the away-set check and a reference-side miss case; the header's second source; README's history paragraph,
     step 5's list history and spec's header paragraph; selftest L2's "items 1-18";
   - fix 9's: S-1 (a both-texts refusal case with stubbed readers), S-2 (27h: the real list with no allow file gives
     stop=4 note=4 with "no allow-file row names it with both answers"), S-3 (27f's diff-count check, 27g's "nothing
     returned" assertion, 27a's allow-check rc).
   - Alternative not taken: change them now. That changes the list again, so the self-test and the dry readings would be
     retaken, with no change to any admission.
4. **For RB-11 (3b's retake).** Recommended:
   - B1_LIST_SHA256 = 91cb181a;
   - file the second draft `v13/work/fix9-close/allow-prev-3b-retake-draft-2.txt` (85aa484b) as the new commit folder's
     allow-prev.txt (a byte copy, listed before the first launch); A3_PREV b1/c3a-r (label map c9f5ff20, c -> c-35c);
   - predicted step d: `stop=0 note=191 rows=111716 rc=0`, the 4 admitted by admit-v13.tsv:2333-2336 and allowed by the
     allow file's rows 1-4; a and b as at c3b-g; c as at c3b-g, or, under 90a, stop=1 or 2 on the timing key only
     ((lvi) SI-3); the e steps are seen for the first time, and any move there is a stop and a new owner question from
     Q-155-94.
   - Alternative not taken: file the first draft d9f102e5. Its verdicts are the same, but its reference column cites 126a
     for all four rows.
5. **The commit scope of 129a's rows (as (lv) R-1).** The 4 rows read no commit id, so at commits after 3b an output
   left at 3b's answer reads as admitted against `$REF` and unmoved against the previous commit; against the previous
   commit an allow row is still needed at 3b itself (98a). Recommended: rule it as for 125a's rows. The 129a text marks
   this as the mechanism's consequence, not 129a's words.
   - Alternative not taken: ask the owner to scope the rows to 3b alone, which needs the 93a/105a dated-list reader (a
     new check-step option, run-step and config changes, prestart and launch checks).
6. **A 3b-17 drift (as (lv) M-2).** The normalised sum keeps `JSUndefined.cs` line 74, the snippet's line 7 and column
   1, the frame names, the message and the exit. Recommended: each later commit's design predicts 3b-17 unmoved; a drift
   at the retake or later is an unpredicted step-d STOP on both sides and goes to the owner as a new question from
   Q-155-94 at that time.
   - Alternative not taken: admit a line-number-free or glob form now. That would admit an answer nobody has seen,
     against 129a's "admit four" at their observed outputs.
7. **Records outside closed packages.** The 129a text sits in rb9c but not in `rb9c/MANIFEST.sha256` (closed). It is
   held by the cont list (batch 09:25:25Z) and by mk-admit's pin.
8. **What the backup carries.** Following fix 7's and fix 8's backups, it does not carry `selftest-v13.sh` (its fixture
   addresses fail backup-v13.sh's hygiene; it is held by the list's sum, and section 27's text by
   `fix9-edit/sec27.sh.in` 8d56b145), the self-test run folder or `pre-fix-9/`. It does not carry `s155/*-wf-output*.md`
   ((liii) SI-4).
9. **This stage's action log** is not cont-listed by the close: it is written until the close ends. The next stage lists
   it whole, with this report as it finally stands, and `b1/notes/plan.md` by a dated copy ((lvi) SI-4), since
   backup-v13.sh appends to it.

### 12.4 Owner question drafts

**None.** No finding needs an owner decision: R-1 to R-5 are records of this stage, R-6 is answered inside fix 9's
draft, the S nits and M-1 are carried test or wording items, and items 5 and 6 of 12.3 are readings the session can
rule as (lv) did. Nothing lies outside v13, and no reference row changed. New owner questions start at Q-155-94;
Q-155-78, Q-155-81 and Q-155-84 remain drafted and unasked.

### 12.5 The cont batch

One batch, between runs. Before it: a cont-check and a HASHCHECK of the entries the fixer listed that the close relies
on (the 129a text, the first draft, the fixer's four file lists and the fixer's final list, MANIFEST and admit twins),
each after its pair lib, lib. After it: a cont-check and a HASHCHECK of every new entry, each after its pair lib, lib.
Its entries, none listed before:
1. `v13/selftest/selftest-v13-91cb181a-close.out` (b6705078), the self-test transcript;
2. this report, `v13-fix9-report.md` (as finally written, with this section);
3. `b1/notes/v13-fix9-reviews.md` (09a48081);
4. `b1/notes/v13-fix9-close-running-stages-3584df31.txt` (S-7, before the rewrite to none);
5. `v13/work/fix9-close/`: `allow-prev-3b-retake-draft-2.txt` (85aa484b), `allow-check-draft-2.txt` (cb6786f9),
   `list-91cb181a.txt` (91cb181a), `MANIFEST-e014fa8d.sha256` (e014fa8d), `admit-v13.tsv.50e926de` (50e926de),
   `mk-admit-v13.py.e73f7447` (e73f7447, the generator), `v13-fix9-report.fixer.md` (bf29297c),
   `report-section-12.md` (this section's source), `st-run/console.out` (b6705078), `st-run/rc.txt` (9a271f2a) and
   `st-run/selftest-v13.out.8e162b49` (8e162b49);
6. the dry readings' outputs: `v13/work/fix9-dry/{a,b,c,d}/{check-step.txt,check-step.diff,check-step.rc,check-stops.tsv}`,
   `dry-summary.txt`, `dry-run.out`, `allow-check-draft.txt` and `allow-rows-check-draft.txt` (20 files, each at its sum
   in the listed `fix9-dry-files.sha256`).

The 129a dated text (bae9fbbd, batch 09:25:25Z) and the first draft allow file (d9f102e5, batch 09:36:03Z) were listed
by the fixer and are not listed again (a path is listed once); the batch HASHCHECKs them.

### 12.6 Files of the close, with sha256

| file | sha256 |
|---|---|
| `v13/scripts-sha256-v13.txt` (B1_LIST_SHA256, unchanged) | `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672` |
| `v13/MANIFEST.sha256` (unchanged) | `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` |
| `v13/selftest/selftest-v13-91cb181a-close.out` (777/0) | `b67050788d69d7afdcd83a4f85b85bd9deb5cbe994eef4cfe7be316910d204c1` |
| `v13/selftest/selftest-v13.out` (cont-listed, restored) | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `v13/work/fix9-close/allow-prev-3b-retake-draft-2.txt` | `85aa484b2b1e67f0ebba3fdb5cb4932359d83b21f53eabe2ee151fb209137584` |
| `v13/work/fix9-close/allow-check-draft-2.txt` | `cb6786f9083ae759e8e363fe4b6d795bf87a39f19be0c666970731913277e87b` |
| `v13/work/fix9-close/list-91cb181a.txt` | `91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672` |
| `v13/work/fix9-close/MANIFEST-e014fa8d.sha256` | `e014fa8d74f3172188b01fb6ecf58da32006635f0513392d0fa1a6ca62c7e993` |
| `v13/work/fix9-close/admit-v13.tsv.50e926de` (= admit-v13.tsv) | `50e926de4e6d793c06313407bb75739cf912f0bb87fede4a2d9a8c4eec6ebb1c` |
| `v13/work/fix9-close/mk-admit-v13.py.e73f7447` (= mk-admit-v13.py) | `e73f74477ef17119ab28a1cc982a8132613ac8f7993afdf320f1a14dd800392c` |
| `v13/work/fix9-close/v13-fix9-report.fixer.md` (the fixer's text) | `bf29297ca067c1937e276e561fa263bf2b306545410d757ef75c9c38d5e5aded` |
| `v13/work/fix9-close/st-run/console.out` | `b67050788d69d7afdcd83a4f85b85bd9deb5cbe994eef4cfe7be316910d204c1` |
| `v13/work/fix9-close/st-run/rc.txt` | `9a271f2a916b0b6ee6cecb2426f0b3206ef074578be55d9bc94f6f3fe3ab86aa` |
| `v13/work/fix9-close/st-run/selftest-v13.out.8e162b49` | `8e162b4943f758a1fc9d09bae25e647d623a776d2837224649856221d16c016b` |
| `b1/notes/v13-fix9-reviews.md` | `09a480819e439e7cd62939c8472e39f98c759a7f68c1ffe276d2cfcf093858a6` |
| `b1/notes/v13-fix9-close-running-stages-3584df31.txt` | `3584df31b5eaf94f0fb971e612d928ba17a607d922559a4c226ae67df9ad8edd` |
| `v13/work/fix9-close/report-section-12.md`, this report | in the batch line of the action log |
