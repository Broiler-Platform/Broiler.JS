### SJL-15.5's commit 3c: its cut-over record (noted 2026-12-17)

Filed by SJL-15.5's records commit over its commit 3g, on the work package's branch `sjl-15-5`, with the notes below on
commits 3d to 3g and on the close of the series. Commit 3c is the third of the consecutive commits that the session's
reading (s) of 2026-12-06 lets commit 3 be made as, "one row family each", and the first of the five that the owner's
answer 131a of 2026-12-15 orders after commit 3b: "Five families (Recommended)" - 3c function facts (strict mode,
separate parameter environment, async/generator kind); 3d declarations and scopes; 3e the arguments object, the
compiler's own direct-eval scans and the remaining Annex B aliases, with 3a's open leftovers; 3f NamedEvaluation names;
3g binding resolution for the two measurement tools, plus free names. Any unlisted answer change stops to you. 3a and 3b
each stopped once; 3e carries that risk most. The timing step has no leniency from 3c on, so at least one timing stop is
likely. This note is commit 3c's cut-over record.

**What 3c takes.** Rows FF1, FF4 and FF6 (row FF2 has nothing left to move). Strictness: a function's and the program's
`FunctionFacts.IsStrict` replaces the compiler's directive test, which is deleted with its literal test; the program
keeps its module and forced-strict terms, so the parse goal still decides nothing, and a parenthesised "use strict" is
no longer read as a directive. A function written in a class's computed key, a static field's initialiser or an instance
field's initialiser of a class without a constructor is strict, as class code is. The separate variable environment:
where the model's `FunctionFacts.HasSeparateVariableEnvironment` says a function's variable environment is separate, a
body var or top-level function declaration named like a parameter gets a binding of its own, starting from the
parameter's value or the function object; the names are the model's declarations of the body that are parameter names,
copied once per compile by `MapFunctionFacts` and handed over by `SeparateVariablesOf`
(`Syntax/FastCompiler.ModelFacts.cs`), as the owner's answer 134a chose: "Model's declarations at 3c (Recommended)".
Kinds: the model's `IsAsync` and `IsGenerator` replace the tree's flags where the compiler holds the function's facts,
with the same values. No member is added to the model, and the library commit stays `159fd811`.

**Its moves.** At its step d, probe V010 (`2,2` to `2,1`) and vector `ff4/0002` moved toward the specification's answer,
as its reviewed design and answer 134a listed them; two rows of its allow file named them, and the other steps were
equal to commit 3b's. The changes no step input observes are named in its message, as the owner's answer 135a directs
("Own diag run (Recommended)"): one separate run of the design's 30 draft snippets gave the specification's answer on
every row that decides or is expected, and on its diagnostic rows the answers the design predicted. Its step c failed
its timing test once at its first taking (9.4 times, 2956 ms against 315 ms) and passed on the same binary's rerun
(11.253 s); the owner's answer 136a chose "Host timing, continue (Recommended)" for commit 3c only, and its later steps
and the commit followed.

**What 3c leaves.** An arrow without parameter expressions whose body declares a var of a parameter's name keeps a body
binding of its own (corrected at commit 3e, below); the strictness of a class key's or field's own expression, outside
any function, which keeps the surrounding mode; strict eval code's own environment, which keeps the compiler's test; a
generator's body bindings, made after its first resumption, so a separate binding is seeded then and not at the call;
the compiler's numeric-local parameter walk, for the later compiler cleanup; FF6's other sites, which commit 3d takes;
and FF6's arrow and class-kind reads and the Annex B arrow sites, which commit 3e takes or places (below).

**The texts behind it.** The redo's design of commit 3c (2026-12-15), its two-row allow file, the draft and the filled
question on its step-c stop, the dated owner-route text under answer 136a and its step-c owner record name no filing in
this bundle. They stay on the backup branch `claude/busy-lamport-m3yprr-sjl155-backup`, as the notes above say of the
texts of commits 1 to 3b.

### SJL-15.5's commit 3d: its cut-over record (noted 2026-12-17)

Commit 3d is the second of 131a's five. This note is its cut-over record.

**What 3d takes.** Rows DE1, DE2 and SC1. One pass over the model's scopes (`Scope.Declarations`), made once per
compile, gives each program, function body, static block, block and switch its declared names in source order, each once
(`DeclarationsOf`, `Syntax/FastCompiler.ModelFacts.cs`); every hoisting-list read of the lowering reads these lists, and
the separate bindings of commit 3c come from the same pass. The for-loop pass keeps its output tree as it was and
records, for each per-iteration block it builds, the loop's names and the body it replaced, so that the lowering
composes that block's names from the model too. A function's generator and async kinds reach its scope
(`FastFunctionScope.IsGeneratorFunction` and `FastFunctionScope.IsAsyncFunction`, passed to the scope's constructor),
its statements and the numeric loop planner from the model's facts. An unused parameter-name helper is deleted.
`docs/public-api.md` gains, in this commit, a row for `FastFunctionScope`'s two new properties and its constructor's two
new parameters.

**Its moves: none.** Every step was equal to commit 3c's, row for row, and its step c passed its timing test at its
first taking. The design's 31 draft snippets were run once on commit 3c's build and once on commit 3d's candidate and
were equal row by row, as the owner's answer 138a chose ("Diag runs on both (Recommended)"). One of them, 3d-06, the
order a Script creates its global var and function bindings in, prints `td06a,td06b,td06c` at commits 3c and 3d where
the specification's answer is `td06b,td06a,td06c`; 3d moves nothing on it, and it is recorded here as a known answer
that differs from the specification's, on no gated input.

**What 3d leaves.** The arrow's body binding of commit 3c, which 3d keeps as the owner's answer 137a chose ("Keep;
correct at 3e (Recommended)"); the compiler's own lexical-name collectors, the for-loop pass's lists and the scope
pushes that differ harmlessly from the model's scopes, for the lowering commits 4 to 9; the tests of eval code's own
scope, for commit 10 (below); and the parser bridge's lists, which the bridge still builds and the for-loop pass still
copies into its output tree, with the blocks the pass rebuilds without their lists, until the bridge goes at commit 10,
as the owner's answer 139a chose ("Keep to commit 10 (Recommended)").

**The texts behind it.** The redo's design of commit 3d (2026-12-16) names no filing in this bundle; it stays on the
backup branch.

### SJL-15.5's commit 3e: its cut-over record (noted 2026-12-17)

Commit 3e is the third of 131a's five. This note is its cut-over record.

**What 3e takes.** Rows FF3, FF5's rest and AB1's rest, with commit 3a's open leftovers. The arguments object: a
function makes its binding at entry where the model's `ArgumentsNeeded` says the object is needed and a direct eval or
with can reach it, maps it where `ArgumentsMapped` says it is mapped, and keeps its parameters out of raw locals and
itself out of tier-up only where the object is mapped or needed, or a var named `arguments` shares it; a Script has no
arguments object, and a module wrapper given argument names keeps its own. The compiler's own scans for a direct eval
are deleted: a function whose code holds a direct eval or a with keeps its locals out of raw locals by the model's
`DirectEvalOrWithWithin`. The Annex B var bindings a block function's evaluation sets are the model's aliases
(`AnnexBAlias`), per function and for the Script, and an if clause is a function declaration where the model's
declaration says so. A body var or function named like a parameter of an arrow without parameter expressions is that
parameter's binding, as the owner's answer 140a chose ("Correct all at 3e (Recommended)"), which corrects commit 3c's
arrow binding. `FastFunctionScope.MentionsArguments`, which the deleted scan set, is removed, and `docs/public-api.md`
gains, in this commit, a row for it. The performance tests' phase 3 architecture test, outside the compiler's folder,
names the fact the storage gate reads, as the owner's answer 143a chose ("Update it in 3e (Recommended)"); it passed (5
of 5) on commit 3e's candidate.

**Its admitted moves.** At its step d, seven snippets of its inputs and one B-1 probe moved, each toward the
specification's answer, as the owner's answers 140a and 141a ("List all (Recommended)") listed them: a block function
named like an arrow's parameter (`s12-function-kinds`, 3a-38), a Script's `arguments` (3a-10, 3a-21), a block function
named `arguments` in a function with parameter expressions (3a-41), a direct eval in a class heritage
(`s12-offset-key`), a global eval's function withheld by a later `let` (3b-17, which returns to the reference's answer,
so the known wrong answer commit 3b admitted is gone), and a destructured arrow's body var (probe
`ff2-arrow-destructured`). A dated text of 2026-12-16 under answers 140a and 141a admitted the six that differ from the
reference's answer, with a new development expected file and a new reference list for the B-1 probes, and seven rows of
the allow file named the seven snippets. Its step c failed its timing test once at its first taking (9.2 times, 5068 ms
against 554 ms) and passed on the same binary's rerun (17.51 s); the owner's answer 147a chose "Host timing, continue
(Recommended)" for commit 3e only, and the test tool's owner route was made per commit before its step d.

**How it was made.** Its design's 29 draft snippets were run on commit 3d's build and on commit 3e's candidate, as the
owner's answer 144a chose ("Diag runs on both (Recommended)"). The runs differed from the design on four rows, and a
dated addendum of 2026-12-16 restated them, as the owner's answers 145a ("Dated addendum (Recommended)") and 146a ("List
it, 3g (Recommended)") chose: 3e-08's second field is `object`, the edition's answer; 3e-09, a direct eval in a
parameter initialiser against the body's var, prints `1,2|number,3` at commits 3d and 3e where the specification's
answer is `1,2|undefined,3`, a known answer that differs from the specification's, on no gated input; 3e-22 has no move;
and one further change, from one answer away from the specification to another, is listed: an arrow nested in a
function, whose own body declares `var arguments` with no block function of that name, still shares the enclosing
function's object where the specification gives the arrow a binding of its own, and since 3e that object is unmapped
there, so the arrow's writes and reads no longer reach the function's parameter (two forms: 9 to 1, and 2 to 1, where
the specification's answer is a TypeError), on no gated input.

**What 3e leaves.** The copy-out's own blocking test and target search for names other than `arguments`, for the
lowering of statements (commits 4 to 9); the eval code's own Annex B path and the eval-argument write scan's arrow
tests, with the eval-code group at commit 10; and the items the owner's answer 142a ("Place at 3g (Recommended)") sent
to commit 3g's design, placed after 3g by answer 159a (below).

**The texts behind it.** The redo's design of commit 3e (2026-12-16), its dated addendum of 2026-12-16 and that
addendum's correction, the dated admission text under answers 140a and 141a, the development expected file and its
draft, the reference list of the B-1 probes, the seven-row allow file, the draft and the filled question on its step-c
stop, the dated owner-route text under answer 147a and its step-c owner record name no filing in this bundle. They stay
on the backup branch. The admission text under answers 140a and 141a goes, with those under answers 125a and 129a, with
the redo's admission files to a later records commit.

### SJL-15.5's commit 3f: its cut-over record (noted 2026-12-17)

Commit 3f is the fourth of 131a's five. This note is its cut-over record.

**What 3f takes.** Row NE1's commit-3 cell. The lowering reads the model's named-evaluation answers
(`NamedEvaluationName` and `NamedEvaluationKey`, copied once per compile; `IsNamedEvaluation`,
`Syntax/FastCompiler.ModelFacts.cs`) in place of its own test for where a name is passed: a var, let or const declarator
passes the model's name to an anonymous function or arrow explicitly, an assignment or logical assignment to a name
passes it to an anonymous function, arrow or class explicitly, and object-literal values and class fields are named
where the model says a name is passed. The class name an anonymous class takes before its static elements comes from the
model at a declarator, as before, and the declarator adds no second naming call for it; the re-plan's class-creation
site is read as met through its inputs, as the owner's answer 149a chose.

**Its admitted moves and listed changes.** At its step d, probes V039 (`""` to `"f"`), V041 (`""` to `"a"`) and V042
(`""` to `"x"`) moved toward the specification's answer, as rows of the admit list already named them, and three rows of
its allow file named them; the other steps were equal to commit 3e's, and its step c passed its timing test at its first
taking. The owner's answer 148a chose: "List all (Recommended)" - 3f names at every site design-3f 3.9 lists (L1-L7
toward the specification, A1 away); the commit message and the records commit list each change; the gated steps move
only V039, V041, V042. Toward the specification, each on no gated input but the three probes (four vectors hold the
Script-level direct-eval form and keep their answer): a top-level var declarator of an anonymous function, arrow, async
function or generator in indirect-eval code, and a logical assignment to such a var; the same declarators and logical
assignments in a direct eval's code inside a function, for a var new to the function, and at a Script's top level, for a
var new to the Script, where the Script declares a binding of its own; a function's plain local var, parameter or
function declaration's binding, or a class static block's plain var; a var inside with stored to the object, and a
logical assignment to a with object's or the global object's property; a const for-loop head's binding, a function,
arrow or class assigned or logically assigned to it in the head's test or update, and a class so assigned in a let
head's update, which took a temporary's name or none; an eval shadow's write, and a write to `arguments` through its
holder's binding, where the forwarded store does not name; and a logical assignment, or such a write, to a read-only
binding (a function expression's own name, a const, a class's inner name or an import), which named nothing before. Away
from it, at a logical assignment and at an eval shadow's or an `arguments` write by plain assignment, not at a
declarator: an anonymous class whose own name property, set by a static element or a static block, has the string empty
or "native" (a Symbol with no, an empty or a "native" description, or an object converting to one of them, included) now
takes the assigned name where the store does not itself name it, a read-only binding included, and an object held there
is converted to a string at least once more, which can run user code, so a conversion that throws now throws, and a
cyclic one recurses without end. These are restated, with every effect a code reading found (a source name `native`,
which the runtime's placeholder test still reads as no name, among them), by the dated addendum of 2026-12-17 and its
revisions under the owner's answers 151a ("Trace, then addendum (Recommended)"), 152a ("Functions only at declarators
(Recommended)"), 153a ("List both under A1 (Recommended)"), 154a ("List them, no code (Recommended)") and 155a ("List
reach-0, no stop (Recommended)"); its last revision is the addendum of record. The design's 17 draft snippets were run
on commit 3e's build and on commit 3f's candidate, as the owner's answer 150a chose ("Diag runs on both (Recommended)").

**What 3f leaves.** With the commit that lowers functions and classes on the shared tree (commit 6), as the owner's
answer 149a chose ("With NE1's commit 6 (Recommended)"): a destructuring default's own naming rule (a default to a
parenthesised identifier is still named, where the specification names nothing); the class name before static elements
at the other sites (the negative class population's default-export row, which fails at the reference and at commits 3e
to 3g alike); literal-key name strings; and the module default export's naming test. Open: a name that a binding store
gives outside named evaluation (a catch binding, a for-of binding, a pending value from an array), outside the
compiler's folder; the eval shadow's parenthesised logical target, which adds no clear; the runtime's placeholder test,
outside the compiler's folder, which reads a class's own name and converts it, the cause of the change away; the right
side of a logical assignment to a name, compiled once for the with branch and once for the dynamic branch; one over-wide
comment line in the assignment visitor; and seven of 3f's comments that cite row NE1 without an answer number.

**The texts behind it.** The redo's design of commit 3f (2026-12-16), its dated addendum of 2026-12-17 and that
addendum's five revisions, the remake text and the restated predictions of its draft snippets, and the three-row allow
file name no filing in this bundle. They stay on the backup branch.

### SJL-15.5's commit 3g: its cut-over record (noted 2026-12-17)

Commit 3g is the last of 131a's five and of the commit-3 series. This note is its cut-over record.

**What 3g takes.** Row RS1's `TryResolveBinding` half and row FC1's commit-3 cell, in the two off-by-default instruments
that classify function sites for deferral (`RecordDeferrability`) and predict a deferred body's captures
(`PredictCaptures`), both in `Declarations/FastCompiler.CreateFunction.cs`. A function's free names, the kind of each
name's binding, whether its body may reach bindings by a name its text does not hold, and whether a named function
expression's own name is used are the model's (`FreeNames`, `DirectEvalOrWithWithin`, `FunctionNameReferenced`), copied
once per compile with the other per-function facts; a free name's binding is looked up only where the model's kind says
this compile holds one (`TryResolveFreeName`, `GlobalNameHasStorage`), and the binding itself stays the lowering's,
found by name. The compiler's own free-name scan stays, with no caller on the compile path. The name lookup keeps one
answer per identifier offset in a dictionary, and the Script's Annex B alias names also in a set (`MapNameReferences`,
`NameReferenceOf`, `IsScriptAnnexBAliasName`), the performance revision carried since commit 3b.

**Its moves: no program's answer.** Every step was equal to commit 3f's, row for row; its step c passed its timing test
at its first taking; one launch of the e step's Annex B population was ended by a container restart, with no answer, and
was taken once in full afterwards. The instruments' counts change where the model and the old scan differ, as the
owner's answer 157a chose: "List them, no stop (Recommended)" - the changed deferral and capture-check counts are
instrument counts, not answers; named in the message and R4; the two unsafe ones (arrow this no longer a capture; a
closure in a const/using loop head test or update missed) recorded as residuals for commit 10; any program-answer or
gated move still stops; the RS1 field-5 reading (the model kind decides which names hold a binding; the binding stays
the lowering by-name lookup) taken. Named here: a named function expression's own name used only in nested code,
defaults and computed keys in a var pattern, a name read before a let of the same function, class names and class member
keys, `this`, a parameter default naming a later parameter or `arguments`, block functions with no Annex B var binding,
lexical declarations in a switch case, an optional call of eval, the order of the free names, and a const or using loop
head's closure in its test or update; and a global name without storage that the lowering registers anyway, which would
move from bound to unbound, a form no input is known to hold. Two of these move a count away from its safe side: an
arrow's use of `this` is no longer charged as a capture, and a closure in the test or update of a const or using loop
head is looked up by its source name, which the loop's rewrite has renamed.

**The deferral instruments' tests.** The instruments are off by default, and step c is the only gated step that runs
their tests (step b runs the capture-layout tests, not the deferral-population tests). As the owner's answer 158a chose
("Grant one test run (Recommended)"), one filtered run of the deferral-population, capture-layout and free-name-scan
tests on commit 3g's candidate, before any gated step, passed 52 of 52 (18, 11 and 23), each equal to commit 3f's step
c; commit 3g's step c then gave its 7552 rows, equal to commit 3f's.

**What 3g leaves.** For commit 10, with the free-name scan's facade over the model: the scan itself, whose comment's
`debugger` claim is not what its walker does; its comments in the deferred body, the deferrable-functions and the
capture-layout sources, true while the scan exists; and the two count changes away from the safe side above, the loop
head's with the for-loop pass. For commits 4 to 9: the instruments' cell lookup by name, which reports the lowering's
binding where it differs from the model's declaration. Recorded: the counting test's blindness to a tiering change; two
comments above the name lookup that still say the answers are sorted by offset beside the line that says they are no
longer sorted; and the capture prediction's remark "exactly the set", which the loop head's form does not meet.

**The texts behind it.** The redo's design of commit 3g (2026-12-17) names no filing in this bundle; it stays on the
backup branch.

### SJL-15.5's commit-3 series, 3a to 3g: its close (noted 2026-12-17)

The commit-3 series that the session's reading (s) of 2026-12-06 allowed is complete with commit 3g: 3a and 3b in the
order of the owner's answer 87a, 3c to 3g in the order of answer 131a, each gated by its own seven steps and compared
with the commit before it. Its later stages are planned with the owner, as answer 133a chose: "Re-plan after 3g
(Recommended)" - After 3g and its records commit, a paper stage drafts the stage map from the correspondence table, the
Broiler.VM milestone's SJL-15.5/15.6 sections and what 3c-3g leave, then asks you to approve the map and the two
test-tool changes commit 4 needs (extending the commit order, and letting commit 4 sit on the records commit after 3g).

**The parse goal.** No commit of the series read the parse goal, as the owner's answer 156a records ("After 3x, recorded
(Recommended)"). Answer 114a's form for a module body parsed under the eval goal goes to the first later commit that
changes the parse goal, and its run-time part stays the owner's (answer 83a). The eval-code group goes to commit 10: the
eight tests of eval code's own scope, the eval form of snippet 3a-50, the eval-flag site of the Annex B arrow copy, and
the eval-argument write scan's arrow tests.

**Where the open items go.** As the owner's answer 159a chose ("Named later home (Recommended)"), each is recorded open
with its reach and a later code home: the arrow whose own body declares `var arguments` and shares the enclosing
function's object, with the family of commit 3e's listed change (on no gated input), with the storage commits 4 to 9;
3a's chain at a `With` entry and at a holder whose parameters hold a direct eval, the run-time declaration of
`arguments` under a with, and the holder-chain check's coverage limit (each on no gated input), with commit 10. The two
known answers that differ from the specification's, 3d-06 and 3e-09, on no gated input, are recorded above, and the
class-kind parameters of the class-creation path (a constructor's `createClass` and `forceStrictMode`), which no commit
of the series took, are recorded open; these, and every item the notes above record as open without a home, are placed
by the re-plan of the later stages. The unused private-name helper goes to the later compiler cleanup, and the two "No
label found" jump fallbacks go to commit 5, as the owner's answer 132a chose ("Table governs (Recommended)"); no commit
of the series changed `Execute`'s parameters, so its three binding lists are re-placed with the eval commit of the
correspondence table (commit 8), whose design takes `Execute`'s signature.

**The e step's populations.** Every design of the series read the e step's three negative populations (eval code, Annex
B, class elements) and predicted them, and every commit's steps gave the predicted rows; at commit 3g they gave 694,
2102 and 5924 rows, each equal to commit 3f's and the reference's. The prediction premise the session's reading (viii)
carried for them is discharged at the series' close.

**The lost texts.** The revised texts of commit 3b's design, and a session point and two residual texts of that design,
lost with the records of 2026-12-10/11, were not applied (answer 88a); they are closed as lost.

**The public surface.** Commits 3c, 3f and 3g add, change or remove no public member; commits 3d and 3e change
`FastFunctionScope`'s, recorded in `docs/public-api.md` in this commit.

**Corrected in place by this commit** (the records commit after commit 3b is not changed). In the note above on commit
3b: "holds `arguments` only when a non-arrow function's body hoists or lexically declares that name" reads "holds
`arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that name",
because the list adds every parameter name, so a parameter named `arguments` is in the list, arrows included; "its
amendment of 2026-12-15 with corrections 1 to 4, the diagnosis" reads "its amendment of 2026-12-15 with corrections 1 to
4 and the dated correction of 2026-12-15 to its draft of Q-155-86, the diagnosis", because that dated correction, which
replaces the earlier drafts of that question, is one of 3b's texts; and "the list goes with the later commit of the
series that changes `Execute`'s parameters" reads "the list goes with the later commit that takes `Execute`'s signature,
the eval commit, since no commit of the series changed `Execute`'s parameters". Nothing here is a run of the rule; every
clause is unmet, and none of it is accepted.
