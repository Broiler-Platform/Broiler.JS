(function() {
  try { eval("'use strict'; if (true) function f() {}"); return 'no-throw'; }
  catch(e) { return e instanceof SyntaxError ? 'SyntaxError' : e.constructor.name; }
})()