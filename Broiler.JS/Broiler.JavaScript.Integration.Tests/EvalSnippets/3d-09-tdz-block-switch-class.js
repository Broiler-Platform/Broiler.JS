var out = [];
{ try { x; } catch (e) { out.push(e.name); } let x = 1; out.push(x); }
switch (1) { case 0: let y = 1; case 1: try { y; } catch (e) { out.push(e.name); } }
{ try { new K(); } catch (e) { out.push(e.name); } class K {} }
{ let read = function () { return z; }; try { read(); } catch (e) { out.push(e.name); } const z = 7; out.push(read()); }
print("3d-09-tdz-block-switch-class => " + out.join(","));
/* =>
3d-09-tdz-block-switch-class => ReferenceError,1,ReferenceError,ReferenceError,ReferenceError,7
*/
