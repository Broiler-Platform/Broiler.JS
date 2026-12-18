"""Close of v13 fix 15: dated notes in README.md and spec-v13.md, exact single-occurrence insertions only.

Run once, by env -C <v13/work> python3 -I -B fix15-close/fix15-close-edit.py <v13 dir>. Each anchor must occur once;
the new text is inserted at it and nothing of the old text is removed. The input sums are asserted first.
"""
import hashlib
import sys

V13 = sys.argv[1]
README = V13 + "/scripts/README.md"
SPEC = V13 + "/spec-v13.md"
WANT = {README: "ea652e7c117304a56c4db08174e2ba424a01311d97cdb63da33e46a47c6cf89c",
        SPEC: "d438b48b2c0624a402ae775209de3cad713072da7b5ab0b44d9345fac6e5ab93"}


def sha(b):
    return hashlib.sha256(b).hexdigest()


def apply(path, edits):
    data = open(path, "rb").read()
    assert sha(data) == WANT[path], path
    text = data.decode("utf-8")
    for anchor, new in edits:
        assert text.count(anchor) == 1, (path, anchor[:60], text.count(anchor))
        assert new.startswith(anchor), anchor[:60]
        text = text.replace(anchor, new, 1)
    for anchor, new in edits:
        assert text.count(new) == 1, (path, new[:60])
    assert "@" not in "".join(n[len(a):] for a, n in edits)
    return text


def write(path, text):
    with open(path, "w", encoding="utf-8", newline="") as f:
        f.write(text)
    print(path, sha(text.encode("utf-8")), text.count("\n"))


R1A = "`../work/fix15-dry/`. The list `fc9c0684` is superseded (`../work/list-fc9c0684.txt`).\n"
R1 = R1A + (
    "\n"
    "**Close of v13 fix 15 (2026-12-18, on its three reviews; ruling (cvii)).** `lib-v13.sh`: `stepc_owner_row` holds a\n"
    "prior list `-` as an empty value (any other value as given), so `commit-candidate-v13.sh`'s carry test is false for\n"
    "4a-4d and no `env.txt` line, not even `B1_LIST_SHA256=-`, is carried (selftest review should-fix 1; commit-candidate\n"
    "unchanged; rows 4a-4d still read `-`, as the 170a text says); three comments made exact (fix 14's \"every other id is\n"
    "still refused\" marked superseded, the row doc's fix column for a `-` row, `docs_hops`' header reflowed). Self-test:\n"
    "9z0 reads that field empty; 9z11 (a-c naming `-`) is refused at a; 9z10 is rebased on `fc9c0684` as a control;\n"
    "19t4-6 to 19t4-11, 19t7-6 to 19t7-10 and 19t9 read 169a's map for every id and its default text; 19t1b and 28r2 are\n"
    "labelled controls. Dated notes here and in the spec name rows 4a-4d where the owner table is described (records\n"
    "review should-fix 2). Pre-close copies under `../work/fix15-close/pre/`. The list `8a59813e` is superseded\n"
    "(`../work/list-8a59813e.txt`).\n")

R2A = "   `../work/list-4777bd65.txt`, built the same way."
R2 = R2A + (
    " Rebuilt again at the close of v13 fix 15 (lib's `-` prior list held empty,\n"
    "   self-test 9z11 and 19t's loops, README and spec notes); `8a59813e` is superseded and kept as\n"
    "   `../work/list-8a59813e.txt`, built the same way.")

R3A = "`stepc_owner_row`: 3c 136a, 3e 147a)*"
R3 = R3A + (" *(2026-12-18, v13 fix 15 and its close, answer 170a: rows 4a, 4b, 4c and 4d, each 170a,"
            " prior list `-` held empty: no carry)*")

R4A = "`stepc_owner_listed`; the answer branch.)*"
R4 = R4A + (" *(2026-12-18, v13 fix 15 and its close, answer 170a, ruling (cvii): rows 4a, 4b, 4c and 4d, each"
            " 170a with `../docs/stepc-owner-170a-2026-12-18.md` at its pin (601188f4), prior list `-` held empty by"
            " `stepc_owner_row` (no carry: a step taken under another list is refused at that step), fix 15; 4 (not"
            " made, 165a) and 5 to 11 are not rows.)*")

R5A = "2m and 16a5 the switch BROILER_JS_SHARED_JOIN absent from every dotnet and python3 call;"
R5 = R5A + (" (close of v13 fix 15, records review nit: 2m shows `dotnet_env` and `clean_env` drop it by hand and 16a5"
            " that run-step's build and dotnet test records do not hold it; every other process rests on the cited code"
            " lines); at the close, 9z11 a-c naming the list `-` refused at a, 9z10 a control under `fc9c0684`, 19t4-6"
            " to 19t4-11 and 19t7-6 to 19t7-10 169a's map for 6 to 11, 19t9 the default text `(no answer mapped)`;")

R6A = "  takes `--b1ref-order` by hand from `lib-v13.sh b1ref-order`.\n"
R6 = ("  takes `--b1ref-order` by hand from `lib-v13.sh b1ref-order`.\n"
      "  *(Close of v13 fix 15, 2026-12-18, mechanism review nit: \"refused everywhere the order is read\" reads exactly:\n"
      "  a step a, b, c or e naming 4 is refused by `docs_hops` only when 4 stands over R4 or any other commit; a 4\n"
      "  standing directly on its previous gated commit passes a, b, c and e with no hop line and is refused at step d by\n"
      "  the order, so `commit-candidate-v13.sh` never makes it; no folder names 4. 170a's `-` is held empty by\n"
      "  `stepc_owner_row` (selftest review should-fix 1, self-test 9z11).)*\n")

S1A = "  table, each with its own answer (2.5 item 3).)*\n"
S1 = S1A + ("  *(2026-12-18, v13 fix 15 and its close, answer 170a: and for commits 4a, 4b, 4c and 4d, rows of the same table,\n"
            "  each 170a (2.5 item 3).)*\n")

S2A = "     branch. 3d, 3f and 3g are not rows: their timing-only stop keeps 90a's end.)*\n"
S2 = S2A + (
    "     *(2026-12-18, v13 fix 15 and its close, answer 170a \"Add 4a-4d now\", ruling (cvii): rows 4a, 4b, 4c and 4d of\n"
    "     the same table (`stepc_owner_row`; 3c 136a, 3e 147a, 4a-4d 170a), the record's answer line\n"
    "     `answer 170a <docs/stepc-owner-170a-2026-12-18.md> <601188f4...>`; prior list `-`, held empty by\n"
    "     `stepc_owner_row` (no carry: a step taken under another list, `-` itself included, is refused at that step);\n"
    "     fix 15. Both takings failing still stops. 4 (not made, 165a) and 5 to 11 are not rows: their timing-only stop\n"
    "     keeps 90a's end.)*\n")

S3A = "another commit's prior list, or any other list, is refused at the\nstep.)* "
S3 = S3A + (
    "*(2026-12-18, v13 fix 15 and its close, answer 170a: 4a, 4b, 4c and 4d carry nothing: their rows'\n"
    "prior list `-` is held empty, so a step taken under another list is refused at that step (self-test 9z10, 9z11).)*\n")

S4A = "   no command refused (2), nothing made (2l).\n"
S4 = S4A + (
    "   *(2026-12-18, v13 fix 15 and its close, ruling (cvii)(4): 2m1-2m4, a caller's `BROILER_JS_SHARED_JOIN` absent\n"
    "   from `dotnet-env` and `clean-env` by hand, a control call outside `dotnet_env` that sees it, and a command naming\n"
    "   it in its own NAME=VALUE list that passes it.)*\n")

S5A = "   listing branch; 9y17, 3e's record naming another commit is refused by the figures branch.)*\n"
S5 = S5A + (
    "   *(2026-12-18, v13 fix 15 and its close, answer 170a: 9y0, 9y9 and 9y15 read the table's six ids; 9z0 rows 4a-4d\n"
    "   (170a, the text at its pin, prior list `-` held empty, fix 15, (cvii)); 9z1-9z2 4a to 4d by a listed 170a record;\n"
    "   9z3-9z8 4a's refusals each by its own branch; 9z9 4 and 5 by the id branch; 9z10 (a control) a-c under the\n"
    "   superseded list `fc9c0684` and 9z11 a-c naming `-` itself, each refused at a.)*\n")

S6A = "    compares none) (16v); a `commit-id.txt` naming 1b (2, 16x).\n"
S6 = S6A + (
    "    *(2026-12-18, v13 fix 15, ruling (cvii)(4): 16a5, 16a's reference step c run with `BROILER_JS_SHARED_JOIN`\n"
    "    exported by the caller: run-step's build and dotnet test records exist and hold no such name (2m2 its control).)*\n")

S7A = "    `BROILER_JS_SHARED_JOIN` set by a caller reaches no dotnet or python3 call, by hand or through run-step.)*\n"
S7 = S7A + (
    "    *(Close of v13 fix 15, 2026-12-18: read the last sentence as: 2m shows `dotnet_env` and `clean_env` drop the\n"
    "    switch by hand and 16a5 that run-step's build and dotnet test records do not hold it; every other process rests on\n"
    "    the code lines cited in 1.2 item 4 (records review nit). 19t4-6 to 19t4-11, 6 to 11 over the merge, each naming\n"
    "    169a; 19t7-6 to 19t7-10, 6 to 10 over R4, one hop each; 19t9, an id added to `DOCS_HOP_ONE_IDS` with no answer,\n"
    "    refused with '(no answer mapped)'; 19t1b (any id on its previous gated commit) is a control.)*\n")

S8A = "superseded (`work/list-fc9c0684.txt`).*\n"
S8 = S8A + (
    "\n"
    "*Closed on 2026-12-18 (close of v13 fix 15, on its three reviews; ruling (cvii)); pre-close text\n"
    "`work/fix15-close/pre/spec-v13.md`. `lib-v13.sh` `stepc_owner_row` holds a prior list `-` as an empty value, so\n"
    "`commit-candidate-v13.sh` (unchanged) carries nothing for 4a-4d, whatever an `env.txt` names (selftest review\n"
    "should-fix 1; N-43). Dated notes name rows 4a-4d at 2.2, 2.5 item 3 and the carry note (records review should-fix\n"
    "2), and the self-test at 7 items 2, 9, 16 and 19 (9z0, 9z10, 9z11; 19t4-6 to 19t4-11, 19t7-6 to 19t7-10, 19t9; 2m;\n"
    "16a5). A new v13 list follows (6.1); the list `8a59813e` is superseded (`work/list-8a59813e.txt`).*\n")

S9A = "a per-id hop table in config |\n"
S9 = S9A + (
    "| N-43 | A prior list `-` held empty [close of v13 fix 15, answer 170a, ruling (cvii); 2026-12-18] |"
    " `lib-v13.sh` `stepc_owner_row` holds a 5th field `-` as an empty `STEPC_OWNER_PRIOR_LIST_OF` value, so"
    " `commit-candidate-v13.sh`'s carry test is false for 4a-4d and no `env.txt` line, `B1_LIST_SHA256=-` included,"
    " is carried (self-test 9z0, 9z11; 2.5 item 3) | rows naming an empty field (the 170a text says `-`); a check of"
    " the field's form in commit-candidate (unchanged) |\n")

RT = apply(README, [(R1A, R1), (R2A, R2), (R3A, R3), (R4A, R4), (R5A, R5), (R6A, R6)])
ST = apply(SPEC, [(S1A, S1), (S2A, S2), (S3A, S3), (S4A, S4), (S5A, S5), (S6A, S6), (S7A, S7), (S8A, S8), (S9A, S9)])
write(README, RT)
write(SPEC, ST)
