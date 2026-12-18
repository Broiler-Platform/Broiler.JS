__reached = true; var r; class B {} class C extends B { constructor() { try { r = (0, eval)('if (0) super(); "ok"'); } catch (e) { r = e.name; } super(); } } new C(); r
