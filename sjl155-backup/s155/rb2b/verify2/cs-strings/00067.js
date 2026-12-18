    var F = Function;
    Function.prototype.constructor = function Impostor() {};
    var GeneratorFunction = Object.getPrototypeOf(eval('(function* () {})')).constructor;
    String(Object.getPrototypeOf(GeneratorFunction) === F);