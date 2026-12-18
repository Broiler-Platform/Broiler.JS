# RB-20 fixer, paper only: writes rb20/allow-prev-3e.draft.tsv from work/design/allow-rows.tsv (the designer's
# predict_gated.py output): each row is allow-rows.tsv's fields 1-4 (step, key, previous answer at 3d, predicted answer
# at 3e) and a design reference, field 5 with field 6 in brackets; the 3a-41 reference is restated (the copy-out's
# alias route, design-3e 3.3 (a)), the other references are field 5 as written. Run with python3 -I -B from rb20/work/fix.
import os
H = os.path.dirname(os.path.abspath(__file__))
SRC = os.path.join(H, "..", "design", "allow-rows.tsv")
OUT = os.path.join(H, "..", "..", "allow-prev-3e.draft.tsv")
OVR = {"d|snippet|3a-41-nonsimple-var-arguments":
       "design-3e 3.3 (a) and 9 (R-3a-7: the copy-out sets the body's var through the VarOrFunction alias; Q-155-108 option 1)"}
LABEL = {"Q-155-107 option 1": "Q-155-107 option 1 or 2"}
GROUP = {"Q-155-107 option 1": "# --- under Q-155-107 option 1 or 2 (the Annex B arrow rows at 3e) ---",
         "Q-155-108 option 1": "# --- under Q-155-108 option 1 (the listed model moves) ---",
         "every option": "# --- under every option ---"}
HEAD = [
    "# allow-prev-3e.draft.tsv (RB-20, design-3e section 10; answer 98a): DRAFT rows against the previous commit 3d (A3_PREV b1/c3d-g),",
    "# written by rb20/work/fix/write_allow_draft.py from work/design/allow-rows.tsv (predict_gated.py's output: fields 1-4 as",
    "# they are, a design reference as field 5), not filed. Form: step TAB key TAB previous answer TAB now answer TAB design",
    "# reference (check-step-v13.py load_allow). Filed only after the owner's answers to Q-155-107 and Q-155-108, after the v13",
    "# admission stage (dated text, admit rows, list) and the (xlv) key-form check, as a cont-list filing listed before 3e's",
    "# first gated launch (A3_ALLOW; run-step-v13.sh L165-172); a group whose option is not taken is left out. The 3b-17 row is",
    "# needed under every option (its new answer equals the reference's: ref_ok, no admit row).",
]
rows = []
for line in open(SRC, encoding="utf-8"):
    if line.startswith("#") or not line.strip():
        continue
    f = line.rstrip("\n").split("\t")
    rows.append(f)
out = list(HEAD)
last = None
for f in rows:
    grp = f[5].strip('[]')
    if grp != last:
        out.append(GROUP[grp])
        last = grp
    ref = OVR.get(f[1], f[4])
    out.append("\t".join(f[:4] + ["%s [%s; node v22 equal]" % (ref.replace("Q-155-107 option 1)", "Q-155-107 option 1 or 2)"), LABEL.get(grp, grp))]))
open(OUT, "w", encoding="utf-8", newline="\n").write("\n".join(out) + "\n")
print("rows %d" % len(rows))
