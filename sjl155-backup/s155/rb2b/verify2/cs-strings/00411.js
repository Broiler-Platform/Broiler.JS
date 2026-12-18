    var f = eval("(function(){ return neverDeclaredName; })");
    try { f(); "no-throw"; } catch (e) { e.name; }