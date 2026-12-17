# Key-form note for commit 3f's allow file, redone for the remade source c1 (stage RB-26; ruling (xlv); answer 98a)

Written 2026-12-17 at RB-26 by the addendum writer and source remaker, before mk-tree, under ruling (xciii) ("design
check, comment rule, rescan and keyform redone as -c1 files"). Nothing is filed here: the allow file is filed at part B,
before c3f-a, by fix 12's route (design-3f section 10).

## 1. What the remake and the addendum change in the allow file: nothing

- The draft `rb24/allow-prev-3f.draft.tsv` (`f728a177`; data rows `d32ceeb7`, read again by sha256sum this stage) is the
  allow file's source; its three data rows are design-3f 10's: `d|probe|V039-NE1` `""` -> `"f"` (3e rows.tsv L242;
  admit L2260 `exact:"f"`), `d|probe|V041-NE1` `""` -> `"a"` (L244; L2261), `d|probe|V042-NE1` `""` -> `"x"` (L245; L2262).
- The addendum (section E) predicts exactly the three step-d moves of design 9 against 3e and no other: the new line L8's
  four vector inputs (`ne1/0019`-`0021`, `syntax/lexical/asi/0005`) are named at o3e and at 3f alike (match at 3e and at
  3f), and the remake moves no gated row (STATICNAME 0). So no row is added, removed or changed, and admit-v13.tsv
  (`57368f73`, L2260-L2262) needs no row.
- RB-25's check `keyform-o3f.txt` (`c4611a44`: each row's form, previous answer = 3e's rows.tsv, new answer = admit's
  exact answer, RESULT OK; fields 1-4 `68613363`) read the same three files at the same sums (`820d8011` rows.tsv,
  `57368f73` admit, `f728a177` draft) and stands; it is not re-run (no input changed).

## 2. The filing at part B: as `keyform-o3f.md` section 2

Fields 1-4 byte-equal to the draft (`cut -f1-4` compared by `cmp`); the header and field 5 may name the reviewed design
(`f05dd7a5`), this addendum, A3_PREV `b1/c3e-g` and the owner's answers 148a, 151a and 152a; listed with HASHCHECK pairs
before c3f-a; `A3_ALLOW` names that copy. A filing in the cont list, not a v13 list change.
