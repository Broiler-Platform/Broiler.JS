# RB-24 predictions reviewer, paper only: loads v13's own check-step-v13.py (read only, as a module, no main run) and
# feeds the allow draft to its load_allow, then simulates prev_judge's lookup for the three predicted moves with the
# answers canonicalised by its outcomes_canon, and admitted() against admit-v13.tsv for the reference side.
import importlib.util, sys
cs_path, draft, admit_path = sys.argv[1:4]
spec = importlib.util.spec_from_file_location("cs13", cs_path)
cs = importlib.util.module_from_spec(spec)
spec.loader.exec_module(cs)
allow = cs.load_allow(draft)
print("load_allow rows:", len(allow))
for k, v in sorted(allow.items(), key=lambda kv: kv[1]):
    print(" ", k, "->", v)
admit = cs.load_admit(admit_path) if hasattr(cs, "load_admit") else None
for key, now in (("d|probe|V039-NE1", '"f"'), ("d|probe|V041-NE1", '"a"'), ("d|probe|V042-NE1", '"x"')):
    prev = cs.outcomes_canon(key, '""')
    nowc = cs.outcomes_canon(key, now)
    hit = allow.get(("d", key, prev, nowc))
    src = cs.admitted(admit, "d", key, prev, nowc) if admit is not None else "admit loader not found"
    print(key, "prev", prev, "now", nowc, "allow:", hit, "| admitted vs ref:", src)
