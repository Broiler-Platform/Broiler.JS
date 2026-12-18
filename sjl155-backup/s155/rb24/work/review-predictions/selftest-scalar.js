function a(){ var f = function(){}; return f.name; }
function b(){ var g; g ??= () => 1; return g.name; }
function c(){ var h = function(){}; return function(){ return h; }; }
function d(){ var k = function(){}; eval(""); }
