
var sobj = { test: function () {
  'use strict';
  try { sobj.test.arguments; return false; } catch (e) { return e instanceof TypeError; }
} };
sobj.test();