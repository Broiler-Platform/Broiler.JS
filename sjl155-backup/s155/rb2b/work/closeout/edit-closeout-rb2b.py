# edit-closeout-rb2b.py <rb2b folder>: the RB-2 close-out's edits (2026-12-11, paper) of rb2b's two generators for
# answer 102a (Q-155-59, "Yes, as named"): 3a-01's comment cites 102a instead of "CONDITIONAL on Q-155-59"
# (gen_snippets.py), and rows3a.py's MANIFEST.sha256 names every .js (the eight y04 snippets merged; no
# MANIFEST-y04-conditional.sha256). Each old text must occur exactly once; the script refuses (rc 2) and writes nothing
# otherwise.
import os
import sys

EDITS = {
    "work/design3a/gen_snippets.py": [
        ("                  '// be proven), run as a Script; then print. CONDITIONAL on Q-155-59.\\n'\n",
         "                  '// be proven), run as a Script; then print. In the step-d snippet set by answer 102a (Q-155-59).\\n'\n"),
        ("# parameter expressions meeting its own parameter, eval code's top level, an eval boundary inside a holder); no earlier\n"
         "# snippet changes.\n",
         "# parameter expressions meeting its own parameter, eval code's top level, an eval boundary inside a holder); no earlier\n"
         "# snippet changes.\n"
         "# RB-2 close-out (2026-12-11, [S]): answer 102a (Q-155-59, \"Yes, as named\") puts 3a-01 to 3a-08 in the step-d snippet\n"
         "# set before RB-4; 3a-01's comment cites 102a instead of \"CONDITIONAL on Q-155-59\"; only 3a-01's comment changes.\n"),
    ],
    "work/design3a/rows3a.py": [
        ("named); no earlier row's predicted answer changes.\n\"\"\"\n",
         "named); no earlier row's predicted answer changes.\n"
         "RB-2 close-out (2026-12-11, [S]): answer 102a (Q-155-59) puts the eight y04 snippets (COND) in the step-d set before RB-4:\n"
         "MANIFEST.sha256 names every .js and MANIFEST-y04-conditional.sha256 is no longer written (its last text is kept in\n"
         "work/pre-closeout/snippets-3a/). At the close-out this script did not reproduce snippets-3a/expected-rows.tsv byte for\n"
         "byte (rows 3a-46, 3a-47, 3a-50 carry later citation text here), so it was not rerun; work/closeout/merge-y04.py wrote\n"
         "the two sum files with this tail's logic.\n\"\"\"\n"),
        ("open(os.path.join(SN, \"MANIFEST.sha256\"), \"w\", encoding=\"utf-8\").write(\n"
         "    \"\\n\".join(l for l in lines if l.endswith(\".js\") and l.split(\"  \", 1)[1][:-3] not in COND) + \"\\n\")\n"
         "open(os.path.join(SN, \"MANIFEST-y04-conditional.sha256\"), \"w\", encoding=\"utf-8\").write(\n"
         "    \"\\n\".join(l for l in lines if l.endswith(\".js\") and l.split(\"  \", 1)[1][:-3] in COND) + \"\\n\")\n",
         "# RB-2 close-out (answer 102a): COND is in the step-d set; MANIFEST.sha256 names every .js.\n"
         "open(os.path.join(SN, \"MANIFEST.sha256\"), \"w\", encoding=\"utf-8\").write(\n"
         "    \"\\n\".join(l for l in lines if l.endswith(\".js\")) + \"\\n\")\n"),
    ],
}


def main(root):
    out = {}
    for rel, edits in EDITS.items():
        with open(os.path.join(root, rel), encoding="utf-8") as fh:
            text = fh.read()
        for old, new in edits:
            n = text.count(old)
            if n != 1:
                print(f"REFUSED {rel}: old text occurs {n} times: {old[:80]!r}", file=sys.stderr)
                sys.exit(2)
            text = text.replace(old, new)
        out[rel] = text
    for rel, text in out.items():
        with open(os.path.join(root, rel), "w", encoding="utf-8") as fh:
            fh.write(text)
        print("edited", rel)


if __name__ == "__main__":
    main(sys.argv[1])
