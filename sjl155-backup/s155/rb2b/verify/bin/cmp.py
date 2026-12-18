import sys,hashlib,csv
rows=[l.rstrip('\n').split('\t') for l in open(sys.argv[1]) if l.strip()]
hdr=rows[0]; rows=rows[1:]
run={}
for l in open(sys.argv[2]):
    n,o=l.rstrip('\n').split('\t',1)
    run[n]=o
exp={}
for l in open(sys.argv[3]):
    if l.startswith('#') or not l.strip(): continue
    p=l.rstrip('\n').split('\t'); exp[p[0]]=p
bad=0
for r in rows:
    n=r[0]; pred,nodev,ed,c2=r[2],r[3],r[4],r[5]
    got=run[n]
    want=f"{n} => {nodev}~"
    ok_node = got==want
    h=lambda v:'sha256:'+hashlib.sha256(f"{n} => {v}\n# exit=0\n".encode()).hexdigest()
    ok_hp = h(pred)==r[11]; ok_hc = h(c2)==r[12]
    ok_exp = exp[n][2]==pred and exp[n][1]==r[1]
    d = 'unmoved' if pred==c2 else ('toward' if pred==ed else ('away'))
    ok_dir = r[7].startswith(d) or (d=='away' and r[7].startswith('away'))
    flag = all([ok_node,ok_hp,ok_hc,ok_exp,ok_dir])
    if not flag: bad+=1
    print(n, 'node' if ok_node else 'NODE-DIFF('+got+')', 'hp' if ok_hp else 'HP-BAD', 'hc' if ok_hc else 'HC-BAD','exp' if ok_exp else 'EXP-BAD', d, r[7][:20], r[8])
print('bad',bad)
