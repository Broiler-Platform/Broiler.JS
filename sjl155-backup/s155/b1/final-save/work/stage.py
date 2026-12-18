# stage.py <classes tsv> <backup number> <records dir>: FINAL-SAVE (ruling (cix)) staging of one backup.
# Takes the SAVE rows of <classes tsv> whose backup column holds <backup number> ("1+3" counts for 1 and for 3), copies
# each source (shutil.copy2: content, mode bits and times) to $BACKUP_SRC/<path relative to sjl-rest2> (a workflow script
# to $BACKUP_SRC/workflow-scripts/<name>), and writes in <records dir> (absent before): files.txt (the staged paths,
# relative to $BACKUP_SRC, sorted), staged-sha256.txt (sha256 of each staged copy, "<sum>  <path>") and
# source-check.txt (each source hashed again after its copy: the count of sources whose sum differs from the staged copy,
# and their paths). An optional 4th argument adds staged paths by hand. The staging folder must be absent before. python3 -I -B with cwd under sjl-rest2.
import hashlib, os, shutil, sys
SRC = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/sjl155-backup"
tsv, n, rec = sys.argv[1], sys.argv[2], sys.argv[3]
extra = sys.argv[4] if len(sys.argv) > 4 else None  # optional "<staged path>\t<absolute source>" lines (backup 3's manifest)
if os.path.exists(SRC) or os.path.exists(rec):
    sys.exit("staging folder or records dir exists")
rows = []
with open(tsv, encoding="utf-8") as f:
    for line in f:
        if line.startswith("#"):
            continue
        c = line.rstrip("\n").split("\t")
        if c[0] == "SAVE" and n in c[1].split("+"):
            rows.append((c[2], c[8]))
if extra:
    with open(extra, encoding="utf-8") as f:
        for line in f:
            k, a = line.rstrip("\n").split("\t")
            rows.append((k, a))
if len(set(k for k, _ in rows)) != len(rows):
    sys.exit("a staged path twice")
rows.sort()
def sha(p):
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""):
            h.update(b)
    return h.hexdigest()
os.makedirs(rec)
os.makedirs(SRC)
sums = []; diff = []; total = 0
for key, src in rows:
    dst = os.path.join(SRC, key)
    os.makedirs(os.path.dirname(dst), exist_ok=True)
    shutil.copy2(src, dst)
    s = sha(dst)
    total += os.path.getsize(dst)
    sums.append(s + "  " + key)
    if sha(src) != s:
        diff.append(key)
with open(os.path.join(rec, "files.txt"), "x", encoding="utf-8") as o:
    o.write("".join(k + "\n" for k, _ in rows))
with open(os.path.join(rec, "staged-sha256.txt"), "x", encoding="utf-8") as o:
    o.write("".join(x + "\n" for x in sums))
with open(os.path.join(rec, "source-check.txt"), "x", encoding="utf-8") as o:
    o.write("sources differing from their staged copy after the copy: %d\n" % len(diff) + "".join(k + "\n" for k in diff))
print("staged", len(rows), "files", total, "bytes; sources differing", len(diff))
