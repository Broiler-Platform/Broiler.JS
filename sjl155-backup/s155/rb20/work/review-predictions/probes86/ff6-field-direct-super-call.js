__reached = true; var r; class C extends Object { f = eval('if (0) super(); "ok"'); } try { r = new C().f; } catch (e) { r = e.name; } r
