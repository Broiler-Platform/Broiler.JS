# Part C's comparison scripts (bundle sjl-15-001, Broiler.JS), filed before any part C run

The rule's part C compares, "per input, variant and entry point: outcome, exception type and message; per input, the
dump hashes", by `scripts/compliance/compare_parse_corpus.py`. That script's cross-commit comparison (`acceptance`)
compares outcomes, types and messages only and compares no dump across commits, so the comparison is read as decision
PR-155-25 ([`SharedLibraries.md`](../../../../roadmap/SharedLibraries.md)) takes it: `compare_parse_corpus.py
acceptance` for the outcomes, with `classify_c.py` for the classes C1, E, T and M by the rows `corrections.md` lists and
a per-input comparison of the parser-tree hash and the for-loop pass column, in the form of bundle `sjl-14-001`'s
part C scripts.

- `classify_c.py`: classes by the library's first code (from the codes reading aid) mapped through the stage table to
  the base commit's `corrections/{class-e,class-t,corrections}.tsv`, tried E, then T, then C1; M listed with both texts;
  the pass column "absent" after where the base read "prepared" admitted only with the dated rule file of 2026-12-03
  named by its SHA-256 and only where the base report's header found the pass and the after report's did not; the
  parser-tree hash compared as written; a cross-check of its outcome rows against `acceptance`'s list and of its hash
  rows against the dump differences.
- `message_table.py`: the generated message table of class M (decision D46), one row per input, variant and entry
  point refused at both commits with the same type and another message, with both texts.
- `codes-aid/`: the codes reading aid. It parses each input variant the after commit refuses with the request the
  after commit's own parse uses, the semantic model on, and writes the library's diagnostics in order
  (`id TAB variant TAB outcome TAB code:messageId;...`), at P and at K. It reads; it decides no class.

Each file is filed byte-identical to the version whose SHA-256 the session logged before it was first used (the two
scripts before any SJL-15.5 scratch run, 2026-12-03; the aid after the reference run at `783e5759` and before
SJL-15.5's first commit, 2026-12-04), so their "DRAFT" headers are kept. Nothing here is a run of the rule.

`classify_c.py`'s docstring points to `notes.md` (for the reading aid's request, `:21-22`, and for the mode names it
checks, `:215`). That file, the session's working notes beside the draft, is not filed: it cites the session's scratch
paths. It held what the session read to write the script, the script checks on retained reports of other commits and
on synthetic reports (disclosed in the dated rule file of 2026-12-03 under the owner's answer 42c), and the points it
raised, which the filed files carry: the aid must request the model as the after commit's own parse does (the
`codes-aid/` entry above); the pass-column admission is gated by the reports' `for-loop-pass` headers; and the mode
names the classifier checks (`acceptance` for the default report, `dump` for `--dump`) are the ones the tool writes
in its reports' `#% mode` header.

The dated rule file of 2026-12-08 ([`../../decision-rule-revised-2026-12-08.md`](../../decision-rule-revised-2026-12-08.md),
the owner's answer 59a) admits at part C, by row, two differences this script lists as unclassified (`J000072` and
`J001979`, sloppy, at K, refused at the base and accepted after); the script is not changed by it and adds no class.
