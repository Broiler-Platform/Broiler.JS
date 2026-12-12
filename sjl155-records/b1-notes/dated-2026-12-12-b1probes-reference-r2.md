# Bundle SJL-15-001's B-1 step d (Broiler.JS), dated 2026-12-12, written after SJL-15.5's first reference taking at `783e5759` was seen and before the redo's commit 1: two B-1 probes read against the reference's answer instead of their manifest, one at every commit and one until commit 3a, as the owner's answer 105a of 2026-12-12 names, and nothing wider

*Corrected copy (2026-12-12, v13 fix 6): it supersedes `b1/notes/dated/dated-2026-12-12-b1probes-reference.md` (SHA-256 `0a3374c55589fbb0cf9bb484f333262d4a8f2968bfbecc9a395a4bcec2b52e73`, kept unchanged), whose item 4 opened its `~~~~~text` fence at an indent of three spaces while the list's four rows sat at column 0, so Markdown ended the item there and rendered the rest of the text as code; here those four rows are indented three spaces, and nothing else differs but this note and the blank line after it.*

**Written:** 2026-12-12, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`18345e2b1dfc08a4d6ed91c8bd1c130a15fc783d` (`main`, Broiler-Platform/Broiler.JS#1157, which is A-2's base `783e5759` plus
`docs/` only) and at Broiler.VM `731c0afc53060139f3b9ed93d468e3d2427051d6`. The redo's branch `sjl-15-5` is not yet
made; under the owner's answer 97a it starts at `783e5759`, and no commit of the redo exists. It is written **after
SJL-15.5's first reference taking was seen**: stage RB-4's runs at `783e5759` under the stage scripts' list `62c97c31`
(2026-12-11T21:15Z to 2026-12-12T00:54Z), among them step d's B-1 probes (`ref-d`, rc 0, 11 probes recorded as differing
from their manifest), and the recovery after the container restart that cut off the step-d retake. It is written
**before the redo's commit 1** and before any gated step of any redo commit, and before RB-4 is retaken whole under the
stage scripts' next list (the session's reading (xxii)). None of those runs is a run of this bundle's rule: the rule reads
"**No run is taken before the base it names exists**" (`decision-rule.md:81-83`), and SJL-15.5's base commit does not
exist. Seen before it was written, besides those runs: the revisions of 2026-12-03 to 2026-12-08 and what each says it
saw; the records file (`common-rules-1118-reconstructed.md`, whose last section "Records after the loss" holds original
records, not reconstructed ones); the redo's paper designs of commits 1 and 2 (stage RB-2a, `rb2a/design-1-1c.md`,
`rb2a/design-2.md`) and of commit 3a (stage RB-2b, `rb2b/design-3a.md`); the B-1 probe set and its manifest (below).
**Owner:** the Broiler.JS maintainer. **Reviewer:** none; every role is one person (the programme's EX-30), and this text
does not claim that anyone independent has read it.

**When it was fixed, and when it is filed.** This text and its companion list (`b1probe-ref-2026-12-12.tsv`, three rows)
are fixed, and their SHA-256 logged with the time, before the redo's commit 1, as answer 105a's "a dated text written
before commit 1" requires, and the list is listed in the session's hash list before RB-4 is retaken (so that it is in a
recorded list before any commit's first launch, which the stage scripts check). They are committed to the session's
backup branch (`claude/busy-lamport-m3yprr-sjl155-backup`, under the owner's answer 86a), and they are filed
byte-identical to the texts so logged in this bundle by the redo's records commit, so that the logged SHA-256 shows that
nothing in them changed after any redo run taken between their logging and their filing.

**Whose decision.** This text is written by the owner's answer 105a of 2026-12-12 to Q-155-62, an answer of the owner's
own, not one taken under the owner's direction of 2026-10-18 (the standing direction under which the session's readings
are taken), asked with Q-155-63 after the RB-4 recovery package (`s155/rb4-recovery-report.md`) was seen, and answered at
or before 2026-12-12T08:55:08Z (the records file's heading of answers 105 and 106). The records file holds the answer
line only (the chosen option's label and the session's record of its text, and the labels of the options not taken),
quoted here as it holds it; **that text is this file's decision**:

[RECORDS common-rules-1118-reconstructed.md L975, in its section "Records after the loss" (original records); the records
file at SHA-256 `0ca767a1a76c4d0f711e1cda9784797085c9ec20e99ee3cce2fc16bfedf59b76` when this text was written, that line
at SHA-256 `620d22ed7ee126593c2e83aaa0c823bddb251f3eab9b9666c4408146cf8ff2bb` (with its newline)]

~~~~~text
105a (Q-155-62). "Read against the reference (Recommended)": a dated text written before commit 1 reads ff2-arrow-destructured against the reference's answer at every commit, and blockargs-arrow-non-simple-after against the reference's answer until 3a and against its manifest from 3a; any other move stops; ff2-arrow-destructured is recorded as a base-engine residual (a failed design prediction of the commit 1 and 2 designs) for later work. Departs from 99a for these two probes only. Not taken: "Stop as 99a reads"; "Drop both from the set".
~~~~~

It departs, for these two probes only, from the owner's answer 99a of 2026-12-11, which reads every other B-1 probe and
which stands:

[RECORDS common-rules-1118-reconstructed.md L941, in its section "Records after the loss"] (99a)

~~~~~text
99a (Q-155-56). "Against the manifest (Recommended)": each B-1 probe is read against its hashed expected answer as MATCH or DIFF; a DIFF stops the step; a move that matches the manifest is recorded, not judged by the list (carry-forward 25). Not taken: "Every move a stop"; "Admitted when predicted".
~~~~~

Everything this file says beyond 105a's words (the list's form, how a commit is placed in a range, which reference
folder is read, and the answers it names as observed) is the session's reading of 105a, labelled where it stands, and the
owner may overturn it. It changes no rule of Broiler.VM's or of any other bundle.

**What this file is, and is not.** It is not a revision of this bundle's rule: it changes no part, class, row, table or
bound of `decision-rule.md` or of its revisions, so it does not quote the rule whole and does not count among the rule's
revisions. It changes how two of B-1's own probes are read at step d, a scratch step that the revision of 2026-12-04b
defines and that is no run of the rule; the B-1 probe set, its programme and its manifest are not edited. **Its name** is
the date and its subject; it is filed as `docs/evidence/sjl-15-001/dated-2026-12-12-b1probes-reference.md` with its list
as `docs/evidence/sjl-15-001/dated-2026-12-12-b1probes-reference.tsv` (the session's reading); the name decides nothing.

## The two probes, and their answers as observed

The B-1 probe set is `b1/inputs/b1probes-86` (its `MANIFEST.sha256` at SHA-256
`2de1de63d06203e371fa5dede59412f61d79abdff9240ffe9477031f00b67a60`, listed in the session's hash list before RB-4's first
run, 89a), whose `probes-b1.js` (`30ca809a...`) holds the programmes, `expected.tsv` (`aff3ba40...`) the hashed expected
answers step d reads, and `manifest.tsv` (`aa6d042c...`) each answer's source and purpose. The reference's answers are
those **observed at RB-4's first taking** (`ref-d`, 2026-12-11, rc 0), read from its `probes-b1.txt`, now kept under the
dated name the session's reading (xxii) gives the first taking's folders:
`s155/ref-list62c97c31-20261212/d/probes-b1.txt` (SHA-256 `393ae69222c520a55891410e8def515f0f15ec2841bee9b9469af89ef15375cb`,
at that folder's `hashes.txt`, `50c053ff...`; the folder was `s155/ref/d` when it was taken).

| Probe | Programme (`probes-b1.js` L60, L82) | Reference answer at `783e5759`, first taking (`probes-b1.txt` L54, L76) | Manifest answer (`expected.tsv` L53, L75; `manifest.tsv`: node 22) | Reading there |
|---|---|---|---|---|
| `ff2-arrow-destructured` | `(({ a }) => { var a; return a; })({ a: 5 })` | `undefined` | `5` | DIFF (`REFDIFF`, recorded; `check-step.txt` L57) |
| `blockargs-arrow-non-simple-after` | `function outer() { var g = (a = 1) => { { function arguments() { return 'fn'; } } return typeof arguments + '\|' + arguments(); }; return g(); } outer()` | `THROWS TypeError: undefined is not a function` | `"function\|fn"` | DIFF (`REFDIFF`, recorded; `check-step.txt` L79) |

(Both rows read the same in the reference folder's `rows.tsv`, `5f04ee36...`, as `d|b1probe|ff2-arrow-destructured` and
`d|b1probe|blockargs-arrow-non-simple-after`.) *The session's reading:* these first-taking answers are recorded here as
what was seen; they are **not** the answers a commit is compared with. 105a reads each probe "against the reference's
answer", and the reference is the one RB-4 takes again whole under the stage scripts' next list (reading (xxii)); the
stage scripts read each commit's answer against the reference folder that commit's step is compared on. If the retaken
reference answers either probe otherwise than above, that is brought to the session before commit 1, and this text is
not read as admitting the new answer by itself.

## Why it is written

At RB-4's first taking the reference recorded 11 B-1 probes that differ from their manifest. Nine of them are probes the
reviewed design of commit 1 moves to their manifest answers (`design-1-1c.md` 3.3, 3.6, 8.1). The other two are not:
`ff2-arrow-destructured`, which no redo design moves, although the designs of commits 1 and 2 predicted that it would
match its manifest from commit 1 on (`design-1-1c.md` 8.1 step d, L605; `design-2.md` section 4 row d, L391: the `ff2-*`
probes "each MATCH against its manifest (99a), equal to commit 1"), and `blockargs-arrow-non-simple-after`, which only
commit 3a's design moves (`design-3a.md` L655, L929-934, L1026: "a DIFF at the reference and commits 1 to 2, a MATCH at
3a"). Under 99a a DIFF stops a commit's step d, so commit 1's step d would stop on both, commits 1a and 2 on both, and
every later commit's on the first. Answer 105a reads them against the reference instead.

## What changed

1. **`ff2-arrow-destructured` is read against the reference at every commit** (105a). At each redo commit's step d its
   answer is compared with the reference's answer for it; equal, it is recorded; any other answer stops the step, its
   manifest answer `5` included (105a: "any other move stops").
2. **`blockargs-arrow-non-simple-after` is read against the reference until 3a and against its manifest from 3a**
   (105a). At commits 1, 1a and 2 it is read as item 1 reads `ff2-arrow-destructured`; at 3a and every commit after it,
   as 99a reads every B-1 probe: a DIFF against `"function|fn"` stops.
3. **`ff2-arrow-destructured` is recorded as a base-engine residual** (105a): its answer at `783e57592d09` (`undefined`,
   where the edition and node 22 give `5`: an arrow's destructured parameter `a` shadowed by a body `var a` whose
   declaration should take the parameter's value) is a failed design prediction of the commit 1 and 2 designs, left for
   later work. *The session's reading:* no redo commit is designed to move it; a commit that did would stop at item 1
   and come to the owner.
4. **The companion list.** `b1probe-ref-2026-12-12.tsv` holds a header and three rows, in the form the stage scripts read
   (fields: probe, from-commit, to-commit, read-against; `*` is the last commit id the scripts order):

   ~~~~~text
   probe	from-commit	to-commit	read-against
   ff2-arrow-destructured	1	*	reference
   blockargs-arrow-non-simple-after	1	2	reference
   blockargs-arrow-non-simple-after	3a	*	manifest
   ~~~~~

   *The session's reading*, which the owner may overturn: the commits are read by the ids of the redo's commit folders
   in the order `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g` (87a's order with 92a's commits not made, 1b and 1c, which never
   reach a step, and B-1c2b's 3c to 3g); "until 3a" is commits 1 to 2 in that order; "every commit" is commit 1 to the
   last id of that order, and a commit id outside the order stops its step d before the run (the list cannot place it).
   The third row writes 99a's reading out for the second probe; a probe the list does not name, or a commit outside a
   probe's rows, is read as 99a reads it.
5. **The stage scripts read it** (v13 fix 5). *The session's reading* of how: at a commit's step d, a listed probe in a
   reference row is compared with the reference's answer in the reference folder that step is compared on (its
   `rows.tsv`, checked at its `hashes.txt`): equal, an INFO line "read against the reference (105a)"; a move, a STOP that
   names the list's row. The reference run itself is not judged by the list and records both probes as before
   (`REFDIFF`, `FLAG`). Before any commit's launch the list must be in the session's hash list at its sum and of its form,
   and a commit's step d refuses a list that was not in a recorded hash list by the first launch of any commit. Until
   that reading is reviewed and self-tested, the list admits nothing.

## What it does not admit

- Any answer of either probe at a commit in a reference range other than the reference's own, whatever the manifest
  reads (105a: "any other move stops"); a commit's step d with either probe unanswered stops.
- Any change of the reading of any other B-1 probe: the other 84 are read as 99a reads them, the nine commit 1's design
  moves among them (each a DIFF until the commit that moves it, which stops that step as 99a reads it).
- Any reading of a snippet, a bundle probe, a vector or any other row of step d, or of any other step.
- Any change to the B-1 probe set, its manifest, the predeclared list, its addenda or the rule.

## How it reads

- **By probe and commit range, and nothing wider.** Two probes; the ranges 105a names.
- **It is written after runs were seen.** RB-4's first reference taking, the lost B-1 runs and A-2's and A-3's before
  them were seen before it was written; it says so, and **whether that makes it weaker evidence is left to the owner**.

## What it decides, and what it does not

- **It decides** that at the redo's commits `ff2-arrow-destructured` is read against the reference's answer at every
  commit, and `blockargs-arrow-non-simple-after` against the reference's answer at commits 1 to 2 and against its
  manifest from 3a, any other move of either a stop; and that `ff2-arrow-destructured` is recorded as a base-engine
  residual for later work.
- **It does not change** this bundle's rule, its classes, its tables or its predeclared list, and adds no row to the
  corrections.
- **It does not decide** how the redo's commits are designed, how the other B-1 probes are read (answer 99a), how a move
  against the previous commit is read (answer 98a), or what later work does with the residual; and it takes no reading
  of any part and declares nothing met.
- **The alternatives not taken** in answer 105a are the owner's, quoted above.
