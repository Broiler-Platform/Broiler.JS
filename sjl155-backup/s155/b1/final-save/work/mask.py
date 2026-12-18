# mask.py <to-mask.tsv> <masked root> <out tsv>: FINAL-SAVE (ruling (cix)) masked copies. For each row of the inventory's
# to-mask.tsv, a dated copy <stem>.masked-2026-12-18<ext> is written under <masked root>/<the original's folder relative to
# sjl-rest2> (a workflow script under <masked root>/workflow-scripts/). Every EMAIL_RE token becomes <redacted-N> (N: the
# token's place, 1-based, in the file's sorted list of distinct tokens, so a copy plus the token list of a saved older blob
# with the same token set rebuilds the original) and every MODEL_RE match becomes <model>. The two patterns come from the
# environment (MASK_PAT_M, MASK_PAT_E: set by mask.sh from config-v13.sh; never printed). The originals are only read.
# Line count check: the copy has as many newlines as the original. Out: one row per file, sums and counts only; the token
# list is recorded as sha256 prefixes (16 hex) only.
import hashlib, os, re, sys
REST = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2"
WF = "/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts"
tsv, root, out = sys.argv[1:4]
pm = re.compile(os.environ["MASK_PAT_M"].encode()); pe = re.compile(os.environ["MASK_PAT_E"].encode())
rows = []
for line in open(tsv, encoding="utf-8"):
    if line.startswith("#") or not line.strip():
        continue
    f = line.rstrip("\n").split("\t")
    reason, kind, rel, size, s256 = f[0], f[1], f[2], int(f[3]), f[4]
    src = os.path.join(WF if kind == "W" else REST, rel)
    data = open(src, "rb").read()
    if hashlib.sha256(data).hexdigest() != s256:
        sys.exit("changed since the inventory: " + rel)
    toks = sorted(set(m.group(0) for m in pe.finditer(data)))
    idx = {t: i + 1 for i, t in enumerate(toks)}
    ne = len(pe.findall(data))
    d2 = pe.sub(lambda m: b"<redacted-%d>" % idx[m.group(0)], data)
    nm = 0
    for _ in range(20):  # until no match is left: a replacement can leave a second match next to the first
        k = len(pm.findall(d2))
        if k == 0:
            break
        nm += k
        d2 = pm.sub(b"<model>", d2)
    if pm.search(d2) or pe.search(d2):
        sys.exit("a match is left: " + rel)
    if d2.count(b"\n") != data.count(b"\n"):
        sys.exit("line count differs: " + rel)
    d, b = os.path.split(rel)
    stem, ext = os.path.splitext(b)
    name = stem + ".masked-2026-12-18" + ext
    dest_rel = os.path.join("workflow-scripts" if kind == "W" else d, name)
    dest = os.path.join(root, dest_rel)
    if os.path.exists(dest):
        sys.exit("exists: " + dest)
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    with open(dest, "xb") as o:
        o.write(d2)
    os.chmod(dest, 0o444)
    th = ",".join(hashlib.sha256(t).hexdigest()[:16] for t in toks)
    rows.append("\t".join([("workflow-scripts/" if kind == "W" else "") + rel, s256, str(data.count(b"\n")), dest_rel,
                           hashlib.sha256(d2).hexdigest(), str(d2.count(b"\n")), str(ne), str(len(toks)), str(nm), th or "-", reason]))
with open(out, "x", encoding="utf-8") as o:
    o.write("#original (relative to sjl-rest2; workflow-scripts/<name> for a workflow script)\toriginal sha256\tlines\tmasked copy (relative to the masked root)\tmasked sha256\tlines\temail tokens\tdistinct\tmodel matches\tdistinct token sha256 prefixes (sorted by token)\tinventory reason\n")
    o.write("\n".join(rows) + "\n")
print("masked", len(rows))
