__reached = true; var r; try { Function('/*', '*/ return 3;'); r = 'ok'; } catch (e) { r = e.name; } r
