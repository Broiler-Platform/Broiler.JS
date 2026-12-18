
var initial, postDeletion;
(function() {
  eval('initial = f; delete f; postDeletion = function() { f; }; function f() { return 33; }');
}());
var threw = false;
try { postDeletion(); } catch (e) { threw = e instanceof ReferenceError; }
[typeof initial, initial(), threw].join(',');