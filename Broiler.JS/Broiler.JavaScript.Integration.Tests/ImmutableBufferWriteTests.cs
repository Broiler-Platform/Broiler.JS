using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

// The immutable ArrayBuffer proposal: nothing writes into the buffer through a typed array over it, whose elements are neither
// writable nor configurable. Each case writes to b, over the immutable bytes 3, 1, 2.
public class ImmutableBufferWriteTests
{
    private static string Eval(string expression)
    {
        using var context = new JSContext(experimentalFeatures: JavaScriptFeatureFlags.AllExperimentalEs2026);
        return context.Eval("var b = new Uint8Array(new Uint8Array([3, 1, 2]).buffer.sliceToImmutable()); var r; try { r = (() => { 'use strict'; return "
            + expression + "; })(); } catch (e) { r = e.name; } String(r) + '|' + b").ToString();
    }

    [Theory]
    [InlineData("b[0] = 9")]
    [InlineData("b[7] = 9")]
    [InlineData("b['-0'] = 9")]
    [InlineData("b[0]++")]
    [InlineData("b.fill(9)")]
    [InlineData("b.set([9])")]
    [InlineData("b.set([])")]
    [InlineData("b.copyWithin(0, 1)")]
    [InlineData("b.reverse()")]
    [InlineData("b.sort()")]
    [InlineData("b.subarray(1)[0] = 9")]
    [InlineData("new Uint16Array(b.buffer, 0, 1)[0] = 9")]
    [InlineData("Array.prototype.fill.call(b, 9)")]
    [InlineData("Array.prototype.reverse.call(b)")]
    [InlineData("Atomics.store(b, 0, 9)")]
    [InlineData("Atomics.add(b, 0, 9)")]
    [InlineData("Atomics.compareExchange(b, 0, 3, 9)")]
    [InlineData("Object.defineProperty(b, 0, { value: 9 })")]
    [InlineData("Object.defineProperty(b, 0, { writable: true })")]
    [InlineData("new DataView(b.buffer).setUint8(0, 9)")]
    public void WriteIsATypeError(string expression) => Assert.Equal("TypeError|3,1,2", Eval(expression));

    [Theory]
    [InlineData("Reflect.set(b, 0, 9)", "false")]
    [InlineData("Reflect.set(b, 0, 9, {})", "false")]
    [InlineData("Reflect.set(b, 0, { valueOf() { throw 1; } })", "false")]
    [InlineData("Reflect.defineProperty(b, 0, { value: 3, writable: false, enumerable: true, configurable: false })", "true")]
    [InlineData("JSON.stringify(Object.getOwnPropertyDescriptor(b, 0))", "{\"value\":3,\"writable\":false,\"enumerable\":true,\"configurable\":false}")]
    [InlineData("Object.isFrozen(b) + ',' + Object.isFrozen(Object.freeze(b))", "false,true")]
    [InlineData("(0, eval)('b[0] = 9')", "9")]
    [InlineData("Atomics.load(b, 0)", "3")]
    [InlineData("b.map(x => x + 1)", "4,2,3")]
    [InlineData("b.toSorted()", "1,2,3")]
    [InlineData("b.with(0, 9)", "9,1,2")]
    [InlineData("b.slice(1).fill(9)", "9,9")]
    [InlineData("new Uint8Array(b).fill(9)", "9,9,9")]
    public void Otherwise(string expression, string expected) => Assert.Equal(expected + "|3,1,2", Eval(expression));

    // The same value may be defined again, a BigInt of another object among them.
    [Theory]
    [InlineData("Reflect.defineProperty(new BigInt64Array(new BigInt64Array([5n]).buffer.transferToImmutable()), 0, { value: 5n })", "true")]
    [InlineData("Reflect.defineProperty(new BigInt64Array(new BigInt64Array([5n]).buffer.transferToImmutable()), 0, { value: 6n })", "false")]
    [InlineData("[5n, 6n, 5].map(value => Reflect.defineProperty(Object.freeze({ p: 5n }), 'p', { value }))", "true,false,false")]
    [InlineData("[Object.is(5n, BigInt(5)), Object.is(5n, 6n), Object.is(5n, 5)]", "true,false,false")]
    public void SameBigInt(string expression, string expected) => Assert.Equal(expected + "|3,1,2", Eval(expression));

    [Fact]
    public void MutableElementsAreAsTheyWere()
        => Assert.Equal("{\"value\":1,\"writable\":true,\"enumerable\":true,\"configurable\":true},false,true|3,1,2", Eval(
            "((m) => [JSON.stringify(Object.getOwnPropertyDescriptor(m, 0)), Reflect.defineProperty(m, 0, { writable: false }), Reflect.defineProperty(m, 0, { value: 2 })].join())(new Uint8Array([1]))"));
}
