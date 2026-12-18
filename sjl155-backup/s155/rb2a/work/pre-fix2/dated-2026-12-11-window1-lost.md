# Bundle SJL-15-001's B-1 step d (Broiler.JS), dated 2026-12-11, written after SJL-15.5's lost B-1 runs were seen and before the redo's reference run: window 1's probe sets recorded as lost and not taken at B-1's step d, and the rows admitted in them recorded as not read, as the owner's answer 89a of 2026-12-11 names, and nothing wider

**Status of this file: a DRAFT** (stage RB-2a of the B-1 redo, 2026-12-11; revised by the RB-2a fixer the same day).
It becomes the dated text 89a orders when the session fixes it and logs its SHA-256 with the time, before the redo's
reference run. Until then it is not filed and decides nothing. Everything below is written as the text will read once
fixed. **At fixing, before the SHA-256 is logged:** (1) this status paragraph is deleted, so that the hashed file
starts at its title line, a blank line, and the "Written" paragraph; (2) every placeholder in angle brackets is filled:
`<BACKUP>` by the commit on the session's backup branch that first holds the records file with its lines L923-L928
(B0, `75ab7695`, was pushed at 2026-12-11T07:06:07Z, the time the answers 87a to 90a carry, and the session record
after them reports B0's push, so B0 is not assumed to hold them), and `<P-RULES>`, `<P-INV>` and `<P-REPLAN>` by the
paths there of the records file, the loss inventory and the re-plan draft, each read by `git ls-tree`; (3) each
`[RECORDS ...]` quote is re-cut from that commit and checked byte-equal; the fixing step fails if any `<` placeholder
`>` of these four names remains.

**Written:** 2026-12-11, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` (`main`, Broiler-Platform/Broiler.JS#1157, which is A-2's base `783e5759` plus
`docs/` only) and at Broiler.VM `731c0afc53060139f3b9ed93d468e3d2427051d6`. SJL-15.5's local branch `sjl-15-5` does not
exist: it was lost with its container between 2026-12-10T20:40:19Z and 2026-12-11T05:26:08Z, with commits 1 to 1c, commit
2, its merge, R1, 3a and R2, every scratch output and every scratch record (the loss inventory, `<BACKUP>:<P-INV>`,
sections 1 and 2). It is written **after SJL-15.5's B-1 runs were seen** (B-1r, B-1c1 to B-1c1b, B-1c2, B-1c2r, and the paper stage
B-1c2s), after the loss, after the records rebuild under the owner's answer 85a, and after the owner's answers 87a to
90a. It is written **before the redo's reference run** at `783e5759` and before any gated step of the redo. None of
those runs is a run of this bundle's rule: the rule reads "**No run is taken before the base it names exists**"
(`decision-rule.md:81-83`), and SJL-15.5's base commit does not exist. Seen before it was written, besides those runs:
the revisions of 2026-12-03 to 2026-12-08 and what each says it saw; SJL-15.5's predeclared list with its addenda of
2026-12-04b, 2026-12-05 and 2026-12-06; the records rebuild's reconstruction (`<BACKUP>:<P-RULES>`, titled a
RECONSTRUCTION, whose last section "Records after the loss" holds original records, not reconstructed ones), its loss
inventory (`<BACKUP>:<P-INV>`) and re-plan (`<BACKUP>:<P-REPLAN>`); and readings of both repositories by `git show` and
`git grep`. `SCRATCH` below names the lost scratchpad, as this bundle's dated files use it. **Owner:** the Broiler.JS
maintainer. **Reviewer:** none; every role is one person (the programme's EX-30), and this text does not claim that anyone independent has read it.

**When it was fixed, and when it is filed.** This text is fixed, and its SHA-256 logged with the time, before the redo's
reference run is started. It is committed at once to the session's backup branch (`claude/busy-lamport-m3yprr-sjl155-backup`,
under the owner's answer 86a), and it is filed byte-identical to the text so logged in this bundle by the redo's records
commit (R1, after commit 2 and its merge), so that the logged SHA-256 shows that nothing in it changed after any redo run
taken between its logging and its filing.

**Whose decision.** This text is written by the owner's answer 89a of 2026-12-11 to Q-155-46, an answer of the owner's
own, not one taken under the owner's direction of 2026-10-18 (the standing direction under which the session's readings
are taken), asked together with Q-155-44, Q-155-45 and Q-155-47 after the records backup B0 and the rebuild package were
seen, and answered at or before 2026-12-11T07:06:07Z (the records file's heading of answers 87 to 90, L923), after the
lost B-1 runs, the loss and the rebuilt records were seen. The records file holds the answer line only (the chosen
option's label and the session's record of its text, and the labels of the options not taken), quoted here as it holds
it; **that text is this file's decision**:

[RECORDS <BACKUP>:<P-RULES> L926] (in its section "Records after the loss", original records)

~~~~~text
89a (Q-155-46). "Record lost, drop from d (Recommended)": a dated text written before the redo's reference run records window 1's probe sets as lost and not taken at B-1's step d; rows admitted in them (48b's eight items, 79a's four) are recorded as not read; step d keeps the engine vectors, the bundle's probes and new B-1 probes and snippets written and hashed before any run. Not taken: "Hold for a copy"; "Re-write the sets on paper".
~~~~~

The question as asked is not held by the records file, which records the answer line only, nor by any other surviving
record of the rebuild. The re-plan draft's text of the call, as the session drafted it, is quoted for context only, cut
mechanically from its JSON lines (the question and the chosen option's description); **it is not proven byte-equal to
what was asked** (that it was asked as drafted is the session's inference), and where it differs from the answer line
above (it adds, among other wording, "which makes 79a's re-filing under Q-155-45 moot" and "written on paper"), the
answer line decides:

[RECORDS <BACKUP>:<P-REPLAN> L282, L286] (section 9.2, the drafted call; raw JSON lines)

~~~~~text
      "question": "SJL-15.5 (Q-155-46): step d takes window 1's probe sets (the predeclared list's section 6 and the 2026-12-04b dated file), and answers 48b, 53b with reading (u), 78b and 79a admit or route rows in them (s04/fix/probes, s05/probes, s06/wprobes, s07/rv-corr/probes). Their programs lived only in the lost scratch: neither repository holds them; only the 2026-12-04b companion list pins three of them by SHA-256 (k04-dynfn.js, k06-early.js, k09-gate-forms.js), and of the others only y04-eval-read-nested-gated.js survives as text. B-1's own 12 probes and every development-check snippet set are lost too. Seen before writing: the merged predeclared list and the 12-04b and 12-06 dated files, a search of both repositories for the probe file names, and the transcript. How should step d treat the lost probe sets?",
          "description": "A dated text, written before the redo's reference run, records that window 1's probe sets are lost and are not taken at B-1's step d; the rows admitted in them (48b's eight items, 79a's four) are recorded as not read, which makes 79a's re-filing under Q-155-45 moot. Step d keeps the engine vectors, this bundle's probes and new B-1 probes and snippets, written on paper and hashed before any run."
~~~~~

It is read with the answer given with it on the lost answers' words (88a), whose sentence on 79a 89a makes moot:

[RECORDS <BACKUP>:<P-RULES> L925] (in its section "Records after the loss", original records)

~~~~~text
88a (Q-155-45). "Words carry, lost re-asked (Recommended)": 74a, 76a, 77a and 83a carry as their surviving words read; a lost text (78a/78b, and 80a outside step c) is not applied from a summary: where it would govern, the merged 35c ("rerun once, then ask") applies and the case comes to the owner. 79a's re-filing applies only if window 1 is taken at step d (moot under 89a). Not taken: "All carry as reconstructed"; "None carries; re-ask each".
~~~~~

Everything this file says beyond those words (which sets and rows it names, what "not read" means, and what it does
not admit) is the session's reading of 89a, labelled where it stands, and the owner may overturn it. It changes no rule
of Broiler.VM's or of any other bundle.

**What this file is, and is not.** It is not a revision of this bundle's rule: it changes no part, class, row, table or
bound of `decision-rule.md` or of its revisions, so it does not quote the rule whole and does not count among the rule's
revisions. It changes what B-1's step d takes, a scratch step that the revision of 2026-12-04b defines and that is no run
of the rule. **Its name** is the date and its subject; it is filed as
`docs/evidence/sjl-15-001/dated-2026-12-11-window1-lost.md`; the name decides nothing.

## Why it is written

Step d, as the revision of 2026-12-04b defines SJL-15.5's scratch steps (A-3's, taken again at B-1) and the revisions
of 2026-12-05 and 2026-12-06 repeat, takes window 1's probe sets:

[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L10-13] (the step definitions; step d is "the engine-level vectors, this bundle's probes and window 1's probe sets")

~~~~~text
the parse-corpus tool of bundle `sjl-12-001` at the configurations P and K; step b, its `--dump`, the codes reading aid,
part C's comparison by the draft classifier and the test classes [`inputs/closure-suites.txt`](inputs/closure-suites.txt)
names; step c, the compiler, parser and integration test projects; step d, the engine-level vectors, this bundle's
probes and window 1's probe sets; step e, three subsets of test262 with negative tests, in both variants), each compared
~~~~~

and the predeclared list gives them, with this bundle's probes, at its section 6:

[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md L159-171] (section 6, whole but its heading)

~~~~~text
[`probes.tsv`](probes.tsv): **89 probes** whose Broiler.JS answer at `6fda6ca4` differs from the specification's
(`PA`'s `matches` column `x`), each expected to give the specification's answer after: **83 timing probes** (row EE1;
48 of `CTT`+`CET` rows, 29 of `C1T`+`CTT`+`CET` rows, 6 of `C1T` rows alone, EE0054 and EE0138) and **6 value probes**:
V010 (FF4, `"2,2"` -> `"2,1"`), V015 (FF5, `2` -> `1`), V039, V041, V042 (NE1, `""` -> `"f"`, `"a"`, `"x"`), V046
(EA0007, `undefined` -> SyntaxError). **The 82 other probes: no move in outcome or error type.** But **39 of them
record a Broiler.JS refusal's message** (`PA`'s `broiler_js` column "THROWS ... SyntaxError: <text>", `matches` not
`x`): 24 of row LB1 (the T group's jump probes), 9 of EE1 (T004-T006, T076, T115, T116, V050, V052, V053), 5 of PN1
(T112-T114, T117, V036) and 1 of EA0007 (V047) (`../fix/probe-msgs.tsv`, from `PA` extracted by `git show`). After
SJL-15.5 these refusals come from the model through the message table PR-155-5 moves, whose changed texts are class M
at part C (`R:56-57`). **Each of the 39 may move in its message text only, same SyntaxError at the same point, listed
with both texts as class M lists them**; a move of outcome or type is a stop. (A verifier counted 34, the T group
alone; the five V probes record messages too.) Window 1's probe sets
(`SCRATCH/sjl-rest/w1/s03/verify/probes/` and later), run at A-2 for reference: **no move** but under K14.
~~~~~

**Window 1's probe sets are lost.** Their programs lived only in the lost scratch root (`SCRATCH/sjl-rest/w1/s03/verify/probes/`
and the later sets the surviving records name: `s04/fix/probes`, `s05/probes`, `s06/wprobes`, `s07/rv-corr/probes`).
Neither repository holds them: a `git grep` for their file names at Broiler.JS `18345e2b` and Broiler.VM `731c0afc` (the
records rebuild's check of 2026-12-11) finds only this bundle's companion list of 2026-12-04b and the dated files, which pin three programs by SHA-256
(`k04-dynfn.js`, `k06-early.js`, `k09-gate-forms.js`); of the others only `y04-eval-read-nested-gated.js` survives, as text,
in the session's transcript (the loss inventory, `<BACKUP>:<P-INV>`, section 2.10). So step d cannot take them as defined, and the
rows that admit answers in them cannot be read against any run.

## What changed

1. **Window 1's probe sets are recorded as lost and are not taken at B-1's step d** (answer 89a). From this text's
   logging on, B-1's step d, at every stage (the redo's reference run at `783e5759` and its commits included, and 3c and
   the later B-1 stages), takes no window-1 probe set, runs no window-1 program, and compares no window-1 answer; the
   answer names no end point and this text adds none. The three pinned
   programs are lost with the rest; their SHA-256 values in the companion list of 2026-12-04b stay as filed.

2. **The rows admitted in them are recorded as not read** (answer 89a: "48b's eight items, 79a's four"):
   - **Answer 48b's eight items** (seven probe items and one changed message, as this bundle's README reads "eight",
     `README.md` L1332-1334 at `18345e2b`), admitted by
     the revision of 2026-12-04b, item 3, with their rows as the owner's answer 50b let them stand:

[MERGED Broiler.JS@18345e2b:docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md L186-202]

~~~~~text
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
~~~~~

     They stand in this bundle as filed (the revision of 2026-12-04b and its companion list's rows 14-21, SHA-256
     `d7e5d019...`; the revision of 2026-12-05, item 2), with the history the dated files give them; no step d of the
     redo reads them.
   - **Answer 79a's four rows** (`y03-eval-read-with-around-gated` in `s04/fix/probes` and in `s05/probes`;
     `w06-with-eval-before-after` and `w15-eval-call-with` in `s06/wprobes`), whose dated text, list and allow file of
     2026-12-10 are lost (`faad58b8`, `35117dc8`, `SCRATCH/sjl-rest/s155/b1/c3b/allow-prev.txt` `8d9ab527`); 79a as the
     records file holds it:

[RECORDS <BACKUP>:<P-RULES> L200] (in its reconstructed section 3: rules line 447, byte-exact from the transcript as that section records it)

~~~~~text
- **79a (3b's predicted moves against 3a, each to the edition's answer: w06-with-eval-before-after (s06/wprobes) number:number to number:function; y03-eval-read-with-around-gated (s04/fix/probes and s05/probes) number:number to number:function; w15-eval-call-with (s06/wprobes) false:false to true:fn, superseding its 2026-12-09 row under 78b; d2-18 object to number; every other window-1, corpus, test and vector answer predicted unchanged; latent moves carried to B-2):** "Admit them by row now (Recommended)": A dated text and companion list, written before 3b runs, admit the four rows at their edition answers; w15's new row supersedes its 2026-12-09 row. The session writes 3b's allow file with the same four rows against 3a, and 3b runs once. Any other 3b answer, or one of these rows at another answer, still stops at Q-155-7, and route 2 then applies. Not taken: "Admit after the run" (3b runs, stops at Q-155-7 at step d, then a dated file, a new script version and a retake of 3b); "Keep F5 out of 3b" (F5 to a later commit, reopening 78b).
~~~~~

     *The session's reading:* "not read" covers with them answer 82a's object (79a's files carried "unchanged" to 3b's
     retake) and the 2026-12-09 row for `w15-eval-call-with` under 78b, which 79a's row superseded and whose text is
     lost; neither is re-filed (88a: "79a's re-filing applies only if window 1 is taken at step d (moot under 89a)").

3. **What step d keeps** (answer 89a): **the engine-level vectors** (corpus revision 45, run by
   `Broiler.JavaScript.Vectors.Tests`, `Category=EngineCorpus`, as the companion list of 2026-12-06 names them, with the predeclared list's part E and the
   addendum of 2026-12-06); **this bundle's probes** (`probes/probes.tsv`, 171 probes, the programs of `probes/probes.js`, with
   the predeclared list's section 6); and **new B-1 probes and snippets, written and hashed before any run**. *The
   session's reading:* a new B-1 probe or snippet is written from the correspondence rows, the predeclared list and the
   redo's designs; none is a re-writing of a window-1 program from its surviving name or text (89a's option not taken,
   "Re-write the sets on paper"), none carries a window-1 probe's name, and `y04-eval-read-nested-gated.js`'s surviving
   text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides
   nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design. They are listed with their SHA-256 in the redo's stage records before the reference run,
   and the reference run takes them as it takes the vectors and the bundle's probes.

## What it does not admit

- Any move: it admits no row, no class and no answer, and widens nothing in the predeclared list or its addenda.
- Any reading of a window-1 answer by another route: a window-1 program that reappears (a copy, a re-writing) is not
  taken at step d under this text; whether it may be is the owner's (89a's option not taken, "Hold for a copy").
- Any change to the flagged differences: K14's entry ("**no row**; expected no move", predeclared list section 7)
  stands for every probe, vector and test the redo's steps do take.

## How it reads

- **"Not read"** means: no step d of the redo takes, compares, reports or admits those rows; they stay in this bundle
  as filed, with the dated texts that admitted them, and nothing in them is withdrawn.
- **Consequences named, not decided** (*the session's reading*): the session's reading (u) of 2026-12-06 (window-1
  moves seen in development checks, `k01`, `k02`, `k07`, `w12`, "measured at commit 3's gated steps") and K14's
  window-1 probes (the predeclared list's section 7: "q01, q02, q04; x02, x05-x08, y03, y04, y06; z01-z14") can no
  longer be measured at step d; the redo's 3a and 3b designs say how their rows are checked by new B-1 probes, and any
  move a gated step shows outside the list is still Q-155-7. **A point the owner may overturn:** the session checks
  K14's family at step d by new B-1 probes of the same shapes (a block function named `arguments` in a non-arrow
  function, in an arrow with non-simple parameters, and its copy-out), written from the merged words of answers 32-34
  and K14's entry, not from the window-1 programs' names or texts; whether that stays on the right side of 89a's
  option not taken, "Re-write the sets on paper", is the owner's to say.
- **It is written after runs were seen.** The lost B-1 runs, and A-2's and A-3's before them, were seen before it was
  written; it says so, and **whether that makes it weaker evidence is left to the owner**.

## What it decides, and what it does not

- **It decides** B-1's step d population from its logging on (the redo's stages and every later B-1 stage): the
  engine-level vectors, this bundle's probes, and new B-1 probes and snippets hashed before any run; and that 48b's eight items and 79a's four rows are recorded as not read.
- **It does not change** this bundle's rule, its classes, its tables or its predeclared list, and adds no row to the
  corrections.
- **It does not decide** how the redo's commits are designed, how step c is read (the owner's answer 90a), or whether
  window 1's sets may return; and it takes no reading of any part and declares nothing met.
- **The alternatives not taken** in answer 89a are the owner's, quoted above.
