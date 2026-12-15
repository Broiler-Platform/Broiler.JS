# RB-12 paper check: R3, the docs-only records commit over commit 3b (SJL-15.5 B-1 redo, B1_STAGE=RB-12)

Written 2026-12-15 (paper check, read only; folder `s155/b1/r3/` made at 13:39:21Z by `date -u`, this file written
after it). Nothing was built, run, launched or committed. There was no fetch, no dotnet, no node and no v13 script run.
Git was read-only (`GIT_OPTIONAL_LOCKS=0`; `git show`, `ls-tree`, `diff`, `grep`, `log`, `cat-file`, `rev-parse`),
plus one `git ls-remote origin`. `config-v13.sh` was not opened in any form. This file is the only thing written,
together with its folder. Paths are relative to `sjl-rest2/s155/` unless absolute. `WT` is `/home/user/js-sjl155`.

**Result in one line.** R3's contents are settled by the records, except one point. **R3 over 3b makes the next gated
commit's steps refuse under v13 as it stands:** `docs_hops` lets a step's commit stand over docs-only commits only for
ids `3a 3b` (`DOCS_HOP_IDS`, from 87a's order), and 3c is not one of them. Widening that list is a v13 change. It is not
a records or list entry that v13 is designed to take, so it is **owner-reserved** by this stage's test: **stop_needed:
true** (OP-1; Q-155-94 drafted in section 5). Every other point has a recommendation that the standing ruling can take.

## 0. What was read, and the facts checked

- **Records** `sjl-rest2/common-rules-1118-reconstructed.md` `1c7514c4` (1110 lines). Read: 87a (L924), reading (s)
  and (t) (L68-72; merged 12-06 L53), 59b (merged README, via R2's paper check), 117a-129a (L1044-L1106), rulings
  (xl)-(lxix) (L1015-L1110), carry-forwards (L807-L905). Reading (p) (merged 12-05 dated file L52, quoted in R2's
  paper check 1(d)) owes one `docs/public-api.md` row, for commit 1's `Execute` overload. R1 filed that row.
- **`sjl-rest2/plan.md`**: `3b21a78c` when first read, `5361bcb2` at 13:38Z (107 lines). The session appended L107
  (RB-12's launch) in between; nothing else was compared.
- **`rb11-wf-output.md` `8c0abfac`**, its verifier's next_facts. These are this stage's facts, and each was checked
  below.
- **R2's model**: `rb7-wf-output-paper.md` `01777be6`, `rb7-wf-output.md` `ff94c300` (fix SI-1..SI-5), `b1/r2/*`
  (paper-check-rb7.md, paths, src-sums, mk-tree-r2, pathguard-r2, msgcheck-r2, greps-r2, freeze-r2, docs-hops-r2,
  ff-bundle-r2, r2-id, readonly-checks-r2), and `b1/notes/RB-7-actions.log` lines 1-28.
- **3b's design and dated texts** (each sha256 recomputed and equal): `rb2c/design-3b.md` `b78c9cae` (sections 2, 5,
  11; no R3 or 'records commit after 3b' mention); `rb8/design-3b-amendment-2026-12-15.md` `65d67383` (L79-80, the
  carry-forward table L233-L234); `rb8/carried-items.md` `70fac28f` (CI-25..CI-27, section 3); `rb8/...-correction-1.md`
  `0b6ca328` (L280: SP-30); `rb8b/...-correction-2..4.md` `c3ce5699`, `3480d9ca`, `62aa75db`;
  `rb9b/diagnosis-3b17-2026-12-15.md` `8a17c8e4`; `rb9c/design-3b-remake-r2-2026-12-15.md` `01f9ef09`;
  `rb9c/design-3b-amendment-2026-12-15-129a.md` `bae9fbbd`.
  - **126a's dated text:** 126a has no dated text of its own. It is quoted whole, byte for byte, in the 129a text
    (`bae9fbbd`, "For 3b-17, the owner's answer 126a ... quoted byte for byte from the same file, line 1094"). The remake
    text (`01f9ef09` L4) is written under it.
- **v13**: README (R-26 L505-507), `spec-v13.md` 1.2 item 8 (L283-L295), 5.8 (L1107), N-23 (L1541); `lib-v13.sh`
  `docs_hops` (L286-L323), `freeze_at` (L261-); `greps-v13.sh` (whole); `mk-tree-v13.py` docstring. merge-v13.sh is not
  used by R3.
- **Facts checked (read-only, 13:34:53Z-13:38:41Z by `date -u`):**
  - `ls-remote`: the backup branch is `70a532a48cede385ec3e4ee31c70fd3e0d3cdb76` and main is `18345e2b`. No ref name
    contains `sjl-15` (count 0). 70a532a4 is in the local store (`cat-file -t` gives commit), so `backup-v13.sh` L74
    would take no fetch.
  - WT: HEAD = `sjl-15-5` = `541ebb420a0f28a27d2f58e04be6d204b8badc87`, and `status --porcelain --ignored` gives 0
    lines. Its first parents are 52425115 (R2), 5f29310f (3a) and c1874347 (R1).
  - `git diff --name-status 52425115 541ebb42` gives 6 M, all under `Broiler.JS/Broiler.JavaScript.Compiler/`
    (`DirectEvalSupport.cs`, `Expressions/FastCompiler.VisitCallExpression.cs`, `Expressions/FastCompiler.VisitIdentifier.cs`,
    `FastCompiler.cs`, `Syntax/FastCompiler.ModelFacts.cs`, `Syntax/FastCompiler.Resolutions.cs`). +856/-30 lines.
  - At 541ebb42, `docs/evidence/sjl-15-001/README.md` is blob `a380ae70` (1554 lines, LF, no CR) and
    `docs/public-api.md` is blob `f05085ab` (934 lines). These are the same blobs as at R2.
  - Sums: bundle `b1/bundle/sjl-15-5.bundle` `d5511774`; cont list `05c090a1` (1273 lines); trailers.txt `46abfaae`;
    admit-v13.tsv `50e926de`; v13 MANIFEST `e014fa8d`; `running-stages.txt` `7469613c` ('none 2026-12-15T13:17:33Z');
    `b1/logs-v13/gated.txt` 'none 2026-12-15T13:11:49Z'; `b1/notes/plan.md` `0e4f5bc8`; RB-11-actions.log `7ffaeb55`;
    RB-11-report.md `51c222e2`. broiler.js HEAD is `18345e2b`.
  - **Every 3b text is on the backup branch's history.** The first-parent commit that added each one holds it at the
    same sha256: design-3b (`sjl155-records/rb2c/`) fb94d356; the amendment, correction-1, carried-items,
    corrections 2-4 and `b1/c3b/expected-snippets-3b-dev.tsv` (`43e835d5`) a9702d1b; the diagnosis, the remake text and
    the r2 expected draft (`78f9d816`) 1dc565db; the 129a text 33847220.

## 1. R3's contents

R3 changes two paths, both docs: `docs/evidence/sjl-15-001/README.md` and `docs/public-api.md` (the second only if OP-4's
row is taken, which is recommended). No dated text is filed (1(e)). Placement comes from (lviii), the design-3b
amendment L233 (carry-forward 7), CI-26/CI-27, ruling (lix) (SP-30 as recommended) and (lxix)'s 'Next'.

### 1(a) The README note recording commit 3b

- **Source.**
  - (lxix): "README note for commit 3b naming 126a and 129a".
  - rb11 next_facts: "a README note for commit 3b naming answers 126a (3b-17, the known wrong answer R-3b-13, away) and
    129a (the 4-row allow file and admit rows L2333-2336)".
  - What 3b does: design-3b 2 (rows), 5 (residuals) and 11 (message); commit 3b's own message (= message-3b.txt
    `7e558367`); the amendment 4.3; the remake text items 1-2.
  - The place and form are R2's note: one `###` section appended after R2's section (README L1511-L1554 at 541ebb42),
    after one blank line, dated "noted 2026-12-15" (3b was made 2026-12-15, commit-candidate in RB-11).
- **Constraints (greps-v13 over the added lines, msgcheck's patterns).** The note may contain no `.cs:N`, no
  `R-<n><x>-<n>` residual name (so R-3b-13 and R-3b-12 are described, never named), no `b1/`, no `c-35c`, no
  `e-*-neg`, no `dev-*`, no scratch path and no model identifier. Snippet names such as `3b-17` hit no pattern.
  Code is cited as "`<file>`, line N" or by its member name.
- **Code names, each verified at 541ebb42 by `git grep -w`:**
  - `MapResolutions` (`Syntax/FastCompiler.Resolutions.cs` L138), `NameReferenceOf` (L210);
  - `IsScriptAnnexBAliasName` (`Syntax/FastCompiler.ModelFacts.cs` L355);
  - `TryGetStorageByKind` (L317), `IsHostArgumentName` (L331), `GlobalAnswerHasStorage` (L336) and
    `TryGetStaticIdentifierVariable` (L298), all in `Expressions/FastCompiler.VisitIdentifier.cs`;
  - `DirectEvalSupport.InheritedArgumentsPlan` (`DirectEvalSupport.cs` L98) and `ResolveInheritedArguments` (L175);
  - `InheritedArgumentsPlanWithCount` (`VisitCallExpression.cs` L793); `MaterializeArgumentsBinding` (VisitIdentifier
    L617; called for a plan at VisitCallExpression L160); `EvalArgumentsWriteScan` (`FastCompiler.cs` L1018);
  - `CollectDirectEvalParameterBindings` (`Declarations/FastCompiler.CreateFunction.cs` L965) and
    `TryGetNestedDirectEvalText` (`DirectEvalSupport.cs` L574).
  - **Not in the code:** the design's `BuildInheritedArgumentsPlan` (design-3b 3.4; amendment 4.3) has 0 hits at
    541ebb42. The code's member is `InheritedArgumentsPlanWithCount`, and the note must not name the design's word
    (OP-6). `EvalOptions` is deleted (0 hits), as amendment 4.2 directs.
- **The model's members cited** (all read in `FastCompiler.Resolutions.cs` at 541ebb42): `model.Resolve` (L145),
  `resolution.Kind`, `.Fallback`, `.DynamicScopes`, `ResolutionKind.Static/Dynamic/Global/Inherited`,
  `ScopeKind.With`, `model.AnnexBAlias` (L313).
- **Owner texts quoted** byte for byte: records L1094 (126a) and L1106 (129a), from the opening quote mark of the chosen
  option to the end of the line. They are equal to the 129a text's quotes.
- **Draft (exact words; OP-2).** The implementer re-wraps at 120 columns, with every line at most 120 characters, as
  R2's section is wrapped. The checks join lines, so the wrap is free. Items marked † are beyond (lxix)'s minimum,
  and OP-2 covers them.

  ```markdown
  ### SJL-15.5's commit 3b: its cut-over record (noted 2026-12-15)

  Filed by SJL-15.5's records commit over its commit 3b, on the work package's branch `sjl-15-5`. Commit 3b is the second
  of the consecutive commits that the session's reading (s) of 2026-12-06 lets commit 3 be made as, "one row family each",
  and the last of the order the owner's answer 87a of 2026-12-11 gives ("commit 2 with merge and R1, 3a, R2, 3b"). This
  note is its cut-over record.

  **What 3b takes.** The rows the note above on commit 3a leaves to it: row RS1's `GetVariable` half, the rest of row RS2
  (its `With` entries) and row RS3. Every identifier reference's answer from the semantic model (`Resolve`: its kind, its
  fallback's kind and its dynamic scopes) is kept by the reference's offset, read once per compile by commit 3a's walk of
  the library's typed tree, and chooses the reference's lowering; the storage stays the lowering's. A static answer reads
  the binding the compiler's scope walk finds, as before. An answer with a `With` entry takes the with lookup; a direct
  eval whose callee's answer has a `With` entry calls an eval that the with object supplies with that object as `this`,
  and eval code's `arguments` then consults the with objects inside the function that owns `arguments` before that
  function's `arguments`. A global answer takes the run-time global lookup, except a name the compiler holds the binding
  of: a host's argument name (a CommonJS module's `require`, `module` and `exports`) and a Script's Annex B alias that the
  model lists, which keeps its global property binding (answer 83a's model read). `undefined` is folded only for a global
  answer without such a binding, and in eval code as before. The eval shadow takes the model's answer for every name but
  `arguments`. The compiler reads the model as answer 74a orders ("Read Resolve via compiler walk"), inside
  `Broiler.JS/Broiler.JavaScript.Compiler/` only: the answers are kept by `MapResolutions` and found by `NameReferenceOf`
  (`Syntax/FastCompiler.Resolutions.cs`), the Script's alias names are read by `IsScriptAnnexBAliasName`
  (`Syntax/FastCompiler.ModelFacts.cs`), the lowering is chosen by `TryGetStorageByKind` and `GlobalAnswerHasStorage`
  (`Expressions/FastCompiler.VisitIdentifier.cs`), and the with objects for eval code's `arguments` are kept by
  `DirectEvalSupport.InheritedArgumentsPlan` and read by `DirectEvalSupport.ResolveInheritedArguments`. No member is added
  to the model, and the library commit stays `159fd811`. `docs/public-api.md` gains, in this commit, a row for the public
  members 3b adds to the compiler's `DirectEvalSupport`.

  † **How it was made.** Its design of 2026-12-11 was reconciled with the code after commit 3a by an amendment of
  2026-12-15 and four corrections of it, and the candidate that was committed was remade once, by a text of the same day,
  after its first development check: a direct eval's operands are kept in their order where a generator's or an async
  function's rewrite would move them past the store of the with objects, and the function that owns `arguments` makes its
  binding wherever such a store is compiled.

  **Its admitted moves.** At its step d, 4 of the redo's own snippets moved against commit 3a and the reference. 3 moved
  toward the specification's answer, as 3b's reviewed design predicted: 3b-02 (`false:undefined` to `true:fn`), 3b-08
  (`undefined` to `number`) and 3b-14 (`object` to `number`). 1 moved away from it: 3b-17, a Script block function that
  the parser bridge gives a global alias and the model does not, then a global-level direct eval, prints `function:2` at
  the reference, at commit 3a and in the specification's answer, and ends at 3b in the TypeError "undefined is not a
  function" (exit 1), the outcome of the design's own route. The owner's answer 126a of 2026-12-15 chose: "Model only,
  admit (Recommended)" - Keep the design. Step d then stops on 8 lines (3b-02, 3b-08, 3b-14, 3b-17), and 3b-17's
  TypeError is admitted as a second known wrong answer (an exception exit). No gated test reaches the shape. The owner's
  answer 129a of 2026-12-15 chose: "Admit four, retake (Recommended)" - Write a dated admission text and add all four rows
  to the admit list (new list hash, reviewed self-test). Then retake all seven steps in a new commit folder (~2.9 h); the
  e steps are seen for the first time there. 3b-17 becomes the second admitted known wrong answer. The dated text under
  answer 129a admitted the 4 at exactly their observed outputs; 3b's seven gated steps were then taken again, each was
  clean, its e steps equal to commit 3a's and the reference's, and commit 3b was made. 3b-17's answer, like the 6 away
  answers under answer 125a, remains for a later commit or for engine work, as answer 77a directs.

  **What 3b leaves.** The engine's global variable mirror, which can hold an alias's earlier value after a global-level
  direct eval (its origin open, answer 127a); the global answers of a block function that the parser bridge gives a
  global alias and the model does not (3b-17 above); row RS1's `TryResolveBinding` half, for a later commit of the
  series; and, as the note above on commit 3a says, row AB1's other aliases, FF3's materialisation of `arguments` and
  NE1.

  **A gap read again.** The session's reading (t) of 2026-12-06 carried "the parameterBindings gap ("arguments" left out
  of FDI's parameterBindings)" to the work package's records. Read at commit 3b: the compiler's list of a function's
  parameter bindings for its direct evals (`CollectDirectEvalParameterBindings`,
  `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateFunction.cs`, lines 965 to 994) holds
  `arguments` only when a non-arrow function's body hoists or lexically declares that name, never for the function's own
  `arguments` object. Since commit 2 no compiler check reads `arguments` from that list: at run time it is read only for
  the name `eval` (`TryGetNestedDirectEvalText`, `Broiler.JS/Broiler.JavaScript.Compiler/DirectEvalSupport.cs`, lines 589
  to 592). The shape the gap concerned, a direct eval in a sloppy function's parameter initialiser that declares
  `var arguments`, is refused by the library as a SyntaxError against the caller's records (answers 114a and 115a).
  Commit 3b changes no capture of parameter bindings. The gap is recorded here; the list goes with the later commit of
  the series that changes `Execute`'s parameters.

  **The texts behind it.** The redo's design of commit 3b (2026-12-11), its amendment of 2026-12-15 with corrections 1 to
  4, the diagnosis of snippet 3b-17, the remake text and the development expected file (all of 2026-12-15), and the dated
  text under answer 129a, which quotes answers 126a and 129a whole, name no filing in this bundle. They stay on the backup
  branch `claude/busy-lamport-m3yprr-sjl155-backup`, as the notes above say of the texts of commits 1 to 3a. The
  admission texts under answers 125a and 129a go with the redo's admission files to a later records commit.

  **Corrected in place by this commit** (the records commit after commit 3a is not changed). In the note above on commit
  3a: the parenthesis "(under answers 117a, 121a to 124a, with its development expected file)" reads "(under the
  session's ruling of 2026-12-14 and answers 117a to 124a, with its development expected file, and the session's SI-2
  mapping and paper corrections)", and "the dated text of 2026-12-14 under answer 125a" reads "the dated text of
  2026-12-14 under answer 125a, with its correction", because the texts behind 3a include texts of the session's and a
  correction of 125a's text; "admitted all 29 at their observed outputs, which is the first admission of known wrong
  answers" reads "admitted all 29 at their observed outputs; its admission of the 6 away is the first admission of known
  wrong answers", because only the 6 away are known wrong answers; and one sentence is added at the end of its paragraph
  "What 3a takes", naming the row that commit gave `docs/public-api.md`, which the note did not name. Nothing here is a
  run of the rule; every clause is unmet, and none of it is accepted.
  ```

- **The draft's own checks (paper):**
  - 126a and 129a are quoted from records L1094 and L1106. 87a is quoted from L924. Reading (s)'s "one row family each"
    is from merged 12-06 L53, and reading (t)'s words are from the same line. 74a's "Read Resolve via compiler walk" is
    as R2 quoted it.
  - The 4 moves and their answers match the 129a text's section 1 and rb11's verifier (d rows `a768671a`; e steps equal
    to 3a and `$REF`).
  - "What 3b takes" follows design-3b 2 and commit 3b's message. "What 3b leaves" follows the message's "Left as they
    are" (its update/delete clause was dropped after RB-8 found R-3b-8's premise wrong, so the note leaves it out too)
    and design-3b 2's Left list.
  - The 6 away under 125a are R2's (3a-15, -18, -24, -25, -27, -37; the 129a text, section 1).
  - Labels: the draft holds no `b1/`, `R-<n><x>-<n>`, `c-35c`, `e-...-neg`, `dev-` or scratch path, and no `.cs:` form.
    The implementer runs greps-v13 on the made R3 to confirm.
- **Check after R3 is made** (R2's readonly-checks form):
  - `git show <R3>:docs/evidence/sjl-15-001/README.md`: lines 1-1522 equal 541ebb42's.
  - The rest of the file is 541ebb42's L1511-L1554 with only 1(b)'s three changes, then one blank line and this
    section. Compare after joining each paragraph's lines.
  - Its tail is `cmp`-equal to the listed source.
  - Each quoted owner text is `grep -F` equal to its records line once its lines are joined.

### 1(b) (lviii)'s corrections to R2's note: SI-1, SI-2, SI-5 (SI-3: no change)

- **Source, (lviii) verbatim** (records L1081): "the next records commit after 3b corrects, by a quoted in-place
  correction recorded in its note, (1) the 'texts behind it' parenthetical to '(under the session's ruling of 2026-12-14
  and answers 117a to 124a, with its development expected file, and the session's SI-2 mapping and paper corrections)'
  and 'the dated text of 2026-12-14 under answer 125a, with its correction'; (2) the admission sentence to 'admitted all
  29 at their observed outputs; its admission of the 6 away is the first admission of known wrong answers'; (5) adds one
  sentence naming R2's 2026-12-15 FastFunctionScope row. ... SI-3: no change now; a later edit of the row reads 'public,
  as the type's other scope members are (CreateEvalShadow among them)'."
- **Target.** `docs/evidence/sjl-15-001/README.md`, R2's section at 541ebb42. It is changed in place, as R2 split R1's
  L1508, and the change is recorded once in R3's note ("Corrected in place", 1(a)). R2's own "Corrected in place"
  paragraph (L1549-L1554) is not edited.
- **SI-1** (paragraph L1544-L1547). In the joined paragraph, replace `(under answers 117a, 121a to 124a, with its
  development expected file)` (it occurs once) with (lviii)'s words. Replace `the dated text of 2026-12-14 under answer
  125a` (once) with `the dated text of 2026-12-14 under answer 125a, with its correction`, **followed by a comma** that
  closes the inserted clause (OP-3). Then re-wrap from L1544 at 120 columns. The paragraph becomes 5 lines:

  ```text
  **The texts behind it.** The redo's design of commit 3a, its amendments and records of 2026-12-14 (under the session's
  ruling of 2026-12-14 and answers 117a to 124a, with its development expected file, and the session's SI-2 mapping and
  paper corrections) and the dated text of 2026-12-14 under answer 125a, with its correction, name no filing in this
  bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as the note above says of the later
  texts of commits 1 to 2.
  ```

- **SI-2** (paragraph L1539-L1542; L1539 is unchanged). Replace `admitted all 29 at their observed outputs, which is the
  first admission of known wrong answers` (once) with (lviii)'s words, keeping ", and 3a's gated steps were then taken
  again." Re-wrap from L1540; L1540-L1542 become 4 lines:

  ```text
  toward the specification's answer and 6 away from it. The owner's answer 125a of 2026-12-14 admitted all 29 at their
  observed outputs; its admission of the 6 away is the first admission of known wrong answers, and 3a's gated steps were
  then taken again. The answers that are known to be wrong remain for commit 3b or later engine work, as answer 77a
  directs.
  ```

- **SI-5** (paragraph L1518-L1523; L1518-L1522 are unchanged). One sentence is appended to "What 3a takes". (lviii)
  fixes its content but not its words (OP-3):

  ```text
  block function named `arguments` (K14 of the predeclared list) gets a binding of its own. The records commit after
  commit 3a also gave `docs/public-api.md` a section of 2026-12-15 with one row, for the two public members 3a adds to the
  compiler's `FastFunctionScope` (`CreatedArguments` and `CreateCreatedArguments`).
  ```

  The sentence names R2's row and section (public-api L102-L106 at 541ebb42) and both members exactly as the row does.
- **SI-3.** There is no change to R2's FastFunctionScope row (public-api L106). R3's public-api change (1(d)) does not
  touch that row or its section.
- **The three re-wraps were computed** by a `python3 -I -B` stdin script over `git show 541ebb42:...README.md`, printing
  only. They add 4 lines (L1523 becomes 3 lines, L1540-L1542 become 4, L1544-L1547 become 5), so the corrected R2
  section ends at L1558, a blank line follows, and R3's section starts at L1560.
- **Check.** `git diff -U0 541ebb42 <R3> -- docs/evidence/sjl-15-001/README.md` shows hunks only at L1523, L1540-L1542 and
  L1544-L1547, plus the appended section. For each changed paragraph, the joined new text equals the joined old text
  with exactly the replacements above (a `python3 -I -B` read, printing only).

### 1(c) Carry-forward 7's `parameterBindings` part, and every other carried item

- **Source.**
  - The amendment L233: "Carry-forward 7 (parameterBindings part) | `CreateFunction.cs` L965-994; `DirectEvalSupport.cs`
    L467-470 | the records commit after 3b records the reading and discharges 7's part, beside (lviii)'s corrections |
    3b changes no capture of parameter bindings".
  - CI-26's recommendation (three findings) and correction-1's SP-30. (lix) took SP-28..SP-30 as recommended.
- **The reading, checked at 541ebb42:**
  - `CollectDirectEvalParameterBindings` is at `Declarations/FastCompiler.CreateFunction.cs` **L965-L994**, unchanged
    by 3b (`git diff --quiet 52425115 541ebb42` on the file gives rc 0). It adds the parameter names, then `arguments` and
    `eval` only when a non-arrow body hoists them (L974-L982) or declares them lexically (L984-L991). The function's
    implicit `arguments` is never added.
  - **The amendment's `DirectEvalSupport.cs` L467-470 is R2's line number, not 541ebb42's.** 3b added 122 lines above
    it. At 541ebb42 the same four lines (`BindsEvalName(lexicalBindings)` to `BindsEvalName(catchParameterNames)`, text
    byte-equal) are **L589-L592** in `TryGetNestedDirectEvalText` (L574), with `BindsEvalName(parameterBindings)` at
    L591. `BindsEvalName(string[])` (L658-L659) tests only `"eval"`. The brief's "L467-470 at 541ebb42" is a stale
    anchor (OP-5).
  - The list's other readers at 541ebb42: CreateFunction L287, L367-L380 (set on the scope);
    `CaptureDirectEvalParameterBindings` VisitCallExpression L951-L962 (R2's L747-L758) and its call at L165 (R2's L115);
    `Execute`'s three overloads (L211, L221, L233) pass it on to L296 only.
  - **3b changes no capture of parameter bindings (CI-26).** The only +/- lines of `git diff 52425115 541ebb42` that hold
    "parameterbinding" (case-insensitive) are the two forms of the `Execute` call in VisitCallExpression, and they differ
    only in the last argument: `BExpression.Constant(directEvalEntry.InheritedContext)` becomes
    `inheritedContextArgument`. The `parameterBindings` argument is unchanged.
  - The library refusal (100a's probe, EA0007, 114a/115a) is [records], as CI-26 reads it. It was not re-run here.
- **Where it goes.** R3's README note, the paragraph "A gap read again" (1(a)). It is cited by member name with "lines N
  to M" at 541ebb42, never `.cs:N`. Writing it discharges carry-forward 7's `parameterBindings` part. The rest of 7
  ("remaining parts n+2a, commit 5", records L866) stays open.
- **Other carried items given to "the records commit after 3b".** Only (lviii)'s three corrections and carry-forward 7's
  part (carried-items section 3, "records commit after 3b | CI-26 ... beside (lviii)'s three corrections"; amendment
  L80, L233). No re-plan row names R3: `b1-replan-draft.md` `2bdb3038` L44 and L192-L194 stop at R2, and L47 leaves 3c
  and later unplanned. Searched with `grep` for `R3`, `records commit` and `after 3b`.
- **Not given here; they stay open:**
  - carry-forward 7's other parts (n+2a, commit 5);
  - 10, 13 and 18 (R2 parts) and 29: "unchanged by 3b; texts lost; not dischargeable" (correction-2, ruled in (lix));
  - 35 / CI-27: admission files at n+2b, with 125a's text and now the 129a text (SP-30);
  - 1-2, 4-6, 8-9, 11-12, 14-28, 30-34, 36-42: open, as the rebuild index has them;
  - 31 (O-4, O-6, O-7 for n+2b) and 33 (`TryResolveBinding` to 3g);
  - 41 (`A3_PREV` for 3c: now `b1/c3b-r`, label map `ec12c563`, a fact for 3c, not for R3);
  - CI-1/CI-2 (114a-M4 and SI-4: the first 3x commit whose rows read the parse goal, not 3b);
  - CI-3..CI-16, CI-21, CI-23, CI-25 (later 3x, engine or cleanup);
  - (lxviii)(2)'s deferred v13 nits (the next v13 change made for another cause; see OP-1).

### 1(d) A public-api row for 3b? (reading (p); the six paths against the public surface)

- **Reading (p) owes no row for 3b.** It owes one row, for commit 1's `Execute` overload, and R1 filed it.
- **The six paths against the public surface.** The +/- lines of `git diff 52425115 541ebb42` that hold `public` or
  `protected`:
  - **In the public static class `DirectEvalSupport` (`DirectEvalSupport.cs` L17, assembly `Broiler.JavaScript.Compiler`):**
    - a new public nested type `public sealed class InheritedArgumentsPlan` (L98; its constructor and `WithObjects` are
      `internal`);
    - five new public static methods: `StoreInheritedArgumentsPlan(int)` (L121),
      `PassOnInheritedArgumentsPlan(InheritedArgumentsPlan)` (L141), `TakeProgramArgumentsPlan()` (L144),
      `ClearProgramArgumentsPlan()` (L156) and `ResolveInheritedArguments(InheritedArgumentsPlan, bool)` (L175).
  - **Everything else is not public:**
    - the `protected override` methods are in `private sealed class EvalArgumentsWriteScan : AstReduce` (FastCompiler.cs
      L1018);
    - `internal enum NameReferenceKind` and `internal readonly record struct NameReference`;
    - private members of `public partial class FastCompiler`;
    - `TakeStoredInheritedArgumentsPlan` is private.
  - No public signature changes or goes: no removed line holds `public`, and `Execute`'s three signatures are text-equal
    (A-12). `EvalOptions`, which is deleted, was `private static`.
- **Why the members are public.** The compiler finds them by `typeof(DirectEvalSupport).GetMethod(nameof(...))` with no
  binding flags, which finds public members only:
  - VisitCallExpression L771-L777;
  - VisitIdentifier L275-L277;
  - FastCompiler.cs L989-L995.

  The compiled code calls them, and `typeof(DirectEvalSupport.InheritedArgumentsPlan)` types the eval program's prologue
  local (FastCompiler.cs L290-L291). Nothing outside the compiler names them (`git grep` over `Broiler.JS` at 541ebb42).
  The design texts say nothing of their visibility or of a public-api record.
- **The model is R2's FastFunctionScope row** ((lvii) OP-5). public-api L934 asks for a row ("When adding or changing a
  public type, update this file"). `DirectEvalSupport`'s public members are listed in the file three times already (L117,
  L143, L370).
- **Recommended (OP-4):** one row in a new short section, placed newest-first **ahead of** R2's 2026-12-15 section
  (insert before L102; 6 lines; the file becomes 940 lines). Exact text:

  ```markdown
  ## Public API changes, 2026-12-15 (commit 3b's direct-eval members, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

  | Member | Assembly | Disposition | What it does now |
  | --- | --- | --- | --- |
  | `DirectEvalSupport.InheritedArgumentsPlan` (a nested class whose constructor and members are internal), and `DirectEvalSupport.StoreInheritedArgumentsPlan(int)`, `PassOnInheritedArgumentsPlan(DirectEvalSupport.InheritedArgumentsPlan)`, `TakeProgramArgumentsPlan()`, `ClearProgramArgumentsPlan()` and `ResolveInheritedArguments(DirectEvalSupport.InheritedArgumentsPlan, bool)` | `Compiler` | added | The compiler emits calls to them for commit 3b's row RS2: a direct eval whose callee's answer has a `with` entry stores the with objects that lie inside the function owning `arguments`, the eval program takes them (or clears them, when it writes or binds `arguments` itself), and its `arguments` consults them before that function's `arguments`. They are public because the compiler finds them by `GetMethod` with no binding flags, as it finds `Execute`; nothing outside the compiler calls them. No existing member changes |
  ```

  It is read against `DirectEvalSupport.cs` L92-L182 at 541ebb42 before it is listed. With it, R3 changes 2 paths.
- **Check.** `git show <R3>:docs/public-api.md | grep -n '^## Public API changes'` lists 3b's 2026-12-15 section, then
  3a's 2026-12-15 section, then 2026-12-14. The file equals 541ebb42's with the 6 lines inserted (a `diff` of the two
  files shows one hunk of 6 added lines). L106 (3a's row) is byte-equal (SI-3).

### 1(e) The 3b dated texts: filed in docs or not (R2's rule)

- **R2's rule** ((xlvii)(3)/(4); R2 OP-7, (lvii)). A dated text is filed in the bundle, byte-identical at the target its
  text names, only when a text names that filing. Otherwise "the README note may name them" and they stay on the backup
  branch.
- **Applied.** None of 3b's texts names a filing in the bundle. `grep -i -E 'records commit|\bR3\b|filed|filing|
  docs/evidence|sjl-15-001|bundle|public-api|README|n\+2b|after 3b'` over all nine finds only these:
  - internal uses, and "bundle" as the probes bundle;
  - the placement lines: carried-items L46, L555, L573 and correction-1 L280. These send carry-forward 7's reading to
    R3 and **put "a 3b dated admission text" with carry-forward 35 at n+2b**: "*Not taken:* filing it in the records
    commit after 3b. By (xlvii)(3)/(4), a text is filed only when it names a filing" (CI-27; SP-30, (lix)).

  | Text | sha256 | Filed in R3? | Where it stays |
  |---|---|---|---|
  | design-3b (rb2c) | `b78c9cae66c95b20aaf242306acf2fb1e99918cf04015fa9f412b9629bbe4528` | no | backup history fb94d356 |
  | amendment 2026-12-15 (rb8) | `65d67383c72a666d643536bd4fc5298c5b7ab28b881ac15c9f97e5701f2604bd` | no | a9702d1b |
  | correction-1 (rb8) | `0b6ca328fdb907e401b03b583655ba8a8fc5274314f3da2072d520f19ef03ccc` | no | a9702d1b |
  | corrections 2, 3, 4 (rb8b) | `c3ce5699...`, `3480d9ca...`, `62aa75db...` | no | a9702d1b |
  | diagnosis 3b-17 (rb9b) | `8a17c8e4bf83ac3e154b0ae94dd5f43edf185b6d4d0006b0fbc7b3edfe5bef8c` | no | 1dc565db |
  | remake r2 (rb9c) | `01f9ef092e63c653ce32eb8ceb3c9e3f3998928fc3fb531330e9a749f05fb9eb` | no | 1dc565db |
  | 126a's text | none of its own; quoted whole in the 129a text | - | - |
  | 129a's text (rb9c) | `bae9fbbd...` (full sum in rb9c/MANIFEST) | no; goes with carry-forward 35 at n+2b | 33847220 |
  | expected file (`b1/c3b/expected-snippets-3b-dev.tsv`, the one c3b-dev1 and c3b-dev2 ran) | `43e835d5...` | no | a9702d1b |

  The r2 draft expected file `78f9d816` was not used by a check (c3b-dev2 ran 43e835d5 unchanged, (lxiv)), so it is not a
  3b expected file.
- **Result.** By R2's rule, no 3b text is filed in R3. R3's note names them, and they stay on the backup branch. Filing
  them would also bring greps label hits, since the texts hold `b1/...` paths and `R-3b-n` names.

## 2. R3's message

- **Where it is fixed: nowhere.**
  - design-3b 11 is commit 3b's own message, used as message-3b.txt `7e558367`.
  - (lviii), CI-26 and the amendment L233 fix contents, not a message.
  - design-3b has no records-commit section.

  The model is R2's message: the subject "SJL-15: SJL-15.5's records after ...", then "Records only.", what the bundle and
  public-api gain, the in-place corrections, one blank line, and trailers.txt's two lines (OP-7).
- **Exact text** (the body below; then, at commit time, `cat` of `b1/notes/trailers.txt` `46abfaae` after one blank line,
  the whole file `cmp`-equal to message-r3.txt):

  ```text
  SJL-15: SJL-15.5's records after commit 3b: its cut-over record, three corrections in place

  Records only. Bundle sjl-15-001's README records SJL-15.5's commit 3b: the rows it takes
  (row RS1's GetVariable half, the rest of row RS2 and row RS3) and those it leaves to later
  commits; the four step-d moves the owner's answers 126a and 129a admitted at their
  observed outputs, three toward the specification's answer and one away from it, a known
  wrong answer; and the parameter-bindings gap the session's reading (t) carried to the
  records, read again at 3b. docs/public-api.md gains a row for the public members commit
  3b adds to the compiler's DirectEvalSupport. The records commit after commit 3a is
  corrected in place, that commit itself unchanged: its note names the texts behind 3a in
  full, says that the first admission of known wrong answers is that of 125a's 6 away
  answers, and names that commit's own public-api row.

  <trailers.txt line 1, verbatim>
  <trailers.txt line 2, verbatim>
  ```

  If OP-4's row is not taken, drop the sentence "docs/public-api.md gains ... DirectEvalSupport."
- **Check.**
  - `msgcheck-v13.sh` passes (1)-(5) with "INFO labels: none".
  - The body holds no `b1/`, no `.cs:N`, no scratch path, no `R-<n><x>-<n>` and no model identifier. The only model
    family name in the file is the trailer line.

## 3. R3's procedure (R2's route, RB-7 log L1-L28 and b1/r2, under RB-12's rules)

Every by-hand v13 call follows the brief's rules:

- the pair `bash <abs>/lib-v13.sh v13c <abs>/lib-v13.sh && bash <abs>/lib-v13.sh v13c <abs>/<script>` in the same shell,
  immediately before;
- lib twice before a lib function, and `lib, procs-v13.py, lib` before `live`;
- `export B1_LIST_SHA256=91cb181a160a7879926caf4643602680221507c2c7d00db8de0df46329f1f672` in every such shell;
- no read of config-v13.sh, and no lib function inside a log line's `$(...)`;
- stamps from `date -u` or `stat` in the same call, and a PREDICTION or READING line in an earlier second than what it
  reads, naming its actions-v13.log lines;
- redirects only to paths under sjl-rest2: no `/dev/null`, `/dev/stdout`, `2>&1`-to-terminal tricks or process
  substitution;
- comparisons by `cmp -s`, `diff -q` or a pipe.

1. **Re-entry.**
   - The v13 list (`sha256sum -c`) is 91cb181a and MANIFEST e014fa8d. HASHCHECK the cont list, then cont-check
     05c090a1 (1143).
   - `live` is empty, and gated.txt reads 'none 2026-12-15T13:11:49Z'.
   - WT is on sjl-15-5 = 541ebb42, clean; main = 18345e2b.
   - ls-remote: backup 70a532a4 (local), no `sjl-15` ref.
   - **S-7 first:** copy running-stages.txt (`7469613c`) to `b1/r3/read/` (mode 0444), then rewrite it.
2. **First cont batch** ((lxix)(2)):
   - RB-11-actions.log `7ffaeb55` and RB-11-report.md `51c222e2` as they stand;
   - a dated copy of `b1/notes/plan.md` (`0e4f5bc8` or as found);
   - copies of `sjl-rest2/plan.md` (`5361bcb2` now) and of the records file (`1c7514c4` or later);
   - the S-7 copy;
   - `rb11-wf-output.md` `8c0abfac` (cont-listed, out of backups);
   - this paper check.

   rb11's next_facts also name actions-v13.log `a097f915` (L9375-L9380). It is listed if the brief wants it.
3. **Sources under b1/r3** (0444 read copies under `b1/r3/read/`):
   - `README-sjl-15-001-541ebb42.md` (blob a380ae70, 1554 lines) and `public-api-541ebb42.md` (blob f05085ab, 934
     lines);
   - then `b1/r3/src/docs/evidence/sjl-15-001/README.md` (1(b)'s three changes, then 1(a)'s section) and
     `b1/r3/src/docs/public-api.md` (1(d)'s 6 lines), each made by one `python3 -I -B` from stdin with asserts on every
     `old` string (each occurs once), writing only under b1/r3;
   - `paths.txt` (the 2 paths), `deleted.txt` (empty), `src-sums.txt`, `message-r3.txt` (section 2 plus the trailers by
     `cat`, `cmp`-checked);
   - one cont batch listing them all before mk-tree.
4. **mk-tree.** First `sha256sum -c src-sums.txt` in b1/r3/src. Then the pair lib+mk-tree-v13.py, lib, and
   `bash lib-v13.sh clean-env - python3 -I mk-tree-v13.py --repo /home/user/js-sjl155 --parent
   541ebb420a0f28a27d2f58e04be6d204b8badc87 --src <abs>/b1/r3/src --sums <abs>/b1/r3/src-sums.txt --paths
   <abs>/b1/r3/paths.txt --deleted <abs>/b1/r3/deleted.txt --message <abs>/b1/r3/message-r3.txt`, with stdout to
   `b1/r3/mk-tree-r3.txt`. Predicted: rc 0, "mk-tree-v13.py: 2 OK" on stderr, then "<R3> <tree>". R3 has one parent,
   541ebb42; it is index-free and HEAD stays 541ebb42.
5. **Guards**, each after its pair:
   - `pathguard-v13.sh WT 541ebb42… <R3> paths.txt deleted.txt --folder docs/ --allow-prefix docs/`, predicted "2
     changed, 2 declared (incl. 0 deleted)" rc 0;
   - `msgcheck-v13.sh message-r3.txt` rc 0;
   - `greps-v13.sh WT 541ebb42… <R3>`, predicted rc 0 with all five "none". The added lines are 1(a)-(d)'s. The comment
     lines are 3b's, which gave greps rc 0 at RB-11's commit-candidate;
   - lib, lib, then `freeze_at WT <R3> R3`, predicted frozen OK ×5 (the 12-08 file required) and Frontend freeze OK.
6. **Read-only checks** (`readonly-checks-r3.txt`):
   - `git diff --quiet 541ebb42 <R3> -- . ':(exclude)docs'` gives rc 0;
   - the four STEP_INPUT_PATHS are unchanged;
   - name-status is 2 M;
   - blob sums equal src-sums.txt;
   - 1(a)/1(b)/1(d)'s checks;
   - parents.
7. **docs_hops: the next commit cannot read 3b through R3 under v13 as it stands (OP-1).**
   - `DOCS_HOP_IDS="3a 3b"` (spec 5.8 L1107; README R-26; `lib-v13.sh` L296-L297: "commit $id may not stand over
     docs-only commits (only $DOCS_HOP_IDS ...)", rc 1).
   - The next gated commit is 3c (B1REF_COMMIT_ORDER, records L978). Its parent would be R3, and its previous gated
     commit is 3b (`A3_PREV=b1/c3b-r`, commit-id `3b 541ebb42`). So `docs_hops WT <R3> 541ebb42… 3c` returns 1, and
     run-step refuses 3c's steps (spec 1.2 item 8: "any other commit's parent must be its previous gated commit").
   - R2 found no v13 change because 3b was already a hop id. R3 finds one: `DOCS_HOP_IDS` must gain `3c`, with the
     docs_hops message and comment (L287-L299), spec 1.2 item 8, 5.8, N-23, README R-26, a self-test case in section 19
     (a docs-only R3 between 3b and 3c, allowed; one touching a step input, refused), and a new list hash.
   - That is a v13 change, not a records or list entry v13 is designed to take (R2's `r2-id.txt` was a record no script
     reads; `DOCS_HOP_IDS` is a constant that spec N-23 narrowed on purpose, "a docs-only commit anywhere in the chain
     (wider than 87a's merge, R1, R2)" not taken).
   - Recorded for R3 itself: once R3 exists, `docs_hops WT <R3> 541ebb42… 3c` is run by hand after its pairs. Predicted
     rc 1, "docs-hops FAIL: commit 3c may not stand over docs-only commits". It is recorded as the evidence, not as a
     pass. After the v13 fix, the same call is predicted rc 0 with one line "hop <R3> docs-only (parent 541ebb42…)".
8. **No gated step and no label map.** R3 takes none. 3c's previous-commit folders are `b1/c3b-r` through label map
   `ec12c563` (identity).
9. **Cont batch** of the R3 records; `r3-id.txt` ("R3<TAB><id>", a record no script reads, as r2-id.txt).
10. **Backup staging and hygiene** (`backup-v13.sh <msg> --no-push`).
11. **Fast-forward and bundle by hand** ((xlvii)(5); (lvii) OP-9; (lxix)(5): commit-candidate's bundle d5511774
    stands until now):
    - `git -C WT merge --ff-only <R3>`, which writes R3's two docs files into the worktree as ruled for R1 and R2;
    - HEAD = sjl-15-5 = R3, with porcelain 0;
    - `git bundle create <abs>/b1/bundle/sjl-15-5-r3.bundle sjl-15-5`, `bundle verify`, then
      `mv -f … b1/bundle/sjl-15-5.bundle`, logged in `ff-bundle-r3.txt`. This is the logged bundle-beside exception;
      no `.new` file.
12. **Backup.**
    - ls-remote first: the tip must still be 70a532a4.
    - The pair, then `backup-v13.sh <msg>`: a fast-forward with parents 70a532a4 and R3. It carries (lxix)(2)'s first
      batch, R3's records, and this stage's log and report. No `*-wf-output*.md`.
    - ls-remote after; the close batch; running-stages back to `none <stamp>`.
    - Close order: lib, lib, HASHCHECK trailers.txt, then the message.
    - Never push sjl-15-5.

## 4. Open points

| # | Point | Owner-reserved | Recommended | Alternatives |
|---|---|---|---|---|
| OP-1 | R3 over 3b makes 3c's steps refuse: `DOCS_HOP_IDS` is `3a 3b` (87a's order), so the next gated commit cannot stand over R3 (3, step 7). Letting it needs a v13 change (constant, docs_hops text, spec 1.2/5.8/N-23, README R-26, self-test section 19, new list), not a records/list entry v13 is designed to take | **yes** (by this stage's test; it also reads 87a's order, which N-23 cites, past its last item) | ask Q-155-94 before R3 is made, recommending "Add 3c to the hop list; make R3 now": R3 by R2's route in this stage; a reviewed v13 fix (with (lxviii)(2)'s deferred nits) adds `3c` before 3c's first gated step | (a) "Hold R3 until the series' last gated commit": no v13 change; the corrections, 3b's note and carry-forward 7's reading wait (the session re-rules (lviii)'s and SP-30's placement); (b) make R3 now and ask at 3c's planning (if the answer is no, sjl-15-5 already holds R3 and 3c has no route: not recommended); (c) the session rules the change a v13 fix of its own (reading `DOCS_HOP_IDS` as a list v13 takes): not this stage's reading |
| OP-2 | The wording of R3's README note, and its † paragraph | no | the 1(a) draft, read against its sources and greps' patterns before listing, with the † "How it was made" paragraph | a minimal note (rows taken and left, 126a/129a quoted, the gap, the texts, the corrections) without the † paragraph |
| OP-3 | Two wordings (lviii) leaves open: the comma after "with its correction" (grammar) and the SI-5 sentence's words and place | no | add the closing comma; the SI-5 sentence as in 1(b), at the end of "What 3a takes" | (a) no comma (the clause runs into "name no filing"); (b) the SI-5 sentence at the end of "The texts behind it" or in R3's note only |
| OP-4 | 3b adds a public nested type and five public static methods to the public `DirectEvalSupport` (Compiler). Reading (p) owes no row; public-api L934 asks for one | no | one row in a new 2026-12-15 section for commit 3b, ahead of 3a's (1(d)), with the message's sentence | (a) no row; name the members' visibility in the README note only; (b) add the row to R2's 2026-12-15 section and rename its heading (it changes R2's section, against SI-3's 'no change now') |
| OP-5 | The brief's "DirectEvalSupport.cs L467-470 at 541ebb42" is R2's number. At 541ebb42 it is L589-592 (text equal), and VisitCallExpression L115/L747-758 is L165/L951-962 | no | cite 541ebb42's lines in the note by member name ("lines 589 to 592"); record the stale anchor as a records reading | cite R2's lines with "at the records commit after 3a" |
| OP-6 | design-3b's `BuildInheritedArgumentsPlan` does not exist at 541ebb42 (the code's member is `InheritedArgumentsPlanWithCount`) | no | the note names code members only (1(a) list) and records nothing about the design's name | name the design's word beside the code's |
| OP-7 | R3's message is fixed by no design | no | the section 2 draft in R2's form | a two-line body naming only the note and the corrections |
| OP-8 | Filing 3b's dated texts (129a's admission in particular) | no | none filed (R2's rule; CI-27/SP-30): R3's note names them; 129a's text goes with carry-forward 35 at n+2b | file the 129a text byte-identical at `docs/evidence/sjl-15-001/dated-2026-12-15-commit3b-stepd.md`, which brings predicted greps label hits (its `b1/` paths) |
| OP-9 | Carry-forwards: 7's part discharged; which others | no | only 7's `parameterBindings` part is discharged; all others stay open as 1(c) lists | also record 10, 13, 18, 29 as not dischargeable in the note (they are session records, not bundle text) |
| OP-10 | Bundle form | no | create beside at `b1/bundle/sjl-15-5-r3.bundle`, verify, `mv -f`, logged | create in place |

**stop_needed: true** (OP-1 only). Every other point is a session point under the standing ruling.

## 5. Q-155-94 (drafted; not asked)

> SJL-15.5 (Q-155-94): R3, the records commit after commit 3b (the session's ruling (lviii) and carry-forward 7's part),
> would be a docs-only commit between 3b and the next gated commit, 3c. v13 lets a step's commit stand over docs-only
> commits only for 3a and 3b (from 87a's "commit 2 with merge and R1, 3a, R2, 3b"). So 3c's steps over R3 would be
> refused. Which way?
> 1. **"Add 3c to the hop list, R3 now (Recommended)"**: R3 is made now by R2's route (docs only, 2 paths, no gated
>    step). Before 3c's first gated step, a reviewed v13 fix lets 3c stand over at most that one docs-only commit, which
>    touches no step input. It comes with a self-test case and a new list hash, and carries the deferred v13 nits. Cost:
>    one v13 fix stage, no gated run.
> 2. **"Hold R3 to the series' end"**: no v13 change. 3b's cut-over record, the three corrections to the commit-3a note,
>    and the parameter-bindings reading wait for a records commit after the last gated commit of the commit-3 series.
>    Meanwhile the bundle's README does not record commit 3b.
> 3. **"R3 now, decide at 3c"**: R3 is made now, and this is asked again when 3c is planned. If the answer is then no,
>    3c has no route over R3.

## 6. Notes for the session

- This paper check made one process substitution (`diff <(git show …) <(git show …)` on the two DirectEvalSupport
  excerpts) and several `2>&1` redirects in read-only calls (`ls-remote | grep`, `ls`, `cat`, `grep -rl`). Each was
  read-only, and nothing was written but this file and its folder. They are recorded here for a late DEPARTURE by the
  session, as (lxix)(4) did for RB-11's verifier.
- `sjl-rest2/plan.md` moved from `3b21a78c` to `5361bcb2` during this check (L107 appended by the session). The
  implementer lists it as found.
- NEXT_Q: Q-155-94 is drafted here, and is the only new question. Q-155-78, -81 and -84 stay drafted and unasked.
