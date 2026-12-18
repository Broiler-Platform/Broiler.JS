"""v13 fix 15 (2026-12-18, ruling (cvii)): the three dated texts quoting answers 165a, 169a and 170a verbatim.

Run once by `env -C <v13/work> python3 -I -B <this file> <records> <v13/docs>`. It asserts the records' sum prefix
bec2b613 and the starts of records lines 1196 and 1197, cuts each answer's segment of line 1196 mechanically, quotes
line 1197 (ruling (cvii)) whole, writes each text with mode 'x' (never over a file), and checks each quote occurs once
in its file and is a substring of the records. It prints one line per text: its path and sha256.
"""
import hashlib
import sys

records_path, docs = sys.argv[1], sys.argv[2]
raw = open(records_path, "rb").read()
assert hashlib.sha256(raw).hexdigest().startswith("bec2b613"), "records sum"
records = raw.decode("utf-8")
lines = records.split("\n")
L1196, L1197 = lines[1195], lines[1196]
assert L1196.startswith("- Owner answers (asked 2026-12-18, recorded 2026-12-18T05:42:50Z, AskUserQuestion, VERBATIM option labels): 165a Q-155-134"), "L1196"
assert L1197.startswith("- Ruling (cvii) (2026-12-18T05:42:50Z), under the standing direction and 165a-170a:"), "L1197"


def cut(line, start, end):
    i = line.index(start)
    assert line.count(start) == 1, start
    if end is None:
        return line[i:]
    j = line.index(end, i)
    assert line.count(end) == 1, end
    return line[i:j]


OPENING = L1196[: L1196.index(" 165a Q-155-134")]
A165 = cut(L1196, "165a Q-155-134", " 166a Q-155-135")
A169 = cut(L1196, "169a Q-155-139", " 170a Q-155-137")
A170 = cut(L1196, "170a Q-155-137", None)
RULING = L1197
for q in (OPENING, A165, A169, A170, RULING):
    assert q in records, q[:40]
FENCE = "~~~~~"


def block(text):
    return FENCE + "text\n" + text + "\n" + FENCE + "\n"


def provenance(which):
    return (
        "Written on 2026-12-18 by v13 fix 15 under ruling (cvii), after the owner's answers 165a-170a. Every quoted block\n"
        "below is copied by program (`v13/work/fix15-edit/fix15-dated-texts.py`) from the session's records\n"
        "`sjl-rest2/common-rules-1118-reconstructed.md` (sha256 prefix bec2b613), lines 1196 and 1197, and checked to\n"
        "occur there. " + which + " It is not edited after its listing: a change is a new dated text at a new path, with a\n"
        "new v13 list.\n"
    )


ORDER = "1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g 4a 4b 4c 4d 5 6 7 8 9 10 11"

T165 = (
    "# Answer 165a: commit 4 split into 4a, 4b, 4c and 4d; the B-1 order (dated text, 2026-12-18)\n\n"
    + provenance("Pinned by its listing in the cont list; `lib-v13.sh` names it in the comment beside\n"
                 "`B1REF_COMMIT_ORDER_165A`.")
    + "\n## 1. The answer, verbatim\n\nThe records line opens:\n\n" + block(OPENING)
    + "\nAnswer 165a, cut from that line up to answer 166a:\n\n" + block(A165)
    + "\n## 2. The ruling, verbatim\n\n" + block(RULING)
    + "\n## 3. The B-1 commit order under 165a\n\n"
    "- `lib-v13.sh` holds the order `" + ORDER + "`\n"
    "  (`B1REF_COMMIT_ORDER_165A`): config's 12 ids, then 4a, 4b, 4c and 4d in place of 4, then 5 to 11. It is set over\n"
    "  `config-v13.sh`'s `B1REF_COMMIT_ORDER` (not edited: `1 1a 1b 1c 2 3a 3b 3c 3d 3e 3f 3g`) when lib loads, when that\n"
    "  constant is exactly those 12 ids, or already 161a's or 165a's order (lib sourced again). Any other value is left as\n"
    "  it is (fail safe: 4a to 11 then stay outside the order and are refused). `bash lib-v13.sh b1ref-order` prints it.\n"
    "- 161a's order (`docs/b1ref-order-161a-2026-12-17.md`, `... 3g 4 5 6 7 8 9 10 11`) is superseded by this one for\n"
    "  its id 4 only; that text is not edited.\n"
    "- **4 is not made under 165a, so 4 is refused**: it is outside the order, so `b1ref-list-for 4` gives rc 2,\n"
    "  `b1ref-ext-check 4` is refused naming the order, and run-step's step d of a folder whose `commit-id.txt` names 4\n"
    "  stops at rc 2 (\"answer 105a's list cannot place it\"); and `docs_hops` refuses 4 over R4 (4 is no longer in\n"
    "  `DOCS_HOP_ONE_IDS`: 165a moves 160a's hop from 4 to 4a; `docs/docs-hop-169a-2026-12-18.md`). An id outside the\n"
    "  order (4e, 12) is refused the same way. `NOT_MADE_IDS` (config, 92a: 1b and 1c) is unchanged.\n"
    "- **`to-commit *` still means commit 11**, the order's last id. 105a's `ff2-arrow-destructured 1 * reference` and\n"
    "  `blockargs-arrow-non-simple-after 3a * manifest` rows, and 140a's `ff2-arrow-destructured 3e * manifest` and\n"
    "  `blockargs-arrow-non-simple-after 3a * manifest` rows, reach 11 as under 161a, now through 4a, 4b, 4c and 4d.\n"
    "- **4a, 4b, 4c and 4d take 3g's (and 161a's 4's) B1REF route**: each is after `B1REF_EXT_FROM` (3e) in the order, so\n"
    "  `b1ref_ext_governs` gives answer 140a's list (`docs/b1probe-ref-2026-12-16-140a.tsv`, pinned d4a690f4...), read\n"
    "  under the same pin, base (34e40da4, commit 3d) and proof (listed by the first launch of a commit after the base).\n"
    "  Their development checks are given `--b1ref-list \"$(bash lib-v13.sh b1ref-list-for 4a)\"`, `--b1ref-order\n"
    "  \"$(bash lib-v13.sh b1ref-order)\"` and `--commit-id 4a` (4b, 4c, 4d likewise).\n"
    "- **1 to 3g read exactly as before**: their places in the order, the list each is given and the rows check-step\n"
    "  finds for them are unchanged.\n"
    "- Each lettered commit's folder files `commit-id.txt` as one line `<id> TAB <commit40>` (4a, 4b, 4c or 4d), written\n"
    "  and cont-listed before its first step, as for every commit.\n"
    "\n## 4. What reads it\n\n"
    "- `lib-v13.sh`: `b1ref_ext_governs`, `b1ref_list_for`, `b1ref_ext_check` and `b1ref-order`; `run-step-v13.sh`'s step\n"
    "  d (its id check and the order it passes to check-step), `prestart-v13.sh`'s list check, and the check-step calls\n"
    "  they make, all through lib's order; `devcheck-v13.py` through the `--b1ref-order` it is given.\n"
    "- Self-test 28p (the order, 4a in place of 4) and 28r (4 and 4e refused; 4a to 4d on 3e's route).\n"
    "- The dry reading of v13 fix 15 (`v13/work/fix15-dry/`).\n"
)

T169 = (
    "# Answer 169a: commits 5 to 11 over one docs-only commit; 160a's hop moved to 4a (dated text, 2026-12-18)\n\n"
    + provenance("Pinned by its listing in the cont list; `lib-v13.sh` names it in the comment beside\n"
                 "`DOCS_HOP_ONE_IDS`.")
    + "\n## 1. The answer, verbatim\n\nThe records line opens:\n\n" + block(OPENING)
    + "\nAnswer 169a, cut from that line up to answer 170a:\n\n" + block(A169)
    + "\nAnswer 165a (the split of commit 4 into 4a-4d, which moves 160a's hop from 4 to 4a) is quoted in\n"
    "`docs/split-4-165a-2026-12-18.md`; answer 160a in `docs/docs-hop-160a-2026-12-17.md` (not edited: its \"commit 4\"\n"
    "reads 4a under 165a).\n"
    + "\n## 2. The ruling, verbatim\n\n" + block(RULING)
    + "\n## 3. Scope\n\n"
    "- `lib-v13.sh` `DOCS_HOP_ONE_IDS` was \"3c 4\" (v13 fix 14) and is now \"3c 4a 5 6 7 8 9 10 11\", with\n"
    "  `DOCS_HOP_ONE_ANSWER_OF`: 3c 130a, 4a 160a (moved from 4 by 165a), 5 to 11 169a. Each id may stand over at most\n"
    "  one docs-only commit between its parent and its previous gated commit (its folder's A3_PREV `commit-id.txt`).\n"
    "- Every hop is checked as 3c's is: at most one first-parent step; never a merge (a two-parent commit is refused by\n"
    "  its own text, naming the id's answer); nothing outside `docs/` changed against its first parent; none of\n"
    "  `STEP_INPUT_PATHS` changed.\n"
    "- By id and count, as ruling (lxxii)(2) read 130a for 3c: not pinned to any records commit's id.\n"
    "- **4b, 4c and 4d have no hop**: each stands on the one before (4b on 4a, 4c on 4b, 4d on 4c), so its parent is its\n"
    "  previous gated commit and `docs_hops` passes with no hop line; one docs-only commit between them is refused (\"may\n"
    "  not stand over docs-only commits\"). **4** is not made under 165a and is refused (no longer in the list).\n"
    "- Every other id (12, 4e, ...) is refused. The id refusal's text names 169a's and 4a's allowances, with 3c's clause\n"
    "  still last.\n"
    "- `config-v13.sh` is not edited: its `DOCS_HOP_IDS` (\"3a 3b\") and `DOCS_HOPS_MAX` stay as they are; 3a's, 3b's and\n"
    "  3c's allowances are unchanged.\n"
    "\n## 4. What reads it\n\n"
    "- `lib-v13.sh` `docs_hops <repo> <parent> <previous gated commit> <id>`, called by `run-step-v13.sh`'s head at every\n"
    "  gated step of a commit (a \"docs-only hop\" line in the step's `env.txt`).\n"
    "- Self-test 19s (4a over R4; 4 now refused) and 19t (5 to 11; 4b; 12), real R4 and 3g objects read through 19r's\n"
    "  store.\n"
    "- The dry reading of v13 fix 15 (`v13/work/fix15-dry/`): `docs_hops WT R4 o3g 4a` rc 0 with one hop; `docs_hops WT\n"
    "  R4 o3g 4` refused.\n"
)

T170 = (
    "# Step c's owner record for commits 4a, 4b, 4c and 4d: answer 170a (dated text, 2026-12-18)\n\n"
    + provenance("Its SHA-256 is pinned in `lib-v13.sh`, in rows 4a, 4b, 4c and 4d of the per-commit owner table\n"
                 "(`stepc_owner_row 4a 170a ...`, read as `STEPC_OWNER_TEXT_SHA256_OF[4a]` and so on).")
    + "\n## 1. The answer, verbatim\n\nThe records line opens:\n\n" + block(OPENING)
    + "\nAnswer 170a, cut from that line to its end:\n\n" + block(A170)
    + "\n## 2. The ruling, verbatim\n\n" + block(RULING)
    + "\n## 3. Scope: 4a, 4b, 4c and 4d only\n\n"
    "- `lib-v13.sh`'s per-commit table holds six rows: 3c (136a, unchanged), 3e (147a, unchanged), and 4a, 4b, 4c and 4d\n"
    "  (170a, this text). Commit 4 (not made under 165a) and commits 5 to 11 are not in the table and keep 90a's end, the\n"
    "  35c/73a stop: an id not in the table is refused by the record check's first branch, whatever its folder holds.\n"
    "- **Each answer is for its own commits.** A record naming 136a or 147a in a 4a-4d folder, or 170a in 3c's or 3e's,\n"
    "  is refused by its own branch.\n"
    "- **Only a timing-only fail-then-pass.** The first taking stopped on the timing test\n"
    "  `ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount` alone, and its same-binary 35c rerun passed (`c-35c`\n"
    "  check-step.rc 0, its timing outcome Passed, run-step's stop-outside-90a line naming the commit). Both takings are\n"
    "  reported with their times and ratio. **Both failing still stops.** Any other stop key still stops.\n"
    "- **Nothing else changes.** No admission row, allow row, check-step comparison, reference reading or step input.\n"
    "  90a's commits (`STEPC_90A_COMMITS` in `config-v13.sh`, not edited) keep their route.\n"
    "\n## 4. The record: `<commit folder>/stepc-owner.txt`\n\n"
    "Filed only on a stop: after a lettered commit's step c stops as above, the session files it in that commit's\n"
    "folder, lists it in the cont list, and a launch records the cont list, before step d's first launch in that folder.\n"
    "It is exactly four lines, each ended by LF, fields separated by one TAB, and nothing else:\n\n"
    + block("commit\t<commit id: 4a, 4b, 4c or 4d>\t<commit40, the folder's commit-id.txt field 2>\n"
            "answer\t170a\t<absolute path of this text>\t<this text's sha256>\n"
            "first\tc\toutcome=<c/timing.txt line 1>\tduration=<c/timing.txt line 1>\twideMs=<line 2>\tbaselineMs=<line 2>\tratio=<line 2>\n"
            "rerun\tc-35c\toutcome=<c-35c/timing.txt line 1>\tduration=<c-35c/timing.txt line 1>\tcheck-step.rc=<c-35c/check-step.rc>")
    + "\n`bash lib-v13.sh stepc-owner-expect <commit folder> <id>` prints the record the folder's figures give.\n"
    "\n## 5. The prior list: none ('-')\n\n"
    "Fix 13's rows carry a prior list: the v13 list under which a commit's steps a, b and c were taken when a later v13\n"
    "fix superseded it before step d (3c: c67f0b3d, 3e: ce7bddb5). 170a is given up front, before 4a's candidate stage,\n"
    "so each lettered commit's seven steps are taken under one list and no carry is needed. Rows 4a-4d name the prior\n"
    "list `-`. `commit-candidate-v13.sh` reads a row's prior list only for a step whose `env.txt` names a list other than\n"
    "the current `B1_LIST_SHA256` (and only on the owner route, `c/STEPC.txt` 'stop'); `run-step-v13.sh` writes the list's\n"
    "64-hex sum there, never `-`, so such a step is refused as for a commit outside the table (\"was taken under another\n"
    "v13 list\"). If a v13 change ever fell between a lettered commit's step c and step d, that change would name the\n"
    "row's prior list (a new text and a new list), as fix 11 and fix 13 did.\n"
    "\n## 6. What reads it\n\n"
    "- **`commit-candidate-v13.sh`** maps step c to `c-35c` in the label map only when `lib-v13.sh stepc_owner` accepts\n"
    "  the folder for the commit: the id in the table; `c/STEPC.txt` 'stop' at check-step.rc 10; the timing key the only\n"
    "  stop key; c-35c passed at its hashes with run-step's stop-outside-90a line for the id; this text at its pin; the\n"
    "  record present, naming answer 170a, byte-equal to the expected one, at HASHCHECK OK and in a recorded cont list by\n"
    "  step d's first launch in the folder.\n"
    "- **`run-step-v13.sh`** reads nothing of a commit's own step c before d, so step d and the three e steps launch after\n"
    "  c's stop as after a pass; a commit is made from them only with this record, filed and listed before d's launch.\n"
    "- Self-test 9z (fake mode).\n"
)

out = []
for name, text, quotes in (
    ("split-4-165a-2026-12-18.md", T165, (OPENING, A165, RULING)),
    ("docs-hop-169a-2026-12-18.md", T169, (OPENING, A169, RULING)),
    ("stepc-owner-170a-2026-12-18.md", T170, (OPENING, A170, RULING)),
):
    for q in quotes:
        assert text.count(q) == 1 or q == OPENING, (name, q[:40])
        assert q in records
    path = docs.rstrip("/") + "/" + name
    with open(path, "x", encoding="utf-8") as f:
        f.write(text)
    back = open(path, encoding="utf-8").read()
    for q in quotes:
        assert q in back
    out.append("%s %s" % (path, hashlib.sha256(back.encode("utf-8")).hexdigest()))
print("\n".join(out))
