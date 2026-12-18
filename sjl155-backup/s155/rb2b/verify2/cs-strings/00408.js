    var fns = eval("var z = 1; function gz(){ return z; } function delZ(){ return delete z; } [gz, delZ];");
    var gz = fns[0], delZ = fns[1];
    var before = gz();
    var deleted = delZ();
    var after;
    try { after = gz(); } catch (e) { after = e.name; }
    before + ',' + deleted + ',' + after;