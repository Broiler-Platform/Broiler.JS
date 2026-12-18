# write-manifest.py <classes tsv> <backup-1 dir> <backup-2 dir> <id1> <id2> <out dir> <UTC>: FINAL-SAVE (ruling (cix)).
# Writes <out dir>/FINAL-SAVE-MANIFEST.txt (every file with its class and reason: SAVED in backup N, ALREADY SAVED,
# MASKED, LEFT OUT; LEFT OUT also by folder) and <out dir>/FINAL-SAVE-MANIFEST-left-out-<n>.txt (every LEFT OUT file,
# each part under 45 MB). Staged at sjl155-backup/FINAL-SAVE-MANIFEST*.txt in backup 3. python3 -I -B, cwd sjl-rest2.
import os, sys
cls_tsv, b1, b2, id1, id2, out, utc = sys.argv[1:8]
REST = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2"
WF = "/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts"
FS = REST + "/s155/b1/final-save"

def staged(d):
    m = {}
    for line in open(os.path.join(d, "staged-sha256.txt"), encoding="utf-8"):
        s, p = line.rstrip("\n").split("  ", 1)
        m[p] = s
    return m
st1, st2 = staged(b1), staged(b2)
rows = []
with open(cls_tsv, encoding="utf-8") as f:
    for line in f:
        if not line.startswith("#"):
            rows.append(line.rstrip("\n").split("\t"))

reasons = {}
def code(r):
    if r not in reasons:
        reasons[r] = "L%d" % (len(reasons) + 1)
    return reasons[r]

main = []; left = []; counts = {}
def add(k, size):
    n, b = counts.get(k, (0, 0)); counts[k] = (n + 1, b + size)
for c in rows:
    cls, bk, key, stg, size, sha, blob, reason = c[:8]
    size = int(size)
    if cls == "SAVE":
        for b in bk.split("+"):
            if b == "1":
                s = st1.get(key, "missing"); note = "as staged in backup 1"
            elif b == "2":
                s = st2.get(key, "missing"); note = "as staged in backup 2"
            else:
                s = sha; note = "as classified before backup 3 was staged"
            if bk == "1+3":
                note += "; live record, saved as it stood in backups 1 and 3"
            if reason:
                note += "; " + reason
            main.append(("SAVED", b, key, str(size), s, "-" if b != "3" else blob, note))
            add("SAVED backup " + b, size)
    elif cls == "ALREADY":
        main.append(("ALREADY", "-", key, str(size), sha, blob, reason))
        add("ALREADY SAVED", size)
    elif cls == "MASKED":
        main.append(("MASKED", "1", key, str(size), sha, blob, reason))
        add("MASKED (original not pushed)", size)
    else:
        left.append((key, str(size), sha, code(reason)))
        add("LEFT OUT: " + reason, size)

# LEFT OUT by folder: the inventory's grouping, the files the inventory did not see added one by one
folders = []
inv_keys = set()
for line in open(FS + "/inventory/left-out-folders.tsv", encoding="utf-8"):
    if line.startswith("#"):
        continue
    p, n, b, r = line.rstrip("\n").split("\t")
    folders.append((p, n, b, r))
inv_left = set()
for line in open(FS + "/inventory/classes.tsv", encoding="utf-8"):
    if line.startswith("LEFT_OUT"):
        c = line.rstrip("\n").split("\t")
        inv_left.add(("workflow-scripts/" + c[3]) if c[2] == "W" else c[3])
for key, size, sha, cd in left:
    if key not in inv_left:
        folders.append((key, "1", size, [r for r, k in reasons.items() if k == cd][0]))

os.makedirs(out, exist_ok=True)
parts = []
part, cur, n = [], 0, 1
hdr = "#path (relative to sjl-rest2; workflow-scripts/<name>)\tsize\tsha256\treason code (see FINAL-SAVE-MANIFEST.txt section 6)\n"
for r in left:
    line = "\t".join(r) + "\n"
    if cur + len(line) > 45 * 1000 * 1000:
        parts.append(part); part, cur = [], 0
    part.append(line); cur += len(line)
if part:
    parts.append(part)
for i, p in enumerate(parts, 1):
    with open(os.path.join(out, "FINAL-SAVE-MANIFEST-left-out-%d.txt" % i), "x", encoding="utf-8") as o:
        o.write("# FINAL-SAVE-MANIFEST left-out list, part %d of %d (%d files); written %s\n" % (i, len(parts), len(p), utc))
        o.write(hdr); o.write("".join(p))

L = []
w = L.append
w("FINAL-SAVE-MANIFEST.txt: SJL-15.5 B-1 redo, final save at the owner's stop (2026-12-18), ruling (cix)")
w("Written %s by the FINAL-SAVE stage, before backup 3 was staged." % utc)
w("")
w("The owner asked (2026-12-18): 'Please save and commit all stuff including the state and roadmap. You can leave")
w("it on different branches but write down the branches in the state and roadmap doc'.")
w("")
w("1. THE THREE BRANCHES")
w("")
w("- sjl-15-5: local branch in /home/user/js-sjl155 (a worktree of /home/user/broiler.js). The code chain R1 ... 3g ->")
w("  R4 4234139bc75864900745949abe419917fef956fa. NOT pushed itself (86a: its first push is B-3). Every commit of it is")
w("  reachable on origin as the second parent of the backup commits (each backup commit's parents are the previous")
w("  backup tip and R4).")
w("- claude/busy-lamport-m3yprr-sjl155-backup on Broiler-Platform/broiler.js (origin of /home/user/broiler.js): every")
w("  backup commit of the redo; each tree holds only sjl155-backup/. Before this save its tip was")
w("  d842636b1ee76545d0907ae4b696b1fa386512bd. This save adds three fast-forward commits:")
w("    backup 1: %s (parents d842636b1ee76545d0907ae4b696b1fa386512bd, R4 4234139b)" % id1)
w("    backup 2: %s (parents backup 1, R4 4234139b)" % id2)
w("    backup 3: the commit that adds this manifest (parents backup 2, R4 4234139b)")
w("- claude/busy-lamport-m3yprr on Broiler-Platform/Broiler.VM (origin of /home/user/Broiler.VM; the session's own")
w("  branch): the state and roadmap document with its section 5.1 filled in, as")
w("  docs/sjl-15-5-redo/STATE-AND-ROADMAP-2026-12-18.md, in one commit over 731c0afc53060139f3b9ed93d468e3d2427051d6")
w("  (made after backup 3; its id is in that document and in the stage report).")
w("")
w("2. PATH RULE")
w("")
w("sjl-rest2 below is the redo folder /tmp/claude-0/s/800530948112/scratchpad/sjl-rest2. A file at sjl-rest2/<p> is at")
w("sjl155-backup/<p> in the backup named for it; a workflow script (folder")
w("/root/.claude/projects/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/workflows/scripts) is at")
w("sjl155-backup/workflow-scripts/<name>. In backup 3 this manifest is at sjl155-backup/FINAL-SAVE-MANIFEST.txt, its")
w("left-out parts at sjl155-backup/FINAL-SAVE-MANIFEST-left-out-<n>.txt and the state document (as it stood at the")
w("stop, section 5.1 empty) at sjl155-backup/STATE-AND-ROADMAP-2026-12-18.md. Earlier backups used paths relative to")
w("s155 (sjl155-backup/<p without s155/>) and, before them, sjl155-records/; an ALREADY SAVED file is found by its blob")
w("id under any of these: git rev-list --objects <backup tip> | grep <blob>, then git cat-file blob <blob>.")
w("")
w("3. COUNTS (files, bytes on disk)")
w("")
for k in sorted(counts):
    w("  %-110s %8d %14d" % (k, counts[k][0], counts[k][1]))
w("")
w("4. MASKED FILES")
w("")
w("A file the hygiene rule refuses (a model identifier or an e-mail address; all *-wf-output*.md by rule) is not")
w("pushed. A dated copy is: s155/b1/final-save/masked/<original folder>/<stem>.masked-2026-12-18<ext> (backup 1), where")
w("every e-mail token is <redacted-N> (N: its place in the file's sorted distinct tokens) and every model identifier")
w("<model>. s155/b1/final-save/work/masks.tsv (backup 3) lists original and copy sums and token sha256 prefixes.")
w("The v13 list file s155/v13/scripts/selftest-v13.sh (d4969c392550900d832ad71c8534036793dcebe1c17ac7541db02700c7642393)")
w("is rebuilt EXACTLY from its masked copy by putting back, for <redacted-N>, the N-th of the sorted distinct e-mail")
w("tokens of blob 9ecf9fc327b475eaf03f69e99e667268e44d8620 (already on this branch, an older selftest-v13.sh with the")
w("same token set); checked 2026-12-18T07:36:11Z (s155/b1/final-save/work/rebuild-check.py).")
w("")
w("5. LEFT OUT (by folder; every file in FINAL-SAVE-MANIFEST-left-out-<n>.txt)")
w("")
w("Kinds: test262 extractions (rebuilt from the pinned tar s155/rb2a/work/t262.tar.gz, saved in backup 1); self-test")
w("run folders (rebuilt by selftest-v13.sh); the 498 MB bundle of sjl-15-5 (its commits are reachable from the backup")
w("branch); files over 50 MB (two RB-14 review population files; this stage's own large TSVs, local only); the npm")
w("tree and cache (terser pinned by v13/scripts/terser-digest-v13.txt); the fix 10 throwaway stores; gzip'd build")
w("logs; two compressed step-b records whose bytes match the e-mail pattern by chance (a masked copy would be corrupt;")
w("their sha256 values are listed).")
w("")
w("#folder or file\tfiles\tbytes\treason")
for p, n, b, r in folders:
    w("%s\t%s\t%s\t%s" % (p, n, b, r))
w("")
w("6. LEFT OUT REASON CODES (used in the left-out parts)")
w("")
for r, k in sorted(reasons.items(), key=lambda x: int(x[1][1:])):
    w("%s\t%s" % (k, r))
w("")
w("Parts: " + ", ".join("FINAL-SAVE-MANIFEST-left-out-%d.txt (%d files)" % (i, len(p)) for i, p in enumerate(parts, 1)))
w("")
w("7. EVERY OTHER FILE")
w("")
w("Class: SAVED (pushed now, backup 1, 2 or 3), ALREADY (its blob was reachable from d842636b before this save; sha256 and")
w("blob of the file as it stands), MASKED (not pushed; its masked copy is named). Backup-3 rows carry the sum taken")
w("before backup 3 was staged; a live record (the stage log, actions-v13.log, the cont list, plan files, running-stages)")
w("may have grown since, and the tree of backup 3 holds the copy as staged. Files written after backup 3 was staged")
w("(backup 3's own records, the final state document, the stage report) are in no backup: see the stage report.")
w("Also SAVED in backup 3 and not in the rows: FINAL-SAVE-MANIFEST.txt (this file) and its left-out parts.")
w("")
w("#class\tbackup\tpath (relative to sjl-rest2; workflow-scripts/<name>)\tsize\tsha256\tblob (backup 3 and ALREADY rows)\treason or note")
for r in sorted(main, key=lambda x: (x[2], x[1])):
    w("\t".join(r))
with open(os.path.join(out, "FINAL-SAVE-MANIFEST.txt"), "x", encoding="utf-8") as o:
    o.write("\n".join(L) + "\n")
print("manifest rows", len(main), "left out", len(left), "parts", len(parts), "folders", len(folders))
for k in sorted(counts):
    print(k, counts[k][0], counts[k][1])
