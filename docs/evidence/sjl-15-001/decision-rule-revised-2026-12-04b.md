# Bundle SJL-15-001's decision rule (Broiler.JS), revised on 2026-12-04 a second time (2026-12-04b), after A-2's reference run, the revision of 2026-12-04 and SJL-15.5's first code commit and its scratch steps were seen and before any run of part I: answer 44a's two literals read at the after commit, four parse-corpus variants and eight window-1 probe items admitted by row beside the predeclared list, plan row 1's "dynamic functions unmoved" read as the check, and one compiler test's revision named, as the owner's answers 46a and 48a to 48d of 2026-12-04 name, and nothing wider

**Written:** 2026-12-04, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45; `origin/main`, fetched
the same day, unmoved) and at SJL-15.5's local branch `sjl-15-5`, whose one commit is
`9b31b903ebc6780e36079212faf81d31252eb4d7` ("commit 1", made 13:49:06Z, nothing pushed). It is written **after A-2's
reference run at the base `783e5759` was seen, after A-3's step 0 text (the revision of 2026-12-04) was seen, and after
A-3 part 1's commit 1 (`9b31b903`) and its gated scratch steps a to e were seen**: taken in scratch, outside this
bundle, each from a clean `git archive` of `9b31b903`, one at a time, from 13:56:29Z to 17:01:11Z on 2026-12-04 (step a,
the parse-corpus tool of bundle `sjl-12-001` at the configurations P and K; step b, its `--dump`, the codes reading aid,
part C's comparison by the draft classifier and the test classes [`inputs/closure-suites.txt`](inputs/closure-suites.txt)
names; step c, the compiler, parser and integration test projects; step d, the engine-level vectors, this bundle's
probes and window 1's probe sets; step e, three subsets of test262 with negative tests, in both variants), each compared
with A-2's reference; and a verifier took each step again from 17:38Z to 19:02Z and found the same answers. It is
written **before commit 1a** (the next commit, which the owner's answer 48d and the session's readings (h) and (i) below
name) **and before any run of part I**. None of these is a run of this rule: the rule reads "**No run is taken before
the base it names exists**: an output taken at another commit, a "before" output at the rule commit among them, is not a
run of this rule and decides nothing." (`decision-rule.md:81-83`), and SJL-15.5's base commit does not exist. Seen
before it was written, besides those runs: the revisions of 2026-12-03, 2026-12-03b, 2026-12-03c and 2026-12-04
(`decision-rule-revised-2026-12-03.md`, `-2026-12-03b.md`, `-2026-12-03c.md`, `-2026-12-04.md`) and what each says it
saw; SJL-15.5's predeclared list of expected differences (scratch, A-0's, hashed before any SJL-15.5 run); the stop
record of commit 1 and its review; and readings of this repository's tree at `783e5759` and `9b31b903` by `git show`.
**Owner:** the Broiler.JS maintainer. **Reviewer:** none; every role is one person (the programme's EX-30), and this
revision does not claim that anyone independent has read it.

**When it was fixed, and when it is filed.** This text was fixed, and its SHA-256 logged with the time, before commit
1a was made, built or compared, and before any run of part I; its companion list (item 2 below) was logged with it. It
is filed byte-identical to the text so logged, with the revisions of 2026-12-03c and 2026-12-04, on a records branch
that merges before the base commit exists, so that the logged SHA-256 shows that nothing in it was changed after any
SJL-15.5 scratch run or comparison taken between its logging and its filing; those runs and comparisons are seen as
they are taken.

**Whose decision.** This revision is filed by the owner's answers 46a, 48a, 48b, 48c and 48d of 2026-12-04, answers of
the owner's own, not ones taken under the owner's direction of 2026-10-18. Answer 46a was given after A-2's reference
run and A-3's step 0 were seen; answers 48a to 48d after commit 1's runs a to e at `9b31b903` were seen. Each is quoted
below exactly as the session's record of the owner's answers holds it: the question, the chosen option's label and
text, and the labels of the options not taken. The two session readings (h) and (i) recorded with answers 48a to 48d
are quoted in the same way and are **the session's**, taken under the owner's direction of 2026-10-18, which the owner
may overturn. Everything this file says beyond those words, namely how the after commit's literals are listed, the rows
and items of the companion list, the reason the seed's candidates missed row EE0162, and where in the earlier revisions
each item stands, is the session's reading of the chosen options, labelled where it stands, and the owner may overturn
it.

46a (2026-12-04, after A-2's reference run and A-3 step 0 were seen; Q-155-16, 44a's "by line" at the after commit): Asked: "Your answer 44a admits two exception messages by line: CreateClass.cs:104 and :107 at the base 783e5759. Part I's search runs at SJL-15.5's after commit, where the port will likely shift those lines or move the text. How should 'by line' be read at the after commit?" Chosen: "Same text, same file (Recommended)" — "Admitted wherever those exact two literals stand in CreateClass.cs at the after commit (or the file the commit moves them to, named in the records). A third copy or a changed text is not admitted." Not taken: "Exact path and line"; "Same text anywhere".

48a (2026-12-04, after A-3 part 1's commit-1 runs a-e at 9b31b903 were seen; Q-155-17, part C's four variants by EE0162): Asked: "At SJL-15.5's commit 1 (the compiler now parses with the shared library and its model), 4 parse-corpus variants move from accepted to refused at P: J000916 and J001961, in strict and sloppy. The library refuses them with JSE1603 "super outside a method" (row EE0162), which the spec requires. The hashed predeclared list does name these lines as moving, but EE0162 is not among their candidate codes, so the stage stopped. The aid's base run already showed these 4 before commit 1 was made. No version of commit 1 could avoid them. How should they be read?" Chosen: "Admit the four by row (Recommended)" — "A dated text written after these runs were seen admits exactly these 4 variants with EE0162 and says why the seed's candidates missed it. Nothing else widens." Not taken: "Read them within the classes"; "Keep them regressions".

48b (2026-12-04, same time; Q-155-18, window 1's probe set s07/rv-corr/probes): Asked: "Window 1's own probe set (s07/rv-corr/probes) is listed as "no move" for SJL-15.5, but 7 of its probes move at commit 1, all toward the spec. Items 8 and 22 of k04-dynfn: Function("", "super.x") and Function("a = super()", "") now give a SyntaxError. Items 26, 45, 46, 60 and 61 of k06-early (super outside a method, `arguments` in a static block or field initialiser, all run through eval) now give a SyntaxError. In k09-gate-forms one message's wording changes. How should these be read?" Chosen: "Admit them by row (Recommended)" — "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens." Not taken: "Keep "no move" binding".

48c (2026-12-04, same time; Q-155-19, row 1's "dynamic functions unmoved" against PR-155-4): Asked: "Plan row 1 expects "dynamic functions unmoved" (PR-155-10). The library's check of a dynamic function's parameters and body is indeed unchanged: it keeps the model off. But the engine then compiles the assembled source with the compiler, and under PR-155-4 the compiler now parses with the model on. That compile is what makes Function("", "super.x") a SyntaxError (k04 items 8 and 22 in the last question). PR-155-4 and row 1's wording cannot both hold. Which reading stands?" Chosen: "Row 1 means the check (Recommended)" — "A dated reading says row 1's "dynamic functions unmoved" means the dynamic-function check (SharedSyntaxBridge.CheckDynamicFunction). The compile that follows is the compiler's own parse under PR-155-4, and its moves are admitted by row (the previous question)." Not taken: "Model off for that compile".

48d (2026-12-04, same time; Q-155-20, the compiler test with super in a non-method): Asked: "One Broiler.JS compiler test now fails: PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype. Its program writes `super.x` inside `run: function () {...}`, a plain function-valued property rather than a method. The spec makes that a SyntaxError, so the library now refuses it, while the test expects 9. It is not a closure-sensitive suite (part D) and the list does not name it. What should happen to the test?" Chosen: "Revise it to a method (Recommended)" — "In commit 1's follow-up, the test's property becomes the method `run() {...}`, with a dated comment quoting the old line. It still checks what it was written for: a super assignment targets the home object's prototype through the property cache. The revision is named in the dated text." Not taken: "Expect the SyntaxError"; "Delete the test".

Session readings under the 2026-10-18 direction at the same time (alternatives recorded): (h) the V046 defect of commit 1 (no caller records for an indirect eval's two requests, JSGlobal.cs:144-147 -> FastCompiler.RequestFor and DirectEvalSupport.ValidateIndirectEval) is fixed in a new commit 1a after commit 1 (never amend), with 48d's test revision, gated with steps a-e (alternative: fold it into commit 2); (i) commit 1's retention of the whole parse result by every FastCompiler (fixer's addendum D) is reduced in commit 1a to the callee-offset -> encoded caller records map MapDirectEvalCalls reads from the model once (a read of the model, not a second computation), if commit 1a's comparison shows no move from it (alternative: keep the retention and measure it at part J).

Answer 46a was owed a dated text before any run of part I (the session's record: "carried in a further dated text
before any part I run (with B-0's filing), quoting 46a verbatim"); this file carries it, so no further text is owed for
46a. Answers 48a to 48d are carried here as the session's record of them says ("carried in one dated text
s155/a0/texts/decision-rule-revised-2026-12-04b.md, quoting them verbatim, written after commit 1's runs were seen and
before commit 1a; it also carries 46a"). It changes no rule of Broiler.VM's or of any other bundle.

**The rule revised** is [`decision-rule.md`](decision-rule.md) as blob `0ea0ace2a2f2a180bbf037cdc84c35a4b4c9b77e`
(SHA-256 `61f73147e40ca4c8e59a3508239e92562449a95b2ce0efec08c7b6439adb0f12`), as revised on 2026-11-17 by
[`decision-rule-revised-2026-11-17.md`](decision-rule-revised-2026-11-17.md), blob
`e97aa70b71cd030b74905a5fd64601aa5b7de1be` (SHA-256 `28921ea017580b8d0aa93e13db0cdaff110b0920700b1330437b97afbbb27110`),
and on 2026-12-03 by [`decision-rule-revised-2026-12-03.md`](decision-rule-revised-2026-12-03.md) (SHA-256
`fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33`),
[`decision-rule-revised-2026-12-03b.md`](decision-rule-revised-2026-12-03b.md) (SHA-256
`5daa66329699310644630cf727e660203b1f4cb27543dbcfe6cf6c1e2cbd4922`),
[`decision-rule-revised-2026-12-03c.md`](decision-rule-revised-2026-12-03c.md) (SHA-256
`c9321be1e0b87ad26f9c9440736e3e2e0c77886518205a07e19d9249035a2fd4`) and on 2026-12-04 by
[`decision-rule-revised-2026-12-04.md`](decision-rule-revised-2026-12-04.md) (the owner's answers 44a and 44b; its
text's SHA-256 as logged at 2026-12-04T11:27:19Z, before A-3's first commit,
`e1ef476967e4ce9913b2ac128a1fcbb8b2aa307996ae62441655631e68e31215`). **This is the rule's sixth revision.** It revises
the revision of 2026-12-03c, as the revision of 2026-12-04 revised it, only where answers 46a and 48a to 48d say (items
1 to 5 below); the revisions of 2026-12-03, 2026-12-03b, 2026-12-03c and 2026-12-04 stand otherwise. The rule is quoted
whole at the end of this file, as the revision of 2026-11-17 quotes it, and no earlier file is edited, as the rule's
section "Revisions" requires. **Its name** is the rule's file name with `-revised-`, the date and the letter `b`, since
a revision of this date is already named; the name decides nothing.

**The rule commit is unchanged.** The revision of 2026-11-17 reads the rule commit as "the last commit on this branch
that changes `decision-rule.md` or this file, with the merge that brings it into the default branch" (its matter 3).
This file changes neither, so the rule commit stays `98f2590db19457972d3b2d6f58c26fbf78b991fb`, brought into the
default branch by `e4e45d3878f4af6ebf4d3bad287abbd1792e1254` (Broiler-Platform/Broiler.JS#1120), as the revisions of
2026-12-03c and 2026-12-04 say.

**When it was written, and what that makes it.** The rule's section "Revisions" reads, whole: "A rule revised after any
run it judges has been seen is a new dated file in this directory. It quotes this one whole and says it was written
afterwards, and its decision is then weaker evidence. A revision written before any run it judges, as the population of
part D may need, is a new dated file of the same kind, which says so." (`decision-rule.md:225-227`). No run of this rule
has been taken, so this file is written before any run it judges; but it is written after scratch runs were seen, A-2's
reference run at the base and commit 1's steps a to e, none of them a run of this rule, and the section names no such
run. The owner's answer 20 of 2026-11-27 marked a list written after a rehearsal, which is no run its rule judges
either, "as weaker evidence because it is written after the rehearsal"; Broiler.VM's bundle `sjl-15-001` filed the
owner's answers 26 to 31, given after scratch development comparisons were seen, in dated files that state when they
were written and do not settle whether that makes them weaker evidence; and the revision of 2026-12-04 did the same.
This file does the same: it states when it was written, and **whether its decision is weaker evidence because it was
written after those scratch runs were seen is left to the owner**. The statement of the revision of 2026-12-03c that its
kinds were bounded after A-0's dry run was seen "which is weaker evidence than a revision written before any search"
stands and is not reopened here.

## Why it is written

1. The revision of 2026-12-04 admits two exception messages of `FastCompiler.CreateClass.cs` by line at `783e5759` and
   names, not decides, whether a literal of the same text at another line of the after commit is one it admits (its
   item 1, "Named, not decided", lines 170-173, and its section "How it reads", lines 240-241). Answer 46a decides it.
2. SJL-15.5's commit 1 (the compiler parses with the shared library itself, with the model on) was compared in scratch
   with A-2's reference, and three kinds of move fell outside the hashed predeclared list
   (`SCRATCH/sjl-rest/s155/a0/list/predeclared.md`, SHA-256 `0cde59d397a0ff77c2e0d1ab9fa742fce4d6bae82c1cc2595097d6210965740f`,
   logged 2026-12-03T19:14:11Z), which says that such a move "stops the step and is reported" and that "the list is not
   rewritten after a comparison is seen (owner's answer 20: a list rewritten after the results is a reading the owner
   reserves)": four parse-corpus variants refused at P by a row outside their seed line's candidates (answer 48a);
   seven items and one message of window 1's probe set `s07/rv-corr/probes`, which the list gives "no move" (answer
   48b); and one compiler test that fails (answer 48d). Two of the probe items are moves of a dynamic function's
   outcome, which plan row 1's expectation "dynamic functions unmoved" and the compiler's parse with the model on
   (reading PR-155-4) cannot both hold (answer 48c).

## What changed

1. **Answer 44a's two literals, read at the after commit** (answer 46a).

   - **What item 1 of the revision of 2026-12-04 left open.** It reads: "SJL-15.5 changes
     `FastCompiler.CreateClass.cs`, so the two literals may stand at other lines at the after commit. Whether a literal
     of the same text at another line of that file at the after commit is one this item admits "by line" is not said by
     answer 44a's words, and this file does not decide it; it is named for the owner, to be answered before part I is
     read."
   - **As it now reads** (answer 46a's chosen text: "Admitted wherever those exact two literals stand in CreateClass.cs
     at the after commit (or the file the commit moves them to, named in the records). A third copy or a changed text
     is not admitted."): each of the two string literals the revision of 2026-12-04 admits by line,
     `"JSClassStaticPropertyValidator.Validate(KeyString) not found"` and
     `"JSClassStaticPropertyValidator.Validate(JSValue) not found"`, is admitted at part I wherever that exact text
     stands as a string literal in `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateClass.cs` at
     the after commit, at whatever line, or, where the after commit moves it out of that file, in the one file it moves
     it to, which the records of SJL-15.5 name with its path and line. *The session's reading*, which the owner may
     overturn: each literal is admitted once, so that a second occurrence of the same text anywhere at the after commit
     is "a third copy" and is not admitted; "the file the commit moves them to" is read of each literal alone, so the two
     may stand in different files if the records name both; and "a changed text" is any difference in the literal's
     characters, a changed interpolation or concatenation among them.
   - **Part I's MET line.** The words the revision of 2026-12-04 added to it ("; or one of the two string literals of
     `FastCompiler.CreateClass.cs` the revision of 2026-12-04 admits by line, listed as that revision says") are read
     with "by line" as this item reads it: at the line where the literal stands at the after commit, in that file or in
     the file the records name. *These words are the session's reading* of answer 46a, which the owner may overturn.
   - **Where they stand now.** At commit 1 (`9b31b903`), which does not change `FastCompiler.CreateClass.cs`, both stand
     where they stood at `783e5759`, at its lines 104 and 107. Where they stand at the after commit is for the records
     of SJL-15.5 to say, before part I is read.
   - **Nothing else widens**: no other literal, no other file but the one the records name, and no changed text. The
     revision of 2026-12-04's item 1 stands otherwise, and its "Named, not decided" is decided by this item.

2. **Four parse-corpus variants admitted by row, with row EE0162** (answer 48a). This item and item 3 admit entries
   beside SJL-15.5's predeclared list, not classes of this rule: they are written in the companion list
   `SCRATCH/sjl-rest/s155/a0/list/predeclared-addendum-2026-12-04b.tsv` (SHA-256 `d7e5d019030cf42613b16ee75b864fdb07dba94d849f8ed2d43253f05670fb8d`, logged with this text),
   and from its logging on "the hashed predeclared list" is `predeclared.md` with that addendum; `predeclared.md` is not
   edited.

   - **The variants**, as commit 1's step b gives them against A-2's reference (`ref/a`), each at configuration P
     accepted at `783e5759` and refused at `9b31b903` with the message `'super' keyword unexpected here`, the library's
     first and only diagnostic `JSE1603` (`super.outside-method`), **row EE0162** (`SemanticRows.cs`: "`super` in a
     Script's own code (clause 16.1.1)"); and at configuration K refused at both commits, its message moving from
     `'super' keyword is only valid inside a derived class constructor` to `'super' keyword unexpected here`:
     - `J000916` strict and sloppy (`executed = true; super();`, test
       `CompilerTests.Eval_Early_Errors_For_Invalid_Control_Flow_And_Super_Match_Test262`);
     - `J001961` strict and sloppy (`(() => super())();`, test
       `CompilerTests.Compile_Syntax_Errors_Are_Reported_For_Strict_And_Direct_Eval_Cases`).
   - **How part C reads them.** As this rule reads any P move: class E by row EE0162, K refusing at both commits (EE0162
     is in `corrections/class-e.tsv` and `class-t.tsv`), K's message move class M; the draft classifier read them so.
     Answer 48a admits them to the list; it changes no class of the rule.
   - **Why the seed's candidates missed EE0162** (the session's reading of the records, which the owner may overturn).
     The list's section 3.1 seeds part C's P moves from SJL-15.2 stage 8's check 3b: its digest mode records only that a
     line moved from accepted to refused, not by which row, and each moved line's candidate rows are those its bound
     (`expected-a2r-bound.tsv`) gives the line's group from bundle `sjl-13-001`'s classification, "candidates, not the
     one row", read in configuration V; check 3b's harness gave an exact row only for the lines outside the bound.
     Bundle `sjl-13-001`'s classification expects these four lines `semantics-only`, and the bound's candidates for
     them (EA0004, EE0015, EE0076, EE0077, EE0093, EE0104, EE0105, EE0106, EE0119, EE0120, EE0121, EE0124, EE0126,
     EE0131, EE0139, EE0142, EE0152, EE0153, EP0018) are the rows whose message identifier is
     `super.call.outside-derived-constructor`: a SuperCall in eval code, in ShadowRealm's code, in a function's
     parameters or body, in a method, a field initialiser or a static block.
     EE0162, whose identifier is `super.outside-method`, is not among them, nor is a Module's EE0172 (the list's section
     3.6 names these two as the rows some groups lack). A SuperCall in a Script's own code, at its top level
     (`J000916`) or in an arrow there (`J001961`), is reported by EE0162, `super` in a Script's own code, and by no
     SuperCall row. So the seed named the lines as moving, correctly, but not the row the library gives them. The aid's
     base run (A-3, at `783e5759`, before commit 1 was made) already gave these four `JSE1603`, so no version of commit
     1 could avoid them.
   - **Nothing else widens** (answer 48a: "Nothing else widens"): every other P move must be a seed line with its first
     row among its candidates, as section 3.1 says; no other row is added to these four lines' candidates.

3. **Window 1's probe set: seven items and one message admitted by row** (answer 48b). The list's section 6 gives
   window 1's probe sets "no move" but under K14. In the set `s07/rv-corr/probes`, run by A-2's form of the window-1
   runner, three programs moved at commit 1, every move toward the specification; each is listed in the companion list
   with its file and SHA-256, its item (0-based, in the order the program's array lists it), its answer at `783e5759`
   and at `9b31b903`, and its row:
   - `k04-dynfn.js` item 8, `Function("", "super.x")`: `no` (accepted) to `SyntaxError`, row EE0075;
   - `k04-dynfn.js` item 22, `Function("a = super()", "")`: `Error` to `SyntaxError`, row EE0076;
   - `k06-early.js` item 26, `function f6(){ super.x }` by an indirect eval: `ok` to `SyntaxError`, row EE0075;
   - `k06-early.js` item 45, `class A5 { static { arguments } }` by an indirect eval: `ok` to `SyntaxError`, row EE0138;
   - `k06-early.js` item 46, `class A6 { x = arguments }` by an indirect eval: `ok` to `SyntaxError`, row EE0130;
   - `k06-early.js` item 60, `class A9 { constructor(){ super() } }` by an indirect eval: `ok` to `SyntaxError`, row
     EE0121;
   - `k06-early.js` item 61, `({ m(){ super() } })` by an indirect eval: `ok` to `SyntaxError`, row EE0015;
   - `k09-gate-forms.js`, the program's uncaught SyntaxError (from the direct eval `(o) => #q in o` in class `Q3`'s
     static computed key), its message only: `Private name is not declared in an enclosing class` to
     `Private field '#q' must be declared in an enclosing class`, message id `class.private-name.undeclared`, row
     EA0009; the same SyntaxError, class M's form.

   **The rows are the session's reading**, which the owner may overturn: the window-1 runner records each item's error
   name only, so each row is read from the library's source at `783e5759` (`Broiler.ECMAScript.Frontend`, which
   SJL-15.5 does not change: `DeclarationsWalk.cs`, `FunctionRows`, `MethodCallRow` and `ProgramSemantic`, and
   `SemanticRows.cs`), for the source each item compiles: the dynamic function's assembled source
   (`JSFunction.cs:1341`, a function expression) for the two `k04-dynfn.js` items, and eval code for the others. Answer
   48b's chosen text names the rows by kind, "(EE0162, EE0131/EE0138's kind)": a `super` outside a method, and
   `arguments` in a static block or field initialiser; the rows above are those kinds' rows for each item's place
   (EE0075, EE0076, EE0121 and EE0015 for a `super` in a function's body or parameters or in a method that admits no
   SuperCall; EE0138 for a static block's `arguments` and EE0130, not EE0131, for a field initialiser's). The companion
   list's rows were checked against commit 1's step d outputs (`a3/c1/d/probes-w1/answers.tsv` against
   `ref/d2-r2/probes-w1/answers.tsv`): no other file of window 1's sets moved, and no other item of these three.
   **Nothing else widens**: every other window-1 probe stays "no move" but under K14.

4. **Plan row 1's "dynamic functions unmoved" is the check** (answer 48c). SJL-15.5's plan expects of its first code
   commit "`ModuleSourceAnalysis`, dynamic functions and token chains unmoved" (reading PR-155-10; the list's section
   3.5: "dynamic functions (`CheckDynamicFunction`)"). *As it now reads*: "dynamic functions unmoved" means the
   dynamic-function check, `SharedSyntaxBridge.CheckDynamicFunction`, which keeps the model off; the compile of the
   assembled source that follows it (`JSFunction.cs:1377`, `CoreScript.Compile`) is the compiler's own parse under
   reading PR-155-4, with the model on, and its moves are admitted by row as item 3 lists them (`k04-dynfn.js` items 8
   and 22). Nothing else of row 1's expectation changes, and the model is not turned off for that compile (answer 48c's
   option not taken, "Model off for that compile").

5. **The compiler test's revision, named** (answer 48d). The test
   `Broiler.JavaScript.Compiler.Tests.PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype`
   failed at commit 1: its program writes `super.x` inside `run: function () {...}`, a property whose value is a
   function expression, which the library refuses at the parse (a SuperProperty in a function's body, row EE0075 by the
   session's reading, as item 3 reads it), where the test expected `9`. It is revised **in commit 1a**, the commit after
   commit 1 (never amended): the property becomes the method `run() {...}`, with a dated comment quoting the old line,
   and nothing else in the test changes. It still checks what it was written for: a super assignment targets the home
   object's prototype through the property cache. The test is not one of the closure-sensitive suites part D reads
   (`inputs/closure-suites.txt`), so `decision-rule.md:136`'s listing of revised tests does not reach it; it is named
   here as answer 48d's chosen text says ("The revision is named in the dated text").

6. **The session's readings (h) and (i), recorded with answers 48a to 48d** (quoted above; the session's, which the
   owner may overturn): (h) commit 1a fixes commit 1's defect named V046 (an indirect eval's two requests passed no
   list of caller's records, so the model of the eval code gave none to the direct evals inside it, and probe
   `V046-EA0006` did not move as the list allows) and carries answer 48d's test revision, gated with steps a to e; (i)
   commit 1a reduces what every compiler keeps of its parse to the map from a direct-eval call's callee offset to its
   encoded caller's records, read from the model once, if commit 1a's comparison shows no move from it. Neither is a
   class or a row of this rule; both are named here because answer 48d's revision lands in the same commit.

7. **Nothing else changes**: parts A to J; every line of the revisions of 2026-12-03, 2026-12-03b, 2026-12-03c and
   2026-12-04 but where items 1 to 5 say; the header, the classes E, T, C1 and M and their tables; the commits the rule
   names; and `predeclared.md`, which stays as hashed.

## What it does not admit

- A third copy of either of answer 44a's literals, a changed text of either, or either in a file the records do not
  name.
- Any parse-corpus move other than the four variants item 2 lists, or any other row for them.
- Any window-1 probe move other than the eight item 3 lists, or another answer for them.
- Any move of a dynamic function's check (`SharedSyntaxBridge.CheckDynamicFunction`).
- Any other revised test, or any other change to the revised one.

## How it reads

- **By row, and nothing wider.** Answers 48a and 48b admit listed variants and items with their rows; they admit no
  kind. Answer 46a admits two literals by their text in one named file each.
- **It is written after scratch runs were seen.** A-2's reference run and commit 1's steps a to e were seen before it
  was written; it says so, and leaves to the owner whether that makes its decision weaker evidence.

## What it decides, and what it does not

- **It decides** how the revision of 2026-12-04's two literals are read at the after commit; that the four variants of
  item 2 and the eight probe items of item 3 are admitted by row beside the predeclared list; that plan row 1's
  "dynamic functions unmoved" means the dynamic-function check; and it names the revision of
  `ASuperAssignmentStillTargetsTheHomeObjectsPrototype` made in commit 1a.
- **It does not change** any class, table, tolerance or bound of the rule or of its earlier revisions, and adds no row
  to the corrections.
- **It is written before any run of part I and before commit 1a**: in the words of the rule's section "Revisions", "a
  new dated file of the same kind, which says so".
- **It does not decide** whether its decision is weaker evidence; that is the owner's. The session's readings it labels
  are the owner's to overturn.
- **It takes no reading** of any part and declares nothing met.
- **The alternatives not taken** in answers 46a and 48a to 48d are the owner's, quoted above.

## The rule, quoted whole as it stood when this revision was written

````markdown
# Bundle SJL-15-001's decision rule: Broiler.JS on the shared semantic model, judged by test262 per path, by the model merges' identity, by the parse corpus across the cut-over, by the closure-sensitive suites, by the `semantics` vectors, by the home's three clauses, by fuzzing, by the deletion search and by this engine's compile measurement

**Written:** 2026-11-17, at milestone SJL-15 (work package SJL-15.1, Broiler.JS's half) of the shared JavaScript
libraries programme, with this repository's `docs/roadmap/SharedLibraries.md` sections "Static semantics (SJL-15.1)" and
"Shared static semantics (SJL-15)" and Broiler.VM's JSD-0088, before any change it judges exists: no semantic model
beyond the declarations walk SJL-13.2 began, no model merge, no cut-over of this engine's compiler and no deletion.
Committed in the same change: [`corrections.md`](corrections.md) with its tables (the classes E and T and the corrections,
each by row, before any run), [`inputs/closure-suites.txt`](inputs/closure-suites.txt) (part D's suites), and this
engine's column of the correspondence, [`correspondence-broiler-js.md`](correspondence-broiler-js.md), with its probes.
**Milestone judged:** SJL-15, `Broiler.VM/docs/javascript-shared-libraries/milestones/sjl-15-static-semantics.md`: its
home clauses 1 ("The semantic model is implemented under the contract."), 2 ("Every catalogue row is covered.") and 3
("Rule SL9 and the Native AOT probe pass."), and its Broiler.JS clauses 10 ("Its scope analysis and its scattered early
errors are gone, and the compiler reads no bridged tree.", as revised at SJL-14.1 by decision D41) and 11 ("test262 per
path meets the rule. Every correction is listed."); and SJL-15.6's items for this engine: its closure-sensitive suites,
fuzzing and its own measurement. **Owner:** the Broiler.JS maintainer. **Reviewer:** none. Every role this rule names
is held by one person (the programme records this as Broiler.VM's exception EX-30), and this rule does not claim that
anyone independent has read it.

**What this file is.** Ten predeclared decisions, one per part, each of one evidence class. Part A is template T2, part E
template T3 and part J template T5; part B is an identity, part C the parse corpus across the cut-over with bundle
`sjl-12-001`'s tool, part D the closure-sensitive suites, part F the home's clauses 1 and 2, part G the home's clause 3,
part H fuzzing (layer L9) and part I the deletion search. Each part decides alone, and no part reads another's verdict.
It holds no figure: where a count matters, it names the file that fixes it. The bundle has a `manifest.json` at its
evidence step (decision D56).

**SJL-13's and SJL-14's rules, applied to the semantic half.** The milestone's SJL-15.1 says "The rules are those of
SJL-13 and SJL-14, applied to the semantic half". This rule reads that so: bundle `sjl-14-001`'s parts A (test262 per
path), B (identity), D (the parse corpus across the cut-over), J (fuzzing), K (the deletion search) and I (the
measurement) are applied to SJL-15.5's cut-over, each named below where it applies, with its classes; bundle
`sjl-13-001`'s parts B (the vectors at library level), C (determinism), D (the Native AOT probe), E (the rules) and H
(the contract's checklist) are applied to the model at the library commit for the home's clauses. **Decision D52 binds
SJL-15.2's model merges**: before this engine's SJL-14 cut-over (window W2 of bundle `sjl-14-001`), each is a dark
window of SJL-14, judged by part B of bundle `sjl-14-001`'s rule, not by this one.

**The correspondence this rule classifies by** is Broiler.VM's `docs/evidence/sjl-15-001/correspondence.md`, its rows
named by their letters (SC, DE, AB, FF, RS, LB, PN, MR, NE, FC, EE, SL), with this engine's column as
[`correspondence-broiler-js.md`](correspondence-broiler-js.md) gives it (decision D-js-column).

**The classes** (decisions D45 and D64, its second half, as decision D-js-timing lists them), named before any run with
their rows in [`corrections.md`](corrections.md):
- **E, early-error stage** - an input this engine accepts at entry point P (the parse alone, through the bridge or, after
  SJL-15.5, the library) at the base and refuses at P after, refusing it at K (the whole compile) at both, with a
  SyntaxError whose shared code is a `semantics` row of the stage table that this engine checks in a compiler stage
  ([`corrections/class-e.tsv`](corrections/class-e.tsv)). The model reports at the parse what this engine checked only
  in its compiler.
- **T, timing** - an input or test262 row whose SyntaxError, of a row of
  [`corrections/class-t.tsv`](corrections/class-t.tsv), this engine raised at the base after other code had run, or not
  at all, and raises after before any of the program runs: the rows whose site is `FastCompiler.EarlyErrors`, a `Visit*`
  method or `DirectEvalSupport`, which run as a function body is compiled or when eval runs, and the rows this bundle's
  probes show raised late or not at all.
- **C1, correction** - a difference where the model follows the pinned text and this engine did not, by a row of
  [`corrections/corrections.tsv`](corrections/corrections.tsv): the `semantics` rows this engine checks nowhere, the
  rows its probes show answered with another error than a SyntaxError, and the rows of this engine's column whose class
  is a correction of Broiler.JS; each listed with its row and in `Broiler.JS/CHANGELOG.md` at the cut-over (decision
  SJL-D-16 (a)). A C1 difference that no row explains is a finding against the correspondence and a regression.
- **M, message** - a refusal with the same exception type at the same entry point whose message differs, each listed in
  a generated message table with both texts (decision D46).

**The product paths** (decision D42): `Broiler.JS/` except `Broiler.JS/benchmarks/` and `Broiler.JS/CHANGELOG.md`,
`Broiler.ECMAScript/` outside `Broiler.ECMAScript/docs/`, and the root's `Directory.Packages.props`,
`Directory.Build.props`, `Directory.Build.targets`, `global.json` and `NuGet.config`.

**The commits, named before they exist.**
- **The rule commit** carries this file.
- **A model commit** is a default-branch merge of SJL-15.2 that changes `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*/`.
  It descends from the rule commit, from Broiler.VM's SJL-15.1 rule (merged in Broiler-Platform/Broiler.VM#214) and from
  the corpus revision that adds the `semantics` vectors. Before W2 it is a dark commit of bundle `sjl-14-001`, judged
  there; after W2 it is judged by part B here, against its first parent. None lands while SJL-11.5's bases are held
  (bundle `sjl-11-001`'s README, decision D16).
- **The library commit** is the last model commit before the base commit, at which the home's clauses are judged
  (parts F and G), as bundle `sjl-13-001` judged the syntax half at its library commit.
- **The after commit** is the default-branch merge that lands SJL-15.5, one merge: the compiler on the shared tree and
  the model, and the deletion list of [`dispositions.md`](dispositions.md) deleted. **The base commit** is its first
  parent, which descends from the rule commit, from W2 of bundle `sjl-14-001` and from the library commit; the after
  commit is the only first-parent commit that carries any part of SJL-15.5.
- If SJL-15.5 had to land in more than one merge, each is named in this bundle, its base is the first one's first
  parent, and its after runs are taken at the last one.
- Hosted runs are dispatched at any time after their commits exist; local runs are taken from a clean `git archive` of
  each commit they name.

A part whose base was taken at any other commit, or whose commits fail those conditions, is void. **No run is taken
before the base it names exists**: an output taken at another commit, a "before" output at the rule commit among them,
is not a run of this rule and decides nothing.

## Part A - test262 parity per path, in UTC, with negative tests (template T2; clause 11)

```rule
evidence class: conformance parity (not a measurement)
population, configuration, comparison and timeouts: bundle sjl-14-001's part A's, at the base commit and the after commit of this rule
admitted difference classes:
  C1 correction - a row failing at the base that passes after, explained by a row of corrections/corrections.tsv; listed with its path, its variant and its row, and in the changelog; a C1 row that none explains is a finding against the correspondence and is a regression
  T timing (decision D64, its second half) - a negative row failing at the base that passes after because the SyntaxError of a row of corrections/class-t.tsv, which this engine raised late or not at all, is raised before evaluation; listed with its path, its variant and its row
no C3 and no C5: no limit moves at SJL-15.5, and no data, pin or policy
every other difference is a regression, including a row that passes at the base and fails, times out or is skipped after
MET if and only if both runs are complete (every expected shard reported, one suite revision, one shell, every shard in the zone, includeNegative true in both), the two runs' host-zone records read alike, the script finds them comparable, and every changed verdict is in C1 or T and is listed.
NOT MET otherwise; and if the two runs' host-zone records differ, the part is not judged until the base is taken again at the same commit in the after run's zone record.
```

## Part B - a model commit's identity after W2

```rule
evidence class: identity (not a measurement)
population: every input and variant of conformance/parse/corpus.manifest
configuration: bundle sjl-12-001's tool, byte-unchanged and built as bundle sjl-14-001's rule says, in Release against each commit's projects, on one thread with a 256 MB stack, no LANG and TZ=UTC: entry points P and K, and the --dump mode, at each model commit after W2 and at its first parent; and every test project of Broiler.JS.slnx at the model commit by its CI run
comparison: per input, variant and entry point, the outcome, the exception type and the message; per input, the dumps' hashes
admitted difference classes: none
MET if and only if, at every model commit after W2, both runs are complete and identical in every field, and the commit's CI run of every test project passed.
NOT MET otherwise.
```

**How it is read.** Until SJL-15.5 this engine's compiler reads none of the model, so a model merge after W2 that moves
any of its outcomes has moved the parse it reads, and is not a model merge but a change of the syntax half.

## Part C - the parse corpus across the cut-over

```rule
evidence class: conformance parity (not a measurement)
population: part B's
configuration: bundle sjl-12-001's tool, as part B builds it, at the base commit and at the after commit, entry points P and K, and the --dump mode
completeness: every input and variant at both entry points at both commits; the manifest's digest equal
controls: a copy of the base report with one outcome flipped and one message changed, which the comparison must report as two differences; retained
comparison: scripts/compliance/compare_parse_corpus.py, per input, variant and entry point: outcome, exception type and message; per input, the dump hashes
admitted difference classes: C1, E, T and M, each by the rows corrections.md lists
every other difference is a regression
MET if and only if both runs are complete, the control is reported, and every difference is in C1, E, T or M and is listed.
NOT MET otherwise.
```

## Part D - the closure-sensitive suites (SJL-15.1's "Broiler.JS's closure-sensitive suites")

```rule
evidence class: conformance (not a measurement)
population: every test of the test classes inputs/closure-suites.txt names, as the base commit holds them
configuration: dotnet test of each named test project in Release, filtered to the named classes, from a clean git archive of the base commit and of the after commit, TZ=UTC with no LANG
comparison: per test, its result at the base against the after commit
admitted difference classes: a test the after merge revises is listed with its diff, and must assert at the after commit what it asserted at the base, but where its assertion is of an outcome a row of corrections.md moves (C1, E, T or M), each such test listed with the class and the row
every other difference is a regression, a test that fails or is skipped at the after commit among them
MET if and only if every test passes at both commits, every revised test is listed and asserts what it did but for a listed class, and no test of the named classes is deleted.
NOT MET otherwise.
```

**How it is read.** The milestone names "Broiler.JS's closure-sensitive suites" without listing them. `inputs/closure-suites.txt`
names them, from a search of the test file names at `6fda6ca4` for "closure", "captur" and "scope", completed by reading
each test class whose subject is a fact the model moves into the compiler: `arguments`, a separate variable environment,
direct `eval`, `with`, labels and private names. A test class added later is not in the population unless a dated
revision of this rule, written before the base commit exists, adds it.

## Part E - the `semantics` vectors at engine level (template T3, decision D61)

```rule
evidence class: conformance (not a measurement)
population: every vector of the semantics area at the corpus revision the base commit holds
configuration: Broiler.JS/Broiler.JavaScript.Vectors.Tests's engine-level run, TZ=UTC with no LANG, at the base commit and the after commit, from a clean git archive of each
controls: a copy of one semantics vector's expected outcome changed to this engine's opposite answer; the run must report it as a difference; retained
comparison: per vector, the verdict at the base against the verdict after
admitted difference classes: C1 - a vector whose verdict is classified-divergence at the base and match after, listed with its row of the correspondence; a divergence field that no longer holds is retired by the next corpus revision (decision D61, the route the syntax vectors took)
every other change is a regression, including a vector that matches at the base and does not after
MET if and only if every vector's verdict after is match or classified-divergence, every change is in C1 and is listed, and the control is reported.
NOT MET otherwise.
```

## Part F - the model under the contract, and every catalogue row covered (home clauses 1 and 2)

```rule
evidence class: code fact and library-level conformance (not a measurement)
population: the model's public surface at the library commit; every row of Broiler.ECMAScript/docs/frontend/stages.tsv whose stage is semantics; the semantics vectors at the corpus revision the library commit holds
configuration: at the library commit, from a clean git archive: the contract's checklist as bundle sjl-13-001's part H reads it, applied to the facts the milestone lists (scopes and their kinds, declarations and conflicts, Annex B.3.3 aliases, per-function flags, reference resolution with dynamic markers, labels and jump targets, private-name environments, module records, named-evaluation names, free names and captures, and every early error); a listing, per semantics row, of the library's site that reports it, read from the library's code and its stage table; and Broiler.ECMAScript.Conformance.Tests' library-level run, whose adapter answers a semantics vector's refusal or acceptance where the model decides it
controls: a scratch copy of the library commit in which the model reports no diagnostic for one semantics row the vectors refuse; the library-level run must report that row's vectors as differences; reverted
comparison: per fact, the public member that answers it; per row, its site; per vector the adapter answers, its verdict
MET if and only if every fact has a public member and no public type names an engine type, every semantics row has a site in the library or is named, with its reason, as no row the model can report (the stage table's rows that only a run reaches, EA0006 to EA0008), every vector the adapter answers matches, and the control is reported.
NOT MET otherwise.
```

## Part G - rule SL9 and the Native AOT probe (home clause 3)

```rule
evidence class: rule runs and publish (not a measurement)
population and configuration: bundle sjl-13-001's parts C (determinism, by rule SL9 and three runs of the parse corpus in two orders and on two threads) and D (the Native AOT probe) at the library commit, the model's side tables included in what the determinism runs compare
MET if and only if both are MET as bundle sjl-13-001's rule defines them, read at the library commit.
NOT MET otherwise.
```

## Part H - fuzzing (layer L9)

```rule
evidence class: robustness (not a measurement)
population: the seeds of bundle sjl-14-001's inputs/fuzz-seeds.txt, each with its goal, its count of mutants and the time bound per compile, and the semantics vectors' scripts as seeds of their own, with the same count and bound
configuration: bundle sjl-14-001's part J's session, at the after commit in Release
reading: each mutant is accepted, or refused with a SyntaxError; a finding is any other exception type, a lost process or a compile past the bound
controls: a scratch copy in which the compiler throws on one model fact the seeds reach; the session must report a finding; reverted
MET if and only if no finding is reported and the control is reported.
NOT MET otherwise.
```

## Part I - the deletion search (clause 10)

```rule
evidence class: code fact (not a comparison)
population: SJL-15.5's deletion list member by member as dispositions.md lists it, and "the compiler reads no bridged tree": no reference from Broiler.JS/Broiler.JavaScript.Compiler/ to the bridge (Broiler.JavaScript.Parser/Bridge/) or to a type the bridge builds
configuration: the deletion search script, committed to the bundle with the after commit's change, as bundle sjl-14-001's part K runs its search: at the after commit, over Broiler.JS/ and Broiler.ECMAScript/ outside docs/, each listed member's declarations and references, and the compiler project's references to the bridge, every hit listed with its file and line
controls: a scratch copy of the after commit in which one deleted member is declared again and one compiler file calls the bridge; the search must report both; reverted, and the revert checked
MET if and only if no listed implementation is found, every hit is a member dispositions.md keeps as an obsolete facade over the model, the compiler reads no bridged tree, and both controls are reported.
NOT MET otherwise.
```

## Part J - this engine's compile measurement (template T5; decision D-measure)

```rule
evidence class: measurement
population: the workloads of bundle sjl-14-001's inputs/workloads, as committed with that rule; quantity: the time from source text to the compiled delegate, measured on the calling thread
arms: B the base commit's build; A the after commit's; A-again, the A/A lane
configuration: the harness Broiler.JS/docs/roadmap/Measurement.md names, on the lane the bundle names with its effective configuration; interleaved arms; repetitions and warm-up as Measurement.md fixes them; each lane's condition, that every workload compiles to the outcome the base gives, checked before and after
quantity, noise floor and comparison: Q the median per workload and arm; N = |Q(A) - Q(A-again)|; D = Q(A) - Q(B) against N
lane: the part is judged only on a controlled lane as Measurement.md requires; on a lane that is not controlled the part is void - neither MET nor NOT MET - and its runs are retained and recorded as void
MET if and only if the lane is controlled, every condition passes, and for every workload D <= N.
NOT MET if and only if the lane is controlled and a condition fails or some workload has D > N.
```

**What part J decides.** No gate clause: SJL-15's exit gate has no measurement clause and none is added (decision
D-measure). The part is a rule part, as bundle `sjl-14-001`'s part I is, and on a lane that is not controlled it is void.
No speed claim.

## Revisions

A rule revised after any run it judges has been seen is a new dated file in this directory. It quotes this one whole
and says it was written afterwards, and its decision is then weaker evidence. A revision written before any run it
judges, as the population of part D may need, is a new dated file of the same kind, which says so.

## What this file does not decide

- **Clause 10's code fact beyond part I**, read from the tree at the after commit, which the bundle retains.
- **Broiler.VM's clauses 4 to 9**, which Broiler.VM's bundle `sjl-15-001` judges.
- **The model's design in detail**, SJL-15.2's under JSD-0080's contract.
- **Each publication of the shared stream**, the owner's (JSD-0083's decision D30).
- **A speed claim of any kind.**
````
