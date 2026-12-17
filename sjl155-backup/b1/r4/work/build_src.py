# build_src.py <b1/r4 folder> <records file> <greps-v13.sh>: builds R4's two sources and the message body under
# <b1/r4>/src and <b1/r4> from the 0444 read copies of o3g (b1/r4/read), the paper check's drafts (b1/r4/work) and the
# paper check itself (b1/r4/paper-check-rb31.md), RB-31 (paper check 1(a), 1(b), 1(f), section 2 and section 3 step 3).
# Every assertion runs before any write; writes only the three outputs, each absent before. Prints counts and sums only.
import hashlib, os, re, sys, textwrap

r4, recs_path, greps_path = sys.argv[1:4]
J = os.path.join
def rd(p):
    return open(p, encoding="utf-8", newline="").read()
def sha(s):
    return hashlib.sha256(s.encode("utf-8")).hexdigest()
def wrap(t):
    return textwrap.wrap(t, width=120, break_long_words=False, break_on_hyphens=False)
def joined(lines):
    return " ".join(" ".join(lines).split())

readme = rd(J(r4, "read/README-sjl-15-001-0d446088.md"))
api = rd(J(r4, "read/public-api-0d446088.md"))
draft = rd(J(r4, "work/readme-r4-wrapped.md"))
insert = rd(J(r4, "work/public-api-r4-insert.md"))
body = rd(J(r4, "work/message-r4-body.txt"))
paper = rd(J(r4, "paper-check-rb31.md"))
recs = rd(recs_path)
greps = rd(greps_path)
assert sha(readme) == "d3b316e3d378715b06983de39364a93408facd7567d98e8c42ffda5165845f2a"
assert sha(api) == "d1dde4275cff1e73c103c46386b2b77cae5f11ffc57e9394e1b798d13ccd6fe1"
assert sha(draft) == "92af82a2e5f6fef2646fcc8e372e03629a2f2b465f69235b19be1c8937e7ca7d"
assert sha(insert) == "22f7c208ec6e3c35671c879c652ff6000c4385beaa02b4e531bd59773e3001e1"
assert sha(body) == "f48577e39c94049ea7e50c8aa28700570f26aace771e55575efeed17a0e5381e"
assert sha(paper) == "22c41059838a35c8a1e985f79c1ee96976ff4aee61410802adcb11803362e0f0"
assert sha(recs) == "f3ac17ee91568c42ad167eb83d5d0d7b6452d29d2f4b6037c6df0be0450f48d7"
assert "\r" not in readme + api + draft + insert + body
L = readme.split("\n"); assert L[-1] == ""; L = L[:-1]; assert len(L) == 1640
P = paper.split("\n")
# --- 1(b): the three in-place replacements in R3's 3b section (L1560-L1640) --------------------------------------------
assert L[1559].startswith("### SJL-15.5's commit 3b: its cut-over record")
assert L[1612].startswith("**A gap read again.**") and L[1623] == "" and L[1624].startswith("**The texts behind it.**")
assert L[1629] == "" and L[1630].startswith("**Corrected in place by this commit**")
REPL = [("holds `arguments` only when a non-arrow function's body hoists or lexically declares that name",
         "holds `arguments` only when a parameter is so named or a non-arrow function's body hoists or lexically declares that name"),
        ("its amendment of 2026-12-15 with corrections 1 to 4, the diagnosis",
         "its amendment of 2026-12-15 with corrections 1 to 4 and the dated correction of 2026-12-15 to its draft of Q-155-86, the diagnosis"),
        ("the list goes with the later commit of the series that changes `Execute`'s parameters",
         "the list goes with the later commit that takes `Execute`'s signature, the eval commit, since no commit of the series changed `Execute`'s parameters")]
r3j = joined(L[1559:1640])
for old, new in REPL:
    print("R3 section joined at o3g: old", r3j.count(old), "new", r3j.count(new))
    assert r3j.count(old) == 1 and r3j.count(new) == 0
# paragraph "A gap read again" L1613-L1623 (idx 1612-1622): replacements 1 and 3; first changed line L1617
g_old = joined(L[1612:1623]); g_new = g_old.replace(REPL[0][0], REPL[0][1]).replace(REPL[2][0], REPL[2][1])
assert g_old.count(REPL[0][0]) == 1 and g_old.count(REPL[2][0]) == 1
keep1 = joined(L[1612:1616]); assert L[1615].endswith(" holds") and g_new.startswith(keep1 + " ")
new1 = wrap(g_new[len(keep1) + 1:])
assert wrap(g_new)[:4] == L[1612:1616], "the greedy re-wrap of the whole paragraph does not keep L1613-L1616"
paper1 = [x[2:] for x in P[430:438]]; assert P[429] == "  ```text" and P[438] == "  ```"
print("paragraph 1: re-wrapped from L1617:", len(new1), "lines; equal to the paper check L431-L438:", new1 == paper1)
assert new1 == paper1
# paragraph "The texts behind it" L1625-L1629 (idx 1624-1628): replacement 2; first changed line L1626
t_old = joined(L[1624:1629]); t_new = t_old.replace(REPL[1][0], REPL[1][1]); assert t_old.count(REPL[1][0]) == 1
keep2 = joined(L[1624:1625]); assert L[1624].endswith(" corrections 1 to") and t_new.startswith(keep2 + " ")
new2 = wrap(t_new[len(keep2) + 1:])
assert wrap(t_new)[:1] == L[1624:1625], "the greedy re-wrap of the whole paragraph does not keep L1625"
paper2 = [x[2:] for x in P[441:446]]; assert P[440] == "  ```text" and P[446] == "  ```"
print("paragraph 2: re-wrapped from L1626:", len(new2), "lines; equal to the paper check L442-L446:", new2 == paper2)
assert new2 == paper2
for x in new1 + new2:
    assert len(x) <= 120 and x.count("`") % 2 == 0, x
# --- 1(a): the appended notes ------------------------------------------------------------------------------------------
D = draft.split("\n"); assert D[-1] == ""; D = D[:-1]; assert len(D) == 286
pdraft = [x[2:] if x else x for x in P[104:390]]; assert P[103] == "  ```markdown" and P[390] == "  ```"
assert pdraft == D, "the wrapped draft is not the paper check's 1(a) text"
assert sum(1 for x in D if x.startswith("### ")) == 6 and sum(1 for x in D if "(noted 2026-12-17)" in x) == 6
NEW = L[:1616] + new1 + [L[1623], L[1624]] + new2 + L[1629:1640] + [""] + D
assert len(NEW) == 1929
text = "\n".join(NEW) + "\n"
# checks over every added or changed line (greps-v13.sh's patterns, read from its text)
m = re.search(r"^LABELS='([^']*)'$", greps, re.M); LABELS = re.compile(m.group(1)); CSN = re.compile(r"\.cs:[0-9]")
added = new1 + new2 + D
print("added/changed lines:", len(added), "max width", max(len(x) for x in added), ".cs:N hits",
      sum(1 for x in added if CSN.search(x)), "LABELS hits", sum(1 for x in added if LABELS.search(x)),
      "non-ASCII", sum(1 for x in added for c in x if ord(c) > 127))
assert max(len(x) for x in added) <= 120 and not any(CSN.search(x) or LABELS.search(x) for x in added)
assert all(ord(c) < 128 for x in added for c in x)
# joined R3 section after the change equals the old one with exactly the three replacements
r3n = joined(NEW[1559:1642]); r3e = r3j
for old, new in REPL:
    r3e = r3e.replace(old, new)
assert r3n == r3e and NEW[1642] == "" and NEW[1643] == D[0]
# owner answers: the four whole quotes, each once in the joined notes and in its records line
dj = joined(D)
WHOLE = [(1119, '"Five families (Recommended)"', None), (1121, '"Re-plan after 3g (Recommended)"', None),
         (1164, '"List all (Recommended)"', "V042."), (1182, '"List them, no stop (Recommended)"', "taken.")]
RL = recs.split("\n")
for n, lab, end in WHOLE:
    line = RL[n - 1]; s = line[line.index(lab):]
    if end:
        s = s[:s.index(end) + len(end)]
    print("records L%d whole quote (%d chars) in the joined notes:" % (n, len(s)), dj.count(s))
    assert dj.count(s) == 1
labs = re.findall(r'"[^"]*\(Recommended\)"', dj)
print("chosen labels quoted:", len(labs), "each in the records:", all(l in recs for l in labs))
assert labs and all(l in recs for l in labs)
SUM_R = "8803583487c995fa1edbd91a79b0b4a92fa0246f658b6a837deed58668a19f92"
print("README", len(NEW), "lines sha256", sha(text), "= predicted:", sha(text) == SUM_R); assert sha(text) == SUM_R
# --- 1(f): public-api, 12 lines before o3g's L102 ------------------------------------------------------------------------
A = api.split("\n"); assert A[-1] == ""; A = A[:-1]; assert len(A) == 940
assert A[100] == "" and A[101].startswith("## Public API changes, 2026-12-15 (commit 3b's")
I = insert.split("\n"); assert I[-1] == ""; I = I[:-1]; assert len(I) == 12 and I[11] == ""
pins = [x[2:] if x else x for x in P[560:571]]; assert P[559] == "  ```markdown" and P[571] == "  ```" and pins == I[:11]
ANEW = A[:101] + I + A[101:]; atext = "\n".join(ANEW) + "\n"
heads = [(i + 1, x[:60]) for i, x in enumerate(ANEW) if x.startswith("## Public API changes")][:5]
print("public-api headings:", heads)
assert [h[0] for h in heads[:4]] == [102, 108, 114, 120] and "commit 3e's" in heads[0][1] and "commit 3d's" in heads[1][1]
assert not any(CSN.search(x) or LABELS.search(x) for x in I) and all(ord(c) < 128 for x in I for c in x)
SUM_A = "2a7b787b763ca70decbb6ffab7ef426b5601972f2c17aea8df493b72673ba0f7"
print("public-api", len(ANEW), "lines sha256", sha(atext), "= predicted:", sha(atext) == SUM_A); assert sha(atext) == SUM_A
# --- section 2: the message body, with R3's trailing blank line -------------------------------------------------------
B = body.split("\n"); assert B[-1] == ""; B = B[:-1]
assert len(B) == 16 and B[0].startswith("SJL-15: ") and B[1] == "" and [x[2:] if x else x for x in P[674:690]] == B
assert not any(CSN.search(x) or LABELS.search(x) for x in B) and max(len(x) for x in B) <= 104
btext = body + "\n"
print("message body", len(B) + 1, "lines (last blank) sha256", sha(btext), "max width", max(len(x) for x in B))
# --- write (each output absent before) ---------------------------------------------------------------------------------
outs = [(J(r4, "src/docs/evidence/sjl-15-001/README.md"), text), (J(r4, "src/docs/public-api.md"), atext),
        (J(r4, "message-r4-body.txt"), btext)]
for p, _ in outs:
    assert not os.path.exists(p), p
os.makedirs(J(r4, "src/docs/evidence/sjl-15-001"))
for p, t in outs:
    with open(p, "x", encoding="utf-8", newline="") as f:
        f.write(t)
    print("written", os.path.relpath(p, r4), sha(rd(p)))
