# RB-7 paper check: R2, the docs-only records commit over commit 3a (SJL-15.5 B-1 redo, B1_STAGE=RB-7)

Written 2026-12-15 (paper check; read only). Nothing was built, run, launched or committed. No fetch and no v13 script
run. The only git used was read-only (`GIT_OPTIONAL_LOCKS=0`; `git show`, `ls-tree`, `diff`, `grep`, `cat-file`, `log`)
plus one `git ls-remote origin`. This file is the only thing written, along with its folder `s155/b1/r2/`, which did not
exist before. Paths are relative to `sjl-rest2/s155/` unless they are absolute. `WT` is `/home/user/js-sjl155`.

## 0. What was read, and the facts checked

- The records `sjl-rest2/common-rules-1118-reconstructed.md` now read `bceb4b5f` (1077 lines; it was `c128a9ba` in
  RB-6e's next_facts, and the (lvi) entry has been appended since). Read: 59b (merged README, below), 74a, 79a, 86a,
  87a, 89a, 93a, 97a, 101a, 105a and 117a-125a; reading (p) (merged 12-05 dated file L52, below); rulings (xl)-(lvi);
  section 14 (carry-forwards, L807-905).
- `sjl-rest2/plan.md`; `rb6e-wf-output.md` `3aa2db76` (its next_facts); `rb2b/design-3a.md` `1777c696` (sections 1, 2, 4
  and 9; every "R2" hit: L117, L128, L132, L135-137, L775); `b1-replan-draft.md` `2bdb3038` (L44, L194, L355-356);
  `rb2b/facts-3a.md` 2.1-2.2.
- The 3a dated texts in `rb6a/`: dddcaf31, 1226fca1, 9a1bf750 (124a), 70d0e25c (123a), 4502a5a4 (SI-2), 50358184
  (corrections), 1b5d3f24 (125a), 03eacc6c (125a correction-1), and snippets-3a-expected-117a.tsv 98e39d8a. Each sum
  was recomputed and matches.
- How R1 was made: `b1/notes/RB-5-3-report.md` `d0c5bafe` and `RB-5-3-actions.log` `291ee94a` (35 lines), `b1/r1/*`
  (paths, src-sums, message, mk-tree, pathguard, msgcheck, greps, freeze, docs-hops, ff-bundle, readonly-checks, r1-id),
  `rb5-3-wf-output.md`, and `rb2a/design-2.md` 3.0 (R1's model, L359-380).
- v13: the README (R-26), spec-v13.md 1.2 item 8 (L278-292) and 5.8 (L1087-), `lib-v13.sh` (`docs_hops` L286-322,
  `freeze_at` L261-284), `greps-v13.sh`, `msgcheck-v13.sh`, `backup-v13.sh` L60-83, `commit-candidate-v13.sh` L54-59,
  and `merge-v13.sh` L67-72. `config-v13.sh` was not opened in any form.
- **Facts checked (read-only, 2026-12-15T01:2xZ):**
  - `sjl-15-5` is `5f29310febd6af69c74d0ea2c8cd5879475a066f` (tree `f469f444`, one parent R1 `c1874347`).
    `git status --porcelain --ignored` in WT prints 0 lines.
  - `git diff --quiet c1874347 5f29310f -- docs` gives rc 0, so 3a changes no `docs/` path. At 3a,
    `docs/evidence/sjl-15-001/README.md` is blob `98d36765` (1509 lines, LF, no CR) and `docs/public-api.md` is blob
    `339d8800` (926 lines, LF, no CR), the same blobs as at R1.
  - ls-remote: main is `18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` and the backup branch is
    `04e34907e54ad4cd7a64fbd0e31e7907ab215a3e`. There is no `sjl-15*` ref on the remote. 04e34907 is present in the
    local store, so `backup-v13.sh` L74 would take no fetch.
  - Under `Broiler.JS/Broiler.JavaScript.Compiler/` at 5f29310f, greps-v13's literal label pattern and its `.cs:N`
    pattern each hit 0 comment lines.

## 1. R2's contents

R2 is the only commit between 3a and 3b. 87a orders it ("commit 2 with merge and R1, 3a, R2, 3b"), and its contents
are fixed by design-3a section 2 and ruling (xlviii)(2). The lost R2 `b5869e9b` changed five docs paths, but its texts
are [LOST]. What the records give of it:

- re-plan L44: "README giving RS1's GetVariable half, the rest of RS2 and RS3 to 3b, naming F5 and X4";
- facts-3a 2.2: "R2's README gives the rest of RS2, RS1 and RS3 to commit 3b, and names F5 and X4";
- carry-forwards 10 and 29, 7's `parameterBindings` part, and the R2 parts of 13 and 18 were discharged at it
  (records L818, L820).

### 1(a) The README note recording commit 3a (design-3a section 2 [S], D-3a-1)

- **Source.** design-3a L113-137:
  - "59b's record ('recorded in the cut-over record as a composition of public answers') is written in R2's README note
    when R2 is made (its record of 3a), quoting 59b and naming `DeclarationsWalk.AnnexBVarScope` (`F/DeclarationsWalk.cs`
    L910)";
  - "R2's README gives 'the rest of RS2, RS1 and RS3' to 3b";
  - "Left to later commits": RS1's `GetVariable` half ("R2's 3b"), RS2's `With` entries (3b), RS3 (3b), FF3's
    materialisation, NE1 and every other AB1 alias.

  The merged README at 18345e2b, L1385-1386, says that 59b "concerns SJL-15.5's commit 3a, which is not yet made, and is
  recorded in its cut-over record when that commit is made". This note is that cut-over record.
- **59b verbatim** ([MERGED broiler.js@18345e2b:docs/evidence/sjl-15-001/README.md L1391-1393]; byte-equal at 5f29310f):

  ~~~~~text
  - 59b (Q-155-27, SJL-15.5 commit 3a; asked with 59a). Q: the Annex B alias's variable scope (row AB1) is found by the draft's own walk over the model's public scopes (kind, parent; scope-kind filter), the walk the library does internally (AnnexBVarScope); no public member gives it; 53b asked commit 3 to read the model's answer. Which form?
    Chosen: "Keep the walk, recorded (Recommended)" - the walk reads only public scope facts; recorded in the cut-over record as a composition of public answers, as reading (t) recorded FF4's names. No library change; the library commit stays 159fd811.
    Not taken: "Add the member to the model first"; "Hold 3a for a redesign".
  ~~~~~

- **The anchor, checked at 18345e2b.** F is `Broiler.ECMAScript/Broiler.ECMAScript.Frontend/`.
  - `DeclarationsWalk.cs` L910 reads `private Scope? AnnexBVarScope(Scope scope, Declaration function)`, inside
    `internal sealed class DeclarationsWalk` (L106). It is called at L853.
  - The file's blob is `534b68090d2b3aee32cfec766c92fa84769928d4` at 159fd811, at 18345e2b and at 5f29310f.
  - The compiler's re-composition is `ArgumentsAliasVarScopeOf` in `Syntax/FastCompiler.Resolutions.cs` (L226-241 at
    5f29310f). It walks from the block function's scope through `model.ParentOf` to the first scope of kind Function,
    Parameters, Script, Module or StaticBlock. It reads only `ScopeOf`, `ParentOf` and `Scope.Kind`.
- **Target.** `docs/evidence/sjl-15-001/README.md`.
- **Place and form: R1's.** R1 appended one `###` section at the end of the file, after "SJL-15.5's records before its
  base (noted 2026-12-08)". R2 appends one `###` section after R1's section: a blank line after 3a's L1509, then the
  section. The section is dated "noted 2026-12-15", since commit 3a was made 2026-12-15T00:53Z. The note must contain no
  `.cs:N` form and no greps-v13 label (`b1/`, `R-<n><x>-<n>` residual names, `c-35c`, `e-*-neg`, `dev-*`, scratch
  paths). So the line is written "`DeclarationsWalk.cs`, line 910", never "`.cs:910`".
- **Exact text: not fixed by any design.** Section 2 fixes the items; the wording is open point OP-1. The draft below
  carries the three fixed items plus the items in OP-2, which are marked †:

  ```markdown
  ### SJL-15.5's commit 3a: its cut-over record (noted 2026-12-15)

  Filed by SJL-15.5's records commit over its commit 3a, on the work package's branch `sjl-15-5`, in the place the owner's
  answer 87a of 2026-12-11 gives it ("commit 2 with merge and R1, 3a, R2, 3b"). Commit 3a is the first of the consecutive
  commits that the session's reading (s) of 2026-12-06 lets commit 3 be made as, "one row family each". This note is its
  cut-over record.

  **What 3a takes.** Of the rows the correspondence table gives to commit 3: row RS2's Dynamic answers of the semantic
  model whose reason is a sloppy direct eval (in a function or an arrow) or a block function, which the compiler reads
  through its own walk of the library's typed tree, as the owner's answer 74a orders ("Read Resolve via compiler walk");
  row FF5's part for arrows (an arrow's direct eval declares into the arrow's own frame); and, of row AB1, the alias
  named `arguments` alone, which the compiler recognises by the model's answer (`BindingKind.Arguments`, answer 53b). A
  block function named `arguments` (K14 of the predeclared list) gets a binding of its own.

  **What 3a leaves to commit 3b:** the rest of RS2 (its `With` entries), RS1 (its `GetVariable` half) and RS3. Row AB1's
  other aliases, FF3's materialisation of `arguments` and NE1 stay for later commits of the series.

  **The owner's answer 59b** of 2026-12-07 (quoted whole above, with answers 59a and 59c) chose: "Keep the walk, recorded
  (Recommended)" - the walk reads only public scope facts; recorded in the cut-over record as a composition of public
  answers, as reading (t) recorded FF4's names. No library change; the library commit stays 159fd811.
  Recorded here: commit 3a finds the variable scope of a block function's alias named `arguments` by its own walk over
  the model's public scopes. It goes from the block function's scope, by each scope's parent, to the first scope of kind
  Function, Parameters, Script, Module or StaticBlock. That walk is a composition of public answers (`ScopeOf`,
  `ParentOf` and `Scope.Kind`), and it re-composes the walk the library makes internally in
  `DeclarationsWalk.AnnexBVarScope`, a private method of an internal class of the library
  (`Broiler.ECMAScript/Broiler.ECMAScript.Frontend/DeclarationsWalk.cs`, line 910, the same file at `159fd811`, at
  `18345e2b` and on this branch). No member is added to the model, and the library commit stays `159fd811`.

  † **Its admitted moves.** At its step d, 29 of the redo's own snippets moved as 3a's reviewed design predicted: 23
  toward the specification's answer and 6 away from it. The owner's answer 125a of 2026-12-14 admitted all 29 at their
  observed outputs, which is the first admission of known wrong answers, and 3a's gated steps were then taken again.
  The answers that are known to be wrong remain for commit 3b or later engine work, as answer 77a directs.

  † **The texts behind it.** The redo's design of commit 3a, its amendments and records of 2026-12-14 (under answers
  117a, 121a to 124a, with its development expected file) and the dated text of 2026-12-14 under answer 125a name no
  filing in this bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as the note above
  says of the later texts of commits 1 to 2.

  **Corrected in place by this commit** (the records commit after commit 2 is not changed). In the note above, the
  sentence "Each of the three texts says it is not a revision of this bundle's rule: it changes no part, class, row,
  table or bound of `decision-rule.md` or of its revisions, and the rule commit stays `98f2590d`." is split, because the
  texts say its first part and not its last clause, which is this bundle's own statement. `docs/public-api.md`'s section
  of 2026-12-14 moves ahead of the section of 2026-11-19, into the file's newest-first order. Nothing here is a run of
  the rule; every clause is unmet, and none of it is accepted.
  ```

  The draft's own check:
  - The label and `.cs:N` patterns hit nothing.
  - 87a, 74a, 53b, 77a, 125a and reading (s) are quoted from records L924, L112, merged 12-06 L53 and records L1070.
  - The 59b Chosen text is copied byte for byte from L1392 (from `"Keep the walk` to `159fd811.`).
- **Check after R2 is made** (R1's readonly-checks form): `git show <R2>:docs/evidence/sjl-15-001/README.md`.
  - Its first 1509 lines equal 5f29310f's, except the one SI-7 line in 1(b).
  - Its tail equals the listed source.
  - Every quoted owner text is `grep -F` equal to its source line.
  - greps-v13 shows no label, no `.cs:N` and no model identifier in R2's added lines.

### 1(b) SI-7: split R1's README sentence ((xlviii)(2); R1 not amended)

- **Source.** (xlviii)(2) ("R2 corrects both (splits the README sentence ...)"). The RB-5-3 fixer's correction 1 (log
  L28) shows that each of the three texts has the first two clauses (window1-lost L81-82, commit1-stepc L87-88,
  b1probes-reference L58-59) and none contains `98f2590d` or "rule commit". Main's README L1303 states the clause in the
  bundle's own voice.
- **Target.** `docs/evidence/sjl-15-001/README.md`, L1507 at 5f29310f (the line is unchanged since R1).
- **Exact text (recommended: the minimal split, OP-3).** Replace
  ``"`decision-rule.md` or of its revisions, and the rule commit stays `98f2590d`. Nothing here is a run of the rule; every"``
  with
  ``"`decision-rule.md` or of its revisions. The rule commit stays `98f2590d`. Nothing here is a run of the rule; every"``.
  This is one line and the line count stays 1509 before the new section.

  The change is recorded once, quoting the old sentence, in R2's own note ("Corrected in place", 1(a)), which follows the
  file's convention of recording an in-place correction with the text it replaced.
- **Check.** `git diff -U0 5f29310f <R2> -- docs/evidence/sjl-15-001/README.md` shows exactly one `-`/`+` pair at L1507
  plus the appended section, and `grep -c '98f2590d'` on the new L1507 gives 1.

### 1(c) SI-8: move the 2026-12-14 public-api section to its newest-first place

- **Source.** (xlviii)(2) ("moves the section to its newest-first place"). At 5f29310f the dated sections run newest
  first: 2026-11-19 at L102, then 2026-11-17, 11-15, 11-10, 11-03, 10-25, and so on down to 09-22 at L885. The 2026-12-14
  section sits at L155-165, after W2's.
- **Target.** `docs/public-api.md`.
- **Exact rule.**
  - Cut L155-165 (11 lines: the heading `## Public API changes, 2026-12-14 (direct eval's caller records, ...)`, a blank
    line, the 4-line intro, a blank line, the table's 3 lines, a blank line).
  - Insert them unchanged between L101 (blank) and L102 (`## Public API changes, 2026-11-19 (window W2 ...)`).
  - The result is L1-101, then the old L155-165, then the old L102-154, then the old L166-926. That is 926 lines, with
    L154's blank line now followed directly by the 2026-11-17 heading.
- **The one wording change the move forces (OP-4).** The row at old L164 reads "those of the overload added at W2
  (above)". After the move, W2's section is below it, so "(above)" becomes "(below)". The recommended extra is one
  italic line after the moved section's table, in the file's own "*(Noted ...)*" form:
  "*(Moved 2026-12-15, by the work package's records commit after its commit 3a, from after the section of 2026-11-19 to
  this place in the file's newest-first order; its row read "(above)" for "(below)".)*". With it the file has 928 lines
  (the note and its blank line).
- **Check.**
  - `git show <R2>:docs/public-api.md | grep -n '^## Public API changes'` lists 2026-12-14 first, then 2026-11-19.
  - With "(above)" read as "(below)", the moved block equals old L155-165 apart from the added note.
  - Every other line is unchanged: compared by `diff` of the two files with the 11-line block removed from each.

### 1(d) A public-api row of 3a's own? (reading (p); the 12 paths against the public surface)

- **Reading (p)** ([MERGED broiler.js@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md L52]):
  "(p) the owed `docs/public-api.md` row for the `DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload
  goes in A-3's records commit (alternative: in commit 1c)." It owes one row, for commit 1, and R1 filed it. **Reading
  (p) owes no row for 3a.**
- **The 12 paths against the public surface.** All 12 of 3a's paths are under `Broiler.JS/Broiler.JavaScript.Compiler/`.
  The `+`/`-` lines of `git diff c1874347 5f29310f` that carry `public` or `protected` are exactly two:
  - `public VariableScope CreatedArguments { get; private set; }`
  - `public VariableScope CreateCreatedArguments(BParameterExpression outerVariable, bool outerIsGlobal)`

  Both are in `Scope/FastFunctionScope.cs`, on `public class FastFunctionScope : LinkedStackItem<FastFunctionScope>`
  (L132) in the assembly `Broiler.JavaScript.Compiler`. Everything else 3a adds is internal or private:
  - `internal static class SharedTreeWalk`;
  - `internal` record and classes in `FastCompiler.Resolutions.cs`;
  - `internal enum ArgumentsChainEnd`, `internal int[] CreatedArgumentsCrossed`, `internal ... CreatedArgumentsChainEnd`;
  - private members of `public partial class FastCompiler`.

  No public signature changes or goes. So **3a adds two public members to a public type**. design-3a 3.1 named
  `CreateCreatedArguments` "a sibling of `CreateEvalShadow`", which is itself public, and foresaw no public-api record.
  `docs/public-api.md` L926 says "When adding or changing a public type, update this file". SJL-12.5's sections compared
  the Compiler's PublicApiGenerator listings ("No other public member is added, removed or changed"). But no member of
  `FastFunctionScope` (`CreateEvalShadow`, `EvalShadows`, `IsEvalShadow`) is listed in the file. The repository is
  shallow, so when those members were added is not read. Whether R2 adds a row is **OP-5**.
- **Recommended row**, if the session takes OP-5's first option. It would go in a new short section "Public API changes,
  2026-12-15 (commit 3a's compiler scope members, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not
  merged)", placed newest-first ahead of the moved 2026-12-14 section, with that section's table header:
  `| `FastFunctionScope.CreatedArguments` and `FastFunctionScope.CreateCreatedArguments(BParameterExpression, bool)` | `Compiler` | added | The compiler's own scope record of commit 3a: the binding `arguments` that a block function named `arguments` creates in a holder's body scope, and the method that makes it. They are public as the type's other members are (`CreateEvalShadow` among them); nothing outside the compiler calls them |`
  It is read against FastFunctionScope.cs L1075-1133 at 5f29310f (the property at L1079, the method at L1114) before it is listed. R2 would then change 2 paths
  either way, since the row goes in public-api.md.

### 1(e) The 3a dated texts: filed in docs or not (by R1's rule)

- **R1's rule** ((xlvii)(3) and (4)). A dated text is filed in the bundle, byte-identical at the target its text names,
  only when a text names that filing:
  - design-2 3.0 named the 89a and 93a texts;
  - 105a's own text says "the redo's records commit files it".

  The later design texts "name no bundle filing and stay on the backup branch; the README note may name them". R1 filed
  5 paths under `docs/evidence/sjl-15-001/` plus the README and public-api.
- **Applied to 3a's texts.** None of them names a filing in the bundle: `grep -i -E 'filed|filing|bundle|records
  commit|docs/evidence|sjl-15-001|\bR2\b'` finds only internal uses. The texts are:
  - the first amendment dddcaf31 (its "R2-n" are fix-round rows, not the records commit);
  - the 117a amendment 1226fca1 (with 121a/122a recorded);
  - the 124a amendment 9a1bf750;
  - the 123a record 70d0e25c;
  - the SI-2 mapping 4502a5a4;
  - the corrections 50358184;
  - the 125a dated text 1b5d3f24 and its correction-1 03eacc6c;
  - the development expected file snippets-3a-expected-117a.tsv 98e39d8a.

  101a has no dated text of its own: its "then a dated text and a retake" is 125a's text. **By R1's rule, none is filed
  in R2. R2's README note may name them** (1(a) †). They hold scratch paths and labels (125a's L4-5 names the s155
  folder, and labels like b1/... recur), so filing them would also bring greps hits, as R1's 89a and 105a texts did.
- **125a is an admission against the reference**, as 93a's filed text is. Carry-forward 35 ("admission files filed by
  R2's route at n+2b") puts the filing of 3x admission files at n+2b, not at R2. This is part of OP-7.

### 1(f) The carry-forward rows "discharged at R2" (records L818-L820, L869-L894; re-plan point 6)

- Re-plan session point 6 was accepted at 2026-12-11T07:06:07Z (records L928): "Carry-forwards 1-43 as the
  reconstruction's section 14 indexes them, with every discharge that rested on a lost commit reopened".
- The rows discharged at the lost R2:

  | # | The surviving text | Status now | Does the redo's R2 carry it? |
  |---|---|---|---|
  | 7 | the `parameterBindings` part (reading (t): "the parameterBindings gap ('arguments' left out of FDI's parameterBindings) is carried to A-3's records") | open (L869) | Not by design-3a 2 or (xlviii)(2). The gap must first be read again: commit 2 deleted the check that read `parameterBindings` (design-2 2.4), and Execute's `parameterBindings` and `Capture*` helpers are listed for removal in a later commit (dddcaf31 L430). OP-8. |
  | 10 | [LOST] | open (L872) | No: its text is lost. |
  | 13 | the R2 part, [LOST] | open (L875) | No: its text is lost. |
  | 18 | the R2 part, [LOST] | open (L878) | No: its text is lost. |
  | 29 | [LOST] | open (L888) | No: its text is lost. |
  | 35 | "admission files filed by R2's route at n+2b" (kept, not discharged at R2) | open (L894) | No: it names R2's route for a later filing at n+2b. |

- **Recommended:** all six stay open. The session records that R2 does not carry them: 7's part pending a reading of
  the gap after commit 2, and 10, 13, 18 and 29 not dischargeable by any commit because their texts are lost. See OP-8.

## 2. R2's message

- **Where it is fixed: nowhere.**
  - design-3a section 9 (L1112-1144) is commit 3a's own message, already used (`b1/c3a/message-3a.txt` e124644c).
  - design-3a section 2 fixes the note's contents, not a message.
  - design-2 3.0 drafts R1's message only.

  R2's message takes design-2 3.0's R1 message as its model: a subject "SJL-15: SJL-15.5's records after ...", "Records
  only.", what the bundle and public-api gain, then a blank line and trailers.txt's two lines. This is OP-6.
- **Exact text (draft; trailers.txt 46abfaae, `cat` after one blank line):**

  ```text
  SJL-15: SJL-15.5's records after commit 3a: its cut-over record, two corrections in place

  Records only. Bundle sjl-15-001's README records SJL-15.5's commit 3a: the rows it takes
  (row RS2's dynamic answers for a sloppy direct eval and for a block function, row FF5's
  part for arrows, and of row AB1 the alias named arguments) and those it leaves to commit
  3b (the rest of RS2, RS1 and RS3), and, as the owner's answer 59b directs, the walk by
  which 3a finds that alias's variable scope: a composition of the model's public answers
  in place of the library's internal one. Two passages of the records commit after commit
  2 are corrected here, that commit itself unchanged: the README sentence that gave the
  three texts it filed a clause they do not say is split, and docs/public-api.md's section
  of 2026-12-14 moves to its place in the file's newest-first order.

  Co-Authored-By: <trailers.txt line 1, verbatim>
  Claude-Session: <trailers.txt line 2, verbatim>
  ```

  The trailers are written as placeholders here. At commit time the file is the body above plus `cat` of
  b1/notes/trailers.txt (46abfaae), `cmp`-equal to it as R1's message-r1.txt was.
- **If OP-5's row is taken**, insert before "Two passages": "docs/public-api.md gains a row for the two public members
  commit 3a adds to the compiler's FastFunctionScope."
- **Check.**
  - `msgcheck-v13.sh` passes (1) to (5) with "INFO labels: none".
  - The body has no `b1/`, `.cs:N`, scratch path or model identifier. The literal pattern of msgcheck (4) gives 0 on the
    draft.

## 3. R2's procedure (R1's route, RB-5-3 log L13-L24 and (xlvii)(5)), under RB-7's rules

Every by-hand v13 call follows the brief's rules ((xl), (xliv)(7), (xlv), (xlviii)(4)-(6), (lii)-(lvi)):

- In the same shell, `bash <abs>/lib-v13.sh v13c <abs>/lib-v13.sh && bash <abs>/lib-v13.sh v13c <abs>/<script>`
  immediately before the call.
- lib twice before a lib function.
- `lib, procs-v13.py, lib` before `live`.
- `B1_LIST_SHA256=4fc1838b...` exported in every such shell.
- No by-hand read of config-v13.sh, and no lib function inside a log line's `$(...)`.
- Stamps come from `date -u`. A reading line goes in an earlier second than what it reads, naming its actions-v13.log
  lines.

The procedure:

1. **Re-entry.**
   - The v13 list is 4fc1838b (`sha256sum -c`), and cont-check gives e947024c (721).
   - `live` is empty, and gated.txt reads `none 2026-12-15T00:53:46Z`.
   - WT is on sjl-15-5 = 5f29310f, clean, and main = 18345e2b.
   - ls-remote shows main 18345e2b, backup 04e34907 (present locally) and no sjl-15* ref.
   - Copy running-stages.txt (`none 2026-12-15T01:14:39Z`, 0b2b74c5) first (S-7), then rewrite it.
2. **First cont batch**, as the brief lists it:
   - RB-6e-actions.log and RB-6e-report.md (dee66947) as they stand;
   - a dated copy of b1/notes/plan.md (56a423a2 or later);
   - copies of sjl-rest2/plan.md and of the records file (bceb4b5f now);
   - the S-7 copy;
   - rb6e-wf-output.md (3aa2db76; cont-listed, out of backups);
   - this paper check.
3. **Sources under b1/r2** (mode 0444 copies under `b1/r2/read/`, (xlviii)(7)):
   - `read/README-sjl-15-001-5f29310f.md` from `git show 5f29310f:docs/evidence/sjl-15-001/README.md` (blob 98d36765,
     1509 lines);
   - `read/public-api-5f29310f.md` (blob 339d8800, 926 lines).

   Then `b1/r2/src/docs/evidence/sjl-15-001/README.md`, which is the read copy with 1(b)'s one line and 1(a)'s appended
   section, and `b1/r2/src/docs/public-api.md`, which is the read copy with 1(c)'s move (and 1(d)'s section if OP-5 is
   taken). Each file is written by a short checked edit of a copy, and only under sjl-rest2.

   Also:
   - `paths.txt`: `docs/evidence/sjl-15-001/README.md` and `docs/public-api.md`, 2 paths, with no filed dated text under
     1(e);
   - `deleted.txt` (empty), `src-sums.txt`;
   - `message-r2.txt` (section 2, then the trailers by `cat`, `cmp`-equal);
   - one cont batch listing all of them before mk-tree.
4. **mk-tree** (pair lib+mk-tree-v13.py, then lib before `clean-env`). First `sha256sum -c src-sums.txt` in b1/r2/src,
   then:

   `bash lib-v13.sh clean-env - python3 -I mk-tree-v13.py --repo WT --parent 5f29310febd6af69c74d0ea2c8cd5879475a066f --src b1/r2/src --sums b1/r2/src-sums.txt --paths b1/r2/paths.txt --deleted b1/r2/deleted.txt --message b1/r2/message-r2.txt`

   with absolute paths, output to `b1/r2/mk-tree-r2.txt`. The expected output is "mk-tree-v13.py: 2 OK" and an R2 with
   one parent 5f29310f. It is index-free, and HEAD stays 5f29310f.
5. **Guards**, each after its pair:
   - `pathguard-v13.sh WT 5f29310f <R2> paths.txt deleted.txt --folder docs/ --allow-prefix docs/`, expected
     "2 changed, 2 declared (incl. 0 deleted)" rc 0;
   - `msgcheck-v13.sh message-r2.txt` rc 0;
   - `greps-v13.sh WT 5f29310f <R2>`, predicted rc 0 with all five "none" (unlike R1's rc 1). The added lines are the
     note, the split line and the moved 11 lines, and none hits. The comment lines at R2 are 3a's, which give 0 hits;
   - lib, lib, then `freeze_at WT <R2> R2`, expecting frozen OK x5 (the 12-08 file is required, since R2 is after the
     merge; "R2" is not in MERGE_BEFORE_IDS) and Frontend freeze OK.
6. **Read-only checks** (`readonly-checks-r2.txt`):
   - `git diff --quiet 5f29310f <R2> -- . ':(exclude)docs'` gives rc 0;
   - each STEP_INPUT_PATHS path is unchanged (`docs/evidence/sjl-12-001/tools/parse-corpus`,
     `docs/evidence/sjl-15-001/probes`, `docs/evidence/sjl-15-001/corrections`,
     `docs/evidence/sjl-15-001/inputs/closure-suites.txt`);
   - name-status is 2 M;
   - each blob's SHA-256 equals src-sums.txt.
7. **docs_hops, so that 3b's v13 reads 3a through R2.** lib, lib, then `docs_hops WT <R2> 5f29310f 3b`, expected rc 0
   with one line "hop <R2> docs-only (parent 5f29310f...)".

   **No v13 change is needed.** `DOCS_HOP_IDS="3a 3b"` (spec 5.8, README R-26) keys the step's commit id (3b), not R2's,
   and `DOCS_HOPS_MAX=3` exceeds the one hop. R2 is a one-parent docs-only commit. run-step reads 3b's previous commit
   from `A3_PREV=b1/c3a-r`'s commit-id.txt (5f29310f). R2 needs no list or records entry of v13's beyond its own records
   (`r2-id.txt`, a record that no script reads, as R1's was).
8. **No gated step and no label map.** R2 takes none, as R1 took none. 3b's step-c previous comparison reads c-35c
   through b1/c3a-r's label map c9f5ff20.
9. **Cont batch** of the R2 records.
10. **Backup staging and hygiene** (`backup-v13.sh <msg> --no-push`).
11. **Fast-forward and bundle by hand** ((xlvii)(5); R1's ff-bundle-r1 form):
    - `git -C WT merge --ff-only <R2>`, which writes R2's two docs files into the worktree as ruled for R1;
    - HEAD = sjl-15-5 = R2, and porcelain shows 0 lines;
    - the bundle: R1 used `sjl-15-5.bundle.new`, but RB-7's rules forbid `.new` files (**OP-9**). Recommended: `git
      bundle create b1/bundle/sjl-15-5-r2.bundle sjl-15-5`, `bundle verify`, then `mv -f` onto
      `b1/bundle/sjl-15-5.bundle`;
    - the bundle's hashes.txt is not updated, as at R1 (SI-6); the bundle README entry `b3623027` stays stale, as main
      keeps it.
12. **Backup.**
    - ls-remote first: the tip must still be 04e34907, which is present locally.
    - The pair, then `backup-v13.sh <msg>`: a fast-forward with parents 04e34907 and R2. It carries the stage's log and
      report.
    - ls-remote after.
    - Then the close batch, and running-stages rewritten to `none`.
    - Close order: lib, lib, HASHCHECK trailers.txt, then the message.

## 4. Open points

None is owner-reserved: none changes what a step compares, fixes anything outside the compiler folder, changes a rule
or frozen file, or reads a run result. **stop_needed: false.**

| # | Point | Owner-reserved | Recommended | Alternatives |
|---|---|---|---|---|
| OP-1 | The README note's exact wording (design-3a 2 fixes the items, not the words) | no | the 1(a) draft, read against the sources and the greps patterns before listing | a minimal note with only 59b's quote, the AnnexBVarScope anchor and the rows left to 3b |
| OP-2 | The note's scope beyond design-3a 2 († items: 125a's admission of 29 moves with 6 away; the 3a texts kept on the backup branch) | no | include both, in R1's pattern ((xlvii)(4): "the README note may name them") | (a) leave them out; (b) also name 118a's M4/SI-4, 120a's five comments, 121a's bridge residual and 122a's record; (c) also name F5 and X4 for 3b, as the lost R2 did |
| OP-3 | SI-7's split form and how the in-place change is recorded | no | minimal split at ", and" (1(b)), recorded once, with the old sentence quoted, in R2's note | (a) the second sentence as "No rule file is added or edited here, and the rule commit stays `98f2590d`."; (b) an italic in-place note under R1's section as well |
| OP-4 | The moved public-api row's "(above)" becomes false | no | change it to "(below)" and add the one italic "Moved 2026-12-15" note (1(c)) | (a) move verbatim (the row then misdirects); (b) "(the section of 2026-11-19)" with no italic note |
| OP-5 | 3a adds two public members to public `FastFunctionScope` (Compiler). Reading (p) owes no row, but public-api.md L926's rule asks for one | no | one row in a new short 2026-12-15 section, newest-first (1(d)) | (a) no row; record in the README note that the two members are public as the type's other members are, and leave making them internal to the comment-only cleanup after the commit-3 series (120a's later cleanup, with its own design); (b) a row inside the moved 2026-12-14 section |
| OP-6 | R2's message is fixed by no design | no | the section 2 draft, in design-2 3.0's R1 form | a two-line body naming only the note and the two corrections |
| OP-7 | Filing the 3a dated texts (125a's admission in particular) | no | none filed in R2 ((xlvii)(3)/(4): none names a filing); the README names them; 125a's admission goes with carry-forward 35's admission files at n+2b | file 125a's text and correction-1 byte-identical at `docs/evidence/sjl-15-001/dated-2026-12-14-commit3a-stepd.md` (and `-correction-1.md`) in R2, with predicted greps label hits as at R1 |
| OP-8 | Carry-forwards 7 (`parameterBindings` part), 10, 13, 18 and 29 (discharged at the lost R2) and 35 | no | all stay open. The session records that R2 does not carry them; 7's part waits for a reading of the gap after commit 2's deletion; 10, 13, 18 and 29 cannot be discharged (texts lost) | R2's README records reading (t)'s gap in one sentence, discharging 7's part |
| OP-9 | Bundle by hand without a `.new` file (R1's form used `.new`, and RB-7's rules forbid it) | no | `bundle create` at `b1/bundle/sjl-15-5-r2.bundle`, verify, then `mv -f` onto `sjl-15-5.bundle`, logged | create onto `sjl-15-5.bundle` directly (the old bundle is lost if create fails; the backup holds the history) |
| OP-10 | The bundle's `hashes.txt` README entry (stale since main) | no | not updated (SI-6) | update it in R2 (a further docs path) |

No owner question is drafted. NEXT_Q stays Q-155-86.
