__reached = true; var r; class C { constructor() { try { r = eval('if (0) super.x; "ok"'); } catch (e) { r = e.name; } } } new C(); r
