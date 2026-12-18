# final-classify.py <out tsv> <scan-needed list>: FINAL-SAVE (ruling (cix)) classification at staging time.
# One read-only walk of sjl-rest2 (pruning only the staging folder s155/sjl155-backup, which this stage writes) and of the
# workflow scripts folder: regular files only (symlinks counted, not followed). A file unchanged since the inventory
# (same size, mtime before the inventory's start 2026-12-18T07:21:50Z) keeps the inventory's sums and class; any other
# file is hashed again (sha256 and git blob id, no object written) and classed by the same rules:
#   LEFT_OUT   over 50 MB (BIG as in the inventory's classify.py), or the inventory's own left-out rules (kept rows);
#   MASKED     its blob is the blob of a file the inventory listed TO MASK: only the dated masked copy is saved;
#   ALREADY    its blob is reachable from the backup tip d842636b (inventory/backup-objects.txt);
#   SAVE       saved now, in backup 1, 2 or 3 (the inventory's batch for its path; new files and the state document
#              in 3; the live records also in 1).
# Staged path: sjl155-backup/<path relative to sjl-rest2>, a workflow script sjl155-backup/workflow-scripts/<name>.
# The second output lists the new or changed SAVE files that the hygiene scan must still see (absolute paths).
import hashlib, os, sys, time, calendar
REST = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2"
WF = "/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts"
FS = REST + "/s155/b1/final-save"
INV = FS + "/inventory"
BIG = 50 * 1024 * 1024  # as the inventory's classify.py (MB = 1024 * 1024)
INV_T = calendar.timegm(time.strptime("2026-12-18T07:21:50Z", "%Y-%m-%dT%H:%M:%SZ"))
LIVE = {"common-rules-1118-reconstructed.md", "plan.md", "running-stages.txt", "s155/b1/notes/actions-v13.log",
        "s155/b1/scripts/scripts-sha256-cont.txt", "s155/b1/notes/plan.md", "s155/b1/notes/FINAL-SAVE-actions.log"}
LAST_ONLY = {"STATE-AND-ROADMAP-2026-12-18.md"}
out, scan_out = sys.argv[1:3]

inv = {}
with open(INV + "/classes.tsv", encoding="utf-8") as f:
    for line in f:
        if line.startswith("#"):
            continue
        c = line.rstrip("\n").split("\t")
        inv[(c[2], c[3])] = c  # class reason root path size sha256 blob staged batch
objs = set()
with open(INV + "/backup-objects.txt", encoding="utf-8") as f:
    for line in f:
        objs.add(line[:40])
maskblob = {}
with open(INV + "/to-mask.tsv", encoding="utf-8") as f:
    for line in f:
        if line.startswith("#"):
            continue
        c = line.rstrip("\n").split("\t")
        key = ("workflow-scripts/" + c[2]) if c[1] == "W" else c[2]
        maskblob[c[5]] = key
masked = {}
with open(FS + "/work/masks.tsv", encoding="utf-8") as f:
    for line in f:
        if line.startswith("#"):
            continue
        c = line.rstrip("\n").split("\t")
        masked[c[0]] = c[3]  # original key -> masked copy, relative to final-save/masked

def hashes(p):
    h = hashlib.sha256(); g = hashlib.sha1(); n = os.path.getsize(p)
    g.update(b"blob %d\0" % n)
    with open(p, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""):
            h.update(b); g.update(b)
    return h.hexdigest(), g.hexdigest()

rows = []; scan = []; links = 0
def walk(root, kind):
    global links
    for d, dirs, files in os.walk(root):
        rd = os.path.relpath(d, root)
        if kind == "S" and rd == "s155":
            dirs[:] = [x for x in dirs if x != "sjl155-backup"]
        dirs.sort()
        for name in sorted(files):
            p = os.path.join(d, name)
            if os.path.islink(p) or not os.path.isfile(p):
                links += 1
                continue
            rel = os.path.normpath(os.path.join(rd, name))
            yield p, rel

for kind, root in (("S", REST), ("W", WF)):
    for p, rel in walk(root, kind):
        st = os.stat(p)
        key = ("workflow-scripts/" + rel) if kind == "W" else rel
        staged = "sjl155-backup/" + key
        c = inv.get((kind, rel))
        fresh = c is not None and int(c[4]) == st.st_size and st.st_mtime < INV_T
        if fresh:
            sha, blob = c[5], c[6]
        else:
            sha, blob = hashes(p)
        reason = ""
        if fresh and c[0] == "LEFT_OUT":
            cls, batch, reason = "LEFT_OUT", "", c[1]
        elif st.st_size > BIG:
            cls, batch = "LEFT_OUT", ""
            reason = c[1] if (c is not None and c[0] == "LEFT_OUT") else "single file over 50 MB (local only)"
        elif blob in maskblob and not key.startswith("s155/b1/final-save/masked/"):
            src = maskblob[blob]
            cls, batch = "MASKED", "1"
            reason = "hygiene: saved only as the dated masked copy s155/b1/final-save/masked/" + masked[src] + (
                "" if src == key else " (same content as " + src + ")")
        elif blob in objs and not (key in LIVE or key in LAST_ONLY):
            cls, batch, reason = "ALREADY", "", "blob reachable from backup tip d842636b"
        else:
            cls = "SAVE"
            if key in LAST_ONLY:
                batch = "3"
            elif key in LIVE:
                batch = "1+3"
            elif key == "s155/rb2a/work/t262.tar.gz":  # the pinned test262 tar, moved to backup 1 (inventory advice)
                batch = "1"
            elif fresh and c[0] == "TO_SAVE" and c[8]:
                batch = c[8]
            elif key.startswith("s155/b1/final-save/masked/"):
                batch = "1"
            else:
                batch = "3"
            if blob in objs:
                reason = "live record; its current blob is also reachable from d842636b"
            if not fresh:
                scan.append(p)
        rows.append("\t".join([cls, batch, key, staged if cls == "SAVE" else "", str(st.st_size), sha, blob, reason, p]))

with open(out, "x", encoding="utf-8") as o:
    o.write("#class\tbackup\tpath (relative to sjl-rest2; workflow-scripts/<name>)\tstaged path\tsize\tsha256\tblob\treason\tabsolute path\n")
    o.write("\n".join(rows) + "\n")
with open(scan_out, "x", encoding="utf-8") as o:
    o.write("".join(p + "\n" for p in scan))
cnt = {}
for r in rows:
    c = r.split("\t"); k = (c[0], c[1]); n, b = cnt.get(k, (0, 0)); cnt[k] = (n + 1, b + int(c[4]))
for k in sorted(cnt):
    print(k[0], k[1] or "-", cnt[k][0], cnt[k][1])
print("non-regular entries skipped", links, "to scan", len(scan))
