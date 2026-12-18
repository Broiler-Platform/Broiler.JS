(function() {
  var o2 = Object.freeze({noconfig: 'ow'});
  try { eval("'use strict'; delete o2.noconfig"); return 'no-throw'; }
  catch(e) { return e instanceof TypeError ? 'TypeError' : e.constructor.name; }
})()