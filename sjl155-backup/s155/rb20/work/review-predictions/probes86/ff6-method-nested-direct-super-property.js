__reached = true; ({ m() { try { return eval("eval('if (0) super.x; \"ok\"')"); } catch (e) { return e.name; } } }).m()
