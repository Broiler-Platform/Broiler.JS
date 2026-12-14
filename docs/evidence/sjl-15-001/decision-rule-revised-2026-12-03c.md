# Bundle SJL-15-001's decision rule (Broiler.JS), revised a third time on 2026-12-03, before any run of part I: the kinds of hit that remain after SJL-15.5, the types the bridge builds, and the readings A-0's dry run left open, as the owner's answer 42a of 2026-12-03 names, and nothing wider

**Written:** 2026-12-03, at milestone SJL-15 (work package SJL-15.5, before its branch holds any commit), read at
Broiler.JS `783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45). It is
written **after A-0's dry run of part I's search at the base `783e5759` was seen**, and **before any run of part I,
before the base commit exists, and before any SJL-15.5 scratch run or scratch comparison of SJL-15.5's change**:
nothing of SJL-15.5 has been built or run. A-0's dry run is no run of part I: it ran the drafted search (a script not
committed to this bundle) as `git grep` at `783e5759`, the commit SJL-15.5 starts from, over `Broiler.JS/` and
`Broiler.ECMAScript/` outside their `docs/` folders, and sorted every hit by the kinds answers 41e and 41g admit; no
after commit exists for part I to search. Seen before it was written, besides that dry run: what the revisions of
2026-12-03 (`decision-rule-revised-2026-12-03.md`) and 2026-12-03b (`decision-rule-revised-2026-12-03b.md`) say they
saw; and readings of this repository's tree at `783e5759` by `git grep` and `git show`. **Owner:** the Broiler.JS
maintainer. **Reviewer:** none; every role is one person (the programme's EX-30), and this revision does not claim that
anyone independent has read it.

**When it was fixed, and when it is filed.** This text was fixed, and its SHA-256 logged with the time, before
SJL-15.5's first scratch run. It is filed byte-identical to the text so logged, on a records branch that merges before
the base commit exists, so that the logged SHA-256 shows that nothing in it was changed after any SJL-15.5 scratch run
or scratch comparison taken between its logging and its filing; those runs and comparisons are seen as they are taken.

**Whose decision.** This revision is filed by the owner's answer 42a of 2026-12-03, an answer of the owner's own, not
one taken under the owner's direction of 2026-10-18, given after A-0's dry run of part I's search was seen and before
any run of SJL-15.5 and any scratch comparison. It is quoted exactly as the owner was shown it: the question, the
chosen option's label and text, and the labels of the options not taken. Everything this file says beyond those
words, namely how each kind of hit is bounded, how "the bridged tree's own types" is read, and how each of the
readings the question names is settled, is the session's reading of the chosen option, taken under the owner's
direction of 2026-10-18 and labelled where it stands, and the owner may overturn it.

Answer 42a. Asked (2026-12-03, after A-0; Q-155-13): "A-0's dry run of part I's search at today's main (no run of part
I) finds 149 hits that neither your carve-outs (41e) nor the kept surface (41g) covers, and that will remain after
SJL-15.5. They are: 107 "Of" in an intl data file, 13 non-message string literals, a #region label, the .NET namespace
System.Dynamic, 5 of FastScopeItem's own members, and 21 Ast side-table members (HoistingScope, AnnexBFunctionNames)
outside the compiler. 14 more rest on session readings (same-type overloads, Broiler.Regex.Validate, a reflection
literal). How should part I read them?" Chosen: "Dated file before part I (Recommended)" — "A dated file filed before
any part I run, saying it was written after A-0's dry run at the base was seen. It admits these kinds of hit, reads "a
type the bridge builds" as the bridged tree's own types only, and settles the 14 readings." Not taken: "Answer 15's
narrowed scopes"; "As written".

This file is that dated file. It changes no rule of Broiler.VM's or of any other bundle.

**The rule revised** is [`decision-rule.md`](decision-rule.md) as blob `0ea0ace2a2f2a180bbf037cdc84c35a4b4c9b77e`
(SHA-256 `61f73147e40ca4c8e59a3508239e92562449a95b2ce0efec08c7b6439adb0f12`), as revised on 2026-11-17 by
[`decision-rule-revised-2026-11-17.md`](decision-rule-revised-2026-11-17.md), blob
`e97aa70b71cd030b74905a5fd64601aa5b7de1be` (SHA-256 `28921ea017580b8d0aa93e13db0cdaff110b0920700b1330437b97afbbb27110`),
and on 2026-12-03 by [`decision-rule-revised-2026-12-03.md`](decision-rule-revised-2026-12-03.md) (the owner's answers
41c, 41d, 41e and 41g; its text's SHA-256 as logged before any SJL-15.5 scratch run,
`fc6eb39f1c15592de6df5cb52bcf215813e23ed882c01ffafc9fd88f141d1d33`) and
[`decision-rule-revised-2026-12-03b.md`](decision-rule-revised-2026-12-03b.md) (PR-155-15 and PR-155-14; SHA-256
`5daa66329699310644630cf727e660203b1f4cb27543dbcfe6cf6c1e2cbd4922`), which all stand. **This is the rule's fourth
revision.** The rule is quoted whole at the end of this file, as the revision of 2026-11-17 quotes it, and no earlier
file is edited, as the rule's section "Revisions" requires. **Its name** is the rule's file name with `-revised-`, the
date and `c`, since two revisions of this date are already named; the name decides nothing.

**The rule commit is unchanged.** The revision of 2026-11-17 reads the rule commit as "the last commit on this branch
that changes `decision-rule.md` or this file, with the merge that brings it into the default branch" (its matter 3).
This file changes neither, so the rule commit stays `98f2590db19457972d3b2d6f58c26fbf78b991fb`, brought into the
default branch by `e4e45d3878f4af6ebf4d3bad287abbd1792e1254` (Broiler-Platform/Broiler.JS#1120).

## Why it is written

Part I's population, configuration and MET line read, whole:

```rule
population: SJL-15.5's deletion list member by member as dispositions.md lists it, and "the compiler reads no bridged tree": no reference from Broiler.JS/Broiler.JavaScript.Compiler/ to the bridge (Broiler.JavaScript.Parser/Bridge/) or to a type the bridge builds
configuration: the deletion search script, committed to the bundle with the after commit's change, as bundle sjl-14-001's part K runs its search: at the after commit, over Broiler.JS/ and Broiler.ECMAScript/ outside docs/, each listed member's declarations and references, and the compiler project's references to the bridge, every hit listed with its file and line
MET if and only if no listed implementation is found, every hit is a member dispositions.md keeps as an obsolete facade over the model, the compiler reads no bridged tree, and both controls are reported.
```

The revision of 2026-12-03 (its "What changed", item 4) widened the MET line's "every hit is a member dispositions.md
keeps as an obsolete facade over the model" by answer 41e's kinds (a changelog, comment or record line; words inside a
string literal that is a message text, with its message table; another type's member of the same name, with its
declaration; a member of a .NET library type, by naming that type and its assembly), and read the surface
`dispositions.md` keeps by answer 41g (its item 5). It adopted no narrowed scope, so every listed name is searched over
the rule's whole scope.

A-0's dry run searched each name the deletion list names as a word over that scope, and sorted every hit. Some hits
are covered by neither answer 41e's kinds nor answer 41g's surface and lie where SJL-15.5 changes nothing: in a data
file, in string literals that are no message text, in a `#region` label, in a `using` directive of a .NET namespace,
in `FastScopeItem`, which `dispositions.md` keeps "Unchanged by SJL-15.5", and in the bridged tree's own side tables
outside the compiler, whose compiler reads alone the deletion list names. As written, part I would read NOT MET on them
whatever SJL-15.5's code does. Other hits were sorted only by a reading of the session's, which answer 42a's question
names.

The population's "a type the bridge builds" reaches, read word for word, every type a file of
`Broiler.JS/Broiler.JavaScript.Parser/Bridge/` constructs, not only the bridged tree's: at `783e5759` the bridge
constructs with `new` this repository's `StringSpan` (`Broiler.JS/Broiler.JavaScript.Expressions/Misc/StringSpan.cs:20`)
and `Sequence<T>` (`Broiler.JS/Broiler.JavaScript.Expressions/Core/Sequence.cs:10`), the shared library's
`ParseRequest`, `InheritedContext` and `SourceText`, which the compiler must itself build to parse with the model, and
.NET's `List<T>`, `HashSet<T>`, `ArgumentException` and `ArgumentOutOfRangeException`.

## What changed

1. **Part I's MET line** (answer 42a, "It admits these kinds of hit"). The MET line as the revision of 2026-12-03 has it
   gains, after "is shown by naming that type and its assembly in place of a file and line", the words "; or a hit of
   one of the kinds the revision of 2026-12-03c admits, listed as that revision says". These are the kinds, each
   bounded as the session reads the question's words for it, each listed at the after commit with its file and line
   and the line's text, and each followed by the hits A-0's dry run found of it at `783e5759` (file and line at
   `783e5759`, the name searched, and the line's text as the dry run recorded it, leading blanks removed). The hits
   listed under the six kinds are the dry run's, each kind holding as many as answer 42a's question counts for it, and
   together they are the hits the question counts.

   - **I-a, words in a data file** (the question's "107 "Of" in an intl data file"). A hit in a line of a file under `Broiler.ECMAScript/data/` that holds data, not code, a changelog or a record; listed with its file and line. *Bounded so* (the session's reading): to `Broiler.ECMAScript/data/`, where the dry run's data file lies; *not taken:* any data file anywhere in the scope. At `783e5759`, all in `Broiler.ECMAScript/data/intl/generated/date-locales.txt`, the generated locale table of the date-time formats:
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:1` (`Of`): `@iso8601|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:823` (`Of`): `aa|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:971` (`Of`): `aa|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:980` (`Of`): `aa|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:981` (`Of`): `aa|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:1879` (`Of`): `ab|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:2027` (`Of`): `ab|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:2036` (`Of`): `ab|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:2037` (`Of`): `ab|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:3217` (`Of`): `af|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:4949` (`Of`): `ar-EG|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:6974` (`Of`): `ar|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:8848` (`Of`): `az|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:10827` (`Of`): `bg|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:12733` (`Of`): `cs|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:14600` (`Of`): `da|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:16378` (`Of`): `de-AT|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:18198` (`Of`): `de-CH|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:20017` (`Of`): `de|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:21832` (`Of`): `en-150|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:23641` (`Of`): `en-AU|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:25428` (`Of`): `en-DK|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:27182` (`Of`): `en-FR|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:28978` (`Of`): `en-GB|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:30845` (`Of`): `en-IN|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:32637` (`Of`): `en-NZ|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:34325` (`Of`): `en-Shaw|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:34473` (`Of`): `en-Shaw|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:34482` (`Of`): `en-Shaw|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:34483` (`Of`): `en-Shaw|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:35658` (`Of`): `en|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:37457` (`Of`): `es-419|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:39350` (`Of`): `es|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:40298` (`Of`): `fa@chinese|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:41266` (`Of`): `fa|append.Day-Of-Week|{1} {0}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:43268` (`Of`): `ff|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:43420` (`Of`): `ff|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:43429` (`Of`): `ff|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:43430` (`Of`): `ff|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:44619` (`Of`): `fil|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:46342` (`Of`): `fr-CA|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:48171` (`Of`): `fr|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:49730` (`Of`): `gv|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:49878` (`Of`): `gv|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:49887` (`Of`): `gv|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:49888` (`Of`): `gv|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:50997` (`Of`): `he|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:53104` (`Of`): `hi|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:55155` (`Of`): `hy|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:57215` (`Of`): `id|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:58983` (`Of`): `it|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:60661` (`Of`): `ja|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:62459` (`Of`): `jbo|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:62607` (`Of`): `jbo|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:62616` (`Of`): `jbo|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:62617` (`Of`): `jbo|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:63826` (`Of`): `ko|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:65844` (`Of`): `ln|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:65992` (`Of`): `ln|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:66001` (`Of`): `ln|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:66002` (`Of`): `ln|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:67196` (`Of`): `lt|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:69245` (`Of`): `nb|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:71069` (`Of`): `nl-BE|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:72884` (`Of`): `nl|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:74681` (`Of`): `no|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:76243` (`Of`): `pap|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:76391` (`Of`): `pap|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:76400` (`Of`): `pap|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:76401` (`Of`): `pap|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:77596` (`Of`): `pl|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:79475` (`Of`): `pt-PT|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:81345` (`Of`): `pt|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:83136` (`Of`): `ro|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:84940` (`Of`): `ru|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:86884` (`Of`): `sa|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:87032` (`Of`): `sa|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:87041` (`Of`): `sa|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:87042` (`Of`): `sa|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:88241` (`Of`): `si|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:90259` (`Of`): `sl|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:92052` (`Of`): `sr-Cyrl|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:94126` (`Of`): `sr-Latn|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:96080` (`Of`): `sr|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:98175` (`Of`): `sv|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:100030` (`Of`): `th|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:102139` (`Of`): `tr|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:103677` (`Of`): `und|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:103825` (`Of`): `und|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:103834` (`Of`): `und|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:103835` (`Of`): `und|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:104977` (`Of`): `ur|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:106992` (`Of`): `uz-Cyrl|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:107176` (`Of`): `uz-Cyrl|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:107185` (`Of`): `uz-Cyrl|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:107186` (`Of`): `uz-Cyrl|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:108677` (`Of`): `uz|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:110422` (`Of`): `yi|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:110571` (`Of`): `yi|field.dayOfYear|Day Of Year`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:110580` (`Of`): `yi|field.weekOfMonth|Week Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:110581` (`Of`): `yi|field.weekdayOfMonth|Weekday Of Month`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:111360` (`Of`): `zh-Hans-SG|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:113046` (`Of`): `zh-Hans|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:114973` (`Of`): `zh-Hant|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:116685` (`Of`): `zh|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:118733` (`Of`): `zu|append.Day-Of-Week|{0} {1}`
     - `Broiler.ECMAScript/data/intl/generated/date-locales.txt:118911` (`Of`): `zu|field.dayOfYear|Day Of Year`
   - **I-b, words inside a string literal that is no message text** (the question's "13 non-message string literals"). A hit inside a string literal of code that is not a message text answer 41e's kind admits: a test datum, a key or entry of a table, a namespace prefix in a list, or an exception message no message table holds; listed with its file and line and what the string is, and, where the string names a member by reflection or lookup, with the member it names, which must not be a member the deletion list names. *Not taken:* admitting only the literals listed here by line. At `783e5759`:
     - `Broiler.ECMAScript/Broiler.ECMAScript.Architecture.Tests/SharedRules.cs:180` (`Dynamic`): `"System.Runtime.CompilerServices.CallSite", "System.Dynamic.",` (a namespace prefix in an architecture rule's list of hidden machinery)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/TokenizerTests.cs:195` (`Of`): `[InlineData("\\u006ff", "Of", true)]` (a test datum: the expected name of the token's reserved word, compared with the name of a member of the shared library's enumeration `Word` (`Broiler.ECMAScript/Broiler.ECMAScript.Frontend/Token.cs:165`) by `token.Word.ToString()` (`:202`); the member named is that enumeration's `Of`, not a listed member)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Intl.Tests/Differential/Vm/JsDatePatternGenerator.cs:132` (`Of`): `["Era", "Year", "Quarter", "Month", "Week", "*", "Day-Of-Week", "*", "*", "Day", "*", "Hour", "Minute", "Second", "*", "Timezone"];` (an entry of a date-time field table)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Intl/DateTimePatternGenerator.cs:214` (`Of`): `["Era", "Year", "Quarter", "Month", "Week", "*", "Day-Of-Week", "*", "*", "Day", "*", "Hour", "Minute", "Second", "*", "Timezone"];` (an entry of a date-time field table)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/ContractTests.cs:86` (`Scope`): `[InlineData("Scope.lexical", false)]` (a test datum: a diagnostic code's text the contract test expects to be refused)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/DumpCoverageTests.cs:42` (`Scope`): `("SemanticModel.ParentOf(Scope)", "model-scope", S, "{ { let x; } }", "{ let y; } { let x; }"),` (a key of the test's coverage table naming a public member of the shared library's model, which the test holds to the model types' public members by reflection (its summary, `:12-19`; its types, `:24-30`); the member named is the model's, not a listed member)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/DumpCoverageTests.cs:64` (`Scope`): `("Scope.Kind", "model-scope", S, "{ let x; }", "with (o) {}"),` (a key of the test's coverage table naming a public member of the shared library's model, which the test holds to the model types' public members by reflection (its summary, `:12-19`; its types, `:24-30`); the member named is the model's, not a listed member)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/DumpCoverageTests.cs:65` (`Scope`): `("Scope.Node", "model-scope", S, "{ let x; }", "{} { let x; }"),` (a key of the test's coverage table naming a public member of the shared library's model, which the test holds to the model types' public members by reflection (its summary, `:12-19`; its types, `:24-30`); the member named is the model's, not a listed member)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/DumpCoverageTests.cs:66` (`Scope`): `("Scope.Declarations", "model-declaration", S, "var x;", "var y;"),` (a key of the test's coverage table naming a public member of the shared library's model, which the test holds to the model types' public members by reflection (its summary, `:12-19`; its types, `:24-30`); the member named is the model's, not a listed member)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/DumpCoverageTests.cs:110` (`Scope`): `("Resolution.Scope", "model-resolution", S, "var x; x;", "{ let x; x; }"),` (a key of the test's coverage table naming a public member of the shared library's model, which the test holds to the model types' public members by reflection (its summary, `:12-19`; its types, `:24-30`); the member named is the model's, not a listed member)
     - `Broiler.ECMAScript/Broiler.ECMAScript.Frontend.Tests/DumpCoverageTests.cs:81` (`HasSimpleParameterList`): `("FunctionFacts.HasSimpleParameterList", "model-function", S, "function f(a) {}", "function f(...a) {}"),` (a key of the test's coverage table naming a public member of the shared library's model, which the test holds to the model types' public members by reflection (its summary, `:12-19`; its types, `:24-30`); the member named is the model's, not a listed member)
     - `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateClass.cs:104` (`Validate`): `?? throw new InvalidOperationException("JSClassStaticPropertyValidator.Validate(KeyString) not found");` (an exception message held by no message table, thrown if the reflection lookup on the line before, `nameof(JSClassStaticPropertyValidator.Validate)`, finds no method; it names the runtime's `JSClassStaticPropertyValidator.Validate`, not `DirectEvalSupport.Validate`)
     - `Broiler.JS/Broiler.JavaScript.Compiler/Declarations/FastCompiler.CreateClass.cs:107` (`Validate`): `?? throw new InvalidOperationException("JSClassStaticPropertyValidator.Validate(JSValue) not found");` (an exception message held by no message table, thrown if the reflection lookup on the line before, `nameof(JSClassStaticPropertyValidator.Validate)`, finds no method; it names the runtime's `JSClassStaticPropertyValidator.Validate`, not `DirectEvalSupport.Validate`)
   - **I-c, words of a `#region` label** (the question's "a #region label"). A hit in the label of a `#region` or `#endregion` directive, listed with its file and line. At `783e5759`:
     - `Broiler.JS/Broiler.JavaScript.BuiltIns.Tests/BuiltInsTests.cs:15578` (`Scope`): `#region Indirect Eval Global Scope`
   - **I-d, a .NET namespace in a `using` directive** (the question's "the .NET namespace System.Dynamic"). A hit that is a namespace of .NET's own libraries named in a `using` directive, shown by naming the namespace as .NET's in place of a declaration, listed with its file and line. *Bounded so* (the session's reading): to .NET's own namespaces (`System` and below); *not taken:* any library's namespace. At `783e5759`, .NET's `System.Dynamic`:
     - `Broiler.JS/Broiler.JavaScript.Engine/JSDynamicMetaData.cs:4` (`Dynamic`): `using System.Dynamic;`
     - `Broiler.JS/Broiler.JavaScript.Runtime/JSValue.cs:6` (`Dynamic`): `using System.Dynamic;`
   - **I-e, `FastScopeItem`'s own members** (the question's "5 of FastScopeItem's own members"). The declaration of one of the members of `Broiler.JavaScript.Parser.FastScopeItem` the deletion list's fourth row names (`AddVariable`, `MarkVarDeclaredName`, `AddAnnexBName`, `GetAnnexBNames`, `GetVariables`), in `Broiler.JS/Broiler.JavaScript.Parser/FastScopeItem.cs`, a type `dispositions.md` keeps "facade-obsolete since SJL-14's W2" and "Unchanged by SJL-15.5" (its table of dispositions, fourth row), so a facade over the bridge rather than over the model; listed with its file and line. A reference to one of them from `Broiler.JS/Broiler.JavaScript.Compiler/` is not of this kind. At `783e5759`:
     - `Broiler.JS/Broiler.JavaScript.Parser/FastScopeItem.cs:53` (`AddVariable`): `public void AddVariable(FastToken token, in StringSpan name, FastVariableKind kind = FastVariableKind.Var, bool throwError = true)`
     - `Broiler.JS/Broiler.JavaScript.Parser/FastScopeItem.cs:28` (`MarkVarDeclaredName`): `public void MarkVarDeclaredName(string name)`
     - `Broiler.JS/Broiler.JavaScript.Parser/FastScopeItem.cs:36` (`AddAnnexBName`): `public void AddAnnexBName(in StringSpan name)`
     - `Broiler.JS/Broiler.JavaScript.Parser/FastScopeItem.cs:41` (`GetAnnexBNames`): `public IFastEnumerable<StringSpan> GetAnnexBNames() => Sequence<StringSpan>.Empty;`
     - `Broiler.JS/Broiler.JavaScript.Parser/FastScopeItem.cs:58` (`GetVariables`): `public IFastEnumerable<StringSpan> GetVariables() => Sequence<StringSpan>.Empty;`
   - **I-f, the bridged tree's side tables outside the compiler** (the question's "21 Ast side-table members (HoistingScope, AnnexBFunctionNames) outside the compiler"). A hit of the bridged tree's own `HoistingScope` (declared on `AstBlock` and `AstSwitchStatement`) or `AnnexBFunctionNames` (declared on `AstBlock`) in a file outside `Broiler.JS/Broiler.JavaScript.Compiler/`: the declarations, the bridge's writes of them, and the tests that read them; listed with its file and line. The deletion list names only "the compiler's reads" of the two (its fourth row), and those stay listed. At `783e5759`:
     - `Broiler.JS/Broiler.JavaScript.Ast/AstBlock.cs:14` (`HoistingScope`): `public IFastEnumerable<StringSpan>? HoistingScope;`
     - `Broiler.JS/Broiler.JavaScript.Ast/Statements/AstSwitchStatement.cs:10` (`HoistingScope`): `public IFastEnumerable<StringSpan>? HoistingScope;`
     - `Broiler.JS/Broiler.JavaScript.Parser.Tests/SharedSyntaxBridgeTests.cs:46` (`HoistingScope`): `=> Assert.Equal(Names(Old(source).HoistingScope), Names(Bridged(source).HoistingScope));`
     - `Broiler.JS/Broiler.JavaScript.Parser.Tests/SharedSyntaxBridgeTests.cs:66` (`HoistingScope`): `text.Append(block.GetType().Name).Append('[').Append(Names(block.HoistingScope)).Append("] ");`
     - `Broiler.JS/Broiler.JavaScript.Parser.Tests/SharedSyntaxBridgeTests.cs:68` (`HoistingScope`): `text.Append("switch[").Append(Names(@switch.HoistingScope)).Append("] ");`
     - `Broiler.JS/Broiler.JavaScript.Parser.Tests/SharedSyntaxBridgeTests.cs:108` (`HoistingScope`): `Assert.Equal("g,", Names(synthetic.HoistingScope));`
     - `Broiler.JS/Broiler.JavaScript.Parser.Tests/SharedSyntaxBridgeTests.cs:601` (`HoistingScope`): `Assert.Equal("y,", Names(block.HoistingScope));`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.Functions.cs:112` (`HoistingScope`): `HoistingScope = scopes.Hoisting(function),`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.Functions.cs:413` (`HoistingScope`): `HoistingScope = scopes.Hoisting(block),`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.cs:78` (`HoistingScope`): `HoistingScope = hoisting,`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.cs:271` (`HoistingScope`): `HoistingScope = scopes.Hoisting(block),`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.cs:324` (`HoistingScope`): `HoistingScope = scopes.Hoisting(function),`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.cs:453` (`HoistingScope`): `HoistingScope = scopes.Hoisting(@switch),`
     - `Broiler.JS/Broiler.JavaScript.Ast/AstBlock.cs:22` (`AnnexBFunctionNames`): `public IFastEnumerable<StringSpan>? AnnexBFunctionNames;`
     - `Broiler.JS/Broiler.JavaScript.Parser.Tests/SharedSyntaxBridgeTests.cs:91` (`AnnexBFunctionNames`): `text.Append('[').Append(Names(block.AnnexBFunctionNames)).Append("] ");`
     - `Broiler.JS/Broiler.JavaScript.Parser.Tests/SharedSyntaxBridgeTests.cs:112` (`AnnexBFunctionNames`): `Assert.Equal("h,", Names(body.AnnexBFunctionNames));`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.Functions.cs:113` (`AnnexBFunctionNames`): `AnnexBFunctionNames = annexB,`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.Functions.cs:414` (`AnnexBFunctionNames`): `AnnexBFunctionNames = Sequence<StringSpan>.Empty,`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.cs:79` (`AnnexBFunctionNames`): `AnnexBFunctionNames = annexB,`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.cs:272` (`AnnexBFunctionNames`): `AnnexBFunctionNames = Sequence<StringSpan>.Empty,`
     - `Broiler.JS/Broiler.JavaScript.Parser/Bridge/BridgeTreeBuilder.cs:325` (`AnnexBFunctionNames`): `AnnexBFunctionNames = Sequence<StringSpan>.Empty,`

2. **Part I's population** (answer 42a, "reads "a type the bridge builds" as the bridged tree's own types only"). "a type
   the bridge builds" is read as a type of the bridged tree: a type that the bridged tree's project,
   `Broiler.JS/Broiler.JavaScript.Ast/`, declares at the commit searched. Beside it the population's "the bridge
   (Broiler.JavaScript.Parser/Bridge/)" still names the bridge's own types, unchanged. Not in it: the types the bridge
   constructs that the bridged tree's project does not declare, namely `StringSpan`, `Sequence<T>`, the shared
   library's `ParseRequest`, `InheritedContext` and `SourceText`, .NET's `List<T>`, `HashSet<T>`, `ArgumentException`
   and `ArgumentOutOfRangeException`, and any other such type. *Read with it* (the session's reading, which the owner
   may overturn): "the bridged tree's own types" are every type that project declares, whether or not a file of the
   bridge constructs it by `new`, since a node's base type (such as `AstNode`, `AstExpression` or `AstStatement`) and
   the project's enumerations are the tree's types though the bridge constructs only the derived nodes; this is the
   set A-0's dry run searched in the compiler. *Not taken:* only the types of that project a file of the bridge
   constructs by `new`, which would let the compiler name the tree's base types.

3. **The readings answer 42a's question names** (answer 42a, "settles the 14 readings"). Each is settled as follows; how
   each is settled is the session's reading, which the owner may overturn, with the alternative not taken.

   - **R-1, `FastCompiler`'s own `CollectBindingNames`** (the question's "same-type overloads"). The deletion list names the private `CollectBindingNames` of `FastCompiler.EarlyErrors.cs` (`:69` at `783e5759`, an overload taking `List<StringSpan>`). `FastCompiler.VisitProgram.cs:543` declares another private overload in the same partial type `FastCompiler` (taking `HashSet<string>`), and the lowering calls it. **Settled:** these are not "another type's member of the same name", since the type is the same, and no kind admits them; at the after commit any member of `FastCompiler` named `CollectBindingNames`, and any call of one, is a hit no kind admits, so part I reads NOT MET while one remains. *Not taken:* reading the `VisitProgram` overload as outside the deletion list, since the list names the `EarlyErrors` file's member and not this one, which would let it stay. At `783e5759`:
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.Module.cs:183` (`CollectBindingNames`): `CollectBindingNames(declarator.Identifier, names);`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitProgram.cs:488` (`CollectBindingNames`): `CollectBindingNames(declarator.Identifier, lexicalBindings);`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitProgram.cs:532` (`CollectBindingNames`): `CollectBindingNames(declarator.Identifier, lexicalBindings);`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitProgram.cs:543` (`CollectBindingNames`): `private static void CollectBindingNames(AstExpression expression, HashSet<string> names)`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitProgram.cs:552` (`CollectBindingNames`): `CollectBindingNames(assignment.Left, names);`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitProgram.cs:556` (`CollectBindingNames`): `CollectBindingNames(spread.Argument, names);`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitProgram.cs:564` (`CollectBindingNames`): `CollectBindingNames(element, names);`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitProgram.cs:571` (`CollectBindingNames`): `CollectBindingNames(property.Value, names);`
     - `Broiler.JS/Broiler.JavaScript.Compiler/Statements/FastCompiler.VisitSwitchStatement.cs:455` (`CollectBindingNames`): `CollectBindingNames(declarator.Identifier, lexicalBindings);`
   - **R-2, `Broiler.Regex.BroilerRegex.Validate`** (the question's "Broiler.Regex.Validate"). These name `Validate`, as `DirectEvalSupport.Validate` is named, but call `BroilerRegex.Validate` of the Broiler.Regex package, outside this repository. **Settled:** a member of a type outside the repository, of a .NET library, in the words of the revision of 2026-12-03 (its item 4): shown by naming the type `Broiler.Regex.BroilerRegex` and its assembly `Broiler.Regex` in place of a file and line. *Not taken:* reading ".NET library" as .NET's own libraries only, which would leave these three as hits no kind admits. At `783e5759`:
     - `Broiler.JS/Broiler.JavaScript.Expressions/RegExpUnicodeValidator.cs:39` (`Validate`): `=> BroilerRegex.Validate(pattern ?? string.Empty, RegexFlags.Unicode, JSUnicode.Tables, BroilerRegex.MaximumNestingLimit,`
     - `Broiler.JS/Broiler.JavaScript.Parser/FastScanner.cs:146` (`Validate`): `=> Broiler.Regex.BroilerRegex.Validate(pattern, flags, JSUnicode.Tables, Broiler.Regex.BroilerRegex.MaximumNestingLimit,`
     - `Broiler.JS/Broiler.JavaScript.Portable.Compiler/PortableCompiler.cs:433` (`Validate`): `=> Broiler.Regex.BroilerRegex.Validate(pattern, flags, JSUnicode.Tables, Broiler.Regex.BroilerRegex.MaximumNestingLimit,`
   - **R-3, the reflection literal `"GetVariable"`** (the question's "a reflection literal"). The string names, by reflection, `ClrGeneratorV2`'s `GetVariable<T>` (`Broiler.JS/Broiler.JavaScript.LinqExpressions/LinqExpressions/GeneratorsV2/GeneratorTypes.cs:168` at `783e5759`), not `FastFunctionScope`'s listed `GetVariable`. The revision of 2026-12-03 admits words of a string literal only where the string is no member name used by reflection or lookup. **Settled:** read as a reference to another type's member of the same name, listed with that declaration, as answer 41e's kind admits; not as words of a string literal. *Not taken:* reading it as neither, a hit no kind admits. At `783e5759`:
     - `Broiler.JS/Broiler.JavaScript.LinqExpressions/LinqExpressions/GeneratorsV2/ClrGeneratorV2Builder.cs:21` (`GetVariable`): `private static readonly MethodInfo _GetVariable = type.GetMethod("GetVariable");`
   - **R-4, the namespace segment `FastParser`** (the readings the dry run lists beside the three the question names). The `using` directive names the namespace `Broiler.JavaScript.Engine.FastParser.Compiler` (declared at `Broiler.JS/Broiler.JavaScript.Engine/FastParser/Compiler/DefaultJSCompiler.cs:9` at `783e5759`), of which `FastParser` is a segment, not the parser's facade type `Broiler.JavaScript.Parser.FastParser`. **Settled:** no reference to the facade type, nor to the bridge or to a type of the bridged tree; listed with the namespace's declaration, as another type's member of the same name is listed. *Not taken:* reading it as a reference to the facade type, a hit no kind admits. At `783e5759`:
     - `Broiler.JS/Broiler.JavaScript.Compiler/Infrastructure/CompilerAssemblyInitializer.cs:2` (`FastParser`): `using Broiler.JavaScript.Engine.FastParser.Compiler;`

4. **Nothing else changes**: parts A to H and J; every other line of part I (its evidence class, configuration, controls
   and NOT MET line, and "no listed implementation is found" and "the compiler reads no bridged tree" as the revision
   of 2026-12-03 reads them); the header, the classes E, T, C1 and M and their tables; the commits the rule names; and
   the revisions of 2026-11-17, 2026-12-03 and 2026-12-03b.

## What it does not admit

- A hit of a kind item 1 names that lies outside the bounds item 1 gives it: words of a data file outside
  `Broiler.ECMAScript/data/`; a string literal that is a message text (answer 41e's kind, with its message table, reads
  it) or that names a listed member by reflection or lookup; a namespace of a library that is not .NET's; a reference
  to `FastScopeItem`'s members from `Broiler.JS/Broiler.JavaScript.Compiler/`; and any read of `HoistingScope` or
  `AnnexBFunctionNames` in `Broiler.JS/Broiler.JavaScript.Compiler/`, which stays the deletion list's "the compiler's
  reads".
- A hit of a kind item 1 names that is not listed as item 1 says.
- A reference from `Broiler.JS/Broiler.JavaScript.Compiler/` to the bridge, or to a type the bridged tree's project
  declares, other than the surface answer 41g keeps.
- A `CollectBindingNames` member of `FastCompiler`, or a call of one, at the after commit (item 3).
- Any other kind of hit, read as the rule and its earlier revisions read it.

## How it reads

- **Only the named kinds.** Each kind of item 1 is the question's own kind, bounded by the place or construct its hits
  have at the base; a hit of the same kind at the after commit is admitted only when listed with its file and line.
- **It is written after a dry run was seen.** The dry run's hits at `783e5759` are what answer 42a's question counted;
  the kinds were bounded and the readings settled after they were seen, which is weaker evidence than a revision
  written before any search, and this file says so.

## What it decides, and what it does not

- **It decides** that part I's MET line admits the six kinds item 1 names, bounded and listed as it says; that "a type
  the bridge builds" is a type of the bridged tree; and how the readings answer 42a's question names are settled.
- **It does not change** any other line of the rule or of its earlier revisions. It widens no tolerance, adds no row
  to the corrections and changes no bound.
- **It is written before any run of part I**: in the words of the rule's section "Revisions", "a new dated file of the
  same kind, which says so". It was written after A-0's dry run of part I's search at the base `783e5759` was seen,
  and before any run of part I at SJL-15.5's after commit, any SJL-15.5 scratch run and any scratch comparison of
  SJL-15.5's change.
- **It takes no reading** of any part and declares nothing met.
- **The alternatives not taken** in answer 42a are the owner's, quoted above; those in items 1 to 3 are the session's.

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
