(function() {
  try { eval("'use strict'; var s = new String('foo'); s.length = 1;"); return 'no-throw'; }
  catch(e) { return e instanceof TypeError ? 'TypeError' : e.constructor.name; }
})()