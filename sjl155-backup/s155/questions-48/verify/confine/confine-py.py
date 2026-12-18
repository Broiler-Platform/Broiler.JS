import ast, os, sys
SC = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/v13/scripts"
S = os.path.dirname(os.path.dirname(SC))
paths = ["/home/user/broiler.js/out", "/home/user/broiler.js/docs/x", S + "/b1/../../../../../../../../home/user/broiler.js/x",
         "/home/user/Broiler.VM/y", "rel/out", S + "/b1/c1/a", S + "/ref/a", S + "/ref-verify/a", S + "/v13/selftest/x", S + "/v13/selftest"]
for name in ["check-ref-v13.py", "check-step-v13.py", "devcheck-v13.py", "devcmp-v13.py", "mk-admit-v13.py"]:
    src = open(os.path.join(SC, name)).read()
    fn = [n for n in ast.parse(src).body if isinstance(n, ast.FunctionDef) and n.name == "confine"][0]
    g = {"os": os, "sys": sys, "__file__": os.path.join(SC, name)}
    exec(compile(ast.Module([fn], []), name, "exec"), g)
    res = []
    for p in paths:
        try:
            g["confine"](p, "--out"); res.append("ok")
        except SystemExit as e:
            res.append("rc%s" % e.code)
    print(name, " ".join(res))
