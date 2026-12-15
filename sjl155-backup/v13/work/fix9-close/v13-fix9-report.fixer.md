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
