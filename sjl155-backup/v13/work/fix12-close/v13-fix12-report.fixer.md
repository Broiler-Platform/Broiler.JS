# SJL-15.5 B-1 redo: v13 fix 12, commit 3e's admission (answers 140a and 141a; rulings (lxxxiii), (lxxxiv)), fixer's report

This fix is on paper and in fake mode only:
- No gated run, build, launch, run-step by hand, mk-tree, commit-candidate, dotnet or node was run. The self-test's own
  fake-mode text ran in part through a harness (reading (xix)); check-step ran by hand on copies (dry readings).
- No commit, branch move, push or fetch was made (ls-remote only).
- `config-v13.sh` (b80deee2) was never read by hand: hashed only, left out of every globbed read.
- Nothing was written under `b1/c3d-g`, `b1/c3d`, `b1/c3c-g`, `$REF` or the worktree (`find -newermt` 0 files; their
  `hashes.txt` check; worktree porcelain 0, HEAD o3d 34e40da4).

Paths are relative to `sjl-rest2/s155/` unless they start with `/`. "Log line T" is the line of
`b1/notes/v13-fix12-actions.log` stamped T; "actions L" a line of `b1/notes/actions-v13.log`.

## 0. Result

- **New `B1_LIST_SHA256` = `ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc`** (26 entries, `-c` 0 not
  OK). MANIFEST `8b9cfd270dd272f487164412c97081b6083d96e786fccf2c345832c880192593` (44 paths, 0 not OK). The old list is
  kept at `v13/work/list-512ac15c.txt`.
- **New admission table** `v13/scripts/admit-v13.tsv` = `57368f73b3abb2d94215c2b570cf1ef60cc8a9f3d35bcff12773c0ff9176ae18`
  (fec84c53 kept at `v13/work/admit-fec84c53.tsv`): the header line and six rows L2337-L2342, nothing else.
- **D1 expected file** `b1/c3e/expected-snippets-3e-dev.tsv` = `d35b286c5da5d79cc30f389c135b2b2faf41bc8a50255e447902b86937142a99`
  (new path; `b1/c3b/expected-snippets-3b-dev.tsv` 43e835d5 not edited).
- **Allow file (staged)** `v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` =
  `269123623f8d2e62440f31ff2f97a60913c8f98fbdf8133efd26ae96bccb8f62` (7 rows, ALLOW OK). It is filed by byte copy as
  `b1/c3e-g/allow-prev.txt` at 3e's gated stage (section 2.5).
- **Dated text** `v13/docs/admit-3e-140a-141a-2026-12-16.md` = `7a6378fd4e97b839504ccc636c8de725f0be7b3e4db1f50b28407bbc0fa1564c`.
- **Answer 140a's B-1 reference list** `v13/docs/b1probe-ref-2026-12-16-140a.tsv` =
  `d4a690f47914466414df25538bcc20b401e69045b836a85abad5c78bf76e9a28`.
- **B1REF route:** the lib-level route, with no config edit (section 2.4). No STOP arose and no owner question is drafted.
- **Self-test:** a new section 28 (66 cases). The harness ran setup and sections 6, 26, 27 and 28:
  - on the old code: 212 PASS, 34 FAIL, every FAIL in section 28 and named by the PREDICTION;
  - on the new code: 246 PASS, 0 FAIL.
  - The full self-test was not run. Its predicted result is 942 passed, 0 failed (876 + 66).
- **Dry readings:**
  - 3d's own step-d rows under the new table and route read exactly as RB-19 read them: `stop=0 note=189`.
  - A predicted 3e step d (node's outputs) reads `SUMMARY d stop=0 note=201 rows=111716 rc=0`, design-3e 9's figure.
- **Cont list** `e104a2c231bc82e199a3f6e8393afef8d7920f7a02a7972377b2739b15ea8f30` (5030 entries), after two batches.
- `running-stages.txt` is left in-stage (`v13-fix12` row, 6bae0d9b) for the Close.

## 1. Re-entry and the first cont batch

- **Re-entry reads** (log 2026-12-16T13:27:23Z; reads 13:26:40Z-13:26:47Z) were all as the brief states:
  - main 18345e2b and Broiler.VM 731c0afc, each with porcelain 0;
  - `sjl-15-5` = HEAD = o3d 34e40da4, clean;
  - backup tip 220bb073 by ls-remote, with no sjl-15 ref;
  - gated `none 2026-12-16T10:57:51Z`; running-stages 3bb30007; launch-events 323 lines; actions-v13 L23367;
  - list 512ac15c (26 OK) and MANIFEST 43a6fef0 (44 OK);
  - cont-check a9912d0f (5008) after the pair L23368-L23369; live empty after lib, procs-v13.py, lib (L23370-L23372).
- **Late DEPARTUREs** (ruling (lxxxiii)) were written by `lib dep` before the first batch, citing `s155/rb20-wf-output.md`
  4875f1e1. Each follows its own pair:
  - L23375: the empty `rb20/work/verify`, made at 2026-12-16T13:12:28Z;
  - L23378: `&& echo ff-ancestor-yes`, between 13:11:30Z and 13:12:09Z;
  - L23381: `; echo;`, between 13:12:29Z and 13:14:13Z;
  - L23386: the stray local `B1_LIST_SHA256=x;`;
  - L23389: my own slips (below). One dep in the first call was refused by dep's backdating guard and was redone.
- **S-7** (log 2026-12-16T13:28:08Z): `b1/notes/v13-fix12-running-stages-3bb30007.txt` was copied before the rewrite.
  The dated plan copy is `b1/notes/v13-fix12-notes-plan-8e65807c.md`.
- **running-stages.txt** was rewritten at 2026-12-16T13:28:17Z as the header plus one row: first column `v13-fix12`, text
  `v13 fix 12 (140a/141a, 3e admission)`. Its sum is 6bae0d9b.
- **First batch** (2026-12-16T13:28:35Z) listed four entries:
  - `RB-20-actions.log` f1a8465c;
  - the plan copy 8e65807c;
  - the S-7 copy;
  - `rb20-wf-output.md` 4875f1e1 (out of backups).
  - The cont list went a9912d0f -> a75d600e (5012). HASHCHECK was OK 4 of 4: L23396, L23399, L23402 and L23405, each
    after its pair (L23390-L23405).
- **Pre-fix copies** are in `v13/work/pre-fix-12/`: the 25 scripts other than config, plus spec, MANIFEST, list and
  OWNER-QUESTIONS (29 files). Their file list is `v13/work/pre-fix-12-files.sha256` (353b1fb4).

## 2. The admission (item 1)

### 2.1 The dated text (a)

`v13/docs/admit-3e-140a-141a-2026-12-16.md` (90 lines, 0444) holds the following:
- 140a and 141a, cut mechanically from records L1150, each asserted to be a substring of the records file.
- A table of the six rows. Each row gives the key, its answer (140a or 141a), the reference answer (= 3d's), node's new
  answer, the moved lines and the design reason.
- The block `admit-140a-141a`, which `mk-admit-v13.py` reads.
- 3b-17's note: an allow row only, because its new answer is the reference's (`ref_ok`).
- 140a's list and the proof per list.
- The D1 file and the staged allow file, with their sums.
- The scope: 3e and later. The rows carry no commit id; the allow file is their scope (98a).

The six rows. Each reference answer equals `$REF/d`'s and 3d's answer; each new answer equals node v22.23.5's full output
(the 3d outputs were diffed against node's):

| Key | Answer | Reference = 3d | New (node) | Moved lines |
|---|---|---|---|---|
| `d\|snippet\|s12-function-kinds` | 140a | 9a59c784 | 42ca4934 | fk-arrow-simple, fk-arrow-non-simple, fk-async-arrow `undefined,undefined` -> `1,number` |
| `d\|snippet\|3a-38-param-named-arguments` | 140a | 770d06a5 | a4c247b0 | `undefined` -> `number` |
| `d\|snippet\|3a-10-arrow-at-program` | 141a | 73044121 | 459260f6 | `function\|object` -> `function\|undefined` |
| `d\|snippet\|3a-21-arrow-param-eval` | 141a | 139f8e39 | 8cecb1e0 | `param\|object` -> `param\|undefined` |
| `d\|snippet\|3a-41-nonsimple-var-arguments` | 141a | 62e6d259 | 88af83a2 | `object\|object` -> `object\|function` |
| `d\|snippet\|s12-offset-key` | 141a | 5f5ba20a | 1a08351a | key-in-heritage `THROWS ReferenceError` -> `heritage` |

**READING (log 2026-12-16T13:34:09Z).** The first write (dc700c3e) wrote key-in-heritage's 3d answer as `ReferenceError`.
That text was not yet listed or pinned, so it was rewritten once to say `THROWS ReferenceError`.

### 2.2 The six admission rows (b)

- `mk-admit-v13.py` changed 9deef5bb -> afe91363 (51 lines added, 3 removed):
  - `DATED_140A` is pinned to 7a6378fd, with `DATED_140A_ROWS = 6`;
  - `dated_140a()` is fix 8/9's reader for block `admit-140a-141a`, with a fifth field naming the answer, and every row
    `toward`;
  - `main()` reads it after the unchanged 125a/129a key check, so 27i keeps its refusal text;
  - it refuses a key that is also in 125a's or 129a's text;
  - the rows go after 129a's, with source `<text>:<line> (<answer>; toward)`;
  - the header line names the third text.
- The run used README step 1's form: `bash lib-v13.sh clean-env - GIT_OPTIONAL_LOCKS=0 python3 -I -B mk-admit-v13.py --repo
  /home/user/broiler.js --commit 18345e2b... --out <v13>/scripts/admit-v13.tsv`, after the pair lib, lib, mk-admit under
  the intermediate list 52989b02. It printed "2331 admissions".
- The diff to fec84c53 is the header line plus L2337-L2342 (`v13/work/fix12-edit/admit.diff` e5efa137).
- **3b-17** gets no admission row. 129a's row (L2336) stays and goes unused once 3e answers as the reference does.
- *Not taken:*
  - one shared reader replacing `dated_125a()`/`dated_129a()` (fix 9 also chose separate readers);
  - the 93a/105a dated-list reader (check-step and run-step changes);
  - commit-scoped rows (rulings (lv) R-1 and (lxviii)(4) keep them global).

### 2.3 The D1 expected file (c)

- `b1/c3e/` is a new folder, 3e's records folder, as `b1/c3d` was for 3d. The file is
  `b1/c3e/expected-snippets-3e-dev.tsv` (164 lines, 0444):
  - a 4-line final header;
  - then the draft 0a21cabf from its line 5, byte-equal (pipe sums 1d6ed96d both).
- Against 43e835d5, exactly four EXPECT rows differ, each verified equal to node's recorded answer, to the predicted
  output and to design-3e 7.4:
  - `3a-10` `function|undefined`;
  - `3a-21` `param|undefined`;
  - `3a-38` `number`;
  - `3a-41` `object|function`.
- The fk-arrow rows, key-in-heritage and 3b-17 are DIAG rows already at node's values.
- *Not taken:* editing 43e835d5, which is frozen and stays the file of 3b to 3d.

### 2.4 The B1REF change: the lib-level route (d)

**The list.** `v13/docs/b1probe-ref-2026-12-16-140a.tsv` (12 lines, 0444) holds 105a's rows, but ff2-arrow-destructured's
row is split in two:
- L9 `ff2-arrow-destructured 1 3d reference`
- L10 `ff2-arrow-destructured 3e * manifest`
- L11 `blockargs-arrow-non-simple-after 1 2 reference`
- L12 `blockargs-arrow-non-simple-after 3a * manifest`

Its header and blockargs rows are byte-equal to 105a's list adc48e87 (pipe sums b0792288). Its comment names the
superseded list and that list's sum.

**`lib-v13.sh`** changed 8c2c336f -> 96862b7c (72 lines added, 1 removed). After `stepc_owner` it gains:
- `B1REF_EXT_FROM=3e`, `B1REF_EXT_ANSWER=140a`, `B1REF_EXT_LIST` (lib's `../docs/...`), `B1REF_EXT_SHA256` (the pin
  d4a690f4) and `B1REF_EXT_BASE=34e40da4...` (commit 3d, o3d);
- `b1ref_ext_governs <id>`: rc 0 from 3e, 1 before, 2 when the id is not in the order;
- `b1ref_list_for <id>`, dispatch `b1ref-list-for`;
- `b1ref_ext_first`: launch-events.log's first `start` line whose `commit=` descends from the base and is not the base,
  by `git rev-parse -q` and `merge-base --is-ancestor` in `$REPO`;
- `b1ref_ext_check <id> [<UTC>]`, dispatch `b1ref-ext-check`. Its branches run in this order:
  1. the id is in the order;
  2. the id is at or after 3e;
  3. the list is present;
  4. the list is at its pin (an edited copy is refused);
  5. HASHCHECK OK;
  6. 105a's form, read by `check-step-v13.py b1ref-check` in `clean_env`;
  7. `listed_by` the limit: the one given, else the first launch of a commit after the base, else now.

The new code holds no `/dev/null` and no `2>&1`.

**`run-step-v13.sh`** changed b0fd9318 -> 9509052a. 7 non-comment lines were added and 1 removed, all in the step-d
B1REF block (L98-L125 now):
- config's list keeps its checks and its env line, unchanged, including 105a's "before commit 1" proof;
- then, for an id `b1ref_ext_governs` accepts: `bext=$(b1ref_ext_check "$CID") || stopx 91 "$bext"`, a `B1REF-140A
  <OK line>` env line, and the new list is passed to check-step.

This is 140a's "change to the 'written before commit 1' proof", made per list and no further. check-step's comparisons
are unchanged, and so are `devcheck-v13.py` and `prestart-v13.sh`.

**Development checks.** From 3e, the session passes `--b1ref-list "$(bash lib-v13.sh b1ref-list-for 3e)"` to devcheck,
after `b1ref-ext-check 3e` gives its OK line.

**Restated:**
- spec 2.6 item 3: from 3e, the list, its per-list proof and the development checks;
- spec 5.1;
- N-33 and N-34, each given a "from commit 3e" clause;
- a new N-39;
- spec 7 item 28 and the header paragraph. spec-v13.md changed 4abc22d5 -> 73d23035 (MANIFEST only).
- README changed 2d7c5f7d -> 7b299497: the fix 12 paragraph, step 5's list note, the devcheck duty, the code-map rows,
  item 28, N-39 and R-34.

**Alternatives not taken:**
- Editing config's `B1REF_LIST` with a non-displaying program. This is owner-reserved, per the brief.
- A list holding only the two ff2 rows. check-step and devcheck would then need a reader of two lists, a change to what a
  step compares.
- Prestart also checking the new list at every launch. Run-step checks it at the one step that reads it.
- A proof limit of "the commit folder's first launch", as `A3_ALLOW` uses. It is weaker: 3f's limit would be its own
  launch.
- Pinning the proof to a launch label. Labels are free text.

The route needed no config edit and changes what a step compares only for ff2-arrow-destructured from 3e (140a). **No
STOP; Q-155-113 is not drafted.**

### 2.5 The 7-row allow file (e)

- `v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv` holds 3 comment lines and 7 rows:
  - fields 1-4 are the draft 5e844697's (pipe sums of `cut -f1-4` 8feb195c both);
  - field 5 names the design sections, the answer and the admission row (admit-v13.tsv:2337-2342; for 3b-17, `ref_ok`).
- **(xlv) key-form check** (log 2026-12-16T13:32:49Z):
  - each key `d|snippet|<name>` is a key of `b1/c3d-g/d/rows.tsv` whose answer equals the row's previous answer (7 OK);
  - each new answer is the `sha256:` form of node's predicted output (6 OK), or for 3b-17 `$REF/d`'s f976bca2 (OK);
  - `allow-check` gives `ALLOW OK rows=7`;
  - no row is predicted for steps a, b, c or e (design-3e 9). Their key-form paper check against o3e belongs to the gated
    stage's paper check.
- **Filing.** The file is not filed under `b1/c3e-g` now. run-step's `A3_ALLOW` form (L165-L172 before the edit, L177-L184
  now) needs only an absolute path listed by the commit's first launch into `b1/c3e-g`, and development, compile and diag
  launches do not count.
  - At 3e's gated stage (after RB-21), before `c3e-a`, the session copies it byte for byte to `b1/c3e-g/allow-prev.txt`.
  - It lists that copy in a cont batch, with HASHCHECK before and after.
  - Then c3e-a's launch records the cont list before its start line (RB-11's filing of fix 9's draft-2 is the precedent).
  - The staged file is listed now (batch 2), so its sum is anchored.

## 3. New v13 list and MANIFEST (item 2)

Against 512ac15c, exactly six sums differ:

| File | Old | New |
|---|---|---|
| README.md | 2d7c5f7d | 7b299497 |
| admit-v13.tsv | fec84c53 | 57368f73 |
| lib-v13.sh | 8c2c336f | 96862b7c |
| mk-admit-v13.py | 9deef5bb | afe91363 |
| run-step-v13.sh | b0fd9318 | 9509052a |
| selftest-v13.sh | 7a456f38 | 8f0caf8f |

- MANIFEST also changes spec-v13.md 4abc22d5 -> 73d23035.
- Unchanged: config b80deee2, check-step 5b17a0b7, devcheck 90257396, prestart defe91dc, commit-candidate c1c79aa3 and the
  other 15 files.
- Intermediate lists are kept at `v13/work/list-<sum>.txt`:
  - 939e0a49, 62163762, f48f31f2 and a5122209 (only selftest changed; the OLD harness runs);
  - 52989b02 (selftest and mk-admit; the mk-admit run).
- **The 3c carry is unaffected.**
  - `STEPC_OWNER_PRIOR_LIST` (c67f0b3d) and its section are unchanged.
  - commit-candidate is cmp-equal to its pre-fix copy.
  - run-step carries no prior-list constant.
  - The carry applies only to id 3c on the owner route, and commit 3c is made.

## 4. Self-test (item 3)

### 4.1 Section 28 (66 cases), placed after section 27

**28a-28g, the admission.** The fixtures are node's 6 outputs, `$REF/d`'s 3b-17 and 3d's control 3a-39. Each is held to
its sum, with the 16 real `rows.tsv` lines and an allow fixture whose 6 admitted rows are the dated text's block.
- 28b: under the list without fix 12's rows, `stop=12 note=1`.
- 28c: the real table holds exactly the 6 rows (2 by 140a, 4 by 141a) as its last lines, and no 3b-17 row.
- 28d: **at 3e** with the allow file, rc 0, `stop=0 note=13`: 6 admitted against the reference and 7 allowed.
- 28e: **the same moves for 3d** (no allow file, as RB-19 ran), `stop=7 note=6`. Each row names the missing allow row: the
  rows admit nothing at 3d.
- 28f: one of the six at another output still stops.
- 28g: `dated_140a()` gives the last 6 lines; a text one byte off is refused by its sum; a key shared with an earlier text
  is refused and nothing is written.

**28h-28k, the B1REF route.**
- `b1ref-list-for` gives 140a's list for 3e, 3f and 3g, config's for 1, 3a and 3d, and refuses 4z.
- The pin, from and base checks pass.
- `b1ref-check` gives `B1REF OK rows=4`, and the rows are 105a's but ff2's.
- check-step reads ff2-arrow-destructured **against its manifest at 3e and 3g** (an INFO MATCH line naming L10; a DIFF is
  a STOP naming L10).
- check-step reads it **against the reference at 3d and 3c** (a move is a STOP naming L9).
- 105a's list at 3e still reads it against the reference.

**28l-28o, the proof, each refusal by its own branch.**
- `b1ref_ext_check` refuses, each by its own branch: 4z, 3d, a missing list, an edited copy (pin), the real list unlisted
  (HASHCHECK), a malformed list (form), and the real list listed but unrecorded (listed_by). It returns OK once the list is
  recorded.
- run-step at a fixture 3e step d:
  - refuses (91) when the list is unlisted and when it is unrecorded, each with its own branch line;
  - with the list recorded, passes both lists' checks: its `env.txt` gives the `B1REF` line, then the `B1REF-140A` line;
  - a 3d step d reads config's list alone.
- A launch of the base itself does not set the limit; a launch of a commit after it does (refused).

**Edits to existing cases.** Section 28 sets the fixture's `launch-events.log` aside and puts it back. 26b, 26c, 27c and
27g now read 125a's and 129a's rows by their sources, because fix 12's rows are now the table's last lines. The header
paragraph and line 2's "items 1-28" were also updated.

### 4.2 Runs

Each harness run used the self-test's own text: setup with the HERE line set, sections 6, 26, 27 and 28, in fake mode,
under a `lib dep` DEPARTURE and the pairs. The harness files are in `v13/work/fix12-harness/` (file list d087980b).

| Run | Code | List | Result |
|---|---|---|---|
| OLD 1 | old lib, run-step, mk-admit, table | 939e0a49 | ended early at 28c: an unguarded pipeline under `set -e` (case defect); 28a's `\t`-in-ERE defect found |
| OLD 2 | the same | f48f31f2 | 211 PASS, 35 FAIL. Section 28: 31/35 against the predicted 32/34. The extra FAIL, 28h's line order, was a case defect: check-step prints rows in `file:line` text order |
| OLD 3 | the same | a5122209 | **212 PASS, 34 FAIL**. All 34 in section 28, exactly the PREDICTION's set. Sections 6, 26 and 27 all PASS |
| NEW | the final files | ce7bddb5 | **246 PASS, 0 FAIL** (6: 101, 26-27: 79, 28: 66). Transcript `harness-new.out` 1b407721 |

On the old code, four cases pass by chance: 28g "one byte longer", 28h "4z refused", 28m "goes on, rc 2", and 28n (the
controls). They were predicted and are recorded as such.

## 5. Dry reading (item 4; records, not checks)

check-step ran by hand on copies under `v13/selftest/fix12-dry`, with `--ref $REF/d` and `--prev` read only. File list
`v13/work/fix12-dry-files.sha256` (70bbfd02).

| Reading | Result |
|---|---|
| D-1: 3d's d, commit 3d, config's list (`b1ref-list-for 3d`), NEW table | `SUMMARY d stop=0 note=189 rows=111716 rc=0`. rows.tsv byte-equal to 52e1205b; non-head lines equal to RB-19's check-step.txt (4fab9c77). The six new rows are used by no 3d row |
| D-2: the same at commit 3e with 140a's list | `stop=1 note=189 rc=10`. The one STOP is ff2-arrow-destructured `now=undefined expected=5` (L10's manifest row): at 3e the probe must move |
| D-3: predicted 3e (node's outputs, ff2 = 5), prev b1/c3d-g/d, the staged allow file, NEW table, 140a's list | **`SUMMARY d stop=0 note=201 rows=111716 rc=0`**: 6 admitted NOTEs, 7 allowed NOTEs, ff2 an INFO MATCH (L10), no unused allow row. This is design-3e 9's figure |
| D-3, OLD table | `stop=12 note=189 rc=10` |
| D-3, config's list at 3e | `stop=1 note=201 rc=10`: ff2 `a move from the reference ... (b1probe-ref-2026-12-12.tsv:10)` |

`b1ref-ext-check 3e` under the new list passes every branch up to the proof. There it refuses: "not in a recorded cont
list by now". The last cont-record is at 09:29:26Z. The next launch records the list, and 3e's first launch of any kind
that writes a start line satisfies the proof.

## 6. Cont batches

- **Batch 2** (2026-12-16T13:50:03Z) listed 18 entries:
  - the dated text, 140a's list, the D1 file and the staged allow file;
  - the old list and the old table;
  - 4 file lists (pre-fix-12, fix12-edit, fix12-harness, fix12-dry);
  - 5 intermediate lists, the final list build, the final MANIFEST build and the spec copy.
  - The cont list went a75d600e -> **e104a2c2 (5030)**. HASHCHECK was OK 18 of 18, each after its pair: actions
    L23476-L23533, with 40 V13CHECK, 18 HASHCHECK and 0 FAIL.
- **Not listed** (left for the Close): this report, the log, `v13/work/fix12-dry-ext-check-3e.txt` (4610e35e), and the
  harness and dry run folders under `v13/selftest/` (scratch, as fix 11's were).

## 7. Departures, slips and corrections (all in the log and actions-v13.log)

- **Planned DEPARTUREs**, each written by `lib dep` at the time: the three OLD harness runs and the NEW one, and the dry
  readings.
- **My own slips.** Each is recorded by `lib dep` at once (L23389, L23408, and later DEPARTURE lines; the stamp slips at
  2026-12-16T13:50:58Z). None wrote anything a result depends on.
  - an `; echo` after the live reading;
  - a refused backdated dep, redone;
  - a stray `<(true)` after batch 1's loop;
  - a transient `v13/work/x-unused-check.txt`, read and removed, with an `; echo`;
  - a stray `cmp -s - <(true)` in the D1 call;
  - echo separators and `&& echo` words in a read;
  - a `grep -f <(printf ...)` with a pointless `|| true` loop.
- **Typed approximate stamps and two wrong statements**, each corrected by a CORRECTION line:
  - stamps `13:28:2x`, `13:32:3x`, `13:33:5x`, `13:35Z-13:39Z` and `13:50:3x`;
  - run 1's FAIL list and batch 2's after-pair citation;
  - the run-1 call's printed "rc=0" (an assignment's status).
- **Case defects** were found by the OLD harness runs and fixed before any other v13 edit: 28c's unguarded pipeline, 28a's
  ERE tab, and 28h's order. Every fix was in selftest only.

## 8. For the session (recommendation first)

1. **The lib-level B1REF route** (section 2.4).
   - *Recommended:* rule that `lib-v13.sh`'s `B1REF_EXT_*` with `b1ref_ext_check` carries out 140a's "the new reference
     list and the change to the 'written before commit 1' proof" as worded. The proof is made per list; config's list and
     its proof are unchanged.
   - *Not taken:* the config route (owner-reserved); a two-list reader.
2. **The proof's limit** is the first launch of a commit after o3d (R-34).
   - *Recommended:* RB-21 runs `bash lib-v13.sh b1ref-ext-check 3e` (after the pair lib, lib, check-step) once its first
     launch has recorded the cont list. It then passes `--b1ref-list "$(bash lib-v13.sh b1ref-list-for 3e)"` to devcheck
     at D1.
3. **Filing.** At 3e's gated stage, copy the staged allow file to `b1/c3e-g/allow-prev.txt` (cmp-equal, 26912362), list
   it, then launch c3e-a with `A3_PREV=b1/c3d-g` and `A3_ALLOW` set to that copy. RB-21's D1 uses
   `b1/c3e/expected-snippets-3e-dev.tsv` (d35b286c).
4. **The Close:**
   - run README step 6 under ce7bddb5 (predicted 942/0);
   - list this report and the log;
   - set running-stages to none after its S-7;
   - the backup.
5. **The slips** (section 7): late departures, no retake.

## 9. Owner question drafts

None. No item needed a config edit, or a change to what a step compares beyond 140a and 141a. **Q-155-113 is not drafted**
and stays the next number. Q-155-106 stays reserved; Q-155-110 is held on-stop.

## 10. Every file of this part, with sha256

| File | sha256 |
|---|---|
| v13/scripts/lib-v13.sh (482 lines) | 96862b7c7f1f16949d00e1e1be31a8ef18ab48542e7976486f45dbe6dfe44025 |
| v13/scripts/run-step-v13.sh (642) | 9509052a2f1987676c763a1eb082f86d21830ae4215485fb8995c4a66d111c34 |
| v13/scripts/mk-admit-v13.py (366) | afe9136307cd1be8be7280e5f2e35d18281d342dd41def3e172de2c1991698a2 |
| v13/scripts/admit-v13.tsv (2342) | 57368f73b3abb2d94215c2b570cf1ef60cc8a9f3d35bcff12773c0ff9176ae18 |
| v13/scripts/selftest-v13.sh (3092) | 8f0caf8f10b8ec982de2e19835c3e824d2b9e0a28bde644b40e4b8cc140ee52a |
| v13/scripts/README.md (683) | 7b2994979c68458b3f7b3b528bea389716731b956eb165b081d56a9803d874b9 |
| v13/spec-v13.md (1759) | 73d23035874f7c8b643323ec41d57403abf20f1c706d94f08c8f5063f9156197 |
| v13/scripts-sha256-v13.txt | ce7bddb5eb0c72d02c10631b6e7e4325b0c71aea6d160720e925df9c9f81f1bc |
| v13/MANIFEST.sha256 | 8b9cfd270dd272f487164412c97081b6083d96e786fccf2c345832c880192593 |
| v13/docs/admit-3e-140a-141a-2026-12-16.md | 7a6378fd4e97b839504ccc636c8de725f0be7b3e4db1f50b28407bbc0fa1564c |
| v13/docs/b1probe-ref-2026-12-16-140a.tsv | d4a690f47914466414df25538bcc20b401e69045b836a85abad5c78bf76e9a28 |
| b1/c3e/expected-snippets-3e-dev.tsv | d35b286c5da5d79cc30f389c135b2b2faf41bc8a50255e447902b86937142a99 |
| v13/work/fix12-allow/allow-prev-3e-140a-141a.tsv | 269123623f8d2e62440f31ff2f97a60913c8f98fbdf8133efd26ae96bccb8f62 |
| v13/work/list-512ac15c.txt | 512ac15c11c51de3851fc58411e5f4a4af03ed4ca09e617908823f8f335c8111 |
| v13/work/admit-fec84c53.tsv | fec84c53424b19943461e7f4055037c621c655690cbeae49b2f9a16b90181b45 |
| v13/work/pre-fix-12-files.sha256 (29) | 353b1fb4a2aa89ed041c8c08b71c2d489d7491599cb45f01f75cb8e7ca38899c |
| v13/work/fix12-edit-files.sha256 (19) | 3205d8ae1a6fc48d911c597c0de931d26b8d3c7c9496274fbdef953c97385fa2 |
| v13/work/fix12-harness-files.sha256 (9) | d087980b24468bf95dfbab92e0a5294c58dee1ebb9170125b5f10a2624bfa9d6 |
| v13/work/fix12-dry-files.sha256 (14) | 70bbfd0262910cc68fc37d2b24267dc2bd42b57470379113f7c8d79f151fdea9 |
| v13/work/fix12-dry-ext-check-3e.txt (unlisted) | 4610e35e0290b91135744190a5d3dc74be101c0841ff8179739221c6e003fa36 |
| v13/work/fix12-edit/: selftest.diff, lib.diff, run-step.diff, mk-admit.diff, admit.diff, README.diff, spec.diff | 35ae2e7c, facc5a10, 58f7f0d6, b23a3a96, e5efa137, 5f1b423c, e9944bfb |
| v13/work/fix12-edit/: section28.txt, section28-template.txt, snip28.txt, rows28.txt | 06d1d0bd, c7183766, df3bc46c, 810012fd |
| v13/work/fix12-harness/harness-new.out, harness-old.out (run 3), harness-old-run2.out | 1b407721, 59ef3959, c8f1bab3 |
| b1/notes/v13-fix12-running-stages-3bb30007.txt (S-7) | 3bb30007933289a9bdef37b28c71ae4dbad18771c57b5f9cf9078c94eecbd97c |
| b1/notes/v13-fix12-notes-plan-8e65807c.md | 8e65807c41278b832e2ec953d74bd2af62d3cacb779e1642f627924918f03dd7 |
| sjl-rest2/running-stages.txt (in-stage) | 6bae0d9b82731fd68c5320c7fd3e883e92460e61e2989505c8e88234bce7d9e6 |
| b1/scripts/scripts-sha256-cont.txt (5030) | e104a2c231bc82e199a3f6e8393afef8d7920f7a02a7972377b2739b15ea8f30 |
| b1/notes/v13-fix12-actions.log, this report | in the log's last line |
