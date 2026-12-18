#!/usr/bin/env python3
"""window1-check.py (python3 -I): answer 95a's "no window-1 name or text", checked for the B-1 probes and snippets.

1. Names. Collects every token of window-1 probe-name shape ([a-z] + two digits, with any "-word" tail and ".js"; the
   ranges "x05-x08", "z01-z14", "o01-o04" expanded; plus "p9", "d2-18" and the set folders' own names) from:
   - the merged records: Broiler.JS 18345e2b docs/evidence/sjl-15-001/ (every .md and .tsv) and docs/roadmap/
     SharedLibraries.md; Broiler.VM 731c0afc docs/evidence/sjl-15-001/README.md and JSD-0088 (read by git show);
   - the records file (sjl-rest2/common-rules-1118-reconstructed.md) and rebuild/src/transcript-extract.txt.
   The set is wider than window 1's names (it takes every such token, script versions such as v12 included), so the
   check errs on the side of a hit. Each new file's text (ids, sources, comments) is searched for each name as a word.
2. Texts. Every window-1 program text a surviving source quotes (the 2026-12-04b dated file's item 3, the transcript's
   y04 text, JSD-0088's p9 text) is searched for, whitespace-normalised, in every new file, and every new probe source
   and snippet row in them.
Prints one line per hit and a summary; rc 0 with no hit, 1 otherwise. Writes the name set to work/window1-names.tsv.
"""
import os, re, subprocess, sys

HERE = os.path.dirname(os.path.abspath(__file__))  # verifier copy: names written here
ROOT = '/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1probes'  # the b1probes package, read only
SJL = os.path.dirname(os.path.dirname(ROOT))
TRANSCRIPT = os.path.join(os.path.dirname(SJL), "rebuild", "src", "transcript-extract.txt")
RECORDS = os.path.join(SJL, "common-rules-1118-reconstructed.md")
JS, VM = "/home/user/broiler.js", "/home/user/Broiler.VM"
NAME = re.compile(r"(?<![A-Za-z0-9_])([a-z][0-9]{2}(?:-[a-z0-9]+)*(?:\.js)?)(?![A-Za-z0-9_])")
RANGE = re.compile(r"(?<![A-Za-z0-9_])([a-z])([0-9]{2})[-–]([a-z])?([0-9]{2})(?![A-Za-z0-9_])")


def git(repo, *a):
    return subprocess.run(["git", "-C", repo] + list(a), capture_output=True, text=True, check=True).stdout


def sources():
    out = []
    for p in git(JS, "ls-tree", "-r", "--name-only", "18345e2b", "--", "docs/evidence/sjl-15-001/").split("\n"):
        if p.endswith((".md", ".tsv")):
            out.append(("JS@18345e2b:" + p, git(JS, "show", "18345e2b:" + p)))
    out.append(("JS@18345e2b:docs/roadmap/SharedLibraries.md", git(JS, "show", "18345e2b:docs/roadmap/SharedLibraries.md")))
    for p in ("docs/evidence/sjl-15-001/README.md",
              "src/Broiler.VM.Profile.JavaScript/docs/decisions/0088-static-semantics-move-to-the-shared-frontend.md"):
        out.append(("VM@731c0afc:" + p, git(VM, "show", "731c0afc:" + p)))
    out.append(("records", open(RECORDS, encoding="utf-8").read()))
    out.append(("transcript", open(TRANSCRIPT, encoding="utf-8").read()))
    return out


def main():
    names = {}
    for where, text in sources():
        for m in NAME.finditer(text):
            n = m.group(1)
            names.setdefault(n, where)
            if n.endswith(".js"):
                names.setdefault(n[:-3], where)
        for m in RANGE.finditer(text):
            a, lo, b, hi = m.group(1), int(m.group(2)), m.group(3) or m.group(1), int(m.group(4))
            if a == b and lo < hi <= 99:
                for k in range(lo, hi + 1):
                    names.setdefault("%s%02d" % (a, k), where + " (range)")
    for n in ("p9", "d2-18", "wprobes", "rv-corr", "k04-dynfn", "k06-early", "k09-gate-forms"):
        names.setdefault(n, "explicit")
    texts = [
        'Function("", "super.x")', 'Function("a = super()", "")', 'function f6(){ super.x }',
        'class A5 { static { arguments } }', 'class A6 { x = arguments }', 'class A9 { constructor(){ super() } }',
        '({ m(){ super() } })', '(o) => #q in o',
        'function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); '
        '{ function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); } f();',
        'eval("var arguments = 1; 2")',
    ]
    with open(os.path.join(HERE, "window1-names.tsv"), "w", encoding="utf-8") as w:
        w.write("name\tfirst source\n" + "".join("%s\t%s\n" % (n, names[n]) for n in sorted(names)))
    norm = lambda s: re.sub(r"\s+", " ", s).strip()
    files = []
    for d in ("probes", "held-q155-57", "snippets-1-2"):
        for f in sorted(os.listdir(os.path.join(ROOT, d))):
            files.append(os.path.join(d, f))
    files.append("manifest.tsv")
    hits = 0
    print("# window-1 name set: %d tokens from %d sources (records, transcript sha256 5a3b4c3a..., merged files)" % (len(names), len(sources())))
    print("# window-1 texts: %d" % len(texts))
    for rel in files:
        body = open(os.path.join(ROOT, rel), encoding="utf-8").read()
        for n in sorted(names):
            if re.search(r"(?<![A-Za-z0-9_])" + re.escape(n) + r"(?![A-Za-z0-9_])", body):
                hits += 1
                print("HIT name %s in %s (window-1 source: %s)" % (n, rel, names[n]))
        nb = norm(body)
        for t in texts:
            if norm(t) in nb:
                hits += 1
                print("HIT text %r in %s" % (t[:60], rel))
        if rel.endswith(".js"):
            for line in body.split("\n"):
                m = re.match(r'^tt\("[^"]+", "(.*)"\);$', line) or re.match(r"^row\('[^']+', (.*)\);$", line)
                if m:
                    frag = norm(m.group(1))
                    for t in texts:
                        if len(frag) >= 24 and frag in norm(t):
                            hits += 1
                            print("HIT source inside a window-1 text in %s: %r" % (rel, frag[:60]))
    print("# files checked: %d (%s)" % (len(files), ", ".join(files)))
    print("SUMMARY window-1 hits=%d" % hits)
    return 1 if hits else 0


if __name__ == "__main__":
    sys.exit(main())
