# RB-2a fixer: Q-155-48 -> Q-155-50 and Q-155-49 -> Q-155-51, except the protected references to RB-1's questions.
import sys
PROT = ["RB-1's two (Q-155-48 and Q-155-49,", "(Q-155-48, the rule for a move against the previous commit; Q-155-49,",
        "RB-1's Q-155-48", "RB-1's Q-155-49", "RB-1's two (Q-155-48, Q-155-49)"]
for p in sys.argv[1:]:
    s = open(p, encoding='utf-8').read()
    for i, t in enumerate(PROT): s = s.replace(t, '@@P%d@@' % i)
    s = s.replace('Q-155-49', 'Q-155-51').replace('Q-155-48', 'Q-155-50')
    for i, t in enumerate(PROT): s = s.replace('@@P%d@@' % i, t)
    open(p, 'w', encoding='utf-8').write(s)
