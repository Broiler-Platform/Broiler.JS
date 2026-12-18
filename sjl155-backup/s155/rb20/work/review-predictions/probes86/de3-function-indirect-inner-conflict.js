__reached = true; function f() { let g; return (0, eval)("let h; var r = 'ok'; try { eval('var h;'); } catch (e) { r = e.name; } r"); } f()
