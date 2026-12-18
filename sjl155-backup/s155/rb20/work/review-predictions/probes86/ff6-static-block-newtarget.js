__reached = true; var r; class C { static { try { r = eval('if (0) new.target; "ok"'); } catch (e) { r = e.name; } } } r
