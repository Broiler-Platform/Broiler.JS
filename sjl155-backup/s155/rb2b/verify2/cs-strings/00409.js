    var fns = eval("var z = 1; function tz(){ return typeof z; } function delZ(){ delete z; } [tz, delZ];");
    fns[1]();
    fns[0]();