__reached = true; var o = { x: 'o' }; function f() { var x = 'f'; with (o) { return eval('x'); } } f()
