try {
  var funObj = new Function("a", "'use strict'; eval('public = 1;');");
  funObj();
  'no error';
} catch (e) {
  e.name;
}