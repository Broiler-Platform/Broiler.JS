// FF1, eval code: eval code with its own directive is strict (its var stays in its own environment); without, sloppy.
function f() { eval("'use strict'; var inner3c = 1;"); var a = typeof inner3c; eval('var outer3c = 2;'); return a + ',' + typeof outer3c; }
print(f());
