import json,re,sys
t=open(sys.argv[1]).read()
sec=t[t.index('## 7. The AskUserQuestion calls'):t.index('## 8.')]
blocks=re.findall(r'```json\n(.*?)\n```',sec,re.S)
calls=[json.loads(b) for b in blocks]
print('calls',len(calls))
nums=[]
for i,c in enumerate(calls,1):
    qs=c['questions']; assert set(c)=={'questions'}
    print('call',i,'nq',len(qs), 'ok' if 1<=len(qs)<=4 else 'BAD')
    for q in qs:
        assert set(q)=={'header','multiSelect','question','options'},q.keys()
        nums.append(q['header'])
        assert q['header'] in q['question'], q['header']
        ops=q['options']; labs=[o['label'] for o in ops]
        rec=[j for j,l in enumerate(labs) if 'Recommended' in l]
        print(' ',q['header'],len(q['header']),'opts',len(ops),'rec',rec,'qlen',len(q['question']),[ (l,len(l.replace(' (Recommended)','').split())) for l in labs])
        assert 2<=len(ops)<=4 and rec==[0] and labs[0].endswith('(Recommended)')
        assert len(set(labs))==len(labs)
        for o in ops: assert set(o)=={'label','description'} and o['description']
        assert q['question'].rstrip().endswith('?')
print(nums)
json.dump(calls,open(sys.argv[2],'w'),ensure_ascii=False,separators=(',',':'))
# compare with section 4 text
for c in calls:
  for q in c['questions']:
    h=q['header']; m=re.search(r'### '+h+r':.*?\n> (.*?)\n',t,re.S)
    assert m and m.group(1)==q['question'], ('sec4 q mismatch',h)
    sec4=t[m.end():t.index('**Notes**',m.end())]
    for o in q['options']:
        pat='"'+o['label']+'"'
        assert pat in sec4 and o['description'] in sec4, ('sec4 opt mismatch',h,o['label'])
print('sec4 consistent')
