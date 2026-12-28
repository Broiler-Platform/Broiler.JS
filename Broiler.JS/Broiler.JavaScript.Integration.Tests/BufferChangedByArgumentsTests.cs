using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

// The conversion of an argument, a species constructor or a new target's `prototype` getter may detach or resize the buffer a
// method works on, which the method then looks at again (test262 built-ins/ArrayBuffer/prototype/sliceToImmutable and
// built-ins/DataView/custom-proto-access-detaches-buffer.js). The answers of slice and DataView are Node's.
public class BufferChangedByArgumentsTests
{
    private static string Eval(string expression)
    {
        using var context = new JSContext();
        return context.Eval("""
            function filled(n, options) { var b = new ArrayBuffer(n, options); new Uint8Array(b).forEach((_, i, a) => a[i] = i + 1); return b; }
            var fixed = filled(8), sized = filled(16, { maxByteLength: 16 });
            var after = (change, value) => ({ valueOf() { change(); return value; } });
            var detach = value => after(() => fixed.transfer(), value), resize = (n, value) => after(() => sized.resize(n), value);
            var species = (buffer, change) => { buffer.constructor = { [Symbol.species]: function (n) { change(); return new ArrayBuffer(n); } }; return buffer; };
            var target = change => Object.defineProperty(function () {}.bind(), 'prototype', { get() { change(); return DataView.prototype; } });
            var bytes = buffer => new Uint8Array(buffer).join();
            try { String(EXPRESSION); } catch (e) { e.name; }
            """.Replace("EXPRESSION", expression)).ToString();
    }

    [Theory]
    [InlineData("bytes(fixed.slice(detach(1)))", "TypeError")]
    [InlineData("bytes(fixed.slice(1, detach(3)))", "TypeError")]
    [InlineData("bytes(sized.slice(1, resize(4, 8)))", "2,3,4,0,0,0,0")]
    [InlineData("bytes(sized.slice(6, resize(4, 8)))", "0,0")]
    [InlineData("bytes(species(fixed, () => fixed.transfer()).slice(2))", "TypeError")]
    [InlineData("bytes(species(sized, () => sized.resize(4)).slice(2, 6))", "3,4,0,0")]
    [InlineData("bytes(fixed.sliceToImmutable(0, detach(1)))", "TypeError")]
    [InlineData("bytes(sized.sliceToImmutable(1, resize(4, 8)))", "RangeError")]
    [InlineData("bytes(sized.sliceToImmutable(1, resize(4, 3)))", "2,3")]
    public void Slice(string expression, string expected) => Assert.Equal(expected, Eval(expression));

    [Theory]
    [InlineData("new DataView(fixed, detach(0))", "TypeError")]
    [InlineData("new DataView(fixed, detach(20))", "TypeError")]
    [InlineData("new DataView(fixed, 0, detach(0))", "TypeError")]
    [InlineData("new DataView(fixed, 9, { valueOf() { throw new SyntaxError; } })", "RangeError")]
    [InlineData("new DataView(sized, 0, resize(4, 8))", "RangeError")]
    [InlineData("Reflect.construct(DataView, [fixed, 0], target(() => fixed.transfer()))", "TypeError")]
    [InlineData("Reflect.construct(DataView, [fixed, { valueOf() { return 0; } }], target(() => fixed.transfer()))", "TypeError")]
    [InlineData("new DataView(fixed, 2, 4).byteLength", "4")]
    public void View(string expression, string expected) => Assert.Equal(expected, Eval(expression));

    // The getter runs once, after the arguments' conversion, whether or not that runs a script's code.
    [Theory]
    [InlineData("ArrayBuffer", "[8]")]
    [InlineData("ArrayBuffer", "[{ valueOf() { return 8; } }]")]
    [InlineData("SharedArrayBuffer", "[{ valueOf() { return 8; } }]")]
    [InlineData("DataView", "[fixed, 0]")]
    [InlineData("DataView", "[fixed, { valueOf() { return 0; } }]")]
    public void NewTargetsPrototypeIsReadOnce(string constructor, string arguments)
        => Assert.Equal("1,true", Eval($$"""
            (() => {
                var reads = 0, prototype = {};
                var newTarget = Object.defineProperty(function () {}.bind(), 'prototype', { get() { reads++; return prototype; } });
                var made = Reflect.construct({{constructor}}, {{arguments}}, newTarget);
                return [reads, Object.getPrototypeOf(made) === prototype];
            })()
            """));
}
