__reached = true; var r; class C { f = () => eval('if (0) arguments; "ok"'); } try { r = new C().f(); } catch (e) { r = e.name; } r
