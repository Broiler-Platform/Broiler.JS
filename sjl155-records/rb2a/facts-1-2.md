# SJL-15.5, commits 1, 1a, 1b, 1c and 2, their merge and R1: every surviving fact (RB-2a records reading)

**What this file is.** Written on 2026-12-11 (stage RB-2a of the SJL-15.5 B-1 redo, paper only), **after the lost B-1
runs were seen** (B-1r to B-1c2s; the container loss of 2026-12-10/11), under answers 87a to 90a. It collects, from the
surviving records, what can be known about A-3's commits 1 (`9b31b903`), 1a (`a7c25740`), 1b (`503df57a`), 1c
(`38c38f8f`), commit 2 (candidates `e44f57f7`, `358fec68`, `27d7db41`; committed `3a4ab10f`), its merge (`0c54e7f2`) and
R1 (`4aeeedae`), so that the redo's fresh paper designs can re-derive them. **It is not any lost design, brief, report
or record, and must never be presented as one;** where it says what a fact means for the redo, that is this reading's
[inference], which decides nothing. Owner-reserved points are drafted as questions in section 13, numbered from
NEXT_Q = Q-155-48 (the session gives the final numbers when it asks); nothing here is asked, admitted or decided.

**Tags.** `[MERGED <path>@18345e2b Lx]`: byte-exact from Broiler.JS `main` 18345e2b (= 783e5759 plus docs only) by
`git show`; `[MERGED Broiler.VM:<path>@731c0afc Lx]`: the same from Broiler.VM; `[VERBATIM transcript Lx]`: byte-exact
from the partial transcript extract (`rebuild/src/transcript-extract.txt`, sha256 `5a3b4c3a1708ac60f6f928a6948f46099cfa8d51c76dfac25d018f5993dbe32d`), a raw line or an
excerpt of one (JSON-escaped lines are quoted raw, so `\n` may appear); `[SUMMARY session seed Lx]`: the session's own
paraphrase (seed sha256 `1749c4fb2c97dcde659cda5f386010d2ba372d7a44973a5f410b24c8342ba650`), never a lost text; `[RECORDS-AFTER-LOSS ...]`: the records written at the
time after the loss (the reconstruction's last section, original records, not reconstructed); `[LOST]`: known to have
existed, text in no surviving source; `[inference]`: this reading's, deciding nothing; `[checked 2026-12-11]`: established
here by read-only `git` or `python3 -I`. Every quote sits in a `~~~~~` fence and was cut by
`rb2a/work/gen_facts.py` from its source and checked against it (an excerpt is asserted to occur in the cited line).

## 0. Sources read, and the checks made

- Broiler.JS 18345e2b: `decision-rule.md` and the dated files of 2026-11-17 to 2026-12-08 (the commit facts are in
  12-04b, 12-05, 12-06, 12-08; 12-04 for 44a/44b before A-3's first commit), `README.md` (its section "SJL-15.5's
  records before its base", L1297-1457), `correspondence-broiler-js.md`, `corrections.md`, `dispositions.md`,
  `cutover/predeclared/` (the predeclared list, its three addenda, the correspondence table, the hash logs),
  `docs/roadmap/SharedLibraries.md` (PR-155-1 to PR-155-27 and their 2026-12-08 note), the step-c timing test.
- Broiler.VM 731c0afc (HEAD of `claude/busy-lamport-m3yprr`): JSD-0088 and the bundle README (answers 45a-45d, 47a-47d,
  49a, 51a-51c and 52a and readings (q), (r) are window 2's, as Broiler.VM's README says, quoted in section 3.2; readings
  (j)-(m) are window 2's too, Broiler.VM's JSD-0088 L2405); and
  two window-2 stage records that happen to carry SJL-15.5 traces: the A-5 drafting log of 2026-12-07 (commands only,
  with their heredocs) and the stage's symlink-target list.
- The transcript extract and the seed (both from the rebuild), the reconstruction, the re-plan draft and the loss
  inventory in `sjl-rest2/`.
- **Checks [checked 2026-12-11]:** each of these merged files' SHA-256 equals the value its dated file, README table or
  hash log names: `docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md` = `4fa6af5b`; `docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md` = `3c376afe`; `docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md` = `11db6409`; `docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md` = `8665f7c3`; `docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04.md` = `e1ef4769`; `docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-04b.tsv` = `d7e5d019`; `docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-05.tsv` = `b5b5ea49`; `docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-06.tsv` = `8a46d0be`; `docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md` = `0cde59d3`; `docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv` = `e989ee08`. Broiler.VM's HEAD is `731c0afc53060139f3b9ed93d468e3d2427051d6`. Nothing was built or run.

## 1. The objects, in order

| Object | Id | Made / taken | Over | Status | Sources (section) |
|---|---|---|---|---|---|
| commit 1 | `9b31b903ebc6780e36079212faf81d31252eb4d7` | made 2026-12-04T13:49:06Z; steps a-e 13:56:29Z-17:01:11Z | `783e5759` [inference: the branch's one commit then, read at 783e5759] | committed, lost [LOST] | 3 |
| commit 1a | `a7c25740ec2eff784eda6bd42e40d2991e9c86f8` | candidate `7aad16d4` gated 2026-12-04T23:23:04Z-2026-12-05T00:31:48Z; made 00:32:56Z | commit 1 | committed, lost | 4 |
| commit 2, candidate 1 | `e44f57f71435e11a904d6f9a258c41a26a0ee2e9` | step a 2026-12-05T00:33:21Z-00:38:00Z, stopped (50a) | commit 1a | dangling, never committed, lost | 7.2 |
| commit 1b | `503df57ac9b000f05b5d4d1610b8326c08f8204a` | candidate `4ebb3055` gated 00:55Z-02:03Z; made 02:03:29Z; verifier 02:06Z-03:12Z | commit 1a [inference] | committed, lost | 5 |
| commit 1c | `38c38f8fee33a84e76ee78c9001bf3e930a7c916` | steps 2026-12-05T10:43:00Z-17:21:44Z; made 17:23:13Z; verifier 2026-12-06 16:04Z-21:15Z | commit 1b [inference] | committed; branch head at B-0; lost | 6 |
| commit 2, candidate 2 | `358fec683665fa7e0dfe730a26f51d070e83d5f7` | step a 2026-12-05T17:46:42Z-17:51:30Z; b-d 2026-12-06T14:24:42Z-15:41:59Z, d stopped (53a) | commit 1c | dangling, lost | 7.3 |
| commit 2, candidate 3 (rebuilt) | `27d7db41c4a4d4a03ec7379e6a3b4631d7af6069` | A-3 part 4: a-d and e's first subset 2026-12-06T21:35:55Z-2026-12-07T00:14:48Z; B-1r: all steps retaken (`b1/c2`) | commit 1c | gated at B-1r, then committed as `3a4ab10f` [inference: same tree; not recorded] | 7.4, 7.5 |
| commit 2 | `3a4ab10f` (8 hex only) | B-1r | commit 1c [inference] | committed, lost | 7.5 |
| merge | `0c54e7f2` (8 hex only) | B-1r | parents [LOST]; [inference] it brought `main` 18345e2b into `sjl-15-5` | lost | 8 |
| R1 | `4aeeedae` (8 hex only) | B-1r | [inference] the merge | records commit, lost | 8 |

Rebuild note: the loss inventory and re-plan read commits 1 to 1c as lost under commit 2 [inference there, kept here];
none of the objects above is in either local object store or on either remote (loss inventory 2.1). The candidate ids
`7aad16d4` and `4ebb3055` differ from the commit ids of 1a and 1b; what object each candidate was (a tree, a dangling
commit) is not said by any surviving text [LOST].

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L3-9] (the branch at commit 1)

~~~~~text
**Written:** 2026-12-04, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45; `origin/main`, fetched
the same day, unmoved) and at SJL-15.5's local branch `sjl-15-5`, whose one commit is
`9b31b903ebc6780e36079212faf81d31252eb4d7` ("commit 1", made 13:49:06Z, nothing pushed). It is written **after A-2's
reference run at the base `783e5759` was seen, after A-3's step 0 text (the revision of 2026-12-04) was seen, and after
A-3 part 1's commit 1 (`9b31b903`) and its gated scratch steps a to e were seen**: taken in scratch, outside this
bundle, each from a clean `git archive` of `9b31b903`, one at a time, from 13:56:29Z to 17:01:11Z on 2026-12-04 (step a,
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L3-14] (the branch at 1b; 1a's and 1b's candidates and the first commit-2 candidate)

~~~~~text
**Written:** 2026-12-05, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45; `origin/main`, fetched
the same day, unmoved) and at SJL-15.5's local branch `sjl-15-5`, whose commits are `9b31b903` ("commit 1"),
`a7c25740ec2eff784eda6bd42e40d2991e9c86f8` ("commit 1a", made 2026-12-05T00:32:56Z) and
`503df57ac9b000f05b5d4d1610b8326c08f8204a` ("commit 1b", made 02:03:29Z), nothing pushed. It is written **after commits
1a and 1b and their gated scratch steps a to e were seen, and after the gated scratch step a of commit 2's candidate was
seen**: commit 1a's steps from 2026-12-04T23:23:04Z to 2026-12-05T00:31:48Z, on its candidate `7aad16d4`; commit 2's
candidate `e44f57f71435e11a904d6f9a258c41a26a0ee2e9` (a dangling object over commit 1a, never committed), its step a from
00:33:21Z to 00:38:00Z, which stopped the stage; commit 1b's steps from 00:55Z to 02:03Z, on its candidate `4ebb3055`;
and a verifier's steps a to e at commit 1b from 02:06Z to 03:12Z, which found the same answers. Each was taken in
scratch, outside this bundle, from a clean `git archive` of the commit, one at a time, and compared with A-2's reference
at `783e5759` and with the commit before it, in the steps the revision of 2026-12-04b names (step a, the parse-corpus
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L3-14] (the branch at 1c; the second commit-2 candidate)

~~~~~text
**Written:** 2026-12-06, at milestone SJL-15 (work package SJL-15.5), read at Broiler.JS
`783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45; `origin/main`, fetched
the same day, unmoved) and at SJL-15.5's local branch `sjl-15-5`, whose commits are `9b31b903` ("commit 1"), `a7c25740`
("commit 1a"), `503df57a` ("commit 1b") and `38c38f8fee33a84e76ee78c9001bf3e930a7c916` ("commit 1c", made
2026-12-05T17:23:13Z), nothing pushed. It is written **after commit 1c and its gated scratch steps a to e, the gated
scratch steps a to d of commit 2's candidate, and commit 3's development checks were seen**: commit 1c's steps from
2026-12-05T10:43:00Z to 17:21:44Z; commit 2's candidate `358fec683665fa7e0dfe730a26f51d070e83d5f7` (a dangling object over
commit 1c, never committed), its step a from 2026-12-05T17:46:42Z to 17:51:30Z and its steps b to d from
2026-12-06T14:24:42Z to 15:41:59Z, step d stopping the stage; commit 3's development checks dev4 to dev6 of its draft
(2026-12-06T14:31:47Z to 14:56:00Z; dev3, of 2026-12-05, was cut off by a machine restart during its build), which are
scratch and decide nothing; and a verifier's steps a to e at commit 1c and its step d at commit 2's candidate (2026-12-06,
16:04Z to 21:15Z), which found the same answers. Each was taken in scratch, outside this bundle, from a clean `git archive`
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md@18345e2b L3-12] (B-0: head 1c; the three commit-2 candidates)

~~~~~text
**Written:** 2026-12-08, at milestone SJL-15 (work package SJL-15.5), stage B-0, read at Broiler.JS
`783e57592d09ac4410a169de6300fb8b7c9e7400` (Broiler-Platform/Broiler.JS#1156, corpus revision 45; `origin/main`, read
by `git ls-remote` the same day, unmoved) and at SJL-15.5's local branch `sjl-15-5`, whose head is
`38c38f8fee33a84e76ee78c9001bf3e930a7c916` ("commit 1c"), nothing pushed. It is written **after SJL-15.5's scratch steps
were seen**: the reference run at `783e5759` (stage A-2); commits 1, 1a, 1b and 1c and their gated scratch steps a to e
(stage A-3, parts 1 to 3); the gated scratch steps of commit 2's candidates `e44f57f7`, `358fec68` and
`27d7db41c4a4d4a03ec7379e6a3b4631d7af6069` (dangling objects over commits 1a and 1c, never committed), the last one's steps
a to d and its step e's first subset taken from 2026-12-06T21:35:55Z to 2026-12-07T00:14:48Z (stage A-3, part 4); and the
development checks of commit 3's drafts, the last of them on `8e9c4b4f` (2026-12-06T21:42:32Z to 21:48:29Z), which are
scratch and decide nothing. Each was taken in scratch, outside this bundle, from a clean `git archive` of its commit, in
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt@731c0afc L85, excerpt] (A-5 drafting, 2026-12-07T12:33:24Z: the file name places 27d7db41 over commit 1c; command text only, its output is not recorded)

~~~~~text
for f in commit2-candidate-27d7db41-over-38c38f8f.diff commit3a-draft-dev8-8e9c4b4f-over-27d7db41.diff;
~~~~~

[VERBATIM transcript L2122, excerpt] (the question of 2026-12-11 that answer 85a answers)

~~~~~text
the unpushed sjl-15-5 branch (commit 2 3a4ab10f, merge 0c54e7f2, R1 4aeeedae, 3a efc1ecee, R2 b5869e9b)
~~~~~

[SUMMARY session seed L24-25] (B-1r) (quoted byte-exact from the seed; its content is the session's paraphrase, not a lost text)

~~~~~text
- B-1r (task #128): commit 2 3a4ab10f, merge 0c54e7f2, R1 4aeeedae (not pushed); 3a stopped -> owner question on the 3a
  route (74a: "Read Resolve via compiler walk").
~~~~~

## 2. The steps a to e and "against the reference"

Each A-3 commit and candidate was gated in steps a to e, each step compared with A-2's reference run at `783e5759` and
with the commit before it:

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L9-16] (the five steps as first defined, at commit 1)

~~~~~text
bundle, each from a clean `git archive` of `9b31b903`, one at a time, from 13:56:29Z to 17:01:11Z on 2026-12-04 (step a,
the parse-corpus tool of bundle `sjl-12-001` at the configurations P and K; step b, its `--dump`, the codes reading aid,
part C's comparison by the draft classifier and the test classes [`inputs/closure-suites.txt`](inputs/closure-suites.txt)
names; step c, the compiler, parser and integration test projects; step d, the engine-level vectors, this bundle's
probes and window 1's probe sets; step e, three subsets of test262 with negative tests, in both variants), each compared
with A-2's reference; and a verifier took each step again from 17:38Z to 19:02Z and found the same answers. It is
written **before commit 1a** (the next commit, which the owner's answer 48d and the session's readings (h) and (i) below
name) **and before any run of part I**. None of these is a run of this rule: the rule reads "**No run is taken before
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L12-19] (the same steps, compared with the reference and with the commit before)

~~~~~text
and a verifier's steps a to e at commit 1b from 02:06Z to 03:12Z, which found the same answers. Each was taken in
scratch, outside this bundle, from a clean `git archive` of the commit, one at a time, and compared with A-2's reference
at `783e5759` and with the commit before it, in the steps the revision of 2026-12-04b names (step a, the parse-corpus
tool of bundle `sjl-12-001` at the configurations P and K; step b, its `--dump`, the codes reading aid, part C's
comparison by the draft classifier and the test classes [`inputs/closure-suites.txt`](inputs/closure-suites.txt) names;
step c, the compiler, parser and integration test projects; step d, the engine-level vectors, this bundle's probes and
window 1's probe sets; step e, three subsets of test262 with negative tests, in both variants). It is written **before
commit 1c** (the next commit, which the session's reading (o) below names) **and before any run of part I**. None of
~~~~~

The reference's step folders (A-2's run, under the lost scratch root) as window 2's stage listed them:

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/symlink-targets-w27.txt@731c0afc L4-15] (symlink targets recorded by W2-6/W2-7 on 2026-12-07)

~~~~~text
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/a
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/b
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/c
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/d1
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/d2
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/d2-r2
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/e-annexb
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/e-annexb-neg
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/e-class
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/e-class-neg
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/e-eval
/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/ref/e-eval-neg
~~~~~

A-3's own folder names that survive: `a3/c1/{a,b,d}` (commit 1), `a3/c1b/{a,b}` (1b), `a3/c1c/d` (1c), `a3/c2/a`
(`e44f57f7`), `a3/c2b/{a,b,c,d}` (`358fec68`; `c2b/c` from Broiler.VM's A-5 log, section 7.3); 1a's and A-3 part 4's
(`27d7db41`) folder names are [LOST]. B-1r's: `b1/c2/{a, b, c, c-r2, c-3, d, e-*}` (section 7.5).

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-04b.tsv@18345e2b L3, excerpt]

~~~~~text
Written 2026-12-04 by s155/a3/text-b/make_addendum.py from commit 1's kept
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-04b.tsv@18345e2b L4, excerpt]

~~~~~text
outputs (a3/c1/a, a3/c1/b, a3/c1/d at 9b31b903) against A-2's reference (ref/a, ref/d2-r2)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-05.tsv@18345e2b L5, excerpt]

~~~~~text
(a3/c2/a, e44f57f7 over commit 1a), commit 1b (a3/c1b/a, a3/c1b/b) and A-2's reference (ref/a)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-06.tsv@18345e2b L5, excerpt]

~~~~~text
2026-12-06 by s155/a3/text-d/make_addendum.py from the kept outputs of commit 2's candidate (a3/c2b/d, 358fec68 over commit
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-06.tsv@18345e2b L6, excerpt]

~~~~~text
1c), commit 1c (a3/c1c/d) and A-2's reference (ref/d1)
~~~~~

The reference's e-step results, as B-1c2s's verifier recomputed them from the retained outputs (all lost now):

[VERBATIM transcript L1698, excerpt]

~~~~~text
Populations are taken from b1/c3a4 test262.json: e-eval 347 files/694 rows, e-annexb 1051/2102, e-class 2962/5924.
~~~~~

[VERBATIM transcript L1698, excerpt]

~~~~~text
This gives 660/34, 1999/99/4 and 5144/747/33. These equal 3a and the reference (ref == c2 == c3a4 at all three steps)
~~~~~

Under 89a, step d no longer takes window 1's probe sets in the redo:

[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md L926] (answer 89a)

~~~~~text
89a (Q-155-46). "Record lost, drop from d (Recommended)": a dated text written before the redo's reference run records window 1's probe sets as lost and not taken at B-1's step d; rows admitted in them (48b's eight items, 79a's four) are recorded as not read; step d keeps the engine vectors, the bundle's probes and new B-1 probes and snippets written and hashed before any run. Not taken: "Hold for a copy"; "Re-write the sets on paper".
~~~~~

[inference] So the recorded window-1 answers below (48b's items at commit 1, y04 at commit 2) are kept as facts but
are not predictions the redo can re-earn; the vectors, the bundle's probes (`probes/run_probes.sh`) and new B-1 probes
remain.

## 3. Commit 1 (`9b31b903`): the compiler parses with the shared library, with the model on

### 3.1 What it changed

The plan's numbering of the commits, and the rows the correspondence table gives commit 1 (field 5; written at A-0,
2026-12-03, before any SJL-15.5 commit):

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L3, excerpt]

~~~~~text
# commit = the A-3 commit of plan.md section 3 (1 parse with the model on; 2 early errors deleted; 3 facts from the model;
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L11, field 5 of the tab-separated line] (row DE3: the commit that moves it)

~~~~~text
1 (the eval request carries InheritedContext.CallerScopes; the model's EA0007/EA0008 at the parse of eval code); 2 deletes SyntaxValidation.ContainsDirectEvalVarConflict, no further move
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L18, field 5 of the tab-separated line] (row FF6: the commit that moves it)

~~~~~text
1 (InheritedContext built from the model for eval requests), 3 (FunctionFacts.Kind/IsAsync/IsGenerator)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L23, field 5 of the tab-separated line] (row LB1: the commit that moves it)

~~~~~text
1 (the model's jump rows at the parse: P refuses what only the compiler refused), 2 (ControlFlowValidator deleted; no outcome moves against 1)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L24, field 5 of the tab-separated line] (row PN1: the commit that moves it)

~~~~~text
1 (the model's private-name rows at the parse; eval requests pass PrivateEnvironmentOf's visible names, an empty list where no class holds the call), 2 (StrictModeValidator's check and DirectEvalSupport.Validate's deleted)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L25, field 5 of the tab-separated line] (row MR1: the commit that moves it)

~~~~~text
1 (module rows EE0170, EE0171 at the parse), 7 (the lowering reads ModuleRecord/ImportEntry/ExportEntry); ModuleSourceAnalysis keeps its own parse (PR-155-10)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L29, field 5 of the tab-separated line] (row EE1: the commit that moves it)

~~~~~text
1 (the model reports every semantics row at the parse, at P and K), 2 (SyntaxValidation, FastCompiler.EarlyErrors, the Visit* checks and DirectEvalSupport.Validate's checks deleted; no outcome moves against 1)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L30, field 5 of the tab-separated line] (row EE2: the commit that moves it)

~~~~~text
1 (the library's first refusal by place, D11)
~~~~~

The rows' expected classes (field 7), the predictions the list held for any move of these rows at commits 1 and 2:

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L11, field 7 of the tab-separated line] (row DE3: expected class and row, or no move)

~~~~~text
C1 EA0007 (C1T:19; V046 undefined -> THROWS SyntaxError; part E's vector by row DE3); T EA0007 (CTT:37) where the base raised late; E EA0007 (CET:51) where P moves and K refuses at both commits; C1 EA0008 (C1T:18; checked nowhere, no probe) only if reported: the model reports EA0008 only with Annex B off (Broiler.ECMAScript.Frontend/DeclarationsWalk.cs:1369-1385), and Broiler.JS's request keeps ParseSwitches.For's AnnexB = true (Broiler.ECMAScript.Frontend/ParseSwitches.cs:96; PB/SharedSyntaxBridge.cs:161), so no EA0008 move is expected; M where V047's message moves (probe message, class M's form)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L23, field 7 of the tab-separated line] (row LB1: expected class and row, or no move)

~~~~~text
E by EE0058, EE0059, EE0081, EE0082, EE0136, EE0137, EE0165, EE0166, EE0175, EE0176 (CET) at P (parts C, D); M where a message moves (EE2)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L24, field 7 of the tab-separated line] (row PN1: expected class and row, or no move)

~~~~~text
E by EE0167, EE0177, EA0009 (CET); T by EA0009 (CTT:38) in eval code; M where a message moves, at part C and in the probes T112-T114, T117, V036 that record a refusal message (list/predeclared.md section 6)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L25, field 7 of the tab-separated line] (row MR1: expected class and row, or no move)

~~~~~text
E by EE0170 (CET); E or T by EE0171 (CET, CTT); M for T041624 module at P (first diagnostic EE0168 -> EE0170)
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L29, field 7 of the tab-separated line] (row EE1: expected class and row, or no move)

~~~~~text
E by CET; T by CTT; C1 by C1T (EE0021, EE0054, EE0138, EA0008 checked nowhere; EE0076, EE0077, EE0104, EE0105, EE0119, EE0120, EE0131, EE0139, EE0152, EE0153 another error or no answer); M per EE2
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L30, field 7 of the tab-separated line] (row EE2: expected class and row, or no move)

~~~~~text
M (R:56-57) for each moved message, listed with both texts
~~~~~

How the dated files describe commit 1, and what it left unchanged:

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L107, excerpt]

~~~~~text
2. SJL-15.5's commit 1 (the compiler parses with the shared library itself, with the model on) was compared in scratch
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L143-145] (FastCompiler.CreateClass.cs unchanged at commit 1)

~~~~~text
   - **Where they stand now.** At commit 1 (`9b31b903`), which does not change `FastCompiler.CreateClass.cs`, both stand
     where they stood at `783e5759`, at its lines 104 and 107. Where they stand at the after commit is for the records
     of SJL-15.5 to say, before part I is read.
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L217-224] (plan row 1's expectation and PR-155-4, answer 48c)

~~~~~text
4. **Plan row 1's "dynamic functions unmoved" is the check** (answer 48c). SJL-15.5's plan expects of its first code
   commit "`ModuleSourceAnalysis`, dynamic functions and token chains unmoved" (reading PR-155-10; the list's section
   3.5: "dynamic functions (`CheckDynamicFunction`)"). *As it now reads*: "dynamic functions unmoved" means the
   dynamic-function check, `SharedSyntaxBridge.CheckDynamicFunction`, which keeps the model off; the compile of the
   assembled source that follows it (`JSFunction.cs:1377`, `CoreScript.Compile`) is the compiler's own parse under
   reading PR-155-4, with the model on, and its moves are admitted by row as item 3 lists them (`k04-dynfn.js` items 8
   and 22). Nothing else of row 1's expectation changes, and the model is not turned off for that compile (answer 48c's
   option not taken, "Model off for that compile").
~~~~~

The session's decisions before the base that describe the parse commit 1 introduced (rows as written on 2026-12-03;
which of them commit 1 itself carried is not recorded but for PR-155-4 [LOST; inference that PR-155-4, -5, -6, -10
and -12 shaped it]):

[MERGED docs/roadmap/SharedLibraries.md@18345e2b L5047]

~~~~~text
| PR-155-4 | **The compiler parses with the library's `SyntaxParser.Parse` itself**, the model requested | Through the bridge: part I forbids any compiler reference to it |
~~~~~

[MERGED docs/roadmap/SharedLibraries.md@18345e2b L5048]

~~~~~text
| PR-155-5 | **Out of `Broiler.JavaScript.Parser/Bridge/`, to a home the compiler may call: the request builder, the regular-expression validator, the message table (with the texts it lacks), the parse-thread hop, and the refusal with its place**; a changed text is class M, a moved place listed by row | Kept in the bridge: part I |
~~~~~

[MERGED docs/roadmap/SharedLibraries.md@18345e2b L5049]

~~~~~text
| PR-155-6 | **The obsolete parser facade and `FreeNameScan`'s facade request the model by a per-request flag**; module analysis, dynamic functions and the token chains do not move | (a) The shared request turns the model on for every caller: it moves module analysis, `CheckDynamicFunction` and the token chains, none on the deletion list. (b) The facade as today, class E left empty: reads the rule's "after SJL-15.5, the library" as not applying |
~~~~~

[MERGED docs/roadmap/SharedLibraries.md@18345e2b L5053]

~~~~~text
| PR-155-10 | **Module analysis keeps its own parse, unmoved** | Onto the module record: on no list, and its request key would change |
~~~~~

[MERGED docs/roadmap/SharedLibraries.md@18345e2b L5055]

~~~~~text
| PR-155-12 | **A direct project reference from the compiler to the Frontend**, which it already reaches through the parser's | Leave it implicit |
~~~~~

What commit 1 kept of the parse (reading (i), section 3.4) and the defect its comparison found (reading (h)): the
names `FastCompiler.RequestFor`, `DirectEvalSupport.ValidateIndirectEval`, `JSGlobal.cs:144-147` and
`MapDirectEvalCalls` come from these readings only.

**Model API used** (named by the records; the code is [LOST]): `SyntaxParser.Parse` with the model requested
(PR-155-4); `InheritedContext.CallerScopes` and `PrivateEnvironmentOf` for eval requests (rows DE3, PN1 field 5);
"the callee-offset -> encoded caller records map MapDirectEvalCalls reads from the model" (reading (i)); the library's
first refusal by place (row EE2); `ParseSwitches.For`'s `AnnexB = true` kept for Broiler.JS's request (row DE3 field
7); `SharedSyntaxBridge.CheckDynamicFunction` keeps the model off (48c). The Frontend is frozen at 0.1.0-preview.13; the
B-1c2r re-entry found "PR-155-3 is empty" and the freeze diffs from the library commit `159fd811` to R1 returning rc 0
(section 8).

### 3.2 Why

The list in force when A-3 began, and the owner's answers given after A-2's reference run and before commit 1:

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L14-15] (answers in force when the list was hashed)

~~~~~text
retained runs of earlier bundles that the records hold. Owner's answers in force: 1 to 41h of
`SCRATCH/sjl-rest/common-rules-1118.md`.
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04.md@18345e2b L40-55] (44a and 44b, before A-3's first commit)

~~~~~text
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
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L44] (46a, after A-2 and A-3 step 0, before commit 1's runs were seen)

~~~~~text
46a (2026-12-04, after A-2's reference run and A-3 step 0 were seen; Q-155-16, 44a's "by line" at the after commit): Asked: "Your answer 44a admits two exception messages by line: CreateClass.cs:104 and :107 at the base 783e5759. Part I's search runs at SJL-15.5's after commit, where the port will likely shift those lines or move the text. How should 'by line' be read at the after commit?" Chosen: "Same text, same file (Recommended)" — "Admitted wherever those exact two literals stand in CreateClass.cs at the after commit (or the file the commit moves them to, named in the records). A third copy or a changed text is not admitted." Not taken: "Exact path and line"; "Same text anywhere".
~~~~~

Broiler.VM's bundle on whose answers are SJL-15.5's (45a-45d, 47a-47d, 49a, 51a-51c and 52a are window 2's):

[MERGED Broiler.VM:docs/evidence/sjl-15-001/README.md@731c0afc L2745, excerpt]

~~~~~text
Those ranges take in answers that are not this bundle's: 42a to 42c, 44a and 44b, 48a to 48d,
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/README.md@731c0afc L2746, excerpt]

~~~~~text
50a to 50c and 53a and 53b, SJL-15.5's, and 59a to 60d, SJL-15.5's and the v05 to v07 change's, which this bundle
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/README.md@731c0afc L2747, excerpt]

~~~~~text
does not record; and readings (s) to (u), SJL-15.5's.
~~~~~

### 3.3 Its recorded step answers against the reference

**Steps a and b (parse corpus at P and K, `--dump`, codes aid, part C, the closure suites).** Four variants moved
outside their seed candidates; the K message moves with them (class M). No other step-a/b move outside the list is
recorded; the in-list moves and their counts are [LOST].

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L155-166]

~~~~~text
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
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L180-182] (the aid's base run)

~~~~~text
     SuperCall row. So the seed named the lines as moving, correctly, but not the row the library gives them. The aid's
     base run (A-3, at `783e5759`, before commit 1 was made) already gave these four `JSE1603`, so no version of commit
     1 could avoid them.
~~~~~

**Step c (compiler, parser, integration test projects).** One test failed. No step-c timing figure for commit 1 is in
any surviving text [LOST].

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L226-235]

~~~~~text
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
~~~~~

**Step d (vectors, the bundle's probes, window 1's probe sets).** Seven items and one message of window 1's set
`s07/rv-corr/probes` moved toward the specification; nothing else of window 1 moved; and the bundle probe V046 did not
move as the list allows (the defect of reading (h)). The vector and bundle-probe answers beyond these are [LOST].

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L186-202]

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

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L213-215]

~~~~~text
   list's rows were checked against commit 1's step d outputs (`a3/c1/d/probes-w1/answers.tsv` against
   `ref/d2-r2/probes-w1/answers.tsv`): no other file of window 1's sets moved, and no other item of these three.
   **Nothing else widens**: every other window-1 probe stays "no move" but under K14.
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L237-240] (reading (h) restated: V046-EA0006 did not move)

~~~~~text
6. **The session's readings (h) and (i), recorded with answers 48a to 48d** (quoted above; the session's, which the
   owner may overturn): (h) commit 1a fixes commit 1's defect named V046 (an indirect eval's two requests passed no
   list of caller's records, so the model of the eval code gave none to the direct evals inside it, and probe
   `V046-EA0006` did not move as the list allows) and carries answer 48d's test revision, gated with steps a to e; (i)
~~~~~

**Step e (test262 eval code, class elements, annexB, both variants).** No step-e move is named among the stops; the
12-04b text lists three kinds of move outside the list, none at step e [inference: step e showed no move outside the
list]; its counts are [LOST].

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L107-116] (the three kinds of move outside the list)

~~~~~text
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
~~~~~

**Verifier.** "a verifier took each step again from 17:38Z to 19:02Z and found the same answers" (12-04b L14).

### 3.4 The stops and how they were answered

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L46] (48a, step b)

~~~~~text
48a (2026-12-04, after A-3 part 1's commit-1 runs a-e at 9b31b903 were seen; Q-155-17, part C's four variants by EE0162): Asked: "At SJL-15.5's commit 1 (the compiler now parses with the shared library and its model), 4 parse-corpus variants move from accepted to refused at P: J000916 and J001961, in strict and sloppy. The library refuses them with JSE1603 "super outside a method" (row EE0162), which the spec requires. The hashed predeclared list does name these lines as moving, but EE0162 is not among their candidate codes, so the stage stopped. The aid's base run already showed these 4 before commit 1 was made. No version of commit 1 could avoid them. How should they be read?" Chosen: "Admit the four by row (Recommended)" — "A dated text written after these runs were seen admits exactly these 4 variants with EE0162 and says why the seed's candidates missed it. Nothing else widens." Not taken: "Read them within the classes"; "Keep them regressions".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L48] (48b, step d)

~~~~~text
48b (2026-12-04, same time; Q-155-18, window 1's probe set s07/rv-corr/probes): Asked: "Window 1's own probe set (s07/rv-corr/probes) is listed as "no move" for SJL-15.5, but 7 of its probes move at commit 1, all toward the spec. Items 8 and 22 of k04-dynfn: Function("", "super.x") and Function("a = super()", "") now give a SyntaxError. Items 26, 45, 46, 60 and 61 of k06-early (super outside a method, `arguments` in a static block or field initialiser, all run through eval) now give a SyntaxError. In k09-gate-forms one message's wording changes. How should these be read?" Chosen: "Admit them by row (Recommended)" — "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens." Not taken: "Keep "no move" binding".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L50] (48c, plan row 1)

~~~~~text
48c (2026-12-04, same time; Q-155-19, row 1's "dynamic functions unmoved" against PR-155-4): Asked: "Plan row 1 expects "dynamic functions unmoved" (PR-155-10). The library's check of a dynamic function's parameters and body is indeed unchanged: it keeps the model off. But the engine then compiles the assembled source with the compiler, and under PR-155-4 the compiler now parses with the model on. That compile is what makes Function("", "super.x") a SyntaxError (k04 items 8 and 22 in the last question). PR-155-4 and row 1's wording cannot both hold. Which reading stands?" Chosen: "Row 1 means the check (Recommended)" — "A dated reading says row 1's "dynamic functions unmoved" means the dynamic-function check (SharedSyntaxBridge.CheckDynamicFunction). The compile that follows is the compiler's own parse under PR-155-4, and its moves are admitted by row (the previous question)." Not taken: "Model off for that compile".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L52] (48d, step c)

~~~~~text
48d (2026-12-04, same time; Q-155-20, the compiler test with super in a non-method): Asked: "One Broiler.JS compiler test now fails: PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype. Its program writes `super.x` inside `run: function () {...}`, a plain function-valued property rather than a method. The spec makes that a SyntaxError, so the library now refuses it, while the test expects 9. It is not a closure-sensitive suite (part D) and the list does not name it. What should happen to the test?" Chosen: "Revise it to a method (Recommended)" — "In commit 1's follow-up, the test's property becomes the method `run() {...}`, with a dated comment quoting the old line. It still checks what it was written for: a super assignment targets the home object's prototype through the property cache. The revision is named in the dated text." Not taken: "Expect the SyntaxError"; "Delete the test".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L54] (readings (h) and (i), the session's)

~~~~~text
Session readings under the 2026-10-18 direction at the same time (alternatives recorded): (h) the V046 defect of commit 1 (no caller records for an indirect eval's two requests, JSGlobal.cs:144-147 -> FastCompiler.RequestFor and DirectEvalSupport.ValidateIndirectEval) is fixed in a new commit 1a after commit 1 (never amend), with 48d's test revision, gated with steps a-e (alternative: fold it into commit 2); (i) commit 1's retention of the whole parse result by every FastCompiler (fixer's addendum D) is reduced in commit 1a to the callee-offset -> encoded caller records map MapDirectEvalCalls reads from the model once (a read of the model, not a second computation), if commit 1a's comparison shows no move from it (alternative: keep the retention and measure it at part J).
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L26-31] (when the text of 12-04b was fixed: before commit 1a)

~~~~~text
**When it was fixed, and when it is filed.** This text was fixed, and its SHA-256 logged with the time, before commit
1a was made, built or compared, and before any run of part I; its companion list (item 2 below) was logged with it. It
is filed byte-identical to the text so logged, with the revisions of 2026-12-03c and 2026-12-04, on a records branch
that merges before the base commit exists, so that the logged SHA-256 shows that nothing in it was changed after any
SJL-15.5 scratch run or comparison taken between its logging and its filing; those runs and comparisons are seen as
they are taken.
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/hashes-log/a0-hashes.txt@18345e2b L40, excerpt]

~~~~~text
written after A-2's reference run, A-3 step 0's text and A-3 part 1's commit 1 (9b31b903) and its gated steps a-e were seen, fixed before commit 1a and before any run of part I
~~~~~

Answer 46a's literals were later narrowed by 50c to one file (section 5).

### 3.5 Admissions by row (the first companion list, 2026-12-04b)

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-04b.tsv@18345e2b L1-21] (the whole list; rows 14-21 are window 1's and are not read in the redo under 89a)

~~~~~text
# SJL-15.5's predeclared list, addendum of 2026-12-04b: the rows the owner's answers 48a and 48b (Q-155-17, Q-155-18) admit,
# beside list/predeclared.md (hashed 2026-12-03T19:14:11Z, 0cde59d3...), which is not edited. From its logging on, "the hashed
# predeclared list" is predeclared.md plus this file. Written 2026-12-04 by s155/a3/text-b/make_addendum.py from commit 1's kept
# outputs (a3/c1/a, a3/c1/b, a3/c1/d at 9b31b903) against A-2's reference (ref/a, ref/d2-r2), after commit 1's runs were seen and
# before commit 1a; carried by texts/decision-rule-revised-2026-12-04b.md. Each row: what moved, its row, and the answer that
# admits it. Nothing else widens: any other move stops the step, as predeclared.md says. Window-1 items are 0-based, in the
# order each probe's array lists them; a probe row's library row is the session's reading of the library's source (the probe
# runner records each item's error name only), which the owner may overturn.
entry	set	id-or-file	variant-or-item	base (783e5759)	after (commit 1, 9b31b903)	row	class or kind	admitted by
part-c-P	conformance/parse/corpus.manifest	J000916	strict	accepted	refused: Broiler.JavaScript.Ast.Misc.FastParseException: 'super' keyword unexpected here	EE0162 (JSE1603 super.outside-method, the library's first and only diagnostic)	E (K refused at both commits; K's message 'super' keyword is only valid inside a derived class constructor -> 'super' keyword unexpected here is class M, section 3.3)	48a: "A dated text written after these runs were seen admits exactly these 4 variants with EE0162 and says why the seed's candidates missed it. Nothing else widens."
part-c-P	conformance/parse/corpus.manifest	J000916	sloppy	accepted	refused: Broiler.JavaScript.Ast.Misc.FastParseException: 'super' keyword unexpected here	EE0162 (JSE1603 super.outside-method, the library's first and only diagnostic)	E (K refused at both commits; K's message 'super' keyword is only valid inside a derived class constructor -> 'super' keyword unexpected here is class M, section 3.3)	48a: "A dated text written after these runs were seen admits exactly these 4 variants with EE0162 and says why the seed's candidates missed it. Nothing else widens."
part-c-P	conformance/parse/corpus.manifest	J001961	strict	accepted	refused: Broiler.JavaScript.Ast.Misc.FastParseException: 'super' keyword unexpected here	EE0162 (JSE1603 super.outside-method, the library's first and only diagnostic)	E (K refused at both commits; K's message 'super' keyword is only valid inside a derived class constructor -> 'super' keyword unexpected here is class M, section 3.3)	48a: "A dated text written after these runs were seen admits exactly these 4 variants with EE0162 and says why the seed's candidates missed it. Nothing else widens."
part-c-P	conformance/parse/corpus.manifest	J001961	sloppy	accepted	refused: Broiler.JavaScript.Ast.Misc.FastParseException: 'super' keyword unexpected here	EE0162 (JSE1603 super.outside-method, the library's first and only diagnostic)	E (K refused at both commits; K's message 'super' keyword is only valid inside a derived class constructor -> 'super' keyword unexpected here is class M, section 3.3)	48a: "A dated text written after these runs were seen admits exactly these 4 variants with EE0162 and says why the seed's candidates missed it. Nothing else widens."
probe-w1	s07/rv-corr/probes	k04-dynfn.js (sha256 075091535841a13424d1e933a66bd5db0763288d67cab22402318737e8df8f3c)	item 8: Function("", "super.x")	no	SyntaxError	EE0075 (a SuperProperty in a function's body, clause 15.2.1); the session's reading of the library's source, not a run	outcome, toward the specification	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
probe-w1	s07/rv-corr/probes	k04-dynfn.js (sha256 075091535841a13424d1e933a66bd5db0763288d67cab22402318737e8df8f3c)	item 22: Function("a = super()", "")	Error	SyntaxError	EE0076 (a SuperCall in a function's parameters, clause 15.2.1); the session's reading of the library's source, not a run	outcome, toward the specification	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
probe-w1	s07/rv-corr/probes	k06-early.js (sha256 c9ba81cc1ed7787460552aeee1e930ec6a9191cde8206d4ae654f258f5a8f863)	item 26: "function f6(){ super.x }" by an indirect eval	ok	SyntaxError	EE0075 (a SuperProperty in a function's body, clause 15.2.1); the session's reading of the library's source, not a run	outcome, toward the specification	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
probe-w1	s07/rv-corr/probes	k06-early.js (sha256 c9ba81cc1ed7787460552aeee1e930ec6a9191cde8206d4ae654f258f5a8f863)	item 45: "class A5 { static { arguments } }" by an indirect eval	ok	SyntaxError	EE0138 (ContainsArguments of a static block, clause 15.7.1); the session's reading of the library's source, not a run	outcome, toward the specification	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
probe-w1	s07/rv-corr/probes	k06-early.js (sha256 c9ba81cc1ed7787460552aeee1e930ec6a9191cde8206d4ae654f258f5a8f863)	item 46: "class A6 { x = arguments }" by an indirect eval	ok	SyntaxError	EE0130 (ContainsArguments of a field's initialiser, clause 15.7.1); the session's reading of the library's source, not a run	outcome, toward the specification	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
probe-w1	s07/rv-corr/probes	k06-early.js (sha256 c9ba81cc1ed7787460552aeee1e930ec6a9191cde8206d4ae654f258f5a8f863)	item 60: "class A9 { constructor(){ super() } }" by an indirect eval	ok	SyntaxError	EE0121 (HasDirectSuper of the constructor of a class with no heritage, clause 15.7.1); the session's reading of the library's source, not a run	outcome, toward the specification	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
probe-w1	s07/rv-corr/probes	k06-early.js (sha256 c9ba81cc1ed7787460552aeee1e930ec6a9191cde8206d4ae654f258f5a8f863)	item 61: "({ m(){ super() } })" by an indirect eval	ok	SyntaxError	EE0015 (HasDirectSuper of an object literal's method, clause 13.2.5.1); the session's reading of the library's source, not a run	outcome, toward the specification	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
probe-w1	s07/rv-corr/probes	k09-gate-forms.js (sha256 40cf16c6c0e676daba90c1eeb89510402cf75e1d0e58ed093d68cb759cdede88)	the whole program (its uncaught SyntaxError, from the direct eval "(o) => #q in o" in class Q3's static computed key)	THROWS SyntaxError: Private name is not declared in an enclosing class	THROWS SyntaxError: Private field '#q' must be declared in an enclosing class	message id class.private-name.undeclared, row EA0009 (AllPrivateIdentifiersValid of eval code against the private names its caller sees); the session's reading of the library's source, not a run	message only: same SyntaxError, another text (class M's form)	48b: "The same dated text admits these 7 probes with their new SyntaxError answers and the one changed message, each with its row (EE0162, EE0131/EE0138's kind). Nothing else widens."
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-04b.md@18345e2b L204-212] (the rows are the session's reading of the library's source)

~~~~~text
   **The rows are the session's reading**, which the owner may overturn: the window-1 runner records each item's error
   name only, so each row is read from the library's source at `783e5759` (`Broiler.ECMAScript.Frontend`, which
   SJL-15.5 does not change: `DeclarationsWalk.cs`, `FunctionRows`, `MethodCallRow` and `ProgramSemantic`, and
   `SemanticRows.cs`), for the source each item compiles: the dynamic function's assembled source
   (`JSFunction.cs:1341`, a function expression) for the two `k04-dynfn.js` items, and eval code for the others. Answer
   48b's chosen text names the rows by kind, "(EE0162, EE0131/EE0138's kind)": a `super` outside a method, and
   `arguments` in a static block or field initialiser; the rows above are those kinds' rows for each item's place
   (EE0075, EE0076, EE0121 and EE0015 for a `super` in a function's body or parameters or in a method that admits no
   SuperCall; EE0138 for a static block's `arguments` and EE0130, not EE0131, for a field initialiser's). The companion
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L149-157] (50b: the companion list's per-item rows stand)

~~~~~text
2. **The rows of the window-1 probe items of 2026-12-04b stand as its companion list gives them** (answer 50b). Item 3
   of the revision of 2026-12-04b admits seven items and one message of window 1's probe set `s07/rv-corr/probes`, each
   with a row its companion list (`predeclared-addendum-2026-12-04b.tsv`, SHA-256
   `d7e5d019030cf42613b16ee75b864fdb07dba94d849f8ed2d43253f05670fb8d`) gives as the session's reading of the library's
   source: `k04-dynfn.js` item 8 EE0075 and item 22 EE0076; `k06-early.js` items 26 EE0075, 45 EE0138, 46 EE0130, 60
   EE0121 and 61 EE0015; `k09-gate-forms.js`'s message EA0009. Answer 48b's chosen text named the rows by kind, "(EE0162,
   EE0131/EE0138's kind)". *As it now reads* (answer 50b's chosen text): that parenthetical named the kinds loosely, and
   the companion list's per-item rows stand as the rows; the items and answers admitted do not change. The rows are read
   from the source, not from a run, as that list says. *The session's reading*, which the owner may overturn: the words
~~~~~

[MERGED docs/evidence/sjl-15-001/README.md@18345e2b L1332-1336] (README disclosures: "eight" is seven items and one message; 46a narrowed by 50c)

~~~~~text
- The text of 2026-12-04b says "eight" window-1 probe items (in its "What it does not admit" and "What it decides"
  sections); the eight are seven probe items and one changed message, as its own item 3 and the owner's answer 48b
  say. Read "eight" so.
- The text of 2026-12-04b reads 46a's "the file the commit moves them to" of each literal alone; the owner's answer 50c
  ("One file only") later settled it the narrow way, carried by the text of 2026-12-05.
~~~~~

## 4. Commit 1a (`a7c25740`): V046's caller records, 48d's test revision, the parse kept smaller

**What and why.** Reading (h) put the V046 fix and answer 48d's revision into a new commit after commit 1 ("never
amend"); reading (i) reduced what each compiler keeps of the parse, if 1a's comparison showed no move from it. That
(i) was carried out at 1a is stated by the part J protocol note:

[MERGED docs/evidence/sjl-15-001/README.md@18345e2b L1446-1452]

~~~~~text
- **The retention of the compiler's parse result** (an item the session left open at SJL-15.5's first commit, "decide
  before part J's lane measurement"; its reading (i) of 2026-12-04 reduced the retention of the whole parse result, in
  the commit after the first, to the map from a callee's offset to its encoded caller records, which the compiler reads
  from the model once; a later commit keeps, the same way, a map of the per-function facts it reads from the model):
  the arms are measured as their commits hold them, and the after commit's retention is
  recorded in its cut-over record (a reading of the session's, under the owner's direction of 2026-10-18; the owner may
  rule otherwise). *Not taken:* a further change to the retention before the merge for part J's sake, which would be a
~~~~~

[inference] Commit 1a also introduced the empty list of caller records for an indirect eval, held through evaluation;
reading (n) at 1b names "1a's extent, held through evaluation" as the alternative it narrowed (section 5).

**Steps.** Candidate `7aad16d4`, steps a-e 2026-12-04T23:23:04Z to 2026-12-05T00:31:48Z (12-05 L9); no stop at 1a is
recorded, and 1a was committed at 00:32:56Z. Its step answers are not stated in any surviving text [LOST]; the text of
2026-12-05 was written after them and admits nothing from them. [inference] V046 moved at 1a toward the specification
(C1 EA0007: `undefined` -> SyntaxError) and the revised test passed, since those were 1a's purpose and no stop followed;
no record says so. The reviews of 1a found two loose places in the text of 12-04b:

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L101-104]

~~~~~text
not a duplicate parameter. The stage stopped before commit 2 (answer 50a). The review of commit 1a and of the revision
of 2026-12-04b found two loose places in that revision: the rows of the window-1 probe items its companion list gives
are not the ones answer 48b's parenthetical names (answer 50b), and its reading of answer 46a let the two literals stand
in two files (answer 50c).
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L48] (50b)

~~~~~text
50b (2026-12-05, same time; Q-155-22, 48b's rows): Asked: "Your answer 48b admitted window 1's moved probes "each with its row (EE0162, EE0131/EE0138's kind)". That wording was mine, written loosely in the question. Reading the library's source, the stage gave each item its own row: EE0075, EE0076, EE0138, EE0130, EE0121, EE0015 and EA0009. For example, `arguments` in a field initialiser is EE0130, not EE0131. These rows come from reading the source, not from a run. Which rows stand?" Chosen: "The rows read from source (Recommended)" — "A dated note says 48b's parenthetical named the kinds loosely, and the addendum's per-item rows (EE0075, EE0076, EE0138, EE0130, EE0121, EE0015, EA0009) stand as the rows. The items and answers admitted do not change." Not taken: "Only the rows 48b named".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L50] (50c)

~~~~~text
50c (2026-12-05, same time, before any part I run; Q-155-23, 46a and two files): Asked: "Your answer 46a admits 44a's two exception messages "wherever those exact two literals stand in CreateClass.cs at the after commit (or the file the commit moves them to, named in the records)". If the port moved the two literals to two different files, does 46a still admit them? The session reads it narrowly for now: both in one file." Chosen: "One file only (Recommended)" — "Both literals must stand in CreateClass.cs or in one file the commit moves them to, named in the records. If they are split across two files, they are not admitted." Not taken: "Each in its own file".
~~~~~

## 5. Commit 1b (`503df57a`): the indirect eval's empty caller list narrowed

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L52] (readings (n), (o) and (p), the session's)

~~~~~text
Session readings under the 2026-10-18 direction at the same time (alternatives recorded): (n) commit 1b's narrowing stands: an indirect eval's empty list of caller records is held around its own compile only, so compiles started while its code runs get none (alternative: 1a's extent, held through evaluation); (o) commit 1b's four new CS0419 warnings (ambiguous `<see cref="Eval"/>` at JSContext.cs:2290, :2785, :2786, :2789) are fixed by a new commit 1c qualifying the crefs, gated a-e, before commit 2 (alternative: fold into commit 2); from here every A-3 step also fails on any new build warning against the reference; (p) the owed `docs/public-api.md` row for the `DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload goes in A-3's records commit (alternative: in commit 1c).
~~~~~

**What.** (n): an indirect eval's empty list of caller records is held around its own compile only. (o): 1b brought
four new CS0419 warnings (ambiguous `<see cref="Eval"/>` at `JSContext.cs:2290, :2785, :2786, :2789`) [inference: 1b
added or changed a member named `Eval` that made those crefs ambiguous; not recorded]. (p): the
`DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload owes a `docs/public-api.md` row, to go in A-3's
records commit; which commit added the overload [LOST], and whether R1 carried the row [LOST].

**Steps.** Candidate `4ebb3055`, 00:55Z to 02:03Z; a verifier's steps a-e at 1b 02:06Z to 03:12Z, same answers (12-05
L11-12). No stop at 1b is recorded; its step answers are [LOST] but for: the strict duplicate-parameter variants' codes
at 1b, and the CreateClass literals unchanged:

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L133-135]

~~~~~text
   - **Their strict variants stay refused**, at P and at K, at the base and at commit 2's candidate, the library
     refusing them with `scope.parameter.duplicate` (`JSE1580` for `J000072`, `JSE1530` for `J001979`, as the codes
     reading aid gives them at the base and at commit 1b). A strict variant that moves is not admitted.
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L176-177]

~~~~~text
   - **Where they stand now.** At commit 1b (`503df57a`), which does not change that file, both stand where they stood
     at `783e5759`, at its lines 104 and 107.
~~~~~

The build-warning stop rule that (o) adds applies from here on to every A-3 step ("from here every A-3 step also fails
on any new build warning against the reference").

## 6. Commit 1c (`38c38f8f`): the crefs qualified

**What.** Reading (o): "fixed by a new commit 1c qualifying the crefs, gated a-e, before commit 2" (12-05 L52). Its
code is [LOST]. **Steps.** 2026-12-05T10:43:00Z to 17:21:44Z; verifier a-e 2026-12-06 16:04Z to 21:15Z, same answers
(12-06 L7-8, L13-14). No stop at 1c is recorded. Its step-d answer for the three syntax vectors (still SyntaxError):

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L119-121]

~~~~~text
   - **The vectors**, as commit 2's candidate's step d gives them against A-2's reference (`ref/d1`) and against commit
     1c (`c1c/d`), each `error: SyntaxError` (classified divergence) at `783e5759` and at commit 1c and its expected value
     (match, the divergence no longer holding) at commit 2's candidate; each is in
~~~~~

Commit 1c is the branch head B-0 records (12-08 L5-6), and the base of `358fec68` and `27d7db41`.

## 7. Commit 2: the compiler's own early-error checks deleted

### 7.1 What it changed

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/corr/correspondence.tsv@18345e2b L14, field 5 of the tab-separated line] (row FF2: the commit that moves it)

~~~~~text
2 (FastCompiler.EarlyErrors' HasSimpleParameterList and CollectParameterNames deleted), 3 (FunctionFacts.HasSimpleParameterList, ParameterNames, HasParameterExpressions)
~~~~~

Rows DE3, LB1, PN1 and EE1 name commit 2 too (their field 5, quoted in section 3.1: commit 2 deletes the compiler's
checks, "no outcome moves against 1"; DE3: "no further move").

[MERGED docs/evidence/sjl-15-001/dispositions.md@18345e2b L23-26] (the deletion list's members commit 2 takes [inference: those rows' field 5 names them for commit 2])

~~~~~text
| `SyntaxValidation` | `Broiler.JavaScript.Compiler/SyntaxValidation.cs:11`, internal, whole: `ValidateProgram` (`:21`), the module checks (`:75`, `:124`), `ContainsDirectEvalVarConflict` (`:454`), `VarDeclaredNamesCollector` (`:235`), `ControlFlowValidator` (`:491`), `StrictModeValidator` (`:702`) with `PrivateNameUsage` (`:1299`), and the token re-scan `ContainsLegacyOctalLiteral`, which decision D41 already deletes at SJL-14's cut-over | The type, whole; no public disposition, since it is internal | The model's early errors (rows EE1, LB1, PN1, MR1, DE3) |
| `FastCompiler.EarlyErrors` | `Broiler.JavaScript.Compiler/FastCompiler.EarlyErrors.cs`: `ValidateFunctionEarlyErrors` (`:13`), `HasSimpleParameterList` (`:34`), `ParameterNamesContain` (`:49`), `CollectParameterNames` (`:62`), `CollectBindingNames` (`:69`), `ContainsLegacyOctalLiteral` (`:99`), `TryGetLegacyOctalToken` (`:128`) and `LegacyOctalLiteralDetector` (`:106`), all private | The partial file, whole; no public disposition | The model's per-function facts (strictness, simplicity: rows FF1, FF2) and early errors |
| The early-error checks in `Visit*` | `Expressions/FastCompiler.VisitCallExpression.cs:397` (a super call outside a derived constructor), `Expressions/FastCompiler.VisitMemberExpression.cs:25` (a super property outside a method), `Expressions/FastCompiler.VisitIdentifier.cs:344` (`arguments` in a field initialiser), `Statements/FastCompiler.Module.cs:147` (an export of no declared binding), as the stage table's `js_site` names them, and every other `throw new FastParseException` of a `Visit*` method for a row the stage table assigns `semantics` | The checks, line by line; the methods stay, since they lower | The model's early errors (rows EE1, MR1) |
| `DirectEvalSupport.Validate` and its checks | `Broiler.JavaScript.Compiler/DirectEvalSupport.cs`: `Validate` (`:706`), `ValidateDirectEvalEarlyErrors` (`:248`), `DirectEvalEarlyErrorValidator` (`:265`), `IsRestrictedDeclaration` (`:827`), `ContainsRestrictedDeclarator` (`:844`), the `ContainsRestrictedBinding` overloads (`:856`, `:869`, `:881`), `IsRestrictedName` (`:893`), all private, and the re-scan `ContainsStrictReservedWordUsage` (`:771`), which decision D41 already deletes at SJL-14's cut-over | The private members; the public type stays (below) | The library's parse of eval code with the inherited context, and the model's early errors over it (rows FF6, PN1, EE1, DE3) |
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L95, excerpt]

~~~~~text
SJL-15.5's commit 2 (the compiler's own early-error checks deleted, the library reporting them at the parse with the
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L122-126] (the deleted duplicate-parameter check)

~~~~~text
   - **The cause** is the check commit 2 deletes with `SyntaxValidation`: at `783e5759`,
     `Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768` throws that message wherever a function is strict
     or is an arrow, a generator, an async function, a method or has non-simple parameters, and has a duplicate
     parameter name (`:761-768`). The library, which reports the early errors once the check is gone, accepts both
     programs.
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L136-143] (the two tests revised in commit 2 (50a))

~~~~~text
   - **The two tests' revision, named.** At `783e5759`, `CompilerTests.Duplicate_Params_Rejected_In_Generators`
     (`Broiler.JS/Broiler.JavaScript.Compiler.Tests/CompilerTests.cs:2895-2899`) asserts that `function* g(a, a) {}`
     throws, and `CompilerTests.Duplicate_Params_Rejected_In_Async_Functions` (`:2902-2906`) that
     `async function f(a, a) {}` throws. They are revised **in commit 2**: each puts its program under `"use strict"`,
     with a dated comment quoting the old line, and nothing else in them changes; they still check a rejection the
     specification requires. The tests are not among the closure-sensitive suites part D reads
     (`inputs/closure-suites.txt`), so `decision-rule.md:136`'s listing of revised tests does not reach them; they are
     named here as answer 50a's chosen text says.
~~~~~

What the A-5 review of 2026-12-07 read in the candidate `27d7db41`'s diff (Broiler.VM's log keeps the edit commands of
`s155/a5/review-commit2-commit3a.md`, whose items quote them; the review file itself, its items 2-1 to 2-3, and the
diff are [LOST]):

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt@731c0afc L393, excerpt] (item 2-4 as first drafted)

~~~~~text
("| 2-4 | `MapFunctionFacts` keys functions by the offset of the node and **silently keeps the first** of two at the same offset (`!functionFactsByOffset.ContainsKey(...)`). A collision would make one function read another's facts, while a missing function throws. | Count collisions in a debug assertion or throw; B-2 reads that none occurs over the corpus. | [S] |"
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt@731c0afc L393, excerpt] (item 2-5 as revised at 13:28Z)

~~~~~text
"| 2-5 | *Withdrawn as first drafted* (it said `ParameterNamesContain` was added and never called; it is called). Restated: commit 2 replaces the static helper it deletes with `FastCompiler.EarlyErrors.cs` (diff `:452`) by an instance method of the same name in `FastCompiler.ModelFacts.cs` (`:753`) that reads `FunctionFactsOf(function).ParameterNames`; the existing call in `FastCompiler.cs` (base `:796`, `if (ParameterNamesContain(currentFunction, name))`) is unchanged by commit 2's hunks and by 3a's draft. | Keep it. Check that the call keeps its behaviour: the model's `ParameterNames` must list what the old walk over the parameter list collected (destructured names, defaults, rest), and not `arguments` unless a parameter is spelled so (the method's own comment); read at the gated step d, with a probe of a destructured and a rest parameter shadowing a body name. | [S] |"
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt@731c0afc L86, excerpt] (a command that reads the diff without those three files; [inference] the diff touched them)

~~~~~text
awk '/^diff --git/{skip=($0 ~ /SyntaxValidation.cs|EarlyErrors.cs|DirectEvalSupport.cs/)} !skip' $W/commit2-candidate-27d7db41-over-38c38f8f.diff
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt@731c0afc L230, excerpt] (names the critique searched for in commit 2's and 3a's diffs; the counts it printed are [LOST])

~~~~~text
for m in MapFunctionFacts functionFactsByOffset ParameterNamesContain MapAnnexBAliases TryResolveArrowArgumentsEvalShadow "has no module environment cell" NamedEvaluationName EnvironmentOf DynamicReason AnnexBVarScope ArgumentsNeeded DirectEvalInParameters DirectEvalInBody DirectEvalOrWithWithin ForLoopPreparation SeparateVariableParameterNames; do echo "$m: c2=$(grep -c "$m" $D2) c3=$(grep -c "$m" $D3)"; done
~~~~~

**Model API used** by commit 2 (as far as recorded): the library's early errors at the parse in place of the deleted
checks (rows EE1, LB1, PN1, DE3); `FunctionFactsOf(function).ParameterNames` through a per-function facts map keyed by
the node's offset (`MapFunctionFacts`, `functionFactsByOffset`), which the part J note calls "a map of the per-function
facts it reads from the model" kept by "a later commit" (section 4) [inference: that later commit is commit 2]. Whether
3a4ab10f made the map throw on a collision, as review item 2-4 proposed and 74a later required of 3a's offset map, is
[LOST]. What else 27d7db41 changed beyond 358fec68 ("rebuilt") is [LOST].

### 7.2 Candidate `e44f57f7` (over 1a): step a stopped, answer 50a

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L46] (50a)

~~~~~text
50a (2026-12-05, after A-3 part 2's commits a7c25740 (1a) and 503df57a (1b), their gated steps a-e and commit 2's candidate e44f57f7 step a were seen; Q-155-21, duplicate parameters in sloppy async and generator functions): Asked: "SJL-15.5's commit 2 deletes Broiler.JS's own early-error checks. Its candidate moves two sloppy-mode inputs at K from refused to accepted: J000072 `async function f(a, a) {}` and J001979 `function* g(a, a) {}`. The base refused them through its duplicate-parameter check. The spec requires unique parameters for these functions only in strict code (ECMA-262 15.5.1, 15.8.1), so the library accepts them, and their strict variants stay refused. The hashed list allows no K move from refused to accepted except under K4, so the stage stopped. Two compiler tests assert a throw for exactly these cases. How should this be handled?" Chosen: "Admit + tests to strict (Recommended)" — "A dated text admits the two sloppy variants by row (refused to accepted, the deleted check). CompilerTests.Duplicate_Params_Rejected_In_Generators and ..._In_Async_Functions put their program under "use strict", with a dated comment, so they still check a rejection the spec requires." Not taken: "Admit + tests expect accept"; "Keep them regressions".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L114-121]

~~~~~text
   - **The variants**, as commit 2's candidate's step a gives them against A-2's reference (`ref/a`) and against commit
     1a, each at the configuration K refused at `783e5759` (and at commits 1, 1a and 1b) with
     `Broiler.JavaScript.Runtime.JSException:SyntaxError`, `Duplicate parameter name not allowed in this context`, and
     accepted at commit 2's candidate; at P each is accepted at both:
     - `J000072` sloppy, `async function f(a, a) {}` (the program of the test
       `CompilerTests.Duplicate_Params_Rejected_In_Async_Functions`);
     - `J001979` sloppy, `function* g(a, a) {}` (the program of the test
       `CompilerTests.Duplicate_Params_Rejected_In_Generators`).
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-05.md@18345e2b L127-135]

~~~~~text
   - **The specification** (the session's reading, which the owner may overturn): ECMA-262 15.5.1 (generator function
     definitions) and 15.8.1 (async function definitions) apply the early errors of UniqueFormalParameters to the
     function's FormalParameters only where "the source text matched by FormalParameters is strict mode code"; both
     parameter lists are simple, so in sloppy code a duplicate name is no early error and both programs are valid. The
     move is toward the specification. No row of `corrections.tsv`, `class-t.tsv` or `class-e.tsv` names an
     acceptance, so the two are admitted by row, as answer 50a says, and not by a class.
   - **Their strict variants stay refused**, at P and at K, at the base and at commit 2's candidate, the library
     refusing them with `scope.parameter.duplicate` (`JSE1580` for `J000072`, `JSE1530` for `J001979`, as the codes
     reading aid gives them at the base and at commit 1b). A strict variant that moves is not admitted.
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-05.tsv@18345e2b L9-11] (the second companion list's rows)

~~~~~text
entry	set	id-or-file	variant-or-item	base (783e5759)	after (commit 2)	row	class or kind	admitted by
part-c-K	conformance/parse/corpus.manifest	J000072	sloppy	refused: Broiler.JavaScript.Runtime.JSException:SyntaxError: Duplicate parameter name not allowed in this context (the compiler's own duplicate-parameter check, Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768 at 783e5759)	accepted (commit 2's candidate e44f57f7, step a; the library accepts the program, as the codes reading aid gives it at the base and at commit 1b)	no row of corrections.tsv, class-t.tsv or class-e.tsv (none names an acceptance); admitted by row: the check commit 2 deletes with SyntaxValidation (the session's reading of the specification: ECMA-262 15.5.1 and 15.8.1 apply UniqueFormalParameters' early errors to a generator's or an async function's FormalParameters only where they are strict mode code)	K refused to accepted, toward the specification; P accepted at both; the strict variant stays refused at P and K (the library's JSE1580:scope.parameter.duplicate); the program `async function f(a, a) {}` is the test CompilerTests.Duplicate_Params_Rejected_In_Async_Functions's, revised in commit 2 under "use strict"	50a: "A dated text admits the two sloppy variants by row (refused to accepted, the deleted check). CompilerTests.Duplicate_Params_Rejected_In_Generators and ..._In_Async_Functions put their program under "use strict", with a dated comment, so they still check a rejection the spec requires."
part-c-K	conformance/parse/corpus.manifest	J001979	sloppy	refused: Broiler.JavaScript.Runtime.JSException:SyntaxError: Duplicate parameter name not allowed in this context (the compiler's own duplicate-parameter check, Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768 at 783e5759)	accepted (commit 2's candidate e44f57f7, step a; the library accepts the program, as the codes reading aid gives it at the base and at commit 1b)	no row of corrections.tsv, class-t.tsv or class-e.tsv (none names an acceptance); admitted by row: the check commit 2 deletes with SyntaxValidation (the session's reading of the specification: ECMA-262 15.5.1 and 15.8.1 apply UniqueFormalParameters' early errors to a generator's or an async function's FormalParameters only where they are strict mode code)	K refused to accepted, toward the specification; P accepted at both; the strict variant stays refused at P and K (the library's JSE1530:scope.parameter.duplicate); the program `function* g(a, a) {}` is the test CompilerTests.Duplicate_Params_Rejected_In_Generators's, revised in commit 2 under "use strict"	50a: "A dated text admits the two sloppy variants by row (refused to accepted, the deleted check). CompilerTests.Duplicate_Params_Rejected_In_Generators and ..._In_Async_Functions put their program under "use strict", with a dated comment, so they still check a rejection the spec requires."
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md@18345e2b L36-38] (59a: the same two admitted at part C (asked after A-3's scratch steps, before any judged run))

~~~~~text
- 59a (Q-155-26, SJL-15.5; asked 2026-12-07 ~20:45Z, before any judged SJL-15.5 run, while W2-8b ran). Q: J000072 `async function f(a, a) {}` and J001979 `function* g(a, a) {}` (sloppy), admitted by answer 50a "beside SJL-15.5's predeclared list, not a class of this rule", move at K from refused to accepted; part C's hashed classifier has no class for a move to acceptance, so part C cannot read MET while they move. How should the judged reading treat them?
  Chosen: "Admit the two by row now (Recommended)" - before any judged run, a dated rule file admits at part C exactly these two K moves (J000072, J001979 sloppy; refused at the base, accepted after), by row, with the deleted check and ECMA-262 15.5.1, 15.8.1, as 50a admitted them to the list; it says it was written after SJL-15.5's scratch steps were seen. Strict variants stay refused; nothing else widens. A part A row of the same kind, if B-2's mandatory local test262 shows one, comes to the owner by row then, before B-5 and B-6.
  Not taken: "Admit by cause, at C and A"; "Read 50a as already admitting them"; "Leave them regressions".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md@18345e2b L100-103]

~~~~~text
1. **Two sloppy parse-corpus variants admitted at part C, by row** (answer 59a). Part C admits, besides the differences
   in C1, E, T and M, exactly these two, each by its row:
   - `J000072`, variant sloppy, entry point K: `async function f(a, a) {}`, refused at the base, accepted after;
   - `J001979`, variant sloppy, entry point K: `function* g(a, a) {}`, refused at the base, accepted after.
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md@18345e2b L131-133] (part A rows of the same kind go to the owner by row after B-2)

~~~~~text
3. **Part A, by row, later** (answer 59a's last sentence): a part A row of the same kind (a test262 row that moves from
   refused to accepted because the duplicate-parameter check is deleted), if B-2's mandatory local test262 shows one,
   comes to the owner by row then, before B-5 and B-6. This file admits none at part A.
~~~~~

### 7.3 Candidate `358fec68` (over 1c): steps a to d, step d stopped, answer 53a

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L49] (53a)

~~~~~text
53a (2026-12-06, after A-3 part 3's commit 1c 38c38f8f, commit 2's candidate 358fec68 steps a-d (c2b/a-d) and commit 3's development checks dev4-dev6 were seen; Q-155-24, STOP-2): Asked: "SJL-15.5 (Q-155-24, commit 2): deleting Broiler.JS's duplicate-parameter check (the same cause as your 50a) moved three engine vectors from SyntaxError to the spec's expected value: ee0097 `function* g(a, a) {...}`, ee0111 `async function* g(a, a) {}` and ee0147 `async function f(a, a) {}`. The corpus already records all three as divergence D42, "a correction of Broiler.JS". The predeclared list never covered them, because A-0's vector list took only semantics-area divergences, not syntax-area ones. Should they be admitted?" Chosen: "Admit the three by row (Recommended)" — "A dated text with a third addendum admits ee0097, ee0111 and ee0147 by row: they move from SyntaxError to the expected value, because the duplicate-parameter check is deleted, as with 50a. It also names the list's gap (syntax-area vectors were out of scope). Nothing else widens. Commit 2 is rebuilt and its steps retaken." Not taken: "Admit + recheck syntax area"; "Keep them as regressions".
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L119-128]

~~~~~text
   - **The vectors**, as commit 2's candidate's step d gives them against A-2's reference (`ref/d1`) and against commit
     1c (`c1c/d`), each `error: SyntaxError` (classified divergence) at `783e5759` and at commit 1c and its expected value
     (match, the divergence no longer holding) at commit 2's candidate; each is in
     `conformance/vectors/syntax/functions-and-classes.vectors` at corpus revision 45:
     - `syntax/functions-and-classes/ee0097/0001`, `function* g(a, a) { yield a; } g(1, 2).next().value`, expected
       `value: f64:0x4000000000000000` (its `id:` line 497, its divergence line 503);
     - `syntax/functions-and-classes/ee0111/0001`, `async function* g(a, a) {} typeof g`, expected
       `value: str:"function"` (lines 697 and 703);
     - `syntax/functions-and-classes/ee0147/0001`, `async function f(a, a) {} typeof f`, expected
       `value: str:"function"` (lines 1183 and 1189).
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L142-148]

~~~~~text
   - **The list's gap, named.** The three were never predeclared because of what A-0's part E list covered, not because
     the behaviour was new. `predeclared.md:26` defines `DIV` as `scripts/conformance/semantics-divergences.txt`, and
     `:148` makes `part-e.tsv` "every `broiler-js` line of `DIV`": the semantics-area divergence lines only. Syntax-area
     divergence vectors such as these, whose divergence lines stand in the syntax corpus files, were outside its scope,
     and neither answer 50a nor the revision of 2026-12-05 named them.
   - **Nothing else widens**: no other vector move outside `part-e.tsv`, no other move of these three vectors, no
     syntax-area vector besides them (the option "Admit + recheck syntax area" was not taken), and no class.
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared-addendum-2026-12-06.tsv@18345e2b L12-15] (the third companion list's rows)

~~~~~text
entry	set	id-or-file	variant-or-item	base (783e5759)	after (commit 2)	row	class or kind	admitted by
part-e-syntax	conformance/vectors/syntax/functions-and-classes.vectors (corpus revision 45)	syntax/functions-and-classes/ee0097/0001	engine-level (Broiler.JavaScript.Vectors.Tests, Category=EngineCorpus)	error: SyntaxError (classified-divergence: its divergence.broiler-js line, functions-and-classes.vectors:497 id line, :503 divergence line, row D42, "a correction of Broiler.JS (JSD-0083)"; the same at commit 1c)	value: f64:0x4000000000000000 (match, divergence no longer holds; commit 2's candidate 358fec68, step d, c2b/d)	D42 (the corpus's divergence row); admitted by row: the duplicate-parameter check commit 2 deletes with SyntaxValidation (Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768 at 783e5759), the same cause as answer 50a's J000072 and J001979 (the session's reading of the specification: ECMA-262 15.5.1 (generator function definitions) applies UniqueFormalParameters' early errors to the function's FormalParameters only where it is strict mode code)	classified-divergence to match, toward the vector's own expected output; the program "function* g(a, a) { yield a; } g(1, 2).next().value"; a syntax-area vector, outside part-e.tsv, which took only the broiler-js lines of scripts/conformance/semantics-divergences.txt (predeclared.md:26 and :148)	53a: "A dated text with a third addendum admits ee0097, ee0111 and ee0147 by row: they move from SyntaxError to the expected value, because the duplicate-parameter check is deleted, as with 50a. It also names the list's gap (syntax-area vectors were out of scope). Nothing else widens. Commit 2 is rebuilt and its steps retaken."
part-e-syntax	conformance/vectors/syntax/functions-and-classes.vectors (corpus revision 45)	syntax/functions-and-classes/ee0111/0001	engine-level (Broiler.JavaScript.Vectors.Tests, Category=EngineCorpus)	error: SyntaxError (classified-divergence: its divergence.broiler-js line, functions-and-classes.vectors:697 id line, :703 divergence line, row D42, "a correction of Broiler.JS (JSD-0083)"; the same at commit 1c)	value: str:"function" (match, divergence no longer holds; commit 2's candidate 358fec68, step d, c2b/d)	D42 (the corpus's divergence row); admitted by row: the duplicate-parameter check commit 2 deletes with SyntaxValidation (Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768 at 783e5759), the same cause as answer 50a's J000072 and J001979 (the session's reading of the specification: ECMA-262 15.6.1 (async generator function definitions) applies UniqueFormalParameters' early errors to the function's FormalParameters only where it is strict mode code)	classified-divergence to match, toward the vector's own expected output; the program "async function* g(a, a) {} typeof g"; a syntax-area vector, outside part-e.tsv, which took only the broiler-js lines of scripts/conformance/semantics-divergences.txt (predeclared.md:26 and :148)	53a: "A dated text with a third addendum admits ee0097, ee0111 and ee0147 by row: they move from SyntaxError to the expected value, because the duplicate-parameter check is deleted, as with 50a. It also names the list's gap (syntax-area vectors were out of scope). Nothing else widens. Commit 2 is rebuilt and its steps retaken."
part-e-syntax	conformance/vectors/syntax/functions-and-classes.vectors (corpus revision 45)	syntax/functions-and-classes/ee0147/0001	engine-level (Broiler.JavaScript.Vectors.Tests, Category=EngineCorpus)	error: SyntaxError (classified-divergence: its divergence.broiler-js line, functions-and-classes.vectors:1183 id line, :1189 divergence line, row D42, "a correction of Broiler.JS (JSD-0083)"; the same at commit 1c)	value: str:"function" (match, divergence no longer holds; commit 2's candidate 358fec68, step d, c2b/d)	D42 (the corpus's divergence row); admitted by row: the duplicate-parameter check commit 2 deletes with SyntaxValidation (Broiler.JS/Broiler.JavaScript.Compiler/SyntaxValidation.cs:768 at 783e5759), the same cause as answer 50a's J000072 and J001979 (the session's reading of the specification: ECMA-262 15.8.1 (async function definitions) applies UniqueFormalParameters' early errors to the function's FormalParameters only where it is strict mode code)	classified-divergence to match, toward the vector's own expected output; the program "async function f(a, a) {} typeof f"; a syntax-area vector, outside part-e.tsv, which took only the broiler-js lines of scripts/conformance/semantics-divergences.txt (predeclared.md:26 and :148)	53a: "A dated text with a third addendum admits ee0097, ee0111 and ee0147 by row: they move from SyntaxError to the expected value, because the duplicate-parameter check is deleted, as with 50a. It also names the list's gap (syntax-area vectors were out of scope). Nothing else widens. Commit 2 is rebuilt and its steps retaken."
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt@731c0afc L396, excerpt] (358fec68's step c and step d ran during window 2's rehearsal; the A-5 note's source line)

~~~~~text
`a3/standdowns.log` (2026-12-06T16:01:37Z entry: window 2's `s0-manifest`, `s0-mcheck`, `s0-post2` behind SJL-15.5's ⏎ `c2b/c`, `dev6`, `c2b/d`)
~~~~~

### 7.4 Candidate `27d7db41` (rebuilt over 1c): A-3 part 4, and the departure of answer 59c

[MERGED docs/evidence/sjl-15-001/README.md@18345e2b L1337-1339] (README disclosure on the rebuilt candidate's tree)

~~~~~text
- The text of 2026-12-06 says it was written before commit 2's rebuilt candidate was made. That holds for the candidate
  commit object; its tree had been written once, unrun and uncompared, by a review's single run of the rebuild script
  before the text was fixed, which the text's list of what was seen does not name.
~~~~~

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md@18345e2b L8-10]

~~~~~text
(stage A-3, parts 1 to 3); the gated scratch steps of commit 2's candidates `e44f57f7`, `358fec68` and
`27d7db41c4a4d4a03ec7379e6a3b4631d7af6069` (dangling objects over commits 1a and 1c, never committed), the last one's steps
a to d and its step e's first subset taken from 2026-12-06T21:35:55Z to 2026-12-07T00:14:48Z (stage A-3, part 4); and the
~~~~~

[MERGED docs/evidence/sjl-15-001/README.md@18345e2b L1394-1396] (59c)

~~~~~text
- 59c (reading P4-3, SJL-15.5; asked with 59a). Q: commit 2's e-eval-neg held the lock and waited at the idle gate when window 2's push-pending flag appeared, then built and ran after the flag, before window 2's push; nothing committed; every step of commit 2 is retaken. How should decision PR-155-20's note read it?
  Chosen: "A departure, recorded (Recommended)" - the note under PR-155-20 names it as a departure (a step that started its work after window 2's flag); no result from it is used.
  Not taken: "Already running, within the decision".
~~~~~

[MERGED docs/roadmap/SharedLibraries.md@18345e2b L5077-5084] (the note under PR-155-20)

~~~~~text
- **PR-155-20.** SJL-15.5's gated scratch steps ran in window 2's idle gaps, one at a time through the machine's one
  lock, except as SJL-15.5's own logs record: during window 2's rehearsal, three of its steps (the manifest step, the
  manifest check and the second post-step) waited for the lock behind SJL-15.5's steps (two gated steps of commit 2's
  candidate and one development check); and one gated step of commit 2's candidate, which held the lock and was waiting
  at the idle gate when window 2 raised its push-pending flag, archived and built after the flag. Nothing from that step
  was committed, and every step of commit 2 is taken again. The owner read it as a departure from this decision
  (SJL-15.5's reading P4-3), in the owner's answer 59c of 2026-12-07, quoted verbatim as the session's record holds
  it:
~~~~~

[MERGED Broiler.VM:docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt@731c0afc L393, excerpt] (review item 2-1, as cited by the A-5 revision)

~~~~~text
no result of commit 2 depends on\n  it once every step is retaken (2-1)
~~~~~

[inference] "step e's first subset" at A-3 part 4 is the e-eval-neg step of 59c; no result of A-3 part 4 for
27d7db41 is used, and none survives [LOST].

### 7.5 B-1r: commit 2 retaken as `b1/c2`, committed `3a4ab10f`

**Step c.** Failed at both takings, then passed at a third after answers 72a and 73a (both texts [LOST]; section 10).

[VERBATIM transcript L1615, excerpt] (the B-1c2s fixer, report line 383)

~~~~~text
10. **PB1 (should-fix): holds, fixed.** Commit 2 (`27d7db41`) failed at both takings at B-1: 8.9x in `b1/c2/c`, then 9.5x in `b1/c2/c-r2`. After the 72a measurement and 73a it passed at its third taking, `b1/c2/c-3`.
~~~~~

[VERBATIM transcript L1554, excerpt] (a B-1c2s lens, report line 322)

~~~~~text
b1/c2/c/check-step.txt and b1/c2/c-r2/check-step.txt both have rc=10, each with a STOP for DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount ['Passed'] -> ['Failed'].
~~~~~

**Steps a, b, d.** Their answers are [LOST]; the retained folders existed at B-1c2r:

[VERBATIM transcript L730, excerpt] (a B-1c2r verifier check)

~~~~~text
sha256sum -c hashes.txt in ref/{a,b,c,d1,d2-r2,e-*}, b1/c2/{a,b,c-3,d,e-*}, b1/c3a4/*, b1/dev/c3b-dev1 and every b1/c3b2 step folder
~~~~~

Two recorded traces of commit 2's step d (both window-1 probes, not read in the redo under 89a): y04 at commit 2, and the
132 NOTE lines that 3a's step d carried against commit 2:

[VERBATIM transcript L820, excerpt] (answer 76a, rules line 414)

~~~~~text
y04-eval-read-nested-gated.js at c3a2 dev object 0f22f5c0: object:function in all three checks; commit 2 undefined:function; design and edition function:function
~~~~~

[VERBATIM transcript L599, excerpt] (B-1c2r fixer correction C)

~~~~~text
c3a4/d's lines 134-265, 3a's 132 previous-commit NOTEs against commit 2 (not 133)
~~~~~

**Step e.** Equal to the reference at all three subsets (section 2, L1698), and the 16 e-annexb rows that later moved
at 3b passed at commit 2:

[VERBATIM transcript L749, excerpt] (B-1c2r verifier, at c3b2)

~~~~~text
Exactly 16 rows go passed to failed against each of the reference, commit 2 and 3a, and there are no other differences.
~~~~~

**Committed** as `3a4ab10f` (section 1). Its message, its tree, and whether its tree equals `27d7db41`'s are [LOST].

## 8. The merge `0c54e7f2` and R1 `4aeeedae`

Only the ids survive, with three facts about the branch they sat on:

[VERBATIM transcript L43, excerpt] (B-1c2r re-entry, at R2)

~~~~~text
The chain is as filled. No upstream. Merge-base is `18345e2b`.
~~~~~

[VERBATIM transcript L43, excerpt]

~~~~~text
Freeze diffs `159fd811..{18345e2b, 4aeeedae, efc1ecee, b5869e9b}` all returned rc 0.
~~~~~

[VERBATIM transcript L43, excerpt]

~~~~~text
PR-155-3 is empty.
~~~~~

[VERBATIM transcript L1023, excerpt] (3a's development object sat over R1)

~~~~~text
= the 16 compiler files of dangling dev object 0f22f5c0 over 4aeeedae in /home/user/js-sjl155; engine and runtime are as at 4aeeedae
~~~~~

[inference] The branch began at `783e5759` and its merge-base with `main` was `18345e2b` at R2, so the merge
`0c54e7f2` is the one that brought `main` (B-0's records, Broiler.JS#1157) into `sjl-15-5`; R1 then was the records
commit over it (the seed: "R1 4aeeedae (records commit)"), and the commits after it (3a, R2) sat over R1. R1's
paths and text, the merge's parents and message, and whether R1 carried reading (p)'s `docs/public-api.md` row or 59b's
cut-over record are [LOST]. The re-plan redoes R1 as a records commit from the reconstruction (re-plan section 7).

## 9. All admissions by row for commits 1 to 2, in one place

| Admitted | Row | Commit where seen | Answer, dated text, list | In the redo [inference] |
|---|---|---|---|---|
| J000916 strict/sloppy, J001961 strict/sloppy: P accepted -> refused, JSE1603; K message moves (M) | EE0162 | 1 (step b) | 48a; 12-04b item 2; addendum 12-04b rows 10-13 | stands; predicted again at commit 1 |
| k04-dynfn 8, 22; k06-early 26, 45, 46, 60, 61; k09-gate-forms message | EE0075, EE0076, EE0138, EE0130, EE0121, EE0015, EA0009 | 1 (step d, window 1) | 48b, 50b; 12-04b item 3, 12-05 item 2; addendum rows 14-21 | recorded as not read (89a) |
| plan row 1 "dynamic functions unmoved" read as `CheckDynamicFunction` | - | 1 | 48c; 12-04b item 4 | stands |
| PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype revised to a method in 1a | (EE0075, session's reading) | 1 (step c) | 48d; 12-04b item 5 | stands; see Q-155-48 |
| CreateClass.cs's two literals, one file | - | (part I) | 44a, 46a, 50c | stands |
| J000072 sloppy, J001979 sloppy: K refused -> accepted; strict variants stay refused | (no row; the deleted check) | 2 (`e44f57f7`, step a) | 50a; 12-05 item 1; addendum 12-05; at part C 59a, 12-08 | stands; predicted again at commit 2 |
| CompilerTests.Duplicate_Params_Rejected_In_Generators / _In_Async_Functions under "use strict" in commit 2 | - | 2 (step c) | 50a | stands |
| vectors ee0097, ee0111, ee0147: SyntaxError -> expected value | D42 (corpus) | 2 (`358fec68`, step d) | 53a; 12-06 item 1; addendum 12-06 | stands; predicted again at commit 2 |

The list's rule for anything else (unchanged by every addendum):

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L17-21]

~~~~~text
**How it is used (plan.md section 3, A-3 and B-2).** Every difference an SJL-15.5 scratch comparison or rehearsal
shows must be an entry here, by part, class and row. A difference outside it **stops the step and is reported**; the
list is not rewritten after a comparison is seen (owner's answer 20: a list rewritten after the results is a reading
the owner reserves). An entry is what a move **may** be, never a claim that it happens. Its SHA-256 and UTC time are
logged before A-2's reference run (A-0 item 10).
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L97-101] (section 3.3: no K move to acceptance but under K4)

~~~~~text
**3.3 K.** No line list is possible without a run. By row: **K accepted to refused**, C1 (`C1T` rows checked nowhere:
EE0021, EE0054, EE0138, EA0008) or T (a `CTT` row this engine raised only as a body is compiled, which K's compile
need not reach); **K crashed to refused**, C1 by the "another error" rows (EE0076, EE0077, EE0104, EE0105, EE0119,
EE0120, EE0139, EE0152, EE0153); **K refused at both, message moved**, M (`R:56-57`; `COL:61`). **No K move from
refused to accepted**, but under K4's reading (section 7).
~~~~~

[MERGED docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md@18345e2b L192-193]

~~~~~text
A move under a K marked **no row** stops the step and is reported; it is conditional owner question Q-155-7, asked in
answers 26-31's form when shown (plan.md section 6). Nothing here decides it.
~~~~~

## 10. Step c and its timing (72a's context)

The test that failed at commit 2, at 783e5759 = 18345e2b (unchanged since 2026-11-10):

[MERGED Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs@18345e2b L43-54] (the file's CRLF line ends written as LF)

~~~~~text
    [Fact]
    [Trait("Category", "CompilerScaling")]
    public void ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount()
    {
        // Four times the declarations should cost about four times as much. Quadratic predicts
        // sixteen; the ratio measured 17.4x before the fix and 2.6x after it, so the bound sits
        // decisively between the two rather than close to either. A ratio is used rather than a
        // wall-clock budget because the budget that separates them on one machine does not on
        // another, and this has to hold on whatever runs it.
        const int baseline = 500;
        const int wide = 2_000;
        const double quadraticWouldExceed = 8.0;
~~~~~

[MERGED Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs@18345e2b L64-90] (the file's CRLF line ends written as LF)

~~~~~text
        // Pair sizes and alternate order so a change in host load or JIT tiering
        // does not charge all later samples to the larger input.
        var baselineSamples = new double[3];
        var wideSamples = new double[3];
        for (var i = 0; i < baselineSamples.Length; i++)
        {
            if (i % 2 == 0)
            {
                baselineSamples[i] = Measure(baselineSource);
                wideSamples[i] = Measure(wideSource);
            }
            else
            {
                wideSamples[i] = Measure(wideSource);
                baselineSamples[i] = Measure(baselineSource);
            }
        }
        System.Array.Sort(baselineSamples);
        System.Array.Sort(wideSamples);
        var baselineMs = baselineSamples[1];
        var wideMs = wideSamples[1];

        Assert.True(
            wideMs < baselineMs * quadraticWouldExceed,
            $"{wide} top-level declarations took {wideMs:F0} ms against {baselineMs:F0} ms for "
                + $"{baseline} ({wideMs / baselineMs:F1}x for 4x the declarations); the closure "
                + "pipeline exceeded the scaling bound; inspect compilation costs and host contention.");
~~~~~

**What is recorded, by commit.** For commits 1 to 1c and for every A-3 candidate of commit 2, no step-c timing figure
survives: the dated texts of 12-04b to 12-08 never mention the test, a ratio or a timing [checked 2026-12-11: no
"timing", "ManyTopLevel", "DeclarationDense" or "8.0" before each file's quoted rule]. A-3's step-c answers are
otherwise [LOST] but for 48d's test (commit 1) and 50a's two tests (commit 2). At B-1r, commit 2 (27d7db41) failed
8.9x then 9.5x and passed at its third taking after 72a's measurement and 73a (section 7.5). The later history, as the
owner was told it in Q-155-43:

[VERBATIM transcript L2035, excerpt]

~~~~~text
History: commit 2 failed both takings (8.9x, then 9.5x) and passed its third after the 72a measurement. B-1c1 (8.1x) and B-1c2 (9.5x) failed and then passed their reruns. c3a3, c3a4 and c3b2 passed at the first taking.
~~~~~

The drafted (fuller) form of that history, never asked in these words:

[VERBATIM transcript L1961, excerpt]

~~~~~text
History: commit 2 (27d7db41) failed at both takings at B-1 (8.9x, then 9.5x at its rerun), was read as host timing after a locked measurement (72a, 73a) and passed at its third taking;
~~~~~

What 72a's measurement was, only as a later draft describes "a 72a-form" one (a drafted option, never asked):

[VERBATIM transcript L1992, excerpt]

~~~~~text
a 72a-form locked measurement of 3a `efc1ecee` against the candidate, this test only, nothing else on
~~~~~

[VERBATIM transcript L1993, excerpt]

~~~~~text
the machine, its rule fixed before
~~~~~

[SUMMARY session seed L70-71] (72a and 73a) (quoted byte-exact from the seed; its content is the session's paraphrase, not a lost text)

~~~~~text
72a (commit 2's step c: 27d7db41 failed 8.9x then 9.5x; a locked measurement), 73a (step-c stop rule with 35c; read
with 35c as "the 35c and 73a stop"), 75a (3a's retakes: one rerun; both failing a stop), 78 (78a/78b), answers 1-71
~~~~~

72a's and 73a's texts, the measurement's output, its rule and its figures are [LOST]. B-1c2's 3b candidate's figures
(3525 ms vs 371 ms, 9.5x) and c3b2's pass (18.115 s) are 3b's, recorded in the reconstruction; no millisecond figure
for commit 2's takings survives [LOST].

**What governs step c in the redo** (records after the loss):

[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md L925] (88a)

~~~~~text
88a (Q-155-45). "Words carry, lost re-asked (Recommended)": 74a, 76a, 77a and 83a carry as their surviving words read; a lost text (78a/78b, and 80a outside step c) is not applied from a summary: where it would govern, the merged 35c ("rerun once, then ask") applies and the case comes to the owner. 79a's re-filing applies only if window 1 is taken at step d (moot under 89a). Not taken: "All carry as reconstructed"; "None carries; re-ask each".
~~~~~

[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md L927] (90a)

~~~~~text
90a (Q-155-47). "As 81a, for the redo (Recommended)": a fail-then-pass taking of step c is read as host timing (both takings reported with times and ratio, the stage continues, the commit is made if clean, its label map taking the passing rerun), for the redo's commits 1 to 1c, 2, 3a and 3b only; both takings failing still stops to the owner; 3c and later keep the 35c/73a stop. Not taken: "Measure first, then as 81a"; "Keep the stop".
~~~~~

[inference] For the redo's commits 1 to 2: a fail-then-pass taking continues (90a); both takings failing stops to the
owner (90a), which is what commit 2 did at B-1 (72a then measured; 72a's text is lost and is not applied, 88a).

## 11. The predictions the redo must re-earn, as the records give them [inference: a table drawn from sections 3-10]

"As the reference" means no move outside the hashed list with its three addenda and the 12-08 file. Every cell is a
recorded answer or is marked [LOST]; window-1 answers are omitted under 89a.

| Commit | a/b (parse corpus, dumps, part C, closure suites) | c (test projects) | d (vectors, bundle probes) | e (test262 subsets) |
|---|---|---|---|---|
| 1 | the four EE0162 variants P accepted -> refused, K message moved (M); nothing else outside the list | PropertyStoreCacheTests.ASuper... fails (48d); timing [LOST] | V046 does not move (the defect, (h)); vectors [LOST] | no move outside the list [inference]; counts [LOST] |
| 1a | as 1 [inference] | the revised test passes [inference] | V046 moves to SyntaxError (C1 EA0007) [inference] | as 1 [inference] |
| 1b | strict J000072 JSE1580, J001979 JSE1530 (aid); rest [LOST] | [LOST]; then 4 new CS0419 build warnings (o) | [LOST] | [LOST] |
| 1c | [LOST]; no new build warning against the reference (o) | [LOST] | ee0097, ee0111, ee0147 still SyntaxError | [LOST] |
| 2 | J000072, J001979 sloppy K refused -> accepted (50a, 59a); strict stay refused | the two duplicate-parameter tests revised under "use strict"; recorded at B-1r: timing failed 8.9x, 9.5x, passed at the third taking after 72a | ee0097, ee0111, ee0147 SyntaxError -> expected value (53a) | equal to the reference in the steps with negative tests: e-eval 694 660/34, e-annexb 2102 1999/99/4, e-class 5924 5144/747/33; the steps without negative tests [LOST] |

## 12. What is lost (for commits 1 to 2, the merge and R1)

- Every line of code of commits 1 to 1c and 2, every commit message, every tree, the merge's parents, R1's text.
- The A-3 briefs, the stop records of commit 1 and of each commit-2 candidate and their addenda, the reviews of 1a
  and 1c and of `358fec68`, the fixer's addendum D (reading (i)'s source), `model-composition-2026-12-06.txt`,
  `a3/departures.log`, `a3/standdowns.log`, `a3/pending-records.txt`, the A-5 review `review-commit2-commit3a.md` (but
  the quoted edits) and the diffs `commit2-candidate-27d7db41-over-38c38f8f.diff` and its message file.
- Every step output: A-2's `ref/`, `a3/c1*`, `a3/c2*`, `b1/c2/*`; the codes aid's outputs; every count and figure not
  quoted above, among them every step-c time and ratio at A-3, and commit 2's B-1r times in ms.
- Answers 72a and 73a (texts); whatever records line described commit 2's B-1r commit, the merge and R1.
- Window 1's probe sets (89a): 48b's items and y04's commit-2 answer can no longer be read.

## 13. Owner-reserved points these facts raise (drafted, not asked; numbering from NEXT_Q = Q-155-48)

Why they are the owner's: readings (h), (i), (n), (o) and (p) are the session's under the 2026-10-18 direction, and "A
reading changed after an SJL-15.5 run or scratch comparison is seen is the owner's" (SharedLibraries.md L5040);
48d's words ("In commit 1's follow-up") are the owner's own. A-3 committed each commit before its gated steps
(commit 1 made 13:49:06Z, its steps from 13:56:29Z), while the redo gates each candidate before it is committed
(reading (s); re-plan section 7) [inference], so commit 1's recorded step-c failure would now stop the candidate. 87a
names the redo's stages as "commits 1 to 1c". Q-155-48 is moot if Q-155-49's third option is taken.

[MERGED docs/evidence/sjl-15-001/decision-rule-revised-2026-12-06.md@18345e2b L53, excerpt] (reading (s), for commit 3)

~~~~~text
it may be made as consecutive commits 3a, 3b, ... (one row family each, each candidate gated a-e and compared before commit)
~~~~~

[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md L924] (87a)

~~~~~text
87a (Q-155-44). "Re-plan as drafted (Recommended)": scripts v13 written, reviewed and self-tested first; the designs of commits 1 to 1c, 2, 3a and 3b re-derived on paper and reviewed, with step predictions from the real test populations, before any gated run; then the gated stages in order, each fresh (reference runs at A-2's base 783e5759, commits 1 to 1c, commit 2 with merge and R1, 3a, R2, 3b), with a backup push after every local commit and every stage close. Not taken: "Retake from the summaries"; "Pause SJL-15.5".
~~~~~

[MERGED docs/roadmap/SharedLibraries.md@18345e2b L5040, excerpt]

~~~~~text
A reading changed after an SJL-15.5 run or scratch comparison is seen is the owner's.
~~~~~

**Q-155-48 (draft): commit 1's step c in the redo.** "SJL-15.5 (Q-155-48): at A-3, commit 1 was made first and gated
after; its step c failed one compiler test, PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype
(`super.x` in a plain function-valued property, which the library now refuses), and your answer 48d revised it 'in
commit 1's follow-up' (1a). The redo gates each candidate before committing it, so the redone commit 1 would stop at
step c on the same test. How should it be read?"
- **"Admit it at commit 1, revise at 1a (Recommended)":** a dated text, written before the redo's reference run with
  89a's, admits at the redone commit 1's step c exactly that one test failing with that SyntaxError; 1a revises it as
  48d says; any other step-c failure still stops. Keeps 48d's words.
- "Revise it in commit 1": the revision moves into commit 1 (departs from 48d's "follow-up").
- "Stop and ask at the run": the candidate stops at step c as recorded and the case comes to you then.

**Q-155-49 (draft): the recorded defects of commits 1 to 1c.** "SJL-15.5 (Q-155-49): commits 1a to 1c each fixed what
the commit before it got wrong or left: V046's missing caller records for an indirect eval (reading (h), at 1a), 1a's
wider extent of the empty caller list (reading (n), at 1b), and 1b's four CS0419 warnings (reading (o), at 1c). The
redo re-derives these commits on paper. Should it write the known defects again so that each commit re-earns its
recorded answers?"
- **"Recorded order, defects not re-made (Recommended)":** the redone commits keep the recorded order and purposes
  (1: the parse with the model on; 1a: 48d's revision and reading (i)'s map; 1b: the narrowing of (n); 1c: the crefs of
  (o)), but none writes a defect or a wider form that a later commit is known to fix: each fix lands where its defect
  would have been made; predictions are re-derived accordingly (V046 moves at commit 1, as the list allows, C1 EA0007);
  a commit left with nothing to change (likely 1b and 1c) is recorded as not made, with its reason, never made empty.
  Departs from 87a's "commits 1 to 1c" where a commit is left empty.
- "Re-create each as recorded": commit 1 without V046's caller records, 1a with the wider extent, 1b with the
  ambiguous crefs; every recorded step answer is re-earned as filed.
- "One commit 1, then 2": 1a to 1c folded into commit 1 (departs from 87a's "commits 1 to 1c").

Not owner items [S, the session's]: where reading (p)'s `docs/public-api.md` row lands in the redo ("A-3's records
commit"; whether that was R1 or a later records commit is [LOST]); whether redone commit 2's offset map throws on a
collision (review item 2-4; a design choice inside the compiler folder, reviewed before the run).

