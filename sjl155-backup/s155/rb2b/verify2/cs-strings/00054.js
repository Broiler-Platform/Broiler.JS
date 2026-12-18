    var z = 1, a = 1, x;
    function f() {}
    function viaEval(s) { try { eval(s); return 'accepted'; } catch (e) { return e.constructor.name; } }
    function viaFunction(s) { try { Function(s); return 'accepted'; } catch (e) { return e.constructor.name; } }
    viaEval({{System.Text.Json.JsonSerializer.Serialize(source)}}) + ',' + viaFunction({{System.Text.Json.JsonSerializer.Serialize(source)}});