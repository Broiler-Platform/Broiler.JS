<!-- SPDX-FileCopyrightText: 2026 Broiler Platform contributors -->
<!-- SPDX-License-Identifier: Apache-2.0 -->

# Bundle SJL-15-001 - shared static semantics: Broiler.VM's rule and correspondence

**Milestone:** SJL-15 of the shared JavaScript libraries programme,
[`sjl-15-static-semantics.md`](../../javascript-shared-libraries/milestones/sjl-15-static-semantics.md): its work package
SJL-15.1, for this family. The windows this bundle judges are SJL-15.3, this family's lowering on the model with the
binder pass deleted, and SJL-15.4, the slice path rebuilt on the shared tree and model.

**Rule:** [`decision-rule-area.md`](decision-rule-area.md), written at SJL-15.1, before any change it judges exists, and
revised the same day, before any run and before the branch that carries both merged, by
[`decision-rule-area-revised-2026-11-16.md`](decision-rule-area-revised-2026-11-16.md), which quotes it whole and leaves
it unedited: the tools read the slice binding table through one member of `SliceCompilation` (JSD-0088's decision
D-tables); the inputs part S expects to differ at window 2 are named in three classes, H, R and C, each put to the owner
by decision D-census; rule I5 registers each type deleted whole by type and each other member by member; a `--checks`
row a window deletes is listed with what replaces it; and the precedents' parts are named by their own bundles'
letters and revisions.
*(Noted 2026-11-16, after SJL-15.1 merged.)* The rule is revised a second time the same day, before any run, by the
owner's answer to JSD-0088's decision D-census ("Admit listed rows"), in
[`decision-rule-area-revised-2026-11-16b.md`](decision-rule-area-revised-2026-11-16b.md), which quotes the rule whole
and leaves both earlier files unedited; the rule commit is the commit that carries all three files. Part S admits at
window 2 class H (row SL4, hand-offs H23 and H25), class R (rows SL2, SL3, DE3 and EE1) and class C (row SL5), each
listed by row: class H now, its inputs completed at the base run, and classes R and C from the window-2 base run's
reports, the listing committed or retained here with the time it was written before any after run of window 2 is taken;
every other byte difference still fails part S. SJL-15's clause 5 is
revised to match, before any evidence.
*(Noted 2026-11-23, by JSD-0088's decision D-ab1.)* The rule is revised a third time, before any run, by
[`decision-rule-area-revised-2026-11-23.md`](decision-rule-area-revised-2026-11-23.md), which quotes the rule whole and
leaves the rule and both revisions of 2026-11-16 unedited; the rule commit is from then on the commit that carries all
four files, and the note of 2026-11-16 above's "the rule commit is the commit that carries all three files" reads as of
2026-11-16 until 2026-11-23 and is left as written. At window 1 only, it lists row AB1, Annex B.3.3's block-function
aliases, a correction of Broiler.VM across both engines: part A gains class ED, the variants of test262's
`annexB/language/function-code/block-decl-func-skip-arguments.js` whose verdict moves from pass to fail because SJL-15.3
follows the pinned edition, the file at `ccaac100` asserting an earlier edition's reading, and any other variant that
moves for row AB1's reason, each listed with the row; and part B's class F gains row AB1, an accepted input's artifact
bytes moving for that reason alone, listed with the decoded difference. Every other line of the rule and of its
revisions stands. Decision D-ab1 is the session's, taken under the owner's direction of 2026-10-18, and the owner may
overturn it. It waits on no item of "What waits, in order" below and changes none.
*(Noted 2026-11-28, later, before the tools commit exists, by the dated note of that day on JSD-0088's decision
D-tables.)* The rule is revised a fourth time, before any run, by
[`decision-rule-area-revised-2026-11-28.md`](decision-rule-area-revised-2026-11-28.md), which quotes the rule whole and
leaves the rule and its three revisions unedited; the rule commit is from then on the commit that carries all five
files, and the note of 2026-11-23 above's "the rule commit is from then on the commit that carries all four files"
reads as of 2026-11-23 until 2026-11-28 and is left as written. The tools commit's second condition, as the revision of
2026-11-16 reads it, also names the profile's API baseline, `src/Broiler.VM.Profile.JavaScript/docs/api/public-api.txt`,
"for the lines of that member alone (rule N10)", the member being the one decision D-tables names. Every other line of
the rule and of its revisions stands. The revision is the session's decision, taken as recommended under the owner's
direction of 2026-10-18, which the owner may overturn, and it is flagged for the owner. The note of the same day after
"What waits, in order" below records it there too.

**Correspondence:** [`correspondence.md`](correspondence.md), this family's half, read from code at Broiler.VM
`a86b6f5d` and against the model surface at Broiler.JS `6fda6ca4`. Broiler.JS's half fills its column by a dated note in
Broiler.JS's own change for SJL-15.1.
*(Note of 2026-11-17, after Broiler.JS's SJL-15.1 merged: by Broiler.JS's decision D-js-column, Broiler.JS's column is
held in its own bundle `sjl-15-001` as `correspondence-broiler-js.md`, and the Broiler.VM change that completes
JSD-0088's X2 and X6 copies it here; it is filled in [`correspondence.md`](correspondence.md) by that file's dated note
of this day, which carries both halves. The sentence before this note read "Broiler.JS's half fills its column by a
dated note in Broiler.JS's own change for SJL-15.1" and is left as written.)*

**Records:** [JSD-0088](../../../src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md),
the area verdict, with decisions D57 to D66 as the documents quote them and the owner's decisions of 2026-11-16.

**Owner and reviewer:** one person holds every role (EX-30), and nobody independent has read this bundle.

**State:** a rule and a correspondence, of 2026-11-16, at SJL-15.1. **Nothing here is a verdict, and no run of the rule
has been taken.** No run can be taken yet: the rule takes every base at the first parent of a window's merge, and
neither window, nor the tools commit, nor the pin commit that admits a stream version carrying the model, exists. A
collector joins this bundle when there is a run to take.

*(Noted 2026-11-30, at SJL-15.3, window 1, on the branch `vm-w1-2026-11-29` as its second commit, before any code of the
window; the paragraph above is left as written.)* Its sentence "No run can be taken yet: the rule takes every base at
the first parent of a window's merge, and neither window, nor the tools commit, nor the pin commit that admits a stream
version carrying the model, exists." no longer holds in its last clause: the tools commit `0ef50e22`
(Broiler-Platform/Broiler.VM#237) and the pin commit `61a9c37f` (Broiler-Platform/Broiler.VM#239) exist. It now reads:
no run can be taken yet, because the rule takes every base at the first parent of a window's merge, and neither
window's merge, and so neither window's base, exists. Its other sentences, "Nothing here is a verdict, and no run of the
rule has been taken." and "A collector joins this bundle when there is a run to take.", still hold. Window 1's branch is
read in the note of 2026-11-30 at the end of this README ("Window 1 is being built, and its runs are not taken"), whose
quotation of this paragraph, "No run of the rule has been taken ... A collector joins this bundle when there is a run to
take", leaves out the clause read here.

**What the rule names before it exists**, each by definition: the rule commit (the commit that carries the rule); the
tools commit; the pin commit, which admits the version of the shared stream the owner publishes with the model and moves
the vectors pin to the `semantics` vectors; and, for each window, the after commit (the merge that lands it) and the base
(its first parent). The rule's header gives each one's conditions. **Not a run of the rule:** any output taken at
another commit, a "before" output at the rule commit among them.

**What waits, in order**, none of it in this repository but the last three:
- Broiler.JS's half of SJL-15.1: its records, its `semantics` vectors (decision D61), its rule and its column of the
  correspondence *(merged in Broiler.JS as `e4e45d38`, Broiler-Platform/Broiler.JS#1120, observed 2026-11-17, with
  its `semantics` vectors at corpus revisions 42 and 43; its column is filed in this bundle's
  [`correspondence.md`](correspondence.md), and its half of JSD-0088's X2 and X6 completed, by dated notes of that
  day; this item no longer waits)*;
- Broiler.JS's later corpus revision with the eval-code inputs of probes V029, V030 and V046, classified on both
  engines' runs, before any SJL-15.2 code *(added 2026-11-17, after Broiler.JS's SJL-15.1 merged, by its decision
  D-js-revisions' note of that day)*;
- SJL-15.2's model in Broiler.JS, each merge before Broiler.JS's SJL-14 cut-over a dark window of SJL-14 under its
  decision D52, and none during SJL-11.5's hold; and none before the Broiler.VM change that carries Broiler.JS's column
  and JSD-0088's dated note completing X2 and X6 has merged, by Broiler.JS's rule revision of 2026-11-17 *("; and none
  before ... 2026-11-17" added 2026-11-17, after Broiler.JS's SJL-15.1 merged)*;
- the owner's publication of a stream version carrying the model (JSD-0083's decision D30);
- this family's tools commit and pin commit;
- the owner's answer to JSD-0088's decision D-census, before any run of part S *(given 2026-11-16, "Admit listed rows",
  and filed by the rule's revision of that day; read "the owner's answer to JSD-0088's decision D-census, before any run
  of part S;" until then)*;
- SJL-15.3's and SJL-15.4's windows, outside SJL-11.4's window, and then this bundle's runs at each base and after commit.

*(Noted 2026-11-23, after SJL-11.5's merge in Broiler.JS, observed; the list above is left as written.)* Its third
item reads "and none during SJL-11.5's hold". On Broiler.JS's default branch, at `69a8a13b`: SJL-11.5 merged as
Broiler-Platform/Broiler.JS#1126, `b2b226cd3158f0b7d990a3f4fecbe75b259b4fa1`, whose first parent is its base commit
`5429c406`, and "The hold of decision D16 ended with that merge" (Broiler.JS's `docs/roadmap/SharedLibraries.md`,
SJL-11); its after records merged as Broiler-Platform/Broiler.JS#1127, `fefb4f9c9331b7d16349ed2a1721285f2fb69fef`.
That plan reads "That hold ended with SJL-11.5's merge", and, under Broiler.JS's reading B4 of SJL-14, "W2 merges before
any SJL-15.2 model merge, so none is such a dark window"; from W2's first base run until W2 merges nothing merges to its
default branch, by the owner's answer 9 of 2026-11-19, "Allow the W2 hold", the owner's own: "The hold then starts at
the first base run, and nothing merges to Broiler.JS main until W2 merges". W2 is not merged there. So the third item
now waits, as Broiler.JS's records state it, on W2's merge, with none of SJL-15.2's model merging during W2's hold, and
on the later corpus revision of the second item, which that branch does not yet hold; its "each merge before
Broiler.JS's SJL-14 cut-over a dark window of SJL-14 under its decision D52" has no subject under reading B4. No other
item changes.

*(Noted 2026-11-24, after W2's merge in Broiler.JS, observed; the list and the notes above are left as written.)* The
note above reads "W2 is not merged there. So the third item now waits, as Broiler.JS's records state it, on W2's merge,
with none of SJL-15.2's model merging during W2's hold, and on the later corpus revision of the second item, which that
branch does not yet hold". W2 merged as Broiler-Platform/Broiler.JS#1129, `83a9bd82a5d258d3001468095ebf43f9efc3e9a7`,
and "**The hold of the owner's answer 9 ended** with that merge" (Broiler.JS's bundle `sjl-14-001`'s README, at
`4f697339d2b360b422d4c0e32898cefca3423d95`, the merge of Broiler-Platform/Broiler.JS#1130). So of what that note names,
the third item now waits only on the second item's corpus revision, which Broiler.JS's default branch, at `4f697339`,
does not yet hold: its `conformance/vectors/REVISIONS.md` lists revision 43 last. No other item changes.

*(Noted 2026-11-24, later, at Broiler.JS's corpus revision 44, observed; the list and the notes above are left as
written.)* The note above reads "the third item now waits only on the second item's corpus revision, which Broiler.JS's
default branch, at `4f697339`, does not yet hold". That revision has merged: Broiler-Platform/Broiler.JS#1131,
`8b1fa311da6af71baac6378e8b4f8597a99c1312`, its first parent `4f697339`, adds corpus revision 44, whose row in
`conformance/vectors/REVISIONS.md` reads, "[…]" marking a figure left out, "Adds […] `DirectEval` vectors, `since: 44`,
the eval-code inputs of probes V029, V030 and V046 of Broiler.JS's bundle `docs/evidence/sjl-15-001/probes/`, which
revision 43 did not carry", and classifies both engines' runs on them in
`scripts/conformance/semantics-divergences.txt`. Of Broiler.VM's, row 44 reads "run at its origin/main `90e4cd24`
(Broiler-Platform/Broiler.VM#223) from a scratch archive of revision 44's corpus as drafted and a scratch pin", and
Broiler.JS's bundle `sjl-15-001`'s `engine/commands.txt` records Broiler.VM's run on the corpus as committed too, by the
pin `broiler-vm-revision-44.pin`. So the second item is done, and the third, SJL-15.2's model, waits on none of the items
before it; Broiler.JS's records name it next, "so SJL-15.2's model comes next, then SJL-15.5, then the evidence" (its
`docs/roadmap/SharedLibraries.md`, the note of 2026-11-24 on "The order of SJL-15's Broiler.JS work"). The fourth and
fifth items, the owner's publication and this family's tools commit and pin commit, still wait on the model. Of this
family, row 44 reads: "none of the […] vectors differs, so these vectors do not show the answer row AB1 records for
Broiler.VM on probes V029 and V030, whose sources ran as an indirect eval's code, and nothing is classified for them".
The answer [`correspondence.md`](correspondence.md)'s row AB1 records for this family on those probes was given as an
indirect eval's code, and the vectors are `DirectEval`, "as eval code a direct eval at a Script's top level evaluates"
(row 44); nothing is classified for them, no row's class changes, and a later corpus revision could add the indirect
form. These runs are Broiler.JS's, retained in its bundle `sjl-15-001`'s `engine/`; they are no run of this bundle's
rule, which takes none before the bases it names exist, and this family's vectors pin does not move. No other item
changes.

*(Noted 2026-11-25, at Broiler.JS's SJL-15.2 stage 1 and its part B, observed; the list and the notes above are left as
written.)* The note above reads "So the second item is done, and the third, SJL-15.2's model, waits on none of the items
before it". The third item's model has begun to land. SJL-15.2's stage 1, "the model's foundation", merged as
Broiler-Platform/Broiler.JS#1132, `be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, whose first parent is `8b1fa311`, the
merge of corpus revision 44; Broiler.JS's bundle `sjl-15-001`'s README names it its first model commit, having read
before the merge that "It lands after Broiler-Platform/Broiler.VM#214 and #217, each named above with its commit, and
after corpus revision 44". Part B of that bundle's rule was taken at it and at its first parent, and read in
Broiler-Platform/Broiler.JS#1133, `2545e1818e246cad506c7b67a3d6c470c0a43375`, records only: "part B read MET on the
retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`), limited to them; the
part's verdict waits for the last model commit before the base", taken as recommended under the owner's direction and
"flagged for the owner", the alternatives not taken being "to read part B NOT MET at `be6c4a5c` because that run's first
attempt concluded `failure`, as bundle `sjl-13-001`'s third revision of 2026-11-03 [...] reads its own part D on a push
run's first attempt ("its first attempt decides, and every attempt is retained"), a precedent this reading does not
follow; or a dated revision of the clause saying which attempt of a run it reads, which would be the owner's, since the
runs have been seen". That is Broiler.JS's reading of its own bundle, not a run of this bundle's rule, and judges
nothing here. The rest of the model is still to come, by Broiler.JS's decision D-js-stages, "**Stages 1, 2, 3, 4, 5a,
5b, 5c, 6, 7 and 8, one merge each, in that order**, part B taken for each before the next merges".
Broiler-Platform/Broiler.JS#1134, `2259fd4a1860aefc68d49b8f6f9f0200fcb6cc4d`, a change to that repository's CI that
changes no file of `Broiler.ECMAScript/`, is no model commit, and its note reads "None of it is part of part B's
reading."

This bundle's list and this repository's ledger observe each model commit after it merges. That is a convention of this
repository's records, and no precondition of a model merge: of Broiler.VM's merges, Broiler.JS's rule revision of
2026-11-17, its bundle `sjl-15-001`'s `decision-rule-revised-2026-11-17.md`, lines 37 to 43, conditions a model commit
only on "Broiler.VM's SJL-15.1 rule has merged (Broiler-Platform/Broiler.VM#214, `0ddc146f`, observed) **and after**
the Broiler.VM change that carries this engine's column and JSD-0088's dated note completing X2 and X6 has merged
(decision D-x2), each merge observed and named, with its commit, in this bundle's README before any run at the model
commit is taken", that README being Broiler.JS's, and the change of decision D-x2 being Broiler-Platform/Broiler.VM#217
(`450c785f`). A model commit that lands before this repository observes the one before it fails none of those
conditions. The fourth and fifth items, the owner's publication and this family's tools commit and pin commit, still
wait on the model; Broiler.JS's decision D-js-packable has the owner asked about a publication "only after stage 8 and
stage 9's listing". No other item changes.

*(Noted 2026-11-25, later, at Broiler.JS's SJL-15.2 stage 2 and its part B, observed; the list and the notes above are
left as written.)* The note of 2026-11-25 above reads "The rest of the model is still to come". SJL-15.2's stage 2, "the
early-error channel and the function-context rows", merged as Broiler-Platform/Broiler.JS#1135, and Broiler.JS's bundle
`sjl-15-001`'s README, having read before the merge that "This branch's merge will be the second model commit", names it
after: "**The second model commit is `6c61879bce81b1a7badf987e16c7b0531030258d`**, the merge of
Broiler-Platform/Broiler.JS#1135 (head `8b0c233c`), whose first parent is `2259fd4a1860aefc68d49b8f6f9f0200fcb6cc4d`
(Broiler-Platform/Broiler.JS#1134, ci.yml's Test step)", and "Its first parent is no model commit: nothing from
`be6c4a5c` to `2259fd4a` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that
bundle's rule was taken at it and at its first parent, and read in Broiler-Platform/Broiler.JS#1136,
`77fe27aa4bc6e0a8a0819b32a2b1b1158a9fe913`, records only, taken as recommended under the owner's direction: "**part B
read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`), limited to them; the part's verdict waits for the last model commit before
the base.**" "At `6c61879b` the rule's "the commit's CI run of every test project passed" is read on both workflows'
push runs as they concluded, each in its first attempt, so the question of which attempt decides, flagged for the owner
at the first model commit, does not arise here. The reading at `be6c4a5c`, its basis and its flag, in the note of
2026-11-24 above, stay as written. A NOT MET at any later model commit makes part B NOT MET." That is Broiler.JS's
reading of its own bundle, not a run of this bundle's rule, and judges nothing here. Broiler.JS's note of 2026-11-25 at
stage 2 also reads its own rule's part F, "every vector the adapter answers matches", at the parse: "a reading of the
session's, taken before any run of part F, which the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse
(Recommended)")", the owner's own answer; that part is Broiler.JS's, and this bundle's rule has none like it. The rest
of the model is still to come, from "**Next:** SJL-15.2 stage 3, jump targets and labels, the third model commit", by
Broiler.JS's decision D-js-stages, each stage with part B at its merge. The note above's convention holds for this merge
too: this bundle's list and this repository's ledger observe each model commit after it merges, and that is no
precondition of a model merge. The fourth and fifth items, the owner's publication and this family's tools commit and
pin commit, still wait on the model. No other item changes.

*(Noted 2026-11-25, later yet, at Broiler.JS's SJL-15.2 stage 3 and its part B, observed; the list and the notes above
are left as written.)* The note of 2026-11-25, later, above reads "The rest of the model is still to come". SJL-15.2's
stage 3, "jump targets and labels", merged as Broiler-Platform/Broiler.JS#1137, and Broiler.JS's bundle `sjl-15-001`'s
README, having read before the merge that "This branch's merge will be the third model commit", names it after: "**The
third model commit is `d87044c9db5fe2a26841782308bd53e2f9294656`**, the merge of Broiler-Platform/Broiler.JS#1137 (head
`cd92761b`), whose first parent is `77fe27aa4bc6e0a8a0819b32a2b1b1158a9fe913` (Broiler-Platform/Broiler.JS#1136, stage
2's part B records)", and "Its first parent is no model commit: nothing from `6c61879b` to `77fe27aa` changes a path
under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that bundle's rule was taken at it and at its first
parent, and read in Broiler-Platform/Broiler.JS#1138, `9ae6aee09012d6b7139856f253b43f7701cf7b8b`, records only, taken as
recommended under the owner's direction: "**part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`), limited to them; the part's verdict waits for the last model commit before
the base.**" "At `d87044c9` the rule's "the commit's CI run of every test project passed" is read on both workflows'
push runs as they concluded, each in its first attempt, so the question of which attempt decides, flagged for the owner
at the first model commit, does not arise here. The readings at `be6c4a5c` and at `6c61879b`, and the first one's flag,
in the notes above of 2026-11-24 and 2026-11-25, stay as written. A NOT MET at any later model commit makes part B NOT
MET." That is Broiler.JS's reading of its own bundle, not a run of this bundle's rule, and judges nothing here.
Broiler.JS's note of 2026-11-25 at stage 3 also reads that its library-level adapter answers, by its decision
D-js-adapter-groups, the vectors of "correspondence group `lb1`, row LB1, which rest on EE0082 and EE0166: the
acceptances that show hand-off H20 read by the specification", each "read at the parse, the reading the owner ruled on
2026-11-25 to keep ("Keep the reading at the parse (Recommended)")"; that adapter, and the part F of Broiler.JS's rule
it answers for, "every vector the adapter answers matches", are Broiler.JS's, and this bundle's rule has none like them.
The places where the library differs from this family's binder, which Broiler.JS's plan names for
SJL-15.3, are quoted in this bundle's correspondence, its note of 2026-11-25, later yet, on rows LB1 and EE1. The rest
of the model is still to come, from "**Next:** SJL-15.2 stage 4, private-name environments, the fourth model commit", by
Broiler.JS's decision D-js-stages, each stage with part B at its merge. The convention of the note of 2026-11-25 holds
for this merge too: this bundle's list and this repository's ledger observe each model commit after it merges, and that
is no precondition of a model merge. The fourth and fifth items, the owner's publication and this family's tools commit
and pin commit, still wait on the model. No other item changes.

*(Noted 2026-11-26, at Broiler.JS's SJL-15.2 stage 4 and its part B, observed; the list and the notes above are left as
written.)* The note of 2026-11-25, later yet, above reads "The rest of the model is still to come". SJL-15.2's stage 4,
"private-name environments", merged as Broiler-Platform/Broiler.JS#1139, and Broiler.JS's bundle `sjl-15-001`'s README,
having read before the merge that "This branch's merge will be the fourth model commit", names it after: "**The fourth
model commit is `56272150fe23725a0e70978fb18e3c25f2548548`**, the merge of Broiler-Platform/Broiler.JS#1139 (head
`2c502843`), whose first parent is `9ae6aee09012d6b7139856f253b43f7701cf7b8b` (Broiler-Platform/Broiler.JS#1138, stage
3's part B records)", and "Its first parent is no model commit: nothing from `d87044c9` to `9ae6aee0` changes a path
under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that bundle's rule was taken at it and at its first
parent, and read in Broiler-Platform/Broiler.JS#1140, `746591d22142a25dd68c2a9d132930b1008cd9dd`, records only, taken as
recommended under the owner's direction: "**part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`), limited to them; the part's
verdict waits for the last model commit before the base.**" "At `56272150` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at `be6c4a5c`,
at `6c61879b` and at `d87044c9`, and the first one's flag, in the notes above of 2026-11-24 and 2026-11-25, stay as
written. A NOT MET at any later model commit makes part B NOT MET." That is Broiler.JS's reading of its own bundle, not
a run of this bundle's rule, and judges nothing here. Broiler.JS's note of 2026-11-25 at stage 4 also reads that its
library-level adapter "also answers the vectors of stage 4's private-name rows, EE0167 and EA0009 (EE0177 has none),
each read at the parse, the reading the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse
(Recommended)")", that "a `DirectEval` vector's eval code now inherits the private names visible at the call, read from
its Script's model", and that "correspondence group `pn1` is not implemented: `pn1/0004` and `pn1/0005` expect a value
the Script computes after catching the eval code's refusal, which a reading at the parse cannot match"; that adapter,
and the part F of Broiler.JS's rule it answers for, "every vector the adapter answers matches", are Broiler.JS's, and
this bundle's rule has none like them. The places where the library differs from this family's binder and executor,
which Broiler.JS's plan names for SJL-15.3, are quoted in this bundle's correspondence, its note of 2026-11-26, on rows
PN1 and EE1. The rest of the model is still to come, from "**Next:** SJL-15.2 stage 5a, resolution and the function
environment facts, the fifth model commit", by Broiler.JS's decision D-js-stages, each stage with part B at its merge.
The convention of the note of 2026-11-25 holds for this merge too: this bundle's list and this repository's ledger
observe each model commit after it merges, and that is no precondition of a model merge. The fourth and fifth items, the
owner's publication and this family's tools commit and pin commit, still wait on the model. No other item changes.

*(Noted 2026-11-26, later, at Broiler.JS's SJL-15.2 stage 5a and its part B, observed; the list and the notes above are
left as written.)* The note of 2026-11-26 above reads "The rest of the model is still to come". SJL-15.2's stage 5a,
"resolution and the function environment facts", merged as Broiler-Platform/Broiler.JS#1141, and Broiler.JS's bundle
`sjl-15-001`'s README, having read before the merge that "This branch's merge will be the fifth model commit", names it
after: "**The fifth model commit is `4d8aa93ad5023017b66534feb248c4c16f59bf6e`**, the merge of
Broiler-Platform/Broiler.JS#1141 (head `48a987ca`), whose first parent is `746591d22142a25dd68c2a9d132930b1008cd9dd`
(Broiler-Platform/Broiler.JS#1140, stage 4's part B records)", and "Its first parent is no model commit: nothing from
`56272150` to `746591d2` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that
bundle's rule was taken at it and at its first parent, and read in Broiler-Platform/Broiler.JS#1142,
`d3e64b4df2c35acf706fca91707c3f198b53e6cd`, records only, taken as recommended under the owner's direction: "**part B
read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`), limited to them; the part's
verdict waits for the last model commit before the base.**" "At `4d8aa93a` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at `be6c4a5c`,
at `6c61879b`, at `d87044c9` and at `56272150`, and the first one's flag, in the notes above of 2026-11-24 and
2026-11-25, stay as written. A NOT MET at any later model commit makes part B NOT MET." That is Broiler.JS's reading of
its own bundle, not a run of this bundle's rule, and judges nothing here. Broiler.JS's note of 2026-11-26 at stage 5a
also reads that its library-level adapter "answers no new vector: by decision D-js-environment-vectors the value vectors
of correspondence groups `ff3`, `ff4`, `ff5` and `rs2` stay not implemented, since they name no row and read at the
parse, the reading the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse (Recommended)"), as the note
above at SJL-15.2 stage 2 records it, each would match by acceptance alone", and "As a proposal, the model's FF4 and FF5
facts (`FunctionFacts.HasSeparateVariableEnvironment`, `EnvironmentFacts.DirectEvalInParameters` and `DirectEvalInBody`)
are the specification's answers that the corrections C1's rows FF4 and FF5 name (`corrections/corrections.tsv`);
SJL-15.5 applies them, and `corrections.md` and its tables are unchanged." That adapter, and the part F of Broiler.JS's
rule it answers for, "every vector the adapter answers matches", are Broiler.JS's, and this bundle's rule has none like
them; the corrections those rows FF4 and FF5 name are Broiler.JS's, as this bundle's correspondence reads the two rows'
column "Broiler.JS", "Correction of Broiler.JS (V010)" and "Correction of Broiler.JS (V015)". The members that answer
this bundle's correspondence rows FF3, FF4 and FF5, which Broiler.JS's plan names for this family's class P listing, and
the places where the library differs from this family's binder, which it names for SJL-15.3, are quoted in this bundle's
correspondence, its note of 2026-11-26, later, on rows FF3, FF4, FF5, RS1 to RS4 and EE1. The rest of the model is still
to come, from "**Next:** SJL-15.2 stage 5b, Annex B block-function aliases, the sixth model commit", by Broiler.JS's
decision D-js-stages, each stage with part B at its merge. The convention of the note of 2026-11-25 holds for this merge
too: this bundle's list and this repository's ledger observe each model commit after it merges, and that is no
precondition of a model merge. The fourth and fifth items, the owner's publication and this family's tools commit and
pin commit, still wait on the model. No other item changes.

*(Noted 2026-11-26, later yet, at Broiler.JS's SJL-15.2 stage 5b and its part B, observed; the list and the notes above
are left as written.)* The note of 2026-11-26, later, above reads "The rest of the model is still to come". SJL-15.2's
stage 5b, "Annex B's block-function aliases", merged as Broiler-Platform/Broiler.JS#1143, and Broiler.JS's bundle
`sjl-15-001`'s README, having read before the merge that "This branch's merge will be the sixth model commit", names it
after: "**The sixth model commit is `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`**, the merge of
Broiler-Platform/Broiler.JS#1143 (head `33323754`), whose first parent is `d3e64b4df2c35acf706fca91707c3f198b53e6cd`
(Broiler-Platform/Broiler.JS#1142, stage 5a's part B records)", and "Its first parent is no model commit: nothing from
`4d8aa93a` to `d3e64b4d` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that
bundle's rule was taken at it and at its first parent, and read in Broiler-Platform/Broiler.JS#1144,
`4e27f13d3dc1bd3c38c5f29ea28ff4391ec8771b`, records only, taken as recommended under the owner's direction: "**part B
read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`), limited to them; the part's verdict waits for the last model commit before
the base.**" "At `84d84cc3` the rule's "the commit's CI run of every test project passed" is read on both workflows'
push runs as they concluded, each in its first attempt, so the question of which attempt decides, flagged for the owner
at the first model commit, does not arise here. The readings at `be6c4a5c`, at `6c61879b`, at `d87044c9`, at `56272150`
and at `4d8aa93a`, and the first one's flag, in the notes above of 2026-11-24, 2026-11-25 and 2026-11-26, stay as
written. A NOT MET at any later model commit makes part B NOT MET." That is Broiler.JS's reading of its own bundle, not
a run of this bundle's rule, and judges nothing here. Broiler.JS's note of 2026-11-26 at stage 5b also reads that its
library-level adapter "answers no new vector: by decision D-js-annexb-vectors the value vectors of correspondence group
`ab1` stay not implemented, since they rest on no `semantics` row and read at the parse, the reading the owner ruled on
2026-11-25 to keep ("Keep the reading at the parse (Recommended)"), as the note above at SJL-15.2 stage 2 records it,
each would match by acceptance alone", and "Row AB1 has no row in the corrections' C1: Broiler.JS gives the
specification's answers on the probes ([...], row AB1), and `corrections.md` and its tables are unchanged." That
adapter, and the part F of Broiler.JS's rule it answers for, "every vector the adapter answers matches", are
Broiler.JS's, and this bundle's rule has none like them; the corrections' C1 is Broiler.JS's, and this bundle's
correspondence reads row AB1's column "Broiler.JS", across both engines, "Correction of Broiler.VM for V028" and "in
eval code for V029 (an intermediate `let`) and V030 (strict eval code)", which this bundle's rule lists at window 1 by
JSD-0088's decision D-ab1, in part A's class ED and part B's class F, as the note of 2026-11-23 above records.
Broiler.JS's plan reads "Broiler.VM's decision D-ab1 (JSD-0088) is Broiler.VM's, not among the decisions that bind this
repository above, and is cited, not taken, here." The places where it names the library differing from this family's
binder for row AB1, on the inputs decision D-ab1 names, and its reading that "The model meets each case D-ab1 names", a
reading that ends "(an inference)", are quoted in this bundle's correspondence, its note of 2026-11-26, later yet, on
rows AB1 and EE1. The rest of the model is still to come, from "**Next:** SJL-15.2 stage 5c, the caller's names in the
inherited context, the seventh model commit", by Broiler.JS's decision D-js-stages, each stage with part B at its merge.
The convention of the note of 2026-11-25 holds for this merge too: this bundle's list and this repository's ledger
observe each model commit after it merges, and that is no precondition of a model merge. The fourth and fifth items, the
owner's publication and this family's tools commit and pin commit, still wait on the model. No other item changes.

*(Noted 2026-11-27, at Broiler.JS's SJL-15.2 stage 5c and its part B, observed; the list and the notes above are left as
written.)* The note of 2026-11-26, later yet, above reads "The rest of the model is still to come". SJL-15.2's stage 5c,
the caller's names in the inherited context, merged as Broiler-Platform/Broiler.JS#1145, and Broiler.JS's bundle
`sjl-15-001`'s README, having read before the merge that "This branch's merge will be the seventh model commit", names
it after: "**The seventh model commit is `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`**, the merge of
Broiler-Platform/Broiler.JS#1145 (head `628f4b38`), whose first parent is `4e27f13d3dc1bd3c38c5f29ea28ff4391ec8771b`
(Broiler-Platform/Broiler.JS#1144, stage 5b's part B records)", and "Its first parent is no model commit: nothing from
`84d84cc3` to `4e27f13d` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that
bundle's rule was taken at it and at its first parent, and read in Broiler-Platform/Broiler.JS#1146,
`59ccb11cc1279fe2a6f015acbccd7f6dbff185f2`, records only, taken as recommended under the owner's direction: "**part B
read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`), limited to them; the part's
verdict waits for the last model commit before the base.**" "At `30af0dad` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at `be6c4a5c`,
at `6c61879b`, at `d87044c9`, at `56272150`, at `4d8aa93a` and at `84d84cc3`, and the first one's flag, in the notes
above of 2026-11-24, 2026-11-25 and 2026-11-26, stay as written. A NOT MET at any later model commit makes part B NOT
MET." That is Broiler.JS's reading of its own bundle, not a run of this bundle's rule, and judges nothing here.
Broiler.JS's note of 2026-11-26 at stage 5c also reads that its library-level adapter "newly answers the vectors of
EA0007, read at the parse, the reading the owner ruled on 2026-11-25 to keep ("Keep the reading at the parse
(Recommended)"), as the note above at SJL-15.2 stage 2 records it, the nested parse of `ea0007/0005` included: a refusal
at any level is the answer", that "The vectors of EA0006 stay not implemented, and no EA0008 vector exists", and that
"EA0007's rows in the corrections, C1's ([...]) and E's and T's ([...]), are unchanged, and `corrections.md` and its
tables are unchanged." That adapter, and the part F of Broiler.JS's rule it answers for, "every vector the adapter
answers matches", are Broiler.JS's, and this bundle's rule has none like them; the corrections' C1 is Broiler.JS's, and
this bundle's correspondence reads row DE3's column "Broiler.JS", across both engines, "Same, but a correction of
Broiler.JS for V046 (C1's row EA0007, in eval code)", the vector `semantics/scopes/ea0007/0005` holding V046's input, as
the note of 2026-11-24, later, there records. Broiler.JS's plan reads "`CallerScopes` is the member Broiler.VM's
decision D16 leaves until SJL-15's model", D16 being JSD-0083's decision D16, and "D16, D44 and JSD-0080 are
Broiler.VM's and left as written"; that reading, and the places where it names the library differing from this family's
executor for the caller's records, among them that "Broiler.VM checks when the eval runs, through its eval map", each
marked an inference, are quoted in this bundle's correspondence, its note of 2026-11-27 on rows DE3 and EE1. The rest of
the model is still to come, from "**Next:** SJL-15.2 stage 6, the module records (correspondence rows MR1 and MR2,
hand-off H19), the eighth model commit", by Broiler.JS's decision D-js-stages, each stage with part B at its merge. The
convention of the note of 2026-11-25 holds for this merge too: this bundle's list and this repository's ledger observe
each model commit after it merges, and that is no precondition of a model merge. The fourth and fifth items, the owner's
publication and this family's tools commit and pin commit, still wait on the model. No other item changes.

*(Noted 2026-11-27, later, at Broiler.JS's SJL-15.2 stage 6 and its part B, observed; the list and the notes above are
left as written.)* The note of 2026-11-27 above reads "The rest of the model is still to come". SJL-15.2's stage 6,
module records, merged as Broiler-Platform/Broiler.JS#1147, and Broiler.JS's bundle `sjl-15-001`'s README, having read
before the merge that "This branch's merge will be the eighth model commit", names it after: "**The eighth model commit
is `2c48beb1e332dd7c9fa1577705ed5458b5686c1f`**, the merge of Broiler-Platform/Broiler.JS#1147 (head `d0008331`), whose
first parent is `59ccb11cc1279fe2a6f015acbccd7f6dbff185f2` (Broiler-Platform/Broiler.JS#1146, stage 5c's part B
records)", and "Its first parent is no model commit: nothing from `30af0dad` to `59ccb11c` changes a path under
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that bundle's rule was taken at it and at its first
parent, and read in Broiler-Platform/Broiler.JS#1148, `26c6d6ecc0b071a47267daa1b504f7ff04a6a854`, records only, taken as
recommended under the owner's direction: "**part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`,
`30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`, `2c48beb1e332dd7c9fa1577705ed5458b5686c1f`), limited to them; the part's
verdict waits for the last model commit before the base.**" "At `2c48beb1` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at `be6c4a5c`,
at `6c61879b`, at `d87044c9`, at `56272150`, at `4d8aa93a`, at `84d84cc3` and at `30af0dad`, and the first one's flag,
in the notes above of 2026-11-24, 2026-11-25 and 2026-11-26, stay as written. A NOT MET at any later model commit makes
part B NOT MET." That is Broiler.JS's reading of its own bundle, not a run of this bundle's rule, and judges nothing
here. Broiler.JS's note of 2026-11-27 at stage 6 also reads that its library-level adapter "lists EE0170 and EE0171 and
answers no new vector, because no `semantics` vector reaches the Module goal (as EE0177 has none)", and that "EE0170's
and EE0171's class E rows and EE0171's class T row ([...]) are unchanged." That adapter, and the part F of Broiler.JS's
rule it answers for, "every vector the adapter answers matches", are Broiler.JS's, and this bundle's rule has none like
them; the corrections' classes E and T are Broiler.JS's, and this bundle's correspondence reads row MR1's column
"Broiler.JS", across both engines, "Same, by code", and row MR2's "Correction of Broiler.VM (H19); Broiler.JS the
specification's, by code". Broiler.JS's plan reads "H19's correction is Broiler.VM's, read at SJL-15.3, as JSD-0088's
decision D-handoffs routes it; nothing here declares it met, and neither correspondence row is edited", and lists this
bundle's rows MR1 and MR2 among its "Stale cells, reported and not edited"; that report, and the places where it names
the library differing from this family's binder and compiler for the module record, among them that this family's
`CheckModule` "reports every repeat of an exported name and skips the undeclared check on each specifier it so reports",
several marked inferences, are quoted in this bundle's correspondence, its note of 2026-11-27, later, on rows MR1, MR2
and EE1. The rest of the model is still to come, from "**Next:** SJL-15.2 stage 7, the ninth model commit", by
Broiler.JS's decision D-js-stages, each stage with part B at its merge. The convention of the note of 2026-11-25 holds
for this merge too: this bundle's list and this repository's ledger observe each model commit after it merges, and that
is no precondition of a model merge. The fourth and fifth items, the owner's publication and this family's tools commit
and pin commit, still wait on the model. Of the fourth, the owner's answer of 2026-11-27, the owner's own and not one
taken under the direction, reads "All publish-decisions can be done and run. So if a publish yes/no is the question, do
the publish, wait for the nuget-package-availability and continue"; this repository's ledger notes it on its Next list's
item on that publication. No other item changes.

*(Noted 2026-11-27, later yet, at Broiler.JS's SJL-15.2 stage 7 and its part B, observed; the list and the notes above
are left as written.)* The note of 2026-11-27, later, above reads "The rest of the model is still to come". SJL-15.2's
stage 7, named evaluation, free names and captures, merged as Broiler-Platform/Broiler.JS#1149, and Broiler.JS's bundle
`sjl-15-001`'s README, having read before the merge that "This branch's merge will be the ninth model commit", names it
after: "**The ninth model commit is `950bea8f315aa5f10d4b251a7d39ed7658912512`**, the merge of
Broiler-Platform/Broiler.JS#1149 (head `2dad6084`), whose first parent is `26c6d6ecc0b071a47267daa1b504f7ff04a6a854`
(Broiler-Platform/Broiler.JS#1148, stage 6's part B records)", and "Its first parent is no model commit: nothing from
`2c48beb1` to `26c6d6ec` changes a path under `Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`." Part B of that
bundle's rule was taken at it and at its first parent, and read in Broiler-Platform/Broiler.JS#1150,
`b92ef028327b7420d4f489cb805ef5270623e760`, records only, taken as recommended under the owner's direction: "**part B
read MET on the retained runs at the model commits taken so far (`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`,
`6c61879bce81b1a7badf987e16c7b0531030258d`, `d87044c9db5fe2a26841782308bd53e2f9294656`,
`56272150fe23725a0e70978fb18e3c25f2548548`, `4d8aa93ad5023017b66534feb248c4c16f59bf6e`,
`84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`, `30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`,
`2c48beb1e332dd7c9fa1577705ed5458b5686c1f`, `950bea8f315aa5f10d4b251a7d39ed7658912512`), limited to them; the part's
verdict waits for the last model commit before the base.**" "At `950bea8f` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. The readings at `be6c4a5c`,
at `6c61879b`, at `d87044c9`, at `56272150`, at `4d8aa93a`, at `84d84cc3`, at `30af0dad` and at `2c48beb1`, and the
first one's flag, in the notes above of 2026-11-24, 2026-11-25, 2026-11-26 and 2026-11-27, stay as written. A NOT MET at
any later model commit makes part B NOT MET." That is Broiler.JS's reading of its own bundle, not a run of this bundle's
rule, and judges nothing here. Broiler.JS's note of 2026-11-27 at stage 7 also reads that its library-level adapter
"answers no new vector: by decision D-js-named-evaluation-vectors group `ne1` stays not implemented, since it names no
catalogue row and each of its vectors would match by acceptance alone when read at the parse", and "As a proposal, the
model's names are the specification's answers that C1's row NE1 names ([...]); SJL-15.5 applies them". That adapter and
its vectors are Broiler.JS's, and this bundle's rule has none like them; this bundle's correspondence reads row NE1's
column "Broiler.JS", across both engines, "Correction of Broiler.JS in indirect-eval code (V039, V041, V042); same
otherwise", its class "Specification" and its last cell "SJL-15.3 reads the model's name", and row FC1's class "No
producer: the model's captures are an adoption for this family, which this family need not read". The places where
Broiler.JS's plan names the library differing from this family for those rows, among them that "its rule admits no NE
class at that window (an inference)", so that two accepted inputs it names, an anonymous class with a static element at
a computed key (JSC-238) and a parenthesised destructuring target, "would read as a regression in its part B", and that
"its milestone's SJL-15.3 list does not name the names, which its row NE1's last cell says SJL-15.3 reads (an
inference)", are quoted in this bundle's correspondence, its note of 2026-11-27, later yet, on rows NE1 and FC1, and
recorded there for the owner as observations: a class for those inputs at window 1 would need a dated revision of this
bundle's rule before any run, which is the owner's, and none is made here. The rest of the model is still to come, from
"**Next:** SJL-15.2 stage 8, the tenth model commit", "**stage 8**, the library's last model commit", by Broiler.JS's
decision D-js-stages, with part B at its merge. The convention of the note of 2026-11-25 holds for this merge too: this
bundle's list and this repository's ledger observe each model commit after it merges, and that is no precondition of a
model merge. The fourth and fifth items, the owner's publication and this family's tools commit and pin commit, still
wait on the model; the note above of 2026-11-27, later, on the fourth is left as written. No other item changes.

*(Noted 2026-11-28, at Broiler.JS's SJL-15.2 stage 8 and its part B, observed; the list and the notes above are left as
written.)* The note of 2026-11-27, later yet, above reads "The rest of the model is still to come, from "**Next:**
SJL-15.2 stage 8, the tenth model commit", "**stage 8**, the library's last model commit", by Broiler.JS's decision
D-js-stages, with part B at its merge". SJL-15.2's stage 8 merged as Broiler-Platform/Broiler.JS#1151, and Broiler.JS's
bundle `sjl-15-001`'s README, having read before the merge that "This branch's merge will be the tenth model commit:
SJL-15.2 stage 8, the library's last model commit, named here once it exists", names it after: "**The tenth model commit
is `159fd811f74d0f43e7ed7327081267a96f8f1196`**, the merge of Broiler-Platform/Broiler.JS#1151 (head `c8518398`), whose
first parent is `b92ef028327b7420d4f489cb805ef5270623e760` (Broiler-Platform/Broiler.JS#1150, stage 7's part B
records)", that "Its first parent is no model commit: nothing from `950bea8f` to `b92ef028` changes a path under
`Broiler.ECMAScript/Broiler.ECMAScript.Frontend*`", and "Whether `159fd811` is the library commit is read only once the
base commit exists (decision D-js-library-readings)." Part B of that bundle's rule was taken at it and at its first
parent, and read in Broiler-Platform/Broiler.JS#1152, `2e4a3c9ece1d7dda129cad95a25f40524355e250`, records only, taken as
recommended under the owner's direction: "**part B read MET on the retained runs at the model commits taken so far
(`be6c4a5c3e389c7eb2aff71c34e31bdae5efe276`, `6c61879bce81b1a7badf987e16c7b0531030258d`,
`d87044c9db5fe2a26841782308bd53e2f9294656`, `56272150fe23725a0e70978fb18e3c25f2548548`,
`4d8aa93ad5023017b66534feb248c4c16f59bf6e`, `84d84cc3f68e3120299eb9faa44c6b9f0f2e7b8b`,
`30af0dad83f73d2a5cf5495b2d4e3716cc7ed0df`, `2c48beb1e332dd7c9fa1577705ed5458b5686c1f`,
`950bea8f315aa5f10d4b251a7d39ed7658912512`, `159fd811f74d0f43e7ed7327081267a96f8f1196`), limited to them; the part's
verdict waits for the last model commit before the base.**" "At `159fd811` the rule's "the commit's CI run of every test
project passed" is read on both workflows' push runs as they concluded, each in its first attempt, so the question of
which attempt decides, flagged for the owner at the first model commit, does not arise here. Even now the verdict waits
for the base: whether `159fd811` is the last model commit before the base is known only once the base commit exists, and
the library commit is fixed only at SJL-15.5's merge. The readings at `be6c4a5c`, at `6c61879b`, at `d87044c9`, at
`56272150`, at `4d8aa93a`, at `84d84cc3`, at `30af0dad`, at `2c48beb1` and at `950bea8f`, and the first one's flag, in
the notes above of 2026-11-24, 2026-11-25, 2026-11-26 and 2026-11-27, stay as written. A NOT MET at any later model
commit makes part B NOT MET." That is Broiler.JS's reading of its own bundle, not a run of this bundle's rule, and
judges nothing here.

Stage 8 adds no public member and no row; Broiler.JS's note of 2026-11-27 at it reads that it "answers no new vector",
and its decision D-js-adapter-final reads "**The value vectors that earlier stages left to part F stay not
implemented**". Its readings for its own bundle's parts F and G, decisions D-js-digest-model, D-js-vector-listing,
D-js-part-f-tools, D-js-library-readings, D-js-adapter-final and D-js-last-model-commit, are each, in its words, "a
reading or a decision of the session's, flagged for the owner, who may rule otherwise", "above all the reading of EP0017
and EP0018 as "named, with its reason, as no row the model can report"". Two things in stage 8's records bear on this
repository's. Part F's checklist, by decision D-js-part-f-tools, reads this repository's JSD-0080 and SJL-15's milestone
file at a pinned commit: "the Broiler.VM commit whose JSD-0080 and milestone file the checklist reads,
`c1b33a71db0e91494e8e588a6ad48c2f11dd4c22` (Broiler-Platform/Broiler.VM#232), is named with their digests", and
Broiler-Platform/Broiler.JS#1151's description reads "Broiler.VM's `main` has since moved to `510c7c94`
(Broiler-Platform/Broiler.VM#233), which adds a note at the end of the milestone file only; JSD-0080 is unchanged, and
the milestone's facts lines read word for word as at `c1b33a71`" and "Later stages read the inputs at `c1b33a71`." And
its check 3b, a rehearsal that decides nothing, found lines moving from accepted to refused outside the bound written
before it ran, among them E6 eval requests refused by row EA0005, which "differ from bundle `sjl-13-001`'s
classification, which gives them `accepted`, with reason `eval-vm`; nothing in bundle `sjl-13-001` is revised here", the
bundle and its classification being Broiler.JS's; the owner's answer of 2026-11-27 on that bound, the owner's own, chose
"Acknowledge, merge (Recommended)". Both are quoted in this bundle's correspondence, its note of 2026-11-28 after its
table, on the milestone's facts and on row EE1, and the E6 difference is recorded there for the owner as an observation;
nothing is classified for it here, and no cell, row's class or rule changes.

The rest of the SJL-15.2 item is still to come, from Broiler.JS's records' "**Next:** parts F and G and bundle
`sjl-13-001`'s part E at the tenth model commit (decision D-js-library-runs), read at stage 8's commit, the library
commit if no model commit lands before the base commit; then stage 9's listing". The convention of the note of
2026-11-25 holds for this merge too: this bundle's list and this repository's ledger observe each model commit after it
merges, and that is no precondition of a model merge. The fourth and fifth items, the owner's publication and this
family's tools commit and pin commit, still wait on the model; the note above of 2026-11-27, later, on the fourth is
left as written. No other item changes.

*(Noted 2026-11-28, later, at the publication of the stream version carrying the model, observed, and at the rule's
revision of that day; the list and the notes above are left as written.)* The list's fourth item reads "the owner's
publication of a stream version carrying the model (JSD-0083's decision D30)", and the note above reads "The fourth and
fifth items, the owner's publication and this family's tools commit and pin commit, still wait on the model". **The
publication is done**: Broiler.JS's run 46133866748 of its workflow "Publish shared libraries" published
`Broiler.ECMAScript.*` `0.1.0-preview.13` from Broiler.JS `cc69a455` on 2026-11-28, tagged
`ecmascript-v0.1.0-preview.13`, and nuget.org lists the version. It was taken on the owner's answer of 2026-11-27, the
owner's own and not one taken under the direction, given in chat, unasked: "All publish-decisions can be done and run.
So if a publish yes/no is the question, do the publish, wait for the nuget-package-availability and continue". So the
fourth item is done, and the fifth, this family's tools commit and pin commit, no longer waits on it. Of the third
item, SJL-15.2's model, the note above's "The rest of the SJL-15.2 item is still to come" is left as written; it is
read again when this repository's records observe Broiler.JS's merges after Broiler-Platform/Broiler.JS#1152. This
family admits no version until its pin commit does (JSD-0088's decision D-pin), and the tools commit merges before
the pin commit, by the session's decision recorded in the programme ledger's entry of 2026-11-28, later. Before the
tools commit exists, the rule is revised a fourth time, before any run, by
[`decision-rule-area-revised-2026-11-28.md`](decision-rule-area-revised-2026-11-28.md): the tools commit's second
condition, as the revision of 2026-11-16 reads it, also names the profile's API baseline,
`src/Broiler.VM.Profile.JavaScript/docs/api/public-api.txt`, "for the lines of that member alone (rule N10)", the member
being the one JSD-0088's decision D-tables names; nothing else in the rule changes, and the rule commit is from then on
the commit that carries all five files. It is the session's decision, taken as recommended under the owner's direction
of 2026-10-18 and recorded by a dated note on decision D-tables, which the owner may overturn, and it is flagged for the
owner. Broiler.JS's merges after Broiler-Platform/Broiler.JS#1152 and their records are not observed here; this note
names of them only the publication's commit and tag. No other item changes.

*(Noted 2026-11-29, at Broiler.JS's parts F and G at stage 8's commit, its stage 9's listing and its records of the
publication, observed; the list and the notes above are left as written.)* The note above of 2026-11-28, later, reads
"Of the third item, SJL-15.2's model, the note above's "The rest of the SJL-15.2 item is still to come" is left as
written; it is read again when this repository's records observe Broiler.JS's merges after
Broiler-Platform/Broiler.JS#1152." Three have merged since, in this order. Broiler-Platform/Broiler.JS#1153,
`5ad84ae22a82743eb115e55aac40b6a05d15e263`, records only, retains parts F and G of Broiler.JS's bundle `sjl-15-001`'s
rule and its bundle `sjl-13-001`'s part E at stage 8's commit, in that bundle's `library-runs-159fd811/`; its README
reads that "No model commit has landed after `159fd811`", and gives the readings, "each taken as recommended under the
owner's direction": "**part F read MET on the retained runs at `159fd811f74d0f43e7ed7327081267a96f8f1196`, at stage 8's
commit, the library commit if no model commit lands before the base commit**", "**part G read MET on the retained runs
at `159fd811f74d0f43e7ed7327081267a96f8f1196`, at stage 8's commit, the library commit if no model commit lands before
the base commit**: its part C half as bundle `sjl-13-001`'s part C, its control K2 as that bundle's first revision
restates it, and its part D half as that bundle's part D as first written, its hosted half the first attempt of Shared
libraries' push run `46082299097` and its local half the linux-x64 publications, each half read MET on the same runs",
and "**bundle `sjl-13-001`'s part E: taken at stage 8's commit as checks; no part of the rule decides by it.**" It reads
"The readings rest on the session's readings quoted above, taken under the owner's direction, not on answers of the
owner's, and the owner may rule otherwise." and "Whether the rule admits the early run is the owner's, and is not
decided." Broiler-Platform/Broiler.JS#1154, `cc69a455740e57e4bdedcdf96603437cb41514b5`, records only, is stage 9's
listing, in that bundle's `stage-9/`, of "every source change from tag `ecmascript-v0.1.0-preview.11` (`e4b6b49e`), the
version Broiler.VM pins for `Algorithms`, `Frontend`, `Intl` and `Generation`", to stage 8's commit `159fd811`, and its
README's note reads that "listing the changes in SJL-15's cut-over record, classifying them "by SJL-15's rule here as a
correction by row", and whether the labelled inputs count, are Broiler.VM's, at its pin commit." The publication of the
note above followed it. Broiler-Platform/Broiler.JS#1155, `b79b764b897ed4a86efafeba592e88befe274192`, records it:
`Broiler.ECMAScript/Directory.Build.props`' suffix moves to `preview.13`, and Broiler.JS's plan's note reads "Next:
Broiler.VM's tools commit and pin commit, which bundle `sjl-15-001`'s README in Broiler.VM, at `d384611f`, lists as
"this family's tools commit and pin commit", the tools commit first, which is Broiler.VM's to record; then the pin
commit (its decision D-pin)". That is Broiler.JS's reading of its own bundle and its own records, not a run of this
bundle's rule, and judges nothing here.

**The third item, read again.** It reads "SJL-15.2's model in Broiler.JS, each merge before Broiler.JS's SJL-14 cut-over
a dark window of SJL-14 under its decision D52, and none during SJL-11.5's hold; and none before the Broiler.VM change
that carries Broiler.JS's column and JSD-0088's dated note completing X2 and X6 has merged, by Broiler.JS's rule
revision of 2026-11-17". The words read here are its first, "SJL-15.2's model in Broiler.JS"; its conditions on each
merge are read by the notes above and are not read again here. Broiler.JS's records now show the tenth model commit,
`159fd811`, as the last of the stages its decision D-js-stages lists, and no model commit after it; part B read MET at
the ten model commits, "limited to them; the part's verdict waits for the last model commit before the base"; and parts
F and G read MET at stage 8's commit, "the library commit if no model commit lands before the base commit", each "taken
again at the actual library commit if another model commit lands or the rule does not admit the early run". They do not
show the model fixed: they read "whether `159fd811` is the last model commit before the base is known only once the base
commit exists, and the library commit is fixed only at SJL-15.5's merge", and their decision D-js-last-model-commit
reads "**Until SJL-15.5's base, the session lands no change to `Broiler.ECMAScript.Frontend*` but an SJL-15.2 model
commit**". So the item's words are not read as met and the item is not done; what is left of it by Broiler.JS's records
is a later model commit, should one land, and parts F and G taken again at the actual library commit if one lands or the
rule does not admit the early run; the note above of 2026-11-28's "The rest of the SJL-15.2 item is still to come" reads
as of 2026-11-28, and is left as written. The fourth item is done, as the note above records. The fifth, this family's
tools commit and pin commit, is what Broiler.JS's records now name next, the tools commit first; the pin commit's check
under JSD-0083's decision D30 reads stage 9's listing, and nothing of it is classified here. No other item changes.

*(Noted 2026-11-29, later, at this family's tools commit, on the branch `vm-tools-2026-11-29` before it merges; the list
and the notes above are left as written.)* The list's fifth item reads "this family's tools commit and pin commit", and
the note above reads "The fifth, this family's tools commit and pin commit, is what Broiler.JS's records now name next,
the tools commit first". **The tools commit, as the rule names it, is this branch's merge**: "the default-branch merge
that adds to the slice compiler's `--parse-corpus` mode, for sub-population B4, each refused input's diagnostic messages
beside their codes and places, and each accepted input's binding table (each binding's name, kind and slot, in slot
order), and adds nothing else to any report" (the rule's "The commits, named before they exist"). Its commit is named
here by a dated note once it has merged, as bundle `sjl-13-001`'s README names its tools commits in its table of
commits with the git read of each condition; until then no commit of it is named, and this note names none.

What the branch adds, by its commits:
- the code: in the slice compiler composition's `ParseCorpus.cs`, a refused B4 row's note holds its diagnostics'
  messages, in the order its diagnostics column lists their codes and places, and an accepted B4 row's note its binding
  table, each binding's name, kind and slot in slot order, each as one JSON array in ASCII, its strings written as B5's
  specifiers are; no column, no header line and no other sub-population's row changes. In
  `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs`, `SliceCompilation` gains the one public read-only
  member decision D-tables names, `Bindings`, of type `IReadOnlyList<(string Name, string Kind, int Slot)>`, the kind
  the keyword that declared the binding, filled after the slice static semantics has validated the program from the
  binding table it answers, by a private method that names that table; nothing else in that file changes but what the
  generator writes there. `eng/compare-parse-corpus.py` compares the B4 note byte for byte, reporting two accepted
  compilations whose notes differ as `bindings` and two refused ones as `messages`. The report code reads the slice path
  only through `SliceSourceCompiler`'s public entry points and that member, and names no type JSD-0088's window-2
  deletion list gives;
- the generated files, written only by their generators over a scratch copy of the code commit and copied back byte
  for byte: the member's line in `src/Broiler.VM.Profile.JavaScript/docs/api/public-api.txt` (`BROILER_API_WRITE=1`),
  and the assurance artefacts (`BROILER_ASSURANCE_WRITE=1`): `CODE-ASSURANCE.md`, `HUMAN_REVIEW.md`,
  `assurance.manifest.json`, and in `SliceSourceCompiler.cs` the counts of the file header's generated block and the
  fingerprint in an annotation line;
- these records.

**Its three conditions**, as the rule names them and its revisions of 2026-11-16 and 2026-11-28 read the second:
- "it descends from the rule commit;". The rule commit is, by the revision of 2026-11-28, "the commit that carries all
  five files", the merge `8b4e7d621476a1bf6c6395769e5bd1a78d3023f5` (Broiler-Platform/Broiler.VM#235), and this
  branch's first commit's parent is `59967f82f33b436586dfe1ff6d9b96cd04dc61bf` (Broiler-Platform/Broiler.VM#236), whose
  first parent it is.
- "`git diff --name-only` between its first parent and it names only paths under
  `src/compositions/Broiler.VM.Composition.JavaScript.SliceCompiler/` and `docs/`, `eng/compare-parse-corpus.py`,
  `src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs`, for that member and the lines that fill it alone,
  `src/Broiler.VM.Profile.JavaScript/docs/api/public-api.txt`, for the lines of that member alone (rule N10), and the
  assurance artefacts of those files; never `eng/packages/`, `eng/test262-evidence.py` or any workflow (JSD-0083's
  decision D37);", as the revision of 2026-11-28 reads it. On the branch, `git diff --name-only` from its first parent
  names the slice compiler composition's `ParseCorpus.cs`, `eng/compare-parse-corpus.py`, `SliceSourceCompiler.cs`,
  `public-api.txt`, the assurance artefacts at the repository's root, and this README and the programme ledger
  under `docs/`; in `SliceSourceCompiler.cs` every changed line is the member, a line that fills it, or one the
  generator writes, and in `public-api.txt` the one added line is the member's.
- "it is an ancestor of every base commit below." No base exists; it is read at each base.

Each is read again on the merge itself, `git diff --name-only` between its first parent and it, once it exists, since
the review lane may commit generated `HUMAN_REVIEW.md`, `CODE-ASSURANCE.md`, `assurance.manifest.json` and source
headers back onto the branch; that read, and the commit, are the dated note's that names the merge. The tools commit
merges before the pin commit, by the session's decision of the programme ledger's entry of 2026-11-28, later, which the
owner may overturn. This branch is no run of the rule, takes none, and retains no output of the checks it was built
with. No other item changes.

*(Noted 2026-11-29, later yet, at this family's pin commit, on the branch `vm-pin-2026-11-29` before it merges; the list
and the notes above are left as written.)* The note above of 2026-11-29, later, reads "Its commit is named here by a
dated note once it has merged" and "Each is read again on the merge itself, `git diff --name-only` between its first
parent and it, once it exists". **The tools commit merged** as `0ef50e22280e871f62b63f87dafbbde6d6d947ab`
(Broiler-Platform/Broiler.VM#237), whose first parent is `59967f82` and second parent
`510a5eca950d5e86ac4e7e7421a55e9e2b739f17`, the branch `vm-tools-2026-11-29`'s head; the merge's tree is that head's,
`6dd03c43`, so the review lane committed nothing back onto the branch after it. `git diff --name-only 0ef50e22^1
0ef50e22` names `CODE-ASSURANCE.md`, `HUMAN_REVIEW.md`, `assurance.manifest.json`, `docs/evidence/sjl-15-001/README.md`,
`docs/javascript-shared-libraries/status.md`, `eng/compare-parse-corpus.py`,
`src/Broiler.VM.Profile.JavaScript.Compiler/SliceSourceCompiler.cs`,
`src/Broiler.VM.Profile.JavaScript/docs/api/public-api.txt` and
`src/compositions/Broiler.VM.Composition.JavaScript.SliceCompiler/ParseCorpus.cs`, and nothing else. Read on the merge:
the first condition, "it descends from the rule commit;", holds, `8b4e7d62` (Broiler-Platform/Broiler.VM#235), the
commit that carries all five files, being an ancestor of `0ef50e22` (`git merge-base --is-ancestor`); the second holds,
every path being one it names, the changed lines of `SliceSourceCompiler.cs` and `public-api.txt` being the branch's,
which the note above reads, and the one line `public-api.txt` gains the member's, `SliceCompilation.Bindings`; the
third, "it is an ancestor of every base commit below.", is read at each base, of which none exists.

**The pin commit is this branch's merge**, as the rule names it: "the default-branch merge that admits the version of
the shared stream that carries the model, as the owner published it (JSD-0083's decision D30), and moves this family's
vectors pin to the corpus revision that carries the `semantics` vectors (decision D61)". By its commits it admits the
shared stream's `0.1.0-preview.13`, published to nuget.org on 2026-11-28 from Broiler.JS `cc69a455` by its Publish
shared libraries workflow, run 46133866748, on the owner's answer of 2026-11-27, the four packages this family
references moved together (`Directory.Packages.props`, the allow-list, rule I1's two witnesses, the feed's README and
the notices, JSC-331); it moves the vectors pin from corpus revision 39 (Broiler.JS `e4b6b49e`) to corpus revision 44 at
Broiler.JS `cc69a455`, whose `conformance/vectors` is revision 44's merge's tree; it files [`pin-13/`](pin-13/README.md)
here; it collects the profile's package baseline again, bundle JS-10-018; and it carries these records. It descends from
the rule commit `8b4e7d62` and from the tools commit `0ef50e22`, its first commit's parent being `0ef50e22`. Its file
condition, "It changes no product source but `Directory.Packages.props`, the allow-list, the notices and the vectors
pin", is read on the branch and again on the merge itself, by a dated note once it has merged.

**JSD-0083's decision D30, at SJL-15's re-pin**, reads "**At SJL-15's re-pin the same check covers the frontend's syntax
half**: its diff since the version step 2 adopted is empty, or each change is listed in SJL-15's cut-over record and
classified by SJL-15's rule here as a correction by row." The read-only analysis of the session found: the source diff
of `Algorithms`, `Intl` and `Generation` from `0.1.0-preview.11` to `0.1.0-preview.13` empty; the Frontend's, SJL-15.2's
ten model commits' alone; no change of them with a correction row of this bundle's correspondence, which classifies
facts and this family's answers and no library change; no SJL-15 cut-over record at this commit; no record that settles
which of the changes are the syntax half's; and the build inputs outside the package folders, which Broiler.JS's stage 9
labels for this repository to classify, unclassified. It stopped there, and the question went to the owner. The owner
answered on 2026-11-29, the owner's own ruling and not one taken under the owner's direction of 2026-10-18. Asked:
"Broiler.VM's pin commit (moving the four Broiler.ECMAScript packages from 0.1.0-preview.11 to the published
0.1.0-preview.13) stops at JSD-0083's decision D30. D30 requires that the Frontend's syntax-half diff since preview.11
be empty, or that each change be "listed in SJL-15's cut-over record and classified by SJL-15's rule here as a
correction by row". All of the Frontend's 13 changed files (+5295/−135) come from SJL-15.2's ten model commits. Several
of them touch syntax-half files, such as DeclarationsWalk.cs and DeclarationTables.cs. None has a correction row,
because they are additions behind the off-by-default BuildSemanticModel switch, not corrections. SJL-15's cut-over
record does not exist yet. Algorithms, Intl and Generation are unchanged. Broiler.JS's part B readings say that with the
switch off nothing moves, but those are the session's readings taken after runs were seen. So how to read D30 here is
yours. How should the pin commit proceed?" Chosen: "Off-switch reading (Recommended)": "Your ruling, recorded as yours.
The pin commit itself files a listing of every Frontend change (per commit and file), to be named later by SJL-15's
cut-over record. D30's syntax-half check then counts as satisfied for changes that move no parse answer with the model
off, on Broiler.JS's part B and the pin commit's own before/after runs (any moved answer stops the move). The build
inputs outside the package folders are read as no source diff. No rule or decision text changes." Not chosen:
"Correction rows first", "Hold the pin" and "Pin the Frontend later".

The table, as [`pin-13/listing.md`](pin-13/listing.md) gives it from `git`:

| Package | Source diff from `e4b6b49e` to `cc69a455` | Its changes | Listed | Read |
|---|---|---|---|---|
| `Algorithms` | empty | none | the empty diff | the first clause's "empty" |
| `Intl` | empty | none | the empty diff | the first clause's "empty" |
| `Generation` | empty | none | the empty diff | the first clause's "empty" |
| `Frontend` | 13 files, 5295 insertions, 135 deletions | SJL-15.2's ten model commits alone, `be6c4a5c` to `159fd811`, per commit and per file in the listing | in `pin-13/listing.md`, to be named later by SJL-15's cut-over record | no correction row; the syntax-half check satisfied on the owner's answer, the changes moving no parse answer with the model off |
| build inputs outside the package folders | as stage 9 labels them | the listing's section 3 | in `pin-13/listing.md` | no source diff, on the owner's answer |
| other paths outside the package folders | not labelled by stage 9, Broiler.JS's `docs/` among them | the listing's section 3 | in `pin-13/listing.md` | not read; left to the session or the owner |

So the pin commit files the listing, and **D30's check of the frontend's syntax half is read as the owner's answer reads
it**: satisfied for the Frontend's changes, which move no parse answer with the model off, on Broiler.JS's part B at the
ten model commits ("**part B read MET on the retained runs at the model commits taken so far** [...] **limited to them;
the part's verdict waits for the last model commit before the base.**", its bundle `sjl-15-001`'s README at `cc69a455`)
and on the pin commit's own before and after runs, in which nothing moved between the tools commit `0ef50e22` and this
branch's `99213fc8` but the vectors report, which moves with the pin: the slice compiler's parse-corpus report over
sub-populations B1 to B5, B4's binding tables and messages among it, and both census outputs, byte for byte; every
`--checks` row; every test262 verdict of the wide manifest in both forms, some exhausted variants spending their
allowance on the wall clock in one run and on fuel in another, as a re-run of one build also shows; the front end's
mapping check, which passes at both; the Release build, with no warning at either; and the full test suite, in which at
`99213fc8` every test passed but rule N37's, the package baseline then still bundle JS-10-017's, and at `a64b579a`, with
bundle JS-10-018 committed, every test passed, each outcome the base's (bundle `sjl-15-001`'s `pin-13/README.md`). That
N37's failure at `99213fc8` is the baseline's lag, and that the exhausted variants' change of allowance is no moved
answer, are the pin commit's readings and not the owner's answer's, for the session or the owner to confirm before the
merge. The build inputs outside the package folders are read as no source diff. The listing's section 3 also lists the
other paths the range changes, which stage 9's listing does not label: the files of `Broiler.ECMAScript/` outside the
four package folders that it names "none of them package content", `scripts/compliance/run_test262.py`, the engine's
folder `Broiler.JS/` and Broiler.JS's `docs/`; it lists them and does not read them, and whether any of them counts as a
source diff is left to the session or the owner. Nothing else is read as met, and no rule or decision text changes.

**The list's items.** The fourth item, "the owner's publication of a stream version carrying the model (JSD-0083's
decision D30)", is done, as the notes above of 2026-11-28, later, and 2026-11-29 record. The fifth, "this family's tools
commit and pin commit", is done with this branch's merge: the tools commit merged as `0ef50e22`, and this branch's merge
is the pin commit. Of the last item, "SJL-15.3's and SJL-15.4's windows, outside SJL-11.4's window, and then this
bundle's runs at each base and after commit", window 1's base is next. By the rule ("The commits, named before they
exist") it must descend from the rule commit `8b4e7d62`, the tools commit `0ef50e22`, this pin commit and bundle
`sjl-13-002`'s after commit `467ad7c395234b335c816b8f49ae5b505740e32c`; its after commit must be the only first-parent
commit that carries any part of window 1; neither may lie inside SJL-11.4's window as bundle `sjl-11-001`'s rule defines
it; and part E's population there is "every vector of the semantics area at the corpus revision src/tests/vectors/pins
pins at the window-1 base, which the pin commit moved to". If SJL-15.4 needs a later published version than SJL-15.3, a
second pin commit of the same kind precedes its base. No other item changes.

*(Noted 2026-11-30, at SJL-15.3, window 1, on the branch `vm-w1-2026-11-29` as its first commit, before any code of the
window and before the branch merges; the list and the notes above are left as written.)* The note above of 2026-11-29,
later yet, reads "Its file condition, "It changes no product source but `Directory.Packages.props`, the allow-list, the
notices and the vectors pin", is read on the branch and again on the merge itself, by a dated note once it has merged",
and "window 1's base is next". **The pin commit merged** as `61a9c37fd0369d14ee30bb95bc5633cc365f01de`
(Broiler-Platform/Broiler.VM#239), a true merge whose first parent is `45e1fbe2` (Broiler-Platform/Broiler.VM#238) and
second parent `aa32ac6d`, the branch `vm-pin-2026-11-29`'s head. Read on the merge itself: `git diff --name-only
61a9c37f^1 61a9c37f` names `Directory.Packages.props`, `THIRD_PARTY_NOTICES.md`, `eng/packages/README.md`, the allow-list
`src/tests/Broiler.VM.Architecture.Tests/admitted-packages.json`, rule I1's two witnesses, `src/tests/vectors/pins/`
(its README, `vectors.pin` and the two archives), and under `docs/` this bundle's README and `pin-13/`, bundle
`sjl-17-001`'s README and manifest, the SJL-15 milestone file and the programme ledger, and under the profile's `docs/`
JSD-0083, JSD-0088, `packages.md`, `roadmap.corrections.md`, `support.md` and bundle `js-10-018`; so it changes no product
source but `Directory.Packages.props`, the allow-list, the notices and the vectors pin. `Directory.Packages.props` pins
the four packages at `0.1.0-preview.13`, and `vectors.pin` names Broiler.JS `cc69a455`, corpus revision 44. The merge
descends from the rule commit `8b4e7d62`, the tools commit `0ef50e22` and bundle `sjl-13-002`'s after commit `467ad7c3`
(`git merge-base --is-ancestor`, each). The rule's five files are the blobs the rule commit holds, `decision-rule-area.md`
blob `2ddc5203` among them. Answer 21's stop, "any moved answer stops the move", did not fire: the note above records
that nothing moved between the tools commit and the branch's `99213fc8` but the vectors report, which moves with the
pin. The merge's three readings that note names as the pin commit's and not the owner's answer's, and that the session
read under the owner's direction of 2026-10-18 before the merge (test262's exhausted variants spending their allowance
on the wall clock in one run and on fuel in another read as no moved answer, as bundle `sjl-13-001`'s part A reads such
a move; rule N37's failure at `99213fc8` read as the package baseline's lag; and bundle JS-10-018 read as collected in a
repository whose objects come from an alternates store), are read here as recorded, not revisited. **The merge before it,
Broiler-Platform/Broiler.VM#238** (`b596f2eb`, merged as `45e1fbe2`), is a contract-test change that touches
`src/tests/Broiler.VM.Contract.Tests/` alone (`git diff --name-only 0ef50e22 45e1fbe2` names
`DisposalAndCancellationTests.cs`, `FixtureComposition.cs` and `FuelChargeExactnessTests.cs`), no path the rule freezes
and no SJL work; window 1's base will descend from it, which the base's conditions allow. **SJL-11.4 is not open**: no
remote branch carries the entry `regexp-duplicate-named-groups` in `SuiteFeatures.cs`, and bundle `sjl-11-001`'s README
and the programme ledger record no admission commit.

**Window 1 is being built, and its runs are not taken.** This branch, `vm-w1-2026-11-29`, made from `origin/main` at the
pin merge, is the branch whose merge is to be window 1's after commit; window 1's base is its merge's first parent, which
does not exist yet. The State paragraph above, "No run of the rule has been taken ... A collector joins this bundle when
there is a run to take", still holds: nothing on this branch is a run of the rule, and every output the branch is built
and checked with is a development check that decides nothing ("No run is taken before the base it names exists. A run
at any other commit ... is not a run of this rule and decides nothing."). **The rule is revised before any run** by
[`decision-rule-area-revised-2026-11-30.md`](decision-rule-area-revised-2026-11-30.md), on the owner's answers of
2026-11-29 to the window-1 class questions, quoted there verbatim: row NE1, MR2's byte-only move and rows EA0005 and
EE0130 in part B's class F, class P in either direction, and parts G and J reading row NE1 and MR2's byte-only move as
they read class P. It says, in its words, that "the rule commit, as the rule names it, stays the commit that carries all
five files, `8b4e7d62`", and "The commits" is otherwise unchanged.

**The readings before any run of window 1** (each the session's, taken as recommended under the owner's direction of
2026-10-18, "Please do all recommended decisions and skip waiting for review", with the alternative not taken; the owner
may overturn any by a dated file before the run it governs). They are filed here before any base of window 1 exists.

| # | Reading | Taken | Not taken |
|---|---|---|---|
| PR-1 | Parts whose MET line needs both windows | Read "MET on the retained runs of window 1, limited to them"; the part's verdict waits for window 2's runs | A verdict at window 1: the MET lines say "of each window" |
| PR-2 | Part S at window 1, whose control names "a copy of the window-2 base report" and whose `SliceSourcePrograms` rows are "as the window-2 base holds them" | The words kept: at window 1 part S reads B4 and the census, nothing admitted; its control and those rows are taken at window 2 | Read them as the window-1 base's, a change of the rule's words that would need a dated file |
| PR-3 | The local machine | "The one" by processor count, SDK and operating system as bundle `sjl-13-002` names it, with no other build, test or run on it while a run of this bundle is taken, held by PR-31 and recorded per run | Another machine, which would need a reading the owner may overturn |
| PR-4 | Part A's hosted SDK and images | Recorded per run, as the workflow configures them | Pinning the SDK, a change of a frozen workflow |
| PR-5 | "A clean checkout" for a run of the rule | A `git archive` of the named commit, `docs/` included, on disk under the home directory | Leaving out the retained reports; development trees (this branch's checks, a rehearsal, controls) leave out `docs/evidence/` but `sjl-13-001/inputs/`, which binds no run of the rule |
| PR-6 | Part A's dispatcher | The orchestrating session, two dispatches after the merge, base first | A stage dispatching |
| PR-7 | The hold on the default branch | From the pre-merge check of window 1's branch to the merge of window 1's evidence, as bundle `sjl-13-002`'s step 2 held it | A shorter hold, or none |
| PR-8 | Row PN1's mechanics | The eval request carries the site's visible private names; the parse corpus's E7 passes none, read as "not given", so sub-population B3 shows no class T input and class T is expected in part A's and part H's eval files. Eval code refused at both commits whose first code moves to EA0009 (the library orders by place, this family checked private names first) is read by S7 where its words hold, otherwise listed as a regression | "In a class body, no names" as an empty set, under which every E7 private name would refuse at compile time with no base run-time refusal to match class T |
| PR-9 | The module-requests path | The model is not asked for on `JsCompiler.Requests`, through `TryParse`'s new parameter | Asking for it there, which refuses modules that path accepts today |
| PR-10 | The caller's scopes | `CallerScopes` stays unset at window 1; EA0007 and EA0008 stay the executor's run-time checks | Passing them: an outcome move with no class, class T being row PN1 alone |
| PR-11 | `JsCompiler.Walk` and `JsAdmissionWalk.SawTopLevelAwait` | Both deleted; `awaited` is read from the model's module record; each named by member in rule I5 and in SJL-15.3's cut-over record | Keeping them, or reading `ProgramNode.HasTopLevelAwait`, a second producer of the fact |
| PR-12 | Inputs refused at both commits whose list moves | Class S7 where the after list is the library's first refusal alone and every base diagnostic at or after its place is absent; the module repeats read so. Place moves are not S7's: EA0005's from no place (0:0) is class F's by row under answer 25, and the place of `export * as` at the `as` token is a regression unless listed by a row, which the revision of 2026-11-30 does not list | Admitting place moves under S7, against the ordering line and the precedent of `sjl-13-001`'s N14 and F29 |
| PR-13 | FF4's clause in class P | Read in both directions, as the revision of 2026-11-30 gives class P under answer 23 | Reading one direction only, which answer 23 did not choose |
| PR-14 | Part J's lane | Not controlled: read, and no speed claim | Controlled |
| PR-15 | Differing artifacts | Both commits' bytes for each differing input, compressed, with digests, under `base/` and `after/` | Uncompressed |
| PR-16 | "a later bundle shows this file unchanged" | The rule's blob `2ddc5203` at the rule commit, the base, the after commit and the evidence head, in the conditions table | None recorded |
| PR-17 | Window order | Window 1 first | Window 2 first |
| PR-18 | `JsBinder.DeclaratorNames` and `JsBinder.Where` | Moved to `JsTreeFacts`, named in SJL-15.3's cut-over record | A stub `JsBinder`, which part D's control re-declares |
| PR-19 | Row H18's change | In the one merge | A separate merge, which the rule allows only if each is named, with the after runs at the last |
| PR-20 | The rehearsal's predeclared list | Below, before any rehearsal | Listing after the rehearsal (the precedent of answer 20) |
| PR-21 | Row H18's mechanics | A new request mark carrying parameters, body and kind, read by `JsCompiler.TryReadProgramRequest` and mapped to the library's two goals with its function kind; fuel charged on the assembled text as now; the mark documented beside the existing marks | Parsing in the runtime, which breaks rule I3; re-splitting the assembled `(function anonymous(` text in the compiler, a second reading of a source the mark makes explicit |
| PR-22 | Row PN1's fuel and API | Fuel charged on the encoded source's bytes alone; the API changes additively only | Charging the new payload: fuel moves with no class |
| PR-23 | Resolution | Read from the model's resolution; slots stay the lowering's; an inherited name in eval code mapped onto today's caller-chain path; no byte moves | Leaving the lowering's resolution computing for itself, which JSD-0088's falsifier names |
| PR-24 | The module record | The `default` slot name and this family's request keys kept at the wide module compile, read from the model where the facts agree; no byte moves | The specification's `*default*`: "Slot naming stays each engine's" |
| PR-25 | Row LB1's `break` mapping | The exit a `break` to an outer label uses is unchanged; probed in the predeclared list | Following the library's label-set mapping into emission |
| PR-26 | Row AB1 in eval code with no caller scopes | Which of D-ab1's eval-code cases (V029, V030) window 1 corrects with `CallerScopes` unset is recorded in SJL-15.3's cut-over record before any run, and class F's AB1 inputs are listed to match; a case it cannot correct moves no byte | Passing `CallerScopes` for the alias decision, which also moves EA0007 and EA0008 |
| PR-27 | Parts G and J against class F byte moves | A rehearsal checks that no twin or workload artifact moves for row AB1; one that moves for row NE1 or MR2's byte-only move is read as the revision of 2026-11-30 reads it; one that moves for row AB1 puts question Q-W1-5 to the owner | Silence |
| PR-28 | Rule I3's register row | Read whether it names the frontend clause's subject, as part D's MET line asks, and edited with a dated note if it does not | Left as it is, so part D could not read MET |
| PR-29 | The rule commit | Stays `8b4e7d62`, the commit that carries all five files; the dated file of 2026-11-30 says so and is filed on this branch | Renaming it to a later merge, which voids the tools commit; a separate docs merge with a new base condition, which changes "The commits" after the tools commit exists |
| PR-30 | SJL-15.3's cut-over record and answer 21's listing | SJL-15.3's cut-over record is window 1's part of "SJL-15's cut-over record", and names the `pin-13/` listing; SJL-15.4's completes it | Naming the listing only at window 2 |
| PR-31 | One run, one lock | Each bundle run, from its first step to its last, is one invocation of the gated run script, disk checked before it | One lock per command, under which another stage may build between steps |
| PR-32 | The hold's budget | Read before the pre-merge check | - |
| PR-NE1 | The lowering's names where the language names a value (row NE1) | Under answer 22 the lowering reads the model's NamedEvaluation names; a name that moves is class F's row NE1 | Keeping this family's naming, which answer 22 did not choose |

*(Noted 2026-11-30, latest, beside reading PR-12; the table above is left as written.)* Reading PR-12's last clause, "the place of `export * as` at the `as` token is a regression unless listed by a row, which the revision of 2026-11-30
does not list", is narrowed by the owner's answer 28 of 2026-11-30: the rule's second revision of that day,
[`decision-rule-area-revised-2026-11-30b.md`](decision-rule-area-revised-2026-11-30b.md), lists that place by class F's
row EE0170 for the inputs it names, and lists the place of EE0054 for a parenthesised for-in or for-of head by row
EE0054 under answer 27, whose chosen option keeps PR-12 "as it stands". PR-12's reading of place moves as no S7
readings is unchanged. The note at the end of this README, of the same day, latest, gives the rows.

**The predeclared list (PR-20)**, before any rehearsal; a rehearsal decides nothing, and a difference outside the classes
as filed and outside this list stops it:
- `--checks` rows the merge revises: `BinderChecks.cs`'s row "early error: continue to the outer label of a label set
  stays refused" (`a: b: while (1) { continue a; }`, `2208@1:19`), class F row LB1; every other row of part H's suites
  the merge revises or deletes is listed with its diff in SJL-15.3's cut-over record. The revision of 2026-11-16b's "a
  --checks row outside the population that the window's merge deletes or rewrites because it reads a type the window
  deletes": none, since `git grep JsBinder` finds no hit under `src/compositions/`.
- Rows RS1 and RS2 (resolution) and MR1 (the module record): no difference expected.
- Row LB1's `break` case `A: B: while (1) break A;`: no difference expected (PR-25).
- Row PN1: the test262 eval-code paths where a private name moves from the executor's refusal to the compile's (class T),
  and the eval-code inputs refused at both whose first code moves to EA0009 (PR-8).
- Row EA0005: the inputs refused at both whose EA0005 moves from 0:0 to the library's place, and the inputs accepted at
  the base and refused after with its code, the seven E6 lines of answer 20 among them if the base accepts them (T028759,
  T028761, T028764, T028766, T028768, T029504 and T029513, variant E6); row EE0130's arrow-parameter reach, an input
  using `arguments` in an arrow's parameters in a field, accepted at the base and refused after.
- Row NE1: an anonymous class with a static element at a computed key (JSC-238); `[(a) = function () {}] = []`, which
  this family names "a" and the specification does not; `using` declarations and auto-accessor fields, the model's
  names beyond the edition.
- Row MR2's byte-only move: a module accepted at both commits whose body unit's flags move.
- Class P: FF3, FF4 and FF5 moves in either direction.
- Row AB1: `semantics/annex-b/ab1/0005` and test262's
  `annexB/language/function-code/block-decl-func-skip-arguments.js`; D-ab1's eval-code cases as PR-26 records them.
- Rows H18 and H20: the dynamic function's goals and `continue` to a label of a loop's label set, fail to pass.
- Noise, listed apart and not a stop: part A's C4 kinds, and the native form's exhausted variants whose allowance moves
  between the wall clock and fuel or nested loads.

*(Noted 2026-11-30, later, on the branch `vm-w1-2026-11-29` as its second commit, before any code of the window; the
notes above are left as written. It is written after a development comparison of a draft of the branch's next commit
was seen, which is no run of the rule and decides nothing, and it widens neither the predeclared list above nor any
class.)* Three things the note above leaves out:
- **Its heading.** "Window 1 is being built, and its runs are not taken." keeps that wording on purpose while the branch
  carries its records commits alone; the form "window 1 is built, and its runs are not taken" waits for the window's
  code commits.
- **Reading PR-12a, the place of an `export * as` diagnostic.** Taken: no row admits it. Answer 25's chosen option adds
  rows EA0005 and EE0130 to class F and says "The `export * as` place stays a regression unless listed the same way";
  the revision of 2026-11-30 lists no row for it (its change 3), so a moved place for it is a regression, as PR-12
  reads. Not taken: listing it by a row of class F in the revision of 2026-11-30 before any run, which answer 25's
  words leave open and for which they name no row. The reading was taken in the branch's first commit, with the
  revision; its alternative is recorded here. The owner may overturn it.
  *(Pointer noted 2026-11-30, after review of the branch; the bullet above is left as written.)* This reading is
  narrowed by the owner's answer 28: see the bullet "Readings narrowed, each left as written" of the note of the same
  day, latest, below.
- **Reading PR-27a, part G under the revision's change 4.** Change 4 ends "one that moves by class F's row NE1 or MR2's
  byte-only move is compared against the after arm's own hash, as class P's", and its reading "Part G and part J" says
  "A twin or a workload whose artifact moves by class P, by row NE1 or by MR2's byte-only move is compared against the
  after arm's own hash and listed". The rule's part G gives class P's twins no hash comparison ("a twin whose artifact
  moves by part B's class P is listed, and must still give the base's verdict at each ceiling tried"); only part J's
  condition reads "compared against the after arm's own hash". Taken: in part G, the hash comparison the revision adds
  reaches the twins that move by row NE1 or by MR2's byte-only move alone, in part J's form, and "as class P's" is read
  as "as part J compares class P's"; part G's MET line still compares each twin's verdict at each ceiling tried, and a
  twin that moves by class P is read on its verdicts, as part G gives it. Not taken: reading the revision's "Part G and
  part J" line as adding a hash comparison for class P's twins in part G, which none of its five changes makes. The
  owner's words, quoted in the revision, are left as quoted. The owner may overturn it.

*(Noted 2026-11-30, latest, on the branch `vm-w1-2026-11-29` as its third commit, before any code of the window and
before any run of any part of the rule for window 1; the notes above are left as written. **It is written after the
branch's first commit and after a development comparison of a draft of the branch's first code commit was seen**, a
comparison taken in scratch only from 06:25 to 06:41Z that day, which is no run of the rule and decides nothing.)*
**The rule is revised again before any run** by
[`decision-rule-area-revised-2026-11-30b.md`](decision-rule-area-revised-2026-11-30b.md), on the owner's own answers 26
to 29 of 2026-11-30, quoted there verbatim, which adds to the revision of 2026-11-30 and leaves it as written: class F's
row EE0075 for a function declaration of sloppy eval code that a later one of the same name overrides, refused after
for its `super` (clause 15.2.1); row EE0054's place for a parenthesised for-in or for-of head (clause 14.7.5.1); row
EE0170's place for an `export * as` name, from the `as` token to the exported name (clause 16.2.1.1); and row EA0005's
clause covering a list of EA0005 diagnostics at no place shrinking to the library's one at its place, for the 21 inputs
it names. It says, in its words, that "the rule commit, as the rule names it, stays the commit that carries all five
files, `8b4e7d62`", and "The commits" is otherwise unchanged; it touches no other rule file.

- **Readings narrowed, each left as written.** Reading PR-12a (the note above, of the same day, later), "Taken: no row
  admits it", is narrowed by answer 28: the place of an `export * as` diagnostic is now admitted by class F's row EE0170
  for the inputs the second revision lists (T041623 and T041629, variant module), and its alternative not taken,
  "listing it by a row of class F in the revision of 2026-11-30 before any run", is what answer 28 chose, in the second
  revision rather than the first. Reading PR-12 is narrowed as the note beside its table says, and is otherwise
  unchanged. The second revision reads the first's words "The place the library gives an `export * as` diagnostic, at
  the `as` token" against the comparison's decoded places: the base's binder places it at the `as` token, and the
  library at the exported name.
- **The predeclared list (PR-20), extended**, recorded as written after the development comparison was seen, and
  widening no class beyond the two revisions of 2026-11-30:
  - Class F's row EE0075: `BinderChecks.cs`'s row "early error in an overridden function of sloppy eval code is not
    reported" (`function f() { return super.x; } function f() {}`, sloppy eval code), accepted at the base and refused
    after with `2212@1:23`, revised with a dated comment quoting what it replaces.
  - Class F's row EE0054's place: T048863 and T049556 (`test/language/statements/for-in/` and `for-of/`'s
    `head-lhs-cover-non-asnmt-trgt.js`), variants strict and sloppy, `2205:24:7` at the base and `2205:24:6` after.
  - Class F's row EE0170's place: T041623 (`early-dup-export-as-star-as.js`) and T041629
    (`early-dup-export-star-as-dflt.js`), variant module, `2402:19:10` at the base and `2402:19:13` after.
  - Class F's row EA0005, the list shrinking to one: the 21 inputs of variant E6 the second revision lists (T028769,
    T029604, T029650, T029826, T029835, T034250, T034356, T034374, T034570, T045954, T046060, T046078, T046286,
    T048958, T049004, T049329, T049338, T053003, T053320, T053321 and T053361), two or four `2216:0:0` at the base and
    one 2216 at the library's place after.
  - The five `BinderChecks.cs` rows the list above left out, each revised with a dated comment quoting the row it
    replaces and naming its class, and listed in SJL-15.3's cut-over record: "early error: arguments in eval code in a
    field initialiser, read and written, once" (`2216@0:0` to `2216@1:1`, the move from 0:0, class F's row EA0005);
    "early error: arguments in eval code in a field initialiser, once for each reference" (`2216@0:0 2216@0:0` to
    `2216@1:1`, class F's row EA0005, place and count); "early errors are in source order" (`2207@1:1 2212@1:30` to
    `2207@1:1`, class S7); "early errors stop at 64" (sixty-four 2207 to the first alone, class S7); and the overridden
    function's row, class F's row EE0075.
  - The comparison's other differences, already in the list above or in classes the rule gives: T034967 and T046768
    (`grammar-private-environment-on-class-heritage-chained-usage.js`, variants strict and sloppy), three 2217 at line
    36 to the first alone, class S7 as PR-12 reads it; the seven E6 lines of answer 20, accepted at the base and refused
    after with 2216, class F's row EA0005; and the inputs of variant E6 whose one 2216 moves from 0:0 to the library's
    place, class F's row EA0005.

*(Noted 2026-11-30, after review of the branch `vm-w1-2026-11-29` at `a6b8ba06`, before any run of any part of the
rule for window 1; the notes above are left as written. It is written after the development comparisons of the
branch's code commits were seen, which are no runs of the rule and decide nothing; it widens no class and changes no
rule file, and what it carries goes into SJL-15.3's cut-over record when that record is written.)*
- **The revised `--checks` rows, base name beside after name.** Part H takes its population of `--checks` rows as the
  base holds them and compares each row's verdict at the base against the after commit. Four of the five rows the
  predeclared list's extension above names were renamed by the branch's first code commit (`edd7da87`), and part H
  pairs each base row with its after row by this list:
  - "early error: arguments in eval code in a field initialiser, once for each reference" (`2216@0:0 2216@0:0`) is
    "early error: arguments in eval code in a field initialiser, once, at the first reference" (`2216@1:1`): class F's
    row EA0005, its place and its count.
  - "early error: arguments in eval code in a field initialiser, read and written, once" keeps its name (`2216@0:0` to
    `2216@1:1`): class F's row EA0005, its place.
  - "early errors are in source order" (`2207@1:1 2212@1:30`) is "early errors: the first in source order is reported
    alone" (`2207@1:1`): class S7.
  - "early errors stop at 64" (the sixty-four 2207s from `2207@1:1`, seven columns apart) is "early errors: seventy are
    reported as the first alone" (`2207@1:1`): class S7.
  - "early error in an overridden function of sloppy eval code is not reported" (accepted, no diagnostic) is "early
    error in an overridden function of sloppy eval code is reported" (refused, `2212@1:23`): class F's row EE0075.
  The alternative not taken: keeping the base names and changing only the expected values, under which the names would
  say the opposite of what the rows check.
- **Reading PR-MR2a, the bytes of MR2's byte-only move.** The revision of 2026-11-30 admits "an input accepted at both
  commits, the same outcome, whose artifact differs only in a module body unit's flags". The flags are written as a
  variable-length number, so clearing the flag that enters a module body as an async frame can shorten the field by a
  byte, and the length of the record that holds the field shortens with it: the development comparison's modules
  (T036135, T036146, T036318, T040870 and T040875, variant module, both forms) each differ in the flags field and in
  that one enclosing length, and in nothing else. Taken: a length or prefix byte that changes only because the flags
  field's encoding changed size is part of MR2's byte-only move, listed with the decoded flag and the decoded length.
  Not taken: reading "only in a module body unit's flags" as the flags field's own bytes, under which each such module
  would be a regression although nothing but the flag moved. The owner may overturn it.
- **Reading PR-12 under the second revision.** The second revision says PR-12 "stands as it was recorded, as answer
  27's chosen option reads"; the note beside PR-12's table says its last clause is narrowed by answer 28. Both hold, and
  they are read together: answer 27 kept PR-12's reading that place moves are not S7's, so EE0054's place is admitted
  by its class F row and not by S7, and answer 28 narrowed only PR-12's clause on the `export * as` place, which class
  F's row EE0170 now lists.
- **Row EA0005's place moves, listed by row.** The development comparison of the branch's head against the base shows
  inputs of variant E6 refused at both whose one 2216 moves from 0:0 to the library's place: T028763, T028765, T028767,
  T028770, T029651, T029969, T030092, T030248, T030353, T035786, T035790, T035818, T035871, T035874, T035878, T035882,
  T035886, T035889, T035894, T035897, T038101, T038120, T038139, T039577, T039578, T039594, T039615, T039616, T039632,
  T039653, T039654, T039686, T039687, T048824, T049005 and J001074, each class F's row EA0005 under answer 25, the
  specification step PerformEval step 11.h; the cut-over record and part B list each with its base and after place.
- **What the branch holds, and what it does not.** The branch's code commits are the plan's commit 1 (`edd7da87`, the
  model asked for on the wide path, early errors from the library), the view of the model for declarations, aliases and
  private names (`0aa38e9b`), and the module record's top-level await (`a6b8ba06`, row MR2). Corrections and open
  items, each for the cut-over record:
  - **Row NE1 is not taken.** `a6b8ba06`'s message says it is "the plan's commit 4 in its one remaining part"; that is
    not so. Under answer 22 the plan's commit 4 also makes the lowering read the model's NamedEvaluation names (reading
    PR-NE1), and the lowering at `a6b8ba06` still names values itself (`CompileNamedValue` and its callers), so it is
    still a second producer of row NE1's names. JSC-238's note of 2026-11-30 describes the state window 1 is to reach,
    not the branch's state now. Row NE1 is owed as a code commit of its own, compared against the base and against the
    commit before it, its moves listed under class F's row NE1 with place and decoded name.
  - **The plan's commit 3 (resolution, PR-23) is neither attempted nor compared.** The stage took the function facts
    before it, and expected resolution to differ from the binder's eval marks at the places that stop the facts commit;
    that expectation rests on no draft and no comparison and is a guess.
  - **The function-facts commit (row FF3, FF4 and FF5, class P) is not made.** Its development comparison moved inputs
    outside class P's kinds as the revision of 2026-11-30 lists them, and the stage stopped there for the owner.
    `a6b8ba06` was made after that stop; its differences are all MR2's byte-only move. Whether it stays on the branch
    while the facts question is open, or is set aside until it is answered, is the owner's to decide; it stays until
    then.
  - **Second producers still on the branch**, each owed by window 1 under JSD-0088's falsifier: the binder's early
    errors, still run on a unit the model accepted; the binder's function facts (rows FF3, FF4, FF5); the admission
    walk's top-level-await answer (`JsAdmissionWalk.SawTopLevelAwait`), still computed though no longer read; and the
    lowering's own NamedEvaluation names.
  - **The double parse.** A unit the model refuses is parsed once more without the model, so that the syntax and
    admission refusals come first, in the order the binder's came. The alternative not taken is one parse, the model's
    refusal first, which moved one test262 input's first diagnostic from 2201 to 2402 in the stage's scratch run. Its
    cost was measured with one whole-corpus run of each variant, which noise dominates, so the cost is not known; part
    J's rehearsal measures the second parse alone, on the model-refused units.
  - **How the development comparisons were taken.** The runs for the three code commits were taken from snapshots of
    the worktree made just before each commit, with the assurance generator's output copied back, and not from a
    `git archive` of the commit as the plan's W1-1 says; the snapshots' digests were not kept. A review rebuilt each of
    the three commits from a `git archive`, Release, with build servers disabled: each built with no warning, and the
    head's architecture tests failed on the same names as the base's. The parse corpus and `--checks` runs were not
    repeated from the archives. For two runs, two build trees were on disk at once, where the stage's rule is one;
    free disk stayed above the gate's floor.

*(Noted 2026-11-30, later yet, on the branch `vm-w1-2026-11-29` after its records commit `a3ad801d` and before its
function-facts commit, and before any run of any part of the rule for window 1; the notes above are left as written.
**It is written after the scratch development comparisons of a draft of the function-facts commit (09:35 to 10:06Z,
the stop written at 10:54Z) and of a stand-in for the binder's deletion (08:52 to 09:15Z) were seen**, which are no
runs of the rule and decide nothing.)* **The rule is revised a third time before any run** by
[`decision-rule-area-revised-2026-11-30c.md`](decision-rule-area-revised-2026-11-30c.md), on the owner's own answers 30
and 31 of 2026-11-30, quoted there verbatim, which adds to the two revisions of that day and leaves them as written:
part B's class P lists by row the ten inputs whose function facts move in kinds its lines did not list, each with the
kind it shows, and does not read class P's kinds wider; and class F's row EA0005's reach admits the nine inputs of
variant E6 that declare `var arguments` and never reference it, refused with 2216 at the base and accepted once the
binder is deleted, citing PerformEval step 11.h and ContainsArguments at the pinned edition. It says, in its words, that
"the rule commit, as the rule names it, stays the commit that carries all five files, `8b4e7d62`", and "The commits" is
otherwise unchanged; it touches no other rule file.

- **The predeclared list (PR-20), extended again**, recorded as written after the development comparisons above were
  seen, and widening no class beyond the three revisions of 2026-11-30:
  - Class P, by row (answer 30): T029470 (`f`, 10:1) and T040409 (`f3`, 40:1), row FF3, an `arguments` object no
    longer materialised where the binder's need came from a mention of `arguments` that does not reach the function's
    object; J000698 (the top-level function expression, 1:2), T029213 (`foo`, 10:1), T052540 (17:1 and 49:1), T052876
    (26:1), T052877 (`test`, 15:1, and the arrow at 17:43) and T053449 (22:1 and 34:1), row FF5, a function no longer
    treated as direct-eval contaminated where its mark came from a direct-eval candidate inside a nested arrow; and
    T052160 (14:1) and T052874 (10:1), that kind beside a listed one. Each moves in its sloppy variants of B1 (bytecode
    and native), B2 (bytecode) and B3 (E0, E2, E4, E5, E6 and E7), J000698 outside B2; its artifact alone moves.
  - Class F's row EA0005's reach (answer 31): T048897, T048898, T050189, T050191, T051463, T051465, T051467, T051469
    and T051470, variant E6, bytecode, refused at the base with `2216:0:0` (T048897 with two) and accepted after the
    binder's deletion, which makes the lowering lower a `var` binding named `arguments` in eval code whose caller is a
    field initialiser where it asserted against one.
  - Every other function-facts move of the comparison falls in class P's kinds as the revision of 2026-11-30 lists them:
    the separate variable environment wider (row FF4), the `arguments` need narrower where only a mention of `eval`
    gave it (row FF3), and the direct-eval mark narrower for a mention of `eval` that is not a direct call (row FF5), in
    the body and in the parameters. The binder's deletion stand-in's other moves, the 2217 refusals of eval code outside
    a class body (93 inputs, variants E0 to E6), crashed in the stand-in because the library was given no visible
    private names to check them against; they are not listed here: the branch is to pass such eval code an empty set
    of visible private names (row PN1's request), and the commits that do it and that delete the binder are compared
    against the base and their parents like every other, any move they show judged as the rule judges it.

*(Noted 2026-11-30, latest yet, on the branch `vm-w1-2026-11-29` with the window's records commit after its code, before
the branch merges and before any run of any part of the rule for window 1; the notes above are left as written. It is
written after the development comparisons of the branch's code commits were seen, which are no runs of the rule and decide
nothing.)* **Window 1 is built, and its runs are not taken.** The heading's form the note of 2026-11-30, later, kept
back ("the form "window 1 is built, and its runs are not taken" waits for the window's code commits") is now this one; that
note's heading is left as written. The branch's code reads the shared model for every fact JSD-0088 names for window 1,
and the binder pass is deleted. SJL-15.3's cut-over record, window 1's part of SJL-15's, is JSD-0088's dated section
"SJL-15.3's cut-over record, window 1"; it lists the commits, the deletions and moves, the API additions, the revised
`--checks` rows, the readings taken and their alternatives, and what the development checks showed.

- **The predeclared list (PR-20) against the development comparisons.** Every entry the list names that the parse corpus
  reaches showed as listed: class P (FF3, FF4, FF5, either direction, and the ten inputs by row); row AB1 (T000754,
  T053164 and T053366, below); row MR2's byte-only move (the five modules reading PR-MR2a names); row EA0005 (its seven
  outcomes, its places, its counts, and its reach, the nine inputs of variant E6 at the deletion); rows EE0054's and
  EE0170's places; and class S7 (T034967 and T046768). Rows RS1, RS2 and MR1: no difference, as expected. Rows LB1 (H20),
  NE1 and H18: no input of the parse corpus moved; `BinderChecks.cs`'s H20 row moved as listed. Row PN1: the parse
  corpus's E7 passes no names, so no class T input shows there, as reading PR-8 expected; eval code outside a class body is
  now checked by the library, and T034967's and T046768's lists in B3's variants E0 to E6 shrink to the first, class S7.
  Entries the parse corpus does not reach (part A's eval-code and dynamic-function files, part H's suites, the LB1 `break`
  case, the names beyond the edition, and row AB1's eval-code cases V029 and V030) are owed to the rehearsal, before any
  run.
- **Row AB1's inputs, by row.** T000754 (`test/annexB/language/function-code/block-decl-func-skip-arguments.js`), T053164
  (`test/staging/sm/lexical-environment/block-scoped-functions-annex-b-arguments.js`) and T053366
  (`test/staging/sm/regress/regress-602621.js`), each a sloppy block function named `arguments` whose binding the pinned
  edition aliases (D-ab1's V028), accepted at both commits, the bytes alone moving, in their sloppy variants of B1
  (bytecode and native), B2 (bytecode) and B3 (E0, E2, E4, E5, E6 and E7), nine lines each.

| Input | Path | Row |
|---|---|---|
| T000754 | `test/annexB/language/function-code/block-decl-func-skip-arguments.js` | AB1 |
| T053164 | `test/staging/sm/lexical-environment/block-scoped-functions-annex-b-arguments.js` | AB1 |
| T053366 | `test/staging/sm/regress/regress-602621.js` | AB1 |

- **Second producers.** The note of 2026-11-30 after review listed four still on the branch: the binder's early errors,
  its function facts, the admission walk's top-level-await answer and the lowering's own named-evaluation names. Each is
  gone at the branch's head, and so is the lowering's own decision whether a name is searched for, which JSD-0088's X1
  names; what the lowering still computes is its address of a binding (slot, hops, the search's bound), which the milestone
  leaves to it ("Slot allocation stays in the lowering").
- **The engine-level vectors at corpus revision 44**, run at the branch's last code commit `53eaf9b1` (scratch, the
  vectors command of part E against the pinned archive, compared with the branch point's run): four vectors move from a
  classified divergence to a match, `semantics/jumps/lb1/0001` to `0003` (row LB1, hand-off H20) and
  `semantics/annex-b/ab1/0005` (row AB1), which part E's class C1 names ("a vector whose verdict is difference or
  classified-divergence at the base and match after, listed with its row of the correspondence"); no other vector's
  verdict moves, and none is an unclassified difference. The divergence lines these four rest on are for the next corpus
  revision to retire once window 1's evidence has merged, as the rule's part E reads ("a divergence field that no
  longer holds is retired by the next corpus revision").
- **Rule I3's register row (reading PR-28).** It names the frontend clause's subject, Broiler.ECMAScript.Frontend as the
  compiler references it; its version, `0.1.0-preview.10` in its note of 2026-11-08, is now `0.1.0-preview.13`, and the
  row gains a dated note saying so. The subject is unchanged.

*(Noted 2026-11-30, last, on the same branch after its records commit `841e6147`; the notes above are left as written.)*
**How the last code commits were checked.** The cut-over record's "from a `git archive` of each commit's tree" holds
exactly for the commits `52ffd1f2`, `23c5f0fb` and `2fb4e4fb`, and for `53eaf9b1`, whose tree was also run whole (build,
tests, `--checks --verbose`, the parse corpus and census) and with the engine-level vectors. For `45631458`, `9ccc1a21`,
`82de2bd9` and `53eaf9b1` the parse corpus, `--checks` and the full tests were first run on trees that the commits then
changed in their generated files and in no compiled line: the profile's API baseline (the additive lines of rows PN1 and
H18), two annotation lines of H18's units that rules J1, J2 and J10 asked for, and one dated comment of the admission walk
moved above its annotation block; the generator and the architecture tests were then run on each commit's own tree, and
failed on the base's names alone. The comparisons against the base and against each commit's parent are those runs'.

*(Noted 2026-11-30, after review, on the same branch, with the review fixes `19896097` and `dd05c93b` and the records
commit that carries this note; the notes above are left as written.)* **What review found, and what the fixes change.**

- **The resolution commit `82de2bd9` carries a move no class admits, outside the parse corpus.** As committed it raised
  the lowering's defect on valid sloppy code its parent `9ccc1a21` compiled and ran: a block function named `arguments`
  in an arrow, or in a function with parameter expressions, which the model resolves dynamically with reason
  `BlockFunction`. The note above, "Rows RS1, RS2 and MR1: no difference, as expected", holds for the parse corpus,
  which holds no such input, and not for the commit as made. The commit stays on the branch (no commit is amended or
  dropped); `19896097` restores its parent's outcome for every such input, and JSD-0088's cut-over record lists the
  move, the reading taken and the alternative not taken in its dated addition of the same day. The move is the owner's
  to read: from `82de2bd9` to `19896097` alone, an input of that shape is refused by the lowering's defect, and at the
  base, at `9ccc1a21` and from `19896097` on it is compiled as before.
- **The targeted inputs** (`function` where the block function's binding answers; scratch, the CLI built from a `git
  archive` of each commit, through the gate, one tree at a time): 41 inputs, at the base `e2f5c3ed`, at `edd7da87`,
  `0aa38e9b`, `a6b8ba06`, `52ffd1f2`, `9ccc1a21` and the head's last code commit `dd05c93b`. At `dd05c93b` every one
  answers as at `9ccc1a21`, the three the review found (`function` each) included, which `82de2bd9` refused with its
  defect. Against the base, the inputs that move are these, each at the commit named and none at the fixes:

| Input | Base | `0aa38e9b` | `52ffd1f2` | `9ccc1a21` and the head | The language's answer |
|---|---|---|---|---|---|
| a block function named `arguments` in an arrow, read after it (p1, p11, q03, q10, q30) | `object` (q30 `undefined`) | `function` | `function` | `function` | `function` |
| the same in a function with parameter expressions, a generator's, a `switch` clause's (p2, q27, q29) | `object` | `function` | `function` | `function` | `function` |
| the same beside a direct eval of the same function (q05, q06) and under a `with` around the arrow (q07) | `object`, `number` | `function` | `function` | `function` | `function` |
| the same, called (q14) | `TypeError` | `called` | `called` | `called` | `called` |
| an arrow's `arguments` read before its block function and after (q01, q04) | `object:object` | `undefined:function` | `undefined:function` | `undefined:function` | `object:function` |
| a function's with parameter expressions, read before and after (q02) | `object:object` | `object:function` | `undefined:function` | `undefined:function` | `object:function` |
| the dynamic function's parameter text closing the parameter list (p7, H18) | accepted | accepted | accepted | `SyntaxError` | `SyntaxError` |
| `continue` to the outer label of a label set (p8, H20, row LB1; moved between `52ffd1f2` and `9ccc1a21`) | refused, 2208 | refused | refused | `3` | `3` |

  The read before a block function named `arguments` has been evaluated answers `undefined` from `0aa38e9b` in an arrow
  and from `52ffd1f2` in a function with parameter expressions, where the language answers the arguments object the
  environment outside holds (FunctionDeclarationInstantiation's web-compatibility steps at the pinned edition create no
  binding for `F` = `arguments` until the declaration is evaluated, which then creates it): moves outside the parse
  corpus, of window 1's earlier commits and not of the fixes, which no class of the rule lists by row. They are put to
  the owner with the review's finding; the fixes keep `9ccc1a21`'s answers rather than move them.
- **The instrumentation, widened** (scratch). Every call of the lowering's search decision was compared three ways at
  `19896097`: the view's answer, the walk over the lowering's records that `9ccc1a21` decided by, and the reading
  `82de2bd9` committed. Over the parse corpus (562,100 compilations, 46,805,124 calls) the three agree at every call;
  over the 41 targeted inputs the view and the walk agree at every call, and the committed reading differs at each Annex
  B `arguments` reference alone. The earlier instrumentation, which read identifier loads and the model's first reason
  only, was narrower than the commit it was taken for; the sentence above that the lowering's own decision whether a
  name is searched for is gone holds, the decision being the model's resolution read through its Annex B alias.
- **The two class P inputs judged in scratch are listed by row.** T052882 and T052982 are listed in JSD-0088's dated
  addition, with their path, variants and forms, function and place, fact and kind; the scratch classifier now reads
  that table from the branch's records, and the per-commit classification at the head, run without any scratch list,
  leaves nothing pending and nothing unclassified.
- **The note above on the rule's third revision** ("citing PerformEval step 11.h and ContainsArguments") is read with
  step 10.b.vi too, which that revision quotes beside step 11.h.
- **How the window's first three code commits were checked** is said in JSD-0088's dated addition: `edd7da87`,
  `0aa38e9b` and `a6b8ba06` were compared from worktree snapshots whose digests were not kept, two trees were on disk at
  once for two runs, and only `a6b8ba06`'s architecture tests were run again from a `git archive`.
- **The fixes' own checks** (scratch, each from a `git archive` of the commit, one tree at a time): `19896097` and
  `dd05c93b` each built without a warning in the checks' build after the generator (and `dd05c93b`'s first build too,
  once it cleared two that `9ccc1a21` and `45631458` brought, which every earlier first build showed), failed the
  architecture tests on the base's 19 names alone, passed 727 `--checks` rows (the 724 of `53eaf9b1`, every figure
  unchanged, and `19896097`'s three), and gave a parse corpus and census identical, byte for byte, to `53eaf9b1`'s;
  against the base, every difference is in a class the rule admits, read from the records at this commit with no scratch
  list. The engine-level vectors at `dd05c93b` are identical, line for line, to those at `53eaf9b1` in the note above.

*(Noted 2026-12-01, on the branch `vm-w1-2026-11-29` with the code commit `e26f1a5d` and the records commit that carries
this note, before the branch merges and before any run of any part of the rule for window 1; the notes above are left as
written.)* **The read of `arguments` before a block function named `arguments` has run, fixed under the owner's answer
32.** The owner answered the question the third stage's verifier raised ("Q-W1 args") with "Fix in code now
(Recommended)": "Before the dry run, add a commit that keeps the arguments object until the block function's declaration
runs, so the three programs give `object:function` as the spec does. It is drafted and compared in scratch first. If the
fix moves any corpus input that no class or row admits, it is not committed and I come back to you." JSD-0088's cut-over
record quotes the answer whole, with the options not taken, the edition's steps, the decision and its alternatives, and
the probes.

- **The state.** The branch's head is this records commit, on `e26f1a5d`, on `3877caba`. `e26f1a5d` makes an `arguments`
  binding a block function's evaluation creates, in an arrow or a function with parameter expressions, a binding the
  declaration makes when it runs, read through a gate before then; the model stays the only producer of the alias and of
  the resolution. No rule file is touched or added: answer 32 changes no class.
- **What the comparison showed** (scratch, the draft on `3877caba`'s tree and then `e26f1a5d`'s own tree, each from a
  `git archive`, through the gate, one tree at a time; decides nothing). Against `3877caba`: no difference in the parse
  corpus or the census, none in the vectors, and in `--checks` the nine added rows alone. Against the base: `3877caba`'s
  comparison unchanged, every line in a class the rule admits (57,659 lines, 6,688 inputs: P 57,393; P by row 107; AB1
  27; MR2 15; EA0005 count 21, outcome 7, place 36, reach 9; EE0054 12; EE0170 6; S7 26; B4 none), and the vectors' four
  C1 moves. `e26f1a5d`'s own tree built without a warning at its first build, failed the architecture tests on the
  base's 19 names alone, passed 736 `--checks` rows and left the generator nothing to change.
- **The probes.** The owner's three programs answer `object:function` (q01, q02) and `object:function:1` (q04), as the
  edition does; every probe of the third stage's 41 and of the 24 written for this stage answers the edition's answer at
  `e26f1a5d` but p9 (an eval of `var arguments` in a field initialiser, a `SyntaxError` at the base, at `3877caba` and
  at `e26f1a5d`: unmoved, outside answer 32). q13 (`delete arguments` after the declaration) moves from `false` to the
  edition's `true`. The table is in JSD-0088's addition of the same day.
- **The predeclared list (PR-20)** is not extended: `e26f1a5d` moves no input of the parse corpus, no vector and no
  `--checks` row the base holds; it adds nine `--checks` rows, outside part H's population, which is the rows as the
  base holds them.

*(Noted 2026-12-01, after review, on the branch `vm-w1-2026-11-29` with the code commit `a06855a4` and the records commit
that carries this note, before the branch merges and before any run of any part of the rule for window 1; the notes above
are left as written.)* **The review of `e26f1a5d` and `a06855a4`.** JSD-0088's cut-over record gains a dated addition of
the same day with the review's findings, what `a06855a4` changes, the probes with their answers at each commit, and the
cases left for the owner under answer 32.

- **The state.** The branch's head is this records commit, on `a06855a4`, on `fdc6a444`, on `e26f1a5d`. `a06855a4`
  calls a callee that reaches an `arguments` binding a block function's evaluation has not made against the receiver of
  the reference past it, and keeps the binding's slot, which eval code reads by name, in step with a write past the gate
  and a delete of the made binding. No rule file is touched or added.
- **What the comparison showed** (scratch, through the gate, one tree at a time; decides nothing). The draft (the code on
  `fdc6a444`'s tree before the generator) built without a warning and passed 743 `--checks` rows. Then `a06855a4`'s
  exact content (the draft and the generator's output, the same tree file for file as the commit's), run before the
  commit: the first build without a warning; the architecture tests failing on the base's 19 names alone; 743
  `--checks --verbose` rows passed (`3877caba`'s 727, `e26f1a5d`'s 9 and `a06855a4`'s 7), 3 not run on this machine
  and claimed by nothing; the generator changing no file. Against `3877caba` (and so `e26f1a5d`): no difference in the
  parse corpus (562,100 keys) or the census, none in the vectors (111,377: 111,316 match, 61 classified, 0
  unclassified). Against the base: `3877caba`'s comparison unchanged (57,659 lines, 6,688 inputs: P 57,393; P by row
  107; AB1 27; MR2 15; EA0005 count 21, outcome 7, place 36, reach 9; EE0054 12; EE0170 6; S7 26; B4 none), read from
  the records at `fdc6a444`, and the vectors' four C1 moves.
- **The probes.** 90 programs: the third stage's verifier's 41, the 24 written for this stage before `e26f1a5d`, the
  review's 16 and 9 written after it (y01 to y09; y08's expected answer was wrong, and y09 replaces it). At
  `a06855a4` x01, y01, x03, y07, x04 and y02 move to the edition's answer (x03 and y07 had moved away from it at
  `e26f1a5d`); none moves away from it; 8 do not give it (x02, x05, x06, x07, x08, y03, y04, y06), unmoved from
  `e26f1a5d`, and are left for the owner under answer 32; p9 is unmoved, outside answer 32.
- **JSD-0088's revised wordings, as they read** (revised by this records commit; the decision record carries no
  figures). The paragraph after the addition's probe table read: "Every probe of the 41 the third stage's verifier wrote
  and of the 24 written for this stage answers the pinned edition's answer at `e26f1a5d`, but one: `class C { f =
  eval("var arguments = 1; 2"); } new C().f;` (p9), whose answer the edition makes `2` (PerformEval step 11.h is about a
  reference to `arguments`, and `var arguments` is a binding identifier), is a `SyntaxError` the run-time eval refuses at
  the base, at `3877caba` and at `e26f1a5d` alike: no move, outside answer 32, and left to the window's later records.
  `delete arguments` after a block function named `arguments` in a function with parameter expressions (q13) moves from
  `false`, at the base and at `3877caba`, to `true`, the edition's answer." The checks item's last sentence read: "...
  two of its added `--checks` rows used a direct `eval`, which the checks' runtime does not serve, and were replaced
  before the commit."
- **The predeclared list (PR-20)** is not extended: `a06855a4` moves no input of the parse corpus, no vector and no
  `--checks` row the base holds; it adds seven `--checks` rows, outside part H's population.

*(Noted 2026-12-01, latest, on the branch `vm-w1-2026-11-29` with the code commits `f5692f2c` and `61e2dc4d` and the records commit
that carries this note, before the branch merges and before any run of any part of the rule for window 1; the notes above
are left as written.)* **The eight eval-and-arrow `arguments` cases, fixed under the owner's answers 33 and 34.** The
owner answered the fourth stage's question ("8 eval cases") with "Fix now, additive opcode (Recommended)", and the fifth
stage's ("Answer 33"), after it found that opcode could not be committed as set, with "Allow counts, fix all 8
(Recommended)": "The two count checks may change from 145 to 146 and must still pass; the retained log stays as a dated
snapshot. One more stage: E2 finished for reads, writes, typeof, delete and calls, plus the eval-variable opcode for the
seven. Same conditions otherwise. Anything that still fails is committed partially (E2 at least) and reported. About
another half day before the dry run." JSD-0088's cut-over record quotes both answers whole, with the options not taken
and the session's readings (c) to (g), the edition's steps, the two changes, the opcode, the decisions and their
alternatives, and the probes.

- **The state.** The branch's head is this records commit, on `61e2dc4d`, on `f5692f2c`, on `91b861a0`. `f5692f2c` reads the gate of an
  `arguments` binding a block function's evaluation has not made before the search, for reads, writes, `typeof`,
  `delete` and calls, so a `with` object is asked once. `61e2dc4d` adds one opcode, `SetEvalVariable` (`0x9C`), and makes
  such a binding, where a direct eval may run in the function or code nested in it, among the record's eval variables
  when the declaration runs. No rule file is touched or added: answers 33 and 34 change no class.
- **What the comparison showed** (scratch, through the gate, one tree at a time, each tree a `git archive` of the commit
  before it with the draft applied, then the commit's exact content, file for file, run before the commit; decides
  nothing). Each commit's draft and then its exact content: the first build without a
  warning; the architecture tests failing on the base's 19 names alone; the generator changing no file; 750 `--checks
  --verbose` rows passed, 3 not run on this machine and claimed by nothing (`91b861a0`'s 743, the 7 `f5692f2c` adds);
  against `91b861a0`, normalised (elapsed lines, addresses and timings dropped), the seven added rows and the summary
  line at `f5692f2c`, and at `61e2dc4d` also rows 675 and 677, whose text differs in its digits alone ("145 defined
  bytes ...; 111 undefined bytes" to "146 ...; 110 ...", "145 opcodes classified; 28 run alone" to "146 ...; 28 run
  alone", the run-alone list the same). The parse corpus (562,100 keys, B1 to B5, one worker), B4 and the census
  identical, byte for byte, to `91b861a0`'s at both commits, so the comparison against the base is `91b861a0`'s (57,659
  lines, 6,688 inputs: P 57,393; P by row 107; AB1 27; MR2 15; EA0005 count 21, outcome 7, place 36, reach 9; EE0054 12;
  EE0170 6; S7 26; B4 none), read from the records at `f5692f2c`; the vectors identical, line for line, to `91b861a0`'s
  (111,377: 111,316 match, 61 classified, 0 unclassified), and against the base the four C1 moves.
- **The probes.** 124 programs: the fifth stage's 104 and 20 written for this stage (w01 to w18, w08 and w14 in two
  each), their expected answers written from the pinned edition before any run. At `f5692f2c` y06, z01 to z05, z10 and
  z14 move to the edition's answer; at `61e2dc4d` x02, x05 to x08, y03, y04 and w05, w06, w07, w13, w14a, w14b, w15,
  w16, w17; none moves away from it, and the bytecode and native forms answer alike at every commit. Every probe gives
  the edition's answer at `61e2dc4d` but p9 (a field initialiser's eval of `var arguments`), unmoved since the base and
  recorded for window 2 under reading (d). The table is in JSD-0088's addition of the same day.
- **The two count rows** (reading (e)): rows 675 and 677 of `--checks` change only in their counts, by the one opcode
  added, and stay `ok`; the run-alone list is unchanged. The retained js-10-004 `publish-and-run.log` is not edited and
  stays a dated snapshot.
- **The predeclared list (PR-20)** gains one entry, written after the fifth stage's development comparison was seen and
  before any run of any part of the rule: `--checks` rows 675 ("the baseline partition table is the
  predicates") and 677 ("every opcode is classified for the baseline partition"), each changed only in its counts by
  the one opcode `61e2dc4d` adds, both `ok`, as the owner's answer 34 allows and reading (e) reads it. Nothing else is added:
  neither commit moves an input of the parse corpus or a vector, and `f5692f2c`'s seven added `--checks` rows are outside
  part H's population, which is the rows as the base holds them.

*(Noted 2026-12-01, after review, on the branch `vm-w1-2026-11-29` with the code commit `5979c08f` and the records commit
that carries this note, before the branch merges and before any run of any part of the rule for window 1; the notes above
are left as written, and where this note corrects one it quotes it.)* **The review of the sixth stage's commits.**

- **The state.** The branch's head is this records commit, on `5979c08f`, on `cd581a06`. `5979c08f` reads the gates of an
  `arguments` binding a block function's evaluation creates once, before a write's right-hand side, and writes the
  binding they select, made again where the right-hand side deleted it; until then a write read them again after the
  right-hand side (the review's probes v01 to v04). It also words the `SetEvalVariable` arm's abort as what it checks,
  corrects the opcode's quotation of the edition, and dates three opcode-table entries. No opcode, no format change, no
  rule file: bytes change only where such a gate stands.
- **What the comparison showed** (scratch, through the gate, one tree at a time; decides nothing). `5979c08f`'s exact
  content: the first build without a warning; the architecture tests failing on the base's 19 names alone; the
  generator changing no file; 756 `--checks --verbose` rows passed, 3 not run on this machine and claimed by nothing,
  which are `61e2dc4d`'s 750 and the six rows `5979c08f` adds; the parse corpus (562,100 keys), B4 and the census
  identical, byte for byte, to `91b861a0`'s, so the comparison against the base is `91b861a0`'s; the vectors identical,
  line for line, to `91b861a0`'s. Of the probes, the review's v01 to v04 and the fix's f01 to f04 and f06 move to the
  edition's answer; none moves away from it; bytecode and native answer alike. JSD-0088's addition of the same day has
  the table, and the two kinds the review found that stay unfixed for window 2 (a loop head's or a declaration's write
  through a `with` object, and a logical assignment to a name, each asking the object a different number of times than
  the edition, as at the base).
- **The predeclared list (PR-20)**: `5979c08f`'s six added `--checks` rows, like `f5692f2c`'s seven, are outside part H's
  population, which is the rows as the base holds them; rows 675 and 677 are, from `5979c08f` on, lines 701 and 703 of
  the verbose output, their text unchanged since `61e2dc4d`. Nothing is added to the list.
- **Corrections of the note above** (dated 2026-12-01, after review; the note is left as written):
  - It says "Each commit's draft and then its exact content: the first build without a warning; the architecture tests
    failing on the base's 19 names alone; the generator changing no file; 750 `--checks --verbose` rows passed".
    The drafts (the code before the generator filled its fingerprints) built without a warning and gave the same parse
    corpus, census, B4, vectors and `--checks` rows as the exact contents; their architecture tests failed on more names
    than the base's 19 (25 at `f5692f2c`'s draft, 26 at `61e2dc4d`'s, the generator's assurance and review-record tests
    among them) and the generator changed 5 and 16 files there, because a draft carries no generator output. The
    architecture-test and generator results belong to each commit's exact content alone, as the code commits' own
    messages say.
  - It says each commit's "exact content, file for file" was run. The run trees are a `git archive` of the commit
    without `docs/evidence/` but its `sjl-13-001/inputs/`, as every stage's runs since the first; apart from that they
    are the commit's files, byte for byte.
  - It says `f5692f2c` makes "a `with` object ... asked once". It is asked once by the search, and once more by the
    read, write or call that an object record answers, as JSD-0088's addition says.
  - *The PR-20 entry's time.* The entry says it was "written after the fifth stage's development comparison was seen
    and before any run of any part of the rule". It was also written after the sixth stage's own development and
    exact-content comparisons were seen: `f5692f2c`'s exact-content run took its `--checks` at 2026-12-01T12:11:51Z and
    ended at 12:31:01Z, `61e2dc4d`'s took its `--checks` at 13:06:58Z, showing the two rows' new counts, and ended at
    13:26:56Z, and the records commit `cd581a06` is of 13:29:09Z. The sixth stage's brief asked for no PR-20 change, so
    the entry is that stage's own decision; the alternative not taken was to leave PR-20 as it is and let part H read
    rows 675 and 677 under the owner's answer 34 directly. The entry widens no class.

*(Noted 2026-12-01, last, on the branch `vm-w1-2026-11-29` with the records commit that carries this note, after the
rehearsal's runs were seen and before any judged run of any part of the rule for window 1; the notes above are left as
written.)* **The rehearsal is taken, and the owner has answered what it raised.**

- **The state.** The branch's head is this records commit, on `e995ee00`; the branch's code is complete. The rehearsal
  was taken on 2026-12-01 in scratch, from clean archives of `61a9c37f` and `e995ee00`, against a list of the
  differences expected written and hashed before any run. It is no run of the rule ("A run at any other commit ... is
  not a run of this rule and decides nothing."): window 1's base still does not exist, the State paragraph's "No run of
  the rule has been taken" still holds, and nothing here is met or accepted.
- **What it showed.** Every difference fell in that list but the counts two passing `--checks` rows print; no part G
  twin or part J workload moved for a class F row, so question Q-W1-5 was not asked. Two failures that did not repeat,
  and a records item on reading PR-26, were seen apart.
- **The owner's answers 35a to 35d**, asked after the rehearsal's runs were seen and before any judged run, each quoted
  whole in JSD-0088's cut-over record with the options not taken, beside the session's readings (h) and (i): 35a,
  "Admit as class P", the dated reading PR-35a, recorded there with both rows' decodes; 35b, "Keep all three", the
  predeclared list kept as hashed, with a note there naming each entry's source; 35c, "Rerun once, then ask", which
  binds the judged runs' scripts (a failing build kept, rerun once on the same binaries, and the owner asked before
  judgement); 35d, "Note in this bundle", a records item of window 1's evidence records. No rule file is touched or
  added: none of the four adds a class or a row.
- **The predeclared list (PR-20)** is not edited. Beside it and the rule's three revisions of 2026-11-30, the judged runs
  admit the entries JSD-0088's addition of the same day names with their sources: the fuel figures passing rows print,
  T052882 and T052982, the bytecode form's split of an exhausted allowance, and reading PR-35a.
- **Next.** The review of the whole branch from `61a9c37f`, its fixes, and the pre-merge check; then the branch is
  pushed and its merge proposed, under the hold of reading PR-7.

*(Noted 2026-12-02, after review of the whole branch from `61a9c37f`, on the branch `vm-w1-2026-11-29`, before any judged
run of any part of the rule for window 1; each item is added by the records commit after review that carries it, and
the notes above are left as written.)* **What the review of the whole branch found in the records.**

- **`a6b8ba06` stays on the branch.** The note of 2026-11-30, after review of the branch at `a6b8ba06`, says "Whether it
  stays on the branch while the facts question is open, or is set aside until it is answered, is the owner's to decide;
  it stays until then." The session decided it that day, under the owner's direction of 2026-10-18, beside the owner's
  answers 30 and 31: `a6b8ba06` stays, since its moves are MR2's byte-only move alone. Not taken: setting it aside until
  the owner's answer 30 was given. JSD-0088's cut-over record quotes the reading with its alternative in its addition of
  2026-12-02; the note of 2026-11-30 is left as written.
- **The note of 2026-12-01 on the rehearsal and answers 35a to 35d, corrected**; it is left as written, and JSD-0088's
  addition of 2026-12-02 gives each correction whole.
  - *"Before any run".* Row PR-26 above says which of V029 and V030 window 1 corrects "is recorded in SJL-15.3's
    cut-over record before any run", and the note of 2026-11-30 on the development comparisons says those cases "are
    owed to the rehearsal, before any run". Under the owner's answer 35d the note on them is filed at W1-9, after the
    judged runs. The rehearsal found no move for either case, and its list of expected differences, hashed before any
    run, already read that as window 1 not correcting it; so no row AB1 input is listed for them, and PR-26's "a case it
    cannot correct moves no byte" is what the judged runs check. Answer 35d's second half, "Broiler.JS's correspondence
    row is corrected at its next records change", is Broiler.JS's.
  - *Which list.* The note's words on answer 35b, "the predeclared list kept as hashed", mean the rehearsal's list of
    expected differences (`rehearsal/predeclared.md`, hashed before any run); PR-20 is this README's, and is not edited.
  - *What the judged runs admit.* "Beside it and the rule's three revisions of 2026-11-30, the judged runs admit the
    entries JSD-0088's addition of the same day names with their sources" is read: beside PR-20, the rule as R0 and its
    revisions give it, and the plan's noise kinds (part A's C4 kinds (a), (b), (c') and (e), from the rule; the native
    form's exhausted variants, from the ledger), the judged runs admit the four entries that addition names. The
    bytecode form's split is named so by the rehearsal's list; its source is pin-13's README, paragraph "The exhausted
    variants".
  - *The date.* The note is dated 2026-12-01; the records commit that carries it is of 2026-12-02, 00:01:49 UTC.
- **Stale comments, for window 2.** Summaries in `JsAdmissionWalk.cs` still describe the binder, the walk's
  top-level-await answer and its function depth, which `53eaf9b1` deleted, and `BinderChecks.cs`'s dated remark says
  "three Annex B rows are added" where the branch adds 32. Changing them is a code change after the rehearsal, which
  would void its head side; they are recorded in JSD-0088's addition of 2026-12-02, with their lines, for SJL-15.4.
- **Two commits whose own trees fail two assurance tests.** The pre-merge check built every commit from `61a9c37f` from
  its own archive. `9b0e61e5` and `04458cc5` each fail, beyond the base's names, two architecture tests that compare
  the generated files with the generator's output (`J5_Every_Generated_Artefact_Is_What_The_Generator_Would_Write` and
  `The_Generated_Artefacts_Are_Written_In_Write_Mode_And_Asserted_Otherwise`): `HUMAN_REVIEW.md` quotes the criterion
  `9b0e61e5` restates, and `a3ad801d` commits the regenerated line. The session's reading (j), recorded with its
  alternative in JSD-0088's addition of 2026-12-02, keeps the history as committed, as reading (a) does for the
  warnings of `45631458` to `19896097`.

*(Noted 2026-12-02, later, on the branch `vm-w1-2026-11-29` with the code commit `a894fd54` and the records commit that
carries this note, after the pull request's first CI run was seen and before any judged run of any part of this
bundle's rule for window 1; the notes above are left as written.)* **State: the CI source-fuzz finding is fixed.**
Pull request #240's CI job `quick / slice checks and source fuzz` found that the wide source fuzz's mutant
`export {a as in} from "";` of J000574 made the lowering throw: `DeclareExports` took an empty specifier for no `from`
clause, and with the binder deleted nothing refused the module first (the base refused it with ExportNameNotDeclared,
which the edition does not ask for). `a894fd54` decides an indirect export by the syntax tree, as `export * from ""`
already went; a module that compiled before compiles to the same bytes, and `BinderChecks` gains four rows. Its exact
content, run before the commit, passed the CI fuzz step with no finding on the JIT build and out of the Native AOT
image, and W1-2's head side taken again is identical to W1-2's head but for the four added `--checks` rows and noise
of a kind the rehearsal's list names (native test262 variants exhausting on the wall clock, not fuel). JSD-0088's
addition of 2026-12-02 on the finding gives the cause, the decision with its alternatives, the probe table and the
comparison, and records for SJL-15.4 what was not changed (the empty specifier is never handed to the host). Nothing
here is met or accepted; the judged runs come after the merge, as before.

*(Noted 2026-12-02, later still, on the branch `vm-w1-2026-11-29` with the records commit that carries this note, after
review of `a894fd54` and `c3f6a164` and before any judged run of any part of this bundle's rule for window 1; the notes
above are left as written.)* **State: the fuzz fix moves modules that compiled before; the move is the owner's.** The
note above reads "a module that compiled before compiles to the same bytes". That holds for every input of the parse
corpus, the census, the vectors and test262, none of which has the shape, but not for a module outside them with an
`export {x} from ""` whose `x` is declared or imported: at the base and at `0a8a23a3` it compiled as a local export, or
as a re-export through the import, and ran; at `a894fd54` it is an indirect export from `""`, the edition's answer, and
its load fails. The stage's brief left such a move to the owner, so whether it is accepted, or a further code commit
keeps those bytes and the base's answer, is brought to the owner before the push; nothing here accepts it. The note
above's "the empty specifier is never handed to the host" also leaves out that a json-typed import from `""` is handed
to it, and `export {} from ""` still runs where the edition fails its load. JSD-0088 gains a further dated addition,
after the one on the finding, with the probes of these shapes at `61a9c37f`, `0a8a23a3` and `a894fd54`, the
smallest changes and what each would move, and the corrections of its wording. Nothing here is met or accepted.

*(Noted 2026-12-02, after the owner's answers 36a and 36b, on the branch `vm-w1-2026-11-29` with the records commit
`d3e4600c` and, after a review the same day and before the push, the records commit that follows it, which narrows the
second item of answer 36b to the shapes the probes show; written after the rehearsal's runs, the pull request's first
CI run and the fix stage's probes were seen and before any judged run of any part of this bundle's rule for window 1;
the notes above are left as written.)*
**State: the owner's answers 36a and 36b are recorded; the branch is ready for the push.** The note above reads
"whether it is accepted, or a further code commit keeps those bytes and the base's answer, is brought to the owner
before the push; nothing here accepts it". The owner answered on 2026-12-02. Answer 36a, "Keep a894fd54": `a894fd54`
stays as committed, and the move of a module with an `export {x} from ""` whose `x` is declared or imported, from
running to a load that fails, the edition's answer, is admitted by the owner's answer, not by a class or row of the
rule; no corpus input, census entry, vector or test262 test has the shape, so it is recorded for W1-9's judgement.
Answer 36b, "Record for SJL-15.4": `export {} from ""` still running, and a load from `""` failing at the verifier
rather than at the host for a re-export from `""` and for an import from `""` with no attribute clause (a json-typed
import from `""` reaches the host, and one with an unsupported attribute is refused with 2405 when it compiles, at the
base as now), stay as they are in window 1, neither a regression from the base, and go on the SJL-15.4 list.
JSD-0088's addition on the two answers quotes both, with the options not taken. No rule file is touched or added, and
no source file changes. What follows: the session pushes the branch to the pull request and watches CI on #240, and
W1-4, the merge after CI, comes next; the hold stays on. Nothing here is declared met.

## Window 1's evidence and its per-part readings (2026-12-03, W1-9)

*(Noted 2026-12-03, on the branch `sjl-15-001-w1-evidence` from the window-1 after commit, after every judged run of
window 1 was taken and seen; the notes above are left as written.)* The State paragraph's sentences "Nothing here is a
verdict, and no run of the rule has been taken." and "A collector joins this bundle when there is a run to take." no
longer hold for window 1: window 1's base and after commit exist, its judged runs are taken and retained here, and this
section reads them part by part. It now reads: window 1's runs are taken and read below, per part, on the retained runs
of window 1 and limited to them; window 2's are not taken; nothing is accepted. The note of 2026-11-30, "Window 1 is
built, and its runs are not taken", holds until this note.

### What this bundle now holds for window 1

| Folder | What it holds | Taken by |
|---|---|---|
| [`base/`](base/) | the judged run at the base `61a9c37f` (W1-6R): build, parse corpus run 1, both census outputs, `--checks --verbose`, part D's rule run, the vectors, both fuzz sessions, the fuel-parity bisect (`base/fuel-parity.log`), arm B's binary lists; `bytes-run/`, the base's differing artifacts' bytes from a clean archive of the base with arm B's binaries | locked runs of 2026-12-02 |
| [`after/`](after/) | the judged run at the after commit `7661ae1e` (W1-7R): runs 1 to 3 and census, identity against `base/`'s run 1 and its by-design rerun, determinism, the after side's differing artifacts' bytes, `--checks`, part D, the vectors, the fuzz sessions, the twins, part I's publication and closures, and part J's outputs where its run wrote them | locked runs of 2026-12-02 |
| [`measurement/`](measurement/) | part J's measurement (R0:289), a copy of the collector's outputs with its run's log, machine records and inputs | the part J run of 2026-12-02 |
| [`base/hosted/`](base/hosted/), [`after/hosted/`](after/hosted/) | part A's hosted runs as downloaded (runs 46869223939 and 46870807363), each zip with GitHub's digest, `run.json`, its members extracted and `imported.txt` | W1-5 and the import of 2026-12-03 |
| [`after/parta-comparisons/`](after/parta-comparisons/) | both same-form comparisons and the hosted machines' record (PR-4) | 2026-12-03 |
| [`after/parta-rerun/`](after/parta-rerun/) | part A's C4 (c') re-runs alone at both commits on the local machine, and the first-diagnostic data of the five rows the comparisons leave unclassified | locked runs of 2026-12-03 |
| [`controls/`](controls/) | the controls of window 1: part B's planted report, K1, part D's `JsBinder` control, part E's mutated vector, part F's planted throw | locked runs of 2026-12-03 |
| [`first-takings/`](first-takings/) | the first takings of the base and after runs, whole, records only (answer 37a); W1-9 added one file, the I7 record beside its part I closures (below) | locked runs of 2026-12-02 |
| [`stages/`](stages/) | each stage's notes, predeclared files, scripts, gate records and corrections (the verifiers' own re-runs stay outside) | the stages |
| [`after/judgement/`](after/judgement/) | what W1-9 read and wrote to judge: the git reads, part A's tables and ED listing, part B's listing with its decoded differences, part D's, H's and J's reads, the hash-list check | 2026-12-03 |

Each folder that a run wrote keeps its own hash lists; `after/judgement/import/hash-lists.txt` checks every
`hashes.txt` and the base's and after's `hashes-post.txt`, and every failing entry has a recorded exception: an archive
split for size, checked by reassembly; a `status.txt` a later step appended to (W1-7R's, part J's notes; W1-8b's two,
written before their last line); and the import's own list, whose paths read from the import's folder.
`manifest.json` lists every file once with its SHA-256.

*(Added 2026-12-03, at W1-9 after review; the paragraph above is left as written.)*
- **The check above was taken at `7ca0a4e6`**, before `after/judgement/hashes.txt` existed. The check at the head the
  branch was pushed at before review, `5f0349aa`, is retained as
  [`import/hash-lists-5f0349aa.txt`](after/judgement/import/hash-lists-5f0349aa.txt) and
  [`import/manifest-check-5f0349aa.txt`](after/judgement/import/manifest-check-5f0349aa.txt), with the scripts that
  ran it (`after/judgement/scripts/headchecks-final.sh.txt`, `manifest-check.py.txt`). A commit cannot hold the check
  of itself: the check at the final head, by `headchecks-final-2.sh` and `hashcheck-2.py` (retained beside them), is
  kept in the session's notes and reported with the pull request.
- **Other retained lists that fail as they stand**, each failure recorded by the stage that wrote it, the list kept as
  written: the first takings' `after/hashes-hand.txt` (its entries for `compare/bytes.sha256`, `compare/bytes.txt`,
  `disk.txt` and `failures.txt`, to which the fix stage appended dated notes, and the two split archives),
  `base/hashes-inrun.txt` (its `gate/gate.log` and `gate/w16-base.machine.txt`) and `after/compare/bytes.sha256` (the
  raced partial archive, deleted, and the split archives), recorded in `stages/w1-6-w1-7-first/notes.txt` (F2, F5) and
  `stages/w1-6r-w1-7r/move-check.txt`; `stages/w1-6r-w1-7r/hashes-post.txt`, superseded by `hashes-post-2.txt`, which
  passes and hashes it (`stages/w1-6r-w1-7r/hash-check-2.txt`); and `after/judgement/partb/decode-archives.sha256`,
  which names the two archives split for size, checked by reassembly. `hashcheck-2.py` checks each of these lists and
  takes a `status.txt` exception only where the listed digest is that of a line-prefix of the file as it stands.
- **The I7 record beside part I's closures** (the addendum's item 3), `after/publication/closures/admitted-packages.json`,
  was also written by W1-9 into the first takings' copy, `first-takings/after/publication/closures/`, the same file
  from the same union of per-root records ([`import/i7-union.txt`](after/judgement/import/i7-union.txt)); no run wrote
  either. Both are hashed in [`import/i7-records.sha256`](after/judgement/import/i7-records.sha256), whose paths read
  from this bundle's folder; nothing the runs wrote is changed. The addendum's `logs/i7-union.txt` is that file.
- **Control D's three empty folders** (`controls/d/rule-messages`, `rule-messages-rerun` and `rule-messages-reverted`),
  empty in the run's folder, are not in this bundle: git stores no empty folder. `controls/d/hashes.txt` names no file
  under them.

**The archives split for size.** GitHub refuses a file over 100 MB. Each bytes archive the runs wrote (the base's and
the after's differing artifacts, about 211 MB each, and the first takings' two copies, byte-identical to them) is
split byte-exact into parts of 45 MB (`split -b 45M -d -a 2`) beside a `<name>.split.txt` that gives the whole
archive's digest, the split command and the reassembly check (`cat <name>.part-* | sha256sum` prints the digest the
run recorded), and a `<name>.parts.sha256`. The archive itself is not committed; the hash lists that name it are
checked by reassembly. No file of the bundle is over 50 MB.

### The readings W1-9 took

Written and hashed before any part was judged (`stages/w1-9-judgement/readings.md`), each the session's under the owner's
direction of 2026-10-18 with its alternative, and the owner's rulings and earlier readings cited, not taken again
(PR-1, PR-2, PR-14; answers 35a to 38d; PR-12, PR-12a, PR-27a, PR-MR2a, PR-NE1; W1-8b's predeclared readings). The
ones a verdict below rests on, every one the session's, each for the owner to confirm or overturn *(the rows from A4
on added 2026-12-03, at W1-9 after review; the lead-in read "The ones a verdict below rests on:" and the table stopped
at I-layout; every row is a reading of `readings.md` as hashed, none new)*:

| # | Reading | Taken | Not taken |
|---|---|---|---|
| A1 | Part A's completeness | read from the imported artifacts: every shard log, the run log's exit code, the merged report's retention and coverage, one distinct binaries list, and no variant in one report only | the workflow run's conclusion alone |
| A2 | Class ED's "the pinned edition's text" | the archived edition the profile pins, `src/Broiler.VM.Profile.JavaScript/docs/specification/`, by line | an edition from outside the repository |
| A3 | C1's and ED's "for the reason of" | each row's verdict and error at both commits in both forms, and the change in the after diff that moves it | classing a row by its file name alone |
| B1 | Part B's listing | every identity line given its class and row by the bundle's own by-row lists and, for class P, the function-facts attribution the development checks used, retained as a reading aid | a listing by class counts alone |
| B2 | "The decoded difference (the instructions and records that move)" | every artifact line decoded per code unit from both commits' retained bytes by a reading aid built behind the gate, listing each unit whose row or instructions move | the facts attribution alone, which names no instruction and would read the rule's words narrower |
| B3 | A line whose decode does not show its class's move | examined by hand; if still unexplained, a difference in no class, and part B stops for the owner | taking the attribution's word for it |
| E1 | A vector "match (divergence no longer holds)" after, "classified-divergence" at the base | class C1's "classified-divergence at the base and match after", its divergence line for the next corpus revision to retire (R0:221) | a verdict other than match, under which part E would read NOT MET on the move R0:221 provides for |
| G1 | Part G's twins | each twin's verdict at each ceiling and its answer, from both fuel-parity logs | the A/A hash comparison read into part G (PR-27a's alternative) |
| H1 | Part H's rows | the six suites' rows as the base holds them, paired by name, the renamed rows by the note of 2026-11-30 after review; a row "not run on this machine and claimed by nothing" is not a failure, as bundle `sjl-13-002` read it | counting the rows the branch added |
| J1 | Part J | read against its MET line on the retained runs of window 1; a reading of D against N says nothing about speed (PR-14) | a speed claim |
| I-layout | The import | the runs' folders copied unchanged; part J's outputs kept where the run wrote them and copied to `measurement/`; the first takings whole | moving part J's files (their hash lists would fail by path); only the first takings' hash lists |
| A4 | Part A's configuration | the hosted SDK and images read as configured (PR-4, as bundle `sjl-13-002`'s reading 3) | none stated in `readings.md` |
| B5 | Part B's arms | the base report as control and the after as candidate, as identity ran; identity's rerun is answer 37b's | none stated in `readings.md` |
| S1 | Part S at window 1 | identity's B4 lines and the two census pairs byte for byte; the `--checks` rows over `SliceSourcePrograms` "as the window-2 base holds them" not read now (PR-2) | none stated in `readings.md` |
| C1 | Part C's controls and rows | K1 alone at window 1, K2 window 2's (PR-1); both rows read from W1-6R's and W1-7R's `checks.txt` | none stated in `readings.md` |
| C2 | Part C's "one hash in all four compilations" | read from W1-7R's `compare/determinism-runs-1-2-3.tsv`, run 1 the population (B1 and B3) | none stated in `readings.md` |
| D1 | Part D's "every test of the rules named passes" | read from W1-7R's architecture test run, every test passing, the named rules among them; the base's run read, not judged | none stated in `readings.md` |
| D2 | Part D's deletion list | JSD-0088's window-1 deletion list with the cut-over record's, read against the files `git diff --name-status 61a9c37f 7661ae1e` deletes from the compiler assembly | none stated in `readings.md` |
| H2 | Part H's test262 files | read from part A's comparison (R0:256), their changed variants in part A's classes | none stated in `readings.md` |
| I1 | Part I's roots | "every JavaScript root this machine can publish" read as the roots W1-7R published (`identity.txt`), Android under EX-126 (JSD-0088's decision D-roots); I3 read from the closures listed | none stated in `readings.md` |
| I-split | The archives over GitHub's limit | split byte-exact, checked by reassembly against the run's digest | re-packing per sub-population, which changes the bytes the runs recorded |
| I-blobs | The import's bytes | every imported file checked after `git add` to be stored byte for byte | trusting `.gitattributes`' normalisation to leave the bytes alone |
| I-check | The final head's check | a whole `git archive` if free disk meets 8192 MiB plus the tree, otherwise the archive without the split parts; at the check the floor was met instead by removing the evidence worktree's checked-out files for the run and restoring them from HEAD after it, which `readings.md` does not name | waiting for disk no stage may free |

The readings `readings.md` lists as cited (PR-1, PR-2, PR-14, PR-3, PR-5, PR-31, answers 35a to 38d, the README's PR
readings and W1-8b's) are not taken again here.

Four readings were found after a part's data was seen (`stages/w1-9-judgement/readings-addendum-2026-12-03.md`), none
moving a verdict: (1) the judged runs record no twin's artifact hash, so part G lists none, and its verdict reads
verdicts and answers alone; (2) seventeen class P lines by row (inputs T029213 and J000698) move only in a nested
arrow's `ResolveName` search bound, which `JsOpcode.cs` documents as "the number of records between the reference and the
binding it resolved to": the arrow's search no longer asks the outer function's record, the kind their row names; (3)
`admitted-packages.json` beside part I's closures, written by the tree's own `eng/admitted_packages.py` over the union of
the run's per-root records, so rule I7's test reads them; (4) none of part A's changed variants is a class P input.

### The commits, and the conditions the rule's header sets

[`after/judgement/commits/commit-conditions.txt`](after/judgement/commits/commit-conditions.txt), git reads alone, taken
on this branch; every condition holds on them, so no part is void.

| Commit | Condition (R0:85-118, as the rule's revisions read it) | The git read, and what it shows |
|---|---|---|
| Rule commit R5 `8b4e7d62` (Broiler-Platform/Broiler.VM#235) | carries the five files; "a later bundle shows this file unchanged" (R0:306-307, PR-16) | `git rev-parse <commit>:docs/evidence/sjl-15-001/decision-rule-area.md` is `2ddc5203f61bf0a470e51f53fc7917990c1f3f26` at R5, at the base, at the after commit and at `7ca0a4e6`, the evidence head when the read was taken (`commit-conditions.txt`'s first line); `git diff --stat 7661ae1e HEAD -- 'docs/evidence/sjl-15-001/decision-rule-area*.md'` is empty there *(the evidence head named 2026-12-03, at W1-9 after review; read "at this branch's head")*; read again at `5f0349aa` after review, the same ([`commit-conditions-2.txt`](after/judgement/commits/commit-conditions-2.txt)), and `manifest.json`'s `rule-files` give the same blobs at the commit it describes |
| Tools commit T `0ef50e22` (#237) | descends from the rule commit; its diff names only the paths the second condition allows (R16, R28); an ancestor of the base | `git merge-base --is-ancestor 8b4e7d62 0ef50e22`: yes; `git diff --name-only 0ef50e22^1 0ef50e22`: the slice compiler's folder, `docs/`, `eng/compare-parse-corpus.py`, `SliceSourceCompiler.cs`, the profile's API baseline and the assurance artefacts, as the note "Its three conditions" above read it; ancestor of the base: yes |
| Pin commit `61a9c37f` (#239) | admits preview.13, moves the vectors pin to revision 44, changes no product source but the four kinds; an ancestor of the base | it is the base itself; `git diff --name-only 61a9c37f^1 61a9c37f` as the pin's records read it (`pin-13/`); `src/tests/vectors/pins/vectors.pin` at the base names revision 44 |
| `467ad7c3` | bundle `sjl-13-002`'s after commit, an ancestor of the base | `git merge-base --is-ancestor 467ad7c3 61a9c37f`: yes |
| Base `61a9c37fd0369d14ee30bb95bc5633cc365f01de` | the after commit's first parent; descends from R5, T, the pin commit and `467ad7c3` | `git rev-parse 7661ae1e^1` is `61a9c37f`; each `git merge-base --is-ancestor`: yes |
| After commit `7661ae1e6af332e4c722496b685d379f3adb5930` (#240) | the one merge that lands SJL-15.3; the only first-parent commit carrying the window | parents `61a9c37f` and `c00a4edb`, a true merge; `git rev-list --first-parent 61a9c37f..7661ae1e` is `7661ae1e` alone, so the rule's provision for more than one merge does not apply |
| SJL-11.4's window (R0:111-112) | neither commit lies inside it | no remote ref holds `regexp-duplicate-named-groups` in a `SuiteFeatures.cs` (`git grep` over every remote ref of the clone, matches alone listed), and no admission commit exists; read again after review behind a `git fetch` of 2026-12-03T08:59:44Z, over 86 remote refs, none matching ([`commit-conditions-2.txt`](after/judgement/commits/commit-conditions-2.txt)) *(the fetch, its time and the refs' number added 2026-12-03, at W1-9 after review; read "(`git grep` over every remote ref, after `git fetch`)", the first read's script fetching nothing and listing matches alone)* |
| Part A's runs | dispatched at the base and the after commit, the workflow and driver at the dispatched ref the base's | each `run.txt` names its tested commit and the dispatched ref, `refs/heads/main` at `7661ae1e`; `.github/workflows/test262-evidence.yml` is `740a70f8…` and `eng/test262-evidence.py` `55f71ee3…` at the base and at the after commit |
| Parts B to J | taken locally from a clean `git archive` of each commit, docs included, after the merge (PR-5) | each run's `archive.txt`; the first takings broke R0:80-81 and were retaken (the history below) |
| The default branch | nothing else merges until this evidence merges (PR-7) | `origin/main` read `7661ae1e` at every read of W1-9 *(2026-12-03, at W1-9 after review; this cell, written before the first push, read "at every read of W1-9, before each push"; the read before that push is not retained, the read after it is, in the session's notes)*; each read before a later push is kept in the session's notes with its time |

### The readings, part by part

**Each part decides alone, on the rule as its seven dated revisions read it.** Parts E and G are judged at window 1
alone, their populations and configurations naming window 1 only (R0:217-218, :245-247). Parts A, B, C, D, F, H, I and J
are read "MET on the retained runs of window 1, limited to them", and each one's verdict waits for window 2's runs
(PR-1). Part S is read on B4 and the census only; its control and its `SliceSourcePrograms` rows wait for window 2
(PR-2). No test262 suite total is quoted.

| Part | Reading | What it reads |
|---|---|---|
| A, test262 in both forms | **read MET on the retained runs of window 1, limited to them**; its verdict waits for window 2 | [`after/judgement/parta/`](after/judgement/parta/); `base/hosted/`, `after/hosted/`, `after/parta-comparisons/`, `after/parta-rerun/` |
| B, artifact identity | **read MET on the retained runs of window 1, limited to them** | `after/compare/identity-base-after.txt`; [`after/judgement/partb/`](after/judgement/partb/); `controls/b/` |
| S, the slice corpus | **read on B4 and the census: no difference**; its control and `SliceSourcePrograms` rows wait for window 2 | identity's B4 count and both census pairs |
| C, determinism | **read MET on the retained runs of window 1, limited to them** | `after/compare/determinism-runs-1-2-3.tsv`; `base/checks.txt`, `after/checks.txt`; `controls/k1/` |
| D, the front end's rules | **read MET on the retained runs of window 1, limited to them** | `after/rules/`; [`after/judgement/partd/`](after/judgement/partd/partd-reads.txt); `controls/d/`; the base, read: `base/rules/` |
| E, the `semantics` vectors | **MET** | `base/vectors.tsv.gz`, `after/vectors.tsv.gz`; `controls/e/` |
| F, source fuzzing | **read MET on the retained runs of window 1, limited to them** | `after/fuzz/`; `controls/f/`; the base, read: `base/fuzz/` |
| G, the fuel-parity twins | **MET** | `base/fuel-parity.log`, `after/fuel-parity.log`, `*/twins/attempts.log` |
| H, the closure-sensitive suites | **read MET on the retained runs of window 1, limited to them** | [`after/judgement/parth/rows.txt`](after/judgement/parth/rows.txt); part A's comparisons |
| I, publication in three modes | **read MET on the retained runs of window 1, limited to them** | `after/publication/` |
| J, the measurement | **read MET on the retained runs of window 1, limited to them; no speed claim** | [`measurement/`](measurement/); [`after/judgement/partj/`](after/judgement/partj/note.txt) |

#### Part A: read MET on the retained runs of window 1, limited to them

"MET if and only if all four runs of each window are complete, and every changed verdict of either pair is in C1, ED or
C4 and is listed." (`decision-rule-area.md:134` as `decision-rule-area-revised-2026-11-23.md:95-97` gives it; R0's "every other difference"
line as R23 reads it, "a verdict that moves from pass to fail outside class ED among them", :93-94.)
- **All four runs of window 1 are complete** ([`completeness.txt`](after/judgement/parta/completeness.txt), reading A1):
  in each form at each commit every shard log of the partition is present, the run log's exit code is 1 in the
  bytecode form and 4 in the native form, both of which completeness admits, the merged report is retainable and whole,
  and the binaries log holds one distinct list; each comparison ignored no variant present in one report only.
- **The configuration**: the base run tested `61a9c37f` and the after run `7661ae1e`, each dispatched from the default
  branch at the after commit with `forms both`, the workflow and the driver the base's blobs; every runner and the
  merging job report .NET SDK 11.0.100 on the images `imported.txt` and `pr4.txt` record, read as configured (A4, as
  bundle `sjl-13-002`'s reading 3).
- **Every changed verdict is listed with its class** ([`changed-verdicts.tsv`](after/judgement/parta/changed-verdicts.tsv)),
  through `eng/compare-test262-forms.py` (blob `48e3091a` at both commits) over the pinned suite:
  - **C4 (c')**, one row of the bytecode pair and six of the native pair, each a wall-clock exhaustion on one side; each
    re-run alone at both commits on the local machine (`after/parta-rerun/cprime-reruns.tsv`) gives one verdict and one
    exhausted dimension at both, Exhausted on fuel or on `NestedLoadFanOut`, never on the wall clock: the re-runs agree,
    which (c') admits (W1-8b's predeclared reading of "agree"), so no row is owed (e).
  - **C1, the dynamic function's goals (H18)**: `staging/sm/Function/invalid-parameter-list.js` [sloppy] and [strict],
    both forms, Failed to Passed. The variant asserts `new Function(...)` throws a SyntaxError for parameter texts that
    close the parameter list or open a comment the body closes; the base assembled `(function anonymous(` around both
    texts and compiled it whole, so no SyntaxError was thrown; after, the parameters and the body are each checked under
    their own goal from the request mark `FunctionRequestMark` (`JsCompiler.cs:705-716`, `JsFrontend.cs:236-262` at the
    after commit), and the variant passes. A move from fail to pass for row H18's reason, listed with its row.
  - **ED (i), row AB1**: `annexB/language/function-code/block-decl-func-skip-arguments.js` [sloppy], both forms, Passed
    to Failed, the file class ED (i) names. The assertion the variant makes and the pinned edition's text it contradicts
    are in [`ed-listing.txt`](after/judgement/parta/ed-listing.txt): the variant asserts that after the block
    `arguments` is still the arguments object, quoting an earlier edition's "Append "arguments" to parameterNames";
    the pinned edition adds `arguments` to _parameterBindings_ (:13822 of the archived edition) and skips only the var
    binding's creation for it (:13864), so after the block `arguments` is the function, which the lowering now gives by
    reading the model's alias decision.
  - **ED (ii), row AB1**: `staging/sm/lexical-environment/block-scoped-functions-annex-b-arguments.js` and
    `staging/sm/regress/regress-602621.js` [sloppy], both forms, Failed to Passed; each asserts the pinned edition's
    answer, the block function named `arguments` after the block, which the base's `ScanAnnexB` declined and the
    model's alias decision gives. No variant moves from pass to fail under ED (ii).
- No C2, C3 or C5 row, and no unclassified row. The window-1 half of part A meets its MET line; the part's verdict
  waits for window 2's four runs.

#### Part B: read MET on the retained runs of window 1, limited to them

"MET if and only if both runs of each window are complete, the control is reported as stated, and every difference is
in the class its window admits and is listed." (`decision-rule-area.md:156`, unchanged in words by the revisions; its
classes as R23 change 4, R30 changes 1 to 3, R30b changes 1 to 3 and R30c changes 1 and 2 give them.)
- **Both runs are complete**: identity reports every compilation the manifest owes at both commits under the manifest's
  digest, the same blob `2419aa2a` at both, with none incomplete, and each run of W1-6R and W1-7R exits 0. The
  configuration holds: the slice compiler's `--parse-corpus` mode and `eng/compare-parse-corpus.py` are the tools
  commit's blobs at the base and the after commit (`commit-conditions.txt`).
- **Every difference is in a class window 1 admits, and is listed** ([`listing.tsv.gz`](after/judgement/partb/listing.tsv.gz),
  readings B1 to B3): the outcome moves are class F's row EA0005 (its seven inputs accepted at the base and refused
  after, answer 25) and row EA0005's reach (its nine inputs refused at the base and accepted after, answer 31); the
  diagnostic moves are class F's rows EA0005 (its place and its count), EE0054's place and EE0170's place, and class
  S7, each for the inputs its row lists; the artifact moves of inputs accepted at both commits are class P (its kinds in
  either direction, and its ten inputs by row) and class F's rows AB1 and MR2's byte-only move. Row NE1 moves no input
  of the corpus; B4 and B5 have no difference; the census pairs are identical byte for byte.
- **The fields class F's rows name, by row** *(added 2026-12-03, at W1-9 after review)*
  ([`partb/by-row-2026-12-03.txt`](after/judgement/partb/by-row-2026-12-03.txt), beside the listing, which is left as
  written): row AB1's "the function's place" (R23 change 4), for each of its lines, the function whose unit gains the
  alias store and the block function named `arguments` it encloses, by line and column (T000754: the functions at 27:2,
  38:2 and 49:2, enclosing those at 31:5, 42:5 and 53:5; T053164: 13:2, enclosing 15:5; T053366: 13:1, enclosing 16:9);
  and "the specification step" each of the other rows' clauses names, constant for every line of its row: row EA0005's
  outcome, place and count, PerformEval step 11.h, read with step 10.b.vi (R30 change 2, R30b change 2); row EA0005's
  reach, PerformEval steps 10.b.vi and 11.h and ContainsArguments (R30c change 2); row EE0054's place, clause 14.7.5.1
  (R30b change 1); row EE0170's place, clause 16.2.1.1 (R30b change 1). The listing carries each line's row, lists and
  places; with this note every field the clauses name is listed.
- **Two inputs the listing labels P-row** *(added 2026-12-03, at W1-9 after review)*, T052882 and T052982, are not
  among R30c's ten: they are admitted by class P's base FF5 kind (R30 change 1, "a function no longer treated as
  direct-eval contaminated for a mention of eval that is not a direct call"), as JSD-0088's table of 2026-11-30, after
  review, lists them, and answer 35b ("Keep all three") keeps them admitted as the list hashed before the runs names
  them.
- **Each artifact line's decoded difference** ([`decode-check.txt`](after/judgement/partb/decode-check.txt)) shows the
  move its class names: FF4 wider, a unit gaining `PushScope`; FF3 narrower, a unit losing `NewArguments`; FF5
  narrower, a unit losing a name search, or, for seventeen lines of two inputs listed by row, the search bound of a
  nested arrow's `ResolveName` narrowed (the addendum's item 2); row AB1, the unit of each function enclosing a block function
  named `arguments` gaining the alias store (`LoadScoped`, `StoreScoped`), the block function's own unit unchanged, for
  T000754, T053164 and T053366 *(reworded 2026-12-03, at W1-9 after review; read "each block function's unit gaining
  the alias store")*; MR2's byte-only move, the module body unit's
  flags losing `Async` with its code unchanged, for T036135, T036146, T036318, T040870 and T040875 (PR-MR2a's length
  byte in the Functions section). Every unit decode reads both commits' retained bytes
  (`after/judgement/partb/decode.tsv.gz`).
- **The control** (`controls/b/`), a copy of W1-6R's run 1 with one artifact hash changed, one outcome flipped and one
  diagnostic's code changed, is reported as three differences, every one unclassified, as stated; its automatic check
  looked for the wrong text and its rerun overwrote the first run's TSV, which the owner's answer 38a records (below).
- None of part A's changed variants is a class P input, so class P's "verdict in part A unchanged" holds; row AB1's
  three test262 inputs move in part A's class ED, which R23 allows.

#### Part S, at window 1: no difference in B4 or the census

At window 1 sub-population B4 and the census admit no class (R0:153). Identity reports no B4 difference, and both census
outputs are identical byte for byte at the base and the after commit. Part S's control is "a copy of the window-2 base
report" and its `SliceSourcePrograms` rows are "as the window-2 base holds them": both wait for window 2 (PR-2).

#### Part C: read MET on the retained runs of window 1, limited to them

"MET if and only if every accepted input gives one hash, and at window 2 one binding table, in all four compilations,
both rows pass at both commits of each window, and both controls fail as stated and pass after their revert."
(`decision-rule-area.md:198`, unchanged by the revisions.)
- **One hash in all four compilations**: `eng/compare-parse-corpus.py determinism` over W1-7R's runs 1 to 3, run 1 the
  population (B1 and B3 accepted), finds no compilation whose four results are not one accepted hash
  (`after/compare/determinism-runs-1-2-3.tsv`).
- **Both rows pass at both commits**: "the wide lowering is deterministic" and "the wide lowering declares lexical names in
  source order" are `ok` in `base/checks.txt` and `after/checks.txt`.
- **K1** (`controls/k1/`), the lowering reading the global scope's declarations in reverse, makes the source-order row
  fail, and part B's comparison of its build against W1-7R's run 1 reports artifact differences; reverted, the tree's
  file list equals the clean archive's, the reverted build's binaries equal arm A's list, and the row passes (answer
  38d: the revert checked as taken). K2 is window 2's control.

#### Part D: read MET on the retained runs of window 1, limited to them

"MET if and only if every test of the rules named passes at each after commit; every witness they name is refused; N12's
test counts the compiler assembly's files with a comment naming each file the window deleted and added; N16's test holds
the slice manifest on its own path, unrevised; I5 registers every type and member the verdict's deletion list gives the
window that the after commit no longer declares: each type deleted whole by type (JsBinder at window 1, which refuses its
nested types and every member with it; [...]), since none of its members can be declared again without it; every member
deleted from a type the after commit still declares ([...]) whose kind rule I5's reader reads, by member, one row per
distinct name; and the constructors, positional record parameters and enumeration members the reader does not read, and
each check that was lines of a member that stays, named in I5's register paragraph for the window and in the window's
cut-over record, by kind for each type deleted whole and by member or by row for a type that stays, and not registered
[...]; I3's register row names the frontend clause's subject; and every control is refused."
(`decision-rule-area.md:209`, its I5 clause and its last words as `decision-rule-area-revised-2026-11-16.md:152-163` give them; the elisions
are the window-2 types and the precedents the revision names.) At window 1 "every control" is part D's window-1
control; its window-2 controls wait.
- **Every test passes at the after commit** (`after/rules/test-summary.txt`, `failed-tests.txt` empty), after a Release
  build from a clean archive with `BROILER_RULE_MESSAGES` set; the tests of rules N5 to N9, N12, N16, N19, I1 to I7, A2
  and A7 among them, and each test refuses the witness its register row names.
- **N12** counts the compiler assembly's files with dated comments naming the one file window 1 added,
  `JsModelView.cs` ("The count read 58 before"), and the four it deleted, `JsBinder.cs`, `JsBinder.Walks.cs`,
  `JsBinder.EarlyErrors.cs` and `JsCompiler.Walk.cs` ("The count read 59 before"): exactly the files
  `git diff --name-status 61a9c37f 7661ae1e` adds to and deletes from the assembly
  ([`partd-reads.txt`](after/judgement/partd/partd-reads.txt)).
- **N16's test** and the slice manifest's path are unchanged between the base and the after commit.
- **I5** registers, with milestone SJL-15.3, the types deleted whole by type, `JsBinder` and `JsCompiler.Walk`,
  and the members deleted from types that stay, `JsAdmissionWalk.SawTopLevelAwait` and
  `JsTreeFacts.ParenthesisedTarget`, by member, and its register paragraph for window 1 names by kind what its
  reader does not read (`JsBinder`'s constructor and its record structs' positional parameters, `JsFrontend.Parsed`'s
  positional parameter, the admission walk's depth): JSD-0088's deletion list for window 1 and the cut-over record's.
- **I3's register row names the frontend clause's subject**, `Broiler.ECMAScript.Frontend` referenced by the compiler
  alone, with the dated note of 2026-11-30 (PR-28).
- **The control is refused** (`controls/d/`, with `correction.txt`): `JsBinder` declared again with its member
  `AdmitsAnnexB` fails `I5_No_Retired_Member_Is_Declared_Again`; the reverted tree passes. The window-2 controls wait.
- **The base, read and not judged** (`base/rules/`): every test passes, and the rule messages differ from the after
  commit's only in group J's file.

#### Part E: MET

"MET if and only if every vector's verdict after is match or classified-divergence, every change is in C1 and is listed,
and the control is reported." (`decision-rule-area.md:223`, unchanged by the revisions; part E is judged at window 1
alone, its population "at the window-1 base", :217.)
- Every vector at revision 44 gives match or classified-divergence after, none an unclassified difference
  (`after/logs/vectors.out.txt`).
- **Four changes, each C1** (reading E1), from classified-divergence at the base to match after, the runner noting that
  the divergence no longer holds: `semantics/jumps/lb1/0001`, `0002` and `0003` (row LB1, hand-off H20) and
  `semantics/annex-b/ab1/0005` (row AB1). Their divergence lines are for the next corpus revision to retire (R0:221).
- **The control** (`controls/e/`), `semantics/arguments/ee0130/0001`'s expected value changed by `--mutate`, is reported
  as a difference at the base and at the after commit (answer 38c: any value differing from this engine's answer is its
  opposite).

#### Part F: read MET on the retained runs of window 1, limited to them

"MET if and only if no session of either after commit reports a finding and both controls are reported as stated."
(`decision-rule-area.md:237`, unchanged by the revisions; "each session must report a finding under its control",
:236, read by answer 38b.) At window 1 it reads window 1's after commit and window 1's control.
- The wide session and the four slice sessions at the after commit each end "no finding", exit 0, with empty stderr
  and no findings directory (`after/fuzz/`); the base's, read and not judged, report none either.
- **The window-1 control** (`controls/f/`), the lowering throwing on a model fact the wide seeds reach, is reported as
  findings by the wide session, and the reverted build's wide session reports none; the slice sessions under it are
  data (answer 38b). The window-2 control waits.

#### Part G: MET

"MET if and only if every twin, in both forms, gives at the window-1 after commit the verdict it gave at the base at each
ceiling tried, and completes with the base's answer where it completes." (`decision-rule-area.md:247`, unchanged by
the revisions; part G is judged at window 1 alone, :245.) Its admitted classes, as `decision-rule-area-revised-2026-11-30.md`
:103-107 (R30 change 4) give them: "admitted difference classes: none; a twin whose artifact moves by part B's class P,
or by class F's row NE1 or MR2's byte-only move, is listed, and must still give the base's verdict at each ceiling
tried; one that moves by class F's row NE1 or MR2's byte-only move is compared against the after arm's own hash, as
class P's". Each of the ten twins in both forms, at the
base's bisected figure and one less (`base/fuel-parity.log`, `after/fuel-parity.log`), completes at the figure and is
refused with `AllowanceExhausted` on fuel at one less at both commits, and completes after with the base's answer.
*(The next sentence reworded 2026-12-03, at W1-9 after review; it read "The judged runs record no twin's artifact hash,
so no twin is listed as moving (the addendum's item 1); the verdict does not turn on it.")* Whether any twin's artifact
moved is not shown by the judged runs: they record no twin's artifact hash, and the twins (`src/tests/forms/wide/`) are
not in the parse corpus, so part B's listing does not stand in for one. The rehearsal, which decides nothing, compared
the twins' artifacts and found none moving (the addendum's item 1). The MET line reads verdicts and answers alone, and
every twin gives the base's at each ceiling tried, so the verdict does not turn on it; the listing clause is left for
the owner, on the list below.

#### Part H: read MET on the retained runs of window 1, limited to them

"MET if and only if every row the window keeps passes at both commits of each window, and every deleted row is listed as
stated, every revised row is listed and pins what it did but for a listed class, and no test262 variant of the named
directories changes outside part A's classes." (`decision-rule-area.md:260`, its first clause as
`decision-rule-area-revised-2026-11-16.md:170-171`, R16 change 8, gives it.)
- **Every row the window keeps passes at both commits**: the six suites' rows as the base holds them are `ok` at the
  base and their rows `ok` after; the three rows of the whole `--checks` run "not run on this machine and claimed by
  nothing" are none of the six suites' ([`rows.txt`](after/judgement/parth/rows.txt), reading H1).
- **Every deleted row is listed as stated**: the window deletes no row of the six suites. The three rows `rows.txt`
  finds absent after by name ("early errors are in source order", "early errors stop at 64", "early error in an
  overridden function of sloppy eval code is not reported") are renamed, not deleted: each is a row the window keeps,
  under the name the note of 2026-11-30 after review pairs it with, and is read below as revised; so no deleted row is
  owed a listing *(this bullet and the MET line's words "the window keeps" and "every deleted row" added 2026-12-03, at
  W1-9 after review; the first bullet read "Every row passes at both commits")*.
- **Every revised row is listed, and pins what it did but for a listed class**: the six `BinderChecks.cs` rows the
  merge revises, paired by the note of 2026-11-30 after review: the outer-label `continue` (`2208@1:19` refused, to
  accepted, class F row LB1); `arguments` in eval code in a field initialiser, once for each reference
  (`2216@0:0 2216@0:0` to `2216@1:1`, row EA0005's place and count) and read and written, once (`2216@0:0` to
  `2216@1:1`, its place); early errors in source order and stopping at 64 (to the first alone, class S7); and the
  overridden function of sloppy eval code (accepted, to `2212@1:23`, row EE0075). No other row of the six suites moves.
- **No test262 variant of the named directories changes outside part A's classes**: the one changed variant there,
  `annexB/language/function-code/block-decl-func-skip-arguments.js`, is part A's class ED.

#### Part I: read MET on the retained runs of window 1, limited to them

"MET if and only if every root of the population publishes and runs in all three modes at each after commit, and rule
I3 holds on each Native AOT image's closure." (`decision-rule-area.md:275`, unchanged by the revisions; at window 1,
window 1's after commit.)
Every JavaScript root this machine can publish, ExecutionOnly, SliceCompiler, Conformance, Cli and PolyglotCli (the
Android root EX-126's), is published in Release and run under the JIT, trimmed and Native AOT at the after commit, each
publish and run exiting 0 with its catalog the same across modes (`after/publication/closures/publish-and-run-*.log`).
**Rule I3 holds** on each closure, the Native AOT images' included: ExecutionOnly's carries no frontend assembly, and the
compiler-bearing roots carry `Broiler.ECMAScript.Frontend` (`closure-*.txt`).

#### Part J: read MET on the retained runs of window 1, limited to them; no speed claim

"MET if and only if every lane's condition passes, every effective-configuration line is identical, and for every
workload D <= N." (`decision-rule-area.md:292`, unchanged by the revisions.) Its condition, :290 as
`decision-rule-area-revised-2026-11-30.md:108-111` (R30 change 5) gives it: "condition: as bundle sjl-13-001's part J's, except that at window
1 a workload whose artifact moves by part B's class P, or by class F's row NE1 or MR2's byte-only move, is compared
against the after arm's own hash in its A/A lane, and listed". (`measurement/summary.txt`, Q the median of the
retained repetitions, in ms.)
- **Every lane's condition passes**: every condition line of arms A and A-again equals arm B's but `declarations.js`'s,
  whose artifact moves by class P (FF4 wider; reading (h)) and is compared against the after arm's own hash, equal in
  every line of A and A-again ([`partj/note.txt`](after/judgement/partj/note.txt), the rehearsal's decode of the same
  two artifacts beside it); no child exited other than 0.
- **One effective-configuration line** across arms, lanes and repetitions.
- **D and N**: classes (D −50.2, N 23.2), declarations (−21.7, 38.1), expressions (4.8, 15.3), literals (−9.2, 13.8),
  module (−11.8, 6.7), statements (−25.4, 1.2): D <= N for every workload.
- The lane is not controlled (PR-14): the reading decides no speed claim and nothing about another machine.

### Window 1's history, as dated notes

*(Each noted 2026-12-03, at W1-9, from the stages' records retained in `stages/`; no figure is new.)*
- **The first takings and the retake (answers 37a to 37c).** The first takings of the base and after runs (2026-12-02)
  did not hold R0:80-81 as written: the session's own handling of part A's hosted artifacts ran on this machine inside
  the base run's lock, and hand work ran inside the after run's, after which the after bytes were rewritten over a
  partial archive and the base bytes over the after tree. Both runs were retaken whole, declared the judged runs before
  they ran, with the masks a retake is compared under written and hashed first (`stages/w1-6r-w1-7r/predeclared.md`).
  The owner answered on 2026-12-02 (answer 37a): "The retakes are the judged W1-6/W1-7 as predeclared. The
  differences are recorded in W1-9's evidence as differences between takings in lines no part judges. No class or
  noise kind is added, and the first takings stay as records." The first takings are in `first-takings/`.
- **The differences between the takings, lines no part judges (37a).** Every judged answer of the retakes equals the
  first takings'. Outside the masks: the slowest compilation's variant label in the wide fuzz log; the allocation and
  heap-curve figures of the JIT publish-and-run logs; date-time and GUID lines; masked lines in another order; test
  result ids, times and order; and records the retake's scripts changed
  (`stages/w1-6r-w1-7r/retake-vs-first/`). No part's verdict reads any of them.
- **Identity's by-design exit (37b).** `eng/compare-parse-corpus.py identity` exits 1 whenever differences exist; the
  run script reran it once on the same binaries, byte-identical. Answer 37b: "A comparison tool's by-design exit 1 is
  its answer, not a failed run. It is recorded with its byte-identical rerun, and 35c is not engaged."
- **The disk sampler and the harness's writes (37c).** Inside the retakes' locks ran the run script's own `df` sampler,
  during part J's timed measurement among them, and the Claude harness wrote a cleanup stamp, an `rm` guard and a
  skills manifest under `/root/.claude`. Answer 37c: "The sampler is a scripted step of the run itself, and the harness
  writes are not a build, test or run. The retakes hold R0:80-81."
- **The controls' wrong checks and B's overwritten TSV (38a).** Controls B and D showed on their first runs; their
  automatic checks looked for the wrong text and took answer 35c's rerun, and B's rerun overwrote the first run's TSV,
  whose header the first run's stdout keeps byte-identical. Answer 38a: "Not a 35c failure": the controls stand on
  their first runs, the reruns and B's overwritten TSV recorded with the correction files (`controls/b/correction.txt`,
  `controls/d/correction.txt`), nothing retaken.
- **The readings of F, E and K1 (38b to 38d).** Part F's "each session must report a finding under its control" is read
  per its own control: the wide session under window 1's, the slice sessions under window 2's (38b). Part E's
  "opposite answer" is met by `--mutate` (38c). K1's revert is checked by the binaries and the row, part B's comparison
  not run again (38d).
- **Reading PR-26's V029 and V030 (answer 35d).** Row AB1's eval-code cases V029 and V030, recorded in Broiler.JS's
  `correspondence.md` as a Broiler.VM defect, answer `undefined` when run alone at both the base and the after
  commit, the pinned edition's answer, and `function` only when run in one realm after V023, which creates a global
  `g`, where the edition also gives `function`. So no defect of this family shows and PR-26 does not move: no row AB1
  input is listed for them. Broiler.JS's correspondence row is corrected at its next records change.
- **The byte move kept (answer 36a).** `a894fd54` reads any `export ... from ""` as a re-export from the module `""`,
  the edition's answer, so a module outside the corpus with `export {x} from ""` whose `x` is declared or imported moves
  from running to a load failure. Answer 36a, "Keep a894fd54", admits it as the owner's; no corpus input, census entry,
  vector or test262 test has the shape, so no part of the rule reads it.
- **Two leftovers for SJL-15.4 (answer 36b).** `export {} from ""` still runs where the edition fails its load, and a
  load from `""` fails at the verifier rather than at the host. Both stay as they are in window 1, neither a
  regression from the base, on the SJL-15.4 list.
- **W1-8b's two own-script items.** Its read-only state script ran once before it was hashed, its content unchanged
  since (`stages/w1-8b-part-a/addendum-2026-12-03-review.txt` item 1); and its run script wrote each commit's
  `hashes.txt` before the last line of `status.txt`, so that one entry of each fails, recorded beside them (item 2).

### Left to the owner

*(Added 2026-12-03, at W1-9 after review; it adds no reading and moves no verdict.)* Each reading above is the
session's, under the owner's direction of 2026-10-18, and is the owner's to confirm or overturn; the ones a part turns
on, with what the alternative would do to it:
- **A1, A3**: read otherwise, part A's completeness or its classes would be read from the workflow's conclusion or from
  file names, and would have to be read again from the artifacts before a verdict.
- **A2**: an edition from outside the repository would change the text ED (i)'s listing quotes, not the class R23 names
  the file under.
- **A4**: a configuration read other than as the runs record it would leave part A waiting on its runs' configuration.
- **B1, B2, B3**: the facts attribution alone would list no instruction for class P and row AB1, and part B's listing
  would lack the decoded difference the clauses name; `readings.md` records that narrower reading as the owner's.
- **E1**: a verdict other than match for the four vectors would read part E NOT MET on the move R0:221 provides for.
- **G1, and the addendum's item 1**: the judged runs do not show whether a twin's artifact moved; the listing clause of
  part G's admitted classes is unread on them, and the verdict reads verdicts and answers alone.
- **H1**: rows paired by name alone would read the three renamed rows as deleted, each then owed a listing with its
  replacement under R16 change 8.
- **I1**: a wider set of roots would hold part I open on roots this machine does not publish.
- **I-layout, I-split, I-blobs, I-check, and the addendum's item 3**: the import's form; none moves a part. Leaving out
  the I7 record would fail rule I7's test at the evidence head over records the run did write.
- **B5, S1, C1, C2, D1, D2, H2, J1**: as the table gives them; `readings.md` states no alternative for most of them.

*(Added 2026-12-03, after W1-9's push and before the evidence PR was opened: the owner's answers 39a to 39d, on the
readings W1-9 found after a part's data was seen. Each confirms the reading as taken; none moves a verdict and no rule
file carries them.)*
- **39a, part G's twins' artifacts (the addendum's item 1).** Chosen: "MET, clause unread": "G stands MET at window 1
  on verdicts and answers. The listing clause is recorded as unread on the judged runs, a limit of those runs. Window
  2's runs record twin artifact hashes." Not taken: "G waits for window 2"; "Use the rehearsal".
- **39b, part B's 17 operand-only lines (the addendum's item 2, reading B3).** Chosen: "Explained": "The 17 lines are
  explained by the documented search-bound operand, under row 30c's class P." Not taken: "Unexplained, [O]".
- **39c, the I7 record beside part I's closures (the addendum's item 3).** Chosen: "Keep it": "The union record stays
  beside the closures, hashed in after/judgement/import/i7-records.sha256, with its origin noted in the README." Not
  taken: "Leave it out".
- **39d, the final local check's disk.** Chosen: "Stands as taken": "Both final checks stand: the implementer's run
  with the worktree emptied and restored, and the verifier's run under I-check's fallback." Not taken: "Retake under
  I-check".

### What waits for window 2

Every part's verdict but E's and G's (PR-1); part S's control and `SliceSourcePrograms` rows (PR-2); K2, part D's two
window-2 controls and part F's slice control; classes R and C of part S, listed from the window-2 base's reports before
any after run of window 2. Corpus revision 45, which retires the four divergence lines part E's C1 lists, follows this
evidence's merge. Nothing here is declared met or accepted, and the hold of reading PR-7 ends when this evidence merges.

### Corpus revision 45 and the vectors pin's move

*(Noted 2026-12-03, at the move of this family's vectors pin to corpus revision 45, on the branch `vm-pin45`, before
it merges; the notes above are left as written.)* Part E's reading above reads "Their divergence lines are for the next
corpus revision to retire (R0:221).", and "What waits for window 2" reads "Corpus revision 45, which retires the four
divergence lines part E's C1 lists, follows this evidence's merge." **Corpus revision 45 merged** in Broiler.JS as
Broiler-Platform/Broiler.JS#1156, `783e57592d09ac4410a169de6300fb8b7c9e7400`, after this evidence's merge `82990052`
(Broiler-Platform/Broiler.VM#241). Its row 45 in `conformance/vectors/REVISIONS.md` "Retires Broiler.VM's
`divergence.broiler-vm` fields of the semantics area, every one, 4 fields under 2 reasons, which its SJL-15.3 window 1,
its lowering on the model, corrects": `semantics/annex-b/ab1/0005` (reason `vm-ab1`, row AB1), which stays
`impl-defined`, and `semantics/jumps/lb1/0001`, `0002` and `0003` (reason `vm-lb1`, row LB1), which become `normative`
again, the four changes part E lists in its class C1, by the rule's "a divergence field that no longer holds is retired
by the next corpus revision (decision D61, the route the syntax vectors took)" (R0:221). Broiler.JS lists them in its
`docs/evidence/corpus-revision-45/retired-divergences-revision-45.tsv`. **This family's vectors pin takes it**: the
branch's first commit `f982aaeb` moves `src/tests/vectors/pins/vectors.pin` from revision 44 (Broiler.JS `cc69a455`)
to the merge `783e5759`, in the form of the pin commit's `99213fc8` (Broiler-Platform/Broiler.VM#239), and
[`pin-45/`](pin-45/README.md) files its base and head runs, the negative control and their comparison, as `pin-13/`
filed the pin commit's. Every verdict that moves is one of the four retired fields' vectors, from matching where the
divergence no longer holds to matching, and the negative control reports its one vector. Part E's verdict, judged at
window 1 alone on its retained runs at revision 44, is not read again, and no part's verdict moves.

**When it lands.** Read before anything was committed: part E is the one part whose population names the vectors pin,
"at the window-1 base" (R0:217), and no part judged at window 2 reads it, so the move is no part of window 2's window
(R0:107). The reading taken, the session's under the owner's direction of 2026-10-18: it lands before window 2's
branch is cut, and so in window 2's base and after commit alike. *Not taken:* hold the pin at revision 44 until SJL-15.4
merges. The lines read are in `pin-45/README.md`.

**Answer 35d's correction is made in Broiler.JS.** The note above on PR-26's V029 and V030 reads "Broiler.JS's
correspondence row is corrected at its next records change." Corpus revision 45 is that change: Broiler.JS's bundle
`sjl-15-001`'s `correspondence-broiler-js.md` gains, at `783e5759`, a note that opens "*(Noted 2026-12-03, at corpus
revision 45, under the owner's answer 35d of 2026-12-01; the row and the finding above are left as written.)* **Row
AB1 and finding J6 on probes V029 and V030.** Broiler.VM's SJL-15.3 window 1 found, at its rehearsal, that the
Broiler.VM answers this column records for V029 and V030 come from the probes' order, not from Broiler.VM's Annex B",
and reads row AB1's probes and class cells and finding J6 without V029 and V030, V028 staying as recorded. It also reads
this README's "at both the base and the after commit", in the note on V029 and V030, as naming the rehearsal's commits,
the base `61a9c37f` and the window branch's `e995ee00`, and finds the same answer at the after commit `7661ae1e` and
at `82990052` in the vectors `semantics/annex-b/ab1/0012` and `0013`. This bundle's own copy of row AB1 in
[`correspondence.md`](correspondence.md) gains a note of this date pointing here. No class of this bundle's rule moves:
V029 and V030 were never in a correction list.

## Window 2: the branch's records before any code (2026-12-04)

*(Added 2026-12-04, on the branch `vm-w2-2026-12-04`, made from the default branch at `2e41affb`
(Broiler-Platform/Broiler.VM#242), in its records commit, before any of window 2's code; the sections above are left as
written.)* **Window 2 is built, its runs are not taken.** This branch is the branch whose merge is to be window 2's after
commit; window 2's base is its merge's first parent, which does not exist yet. Nothing on this branch is a run of the
rule, and every output it is built and checked with is a development check that decides nothing ("No run is taken
before the base it names exists. A run at any other commit ... is not a run of this rule and decides nothing."). No
product, composition or architecture-test source changed after window 1's after commit `7661ae1e`: `git diff --quiet
7661ae1e 2e41affb` over the compiler, the compositions, the architecture tests and the profile's sources is empty, and
#241 and #242 changed records, `pin-45/`, `THIRD_PARTY_NOTICES.md` and the vectors pin only. So window 1's after-run
reports under `after/` are the product answers the window-2 base will give, the vectors pin being the only input that
moved, and the branch's development comparisons are taken against them.

**The rule is revised before any run of window 2** by
[`decision-rule-area-revised-2026-12-04.md`](decision-rule-area-revised-2026-12-04.md), on the owner's answers 43a
to 43d of 2026-12-03, quoted there verbatim, with its companion list
[`decision-rule-area-revised-2026-12-04-admitted.tsv.gz`](decision-rule-area-revised-2026-12-04-admitted.tsv.gz),
whose SHA-256 it gives: part S admits, by row, the inputs, programs, census lines and `--checks` row that list names, each with
the base's list, the after list and the cause, checked again against the window-2 base run's reports at the listing
stop. It says that it was written after window 1's runs of part S were seen, after the scratch spike W2-1a and after this
branch's own scratch measurement of the chosen code set were seen, and before any run of window 2; and, in its words,
that "the rule commit, as the rule names it, stays the commit that carries all five files, `8b4e7d62`". Whether its
decision is weaker evidence, when it judges window-2 runs only, is left to the owner.
*(Note of 2026-12-04, third, in a records commit after the owner's answers 45a to 45d of 2026-12-04 and before any run
of window 2.)* A note of the same day, filed here in the records commit `86a5fb74`, read: "*(Note of 2026-12-04, later
the same day, in a records commit after the branch's first two code commits and before any run of window 2.)* A review
of the records commit found 85 rows of the list whose cause the owner's question of answer 43a did not name: the slice
parser's misparses, which the library's parse corrects (13 B4 inputs, 11 census files and the 51 census lines one of
those files moves), 8 B4 inputs refused at the base whose after answer, accepted, was not measured, and V000040 and
V000049, refused after by the library's model with a tree. They are taken off the list and stay regressions; the dated
file, edited to match, names them in its section "What this file does not list", and whether any of them is admitted is
left to the owner." It is removed, because it is no longer true: by the owner's answer 45c the dated file of 2026-12-04
and its list are put back to the text and bytes `a1287638` filed, and by answer 45a the 85 rows are admitted by row in
the new dated file
[`decision-rule-area-revised-2026-12-04b.md`](decision-rule-area-revised-2026-12-04b.md), which JSD-0088's cut-over
record quotes with the owner's answers.

**The owner's answers of 2026-12-03** to the window-2 plan's questions (40a to 40c) and to Q-W2-3 and its three
companions (43a to 43d) are quoted verbatim in JSD-0088's section "SJL-15.4's cut-over record, window 2", which this
branch begins. In short: v05 to v07 leave SJL-15.4's list for a change after window 2's evidence merges (40a); the `""`
loads are fixed in window 2 under the conditions quoted (40b); the tokenizer row is listed below (40c); window 2's
product code takes only token-anchored placement, RS3 following a Dynamic resolution's fallback to `Global`, and the
loop checks 2207 and 2208 (43b); what that code cannot give back is admitted by row in the dated file (43a), an
admission-only list being the manifest's admission at any length and not class R (43c); and the template `--checks` row
is revised to the library's nesting refusal (43d). *(Note of 2026-12-04, third, after the owner's answers 45a to 45d.)*
This sentence read, from the records commit `86a5fb74`, "what that code cannot give back, of the causes the question
named, is admitted by row in the dated file (43a)"; the words "of the causes the question named" are removed, because
the dated file of 2026-12-04, put back to `a1287638`'s text by answer 45c, admits its whole list, and the rows of causes
the question did not name are admitted by row by answer 45a in the dated file of 2026-12-04b.

**The tokenizer row, listed (R16b's "a --checks row outside the population that the window's merge deletes or rewrites
because it reads a type the window deletes", under answer 40c).** The row "the shared and slice tokenizers agree on the
slice path's inputs" (`src/compositions/Broiler.VM.Composition.JavaScript.SliceCompiler/TokenizerAgreementChecks.cs`,
called from `SourceFrontEndChecks.cs`'s `Run`) is deleted by window 2's merge, with `SliceTokenizer`, which it reads. **What
replaces it: none.** Its subject, the slice tokenizer's agreement with the shared one, is deleted, and the slice path's
tokens are the library's. It read `ok` at both window-1 commits (`base/checks.txt:35`, `after/checks.txt:35`), and window
1 deleted nothing it reads. **This listing is written after window 1's runs of part S were seen**, and before any run of
window 2, as the owner's answer 40c gives it; part S does not judge the row.

**The readings before any run of window 2** (each the session's, taken as recommended under the owner's direction of
2026-10-18, "Please do all recommended decisions and skip waiting for review", with the alternative not taken; the owner
may overturn any by a dated file before the run it governs). First, window 1's readings above, by whether they hold at
window 2:

| Window 1's | At window 2 | Change |
|---|---|---|
| PR-1 | Binds: window 2 completes it | none |
| PR-2 | Binds: part S's control and `SliceSourcePrograms` rows are taken at window 2 as written | none |
| PR-3 | Taken again: the machine "with no other build, test or run on it while a run of this bundle is taken", logged per run | "the one" re-read by processor count, SDK and operating system |
| PR-4, PR-6 | Taken again as written | none |
| PR-5 | Taken again as written (`git archive`, `docs/` included) | disk made sufficient first (PR-W2-15) |
| PR-7 | Ended at `82990052` | replaced by PR-W2-7h |
| PR-14, PR-15 | Taken again | PR-15's split of archives over 100 MB added |
| PR-16 | Taken again (PR-W2-16) | the blob read at the rule commit, the window-2 base, the after commit and the evidence head |
| PR-17 | Done (window 1 first); "the later window's base descends from the earlier window's after commit" now binds | none |
| PR-20 | Window 1's list | replaced by PR-W2-20 |
| PR-24 | Holds: this family's request keys kept (`default` slot name) | bears on answer 40b's change, which keeps the keys |
| PR-29 | Binds any window-2 dated file | none |
| PR-30 | Binds: "SJL-15.4's completes it" | completed in two steps (PR-W2-23) |
| PR-31, PR-32 | Taken again | none |
| PR-8 to PR-13, PR-18, PR-19, PR-21 to PR-23, PR-25 to PR-28 | Window 1's code readings; they stay as recorded | none |
| PR-35a, PR-35b | Window 1's class P and list | not carried (no class P at window 2) |
| Answers 35c, 37b, 37c | Their words name window 1's runs | carried by PR-W2-16 |
| Answer 36b, reading (d) | Bind: the `""` items and p9 are on window 2's list | the `""` items by answer 40b; p9 by PR-W2-9 |
| Answer 38a | Window 1's controls | its lesson carried into window 2's control scripts |
| Answer 38b | Binds: part F's window-2 control judged on the slice sessions | none |
| Answer 38c | Part E only | not applicable |
| Answer 38d | K1's revert check | K2's by PR-W2-17 |
| Answer 39a | Binds: "window 2's runs record twin artifact hashes" | method by PR-W2-14 |
| Answer 39b | Class P's operand lines | not applicable |
| Answers 39c, 39d | The I7 union record; the final check's fallback | carried (PR-W2-16) |
| W1-9's readings A1 to I-check | Window 1's judgement | taken again in window 2's form (PR-W2-21) |

The new readings for window 2. Line numbers are at `2e41affb`; `R16`, `R16b` name this bundle's revisions of
2026-11-16 and 2026-11-16b, `J87` and `J88` the profile's decisions 0087 and 0088, `VC/` the compiler
(`src/Broiler.VM.Profile.JavaScript.Compiler/`), `SC/` the slice compiler composition, `AT/` the architecture tests and
`API` the profile's `docs/api/public-api.txt`.

| # | Reading | Taken | Not taken |
|---|---|---|---|
| PR-W2-1 | The wide path's operator vocabulary once `SliceTokenizer.cs` goes whole | The wide path reads the shared operator enumerations (`BinaryOperator`, `UnaryOperator`, `AssignmentOperator`, `LogicalOperator`, `UpdateOperator`) in `JsTreeFacts`, `JsCompiler.Emission`, `JsCompiler.Operators` and `JsNumericAdmission`. No byte moves. `SliceTokenKind` and `SliceToken` go with the file and are registered by type. Its own commit, compared alone, with test262 in both forms, the twins and the workloads (J87:495-496 left "the shared operator enumerations" to SJL-15) | Keep `SliceTokenKind`, moved to a kept file: smaller, but leaves J87:495-496 unanswered and a token vocabulary with no tokenizer |
| PR-W2-2 | `SliceSourceSpan` (a `readonly record struct`, `VC/SliceSyntax.cs`'s `SliceSourceSpan`) and `SliceDeclarationKind` (an enum, `:136`), declared in `SliceSyntax.cs` and read by the wide path | Read "`SliceSyntax.cs`'s records" as the slice tree's records, which "go with `SliceParser`" (J88:258-261). Both move to a kept file at the branch's second code commit, still public, and are made internal at the deletion commit, when no public type names them (made internal earlier, the move would not build: the public tree records and `SliceBinding` name them). Named in the cut-over record, not registered, since the after commit still declares them (R16:152-154). **This narrows the letter of R0:67-68, J88:258-259 and R16:155-157 ("each type SliceSyntax.cs declares directly in a namespace")**, flagged to the owner | (a) Delete `SliceSourceSpan` by the letter and give the wide path a new internal span type: many wide-path lines change for no fact. (b) Keep both public: public types with no public use |
| PR-W2-3 | `SliceBinding` and `SliceBindingTable` (`VC/SliceStaticSemantics.cs`'s `SliceBinding` and, at `:66-69`, `SliceBindingTable`; API:780-786) | Delete both: the table's key, `SliceNode`, goes, and rule I6 forbids a shared key on the public surface; R16's member answers "no type either window deletes". Registered by type, after JSD-0088's dated addition of 2026-12-04 names them in the deletion list, with API's removals listed. The rebuilt semantics answers an internal table, and `SliceCompilation.Bindings` keeps its tuples | Keep `SliceBinding` public and delete only the table: a public type with no producer |
| PR-W2-4 | Where slots are allocated | One allocation in the slice path, from the model's declarations in row SL1's base order (var first), read by the lowering and by `Bindings`. K2's shuffle placed in it moves both | `Bindings` filled from the model's lists directly: K2 would not show that "the member reads the allocation the lowering makes" |
| PR-W2-5 | `SliceConstructExpression`, `SliceConstructStatement` (`VC/SliceConstructs.cs`'s `SliceConstructExpression` and, at `:248`, `SliceConstructStatement`) | Deleted with the tree records, from which they derive, and registered by type, named in JSD-0088's dated addition of 2026-12-04. `SliceConstructKind`, `SliceManifest` and the census stay in `SliceConstructs.cs` | Read "`SliceConstructs.cs` ... stays" as keeping them: impossible without their base records |
| PR-W2-6 | Kept as this family's by design | The slice lowering and its allocation, the admission refusals (the manifest, RS3, RS4), `SliceConstructKind`, `SliceManifest` and the census, rule N16's manifest, `SliceCompilation.Bindings`, the entry points, `SliceParseOptions`, `SliceSourceDiagnostic(Code)`, `SliceProgramBuilder`, `SliceLowering` (J88:485-494) | none |
| PR-W2-7 | `SliceStaticSemantics.Validate` (API:1336) | Keep the name, rebuilt over the model, internal. J88's list does not name it, so it is a member that stays and is not registered. API loses its public line (and the class's public constructor and `Diagnostics` if made internal), named in the cut-over record. **One rule for I5 across PR-W2-3, PR-W2-5 and PR-W2-7**: register what the after commit no longer declares among the deletion list as JSD-0088 gives it, its dated addition of 2026-12-04 included; a member that stays is not registered | A new name, with `Validate` registered by member: departs from J88's list in naming a deletion it does not make |
| PR-W2-7h | The window-2 hold | From the push of this branch for its pre-merge check to the merge of window 2's evidence, as PR-7 | Until part A's dispatches only; none |
| PR-W2-8 | Window 2 and the wide-path leftovers | Window 2's merge moves no wide-path corpus byte, outcome, diagnostic or B5 list (R0:71-72, :152). `JsTreeFacts.Exports`' unread `out string from` and its words (`VC/JsTreeFacts.cs`'s `Exports`, :915, :917-928) go, recorded. The `""` loads go in under answer 40b. v05 to v07 do not (answer 40a). **This is the reading of R0:71-72's "the wide path does not change"**: wide-path code may change where no artifact, outcome, diagnostic or B5 list moves; PR-W2-1, PR-W2-2, the `Exports` change and PR-W2-10 rest on it | Fix v05 to v07 in window 2 without a class: a part B and part A regression |
| PR-W2-9 | p9's edition answer | The pinned edition's text makes it `SyntaxError` (JSD-0088's cut-over record for window 2 quotes the four lines); a records correction with no code change, flagged to the owner; the rehearsal probes it. The corpus's E6 flag set (22) is not strict, so answer 31's nine inputs and the revision of 2026-11-30c stand as filed | Change code to answer `2`: a move away from the edition |
| PR-W2-10 | The stale comments | Corrected in window 2's merge with dated notes quoting what they replace: `VC/JsAdmissionWalk.cs` (at :26, :28, :172-173, :324, :380, :471-472, :534 as JSD-0088 lists them, line numbers re-found at the commit), `SC/BinderChecks.cs`'s class comment of `BinderChecks` (and :679, :692 if stale), `VC/JsCompiler.Modules.cs` (:79, :138, :323, :349, :365, :404, :414), and the stale cap comment of `VC/SliceSourceDiagnostics.cs`'s `SliceSourceDiagnostic.MaximumPerStage`; each in the first code commit touching its file, or a comments-only commit. `BinderChecks.cs` is a part H suite (R0:255): its edits are comment lines only, revise no row and move no pin. **`SC/WideFuzzing.cs`'s class comment of `WideFuzzing` is left byte-identical** and named in the cut-over record, as `SC/Program.cs`'s comment in `Main` is (PR-W2-24) | Leave them until a later change touches the files: JSD-0088 assigned them to SJL-15.4 |
| PR-W2-11 | R16b's tokenizer row | Put to the owner (answer 40c) and listed above | Taken as the session's: not taken, because answers 35a to 39d put readings after runs to the owner |
| PR-W2-12 | The listing's order and form | Classes R, C and H's further inputs listed from the window-2 base run's reports, committed on the evidence branch and pushed with its time and SHA-256, before part A's after dispatch and before the local after runs. "any after run of window 2" read as every part's after run. The dated file of 2026-12-04's list is checked again at the same stop | (a) Part S's after runs only: weaker against R16b's "any after run of window 2". (b) Retained in scratch with its time and imported later: R16b's "retained in it" means in this bundle, before the after run |
| PR-W2-13 | Part B's control at window 2 | Taken again on the window-2 base report (no build; a scratch copy), so "the control is reported as stated" holds for window 2's half | Window 1's control stands for the part |
| PR-W2-13l | Where window 2's runs are imported | `w2/base/`, `w2/after/`, `w2/controls/` (part A's zips under `w2/base/hosted/` and `w2/after/hosted/`), and part J's runs under `measurement/w2/`, since R0:289 says part J's runs are "retained in sjl-15-001/measurement/"; window 1's files unchanged | Merging into window 1's folders: overwrites what window 1's readings cite |
| PR-W2-14 | Answer 39a's twin artifact hashes | Each twin's artifact SHA-256 recorded at the window-2 base and after commit inside the locked runs, by the rehearsal's twin-workloads method, hashed before the base run. A record step: no part G run at window 2 (R0:245-247), and window 1's listing clause stays unread | Compile the twins outside the locked runs: the hashes would come from an untracked build |
| PR-W2-15 | Disk before the runs | The working floor: at the start of each local base and after run, after all scratch growth, at least 8192 MiB plus the archive's tree free, with a projected low of at least 6144 MiB; a stage that cannot meet it stops, and completed scratch folders are compressed next. Every SJL-15.5 scratch tree and build is deleted before this branch's push | (a) A higher fixed target, unreachable. (b) A PR-5 reading leaving window 1's run folders out of the rule archives (held as a fallback, flagged, filed before any run if ever needed) |
| PR-W2-16 | Window 1's run-procedure answers at window 2 | Carried into every window-2 run script: a failing build is kept, rerun once on the same binaries, recorded and brought to the owner before judgement (35c); a comparison tool's by-design exit is its answer (37b); the in-lock disk sampler and the harness's own writes are no build, test or run (37c); the I7 union record (39c); the final check in 39d's form as the primary path, with its disk arithmetic written before the judgement; the rule's blob in the conditions table (PR-16). Flagged to the owner | Ask the owner before the runs whether 35c and 37b-37c carry: their words name window 1's runs |
| PR-W2-17 | K2's design and revert check | The shuffle inside PR-W2-4's one allocation, unseeded. The revert is checked by binaries equal to the after run's arm A list and part C's two rows passing (38d's form) | Rerun part S's comparison after the revert |
| PR-W2-18 | Part F's slice control | The rebuilt slice static semantics throws on one model fact the slice seeds reach (for example a `Global` resolution), in a scratch copy of the after commit. Shown if the slice sessions report a finding (38b). The wide sessions are data | Every session must report it: 38b ruled otherwise |
| PR-W2-19 | Part D's two window-2 controls | Two scratch copies of the after commit, each built and its architecture tests run once; "shown" means I5 refuses each, by the predeclared message text | One copy with both re-declarations: R16:149-151 names two copies |
| PR-W2-20 | The rehearsal's predeclared list | Below, before any rehearsal | Listing after the rehearsal (the precedent of answer 20) |
| PR-W2-21 | Window 2's judgement readings | Taken in W1-9's form before each part is read: verdicts combine window 1's retained readings and window 2's runs; part S read whole at window 2; parts E and G as judged at window 1 | A verdict on window 2's runs alone: the MET lines say "of each window" |
| PR-W2-22 | The SJL-D-13 JSD and JSC entries | A new profile JSD at the next free number, recording SJL-D-13 (a) as taken; JSC entries from the next free one for each plan sentence SJL-15.4 changes: `src/Broiler.VM.Profile.JavaScript/docs/roadmap.parity.md:246-247` (which names `SliceTokenizer.FinishNumeric` and "the slice parser"); with them, SJL-D-13's row and "Recorded by" line in `docs/javascript-shared-libraries/decisions.md` and the JSD index. The 12 lines in `roadmap.corrections.md` and the decision records' lines that name the slice parser or tokenizer are records of past corrections and decisions, not plan sentences. Filed with window 2's code records; the runs' readings join after the runs | Recording it inside JSD-0088: the milestone and R0:313 say "the profile's JSD for SJL-D-13" |
| PR-W2-23 | SJL-15's cut-over record completed | Two steps, as window 1's: "SJL-15.4's cut-over record, window 2", begun in this branch's records commit with the owner's answers and completed by its code commits (deleted, moved, kept, I5's kinds, API removals, leftovers' dispositions, the MR1 observation below), and "SJL-15.4's runs, read" after the runs | One section after the runs only: the code's record would postdate the merge it describes |
| PR-W2-24 | Comments in frozen tool files | `SC/Program.cs`'s "reaches SliceTokenizer" in `Main` and `SC/WideFuzzing.cs`'s remark in the class comment of `WideFuzzing` are left byte-identical and named in the cut-over record | A dated comment correction in a file holding the frozen dispatch or a fuzz session |
| PR-W2-25 | Where the slice codes are pinned outside the slice path | `src/tests/corpus/parse-1/` stays byte-identical (its manifest's digest is a completeness line of parts B and S; 33 of its lines copy a slice-path answer). `src/tests/corpus/js-1/source/source.manifest` and the diagnostics registry (`src/Broiler.VM.Profile.JavaScript/docs/diagnostics/registry.txt:172-194`, 23 rows with a slice-path witness) are revised only in the commit that moves an answer, with dated notes, and with a registry revision where a stage or witness changes; codes 2001-2007 and 2101-2103 are revised at the deletion commit if the after commit no longer produces them. N7, check E13 and the parse-1 digest are per-commit checks | Revise the parse-1 manifest's copied codes: parts B and S would be incomplete (R0:144, :171) |
| PR-W2-26 | Inputs whose base list the library's refusal would replace outside class R | **The code options answer 43b names** (token-anchored placement, RS3 following a Dynamic resolution's fallback to `Global`, and the loop checks 2207 and 2208 over the tree); **the manifest reported first, before the library's early errors where a tree exists, is not taken: in the scratch spike it moved class R inputs off the library's first refusal.** What that code cannot give back is admitted by row by the dated file of 2026-12-04 (answer 43a) | The imitations answer 43b did not choose ("kinds", "names", "html", "regex", "proposals", and keeping the 2205 and 2201/2202 checks, which would need JSD-0088's deletion list changed) |
| PR-W2-26a | The slice path's parse entry | A separate internal entry, a member of `JsFrontend` sharing its private `Request` (`VC/JsFrontend.cs`'s `Request`), with the model asked for and tokens retained for scripts as for modules; no `JsAdmissionWalk`; `ParseResult.Model` kept; `JsFrontend.Parse` byte-identical. The library gives a tree only for an accepted parse or one only the model refuses, so the manifest cannot be reported for a syntax refusal | Parse through `JsFrontend.Parse`: the slice path inherits the wide manifest's refusals and loses the model when only the model refuses (`VC/JsFrontend.cs`'s `Parse`, its parse again with the model off, :195, :219); changing it moves the wide path |
| PR-W2-27 | Part F's configuration names a deleted type | R0:235 takes bundle `sjl-13-001`'s part G configuration, whose slice session runs "as SourceFuzzing runs it, through SliceTokenizer". Read "as SourceFuzzing runs it" as the configuration: at window 2's after commit the session runs through `SliceSourceCompiler.Compile` (`SC/SourceFuzzing.cs`'s `Observe`), a kept entry, over the library. Its reading line "a refusal whose code the registry does not hold" binds PR-W2-25's registry rows. Flagged to the owner | Read the phrase as a condition the after commit cannot meet: part F's slice sessions void at window 2 |
| PR-W2-28 | Generated artefacts | Every commit that touches a source file regenerates with `BROILER_API_WRITE=1` and `BROILER_ASSURANCE_WRITE=1` in its gated check and commits what they write, witnesses included, so that the committed content is the gated content; J5's equality test per commit; at the pre-merge check `review.yml` finds nothing to push, or its commit's tree is gated | Leave regeneration to `review.yml`: ungated content in the after commit, and reading (j)'s two failing commits again |
| PR-W2-29 | The listing's sources | Base side only: the window-2 base's own B1-B3 reports for the same input and goal, then a code-to-row map fixed before the base run; text predicates for class H; no development, spike or rehearsal output read for classes R, C and H; the listing names what was seen before it. The dated file of 2026-12-04's list, which is no listing of classes R, C or H, is checked against the base's reports at the same stop | The development comparison's mapping: in effect an after-side source, against R16b's "so that no listing is written after any after report exists" |
| PR-W2-30 | Verifiers | Each judged stage (the local base and after runs, the controls, part A's import and the final check) has an independent verifier that retakes its locked runs, as window 1's did, budgeted | No verifier: window 1's verifiers reproduced every judged answer independently |

**The MR1 observation (flag only, no reading taken).** The wide path still computes the module record's requests,
imports and exports itself (`VC/JsCompiler.Modules.cs`'s `DeclareImports`, :250-271, :409-; `VC/JsCompiler.cs`'s `Requests`) and reads the
model's record only for top-level await (`VC/JsCompiler.cs`'s `TryParse`). The correspondence's MR1 reads "SJL-15.2 adds the
module record; SJL-15.3 reads it", and JSD-0088's falsifier names "a fact it names that the lowering still computes for
itself after window 1". No record settles whether MR1's entries are such a fact. It is named in the cut-over record and
was put before the owner as information with the window-2 plan's questions. Answer 40b's change keeps this family's
computation (PR-24), so it does not answer the observation either way.

**The predeclared list (PR-W2-20)**, before any rehearsal of window 2; a rehearsal decides nothing, and a difference
outside the classes as filed and outside this list stops it:
- B1, B2, B3 and B5: no difference (R0:152).
- test262 (part A): part A's C4 kinds only (no C1, ED, C2, C3 or C5 at window 2).
- B4, the census and `SliceSourcePrograms`: class H by row (SL4, hand-offs H23 and H25, J000262 and J001009); the kinds
  of classes R and C, by row, not by input; and the entries of the dated file of 2026-12-04's list, each of its row and
  cause. No other admission-only list moves in order or place.
- `--checks`: the tokenizer row, deleted as listed above; the template row "the slice front end scans a template nested
  100,000 deep to its end", revised to the library's nesting refusal (`2103@1:198`) under answer 43d; the re-pins the
  commit that moves an answer makes (`SliceSourcePrograms`, `source.manifest`, the registry; PR-W2-25); and no other
  `--checks`, part H or part S row moving its pin or verdict. The four `BinderChecks` rows on modules from `""`
  (in `SC/BinderChecks.cs`'s `EarlyErrors`) keep their pins under answer 40b's change; `BinderChecks.cs`'s comment edits move no pin.
- No binding table, slot order or RS3/RS4 refusal of an input accepted at both commits moves; no twin or workload moves.
- Each probe's expected answer from the edition: p9 `SyntaxError` (PR-W2-9); v05 to v07 at the base's answer (answer
  40a); the m-probes at the edition's answer under answer 40b.
- Noise, listed apart and not a stop: part A's C4 kinds, and the native form's exhausted variants whose allowance moves
  between the wall clock and fuel or nested loads.

**W2-0's listings, read-only at `2e41affb`.**
- **Where the slice codes are pinned (PR-W2-25).** `SliceSourcePrograms.Refused` (`VC/SliceSourcePrograms.cs`'s `Refused`)
  pins 33 slice-path refusals: eight `ConstructOutsideManifest` (`:327-332`, `:339`, `:389`), the two lowering pins
  `TooManyLocals` and `TooManyConstants` (`:413-419`), and one each of the tokenizer's, the parser's and the static
  semantics' codes but `MalformedNumericLiteral`, `ExpectedToken` and `VarAndLexicalCollision`, which have two each.
  Each pin equals its answer in `src/tests/corpus/js-1/source/source.manifest:31-63` and its registry row's name; 23
  registry rows (`registry.txt:172-194`, codes 2001-2007, 2101-2104, 2201-2210, 2301 and 2302) name a slice-path witness,
  ten programs have no row of their own, and 33 lines of `src/tests/corpus/parse-1/corpus.manifest`, among its lines
  53505-53570, copy the 33 answers (31 `js-1:refused:...` lines and the two `generated` rows). The 17 wide-path refusals of `RefusedModules` and the two
  request refusals are not the slice path's. After window 2 the slice admission still produces 2204 and 2206 (the
  frontend mapping's rows for them are slice-only).
- **The plan sentences SJL-15.4 changes (PR-W2-22).** `git grep -nE 'SliceParser|SliceTokenizer|slice parser'` over the
  profile's `docs/*.md` gives `roadmap.parity.md:246-247` as the plan sentences, and 12 lines of
  `roadmap.corrections.md` inside existing JSC entries, which are records of past corrections.
- **The construct inventory, in summary.** The slice path's refusal lists are written in the static semantics' walk
  order over `SliceParser`'s tree (row EE2, "Every refusal reported, in walk order"), with no cap on the semantics'
  stage; of the 55,751 B4 rows of window 1's after run (268 accepted, 55,470 refused, 13 not compiled), 49,952 lists
  have no library refusal behind them and must come back byte for byte unless a class or the dated file of 2026-12-04
  admits them. A walk of the shared tree can give the base's children, spans and order for most construct kinds when
  links and operators are placed at their tokens and a `new` takes its following links as the base did; it cannot for
  the scope-bearing kinds whose RS3 and RS4 refusals the base's own scope analysis made (parameters, catch bindings,
  function-local names and imports the model binds), for 2205 on a valid target and 2201 and 2202 on the empty name
  (checks JSD-0088 deletes), or where the library refuses on syntax and gives no tree. The scratch spike W2-1a and this
  branch's scratch measurement sized these; the dated file of 2026-12-04 lists what the chosen code set leaves.

**The branch's state after its rehearsal, and the session's readings (q) and (r).** *(Added 2026-12-06, W2-3, after
review, on the local branch `vm-w2-2026-12-04` before its push; the sections above are left as written.)*
- **Window 2's code is committed**, each code commit gated alone from its own `git archive` before the next was made, as
  JSD-0088's cut-over record of window 2 names them. No run of this rule is taken.
- **The rehearsal (W2-2) is taken, in scratch only**, from clean archives of `2e41affb` and `77068bb3`, after the
  predeclared list above was hashed and before its first run; a verifier took the head side again at `605b15e8`. It
  decides nothing ("A run at any other commit ... is not a run of this rule and decides nothing."). Nothing differed
  outside the predeclared list, so no stop went to the owner.
- **The owner's answers after it**: 51a to 51c (recorded at `77068bb3`, the notes corrected at `605b15e8`) and 52a
  (`64e3162d`: `SliceStaticSemantics.VisitStatement` registered by member in rule I5's register, revising 51c), each
  quoted verbatim in JSD-0088's cut-over record of window 2.
- **The session's readings (q) and (r) of 2026-12-06**, taken under the owner's direction of 2026-10-18 at the time of
  answer 52a; each is the session's, not the owner's. Quoted verbatim as the session recorded them: "(q) window 2's disk floor "8192 MiB plus the tree" is read as every W2 stage's scripts applied it, 8192 plus the archive's size (about 8,368 MiB); free space never fell below 8,722 MiB in W2-2 (alternative: 8192 plus the built tree with suite, about 8,940-8,980 MiB, under which W2-2's probe builds were 35-75 MiB short; nothing re-run); (r) W2-2's verifier's independent head side at 605b15e8 (records-only over the rehearsal's 77068bb3, no move but three native limit kinds under 51a) meets 51's consequence "the rehearsal's head is the branch head to be pushed" for 605b15e8; 52a's commit changes a test input only, so W2-3 retakes a gated check of it, not the rehearsal's head side (alternative: retake the head side after 52a's commit, about 70 min locked)." What
  each became: (q) is the floor this branch's gated checks applied; under (r), the commit carrying answer 52a, `64e3162d`,
  was checked by one gated check from its own archive, read against W2-2's gated check of `605b15e8`, and the
  rehearsal's head side was not taken again.
- **Next, W2-3:** the review of the whole branch and its pre-merge check, then the push, which waits until SJL-15.5's
  scratch trees and builds are deleted (reading PR-W2-15); the hold (reading PR-W2-7h) starts at the push. Nothing is
  met or accepted here.

*(Note of 2026-12-06, W2-3, after the branch's second review; the note above is left as written.)* Two of its
sentences are corrected here. It reads: "**The owner's answers after it**: 51a to 51c (recorded at `77068bb3`, the
notes corrected at `605b15e8`) and 52a ...", where "it" is the rehearsal. Answers 51a to 51c came before the
rehearsal: they were asked after W2-1 part 4's commits, their gated checks and the verifier's check of `afd492d5` were
seen, and were recorded at `77068bb3`, in W2-2's first step, so the rehearsal's head side is the commit that records
them. Only answer 52a came after the rehearsal: it was asked after W2-2's commits `77068bb3` and `605b15e8`, its
rehearsal and the verifier's head side at `605b15e8` were seen. It also reads: "Nothing differed outside the
predeclared list, so no stop went to the owner." That holds for the runs: no difference in them stopped the
rehearsal. The rehearsal's review did raise a question for the owner, Q-W2-19, which answer 52a answers.

*(Note of 2026-12-07, W2-3c, the session's, after Broiler.VM#243's first CI run on `ae796dfd`; the notes above are left
as written.)* Rule H3 of the architecture suite (`ReviewRecordRuleTests`, "a line number does not survive an edit - name
the member instead") failed on this file in that run, in the review lane and in both build jobs: thirteen citations of a
source file by its line number, all written in the records commit `a1287638`. On 2026-12-07 those citations were changed
in place from line numbers to member names, each naming the type, method or field the cited line belonged to at
`2e41affb`, where this file says its line numbers are read, and each sentence's meaning is kept: in the listing of the
tokenizer row, the entry point that calls its checks; in readings PR-W2-2, PR-W2-3 and PR-W2-5, the types they name;
in PR-W2-8, the method `JsTreeFacts.Exports`; in PR-W2-10 and PR-W2-24, the class comments and the method holding the
comments they name; in PR-W2-27, the method that runs the slice session; and in the MR1 observation, the two methods
it names. Line numbers in other forms (a decision's, the rule's or the public API listing's, and a bare line after a
named file) are left as written, since the rule reads only a source file's name followed by its line. The lines were
edited rather than quoted in a note below them, against this record's practice of dated notes over rewrites, because
the rule under test forbids the old form wherever it stands: a note keeping the old lines would leave H3 failing. Nothing
else in this file changes, and no reading changes.

*(Note of 2026-12-07, W2-3d, after Broiler.VM#243's first CI run on `ae796dfd` and stage W2-3c's local reproduction of
that run, its reviews and its candidate `beca5e98` were seen; on the local branch `vm-w2-2026-12-04` before its next push;
the notes above are left as written.)*
- **The owner's answer 54a of 2026-12-07** (Q-W2-20) is quoted verbatim in JSD-0088's cut-over record of window 2, as
  the owner's own. It chose "Admit by kind, keep beca5e98 (Recommended)". What it settles: since `0ddb267a` the slice
  path returns the library's first refusal before the manifest's admission refusal (reading PR-W2-26a), and the slice
  path's conformance readings in the ingested dialect that move for that reason are admitted by kind. They are two. The
  ingest-shape self-check fixture `a-refusal-the-manifest-made-and-not-the-language.js`, strict `delete x;`, was skipped
  at the base as `ConstructOutsideManifest` and at `ae796dfd` was refused by the language's early error and scored as
  passed; that is what failed CI. The quick lane's test262 floor step moves 6,481 case readings from skipped as
  `ConstructOutsideManifest` to passed and 315 to another skip reason (197 `UndeclaredPrivateName`, 118
  `ArgumentsInClassInitialiser`); none falls, and none fails at either commit. The fixture's revision in `beca5e98`
  (`delete 1;`, which the language accepts in strict code and the manifest refuses), with the suite's pin and
  `floor-ingest-shape.txt` re-based by hand there, is kept, and `floor-test262.txt` is not raised. JSD-0088 also labels
  `beca5e98`'s message's admission wording as the session's reading, which this answer has since answered.
- **The session's reading (x)**, taken under the owner's direction of 2026-10-18 at the time of answer 54a; it is the
  session's, not the owner's. Quoted verbatim as the session recorded it: "(x) the conformance harness's ingested runs (the self-check, ingest-shape and the test262 floor step) are added to window 2's record as a gate-coverage gap found at W2-3c, with the dev form's missing docs/evidence for H3 (alternative: record in scratch only)". What it became: the gap in the gates'
  coverage that W2-3c found is recorded here. The dev-form archives every gated check of this branch was built from,
  the rehearsal's included, leave out `docs/evidence/` but for `docs/evidence/sjl-13-001/inputs/`, so rule H3 read no
  bundle README in them and passed while CI's whole tree failed it; and no gate or rehearsal script ran the Conformance
  composition's ingested suites, its self-check or the quick lane's test262 floor step (the rehearsal ran that
  composition for its vectors only), so the moves answer 54a admits were first seen in CI. From W2-3c on, each
  candidate is also taken through CI's jobs on a whole-tree archive of it, as this note's commit was, with the
  manifest commit that follows it.
- **The session's reading (v)**, of the same time and the session's. Quoted verbatim: "(v) the six `.cs:N-M` range citations in window 2's own README rows that H3's pattern does not match (PR-W2-10 line 2083, PR-W2-26a two at 2101, 2108, 2126, 2134 as of beca5e98) are changed to member names in the records commit carrying 54a, as the 13 were; the two older ones at line 1624 (window 1's text, merged) are named in the dated note and left (alternative: leave all eight and name them only)". What it became: on
  2026-12-07 those six citations, each a line range written after a colon inside one code span, which rule H3's
  pattern does not read, were changed in place to member names, as the thirteen of the note above were, each naming the
  member the cited lines belong to at `2e41affb`, where this file's readings of window 2 say their line numbers are
  read, and each sentence's meaning kept: in PR-W2-10, the stale cap comment is the comment of
  `SliceSourceDiagnostic.MaximumPerStage`; in PR-W2-26a, the private `Request`, and the base's `JsFrontend.Parse` where
  it parses again with the model off; in the MR1 observation, the method `JsCompiler.Requests`; in the predeclared
  list, the four `BinderChecks` rows of its `EarlyErrors`; and in W2-0's listings, `SliceSourcePrograms.Refused`.
  `Request` and `Parse` keep their names at the head. Bare line numbers after a named file are left. The two range
  citations in window 1's text, in part A's row C1 on the request mark `FunctionRequestMark` (one range in
  `JsCompiler.cs`, one in `JsFrontend.cs`, at window 1's after commit), are left as written, that text being merged.
- **The session's reading (w)**, of the same time and the session's. Quoted verbatim: "(w) a dated note in JSD-0015 (or the conformance README if JSD-0015 does not describe the fixture) says the fixture now shows a manifest refusal of a source the language accepts (alternative: no note)". What it became: the
  dated note is in JSD-0016, the record that reads the self-check in the suite's dialect and makes a refusal the
  manifest made unscorable, which is what the fixture shows. JSD-0015 does not describe the fixture: it built the
  harness for this component's own dialect before any suite-shaped file was read, and the conformance README describes
  the floors, not the self-check's fixtures.
- Nothing here is a run of this rule, and nothing is met or accepted.

*(Note of 2026-12-07, W2-3d, after that stage's review; the note above is left as written.)* Two sentences of what the
session's reading (x) became are corrected here; the reading and the gap it records do not change.
- It reads: "The dev-form archives every gated check of this branch was built from, the rehearsal's included, leave out
  `docs/evidence/` but for `docs/evidence/sjl-13-001/inputs/`". In every gate script but the first, the mapping check,
  run last, after the build, the tests and the generators, also has the folders `docs/evidence/sjl-12-001/corpus/` and
  `docs/evidence/sjl-13-001/corpus/` added to its tree, for that check alone. Neither folder is a bundle's top level, so
  neither holds a README that rule H3 reads, and H3 had run before they were added: it still read no bundle README.
- It reads: "From W2-3c on, each candidate is also taken through CI's jobs on a whole-tree archive of it, as this note's
  commit was, with the manifest commit that follows it." It states what was done, and sets no practice beyond what
  reading (x) records: W2-3c's candidate (the tree of `beca5e98`), W2-3d's (the tree of `9cf9ba19`) and the candidate of
  this correction, with the manifest commit that follows it, were each taken through CI's jobs on a whole-tree archive.
- Nothing here is a run of this rule, and nothing is met or accepted.

## Window 2's evidence and the per-part readings over both windows (2026-12-07, W2-9)

*(Noted 2026-12-07, on the branch `sjl-15-001-w2-evidence` from the default branch at window 2's after commit, after every
judged run of window 2 was taken and seen; the sections above are left as written.)* The note of 2026-12-04, "**Window 2
is built, its runs are not taken.**", no longer holds: window 2 merged as `4e86bdb4a11eee0899967b8c73d12bd502d8df5c`
(Broiler-Platform/Broiler.VM#243), one true merge, whose first parent `2e41affbd2bcb20e09823f260764af64671596b1` is
window 2's base; its runs are taken and retained here, and this section reads each part over both windows, on the
retained runs of both windows. **Two parts are not read here**: part S and part J each turn on a question that is the
owner's, set out below ("Left to the owner"), and their readings wait for the owner's answers. Nothing is accepted.

### What this bundle now holds for window 2

| Folder | What it holds | Taken by |
|---|---|---|
| [`w2/listing-r-c-h.md`](w2/listing-r-c-h.md), with its script [`w2/listing-r-c-h.py`](w2/listing-r-c-h.py) | the listing of classes R, C and H's further inputs from the window-2 base run's reports, written at 2026-12-07T12:17:19Z, SHA-256 `07a6ca40b852ceed63b5354452a0637bd8aaa8f7912e8cd90651020b4623458b`, committed in `4eeafd3f1f21b3f0e38eba5cbf132c0551c2f348` and pushed with the dated note below at 2026-12-07T12:54:21Z, before part A's after dispatch and before every local after run (reading PR-W2-12) | W2-6b, 2026-12-07 |
| [`w2/listing-r-c-h-note-2026-12-07.md`](w2/listing-r-c-h-note-2026-12-07.md) | the dated note of 2026-12-07 on the listing, written after its review and before any after run; it names what review found and decides none of it; the owner's answers 55a to 55c rule on its items 1 to 3 (below); neither the listing nor its script is edited | the session, committed in `3f50a08d446c4ae9c85d2954b37ef3a2d16c0e92`, 2026-12-07 |
| [`w2/base/`](w2/base/) | the judged run at the base `2e41affb` (W2-6): build, parse corpus run 1, both census outputs, `--checks --verbose`, part D's rule run (read), both fuzz sessions (read), the twins' artifact hashes, arm B's binary lists; [`bytes-run/`](w2/base/bytes-run/), the base's differing artifacts' bytes from a clean archive of the base with arm B's binaries (W2-7) | locked runs of 2026-12-07 |
| [`w2/after/`](w2/after/) | the judged run at the after commit `4e86bdb4` (W2-7): runs 1 to 3 and census, identity against `w2/base/`'s run 1, determinism, the after side's differing bytes, `--checks` and its same-binary rerun (answer 57a), part D, the fuzz sessions, the twins' hashes, part I's publication and closures with the I7 union record | locked runs of 2026-12-07 |
| [`measurement/w2/`](measurement/w2/) | part J's measurement at window 2 (R0's part J, "retained in sjl-15-001/measurement/"; reading PR-W2-13l), moved whole from the folder its run wrote | the part J run of 2026-12-07 |
| [`w2/base/hosted/`](w2/base/hosted/), [`w2/after/hosted/`](w2/after/hosted/) | part A's hosted runs as downloaded (runs 47811371431 and 47824911442), each zip with GitHub's digest, `run.json`, its members extracted and its own `imported.txt` | W2-5 and the import of 2026-12-07 (W2-8b) |
| [`w2/after/parta-comparisons/`](w2/after/parta-comparisons/) | both same-form comparisons, the completeness data and the hosted machines' record (PR-4) | W2-8b, 2026-12-07 |
| [`w2/after/parta-rerun/`](w2/after/parta-rerun/) | part A's C4 (c') re-runs alone at both commits on the local machine | locked runs of 2026-12-07 |
| [`w2/controls/`](w2/controls/) | the controls of window 2: part B's on the window-2 base report (`b/`, PR-W2-13), part S's (`s/`), K2 (`k2/`), part D's two (`d1/`, `d2/`) and part F's slice control (`f/`) | locked runs of 2026-12-07 (W2-8) |
| [`w2/first-takings/base-bytes-stop1/`](w2/first-takings/base-bytes-stop1/) | the base-bytes run's first attempt, stopped by its disk floor before it wrote any byte (reading (y)), records only | 2026-12-07 |
| [`w2/stages/`](w2/stages/) | each window-2 stage's notes, predeclared files, scripts, gate records and corrections: `w2-6-w2-7/` (W2-6, W2-6b's scripts and W2-7 share it), `w2-6b-listing/`, `w2-8-controls/`, `w2-8b-part-a/` (with its downloads, `hosted-dl/`), `w2-9-judgement/` (this section's readings); the verifiers' own re-runs stay outside | the stages |
| [`w2/after/judgement/`](w2/after/judgement/) | what W2-9 read and wrote to judge: the git reads and the listing's push order (`commits/`), the import's moves and checks (`import/`), part A's, S's, C's, D's, F's, H's, I's and J's reads, the twins' read, and W2-9's scripts | 2026-12-07 |

Window 1's folders above are unchanged (reading PR-W2-13l). Every folder was moved from scratch with `mv` within one
filesystem, after its hash lists verified there, and verified again in place
([`w2/after/judgement/import/moves.tsv`](w2/after/judgement/import/moves.tsv), `pre-verify.txt`, `post-verify.txt`);
every imported file is stored byte for byte (`import/blobcheck.txt`, reading I-blobs). Each folder a run wrote keeps its
own hash lists; [`w2/after/judgement/import/`](w2/after/judgement/import/) holds the check of every hash list of the
bundle, window 1's as W1-9's `hashcheck-2.py` read them and window 2's beside them, read from the blobs git stores, and
every failing entry has a recorded exception: window 1's as W1-9 recorded them; W2-8b's `hashes-post.sha256`, whose
paths read from the scratch folder and are read through the import layout, and whose stale entry for its own
`post-hash.txt` its `hashes-post-corrections.sha256` covers (answer 61c, item (v)). The verifiers' own re-runs stay in
scratch. Git stores no empty folder, so the empty folders some runs left (named in `import/empty-folders.txt`) are not
in this bundle. `manifest.json` lists every file of the bundle once with its SHA-256.

**Size.** No file window 2 adds is over 45 MB, so no archive is split at window 2 (reading I-split), and no file of the
bundle is over 50 MB. The hosted folders each carry their own `imported.txt`, naming that folder's files alone; window
1's form, one combined `imported.txt` with copies in three folders, was not taken for window 2 (reading I-layout, as
W2-8b took it).

### The readings W2-9 took

Written and hashed before any part was judged
([`w2/stages/w2-9-judgement/readings.md`](w2/stages/w2-9-judgement/readings.md), SHA-256
`60fd78ae3d242933cb1a1cd3afa834a4ad3fa70d43a8889c368b15182fbc5a83`, hashed at 2026-12-07T22:07:54Z; the first part was
read at 22:12Z), each the session's under the owner's direction of 2026-10-18 with its alternative; the owner's rulings
and the readings already recorded (window 1's A1 to I-check, PR-1, PR-2, PR-14, the window-2 readings PR-W2-1 to
PR-W2-30, the table "Window 1's readings, by whether they hold at window 2", answers 40a to 61c and readings (q) to (z))
are cited, not taken again.

| # | Reading | Taken | Not taken |
|---|---|---|---|
| V1 | How a verdict combines both windows (PR-1, PR-W2-21) | "read MET on the retained runs of both windows" only where window 1's reading of 2026-12-03 stands and window 2's runs meet the part's line "of each window"; parts E and G as judged at window 1 | a verdict on window 2's runs alone |
| A1 | Part A's completeness | read from the imported artifacts, as window 1's A1 | the workflow's conclusion alone |
| A2 | Class ED's "the pinned edition's text" | not applicable at window 2: ED, "like C1, admits nothing at window 2" (R23); window 1's A2 stands for its half | re-taking A2 with no row to read |
| A3 | A changed verdict's class | C4's kinds alone, each row by its verdicts and dimensions at both commits and its local re-runs | classing by file name |
| A4 | Part A's configuration | the hosted SDK and images read as configured (PR-4) | none |
| B1 | Part B's listing | identity's lines for B1, B2, B3 and B5, each a regression unless none is reported | reading window 1's classes into window 2 |
| B2, B3 | "The decoded difference"; a line its decode does not explain | not applicable to a verdict at window 2: B1, B2, B3 and B5 admit no class there | decoding every line as if a class could admit it |
| B4 | Part B's B4 | read under part S at window 2 | none |
| B5 | Part B's arms | the base report as control and the after as candidate; identity's exit is its answer (37b) | none |
| S1 | Part S read whole | at window 2 identity's B4 lines, both census pairs, the `SliceSourcePrograms` rows and the control; at window 1 as read on 2026-12-03 | none |
| S2 | Class R's after list | one entry, its code and place the library's refusal the listing names; its message the after report's | any single library refusal; a message equality no report can give |
| S2a | Class H's after answer | refused with one entry equal to the paired wide row's first refusal the listing names | any library refusal at the defect's line |
| S3 | One list of record | the list of 2026-12-04c alone, each row attributed to line W2, W2b or W2c by its admitted-by column, admitting only where its base and after answers are the list's; a class or a row suffices | each dated file against its own list |
| S4 | The population's rows | rows paired by name (the text before a printed count), from `w2/base/checks.txt` and `w2/after/checks-rerun.txt` (answer 57a); each program's answer from its B4 row; the template row as answer 43d revises it; the tokenizer row not judged (40c) | pairing by the whole printed text |
| S5, S6 | The listing's "not in a class" entries; the dated note's items 1 and 3 | cited, not taken: answers 55b, 55a and 55c (quoted below) | none |
| S7 | Which files move a census line | read from the B4 reports, no per-file census existing: a file can move a census line only if its B4 answer moves, or the list holds it as a census file; a moved line is admitted under 55c when every such file of its census is in its pool, or the line is a row of the list | attributing each line file by file, which needs a run no stage took |
| C1, C2 | Part C's controls, rows and population | K1 window 1's, K2 window 2's; the two rows from both commits' `checks`; every B4 row accepted in run 1 compared across the four compilations, hash, length and binding table | the determinism tool's B1/B3 output alone |
| D1, D2 | Part D's tests and deletion list | every test of the named rules from W2-7's run; JSD-0088's deletion list with its addition of 2026-12-04 and answer 52a, against `git diff --name-status 2e41affb 4e86bdb4` | none |
| F1 | Part F | each session under its own control (38b); the configuration as PR-W2-27 reads it | none |
| T1 | The twins' artifact hashes (39a, PR-W2-14) | a record at both commits; no verdict reads them | none |
| H1, H2 | Part H's rows and test262 files | the six suites' rows paired by name; a row not run on this machine and claimed by nothing is not a failure; test262 files from part A's comparisons | counting rows the window added |
| I1 | Part I's roots | the roots W2-7 published, Android under EX-126; I3 from the closures; the I7 union record | none |
| J1 | Part J | against its MET line, no window-2 exception; no speed claim | a speed claim |
| I-layout, I-split, I-blobs | The import | moved with `mv`, by `layout.md`'s folders; nothing to split at window 2; every file checked stored byte for byte | copying; splitting at 50 MB; trusting the normalisation |
| I-check | The final head's check (39d's form, PR-W2-16) | a dev-form archive of the head plus every bundle's top-level files and the current milestone's bundle, built and its architecture and contract tests run; every hash list checked from git's blobs; the manifest matched; window 1's split archives reassembled as a stream; its disk arithmetic written in `readings.md` before the run | a whole archive of the head, which does not fit beside the worktree |

**Found after the parts' data were seen** ([`w2/stages/w2-9-judgement/readings-addendum-2026-12-07.md`](w2/stages/w2-9-judgement/readings-addendum-2026-12-07.md),
SHA-256 `f6f4c286522235313d73908288dc1d2089989449a358dee2a096885676187301`, hashed at 2026-12-07T22:19:48Z): two
questions for the owner, which hold parts S and J (below); and one own-script fault of W2-9's, corrected before any
verdict was written, in answer 38a's form: the first version of the part S script compared, for a B4 row accepted
after, the report's binding table with the list of record's messages column, and so read four inputs the list holds
as becoming accepted (answer 45a) as not admitted; line W2 admits such an input "that move by row alone, with no claim
on its artifact or binding table", and the second version reads it so. Both versions are kept in
[`w2/after/judgement/scripts/`](w2/after/judgement/scripts/).

*(Added 2026-12-07, after W2-9's first final check at `7bf6e201`; the table above is left as written.)* Reading
I-check's row names the `docs/evidence/` files the architecture tests read as "every bundle's top-level files and the
current milestone's bundle". Rules K3 and K4 also read the folders the composition register names in its evidence
column (`docs/evidence/sjl-9-001/cutover/closures` and `docs/evidence/sjl-13-001/after/publication/closures` among them),
and failed on the archive that left them out; the build, the contract tests, the hash lists and the manifest check
passed there. The final check is taken again, whole, in its own lock, with those folders in its archive; the first
taking is kept in the session's notes. No part reads the final check.

### The commits, and the conditions the rule's header sets

[`w2/after/judgement/commits/commit-conditions.txt`](w2/after/judgement/commits/commit-conditions.txt) and
[`listing-push-order.txt`](w2/after/judgement/commits/listing-push-order.txt), git and REST reads alone, taken on this
branch; every condition holds on them, so no part is void.

| Commit | Condition | The read, and what it shows |
|---|---|---|
| Rule commit R5 `8b4e7d62` (#235) | carries the five files; "a later bundle shows this file unchanged" (PR-16, PR-W2-16) | `git rev-parse <commit>:docs/evidence/sjl-15-001/decision-rule-area.md` is `2ddc5203f61bf0a470e51f53fc7917990c1f3f26` at R5, at the base, at the after commit and at this branch's head; `git diff --stat 4e86bdb4 HEAD -- 'docs/evidence/sjl-15-001/decision-rule-area*'` is empty |
| Tools commit T `0ef50e22` (#237) | descends from R5; an ancestor of the base | `git merge-base --is-ancestor 8b4e7d62 0ef50e22`: yes; `git merge-base --is-ancestor 0ef50e22 2e41affb`: yes |
| Pin commit `61a9c37f` (#239) | the pin commit window 2 reads; no later published version, so no second pin commit | an ancestor of the base: yes; `src/tests/vectors/pins/vectors.pin` at the base names corpus revision 45 (#242's move, read as no pin commit) |
| `467ad7c3` | bundle `sjl-13-002`'s after commit, an ancestor of the base | `git merge-base --is-ancestor 467ad7c3 2e41affb`: yes |
| Window-1 after commit `7661ae1e` (#240) | "the later window's base descends from the earlier window's after commit" | `git merge-base --is-ancestor 7661ae1e 2e41affb`: yes |
| Base `2e41affbd2bcb20e09823f260764af64671596b1` | the after commit's first parent | `git rev-parse 4e86bdb4^1` is `2e41affb` |
| After commit `4e86bdb4a11eee0899967b8c73d12bd502d8df5c` (#243) | the one merge that lands SJL-15.4; the only first-parent commit carrying the window | parents `2e41affb` and `d48bc72b`, a true merge; `git rev-list --first-parent 2e41affb..4e86bdb4` is `4e86bdb4` alone |
| SJL-11.4's window | neither commit lies inside it | after `git fetch` at 2026-12-07T22:11:27Z, no one of 86 remote refs carries `regexp-duplicate-named-groups` in a `SuiteFeatures.cs`, and no admission commit exists |
| Part A's runs | dispatched at the base and at the after commit from the default branch, the workflow and driver at the dispatched ref the base's | each `run.txt` names its tested commit (`2e41affb`, `4e86bdb4`), a clean tree and the dispatched ref `refs/heads/main` at `4e86bdb4`; `.github/workflows/test262-evidence.yml` `740a70f8` and `eng/test262-evidence.py` `55f71ee3` at the base and at the after commit |
| The listing before every after run (R16b; PR-W2-12) | committed and pushed before part A's after dispatch and before the first local after run | `4eeafd3f` and `3f50a08d`, pushed as `d48bc72b..3f50a08d` at 2026-12-07T12:54:21Z (GitHub's activity listing); part A's after run created at 12:54:37Z; the local after runs' locks held from 13:09:17Z (W2-7's after run), 14:12:58Z and 14:16:21Z (the base-bytes run, stopped then retaken), 14:16:57Z (part J), 16:59:20Z on (W2-8's controls) and 20:37:11Z and 20:41:13Z (W2-8b's re-runs); the base run's lock, 11:58:39Z, came before the listing, as the rule asks; `git diff --stat 3f50a08d HEAD` over the listing, its script and the dated note is empty |
| Parts B to J | taken locally from a clean `git archive` of each commit, docs included, after the merge (PR-5); each run one locked run | each run's `archive.txt` and gate record in `w2/stages/` |
| The default branch | nothing else merges until this evidence merges (PR-W2-7h) | `origin/main` read `c95834e9273c3e484a43c24a4ca54cc1267fdaa5` at every read of W2-9: the owner's direct push of 2026-12-07T13:56:30Z, one parent `4e86bdb4`, ten files under `Broiler.VM.HyperV` alone, which no run read (reading (z), below); this evidence merges over it as a true merge |

### The readings, part by part

**Each part decides alone, on the rule as its ten dated revisions read it.** Parts E and G stand as judged at window 1
alone. Parts A, B, C, D, F, H and I are read over both windows (reading V1). Parts S and J are not read here. No test262
suite total is quoted.

| Part | Reading over both windows | What it reads at window 2 |
|---|---|---|
| A, test262 in both forms | **read MET on the retained runs of both windows** | [`w2/after/judgement/parta/`](w2/after/judgement/parta/parta-reads.txt); `w2/base/hosted/`, `w2/after/hosted/`, `w2/after/parta-comparisons/`, `w2/after/parta-rerun/` |
| B, artifact identity | **read MET on the retained runs of both windows** | `w2/after/compare/identity-base-after.txt`; `w2/controls/b/` |
| S, the slice corpus | **not read here**: held for the owner ("Left to the owner", item 1) | [`w2/after/judgement/parts/`](w2/after/judgement/parts/); `w2/controls/s/` |
| C, determinism | **read MET on the retained runs of both windows** | [`w2/after/judgement/partc/`](w2/after/judgement/partc/determinism-b4.txt); `w2/controls/k2/` |
| D, the front end's rules | **read MET on the retained runs of both windows** | `w2/after/rules/`; [`w2/after/judgement/partd/`](w2/after/judgement/partd/partd-reads.txt); `w2/controls/d1/`, `d2/` |
| E, the `semantics` vectors | **MET**, as judged at window 1 alone; no run at window 2 | none |
| F, source fuzzing | **read MET on the retained runs of both windows** | `w2/after/fuzz/`; [`w2/after/judgement/partf/`](w2/after/judgement/partf/partf-reads.txt); `w2/controls/f/` |
| G, the fuel-parity twins | **MET**, as judged at window 1 alone; the twins' artifact hashes recorded at window 2 | [`w2/after/judgement/twins/`](w2/after/judgement/twins/twins-w2.txt) |
| H, the closure-sensitive suites | **read MET on the retained runs of both windows** | [`w2/after/judgement/parth/`](w2/after/judgement/parth/rows.txt) |
| I, publication in three modes | **read MET on the retained runs of both windows** | `w2/after/publication/`; [`w2/after/judgement/parti/`](w2/after/judgement/parti/parti-reads.txt) |
| J, the measurement | **not read here**: held for the owner ("Left to the owner", item 2); no speed claim | `measurement/w2/`; [`w2/after/judgement/partj/`](w2/after/judgement/partj/partj-reads.txt) |

#### Part A: read MET on the retained runs of both windows

"MET if and only if all four runs of each window are complete, and every changed verdict of either pair is in C1, ED or
C4 and is listed." (`decision-rule-area-revised-2026-11-23.md`, its change to part A's MET line); at window 2 "no C1 at
window 2: the conformance root compiles nothing through the slice path" and "no C2, no C3 and no C5" (R0's part A), and
"class ED, like C1, admits nothing at window 2" (R23).
- **Window 1**: read MET on its retained runs, limited to them (section of 2026-12-03).
- **All four runs of window 2 are complete** (reading A1; `parta-reads.txt`, beside W2-8b's `completeness.txt`): in each
  form at each commit every shard log of the partition, the run log's exit code 1 (bytecode) or 4 (native), a retainable
  merged report with whole coverage, one distinct list in the binaries log, and no variant in one report only.
- **The configuration** (reading A4): the base run tested `2e41affb` and the after run `4e86bdb4`, each dispatched from
  the default branch at `4e86bdb4`, each tree clean, the workflow and driver blobs equal; the hosted image and SDK as
  `w2/after/parta-comparisons/pr4.txt` records them.
- **Every changed row of either pair is in C4 and is listed** ([`w2/stages/w2-8b-part-a/c4-rows.txt`](w2/stages/w2-8b-part-a/c4-rows.txt),
  SHA-256 `7ccbb17bbcb503cafb3b8dfd965af457bf17ece70b31adefd75ca80983a76947`, answer 61c's item (iv)): no verdict moves;
  each row is Exhausted at both commits and moves its exhausted dimension, with a wall-clock exhaustion on one side,
  class (c'), and each row's local re-runs agree at both commits (`w2/after/parta-rerun/cprime-reruns.tsv`), so no (e) is
  owed. Answer 51a stands beside the re-runs: which limit a test reports when it runs out is timing noise in both forms.

| Row | Path [variant] | Form | Base -> after (hosted) | Class | Re-runs, base and after |
|---|---|---|---|---|---|
| c1 | `test/annexB/built-ins/RegExp/RegExp-trailing-escape-BMP.js` [strict] | bytecode | Exhausted/NestedLoadFanOut -> Exhausted/WallClock | C4 (c') | Exhausted/NestedLoadFanOut at both; agree |
| c2, c3 | `test/staging/sm/Date/dst-offset-caching-3-of-8.js` [sloppy], [strict] | bytecode | Exhausted/Fuel -> Exhausted/WallClock | C4 (c') | Exhausted/Fuel at both; agree |
| c4, c5 | `test/staging/sm/Date/dst-offset-caching-7-of-8.js` [sloppy], [strict] | bytecode | Exhausted/Fuel -> Exhausted/WallClock | C4 (c') | Exhausted/Fuel at both; agree |
| c6 | `test/annexB/built-ins/RegExp/RegExp-leading-escape-BMP.js` [strict] | native | Exhausted/WallClock -> Exhausted/NestedLoadFanOut | C4 (c') | Exhausted/NestedLoadFanOut at both; agree |
| c7 | `test/annexB/built-ins/RegExp/RegExp-trailing-escape-BMP.js` [strict] | native | Exhausted/WallClock -> Exhausted/NestedLoadFanOut | C4 (c') | Exhausted/NestedLoadFanOut at both; agree |
| c8 | `test/built-ins/decodeURIComponent/S15.1.3.2_A2.5_T1.js` [strict] | native | Exhausted/WallClock -> Exhausted/Fuel | C4 (c') | Exhausted/Fuel at both; agree |
| c9 | `test/staging/sm/Date/dst-offset-caching-2-of-8.js` [sloppy] | native | Exhausted/WallClock -> Exhausted/Fuel | C4 (c') | Exhausted/Fuel at both; agree |
| c10, c11 | `test/staging/sm/Date/dst-offset-caching-3-of-8.js` [sloppy], [strict] | native | Exhausted/Fuel -> Exhausted/WallClock | C4 (c') | Exhausted/Fuel at both; agree |
| c12, c13 | `test/staging/sm/Date/dst-offset-caching-4-of-8.js` [sloppy], [strict] | native | Exhausted/WallClock -> Exhausted/Fuel | C4 (c') | Exhausted/Fuel at both; agree |
| c14, c15 | `test/staging/sm/TypedArray/sort_large_countingsort.js` [sloppy], [strict] | native | Exhausted/WallClock -> Exhausted/Fuel | C4 (c') | Exhausted/Fuel at both; agree |

#### Part B: read MET on the retained runs of both windows

"MET if and only if both runs of each window are complete, the control is reported as stated, and every difference is
in the class its window admits and is listed." (`decision-rule-area.md:156`, unchanged in words by the revisions.) At
window 2 "admitted difference classes, window 2: none in B1, B2, B3 and B5", and B4 and the census are part S's.
- **Window 1**: read MET on its retained runs, limited to them.
- **Both runs of window 2 are complete**: identity's header reads the manifest's digest at both reports and no
  incomplete row; each run exited 0 at its parse-corpus steps; identity's exit 1 is its answer (37b).
- **No difference at window 2 in B1, B2, B3 or B5** (reading B1): identity reports every difference in B4, none in the
  other four sub-populations, so no line needs a class.
- **The control at window 2** (reading PR-W2-13; [`w2/controls/b/`](w2/controls/b/shown.txt)): a copy of the window-2
  base report with one artifact hash changed, one outcome flipped and one diagnostic's code changed, reported as three
  differences, every one unclassified, as stated. Window 1's control stands for window 1's half.

#### Part S: not read here; held for the owner

"MET if and only if all runs of each window are complete, the control is reported as stated, every difference reported
is in class H, R or C, listed by row as above before any after run of window 2 was taken, and of its class, no other
difference is reported, and every --checks row of the population passes at both commits." (`decision-rule-area-revised-2026-11-16b.md`,
change 1), with "or a row of line W2's list, and of its class or row" (`decision-rule-area-revised-2026-12-04.md`, change
4), and "the list of line W2" read as the lists of lines W2, W2b and W2c together
(`decision-rule-area-revised-2026-12-04c.md`, change 2).
- **Window 1** (section of 2026-12-03): no difference in B4 or the census.
- **What W2-9 read at window 2**, with no verdict ([`w2/after/judgement/parts/`](w2/after/judgement/parts/)):
  - every B4 row is reported at both commits, under the manifest's digest at both;
  - every B4 difference is in class H, class R or a row of the list of record, none outside them
    (`b4-summary.txt`, `b4-differences.tsv`): class H by row SL4 for the five inputs the listing holds there after
    answer 55a (J000262 and J001009 move from accepted to refused, with the library's answer to the defect); class R for
    the rows whose after list is the library's refusal the listing names (answer 55a's two inputs, T041590 and T041591,
    read in class R, show no difference); and rows of the list of record of 2026-12-04c for every other difference,
    lines W2, W2b and W2c by its admitted-by column (seven inputs the base refused become accepted, by answer 45a's rows;
    T051350 by answer 47a's row); every "not in a class" entry of the listing that moves is held by a row of the list
    (answer 55b); no input accepted at both commits differs in its artifact or binding table;
  - the `--checks` rows of the population pass at both commits (`w2/after/judgement/parth/rows.txt`); the template row
    "the slice front end scans a template nested 100,000 deep to its end" reads as answer 43d revises it, a row of the
    list; the row "the shared and slice tokenizers agree on the slice path's inputs" is deleted with its subject,
    replacement "none" (answer 40c), and this part does not judge it;
  - the control ([`w2/controls/s/`](w2/controls/s/shown.txt)): two bindings of one accepted input's table swapped, one
    refused input's message changed and one census line changed, reported as three differences, as stated;
  - **both census outputs move**, and some of their moved lines are no row of the list of record, so their admission
    turns on answer 55c's "every file moving it is in that census's pool"; reading S7, hashed before the data, cannot
    show that (`census-summary.txt`, `census-moves.tsv`). That is the owner's question of item 1 below, and part S's
    reading waits for its answer.
- **The listing** ([`w2/listing-r-c-h.md`](w2/listing-r-c-h.md)) was committed and pushed before any after run of window 2
  (the conditions table); the dated note of 2026-12-07 names three items review found, on which the owner ruled before
  any after output was seen (answers 55a to 55c, recorded below); the listing and its script are unchanged.
- **The list of record** (reading S3): part S is read against the 2026-12-04c file's list alone
  ([`decision-rule-area-revised-2026-12-04c-admitted.tsv.gz`](decision-rule-area-revised-2026-12-04c-admitted.tsv.gz)),
  which "is the list of record"; the earlier two lists are kept as filed and read for no row. W2-6b's re-check of the
  list against the base run's reports found every checkable row's base answer equal to the base's (the listing's
  section 7).
- **Weaker evidence, for the owner**: the dated files of 2026-12-04, -04b and -04c were written after window 1's runs of
  part S, the scratch spike and the branch's own scratch measurements were seen, and before any run of window 2;
  whether their decisions are weaker evidence, when they judge window-2 runs only, is left to the owner, as the note of
  2026-12-04 above leaves it.

#### Part C: read MET on the retained runs of both windows

"MET if and only if every accepted input gives one hash, and at window 2 one binding table, in all four compilations,
both rows pass at both commits of each window, and both controls fail as stated and pass after their revert."
(`decision-rule-area.md:198`, unchanged by the revisions.)
- **Window 1**: read MET on its retained runs, limited to them; K1 failed as stated and passed after its revert.
- **One hash and one binding table in all four compilations at window 2** (reading C2;
  [`determinism-b4.txt`](w2/after/judgement/partc/determinism-b4.txt)): every B4 row run 1 accepted gives one outcome,
  hash, length and binding table in run 1, run 2 and run 3's two compilations; the determinism tool's B1/B3 output,
  read beside it, finds none that does not give one hash.
- **Both rows pass at both commits of window 2**: "the wide lowering is deterministic" and "the wide lowering declares
  lexical names in source order" read `ok` in `w2/base/checks.txt` and in `w2/after/checks-rerun.txt` (and in the first
  after run).
- **K2** ([`w2/controls/k2/`](w2/controls/k2/shown.txt); reading PR-W2-17): run 1 against run 2, and run 3's two
  compilations, differ, and part S's comparison reports binding tables that differ; reverted, the revert checked by
  binaries equal to W2-7's arm A list and both rows passing, as answer 58b rules.

#### Part D: read MET on the retained runs of both windows

"MET if and only if every test of the rules named passes at each after commit; every witness they name is refused; N12's
test counts the compiler assembly's files with a comment naming each file the window deleted and added; N16's test
holds the slice manifest on its own path, unrevised; I5 registers every type and member the verdict's deletion list
gives the window that the after commit no longer declares [...]; I3's register row names the frontend clause's subject;
and every control is refused." (R0's part D as `decision-rule-area-revised-2026-11-16.md` changes 6 and 7 read it.)
- **Window 1**: read MET on its retained runs, limited to them; the `JsBinder` control refused.
- **Every test passes at window 2's after commit** (`w2/after/rules/`, after a Release build from a clean archive with
  `BROILER_RULE_MESSAGES` set), the named rules' tests among them, every witness refused; the base's run, read and not
  judged, passes too ([`partd-reads.txt`](w2/after/judgement/partd/partd-reads.txt)).
- **N12**: the files window 2 deletes from the compiler assembly are `SliceParser.cs`, `SliceSyntax.cs` and
  `SliceTokenizer.cs`, and it adds none (`git diff --name-status 2e41affb 4e86bdb4`); N12's test passes.
- **I5's register at window 2** (reading D2): `retired-members.json` registers by type `SliceTokenizer`, `SliceToken`,
  `SliceTokenKind`, `SliceParser`, every record of `SliceSyntax.cs`, `SliceConstructExpression`,
  `SliceConstructStatement`, `SliceNodeIdentityComparer`, `SliceBinding` and `SliceBindingTable` (JSD-0088's addition of
  2026-12-04), and by member `SliceStaticSemantics`' deleted members, `VisitExpression` and `VisitStatement` among them
  (answer 52a); the kinds the reader does not read are named in I5's register paragraph and the cut-over record.
- **The controls are refused** ([`w2/controls/d1/`](w2/controls/d1/shown.txt), [`d2/`](w2/controls/d2/shown.txt); reading
  PR-W2-19): `SliceParser` declared again with one deleted member, and the positional record `SliceIdentifierReference`
  declared again, each in its own scratch copy; I5 refuses each, and each revert passes.

#### Part E: MET, as judged at window 1

Judged at window 1 alone (its population "at the window-1 base"); window 2 takes no run of it. Corpus revision 45
retired the four divergence lines its C1 listed (the section "Corpus revision 45 and the vectors pin's move" above).

#### Part F: read MET on the retained runs of both windows

"MET if and only if no session of either after commit reports a finding and both controls are reported as stated."
(`decision-rule-area.md:237`, unchanged by the revisions; "each session must report a finding under its control", read
by answer 38b.) The slice sessions run at window 2's after commit as reading PR-W2-27 reads the configuration.
- **Window 1**: read MET on its retained runs, limited to them; window 1's control reported by the wide session.
- **No session of window 2's after commit reports a finding** ([`partf-reads.txt`](w2/after/judgement/partf/partf-reads.txt)):
  the wide session and the four slice sessions each print "no finding", exit 0 and write nothing to stderr; the base's,
  read and not judged, the same.
- **The window-2 control** ([`w2/controls/f/`](w2/controls/f/shown.txt); reading PR-W2-18): the slice static semantics
  throwing on one model fact the slice seeds reach is reported as a finding by each slice session; the wide session
  under it is data (answer 38b); reverted, every slice session reports no finding.

#### Part G: MET, as judged at window 1

Judged at window 1 alone; no run at window 2. Answer 39a: "window 2's runs record twin artifact hashes." They are
recorded at the base and at the after commit inside the locked runs (`w2/base/twins/`, `w2/after/twins/`; reading
PR-W2-14), and the two `twin-hashes.tsv` files are byte-identical: no twin's artifact moves between window 2's base and
after commit ([`twins-w2.txt`](w2/after/judgement/twins/twins-w2.txt)). They are a record: window 1's listing clause
stays unread on window 1's judged runs, as answer 39a ruled, and no verdict reads them.

#### Part H: read MET on the retained runs of both windows

"MET if and only if every row the window keeps passes at both commits of each window, and every deleted row is listed as
stated, every revised row is listed and pins what it did but for a listed class, and no test262 variant of the named
directories changes outside part A's classes." (R0's part H as `decision-rule-area-revised-2026-11-16.md` change 8
reads it.)
- **Window 1**: read MET on its retained runs, limited to them.
- **Every row of the six suites passes at both commits of window 2** ([`rows.txt`](w2/after/judgement/parth/rows.txt)):
  no row's verdict moves between `w2/base/checks.txt` and `w2/after/checks-rerun.txt`, and the rows not run on this
  machine are claimed by nothing at both.
- **No row of the six suites is revised or deleted**: the window's merge changes comment lines of `BinderChecks.cs`
  alone (reading PR-W2-10), which move no pin; the four `BinderChecks` rows on modules from `""` keep their pins (answer
  40b).
- **No test262 variant of the named directories changes** (reading H2; [`test262.txt`](w2/after/judgement/parth/test262.txt)):
  part A's fifteen rows lie outside them.

#### Part I: read MET on the retained runs of both windows

"MET if and only if every root of the population publishes and runs in all three modes at each after commit, and rule
I3 holds on each Native AOT image's closure." (`decision-rule-area.md:275`, unchanged by the revisions.)
- **Window 1**: read MET on its retained runs, limited to them.
- **At window 2's after commit** ([`parti-reads.txt`](w2/after/judgement/parti/parti-reads.txt); reading I1): each of the
  five roots W2-7 published (the CLI, Conformance, ExecutionOnly, PolyglotCli and SliceCompiler roots; Android under
  EX-126) published and ran under the JIT, trimmed and Native AOT, its catalog tables identical across modes; rule I3
  holds on each closure (the compiler-free ExecutionOnly root carries no frontend assembly, and I3's tests pass in part
  D's run); the I7 union record `admitted-packages.json` beside the closures equals every per-root record (answer 39c).

#### Part J: not read here; held for the owner; no speed claim

"MET if and only if every lane's condition passes, every effective-configuration line is identical, and for every
workload D <= N." (`decision-rule-area.md:292`, unchanged by the revisions.) At window 2 no exception: the exception of
`decision-rule-area-revised-2026-11-30.md` change 5 names window 1 only.
- **Window 1**: read MET on its retained runs, limited to them.
- **What W2-9 read at window 2**, with no verdict ([`partj-reads.txt`](w2/after/judgement/partj/partj-reads.txt)): every
  lane's condition passes; one effective-configuration line; D <= N for four of the six workloads, and D > N for
  `expressions` and `literals`. That is the owner's question of item 2 below, and part J's reading waits for its
  answer.
- The lane is not controlled (PR-14): nothing here decides a speed claim or anything about another machine.

### Window 2's history, as dated notes

*(Each noted 2026-12-07, at W2-9, from the stages' records retained in `w2/stages/`; no figure is new.)*
- **The landing merge (W2-4).** `4e86bdb4`, a true merge of `d48bc72b` into `2e41affb` after CI on `d48bc72b`; the
  base's conditions read at once.
- **Part A's dispatches (W2-5).** The base dispatch at once after the merge (run 47811371431); the after dispatch only
  after the listing was pushed (run 47824911442, created 2026-12-07T12:54:37Z).
- **The base run and the listing stop (W2-6, W2-6b).** The listing script, hashed before the base run; the base run
  (lock from 11:58:39Z); the listing written at 12:17:19Z, committed, reviewed, its dated note committed, and both pushed
  at 12:54:21Z; disk freed beforehand by compression, as `w2/stages/w2-6-w2-7/freed.txt` records. A verifier retook the
  base run.
- **The after runs (W2-7).** The after run (lock 13:09:17Z to 14:12:37Z), the base-bytes run and part J, each one
  locked run from hashed scripts. The base-bytes run's first attempt stopped at its disk floor before it wrote any byte;
  files were compressed outside any lock and the run was taken again with the same scripts (reading (y), below). A
  verifier retook all three runs and reproduced every judged answer.
- **The controls (W2-8).** Six controls, each with its "shown" text predeclared and hashed, each in its own locked run,
  each reverted and its revert checked; a verifier retook all six.
- **Part A's import and re-runs (W2-8b).** Both artifacts imported with GitHub's digests, both comparisons, and the
  fifteen (c') rows re-run in two locked runs; a verifier retook the import, the comparisons and both runs.
- **Answer 35c, at window 2 (reading PR-W2-16).** One instance: W2-7's first `--checks` run failed four value rows on a
  NaN sign and its same-binary rerun passed every row; answer 57a (below) has part S, C and H read the rerun. No build
  failed.
- **Answer 37b, at window 2.** Identity's by-design exit 1, recorded as its answer, in W2-7 and in the controls.
- **Answer 37c, at window 2.** The in-lock disk sampler of every run, and the harness's own writes, are no build, test
  or run; the session's own in-lock actions are recorded under answers 56a, 58a and 61a (below).
- **The verifiers (reading PR-W2-30).** Each judged stage's verifier retook its locked runs; their re-runs stay in
  scratch.
- **The stages' own faults and departures**, each recorded by its stage's fixer beside its output, nothing edited: W2-6's
  verifier's hash list of `verify-w26/` now verifies only through `zcat`, two of its files having been compressed by
  W2-8's disk step (`w2/stages/w2-8-controls/review-fixes-w28-2026-12-07.txt`, section 7); W2-7's census erratum, the
  census totals one too high in its counts (140 and 147, 149 and 162 are right;
  `w2/stages/w2-6-w2-7/review-fixes-w27-2026-12-07.txt`, section 6); the W2-7 fixer's notes on the stopped attempt's
  records, part J's in-run list and part J's guard checks (sections 2 to 5 there); W2-8's fixer's notes on control B's
  pid, the K2 row-name read, the D controls' empty rule-message folders and a base-line citation (its sections 1 to
  8); W2-8b's fixer's items (i) to (v) and its implementer's two departures (`w2/stages/w2-8b-part-a/fixer-notes-w28b.txt`,
  `session.log`), which answers 61a to 61c rule on.

### The owner's answers recorded at window 2's evidence

**The owner's answers 55a to 55c of 2026-12-07, quoted verbatim; each is the owner's own.** Asked 2026-12-07T13:08:22Z,
after W2-6's base run and W2-6b's listing and its dated note
([`w2/listing-r-c-h-note-2026-12-07.md`](w2/listing-r-c-h-note-2026-12-07.md)) were seen, while W2-7's after runs were
being taken and before any after output was seen. No rule file carries them; the listing and its script stay unchanged.

- 55a (Q-W2-21, window 2; asked 2026-12-07T13:08:22Z, after W2-6's base run and W2-6b's listing (3f50a08d, pushed 12:54:21Z) and its dated note were seen, while W2-7's after runs were being taken and before any after output was seen). Q: "Window 2's listing puts two test262 inputs, T041590 and T041591 (`\"\u{1F_639}\"` string escapes), in class H. The listing script's header says class H must exclude inputs the base already refused with code 2005 at that spot. The base did refuse both with 2005, but at the quote (column 1). The script compared the backslash (column 2), so the exclusion never fired. Which class should W2-9 judge them in?"
  Chosen: "Class R, per the header (Recommended)" - "Follow the script's stated intent: both are class R (base code 2005, row SL2, the library's refusal 2005:49:1). Counts become H 5, R 1,551. The guard mismatch is recorded. T040033 and T041519 stay class H as listed."
  Not taken: "Class H, as listed".
- 55b (Q-W2-22, same time and state). Q: "The listing puts a base refusal in class R only when the paired wide-path row is also a library refusal. 9,174 base refusals have an accepted paired row (9,021 sloppy, 96 module, 54 strict fallback, 3 raw) and are listed 'not in a class'. The rule text (R16b) has no such condition; the script fixed it before the base run, but it was not declared as a departure. 12-04c already admits 12,667 of the 12,915 'not in a class' inputs by row. How should W2-9 read this?"
  Chosen: "Keep the predeclared reading (Recommended)" - "Leave them 'not in a class' as the hashed script wrote them. W2-9 judges each move: rows of 12-04c admit most; any other move is read as a regression and brought to you."
  Not taken: "Class R with library row 'none'".
- 55c (Q-W2-23, same time and state). Q: "For class C, R16b:52 asks for each line to name its files. The listing names one pool per census instead (395 files inputs, 5,123 test262); its census-test line 'ConstructOutsideManifest|20' names no file and is likely to move under 54a. How should W2-9 judge census moves?"
  Chosen: "Per pool; 54a covers ConstructOutsideManifest (Recommended)" - "A census line's move is admitted when every file moving it is in that census's pool. ConstructOutsideManifest lines moving because the library's refusal comes first are admitted by kind under 54a. Anything else is a regression brought to you."
  Not taken: "Strict per-line rule".
  Consequence (session): W2-9 quotes 55a-55c verbatim in the bundle README's window-2 record and JSD-0088, beside the listing's dated note of 2026-12-07; the listing and its script stay unchanged (history not rewritten).

**The owner's answer 56a of 2026-12-07, quoted verbatim; it is the owner's own**, with the session's consequence and
disclosure as recorded; the in-lock action list is `w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt`, beside W2-7's
after run.

- 56a (Q-W2-24, window 2; asked 2026-12-07T13:41:56Z, while W2-7's locked runs were being taken and before any W2-7 output was seen). Q: "While W2-7's first locked run (window 2's judged after run, lock from 13:09:17Z) was running, the paper-only drafting agents the session started did small things on this machine, 13:13Z-13:33Z: copied three compiler .cs files into scratch and applied the drafted v05-v07 patch to those copies; used python3 to edit their own draft text files; ran one bash 'guard test' that sourced a draft library with its placeholders filled (it printed a line and exited). No build, no dotnet, no test, no bundle run; the run's tree untouched; part J's timed lock had not started. Separately, about 12:31-12:35Z, synthetic Python self-tests of the draft compare tools overlapped the start of the W2-6 verifier's independent re-take (not the judged base run, whose lock ended 12:16:53Z). Does W2-7's after run hold R0:80-81?"
  Chosen: "They conform, recorded (Recommended)" - "As in 37c: text edits, patch on scratch copies and a shell guard check are not a build, test or bundle run. The run holds R0:80-81. Every action and its time is recorded in the W2-7 and W2-9 evidence. The session runs nothing at all during the remaining locks."
  Not taken: "Retake W2-7's after run".
  Session consequence: the in-lock action list (from the drafting workflow wf_82f45182-406's transcripts) is kept at w2/ev/notes/session-in-lock-2026-12-07.txt; no session agent runs anything on this machine during any remaining locked run (W2-7's base-bytes and J, W2-8, W2-8b re-runs).
  Session disclosure (2026-12-07 ~14:30Z): the command that recorded 56a and wrote session-in-lock-2026-12-07.txt itself ran at 13:41:56Z, inside W2-7's after lock (13:09:17Z-14:12:37Z): a python3 read of the drafting transcripts and three file writes (common-rules-1118.md, w1plan/plan.md, w2/ev/notes/session-in-lock-2026-12-07.txt). Not a build, test or bundle run; recorded for W2-9 with 56a.

**The owner's answer 57a of 2026-12-07, quoted verbatim; it is the owner's own**; both outputs are `w2/after/checks.txt`
and `w2/after/checks-rerun.txt`, their masked comparison `w2/stages/w2-6-w2-7/checks-35c-masked-w27.txt`.

- 57a (Q-W2-25, window 2; asked 2026-12-07 ~14:30Z, after W2-7's runs ended and its implementer's report was seen, before W2-8 and W2-9). Q: "Answer 35c case in W2-7 (window 2's judged after run at 4e86bdb4). On the first `--checks` run, four value/ and value-flat/ differential rows failed on a NaN sign: bytecode 7ff80000.1, value fff80000.0, the same pattern as W1-2's 35c case. Per 35c, the same binaries were rerun once: all 759 rows passed. Masked, the two outputs differ only in those 4 rows and the summary. The base run at 2e41affb passed all its checks rows first time. How should W2-9 read part S/checks?"
  Chosen: "Read the rerun, record the flake (Recommended)" - "W2-9 judges --checks on the same-binary rerun (759 passed). The first run's 4 NaN-sign rows are recorded as the known 35c flake, with both outputs, in the README and JSD-0088. No new noise kind."
  Not taken: "Judge the first run"; "Investigate before W2-9".

**The session's readings (y) and (z) of 2026-12-07**, each the session's, not the owner's, quoted verbatim as recorded;
their records are `w2/stages/w2-6-w2-7/stop-w27-base-bytes-1.txt` with `w2/first-takings/base-bytes-stop1/`, and
`main-moved-w27.txt` with `main-moved-w27-activity.tsv`.

- Session readings (2026-12-07, W2-7), each [S] with the alternative not taken:
  (y) The base-bytes run's floor stop (exit 3 at 8191 < 8192 MiB, nothing written) and its retake after compressing 39 files under the brief's Disk section conform: the brief allowed compression when a run cannot meet its floor; the retake used the same hashed scripts and its base archive's content-sha256 equals W2-6's (3b170aa6). Not taken: put it to the owner.
  (z) main moved by the owner's direct push 4e86bdb4 -> c95834e9 at 13:56:30Z (one parent; 10 files under Broiler.VM.HyperV; no part of window 2). The hold (PR-W2-7h) is the session's reading, which no record reserves to the owner; base 2e41affb and after 4e86bdb4 are unchanged, 4e86bdb4 remains the only first-parent commit carrying window 2, and no run read c95834e9. W2-9 records it and merges the evidence branch into main as a true merge over it. Not taken: ask the owner whether the hold was broken.

**The owner's answers 58a and 58b of 2026-12-07, quoted verbatim; each is the owner's own**, with the session's note of
the same stage; their records are `w2/stages/w2-8-controls/session-w28.log` and `review-fixes-w28-2026-12-07.txt`.

- 58a (Q-W2-26, window 2; asked 2026-12-07 ~18:15Z, after W2-8's six controls ran and its fixer's note was seen, before W2-8's verifier finished and before W2-9). Q: "Control B in W2-8: during B's locked run (16:59:20Z-16:59:53Z), between 16:59:25Z and 16:59:35Z, the implementer read four gate files (it checked pid 3262, the setsid parent recorded in run-all.pid, while the real run pid 3264 was running). Reads only: no build, test or run, nothing written into the control's outputs. B-1 to B-7 all passed. Does control B hold R0:80-81 for W2-9?"
  Chosen: "Conforms, recorded (Recommended)" - reads by the session's agent are not a build, test or bundle run (the 37c / 56a form); W2-9 imports W2-8's B as taken, and records the in-lock reads with their times (notes-c/session-w28.log, review-fixes-w28-2026-12-07.txt). The verifier's own B retaking in its own lock (gate PASS 18:52:55Z) reproduced B's outputs byte for byte under the masks.
  Not taken: "Retake B under -again"; "Use the verifier's B".
- 58b (Q-W2-27, window 2; asked with 58a). Q: "Control K2's revert check: R-3a/R-3b read the two wide-lowering rows and the summary '759 checks passed'. The patched build's --checks failed one slice row ('the lowering is deterministic'), which the predeclared text reads as data (K2-3), and the revert check names no slice row. Should the revert check also read the slice row?"
  Chosen: "Checks stand as written (Recommended)" - R-3a/R-3b are judged as predeclared; W2-9 records that the reverted run's '759 checks passed' (every row passed) also covers the moved slice row.
  Not taken: "Add the slice row as R-3c".
- Session note (2026-12-07, W2-8): the implementer's read of K2's failing-row name from checks.log after the runs, outside any lock and beyond shown.txt/revert.txt, is recorded as a departure from the brief (review-fixes-w28-2026-12-07.txt); the name is kept out of the records. Not put to the owner (no control's reading turns on it). Lesson for later stages: launch with `setsid -w` or have the script write `$$` to its pid file.

**The owner's answers 61a to 61c of 2026-12-07, quoted verbatim; each is the owner's own**, with the session's
disclosure they answer; `c4-rows.txt` is moved into this bundle with `w2/stages/w2-8b-part-a/` (SHA-256 `7ccbb17b...`),
and `hashes-post-corrections.sha256` is kept beside `hashes-post.sha256` there.

- Session disclosure (2026-12-07, W2-8b): at 20:43:00Z, inside W2-8b's a-after lock (20:41:13Z-20:44:22Z), the session ran one read-only shell command (ls, grep of the plan's headings, stat and a grep of /proc/locks) without first checking the gate. No build, test or run; nothing written. Recorded for W2-9 with W2-8b's departures.
- 61a (Q-W2-28, window 2; asked 2026-12-07 ~21:20Z, after W2-8b's runs and its verifier were seen, before W2-9). Q: two read-only actions under a W2-8b lock: the session's read-only shell command at 20:43:00Z inside a-after's lock (20:41:13Z-20:44:22Z), and the verifier's reads of its gate log and stderr and two folder listings at about 21:08:06Z inside its base lock. Do W2-8b's locked runs hold R0:80-81?
  Chosen: "Conform, recorded (Recommended)" - the 56a/58a form: reads are not a build, test or bundle run; W2-9 records both with their times; the re-runs stand as taken.
  Not taken: "Retake a-after and v-base".
- 61b (Q-W2-29; asked with 61a). Q: fixer item (iii), the implementer's un-predeclared read at 20:44:56Z (outside any lock) of c8-native.report.gz's manifest, form and allowance header lines.
  Chosen: "Accept as recorded (Recommended)" - a departure from the predeclared text, recorded; the re-run tables stand.
  Not taken: "Retake both re-runs".
- 61c (Q-W2-30; asked with 61a). Q: fixer items (i) state.sh ran before it was hashed; (ii) the self-test ran twice; (iv) c4-rows.txt outside the layout's path (sha256 7ccbb17b); (v) the stale post-hash.txt entry in hashes-post.sha256, covered by hashes-post-corrections.sha256.
  Chosen: "Accept all four as recorded (Recommended)" - W2-9 records each; (iv) moves the file into the layout with its hash; (v) keeps the correction list beside the list.
  Not taken: "Accept, but W2-9 writes a fresh hash list over the bundle"; "Retake the base answers with a hashed state.sh and rerun the self-test once first".

### Left to the owner

*(Added 2026-12-07, at W2-9; it adds no reading and moves no verdict.)*
1. **Part S's census lines** (`w2/stages/w2-9-judgement/readings-addendum-2026-12-07.md`, item 1). Both census outputs
   move at window 2, and some moved lines are no row of the list of record of 2026-12-04c; answer 55c admits such a line
   "when every file moving it is in that census's pool", and with no per-file census reading S7 bounds the files moving
   a line by the B4 reports, under which files outside the pools also move (each refused at both commits, its B4 move
   admitted by its own row of the list). The options, none taken: (a) read the files moving a line as those whose
   census entry can move (a file outside its pool parses at both commits, so it moves a line only by its construct
   counts, which the list holds by row), a reading written after the data were seen; (b) a dated rule file admitting the
   moved census lines by row, weaker evidence; (c) part S read NOT MET; (d) hold for a per-file census of both commits.
   Part S's reading waits for the answer.
2. **Part J's two workloads** (the addendum, item 2). D exceeds N for `expressions` and `literals` at window 2, and part
   J admits no class. The options, none taken: (a) part J read NOT MET, as bundle sjl-13-001's part J reading says a
   bundle reads such a result, with no speed claim; (b) a dated rule file admitting the two workloads, weaker evidence;
   (c) hold. Part J's reading waits for the answer.
3. **Each reading of W2-9**, the session's, is the owner's to confirm or overturn; the ones a part turns on: V1 (a
   verdict on window 2's runs alone would leave window 1's readings out); S2 and S2a (a stricter class R or H after
   answer would move rows from the classes to the list of record, which holds most of them); S3 (each dated file against
   its own list would apply T051350's superseded row); S4 and H1 (pairing rows by their whole text would unpair every
   row that prints a count or a time, though no verdict moves); C2 (the determinism tool's B1/B3 output alone would not
   read B4).
4. **The weaker-evidence question of the dated files of 2026-12-04, -04b and -04c** (part S): as the note of 2026-12-04
   leaves it.
5. **The flags of the window-2 readings put before the owner as information** (PR-W2-2's narrowing, PR-W2-9's p9,
   PR-W2-16, PR-W2-27 and the MR1 observation): still information; no run reads them.

### What remains after window 2

The owner's answers to items 1 and 2 above, and parts S and J read on them; then this evidence's merge, which ends the
hold of reading PR-W2-7h; v05 to v07's own change after it (answer 40a); SJL-15.5 in Broiler.JS; SJL-15.6 and SJL-15's
exit reading; Broiler.JS's records note on Broiler.VM's merges (plan W2-10). Nothing here is declared met or accepted.

### Notes after the review of the evidence head `2ed2642a` (2026-12-07)

*(Added 2026-12-07 by W2-9's fixer, after the evidence head `2ed2642a` was pushed and reviewed; every text above is
left as written, and each note quotes what it corrects. No note takes a reading, moves a verdict or changes a rule's
words. What review found after the judgement is in a second hashed addendum,
[`w2/stages/w2-9-judgement/readings-addendum-2-2026-12-07.md`](w2/stages/w2-9-judgement/readings-addendum-2-2026-12-07.md),
SHA-256 `1428630d21ed45fc744dd4f8e6065cfcb0f053377f30c61b85fae96bd9c06e9c`, hashed at 2026-12-07T22:54:42Z.)*

1. **Part S, answer 55a's two inputs.** The part S section above reads "class R for the rows whose after list is the
   library's refusal the listing names (answer 55a's two inputs, T041590 and T041591, read in class R, show no
   difference)". That is wrong: both differ at window 2, in their message alone. Each is refused at both commits with
   one diagnostic whose code and place are the library's refusal 2005 at 49:1, the one answer 55a names, and its message
   moves from the slice path's to the library's; reading S2 reads class R's message as the after report gives it, so
   both are admitted in class R, and `w2/after/judgement/parts/b4-differences.tsv` counts them there (admitted by `R`,
   "library 2005:49:1 (55a)"). No admission and no count moves (the addendum's item 1).
2. **The answers this bundle records.** The paragraph under "The readings W2-9 took" cites "answers 40a to 61c and
   readings (q) to (z)". Those ranges take in answers that are not this bundle's: 42a to 42c, 44a and 44b, 48a to 48d,
   50a to 50c and 53a and 53b, SJL-15.5's, and 59a to 60d, SJL-15.5's and the v05 to v07 change's, which this bundle
   does not record; and readings (s) to (u), SJL-15.5's. Read it as `readings.md` names them: answers 40a to 40c, 43a to
   43d, 45a to 45d, 47a to 47d, 49a, 51a to 51c, 52a and 54a (before any run of window 2), 55a to 58b and 61a to 61c, and
   readings (q), (r) and (v) to (z).
3. **The MET lines, by line.** The part sections above cite the latest revision's change by file and change number;
   their lines are: part A, `decision-rule-area-revised-2026-11-23.md:95-97` (change 3); part S,
   `decision-rule-area-revised-2026-11-16b.md:56` (change 1), `decision-rule-area-revised-2026-12-04.md:212-214`
   (change 4) and `decision-rule-area-revised-2026-12-04c.md:221-222` (change 2); part D,
   `decision-rule-area-revised-2026-11-16.md:152-163` (change 7, its MET line; change 6, its controls, at `:146-151`);
   part H, `decision-rule-area-revised-2026-11-16.md:170-171` (change 8); part J's exception,
   `decision-rule-area-revised-2026-11-30.md:108` (change 5). Parts B, C, F, I and J give R0's line above.
4. **Readings with no alternative.** Rows A4, B4, B5, S1, S-control, C1, D1, D2, F1, T1, H1, H2, I1 and J1 of the hashed
   `readings.md`, and its row on the walk of `hashcheck-2.py`'s form, give no alternative not taken. The readings table
   above shows "counting rows the window added" for H1 and H2 and "a speed claim" for J1 in its "Not taken" column; both
   were written after the hash, with this section, are in no hashed file, and are read as "none". Each of these rows is
   the owner's to confirm or overturn ("Left to the owner", item 3).
5. **Part A's read script.** `parta-reads-w2.py` was changed at 22:12:27Z, after part A's read began at 22:11:59Z
   ([`judgement-times.txt`](w2/stages/w2-9-judgement/judgement-times.txt)), in how it reads the binaries log ("one line
   per list"); its first version and that version's output were not kept, unlike answer 38a's form, and the change was
   recorded only in the script-hash log ([`scripts.sha256`](w2/stages/w2-9-judgement/scripts.sha256)). Whether the first
   version read A1 complete is not known. Part A's reading does not rest on the second version alone: each binaries log
   states its own count of lists and distinct lists, and W2-8b's `w2/after/parta-comparisons/completeness.txt`, written
   before W2-9, reads one distinct list in each form at each commit, as the second version does (the addendum's item 2).
6. **The final check.** Its scripts (`final-w2.sh`, `final-w2-steps.sh` and its first version, `manifest-check-w2.py`),
   with the correction note on its first taking, are now kept in
   [`w2/after/judgement/scripts/`](w2/after/judgement/scripts/), as W1-9 kept its own; W2-9's script-hash log and
   [`judgement-times.txt`](w2/stages/w2-9-judgement/judgement-times.txt) are in `w2/stages/w2-9-judgement/`. It was taken
   twice where the brief asks for one locked run (the note above of 2026-12-07, after the first final check), and reading
   I-check's archive grew between the takings; the measured disk figures of both takings are in the addendum's item 4.
   With these files added, the check is taken again, whole, in its own lock, at the evidence head that carries them and
   the regenerated `manifest.json`. W2-9's `manifest-w2.py` now writes each part's reading over both windows without
   saying its scope twice; its first version is kept beside it.
7. **The import's lists.** [`w2/after/judgement/import/moves-note-2026-12-07.md`](w2/after/judgement/import/moves-note-2026-12-07.md)
   says what `moves.tsv`'s `lists-sha256` column holds and which list covers each of the six moves whose before-and-after
   check found no list; `w2/stages/w2-6b-listing/listing-in/sources.txt` is named by no hash list, and is covered by the
   import's blob check and `manifest.json` alone. The final check reads window 1's hash lists as W1-9's `hashcheck-2.py`
   read them, so window 1's coverage is W1-9's and is unchanged (the addendum's item 4).
8. **"Left to the owner", item 2, part J.** Option (a), part J read NOT MET with no speed claim, is what the rule's own
   reading prescribes: R0's part J adopts bundle `sjl-13-001`'s part J readings, which say "with several workloads, a
   NOT MET under no change is likely, and the bundle reads it so". W2-9 held the part as a difference in no class, as
   the brief's decision point asks; the hold is caution, not a gap in the rule.
9. **"Left to the owner", a sixth item: the hosted `run.json` files.** The four window-2 `run.json` files
   (`w2/base/hosted/`, `w2/after/hosted/`, and `w2/stages/w2-8b-part-a/hosted-dl/base/` and `after/`) are GitHub's full
   REST records as downloaded and carry the repository owner's account name; window 1's were trimmed. They are
   retained outputs, imported unchanged and already pushed on the evidence branch. Whether to keep them, or trim them
   with a recorded departure before the merge, is the owner's.

## Window 2: the owner's answers 62a to 62d, part J read, part S held again (2026-12-08, W2-9b)

*(Noted 2026-12-08, on the branch `sjl-15-001-w2-evidence` at its evidence head `70d30326`, after the owner's answers
62a to 62d of 2026-12-08 and before the evidence merges; every section above, the notes of 2026-12-07 among them, is
left as written.)* Stage W2-9b reads part J on answer 62b and applies answer 62a to part S's census. **Part J is read
NOT MET on the retained runs of both windows**, with no speed claim. Applying answer 62a found files of the census whose
parse at both commits the retained outputs do not show, among them files they show the after commit's census cannot
parse, so **part S is not read here either**: its census lines go back to the owner ("Left to the owner", item 1,
below). No run of the rule was taken; nothing is accepted.

### The owner's answers 62a to 62d, quoted verbatim

Asked after W2-9's judgement, its review, its fixer's notes and its verifier were seen (evidence head `70d30326`), and
recorded at 2026-12-08T05:17Z, before the evidence merges. No rule file carries them; none changes a rule's words. Each
is the owner's own:

- 62a (Q-W2-31, window 2 part S; asked after W2-9's judgement, review, fixes and verifier were seen (head 70d30326), answer recorded 2026-12-08T05:17Z, before the evidence merge). Q: "W2-9 held part S (bundle sjl-15-001, window 2), and part S is otherwise clean: every one of the 33,874 B4 differences is in class H, class R or a list-of-record row, with none outside. The open point is 148 census lines (76 census-inputs, 72 census-test) that move but are no row of the 2026-12-04c list. Answer 55c admits a census line only when 'every file moving it is in that census's pool'. No run gives a per-file census, and 28,687 moved files lie outside the pools. Each of them is refused at both commits, its own B4 move is admitted by its own list row, and it carries admission codes at both commits, so it parsed at both. How should part S be read?"
  Chosen: "(a) Read as files that can move (Recommended)" - "A reading taken after the data were seen, recorded as weaker evidence. An out-of-pool file parses at both commits, so it can move a census line only through its construct counts, and the list holds those files by row. A line moved by pool files and listed census files is admitted under 55c. Part S is read on the same retained runs."
  Not taken: "(b) Dated rule file by row"; "(c) Part S NOT MET"; "(d) Hold for a per-file census".
- 62b (Q-W2-32, window 2 part J; asked with 62a). Q: "W2-9 also held part J (the measurement, window 2). Every lane's condition passes and there is one effective-configuration line. Four workloads have D <= N, but two do not: 'expressions' (D 2.691 against N 1.488 ms) and 'literals' (D 2.584 against N 0.421 ms). The MET line is 'for every workload D <= N', and it admits no class. Part J adopts sjl-13-001's reading: 'a NOT MET under no change is likely, and the bundle reads it so.' How should part J be read?"
  Chosen: "(a) Part J NOT MET (Recommended)" - "This is what the rule's adopted reading prescribes: part J reads NOT MET over both windows, and no speed claim is made (PR-14), as in sjl-13-001."
  Not taken: "(b) Dated file admitting the two"; "(c) Hold".
- 62c (Q-W2-33; asked with 62a). Q: "Window 2's four hosted run.json files (the GitHub REST run records, under w2/base/hosted, w2/after/hosted and w2-8b-part-a/hosted-dl) were imported unchanged as retained outputs. They carry the GitHub account name of whoever dispatched the runs; window 1's copies were trimmed. The repository is public and the evidence branch is already pushed. Removing the name from git history would need a force push, which the rules forbid. The same name is already shown publicly on those runs' GitHub Actions pages. What should happen to these files?"
  Chosen: "Keep unchanged (Recommended)" - "Leave the retained outputs as imported, and record the flag in the README's 'Left to the owner' list. The name is already public on the runs themselves, and a trim could not remove it from the branch's history."
  Not taken: "Trim at head, a departure".
- 62d (Q-W2-34; asked with 62a). Q: "W2-9 recorded several items and left them to you: (1) 15 readings with no alternative not taken (A4, B4, B5, S1, S-control, C1, D1, D2, F1, T1, H1, H2, I1, J1, and the hashcheck walk), plus three alternatives (for H1/H2 and J1) written after the hash and now read as 'none'; (2) parta-reads-w2.py was changed 28 s after part A's read began, and v1 was not kept. A1 also stands on the binaries logs' own '5 lists, 1 distinct'; (3) the final check was taken three times, not once: the first at 7bf6e201 lacked the register folders (K3/K4), the second passed at 2ed2642a, and the third passed at 70d30326 after the review fixes. The verifier's own retake at 70d30326 also passed; (4) the dated rule files of 2026-12-04, -04b and -04c were written after window 1's part-S data were seen, so they are weaker evidence for part S. How should these stand?"
  Chosen: "Accept all as recorded (Recommended)" - "(1) The readings are confirmed as written. (2) and (3) are recorded departures. (4) The three dated files are named as weaker evidence for part S, as they themselves say. No retake is needed, and the PR merges with these in its README notes."
  Not taken: "Retake part A's read first"; "Overturn some readings".

The session's consequence, recorded with them (the session's words, not the owner's):

> Session consequence: a stage W2-9b writes parts S and J's readings on 62a and 62b into the bundle (dated README section quoting 62a-62d verbatim, manifest readings, JSD-0088/milestone/ledger dated notes, PR body), retakes the final check in one locked run at its head, and pushes; then the session opens the PR and merges it.

### Part J: read NOT MET on the retained runs of both windows (answer 62b)

"MET if and only if every lane's condition passes, every effective-configuration line is identical, and for every
workload D <= N." (`decision-rule-area.md:292`, unchanged by the ten revisions; "admitted difference classes: none" at
`:291`.) At window 2 no exception applies: the exception of `decision-rule-area-revised-2026-11-30.md:108` (change 5)
names window 1 only.
- **Window 1**: read MET on its retained runs, limited to them (the section of 2026-12-03).
- **Window 2** ([`w2/after/judgement/partj/partj-reads.txt`](w2/after/judgement/partj/partj-reads.txt), from
  `measurement/w2/measurement/summary.txt`): every lane's condition passes, one effective-configuration line is seen,
  and D <= N holds for four of the six workloads; for `expressions` and `literals` D exceeds N. So window 2's runs do
  not meet the line.
- **The reading.** R0's part J takes its readings from bundle `sjl-13-001`'s part J (`decision-rule-area.md:289`),
  which read: "with several workloads, a NOT MET under no change is likely, and the bundle reads it so"
  (`docs/evidence/sjl-13-001/decision-rule-area.md:334`). Part J admits no class, so the two workloads are read as the
  line reads them, and by reading V1 a part whose window-2 runs do not meet its line reads NOT MET over both windows, as
  answer 62b's chosen text says: "This is what the rule's adopted reading prescribes: part J reads NOT MET over both
  windows, and no speed claim is made (PR-14), as in sjl-13-001."
- **No speed claim** (reading PR-14): the lane is not controlled, and nothing here says the slice path or the lowering
  compiles more slowly or faster, on this machine or another.

### Part S: answer 62a applied; not read here; held for the owner

The MET line is the one the part sections of 2026-12-07 quote: R0's `decision-rule-area.md:177` as
`decision-rule-area-revised-2026-11-16b.md:56` (change 1) revises it, with `decision-rule-area-revised-2026-12-04.md:212-214`
(change 4) and `decision-rule-area-revised-2026-12-04c.md:221-222` (change 2). Window 1's reading of 2026-12-03 stands
(no difference in B4 or the census).
- **How answer 62a was applied.** Before any census line was attributed, W2-9b wrote and hashed
  [`w2/stages/w2-9b-judgement/applying-62a.md`](w2/stages/w2-9b-judgement/applying-62a.md) (SHA-256
  `39d2a91a1296edef4acb83656b13cb5f4c77df9f76aa01cf0a0b5f05c8667a56`, hashed at 2026-12-08T05:44:15Z): what the census
  is by its source (`SliceConstructCensus.TakeOnTheDeclaredStack`, `SliceConstructCensus.Options`, `JsFrontend.Request`,
  `Program.Census` and `Program.Curve`, and `identity` in `eng/compare-parse-corpus.py`), how each kind of census line
  moves, and how 62a's two premises are checked: (P1) every file outside its census's pool parses at both commits, shown
  by its slice lists (an accepted outcome or an admission code, under the Script goal the census reads), and (P2) such a
  file moves a line only through its construct counts, the files whose counts move being the list's census-file rows.
  Its readings P1-a to P1-d and P2-a each name the alternative not taken. The script it names,
  [`census-62a-w2.py.txt`](w2/after/judgement/scripts/census-62a-w2.py.txt), was hashed before it ran
  ([`scripts.sha256`](w2/stages/w2-9b-judgement/scripts.sha256)); its output is
  [`w2/after/judgement/parts/census-62a.txt`](w2/after/judgement/parts/census-62a.txt) with `census-62a.tsv` (one row per
  line) and `census-62a-files.tsv` (the files not shown).
- **P2, by the census's own definition, holds for every kind** the 148 lines hold (`#`, construct, constructs-needed,
  rank and first-refusal lines) for a file the census parses at both commits: such a file moves the `#` lines' last
  counts, a construct, needs or rank line only through its occurrences and kinds, and no first-refusal line. The census
  reads no B4 diagnostic but a parse's first refusal, so a B4 list that changes by static-semantic, admission or lowering
  codes moves no census line by itself; a file the census refuses at both commits moves first-refusal lines only. That
  the files whose counts move are the list's census-file rows is answer 62a's own words; no retained output gives a
  per-file census to check it file by file.
- **P1 is not shown in either census**, so every one of the 148 lines is marked for the owner:
  - in `census-test`, module-goal test files outside the pool: the census reads each under the Script goal, their slice
    lists are the Module goal's parse, and those naming the construct Export at the base are refused by the library
    under the Script goal at the after commit (the after output holds `ModuleDeclarationOutsideModuleGoal` and no `Export`
    line), so they move from parsed to not parsed, other than through their construct counts; the listing paired each
    module-goal input with its B1 `module` row, so its pool does not name them;
  - in `census-inputs`, two generated programs refused at both commits by the lowering alone (2301 and 2302), whose
    after parse the hashed method's terms do not show; a reading found after the output, P1-e (a lowering code at the
    after commit shows the library's parse there), would show it, and is the owner's.
  The counts and the files are in `census-62a.txt` and `census-62a-files.tsv`, and the hashed addendum
  [`w2/stages/w2-9b-judgement/addendum-2026-12-08.md`](w2/stages/w2-9b-judgement/addendum-2026-12-08.md) (SHA-256
  `5273981eaea22c33dbe2dc1195470c831fb97796e452a5d74b48534c9d8b27e2`, hashed at 2026-12-08T05:49:25Z) sets them out.
- **W2-9's two files** ("all but two in their base list"): `T040857` and `T041835`, both module-goal `_FIXTURE` inputs
  whose base list is one `2205`, the slice static semantics' check, which runs only over a tree the slice parser built;
  that shows their base parse under the Module goal, and nothing shows the census's Script-goal parse of either (the
  addendum, item 2).
- **Everything else part S reads at window 2 stands** as W2-9 read it, with the note of 2026-12-07 on answer 55a's two
  inputs: every B4 difference is in class H, class R or a row of the list of record, none outside them; the `--checks`
  rows; the control.
- **The dated rule files of 2026-12-04, -04b and -04c are weaker evidence for part S** (answer 62d, item 4): each was
  written after window 1's part S data were seen, as each says of itself. Answer 62a's reading is weaker evidence too,
  as it says ("A reading taken after the data were seen, recorded as weaker evidence"), and so would any answer to item
  1 below be.

### The held lines of 2026-12-07, as they now read

*(Dated note of 2026-12-08; the lines quoted are left as written above.)*
- The section's opening "**Two parts are not read here**: part S and part J each turn on a question that is the owner's,
  set out below ("Left to the owner"), and their readings wait for the owner's answers." Part J is now read (above);
  part S is still not read, its question now answer 62a's application.
- The readings table's rows "| S, the slice corpus | **not read here**: held for the owner ("Left to the owner", item 1)
  | …" and "| J, the measurement | **not read here**: held for the owner ("Left to the owner", item 2); no speed claim |
  …", and the paragraph "Parts S and J are not read here." Part J now reads **read NOT MET on the retained runs of both
  windows** (answer 62b); part S stays **not read here**, held for the owner on item 1 below.
- The headings "#### Part S: not read here; held for the owner" and "#### Part J: not read here; held for the owner; no
  speed claim", with their last items ("That is the owner's question of item 1 below, and part S's reading waits for its
  answer." and "That is the owner's question of item 2 below, and part J's reading waits for its answer."). Part J's
  reading is the one above; part S's still waits, on item 1 below.
- "Left to the owner" of 2026-12-07, items 1 to 5, and the note of 2026-12-07 numbered 9 (the hosted `run.json` files):
  answered by answers 62a to 62d as quoted above, and restated below.
- "What remains after window 2": "The owner's answers to items 1 and 2 above, and parts S and J read on them" now reads
  as "What remains" below.

### Answer 62d's items, as recorded

- **Confirmed** (item 1): the readings of W2-9's hashed `readings.md` that give no alternative not taken (rows A4, B4,
  B5, S1, S-control, C1, D1, D2, F1, T1, H1, H2, I1 and J1, and its row on the walk of `hashcheck-2.py`'s form) are
  confirmed as written, and the three alternatives written after the hash (for H1, H2 and J1, note 4 of 2026-12-07) read
  "none".
- **Recorded departure** (item 2): `parta-reads-w2.py`'s second version was written after part A's read began, and its
  first version was not kept (note 5 of 2026-12-07).
- **Recorded departure** (item 3): W2-9's final check was taken three times, not once (at `7bf6e201`, `2ed2642a` and
  `70d30326`; note 6 of 2026-12-07). W2-9b's own final check is a fourth taking, in one locked run at the head that
  carries this section.
- **Named as weaker evidence** (item 4): the dated rule files of 2026-12-04, -04b and -04c, for part S, as they
  themselves say (above).

### W2-9b's own departures and readings

- Before `applying-62a.md` was written the stage had read W2-9's census outputs and taken three counts by hand,
  disclosed in that file's section 0 (the module-goal inputs outside `census-test`'s pool among them).
- `census-62a-w2.py` stopped once on its own fault (an accepted B4 row's note read as messages), writing nothing, and was
  corrected (v2); a third version, written after v2's output was seen, adds information only (W2-9's two files sought at
  any goal; reading P1-e marked, not applied), its verdict columns equal to v2's. Both earlier versions are kept beside
  it (answer 38a's form; the addendum, item 5).
- The session's readings of this stage, each with its alternative: P1-a to P1-d and P2-a (in `applying-62a.md`); P1-e,
  found after the output, is not taken and is the owner's.

### Left to the owner (restated, 2026-12-08)

1. **Part S's census lines under answer 62a's application** [O]. Answer 62a admits a line "moved by pool files and
   listed census files"; in `census-test` module-goal test files outside the pool, which the census reads under the
   Script goal and the library refuses there at the after commit when they hold a module declaration, move lines other
   than through construct counts, and in `census-inputs` two lowering-refused programs' after parse is not shown by the
   hashed terms. The brief's options, none taken: (a) part S read NOT MET on those lines; (b) a dated rule file admitting
   them by row, weaker evidence (the module-goal files' move is the one R16b's class C names, "a file SliceParser parsed
   that the library refuses", which the listing's pool does not name); (c) hold. With it, whether reading P1-e stands
   for `census-inputs`.
2. **The hosted `run.json` files** (answer 62c, "Keep unchanged"): the four window-2 `run.json` files
   (`w2/base/hosted/`, `w2/after/hosted/`, and `w2/stages/w2-8b-part-a/hosted-dl/base/` and `after/`) carry the GitHub
   account name of whoever dispatched the runs, where window 1's copies were trimmed; they stay as imported, the flag
   recorded here as answer 62c decides.
3. **W2-9's readings that answer 62d does not name** (V1, S2, S2a, S3, S4 and C2, each with its alternative) and W2-9b's
   (P1-a to P1-d, P2-a): the session's, the owner's to confirm or overturn.
4. **The flags of the window-2 readings put before the owner as information** (PR-W2-2's narrowing, PR-W2-9's p9,
   PR-W2-16, PR-W2-27 and the MR1 observation): still information; no run reads them.

### What remains

The owner's answer to item 1 above and part S read on it; then this evidence's merge, which ends the hold of reading
PR-W2-7h; v05 to v07's own change after it (answer 40a); SJL-15.5 in Broiler.JS; SJL-15.6 and SJL-15's exit reading;
Broiler.JS's records note on Broiler.VM's merges (plan W2-10). Nothing here is declared met or accepted.

### Notes after the review of the evidence head `29f53dda` (2026-12-08)

*(Added 2026-12-08 by W2-9b's fixer, after the evidence head `29f53dda` was pushed and reviewed. Every text above is
left as written, and each note quotes what it corrects. No note takes a reading, marks or unmarks a census line, moves
a verdict or changes a rule's words. What review found in answer 62a's application is in a second hashed addendum,
[`w2/stages/w2-9b-judgement/addendum-2-2026-12-08.md`](w2/stages/w2-9b-judgement/addendum-2-2026-12-08.md), SHA-256
`bdc93684d932455f3ebb1027760fc31aad9a2f0549ddc653a23244f150f8b0ba`, hashed at 2026-12-08T06:15:18Z. Its counts come
from [`census-62a-review-checks-w2.py.txt`](w2/after/judgement/scripts/census-62a-review-checks-w2.py.txt), hashed
before it ran ([`fixer-scripts.sha256`](w2/stages/w2-9b-judgement/fixer-scripts.sha256)), whose output is
[`w2/after/judgement/parts/census-62a-review-checks.txt`](w2/after/judgement/parts/census-62a-review-checks.txt).
`census-62a.txt`, `.tsv` and `-files.tsv` stay as `census-62a-w2.py` wrote them.)*

1. **Part S, `census-inputs`' 76 lines.** The part S section above reads "in `census-inputs`, two generated programs
   refused at both commits by the lowering alone (2301 and 2302), whose after parse the hashed method's terms do not
   show", and "Left to the owner", item 1, reads "in `census-inputs` two lowering-refused programs' after parse is not
   shown by the hashed terms" and "With it, whether reading P1-e stands for `census-inputs`." Those words leave out where
   the mark comes from. `census-inputs`' 76 lines are [O] only because of two choices of the hashed method, taken
   together.
   - The first is reading P1-c, which checks every file outside the pool. Its alternative not taken is the brief's own
     wording of P1, "every B4-moved file outside the census's pool". Under that wording, `census-inputs`' premise holds:
     its 1,269 B4-moved files outside the pool are 3 census-file rows and 1,266 files shown to parse at both commits.
     `V000001` and `V000002` are not B4-moved.
   - The second is the hashed method's standard at the after commit, which leaves out the lowering codes (2301-2303).
     The method takes those codes as showing the parse at the base (P1-d), and gives no reason for the difference.
   Under either alternative, the 76 lines are admitted under answer 62a. The retained reports in aggregate fit both
   programs parsing at the after commit, but they do not show it file by file (the second addendum, item 1). So for
   `census-inputs` the owner has two questions beside the brief's options (a) to (c), and neither is decided here:
   (i) whether P1-c's alternative, the brief's B4-moved wording, stands; (ii) whether reading P1-e stands. Either answer
   is a reading taken after the data were seen, and so is weaker evidence.
2. **Part S, `census-test`'s 72 lines.** These do not rest on reading P1-c. Of the 327 module-goal files outside the pool
   whose base B4 list names the construct Export, 148 are B4-moved. They are shown not to parse at the after commit in
   the census:
   - the files whose base B4 list names Export are the 327, 85 module-goal pool files and 2 script-goal pool files, 414
     in all, which equals the base line `Export|414|735`;
   - the after output has no `Export` line;
   - the library refuses a module declaration under the Script goal (reading P1-b).
   So P1 fails for `census-test` under the brief's own B4-moved wording too, and reading P1-e does not touch it (the
   second addendum, item 2). The 148 are files; the number equals the count of census lines only by chance.
3. **Reading P1-a's exception.** P1-a reads 2104 as an admission code that shows a parse. A 2104 whose message is a
   decorator's ("a decorator is not admitted by the declared feature manifest") is not one. It is the tokenizer's
   refusal at the base, and the library's refusal at the after commit, and it shows no parse (both outputs hold
   `ConstructOutsideManifest|20`). The 20 such files are `census-test` pool files with 2104 alone at both commits, not
   B4-moved. So no count, line or verdict changes, and `applying-62a.md` stays as hashed (the second addendum, item 3).
4. **W2-9's two files.** The part S section above names `T040857` and `T041835`. Add: they were found by
   `census-62a-w2.py` v3, written after v2's output was seen. v2, the version the hashed method names, sought them at the
   script goal only and found none (the second addendum, item 4).
5. **62a's 28,687.** Answer 62a's question counts 28,687 moved files outside the pools. `census-62a.txt` counts 1,269 and
   27,417 census `.js` files, 28,686. The difference is one `.mjs` input that W2-9 counted under `census-inputs` (its
   1,270) and that the census does not read. No line moves (the second addendum, item 5).
6. **"Left to the owner", item 3.** It reads "**W2-9's readings that answer 62d does not name** (V1, S2, S2a, S3, S4 and
   C2, each with its alternative) and W2-9b's (P1-a to P1-d, P2-a)". That reads as the whole list, and it is not:
   W2-9's hashed `readings.md` holds other readings with an alternative outside answer 62d's list, A1, A3, B1 and S7
   among them. Read it, in the form of item 3 of 2026-12-07, as: each other reading of W2-9 and W2-9b is the owner's to
   confirm or overturn; the ones a part turns on are V1, S2, S2a, S3, S4 and C2 (W2-9), and P1-a to P1-d and P2-a
   (W2-9b).
7. **The held lines of 2026-12-07, two more.** The note above, "The held lines of 2026-12-07, as they now read", also
   covers these two:
   - "two questions for the owner, which hold parts S and J (below)", under "The readings W2-9 took". Part J's question
     is answered by answer 62b. Part S's is answered by answer 62a, and its application puts part S back to the owner.
   - Note 8 of the notes after the review of `2ed2642a`, "'Left to the owner', item 2, part J. Option (a), part J read
     NOT MET with no speed claim, is what the rule's own reading prescribes". Answer 62b took that option.
8. **The final check and the head.** "Answer 62d's items, as recorded" above reads "W2-9b's own final check is a fourth
   taking, in one locked run at the head that carries this section". That taking was at `29f53dda`. These notes'
   commits come after it, and no taking covers them. The fixer ran the architecture tests and the manifest's match
   against the tree at the head that carries these notes, in one locked run. That run is not a taking of the final
   check. The head that carries part S's answer needs its own taking in the same form, which would be the fifth under
   answer 62d.

### Left to the owner (as the notes of the review leave it)

1. **Part S's census lines under answer 62a's application** [O]. For `census-test`'s 72 lines, P1 fails under any
   reading (note 2). The brief's options stand, none taken: (a) part S read NOT MET on those lines; (b) a dated rule file
   admitting them by row, as weaker evidence; (c) hold. For `census-inputs`' 76 lines there are the same options, and
   beside them questions (i) and (ii) of note 1, either of which would admit the lines under answer 62a.
2. **The hosted `run.json` files**: as restated above, decided by answer 62c.
3. **Each other reading of W2-9 and W2-9b** (note 6), the owner's to confirm or overturn.
4. **The flags put before the owner as information**: as restated above.
5. **The evidence branch was pushed while part S was [O]**. It was pushed at `29f53dda`, and again at the head that
   carries these notes. Nothing pushed carries a part S verdict: the README and `manifest.json` read part S "not read
   here". A push cannot be taken back without a force push, which the rules forbid, so any answer on part S lands as
   new commits on top. If the owner would rather nothing more went out before that answer, it is theirs to say.

## Window 2: the owner's answers 63a to 63c, part S read NOT MET over both windows (2026-12-08, W2-9c)

*(Noted 2026-12-08, on the branch `sjl-15-001-w2-evidence` at its evidence head `ada1ba8d`, after the owner's answers
63a to 63c of 2026-12-08 and before the evidence merges; every section above, W2-9b's section of 2026-12-08 with its
notes after the review of `29f53dda` and its "Left to the owner (as the notes of the review leave it)" among them, is
left as written.)* Stage W2-9c reads part S on answers 63a and 63b: **part S is read NOT MET on the retained runs of
both windows**. With it, every part of the rule is read over both windows. Part S is read on the retained runs and on
W2-9b's `census-62a.*` outputs, `census-62a-review-checks.txt` and both of W2-9b's addenda, all as committed: no run of
the rule was taken, no census or B4 script was re-run, no new script was written, and no file under `w2/` or
`measurement/w2/` that the branch held at `ada1ba8d` changed. Nothing is accepted.

### The owner's answers 63a to 63c, quoted verbatim

Asked after W2-9b's application of answer 62a, its review, its fixer's notes and its verifier were seen (evidence head
`ada1ba8d`), and recorded at 2026-12-08T07:04:52Z, before the evidence merges. No rule file carries them; none changes
a rule's words. Each is the owner's own:

- 63a (Q-W2-35, window 2 part S, census-test; asked after W2-9b's application of 62a, its review, fixes and verifier were seen (head ada1ba8d), answer recorded 2026-12-08T07:04:52Z, before the evidence merge). Q: "Part S, census-test's 72 lines: your answer 62a admits a moved census line only if every moved file outside the pool parsed at both commits. That fails here. 743 module-goal files are read by the census under the Script goal. 148 of them contain an `export`, are moved in B4, and are refused at the after commit, where the library now refuses module declarations under the Script goal (ModuleDeclarationOutsideModuleGoal|725, no Export line). So 62a does not admit these lines. How should part S read them?"
  Chosen: "(a) NOT MET (Recommended)" - "Part S reads NOT MET on these lines. That follows 62a's own terms, and since part S fails as a whole, the census-inputs answer only decides how those 76 lines are recorded. The mechanism (R16b class C: a file SliceParser parsed that the library refuses) is recorded as an explanation, not as an admission."
  Not taken: "(b) Dated rule file by row" - "A new dated rule file admits these 72 lines by row under class C's mechanism. This would be a second reading taken after the data were seen, so it is weaker evidence."; "(c) Hold" - "Part S stays unread, and the evidence PR waits for a different way of reading it."
- 63b (Q-W2-36, census-inputs; asked with 63a). Q: "Part S, census-inputs' 76 lines: only V000001 and V000002 stop these lines from being admitted. Both are refused at both commits by the lowering alone and are not moved in B4. They count against 62a only because W2-9b's method checked every file outside the pool (P1-c), not only the B4-moved ones, and did not take a lowering code at the after commit as showing a parse. Which reading stands? Both readings were taken after the data were seen, so either is weaker evidence."
  Chosen: "(i) Brief's B4-moved wording (Recommended)" - "P1 covers only B4-moved files outside the pool, as the brief and 62a's question worded it. Under that reading the premise holds: 1,266 of them are shown to parse and 3 are census-file rows. The 76 lines are admitted under 62a."
  Not taken: "(ii) P1-e" - "A lowering code at the after commit shows the library parsed the file there. This shows both files parsed and admits the 76 lines."; "Neither" - "Treat the 76 lines like census-test's lines, under your first answer."
- 63c (Q-W2-37; asked with 63a). Q: "W2-9b's process items: the branch was pushed at 29f53dda while part S was still open, and pushed again at ada1ba8d before a full final check at that head. The verifier's full retake there passed afterwards. The stage also edited its own unmerged 2026-12-08 notes in place, adding text only. The verifier's first retake read files by hand inside the lock, and it took the check again cleanly. How should these be recorded?"
  Chosen: "Accept as recorded (Recommended)" - "Record the four items as disclosed departures. A push cannot be undone without a force push, so the part S answer lands as new commits, with a fifth final check at that head."
  Not taken: "Retake first" - "Take another clean final check at ada1ba8d before writing part S."

The session's consequence, recorded with them (the session's words, not the owner's):

>   Session consequence: a stage W2-9c writes part S read NOT MET over both windows (census-test's 72 lines NOT MET under 63a; census-inputs' 76 lines admitted under 62a with 63b's reading, weaker evidence), quotes 63a-63c in a new dated README section, updates manifest and records, takes the fifth final check at its head, pushes; then the session opens the PR and merges it.

### Part S: read NOT MET on the retained runs of both windows (answers 63a and 63b)

**The MET line.** R0's `decision-rule-area.md:177` reads "MET if and only if all runs of each window are complete, the
control is reported as stated, no difference of any kind is reported, and every --checks row passes at both commits."
`decision-rule-area-revised-2026-11-16b.md:56` (change 1) revises it to "MET if and only if all runs of each window are
complete, the control is reported as stated, every difference reported is in class H, R or C, listed by row as above
before any after run of window 2 was taken, and of its class, no other difference is reported, and every --checks row
of the population passes at both commits."; `decision-rule-area-revised-2026-12-04.md:212-214` (change 4) makes it
"every difference reported is in class H, R or C, listed by row as above before any after run of window 2 was taken, or
a row of line W2's list, and of its class or row"; and `decision-rule-area-revised-2026-12-04c.md:221-222` (change 2)
reads "the list of line W2" as the lists of lines W2, W2b and W2c together: "Anything none of them holds stays a
regression." Class C is R16b's (`decision-rule-area-revised-2026-11-16b.md:52`): "the census lines the library's parse
moves (row SL5)", each line "moving only by the files whose parse is the library's and not SliceParser's: a file
SliceParser parsed that the library refuses, a file the library parses that SliceParser refused, or a parse failure
counted under the library's first code in place of the first slice code, each such file named with its line".
- **Window 1**: no difference in B4 or the census (the section of 2026-12-03). That reading stands.
- **Window 2, B4, the `--checks` rows and the control**, as W2-9 read them (the section of 2026-12-07, with its note on
  answer 55a's two inputs): every one of the 33,874 B4 differences is admitted, in class H, in class R or by a row of
  the list of record of 2026-12-04c, none outside them
  ([`w2/after/judgement/parts/b4-summary.txt`](w2/after/judgement/parts/b4-summary.txt), `b4-differences.tsv`); the
  `--checks` rows of the population pass at both commits; the control is reported as stated.
- **Window 2, the census** ([`census-summary.txt`](w2/after/judgement/parts/census-summary.txt),
  [`census-62a.txt`](w2/after/judgement/parts/census-62a.txt), `census-62a.tsv`, `census-62a-files.tsv`,
  [`census-62a-review-checks.txt`](w2/after/judgement/parts/census-62a-review-checks.txt), W2-9b's
  [first addendum](w2/stages/w2-9b-judgement/addendum-2026-12-08.md) and
  [second addendum](w2/stages/w2-9b-judgement/addendum-2-2026-12-08.md)). The moved lines that are rows of the list of
  record (29 of `census-inputs`, 76 of `census-test`) are admitted by their rows. The 148 moved lines that are no row of
  it are read on answers 63a and 63b:
  - **`census-inputs`' 76 lines are admitted under answer 62a, as answer 63b reads its premise P1** ("(i) Brief's
    B4-moved wording": "P1 covers only B4-moved files outside the pool, as the brief and 62a's question worded it.").
    Under that reading the premise holds: of `census-inputs`' 1,269 B4-moved files outside its pool, 1,266 are shown to
    parse at both commits and 3 are census-file rows of the list (`census-62a.txt`; `census-62a-review-checks.txt`, item
    (1); the second addendum, item 1). `V000001` and `V000002`, refused at both commits by the lowering alone, are not
    B4-moved, so P1 as answer 63b reads it does not reach them. The reading was taken after the data were seen, so it is
    **weaker evidence**, as answer 63b's question says ("Both readings were taken after the data were seen, so either is
    weaker evidence."). Reading P1-e is not taken, and nothing here records it as standing.
  - **`census-test`'s 72 lines are not admitted** (answer 63a, "(a) NOT MET"). Answer 62a's own premise P1 fails for
    them under any reading: module-goal test files, which the census reads under the Script goal, move from parsed to
    refused at the after commit. The base census holds the line `Export|414|735`
    ([`w2/base/census-test.txt`](w2/base/census-test.txt)); the after census holds
    `ModuleDeclarationOutsideModuleGoal|725` and no `Export` line ([`w2/after/census-test.txt`](w2/after/census-test.txt)),
    the library refusing a module declaration under the Script goal. Of the 414 files whose base B4 list names the
    construct Export, 327 are module-goal files outside `census-test`'s pool and no census-file row, and 148 of those
    are B4-moved (`census-62a-review-checks.txt`, item (2); the first addendum, item 1; the second addendum, item 2). So
    these lines move other than through construct counts, by files the census's pool does not hold and no row of the
    list names, and answer 55c, as answer 62a reads it, does not admit them.
  - **The mechanism is recorded as an explanation of the difference, not as an admission** (answer 63a): it is the one
    R16b's class C names, "a file SliceParser parsed that the library refuses". Class C admits a line only as listed by
    row, each file named with its line, before any after run of window 2 was taken; the listing's pool did not name these
    files, and answer 63a did not take "(b) Dated rule file by row". So the 72 lines stay outside every class and row.
- **The reading.** Window 2's runs do not meet the MET line: `census-test`'s 72 lines are differences in no class and no
  row of the list. By reading V1 a part whose window-2 runs do not meet its line reads NOT MET over both windows, window
  1's reading of no difference standing; so part S is **read NOT MET on the retained runs of both windows**. As answer
  63a's chosen text says, "since part S fails as a whole, the census-inputs answer only decides how those 76 lines are
  recorded".
- **Weaker evidence for part S**: the dated rule files of 2026-12-04, -04b and -04c, each written after window 1's part
  S data were seen, as each says of itself (answer 62d, item 4); answer 62a's reading ("A reading taken after the data
  were seen, recorded as weaker evidence"); and answer 63b's reading of P1. None of them turns the verdict, which rests
  on `census-test`'s lines whichever way they are read.

### Part S's held lines of 2026-12-08, as they now read

*(Dated note of 2026-12-08, W2-9c. Each line quoted is left as written above; what follows it is how answer 63a or 63b
answers it.)*
- W2-9b's opening, "so **part S is not read here either**: its census lines go back to the owner". The owner answered
  (63a, 63b), and part S is read NOT MET on the retained runs of both windows (above).
- The heading "### Part S: answer 62a applied; not read here; held for the owner" and its item "**P1 is not shown in
  either census**, so every one of the 148 lines is marked for the owner:". For `census-test`, answer 63a reads the 72
  lines NOT MET. For `census-inputs`, answer 63b reads P1 in the brief's B4-moved wording, under which P1 holds and the
  76 lines are admitted under 62a, weaker evidence.
- In the same item, on `census-inputs`: "a reading found after the output, P1-e (a lowering code at the after commit
  shows the library's parse there), would show it, and is the owner's." Answer 63b did not take P1-e.
- The note "The held lines of 2026-12-07, as they now read": "part S is still not read, its question now answer 62a's
  application.", "part S stays **not read here**, held for the owner on item 1 below." and "part S's still waits, on
  item 1 below." Part S is now read NOT MET on the retained runs of both windows. The 2026-12-07 readings table's row
  "| S, the slice corpus | **not read here**: held for the owner ("Left to the owner", item 1) |" now reads as the table
  below gives it.
- "Left to the owner (restated, 2026-12-08)", item 1, and "Left to the owner (as the notes of the review leave it)",
  item 1, "**Part S's census lines under answer 62a's application** [O]." Answer 63a takes option (a) for
  `census-test`'s 72 lines; answer 63b takes question (i) for `census-inputs`' 76 lines. Options (b) and (c) and question
  (ii) are not taken.
- "Left to the owner (as the notes of the review leave it)", item 5, "**The evidence branch was pushed while part S was
  [O]**." Answer 63c, item (1): the pushes at `29f53dda` and `ada1ba8d` are recorded departures (below).
- Note 1 of the notes after the review of `29f53dda`: "So for `census-inputs` the owner has two questions beside the
  brief's options (a) to (c), and neither is decided here: (i) whether P1-c's alternative, the brief's B4-moved wording,
  stands; (ii) whether reading P1-e stands." Answer 63b takes (i), not (ii).
- Note 2: "So P1 fails for `census-test` under the brief's own B4-moved wording too, and reading P1-e does not touch
  it". Answer 63a reads those 72 lines NOT MET, with the mechanism recorded as an explanation.
- Note 8: "The head that carries part S's answer needs its own taking in the same form, which would be the fifth under
  answer 62d." This stage's final check is that taking (below).
- "What remains" of 2026-12-08: "The owner's answer to item 1 above and part S read on it". Given, and read; what
  remains is below.

### The readings, part by part, over both windows

| Part | Reading over both windows | Where it is read |
|---|---|---|
| A, test262 in both forms | **read MET on the retained runs of both windows** | the section of 2026-12-07 |
| B, artifact identity | **read MET on the retained runs of both windows** | the section of 2026-12-07 |
| S, the slice corpus | **read NOT MET on the retained runs of both windows** (answers 63a and 63b) | above |
| C, determinism | **read MET on the retained runs of both windows** | the section of 2026-12-07 |
| D, the front end's rules | **read MET on the retained runs of both windows** | the section of 2026-12-07 |
| E, the `semantics` vectors | **MET**, as judged at window 1 alone | the sections of 2026-12-03 and 2026-12-07 |
| F, source fuzzing | **read MET on the retained runs of both windows** | the section of 2026-12-07 |
| G, the fuel-parity twins | **MET**, as judged at window 1 alone; the twins' artifact hashes recorded at window 2 | the sections of 2026-12-03 and 2026-12-07 |
| H, the closure-sensitive suites | **read MET on the retained runs of both windows** | the section of 2026-12-07 |
| I, publication in three modes | **read MET on the retained runs of both windows** | the section of 2026-12-07 |
| J, the measurement | **read NOT MET on the retained runs of both windows** (answer 62b); no speed claim | W2-9b's section of 2026-12-08 |

### Answer 63c's items, as recorded

Each is a recorded departure, as answer 63c's chosen text says ("Record the four items as disclosed departures."):
1. W2-9b's pushes of the evidence branch at `29f53dda` and at `ada1ba8d` while part S was [O].
2. The push of `ada1ba8d` before a full final check at it; the W2-9b verifier's full retake there passed afterwards.
3. W2-9b's in-place additions to its own unmerged notes of 2026-12-08 in JSD-0089 and the milestone, text added only.
4. The W2-9b verifier's first retake, with its hand reads inside the lock, retaken cleanly.

**This stage's final check is the fifth taking** of the implementers' final check, recorded under answers 62d and 63c:
W2-9 took it three times (at `7bf6e201`, `2ed2642a` and `70d30326`) and W2-9b once (at `29f53dda`); the W2-9b fixer's
locked run at `ada1ba8d` was not a taking, and the verifiers' retakes are theirs. The fifth is one locked run in answer
39d's form with W2-9's v2 archive scope, at the head that carries this section and the manifest regenerated after it.
Its figures are in the PR's test plan and the stage's notes, since a committed figure would need a later head.

### Left to the owner (restated, 2026-12-08, W2-9c)

What the owner decided, recorded above and in the sections before it:
1. **Part S**: answers 63a and 63b; read NOT MET on the retained runs of both windows (above). Reading P1-e is not
   taken.
2. **The hosted `run.json` files**: answer 62c, "Keep unchanged"; the four files stay as imported, the flag recorded in
   W2-9b's section of 2026-12-08.
3. **W2-9's record items**: answer 62d; its readings with no alternative confirmed as written, the three alternatives
   written after the hash read "none", two recorded departures (`parta-reads-w2.py`'s second version, and the final
   check taken three times), and the dated rule files of 2026-12-04, -04b and -04c named weaker evidence for part S.
4. **W2-9b's process items**: answer 63c; four recorded departures (above), and this stage's final check as the fifth
   taking.

What remains the owner's to confirm or overturn, in the form of note 6 of 2026-12-08: each other reading of W2-9 and
W2-9b. The ones a part turns on are V1, S2, S2a, S3, S4 and C2 (W2-9), and P1-a, P1-b, P1-d and P2-a (W2-9b); W2-9's
`readings.md` holds others with an alternative, A1, A3, B1 and S7 among them. W2-9b's reading P1-c is not among them:
answer 63b took its alternative, the brief's B4-moved wording.

The flags put before the owner as information (PR-W2-2's narrowing, PR-W2-9's p9, PR-W2-16, PR-W2-27 and the MR1
observation) stay information; no run reads them, and nothing is asked on them. Nothing else is open for this bundle.

### What remains

This evidence's merge, which ends the hold of reading PR-W2-7h; v05 to v07's own change after it (answer 40a);
SJL-15.5 in Broiler.JS; SJL-15.6 and SJL-15's exit reading; Broiler.JS's records note on Broiler.VM's merges (plan
W2-10). Nothing here is declared met or accepted.
