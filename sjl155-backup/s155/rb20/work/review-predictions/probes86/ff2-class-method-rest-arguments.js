__reached = true; class C { m(...r) { return arguments.length + ':' + r.length; } } new C().m(1, 2)
