    var __x = "str";
    function testcase() {
        var __x = "str1";
        var r = eval("var _eval = eval; _eval('__x')");
        return r;
    }
    testcase();