# merge-y04.py <rb2b folder> <regenerated snippet dir>: the RB-2 close-out's merge of 3a's eight y04 snippets into
# snippets-3a/MANIFEST.sha256 (answer 102a, Q-155-59: "3a's eight y04 snippets (3a-01 to 3a-08) join the step-d snippet
# set before RB-4, as named"). Checks first, writes nothing on a failure (rc 2):
#  - the regenerated dir (edited gen_snippets.py's output) holds the same 51 .js names as snippets-3a/, every one
#    byte-equal to snippets-3a/'s but 3a-01-y04.js, whose only difference is its comment line naming 102a;
#  - 3a-02 to 3a-08 are at their MANIFEST-y04-conditional.sha256 sums and every unconditional snippet at its
#    MANIFEST.sha256 sum (nothing else moved).
# Then installs the regenerated 3a-01-y04.js and writes snippets-3a/SHA256SUMS and snippets-3a/MANIFEST.sha256 with
# rows3a.py's tail logic (sorted listdir; "<sum>  <name>"; SHA256SUMS: the .js files and both expected files;
# MANIFEST.sha256: every .js), and removes MANIFEST-y04-conditional.sha256 (its copy: work/pre-closeout/snippets-3a/).
import hashlib
import os
import shutil
import sys

COND = ["3a-01-y04", "3a-02-y04-indirect", "3a-03-y04-direct-top", "3a-04-y04-args", "3a-05-y04-outer-reads",
        "3a-06-y04-h-plain", "3a-07-y04-eval-in-h", "3a-08-y04-g-no-eval"]
OLD = "CONDITIONAL on Q-155-59."
NEW = "In the step-d snippet set by answer 102a (Q-155-59)."


def sha(p):
    return hashlib.sha256(open(p, "rb").read()).hexdigest()


def read_list(p):
    d = {}
    for line in open(p, encoding="utf-8"):
        s, n = line.rstrip("\n").split("  ", 1)
        d[n] = s
    return d


def refuse(msg):
    print("REFUSED " + msg, file=sys.stderr)
    sys.exit(2)


def main(root, regen):
    sn = os.path.join(root, "snippets-3a")
    have = sorted(f for f in os.listdir(sn) if f.endswith(".js"))
    got = sorted(f for f in os.listdir(regen) if f.endswith(".js"))
    if have != got or len(have) != 51:
        refuse("snippet names differ or not 51: %d / %d" % (len(have), len(got)))
    for f in have:
        a = open(os.path.join(sn, f), "rb").read()
        b = open(os.path.join(regen, f), "rb").read()
        if f == "3a-01-y04.js":
            if a.count(OLD.encode()) != 1 or a.replace(OLD.encode(), NEW.encode()) != b:
                refuse("3a-01-y04.js: the regenerated text is not the old one with its comment changed")
        elif a != b:
            refuse(f + ": regenerated text differs")
    cond = read_list(os.path.join(sn, "MANIFEST-y04-conditional.sha256"))
    unc = read_list(os.path.join(sn, "MANIFEST.sha256"))
    if sorted(cond) != sorted(c + ".js" for c in COND) or len(unc) != 43 or set(cond) & set(unc) or sorted(set(cond) | set(unc)) != have:
        refuse("the two manifests do not split the 51 snippets 8 + 43")
    for n, s in list(cond.items()) + list(unc.items()):
        if n != "3a-01-y04.js" and sha(os.path.join(sn, n)) != s:
            refuse(n + " is not at its listed sum")
    if sha(os.path.join(sn, "3a-01-y04.js")) != cond["3a-01-y04.js"]:
        refuse("3a-01-y04.js is not at its conditional sum before the merge")
    shutil.copyfile(os.path.join(regen, "3a-01-y04.js"), os.path.join(sn, "3a-01-y04.js"))
    lines = []
    for f in sorted(os.listdir(sn)):
        if f.endswith(".js") or f in ("expected.tsv", "expected-rows.tsv"):
            lines.append("%s  %s" % (sha(os.path.join(sn, f)), f))
    open(os.path.join(sn, "SHA256SUMS"), "w", encoding="utf-8").write("\n".join(lines) + "\n")
    open(os.path.join(sn, "MANIFEST.sha256"), "w", encoding="utf-8").write(
        "\n".join(l for l in lines if l.endswith(".js")) + "\n")
    os.remove(os.path.join(sn, "MANIFEST-y04-conditional.sha256"))
    print("merged: MANIFEST.sha256 %d entries; 3a-01-y04.js %s" % (len([l for l in lines if l.endswith('.js')]), sha(os.path.join(sn, "3a-01-y04.js"))))


if __name__ == "__main__":
    main(sys.argv[1], sys.argv[2])
