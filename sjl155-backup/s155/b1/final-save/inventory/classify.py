# classify.py pre|final  (FINAL-SAVE inventory, steps (2)-(4); writes only under this inventory folder)
#   pre:   reads all-files.tsv and backup-objects.txt; writes classes-pre.tsv and scan-list.txt (NUL-separated absolute
#          paths of the files not already saved and not left out, for hygiene-scan.sh).
#   final: reads classes-pre.tsv and hygiene-hits.tsv; writes classes.tsv, to-save.tsv, to-mask.tsv, left-out.tsv,
#          already-saved.tsv, batches.tsv and stats.txt.
# Classes: ALREADY SAVED (blob reachable from backup tip d842636b, any path), LEFT OUT (reason), TO MASK (reason),
# TO SAVE. The staged path is the path under sjl155-backup/ the earlier backups used: s155/<rel> -> <rel>, a file at the
# sjl-rest2 root -> records/<name>, a workflow script -> workflow-scripts/<rel>.
import os, re, sys
from collections import defaultdict

HERE = os.path.dirname(os.path.abspath(__file__))
S = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2"
W = "/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts"
MB = 1024 * 1024
BIG = 50 * MB
BATCH = 400 * MB
DATE = "2026-12-18"

def staged(root, rel):
    if root == "W":
        return "workflow-scripts/" + rel
    if rel.startswith("s155/"):
        return rel[5:]
    return "records/" + rel

def absp(root, rel):
    return (W if root == "W" else S) + "/" + rel

RUN_RE = re.compile(r"^s155/v13/.*/run-\d{8}T\d{6}Z-\d+/")
T262_RE = re.compile(r"(/work/t262/|/test262-[0-9a-f]{40}/)")

def left_out(root, rel, size):
    if rel == "s155/b1/bundle/sjl-15-5.bundle":
        return "the 498 MB bundle of sjl-15-5 (over 50 MB); every commit it holds is reachable from the backup branch (tip parents include R4 4234139b)"
    if size > BIG:
        return "single file over 50 MB"
    if T262_RE.search(rel):
        return "test262 extraction (bulk that can be rebuilt from the pinned test262 tar)"
    if RUN_RE.search(rel):
        return "self-test run folder (bulk that can be rebuilt by selftest-v13.sh)"
    if rel.startswith("s155/tools/npm-cache/") or "/node_modules/" in rel:
        return "npm install tree or cache (rebuildable; terser pinned by v13/scripts/terser-digest-v13.txt)"
    if rel.startswith("s155/v13/work/fix10-st/"):
        return "fix 10 fixer's throwaway stores; kept out of the backup and the cont list by the fix 10 close (v13-fix10-report.md L362-364)"
    if rel.endswith("/build.log.gz"):
        return "gzip'd build log (bulk; the step's SUMMARY, check-step and logs/*.txt are kept)"
    return None

def pre():
    saved = set()
    with open(os.path.join(HERE, "backup-objects.txt")) as f:
        for line in f:
            saved.add(line[:40])
    out = open(os.path.join(HERE, "classes-pre.tsv"), "w")
    scan = open(os.path.join(HERE, "scan-list.txt"), "wb")
    with open(os.path.join(HERE, "all-files.tsv")) as f:
        for line in f:
            if line.startswith("#"):
                continue
            root, rel, size, s256, blob, mt = line.rstrip("\n").split("\t")
            size = int(size)
            if blob in saved:
                cls, why = "ALREADY_SAVED", "blob reachable from backup tip d842636b"
            else:
                lo = left_out(root, rel, size)
                if lo:
                    cls, why = "LEFT_OUT", lo
                elif re.search(r"-wf-output[^/]*\.md$", rel):
                    cls, why = "TO_MASK", "workflow output (*-wf-output*.md): names the model"
                else:
                    cls, why = "TO_SAVE", ""
                if cls in ("TO_SAVE", "TO_MASK"):
                    scan.write(absp(root, rel).encode("utf-8", "surrogateescape") + b"\0")
            out.write("\t".join([cls, why, root, rel, str(size), s256, blob, staged(root, rel)]) + "\n")
    out.close(); scan.close()

def masked_name(st):
    d, b = os.path.split(st)
    stem, ext = os.path.splitext(b)
    return (d + "/" if d else "") + "%s-masked-%s%s" % (stem, DATE, ext)

def final():
    hits = defaultdict(set)
    with open(os.path.join(HERE, "hygiene-hits.tsv")) as f:
        for line in f:
            if line.startswith("#") or not line.strip():
                continue
            kind, p = line.rstrip("\n").split("\t", 1)
            hits[p].add(kind)
    rows = []
    with open(os.path.join(HERE, "classes-pre.tsv")) as f:
        for line in f:
            cls, why, root, rel, size, s256, blob, st = line.rstrip("\n").split("\t")
            h = hits.get(absp(root, rel), set())
            if cls in ("TO_SAVE", "TO_MASK") and h:
                kinds = ",".join(sorted(h))
                if cls == "TO_SAVE":
                    cls, why = "TO_MASK", "hygiene scan hit: " + kinds
                else:
                    why += "; hygiene scan hit: " + kinds
            if cls == "TO_MASK" and re.search(r"\.(gz|tgz|tar|zip|bundle|pack|png|jpg)$", rel):
                cls, why = "LEFT_OUT", "binary (compressed) file whose bytes match a hygiene pattern by chance (" + ",".join(sorted(h)) + "); a masked copy would be corrupt; sha256 listed in the manifest"
            if cls == "TO_MASK":
                if "secret" in h:
                    why += "; SECRET-SHAPED: do not save, not even masked, until the session reads it"
                st = masked_name(st)
            rows.append([cls, why, root, rel, int(size), s256, blob, st])
    # batches: new blobs (not reachable from the backup tip), deduplicated by blob id; masked copies are new blobs of
    # about the original size. Grouped by first two staged-path parts, filled in path order.
    groups = defaultdict(list)
    for r in rows:
        if r[0] in ("TO_SAVE", "TO_MASK"):
            parts = r[7].split("/")
            g = "/".join(parts[:2]) if len(parts) > 2 else parts[0] if len(parts) > 1 else "(top)"
            groups[g].append(r)
    batches = []; cur = []; cur_b = 0; seen = set()
    def gbytes(rs):
        n = 0
        for r in rs:
            k = r[6] if r[0] == "TO_SAVE" else ("mask", r[6])
            if k not in seen:
                n += r[4]
        return n
    # resume-critical groups (records, notes, scripts, designs, v13 but its self-test folder, $REF, inputs, workflow
    # scripts, the partial c4a) go first, so the first backup carries everything needed to resume; the bulky step-record
    # groups of earlier commits, earlier reference takings and earlier stages' work folders follow
    gsize = {g: gbytes(groups[g]) for g in groups}
    BULK = re.compile(r"^(b1/c[0-9](?!a$)|b1/c[0-35-9]|ref-|rb14/work|rb17/work|rb20/work|rb24/work|rb2a/work|rb2b/|rb2c/|v13/selftest)")
    order = sorted(groups, key=lambda g: (bool(BULK.match(g)) and g != "b1/c4a", g))
    for g in order:
        b = gbytes(groups[g])
        if cur and cur_b + b > BATCH:
            batches.append((cur, cur_b)); cur = []; cur_b = 0
        for r in groups[g]:
            k = r[6] if r[0] == "TO_SAVE" else ("mask", r[6])
            if k not in seen:
                seen.add(k); cur_b += r[4]
        cur.append(g)
    if cur:
        batches.append((cur, cur_b))
    gb = {}
    for i, (gs, _) in enumerate(batches, 1):
        for g in gs:
            gb[g] = i
    def batch_of(r):
        parts = r[7].split("/")
        g = "/".join(parts[:2]) if len(parts) > 2 else parts[0] if len(parts) > 1 else "(top)"
        return gb.get(g, "")
    with open(os.path.join(HERE, "classes.tsv"), "w") as o:
        o.write("#class\treason\troot\tpath\tsize\tsha256\tblob\tstaged path under sjl155-backup/\tbatch\n")
        for r in rows:
            o.write("\t".join(map(str, r + [batch_of(r) if r[0] in ("TO_SAVE", "TO_MASK") else ""])) + "\n")
    for cls, name in (("TO_SAVE", "to-save.tsv"), ("TO_MASK", "to-mask.tsv"), ("LEFT_OUT", "left-out.tsv"),
                      ("ALREADY_SAVED", "already-saved.tsv")):
        with open(os.path.join(HERE, name), "w") as o:
            o.write("#reason\troot\tpath\tsize\tsha256\tblob\tstaged path\tbatch\n")
            for r in rows:
                if r[0] == cls:
                    o.write("\t".join(map(str, r[1:] + [batch_of(r) if cls in ("TO_SAVE", "TO_MASK") else ""])) + "\n")
    with open(os.path.join(HERE, "batches.tsv"), "w") as o:
        o.write("#batch\tnew blob bytes (dedup)\tstaged groups\n")
        for i, (gs, b) in enumerate(batches, 1):
            o.write("%d\t%d\t%s\n" % (i, b, " ".join(gs)))
    st = defaultdict(lambda: [0, 0]); ublob = defaultdict(set); ubytes = defaultdict(int)
    reasons = defaultdict(lambda: [0, 0])
    for r in rows:
        st[r[0]][0] += 1; st[r[0]][1] += r[4]
        if r[6] not in ublob[r[0]]:
            ublob[r[0]].add(r[6]); ubytes[r[0]] += r[4]
        if r[0] in ("LEFT_OUT", "TO_MASK"):
            key = r[0] + " | " + re.sub(r"hygiene scan hit: .*", "hygiene scan hit", r[1]) if r[0] == "TO_MASK" else r[0] + " | " + r[1]
            reasons[key][0] += 1; reasons[key][1] += r[4]
    big = [r for r in rows if r[4] > BIG]
    with open(os.path.join(HERE, "stats.txt"), "w") as o:
        o.write("class\tfiles\tbytes\tunique blobs\tunique bytes\n")
        for c in ("ALREADY_SAVED", "TO_SAVE", "TO_MASK", "LEFT_OUT"):
            o.write("%s\t%d\t%d\t%d\t%d\n" % (c, st[c][0], st[c][1], len(ublob[c]), ubytes[c]))
        o.write("TOTAL\t%d\t%d\n" % (sum(v[0] for v in st.values()), sum(v[1] for v in st.values())))
        o.write("\nreasons\tfiles\tbytes\n")
        for k in sorted(reasons):
            o.write("%s\t%d\t%d\n" % (k, reasons[k][0], reasons[k][1]))
        o.write("\nbatches\t%d\n" % len(batches))
        for i, (gs, b) in enumerate(batches, 1):
            o.write("batch %d\t%d bytes\t%d groups\n" % (i, b, len(gs)))
        o.write("\nfiles over 50 MB\n")
        for r in big:
            o.write("%s\t%s\t%d\n" % (r[0], r[3], r[4]))
    print(open(os.path.join(HERE, "stats.txt")).read())

{"pre": pre, "final": final}[sys.argv[1]]()
