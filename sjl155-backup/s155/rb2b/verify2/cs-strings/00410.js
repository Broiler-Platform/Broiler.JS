    var x = 17;
    var actX = eval("var x = 4; function actX(){ return x; } actX;");
    actX() + ',' + x;