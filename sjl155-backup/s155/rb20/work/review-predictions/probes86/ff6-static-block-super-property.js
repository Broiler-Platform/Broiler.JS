__reached = true; var r; class C { static { try { r = eval('if (0) super.x; "ok"'); } catch (e) { r = e.name; } } } r
