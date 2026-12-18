__reached = true; var r; class C { f = () => eval('if (0) new.target; "ok"'); } try { r = new C().f(); } catch (e) { r = e.name; } r
