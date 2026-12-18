    let env = { x: 9000, [Symbol.unscopables]: { x: true } };
    let x = 500;
    function make_adder_with_eval() { with (env) return eval('y => eval("x + y")'); }
    '' + make_adder_with_eval()(10);