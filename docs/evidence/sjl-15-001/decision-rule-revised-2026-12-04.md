# Bundle SJL-15-001's decision rule (Broiler.JS), revised on 2026-12-04, after A-2's reference run was seen and before any run of part I: two exception messages of the class lowering admitted by line in place of a clause of kind I-b, and five readings of the revision of 2026-12-03c kept, as the owner's answers 44a and 44b of 2026-12-04 name, and nothing wider

**Written:** 2026-12-04, at milestone SJL-15 (work package SJL-15.5, before its branch holds any commit), read at
Broiler.JS `783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45). It is
written **after A-2's reference run at the base `783e5759` was seen**, and **before any commit of SJL-15.5, any scratch
comparison of SJL-15.5's change and any run of part I**: nothing of SJL-15.5's change has been written, built or run.
A-2's reference run was taken in scratch, outside this bundle, from a clean `git archive` of `783e5759`, in short steps
one at a time, from 22:24:21Z on 2026-12-03 to 00:18:29Z on 2026-12-04: the parse-corpus tool of bundle `sjl-12-001`
(`docs/evidence/sjl-12-001/tools/parse-corpus/`) at the configurations P and K and with `--dump`; the test classes
[`inputs/closure-suites.txt`](inputs/closure-suites.txt) names; the compiler, parser and integration test projects; the
engine-level vectors; this bundle's probes (`probes/run_probes.sh`) and window 1's probe sets; and three subsets of
test262 (eval code, class elements, annexB) with `scripts/compliance/run_test262.py`, in both variants, without and
with negative tests. A verifier took each step again from 05:24Z on 2026-12-04 and found the same answers. That run is
no run of this rule and decides nothing: the rule reads "**No run is taken before the base it names exists**: an
output taken at another commit, a "before" output at the rule commit among them, is not a run of this rule and decides
nothing." (`decision-rule.md:81-83`), and SJL-15.5's base commit does not exist. Seen before it was written, besides
that run and its verification: the revisions of 2026-12-03 (`decision-rule-revised-2026-12-03.md`), 2026-12-03b
(`decision-rule-revised-2026-12-03b.md`) and 2026-12-03c (`decision-rule-revised-2026-12-03c.md`) and what each says
it saw; the reviews of A-2's stage, which found the contradiction answer 44a settles and named the readings answer 44b
keeps; and readings of this repository's tree at `783e5759` by `git show`. **Owner:** the Broiler.JS maintainer.
**Reviewer:** none; every role is one person (the programme's EX-30), and this revision does not claim that anyone
independent has read it.

**When it was fixed, and when it is filed.** This text was fixed, and its SHA-256 logged with the time, before A-3's
first commit, its first build and its first scratch comparison. It is filed byte-identical to the text so logged, with
the revision of 2026-12-03c, on a records branch that merges before the base commit exists, so that the logged SHA-256
shows that nothing in it was changed after any SJL-15.5 scratch run or scratch comparison taken between its logging and
its filing; those runs and comparisons are seen as they are taken.

**Whose decision.** This revision is filed by the owner's answers 44a and 44b of 2026-12-04, answers of the owner's
own, not ones taken under the owner's direction of 2026-10-18, given after A-2's reference run at `783e5759` was seen
and before any commit of SJL-15.5, any scratch comparison of SJL-15.5's change and any run of part I. Each is quoted
exactly as the session's record of the owner's answers holds it: the question, the chosen option's label and text, and
the labels of the options not taken. Everything this file says beyond those words, namely the words that bring the two
literals into part I's MET line, how the revision of 2026-12-03c's counts, its kind I-b's list and that kind's *Not
taken* read beside the two literals, and where in that revision each kept reading stands and which hits it bears on, is
the session's reading of the chosen options, taken under the owner's direction of 2026-10-18 and labelled where it
stands, and the owner may overturn it.

Answer 44a (2026-12-04, after A-2's reference run was seen; Q-155-14, 42a's I-b): Asked: "SJL-15.5's dated text for
your answer 42a (hashed before any run) has a contradiction. Its kind I-b admits 'an exception message no message table
holds' (CreateClass.cs:104 and :107). But its 'what it does not admit' list excludes 'a string literal that is a
message text'. Your question had counted these two among the 13 'non-message string literals'. The reference run has
now been seen, so any fix is a rule reading after runs. How should it be fixed?" Chosen: "Admit the two by line
(Recommended)" — "A dated addendum drops that clause from I-b and admits CreateClass.cs:104 and :107 by line. It says
the question called them non-message although they are message texts no message table holds. Nothing else widens." Not
taken: "Keep the wider kind"; "Do not admit them".

Answer 44b (2026-12-04, after A-2's reference run was seen; Q-155-15, 42a's session readings): Asked: "The same 42a
text settles five things as the session's own readings, beyond your question's words: (1) the FastParser namespace
segment (CompilerAssemblyInitializer.cs:2), which the question never named; (2) I-c also covers #endregion; (3) I-a
covers all of data/; (4) '.NET' is read two ways (as a namespace in I-d, and in reading R-2); (5) System.Dynamic is 2
hits, while the question gives no count. Do you keep these readings?" Chosen: "Keep all five (Recommended)" — "Record
them in the addendum as confirmed by you after the reference run was seen. Part I reads them as the text says." Not
taken: "Keep only named ones"; "Strike all five".

This file is the dated addendum answer 44a's chosen option names, and it records answer 44b as that option says. It
changes no rule of Broiler.VM's or of any other bundle.

**The rule revised** is [`decision-rule.md`](decision-rule.md) as blob `0ea0ace2a2f2a180bbf037cdc84c35a4b4c9b77e`
(SHA-256 `61f73147e40ca4c8e59a3508239e92562449a95b2ce0efec08c7b6439adb0f12`), as revised on 2026-11-17 by
[`decision-rule-revised-2026-11-17.md`](decision-rule-revised-2026-11-17.md), blob
`e97aa70b71cd030b74905a5fd64601aa5b7de1be` (SHA-256 `28921ea017580b8d0aa93e13db0cdaff110b0920700b1330437b97afbbb27110`),
and on 2026-12-03 by [`decision-rule-revised-2026-12-03.md`](decision-rule-revised-2026-12-03.md) (the owner's answers
41c, 41d, 41e and 41g; its text's SHA-256 as logged before any SJL-15.5 scratch run,
`fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33`),
[`decision-rule-revised-2026-12-03b.md`](decision-rule-revised-2026-12-03b.md) (PR-155-15 and PR-155-14; SHA-256
`5daa66329699310644630cf727e660203b1f4cb27543dbcfe6cf6c1e2cbd4922`) and
[`decision-rule-revised-2026-12-03c.md`](decision-rule-revised-2026-12-03c.md) (the owner's answer 42a; its text's
SHA-256 as logged before any SJL-15.5 scratch run, `c9321be1e0b87ad26f9c9440736e3e2e0c77886518205a07e19d9249035a2fd4`).
**This is the rule's fifth revision.** It revises the revision of 2026-12-03c only where answer 44a says (item 1
below); the revisions of 2026-12-03, 2026-12-03b and 2026-12-03c stand otherwise, and answer 44b changes none of their
words (item 2). The rule is quoted whole at the end of this file, as the revision of 2026-11-17 quotes it, and no
earlier file is edited, as the rule's section "Revisions" requires. **Its name** is the rule's file name with
`-revised-` and the date, since no revision of this date is named yet; the name decides nothing.

**The rule commit is unchanged.** The revision of 2026-11-17 reads the rule commit as "the last commit on this branch
that changes `decision-rule.md` or this file, with the merge that brings it into the default branch" (its matter 3).
This file changes neither, so the rule commit stays `98f2590db19457972d3b2d6f58c26fbf78b991fb`, brought into the
default branch by `e4e45d3878f4af6ebf4d3bad287abbd1792e1254` (Broiler-Platform/Broiler.JS#1120), as the revision of
2026-12-03c says.

**When it was written, and what that makes it.** The rule's section "Revisions" reads, whole: "A rule revised after any
run it judges has been seen is a new dated file in this directory. It quotes this one whole and says it was written
afterwards, and its decision is then weaker evidence. A revision written before any run it judges, as the population of
part D may need, is a new dated file of the same kind, which says so." (`decision-rule.md:225-227`). No run part I
judges has been taken, so this file is written before any run it judges; but it is written after a scratch run at the
base was seen, A-2's reference run, which is no run of this rule, and the section names no such run. The owner's
answer 20 of 2026-11-27 marked a list written after a rehearsal, which is no run its rule judges either, "as weaker
evidence because it is written after the rehearsal"; and Broiler.VM's bundle `sjl-15-001` filed the owner's answers 26
to 31, given after scratch development comparisons were seen, in dated files that state when they were written "so
that its reader can weigh it" and do not settle whether that makes them weaker evidence. This file does the same: it
states when it was written, and whether its decision is weaker evidence because it was written after a scratch run was
seen is left to the owner. The revision of 2026-12-03c's own statement that its kinds were bounded and its readings
settled after A-0's dry run was seen, "which is weaker evidence than a revision written before any search" (its section
"How it reads", lines 316-318), stands and is not reopened here.

## Why it is written

The revision of 2026-12-03c (its item 1, kind I-b, lines 210-223) admits words "inside a string literal of code that
is not a message text answer 41e's kind admits", naming among its forms "an exception message no message table holds",
and lists under that kind `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateClass.cs:104` and
`:107` at `783e5759`, each "an exception message held by no message table". Its section "What it does not admit"
(lines 298-310) excludes "a string literal that is a message text (answer 41e's kind, with its message table, reads
it)". The two literals are message texts that no message table holds, so the two sentences disagree on them.
Answer 42a's question had counted them among the "13 non-message string literals". The reviews of A-2's stage found
this after A-2's reference run had been seen; the revision of 2026-12-03c is hashed, and it is not edited.

The same reviews named five things the revision of 2026-12-03c settles as the session's own reading beyond answer
42a's words. Answer 44b keeps all five.

## What changed

1. **Kind I-b loses a clause, and the two literals are admitted by line** (answer 44a).

   - **I-b's sentence.** As the revision of 2026-12-03c has it (its item 1, kind I-b, line 210):

     > A hit inside a string literal of code that is not a message text answer 41e's kind admits: a test datum, a key
     > or entry of a table, a namespace prefix in a list, or an exception message no message table holds; listed with
     > its file and line and what the string is, and, where the string names a member by reflection or lookup, with the
     > member it names, which must not be a member the deletion list names.

     As it now reads:

     > A hit inside a string literal of code that is not a message text answer 41e's kind admits: a test datum, a key
     > or entry of a table, a namespace prefix in a list; listed with its file and line and what the string is, and,
     > where the string names a member by reflection or lookup, with the member it names, which must not be a member
     > the deletion list names.

     The clause ", or an exception message no message table holds" is struck ("drops that clause from I-b", answer
     44a's chosen text), and no other word of the sentence changes. The kind's heading, its *Not taken* and every
     other kind and reading of the revision of 2026-12-03c stand as that revision words them. *The session's
     reading*, which the owner may overturn: I-b's *Not taken* ("admitting only the literals listed here by line")
     concerns the kind as a whole, which still admits the other eleven literals of its list by kind, and is untouched
     by answer 44a's admission of two of that list's literals by line.

   - **The two literals, admitted by line.** Each is given with its path and line at `783e5759`, the name the search
     matched, and the line's text, leading blanks removed. Each line was checked against `git show 783e5759:<path>`
     and against A-0's dry run's record of it (both equal):
     - `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateClass.cs:104` (`Validate`): `?? throw new InvalidOperationException("JSClassStaticPropertyValidator.Validate(KeyString) not found");`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateClass.cs:107` (`Validate`): `?? throw new InvalidOperationException("JSClassStaticPropertyValidator.Validate(JSValue) not found");`

     **What the question called them.** Answer 42a's question called these two non-message string literals, counting
     them among its "13 non-message string literals", although they are message texts: each is the message of the
     `InvalidOperationException` thrown if the reflection lookup on the line before
     (`nameof(JSClassStaticPropertyValidator.Validate)`) finds no method, and no message table holds either.

     **Part I's MET line.** The words the revision of 2026-12-03c added to it ("; or a hit of one of the kinds the
     revision of 2026-12-03c admits, listed as that revision says") are followed by "; or one of the two string
     literals of `FastCompiler.CreateClass.cs` the revision of 2026-12-04 admits by line, listed as that revision
     says". *These words are the session's reading* of answer 44a's "admits CreateClass.cs:104 and :107 by line",
     which the owner may overturn.

   - **The counts stand.** The 149 hits answer 42a's question counts (107, 13, 1, 2, 5 and 21) are all still
     admitted, 147 by the six kinds of the revision of 2026-12-03c and these two by this item; the 13 the question
     calls non-message string literals are still 13, these two among them. The revision of 2026-12-03c's list under
     kind I-b at `783e5759` is unchanged as text and still lists all 13. *The session's reading*, which the owner may
     overturn: that list's entries for `:104` and `:107` are now read as admitted by this item, not by I-b's kind; the
     revision's "The hits listed under the six kinds are the dry run's, each kind holding as many as answer 42a's
     question counts for it" (its item 1, lines 98-99) is read of the hits as listed, so I-b's list still holds the 13
     the question counts for it, two of them admitted by this item; and the other eleven hits of I-b's list, a
     namespace prefix in a list, test data and keys and entries of tables, none an exception message, stay admitted by
     I-b's kind as it now reads.

   - **Nothing else widens** (answer 44a: "Nothing else widens"). No other exception message, no other message text
     that no message table holds and no other literal of `FastCompiler.CreateClass.cs` is admitted by this item. The
     section "What it does not admit" of the revision of 2026-12-03c stands as that revision words it, and its "a
     string literal that is a message text" now holds for kind I-b without exception.

   - **Named, not decided.** SJL-15.5 changes `FastCompiler.CreateClass.cs`, so the two literals may stand at other
     lines at the after commit. Whether a literal of the same text at another line of that file at the after commit is
     one this item admits "by line" is not said by answer 44a's words, and this file does not decide it; it is named
     for the owner, to be answered before part I is read.

2. **Five readings of the revision of 2026-12-03c are kept by the owner** (answer 44b). Each of the five things below,
   which the revision of 2026-12-03c settles as the session's own reading beyond answer 42a's words, is confirmed by
   the owner after A-2's reference run was seen, and part I reads them as that revision says ("Part I reads them as the
   text says", answer 44b's chosen text). No word of that revision changes; where it labels one of them the session's
   reading, which the owner may overturn, that reading is now one the owner has kept. Each is cited to where the
   revision of 2026-12-03c states it (its line in that file), with the hits of A-0's dry run at `783e5759` it bears on,
   by path and line:

   1. **The `FastParser` namespace segment** (reading R-4, its item 3, lines 290-291, a reading the question never
      named): the `using` directive's segment `FastParser` is "no reference to the facade type, nor to the bridge or
      to a type of the bridged tree; listed with the namespace's declaration". Its one hit:
      `Broiler.JS/Broiler.JavaScript.Compiler/Infrastructure/CompilerAssemblyInitializer.cs:2` (`FastParser`).
   2. **Kind I-c covers `#endregion`** (its item 1, kind I-c, line 224): "A hit in the label of a `#region` or
      `#endregion` directive". Its one hit is a `#region` label,
      `Broiler.JS/Broiler.JavaScript.BuiltIns.Tests/BuiltInsTests.cs:15578` (`Scope`); the dry run found no hit in an
      `#endregion` line.
   3. **Kind I-a covers all of `Broiler.ECMAScript/data/`** (its item 1, kind I-a, line 102): "*Bounded so* (the
      session's reading): to `Broiler.ECMAScript/data/`, where the dry run's data file lies". Its hits are the 107 of
      I-a's list (`Of`), all in `Broiler.ECMAScript/data/intl/generated/date-locales.txt`, at lines 1, 823, 971, 980,
      981, 1879, 2027, 2036, 2037, 3217, 4949, 6974, 8848, 10827, 12733, 14600, 16378, 18198, 20017, 21832, 23641,
      25428, 27182, 28978, 30845, 32637, 34325, 34473, 34482, 34483, 35658, 37457, 39350, 40298, 41266, 43268, 43420,
      43429, 43430, 44619, 46342, 48171, 49730, 49878, 49887, 49888, 50997, 53104, 55155, 57215, 58983, 60661, 62459,
      62607, 62616, 62617, 63826, 65844, 65992, 66001, 66002, 67196, 69245, 71069, 72884, 74681, 76243, 76391, 76400,
      76401, 77596, 79475, 81345, 83136, 84940, 86884, 87032, 87041, 87042, 88241, 90259, 92052, 94126, 96080, 98175,
      100030, 102139, 103677, 103825, 103834, 103835, 104977, 106992, 107176, 107185, 107186, 108677, 110422, 110571,
      110580, 110581, 111360, 113046, 114973, 116685, 118733 and 118911.
   4. **".NET" read two ways**: as .NET's own namespaces in kind I-d (its item 1, kind I-d, line 226: "*Bounded so*
      (the session's reading): to .NET's own namespaces (`System` and below)"), and in reading R-2 (its item 3, line
      284) as "a member of a type outside the repository, of a .NET library, in the words of the revision of
      2026-12-03 (its item 4)", which reaches the Broiler.Regex package's `Broiler.Regex.BroilerRegex` ("*Not taken:*
      reading ".NET library" as .NET's own libraries only"). Its hits: under I-d,
      `Broiler.JS/Broiler.JavaScript.Engine/JSDynamicMetaData.cs:4` and
      `Broiler.JS/Broiler.JavaScript.Runtime/JSValue.cs:6` (`Dynamic`); under R-2,
      `Broiler.JS/Broiler.JavaScript.Expressions/RegExpUnicodeValidator.cs:39`,
      `Broiler.JS/Broiler.JavaScript.Parser/FastScanner.cs:146` and
      `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs:433` (`Validate`).
   5. **`System.Dynamic` is 2 hits**, where the question ("the .NET namespace System.Dynamic") gives no count (its item
      1, line 99: "each kind holding as many as answer 42a's question counts for it"; kind I-d's list, lines 226-228):
      `Broiler.JS/Broiler.JavaScript.Engine/JSDynamicMetaData.cs:4` and
      `Broiler.JS/Broiler.JavaScript.Runtime/JSValue.cs:6`, each `using System.Dynamic;`. The string literal
      `"System.Dynamic."` at `Broiler.ECMAScript/Broiler.ECMAScript.Architecture.Tests/SharedRules.cs:180` is one of
      I-b's 13, not one of these.

   Nothing else is confirmed: every other reading of the revision of 2026-12-03c, among them its readings R-1 and
   R-3, the bounds it gives kinds I-b (beyond the clause item 1 strikes), I-e and I-f and kind I-c's bounds other than
   its `#endregion`, its item 2's reading of "the bridged tree's own types" and what it reads with it (its *Read with
   it*, line 264), and the alternatives it lists as not taken, stays the session's reading, which the owner may
   overturn.

3. **Nothing else changes**: parts A to H and J; every other line of part I, of its MET line and of the revision of
   2026-12-03c (its kinds I-a and I-c to I-f, its kind I-b's list and everything but the struck clause, its items 2 to
   4 and its sections "What it does not admit", "How it reads" and "What it decides, and what it does not"); the
   header, the classes E, T, C1 and M and their tables; the commits the rule names; and the revisions of 2026-11-17,
   2026-12-03 and 2026-12-03b.

## What it does not admit

- An exception message, or any other message text that no message table holds, other than the two literals item 1
  admits by line.
- Either of those two literals as a hit of kind I-b.
- A hit the revision of 2026-12-03c does not admit, as its section "What it does not admit" says.
- Any other kind of hit, read as the rule and its earlier revisions read it.

## How it reads

- **By line, and nothing wider.** Answer 44a admits two literals, named by file and line at `783e5759`; it admits no
  kind. Whether either is the same literal at another line of the after commit is named in item 1 and not decided.
- **It is written after a scratch run was seen.** A-2's reference run at `783e5759` was seen before it was written; it
  says so, and leaves to the owner whether that makes its decision weaker evidence.

## What it decides, and what it does not

- **It decides** that kind I-b of the revision of 2026-12-03c no longer names "an exception message no message table
  holds"; that `FastCompiler.CreateClass.cs:104` and `:107` at `783e5759` are admitted by line; and that the five
  readings item 2 names are kept by the owner.
- **It does not change** any other line of the rule or of its earlier revisions. It widens no tolerance, adds no row
  to the corrections and changes no bound.
- **It is written before any run of part I**: in the words of the rule's section "Revisions", "a new dated file of the
  same kind, which says so". It was written after A-2's reference run at `783e5759` was seen, and before any commit of
  SJL-15.5, any scratch comparison of SJL-15.5's change and any run of part I.
- **It does not decide** whether a literal at another line of the after commit is one item 1 admits, nor whether its
  decision is weaker evidence; both are the owner's.
- **It takes no reading** of any part and declares nothing met.
- **The alternatives not taken** in answers 44a and 44b are the owner's, quoted above.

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
