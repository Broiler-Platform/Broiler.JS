# backup-4-select.py: backup 4 (ruling (cx)) choice of the files to stage. python3 -I -B with cwd under sjl-rest2.
# Walks s155/b1/final-save (regular files; the staging folder and backup-4/ are absent) and classes each file:
#   BIG      over 50 MB (as the inventory: MB = 1024 * 1024; this holds every local-only table the manifest names);
#   MASKED   a MASKED row of work/final-classes-3.tsv (an original whose masked copy is saved; never pushed);
#   REACHED  its git blob id is in work/backup-4-objects.txt (rev-list --objects f73801de);
#   NEW      otherwise: staged.
# Writes work/backup-4-candidates.tsv (every file: class, path relative to sjl-rest2, size, blob, sha256) and
# work/backup-4-extra.tsv ("<staged path>\t<absolute source>", for stage.py's 4th argument): the named files of the
# brief, the NEW files, and the three files written after the walk (this program's two outputs and work/batch-4-paths.txt).
import hashlib, os, sys
R = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2"
F = R + "/s155/b1/final-save"
W = F + "/work"
BIG = 50 * 1024 * 1024
for p in (W + "/backup-4-candidates.tsv", W + "/backup-4-extra.tsv", F + "/backup-4", R + "/s155/sjl155-backup"):
    if os.path.exists(p):
        sys.exit("exists: " + p)
objs = set(l.split(" ", 1)[0].strip() for l in open(W + "/backup-4-objects.txt", encoding="utf-8"))
masked = set()
with open(W + "/final-classes-3.tsv", encoding="utf-8") as f:
    for line in f:
        c = line.split("\t", 3)
        if c[0] == "MASKED" and c[2].startswith("s155/b1/final-save/"):
            masked.add(c[2])
rows = []; new = []
for d, ds, fs in os.walk(F):
    ds.sort()
    for n in sorted(fs):
        a = os.path.join(d, n)
        if not os.path.isfile(a) or os.path.islink(a):
            sys.exit("not a regular file: " + a)
        rel = os.path.relpath(a, R)
        size = os.path.getsize(a)
        if size > BIG:
            rows.append(("BIG", rel, size, "-", "-")); continue
        data = open(a, "rb").read()
        blob = hashlib.sha1(b"blob %d\0" % len(data) + data).hexdigest()
        s = hashlib.sha256(data).hexdigest()
        cls = "MASKED" if rel in masked else ("REACHED" if blob in objs else "NEW")
        rows.append((cls, rel, size, blob, s))
        if cls == "NEW":
            new.append(rel)
named = ["s155/b1/final-save/FINAL-SAVE-report.md", "s155/b1/notes/FINAL-SAVE-actions.log", "s155/b1/notes/actions-v13.log",
         "s155/b1/notes/plan.md", "s155/b1/scripts/scripts-sha256-cont.txt", "common-rules-1118-reconstructed.md", "plan.md",
         "running-stages.txt", "STATE-AND-ROADMAP-2026-12-18-final.md",
         "s155/b1/final-save/masked/s155/final-save-wf-output.masked-2026-12-18.md"]
later = ["s155/b1/final-save/work/backup-4-candidates.tsv", "s155/b1/final-save/work/backup-4-extra.tsv",
         "s155/b1/final-save/work/batch-4-paths.txt"]
keys = sorted(set(named) | set(new) | set(later))
with open(W + "/backup-4-candidates.tsv", "x", encoding="utf-8") as o:
    o.write("#class\tpath (relative to sjl-rest2)\tsize\tblob\tsha256\n")
    o.write("".join("%s\t%s\t%d\t%s\t%s\n" % r for r in rows))
with open(W + "/backup-4-extra.tsv", "x", encoding="utf-8") as o:
    o.write("".join("%s\t%s\n" % (k, os.path.join(R, k)) for k in keys))
cnt = {}
for r in rows:
    cnt[r[0]] = cnt.get(r[0], 0) + 1
print("walked", len(rows), sorted(cnt.items()), "staged paths", len(keys), "of which named", len(named), "new", len(new), "later", len(later))
