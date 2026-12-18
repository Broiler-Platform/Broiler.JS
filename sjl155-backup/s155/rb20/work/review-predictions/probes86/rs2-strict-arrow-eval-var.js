__reached = true; function f() { 'use strict'; var g = () => { eval('var z = 1'); return typeof z; }; return g(); } f()
