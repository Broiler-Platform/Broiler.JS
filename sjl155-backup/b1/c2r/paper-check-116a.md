# SJL-15.5 B-1 redo, RB-5-2c: paper check of commit 2's allow prediction under answer 116a (ruling (xlv) SI-2)

Written 2026-12-14 (UTC, about 08:10-08:40Z) by the stage's paper checker, B1_STAGE=RB-5, before c2r's first launch.

**This was a read-only check.** No build, run, launch, dotnet or v13 call was made. The v13 functions that matter
(load_allow, cell_ok, pair_ok, admitted, the step-b part C loop) were re-typed inline in one `python3 -I` heredoc and
run only on the existing records. Read-only `git show`/`git grep` was used at o2r 5999dca4 and 153e42e8 in
/home/user/broiler.js. The only file written is this one. The folder `b1/c2r` was created to hold it.

Paths are relative to `s155/` unless absolute.

**Files read, with sums:**
- v13 list `v13/scripts-sha256-v13.txt` 424423fb.
- `check-step-v13.py` 5b17a0b7, `run-step-v13.sh` 128f03b2, `commit-candidate-v13.sh` 374d92a7, `config-v13.sh` b80deee2,
  `lib-v13.sh` e241fd1c and `admit-v13.tsv` 95a4e21b. Each is at its listed sum.
- cont list c60225fd.
- `rb2a/design-2.md` 047d7d8d (sections 3.0, 4, 4.1), amendment 9d99fb8f (sections 4, 5, 7, 9) and note-2 7a4f5196.
- `b1/notes/RB-5-2b-report.md` 0042ec6f.
- `b1/c2/allow-prev.txt` 748a710d and `b1/c2/b/check-stops.tsv` 480576f9.
- `b1/c1a/a/rows.tsv` 81672020 and `b1/c1a/d/rows.tsv` 2495338a.
- `b1/dev/c2-dev2/probes-bundle/answers.tsv` ff8a054a.

## 1. Result

**stop_needed: false.** On paper, the eleven rows of 116a are exactly the moves that commit 2's predicted changes can
make against commit 1a under every key form v13 judges against the previous commit:
- step a: 2;
- step b: 2;
- step d: 3 vec and 4 probe;
- steps c, e-eval-neg, e-annexb-neg and e-class-neg: 0.

All eleven rows are in a form v13 accepts:
- `load_allow`'s checks pass.
- Each previous answer equals commit 1a's record and `$REF`'s.
- Each new answer is admitted against `$REF` by its `admit-v13.tsv` row.

The c2r `commit-id.txt` form is the one run-step and commit-candidate read. Q-155-74 is not drafted, because no stop
arises on paper (section 8).

Predicted SUMMARY lines for the retake (from c1a's counts plus the rows below; c2-a and c2-b are the evidence for a and b):

| Step | Predicted SUMMARY | Allow rows used |
|---|---|---|
| a | `stop=0 note=1376 rows=213926 rc=0`, as c2-a | 1, 2 |
| b | `stop=0 note=702 rows=107196 rc=0` (c2-b's 700 plus the 2 prev NOTEs the rows turn from STOP) | 10, 11 |
| c | `stop=0 note=0 rows=7552 rc=0` (c1a's one NOTE was against commit 1); the timing test as at 1a under 90a | none |
| d | `stop=0 note=159 rows=111716 rc=0` (c1a's 145 ref NOTEs, plus 7 against the reference and 7 against 1a) | 3-9 |
| e-eval-neg / e-annexb-neg / e-class-neg | `stop=0 note=0`, rows 694 / 2102 / 5924, equal to c1a and to `$REF` | none |

## 2. The key forms each step judges (check-step-v13.py, run-step-v13.sh)

Two comparisons are made:
- the comparison against the reference, keys judged by `admitted()` (L565-571);
- the comparison against the previous commit, by `prev_judge()` (L1000-1018).

Under PREV_RULE admitted-and-predicted, a move against the previous commit is a NOTE only when two things hold:
- `ref_ok` is true;
- `allow.get((step, key, prev, now))` hits (L1010).

Anything else is a STOP. Keys and answers are compared as rows.tsv writes them (`esc`).

| Step | Key forms (extract L367-400) | Judged against the previous commit? |
|---|---|---|
| a | `a\|<entry>\|<id>\|<variant>`, answer `outcome\|type\|message` (L374) | yes, rows.tsv (L977-989) |
| b | `b\|dump\|<id>\|<variant>` (L383); `b\|test\|<project>\|<test>` (L384, trx outcome multiset); `b\|partc\|...` (reference only, `partc_rows_check` L489-516, held to the list's partc-row lines); `b\|unclassified\|<entry>\|<id>\|<variant>` (L959) from classify_c's `unclassified.tsv`, answers `esc(f[4])`/`esc(f[5])` (L960). For classify-ref and classify-ref-k it is judged by the admission list (L962-970). For classify-prev and classify-prev-k it is judged by `prev_judge` (L973). Entries are filtered per run (L941, L957): the P runs read P and dump, the K runs read K. Part D: every `b\|test` must pass (L935-938). | yes: rows.tsv, and the part C unclassified K rows of classify-prev-k |
| c | `c\|<project>\|<test>` (L387), outcome multiset | yes, rows.tsv |
| d | `d\|vec\|<id>` answer `verdict\|rendered` (L285-310); `d\|probe\|<id>` (L390); `d\|snippet\|<name>` sha256 of the normalised output (L392-394, compared under dev-and-d); `d\|b1probe\|<id>` (L391) | vec, probe and snippet: yes. b1probe: left out of both comparisons (L850, L981); it is read from probes-b1.txt instead (MATCH/DIFF against its manifest, and 105a's list for two probes against `$REF`), so it is never an allow-row matter |
| e-* | `e\|<path>\|<variant>`, answer the status only (L351); a message move with the status unchanged is an INFO line only (L883) | yes, the status only |

**No derived or summary key is judged.**
- SUMMARY `rows=`, step e's counts (reference mode only, L816-818), timing.txt, acceptance-vs-ref.json ("decides
  nothing", run-step L319-322) and the codes files are not compared.
- Two more gates are outside the allow file and cannot be met by a row:
  - the warnings check, against the reference's same step (run-step L561-569);
  - step c's timing rule, 90a with commit id 2 in `STEPC_90A_COMMITS` (config L165; lib `stepc_decide` L250-258).

## 3. Per step: what commit 2's changes can reach, and the rows needed

The predicted changes are:
- step a's two K moves;
- step d's three vectors and four probe messages;
- the compile-side changes of o2r's 12 paths. These are 10 modified files, among them `CompilerTests.cs`, plus
  `SyntaxValidation.cs` and `FastCompiler.EarlyErrors.cs` deleted (`b1/c2/paths.txt`, `deleted.txt`).

### a: two rows (allow 1, 2)
- The K entry reaches `a|K|J000072|sloppy` and `a|K|J001979|sloppy`. P does not move (the library parse is unchanged).
- **Evidence:** c2-a, run on the same o2r under the same list.
  - `b1/c2/a/rows.tsv` differs from c1a's in exactly L141 and L3933 (`refused|...|Duplicate parameter name not allowed in this context` -> `accepted|-|-`).
  - `check-stops.tsv` is empty and rc is 0.
- No other row is needed.

### b: two rows (allow 10, 11), the 116a rows
- `b|dump`: c2-b's rows.tsv is byte-equal to c1a's (cmp), so no move. parser-sha256 is unchanged.
- `b|test`: c2-b's four projects ran with tests.rc 0, and rows.tsv is byte-equal, so no move. Part D holds.
- `b|partc` (against the reference only): the `# part C rows` lines are equal at c1a and c2-b (699 P/dump, 673 K), and
  no partc STOP appeared.
- `b|unclassified`:
  - At c2-b each of the four runs lists the same two K rows (`K J000072 sloppy`, `K J001979 sloppy`, base
    `refused Broiler.JavaScript.Runtime.JSException:SyntaxError`, after `accepted -`). At c1a each had 0 rows.
  - The P runs (classify-ref, classify-prev) list them too, but L957 skips them, because those runs read entries P and
    dump only.
  - classify-ref-k gives two NOTEs (admit 2135, 2137) and sets `ref_ok`.
  - classify-prev-k is judged against the allow file. This is the c2-b stop, and it needs exactly the two 116a rows.
- **The two-field form.** classify_c.py (PARTC_COMMIT 18345e2b, sha256 6477d52f = CLASSIFY_SHA256) writes base and after
  as `" ".join(x[:2])` (its L312), which is outcome SPACE type. The rows' answers are therefore
  `refused Broiler.JavaScript.Runtime.JSException:SyntaxError` and `accepted -`.
- The P entry gives no unclassified row, because P does not move. The dump entry gives none, because the dump is equal.

### c: no row
- **Key form:** `c|<project>|<test>`. A row moves only if a test's outcome multiset moves or its display name changes.
- **Test change:** o2r's one test change (`CompilerTests.cs` L2895-2912) rewrites the bodies of two `[Fact]` methods,
  `Duplicate_Params_Rejected_In_Generators` and `Duplicate_Params_Rejected_In_Async_Functions`.
  - Their names and so their keys are unchanged.
  - They pass at 1a and are predicted to pass at 2 (the strict program is refused at the parse).
  - design-2 4 (RB-1b's correction): no row.
- **No test names a moved message or a deleted symbol.** `git grep` at o2r over the test projects finds:
  - no "Private name is not declared", "Duplicate parameter name not allowed", "IsRestrictedDeclaration",
    "ValidateProgram" or "Invalid declaration in direct eval code";
  - `SyntaxValidation` only in a comment (Issue695Tests.cs:33, S-4).
- **No test has the other changed shapes.** No test has:
  - an indirect eval of a `#name`;
  - an eval in a parameter initialiser declaring a lexical or catch `arguments` (CompilerTests.cs L2011-2014's
    `catch (arguments)` is strict top-level eval code, refused at both);
  - a sloppy duplicate generator or async parameter, beyond the two revised tests.
- **The population is unchanged.** c2-compile-2 built Compiler.Tests, Parser.Tests and Integration.Tests with rc 0,
  0 warnings and 0 errors. At c1a all 7552 rows pass, and the rows are byte-equal to `$REF/c`.
- **Timing:** step c's timing test is under 90a, as at 1a (16.008 s at c1a; commit id 2 is in STEPC_90A_COMMITS).
- **Not measured:** c has no run on o2r yet. The prediction rests on these readings.

### d: seven rows (allow 3-9)
- **vec:** the three predicted moves (ee0097, ee0111, ee0147; 53a).
  - The new answer is `match (divergence no longer holds)|<rendered>`, where rendered equals the expected value in
    `$REF/d/engine-vectors.tsv` L38059, L38077 and L38121.
  - No other vector can move by a message: the vector answer renders an error by its type only (`error: SyntaxError`),
    and no vector script reads `.message` (`git grep`: 0).
  - The vector corpus at o2r has none of these shapes:
    - an indirect eval of a `#name`;
    - an eval in a parameter initialiser (with or without `arguments`);
    - `Function` or `evalScript` inside eval text.
  - The one nested-eval vector is `semantics/scopes/ea0007/0005`, `eval("let x; eval('var x;')")`, SyntaxError at 1a.
    That is a direct eval's own compile (C-D), unchanged in outcome by amendment 3.2. It is predicted SyntaxError at 2
    [reading; vectors are not run at a development check].
- **probe** (bundle, 171): computed from c2-dev2's `probes-bundle/answers.tsv`, normalised and escaped as step d does,
  against `b1/c1a/d/rows.tsv`. Exactly 4 moves: T112, T113, T114 and T117, each equal to allow rows 6-9's new answer.
  c1a-dev1 gives 0 moves. The bundle program is the same (devcmp: program.js EQUAL).
- **snippet** (82, snippets-d-82): c2-dev2 ran the same set as B1_DEV_SNIPPETS through the same `run_snippets`.
  Hashed as step d hashes them (Norm with `<OUT>`, `<TREE>`, `<BUILD>` and `<SUITE>`), 82 of 82 equal `b1/c1a/d/rows.tsv`'s
  `d|snippet` answers, so no move.
- **b1probe** (86): not judged against 1a (L850, L981).
  - c2-dev2's answers equal c1a/d's rows (0 moves).
  - devcheck reads 84 MATCH, 0 DIFF, and 2 EQUAL to `$REF` (105a's two), so there is no manifest or 105a STOP.
- **Not measured:** the vectors are not run until step d. The prediction rests on design-2's scan and on the readings
  above.

### e-eval-neg, e-annexb-neg, e-class-neg: no row
- **Key form:** status only. A message-only move (EA0009 for EE0167 or M1, EA0007 for M2) is an INFO line, never a
  STOP (L883).
- **What could move a status:** the amendment's scans (section 7: m1-m2-114a dfcc91c8, m3-115a 51b003da, the 3.1
  check) find:
  - no subset file reaching a RUN compile;
  - no indirect eval of a `#name`;
  - no lexical or catch `arguments` in a parameter-initialiser eval. The 192 `var arguments` files stay refused,
    EA0007.
  - design-2 4's scans add: 0 duplicate generator or async simple parameters.
- **Records:** c1a's three e rows.tsv are byte-equal to `$REF`'s.
- **Not measured:** prediction only, until the run.

## 4. The eleven rows against load_allow, cell_ok, pair_ok and prev_judge

The two new rows, in 116a's form. They are appended as lines 10 and 11, so that lines 1-9 stay byte-equal to 748a710d
(`cmp` of the first nine lines). The file is LF-ended:

```text
b	b|unclassified|K|J000072|sloppy	refused Broiler.JavaScript.Runtime.JSException:SyntaxError	accepted -	design-2 4.1 step b; 50a; 59a (116a)
b	b|unclassified|K|J001979|sloppy	refused Broiler.JavaScript.Runtime.JSException:SyntaxError	accepted -	design-2 4.1 step b; 50a; 59a (116a)
```

**The form checks (load_allow, L574-603):**
- five tab fields;
- the step `b` is in STEP_LABELS;
- the key starts `b|` (`kind_of('b')`);
- the previous and new answers differ;
- the design reference is not blank;
- `(st, key, prev)` is unique across all eleven.

Result on the re-typed logic: `ALLOW-FORM OK rows=11`. Written exactly as nine bytes of 748a710d plus the two lines
above, the file's sha256 would be ee331cb660a609975da17e982f6b6b01cb7af02fc3a1150c01063bb9af83cfd2. This is
informational only: the session's file is the one listed.

**Lookup:** `prev_judge` looks up `("b", key, esc(f[4]), esc(f[5]))` (L973, L1010). The answers hold no backslash, tab
or CR, so `esc` leaves them unchanged and the lookup meets rows 10 and 11 exactly.

| Allow line | Key | prev = commit 1a's record | prev = `$REF` | new = observed or predicted | admitted against `$REF` |
|---|---|---|---|---|---|
| 1 | a\|K\|J000072\|sloppy | c1a/a/rows.tsv L141 | yes | c2/a/rows.tsv L141 | admit-v13.tsv:2134 |
| 2 | a\|K\|J001979\|sloppy | c1a/a/rows.tsv L3933 | yes | c2/a/rows.tsv L3933 | :2136 |
| 3 | d\|vec\|...ee0097/0001 | c1a/d/rows.tsv (L38389) | yes | predicted from `$REF/d` expected L38059 | :2138 |
| 4 | d\|vec\|...ee0111/0001 | c1a/d (L38407) | yes | `$REF/d` L38077 | :2139 |
| 5 | d\|vec\|...ee0147/0001 | c1a/d (L38451) | yes | `$REF/d` L38121 | :2140 |
| 6 | d\|probe\|T112-EE0167-top | c1a/d (L198) | yes | c2-dev2 answers L113 | :2292 (=MSG) |
| 7 | d\|probe\|T113-EE0167-nested | c1a/d (L199) | yes | c2-dev2 L114 | :2293 |
| 8 | d\|probe\|T114-EE0167-called | c1a/d (L200) | yes | c2-dev2 L115 | :2294 |
| 9 | d\|probe\|T117-EE0167-top | c1a/d (L203) | yes | c2-dev2 L118 | :2297 |
| 10 | b\|unclassified\|K\|J000072\|sloppy | c1a/a/parse-corpus-c.tsv.gz row (fields outcome, type) = first two fields of c1a/a/rows.tsv L141 | yes (`$REF/a` parse corpus) | = c2/b/check-stops.tsv now column | :2135 (`glob:refused*` / `glob:accepted*`) |
| 11 | b\|unclassified\|K\|J001979\|sloppy | as row 10, L3933 | yes | = check-stops now column | :2137 |

Rows 10 and 11's previous answers also equal `b1/c2/b/check-stops.tsv`'s prev column byte for byte.

`ref_ok` for rows 10 and 11 comes from classify-ref-k's admitted NOTE. That loop runs before classify-prev-k, by the
L941 order.

Unused rows give only an INFO line, and only within their own step (L991-994). Each step's rows are all used, so none
is expected.

## 5. The c2r commit-id.txt

Its form is `2 TAB 5999dca4912f16ff1699e121a04c36545a2f4c4d LF`, 43 bytes, byte-equal to `b1/c2/commit-id.txt`
(sha256 a7918f7c...). It needs its own cont-list row at its new path before c2r-a, because HASHCHECK is by path.

How each script reads it:
- run-step L76 reads FID as field 1.
- L82-91 check:
  - HASHCHECK;
  - exactly one non-empty line;
  - field 2 = the commit;
  - `B1_COMMIT_ID=2` = CID;
  - FID = CID;
  - 2 not in NOT_MADE_IDS ("1b 1c").
- Commit id 2 is also listed in each of:
  - MERGE_BEFORE_IDS ("1 1a 2", the 12-08 freeze rule);
  - B1REF_COMMIT_ORDER (step d's 105a list);
  - STEPC_90A_COMMITS.
- The previous commit is `b1/c1a/commit-id.txt` (`1a TAB 153e42e8...`). It equals o2r's parent, so there is no
  docs-only hop. c1a's label map is identity, so the previous folders are `b1/c1a/<step>`.
- commit-candidate:
  - L71-73: HASHCHECK, and field 2 = the candidate;
  - L84-90: each step's env.txt carries `commit id 2 from`, the same A3_PREV and A3_ALLOW sum, and an
    `exit c2r-<step> rc=0` line.

**Allow listing.** The listing proof reads the first `start` line whose `out=` begins with `<abs>/b1/c2r/` (run-step
L165-167). c2's lines (`out=.../b1/c2/a`) do not share that prefix. So the eleven-row file must be in a recorded cont
list by c2r-a's own start, which a listing before the first launch gives.

**Labels.** `c2r-<step>` passes launch-v13.sh L75 and dotnet_tmp. `b1/c2r/<step>` lies under CONFINE_ROOTS (`$S/b1`).
Each step folder must be empty, and its `-35c` sibling must be absent (run-step L41-43). This md sits in `b1/c2r`
itself, not in a step folder.

## 6. Gates outside the allow file (not stops on paper)

- **Warnings against the reference's same step.**
  - c2-compile-2 (JavaScript, Compiler.Tests, Parser.Tests, Integration.Tests): 0 warnings.
  - c2-a and c2-b: WARNINGS new=0.
  - Vectors.Tests (step d) was not in compile-2, but none of its sources is among the 12 paths, and the compiler
    project built clean.
  - c1a: 0 at every step, as `$REF`.
- **Timing test:** 90a as at 1a. Both takings failing stops.
- **Part D** (every closure-suite test passes): c2-b holds.

## 7. Readings recorded (not stops)

1. Step c's population and step d's vectors are not measured on o2r before their runs. The no-move predictions rest
   on the readings in section 3. A move there is the stage's own stop under (xxxii)/(xxxiii), and no row may be added
   after a run is seen.
2. `semantics/scopes/ea0007/0005` (direct eval inside eval code) is the one vector near 114a's subject. It is predicted
   unchanged under amendment 3.2 (C-D) and is unmeasured since 1a. The step-d prediction includes it.
3. The step-b rows depend on part C's two-field form (outcome SPACE type), not on rows.tsv's `outcome|type|message`.
   A row written with `|` would not match at L1010, and c2r-b would stop as c2-b did.

## 8. Q-155-74

Not drafted. No step needs a row beyond the eleven, and every row can be written in a form v13 accepts (section 4).
NEXT_Q stays Q-155-74 for any stop the runs themselves show.
