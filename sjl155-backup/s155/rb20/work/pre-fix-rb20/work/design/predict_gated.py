# RB-20 (SJL-15.5 B-1 redo), the designer of commit 3e, paper only: the predicted step-d snippet outputs at 3e, built
# from 3d's observed outputs (b1/c3d-g/d/snippets/<name>.out.txt) by the line edits design-3e.md section 9 predicts, and
# their v13 row answers (sha256 of the text; for these files the text has no path, so check-step's normalisation is the
# identity, which this script checks against b1/c3d-g/d/rows.tsv for 3d's own outputs before predicting). It writes
# predicted-outputs/<name>.<option>.out.txt and allow-rows.tsv (the draft rows of section 10). Read only elsewhere.
# Run with python3 -I -B from rb20/work/design.
import hashlib, os

S155 = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
C3D = os.path.join(S155, "b1", "c3d-g", "d")
REF = os.path.join(S155, "ref", "d")
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "predicted-outputs")

def rows(path):
    out = {}
    for line in open(path, encoding="utf-8"):
        f = line.rstrip("\n").split("\t")
        if len(f) >= 2:
            out[f[0]] = f[1]
    return out

R3D, RREF = rows(os.path.join(C3D, "rows.tsv")), rows(os.path.join(REF, "rows.tsv"))

# (snippet, option group, [(old line, new line)], design reference)
EDITS = [
    ("s12-function-kinds", "Q-155-107 option 1", [
        ("fk-arrow-simple => undefined,undefined", "fk-arrow-simple => 1,number"),
        ("fk-arrow-non-simple => undefined,undefined", "fk-arrow-non-simple => 1,number"),
        ("fk-async-arrow => undefined,undefined", "fk-async-arrow => 1,number")],
     "design-3e 3.3 and 9 (AB1 entry lists from AnnexBAlias; Q-155-107 option 1)"),
    ("3a-38-param-named-arguments", "Q-155-107 option 1", [
        ("3a-38-param-named-arguments => undefined", "3a-38-param-named-arguments => number")],
     "design-3e 3.3 and 9 (R-3a-6 closed by the model's entry list; Q-155-107 option 1)"),
    ("3a-10-arrow-at-program", "Q-155-108 option 1", [
        ("3a-10-arrow-at-program => function|object", "3a-10-arrow-at-program => function|undefined")],
     "design-3e 3.1 and 9 (R-3a-5: no program-root arguments; Q-155-108 option 1)"),
    ("3a-21-arrow-param-eval", "Q-155-108 option 1", [
        ("3a-21-arrow-param-eval => param|object", "3a-21-arrow-param-eval => param|undefined")],
     "design-3e 3.1 and 9 (R-3a-5: no program-root arguments; Q-155-108 option 1)"),
    ("3a-41-nonsimple-var-arguments", "Q-155-108 option 1", [
        ("3a-41-nonsimple-var-arguments => object|object", "3a-41-nonsimple-var-arguments => object|function")],
     "design-3e 3.3 and 9 (R-3a-7: VisitBlock's body copy not lexical; Q-155-108 option 1)"),
    ("s12-offset-key", "Q-155-108 option 1", [
        ("key-in-heritage => THROWS ReferenceError", "key-in-heritage => heritage")],
     "design-3e 3.2 and 9 (FF5's scalar gate on DirectEvalOrWithWithin; Q-155-108 option 1)"),
]

def sha(text):
    return "sha256:" + hashlib.sha256(text.encode("utf-8")).hexdigest()

def main():
    os.makedirs(OUT, exist_ok=True)
    lines = ["# step\tkey\tprev (3d)\tnow (3e, predicted)\tdesign reference\t[option]\t$REF"]
    for name, opt, edits, dref in EDITS:
        text = open(os.path.join(C3D, "snippets", name + ".out.txt"), encoding="utf-8").read()
        key = "d|snippet|" + name
        if sha(text) != R3D[key]:
            raise SystemExit("normalisation is not the identity for " + name)
        new = text
        for a, b in edits:
            if new.count(a + "\n") != 1:
                raise SystemExit("line not found once in %s: %s" % (name, a))
            new = new.replace(a + "\n", b + "\n")
        with open(os.path.join(OUT, name + ".3e.out.txt"), "w", encoding="utf-8", newline="\n") as f:
            f.write(new)
        lines.append("d\t%s\t%s\t%s\t%s\t[%s]\t%s" % (key, R3D[key], sha(new), dref, opt, RREF[key]))
    # 3b-17: back to $REF's own answer (every option): the new answer is $REF's row answer.
    key = "d|snippet|3b-17-bridge-only-alias-global-eval"
    lines.append("d\t%s\t%s\t%s\t%s\t[every option]\t%s" % (key, R3D[key], RREF[key],
                 "design-3e 3.3 and 9 (VisitProgram reads the model's Script aliases; 3b-17 returns to the reference's answer)", RREF[key]))
    with open(os.path.join(os.path.dirname(OUT), "allow-rows.tsv"), "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines) + "\n")
    print("\n".join(lines))

main()
