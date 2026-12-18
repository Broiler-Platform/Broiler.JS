__reached = true; var r; class C { f = { [eval('if (0) arguments; "k"')]() {} }; } try { new C(); r = 'ok'; } catch (e) { r = e.name; } r
