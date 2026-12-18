__reached = true; class C { #p = 3; f = () => eval('if (0) this.#p; "ok"'); } new C().f()
