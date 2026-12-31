using Broiler.JavaScript.ExpressionCompiler;
using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Storage;
using System.Numerics;
using Broiler.ECMAScript.Numbers;
using Broiler.JavaScript.BuiltIns.Array.Typed;
using Broiler.JavaScript.BuiltIns.BigInt;
using Broiler.JavaScript.BuiltIns.Number;
using Broiler.JavaScript.BuiltIns.Promise;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine.Core;

namespace Broiler.JavaScript.BuiltIns.Objects;

/// <summary>
/// The <c>Atomics</c> namespace object. Every operation is atomic on the element's bytes in the underlying buffer and
/// sequentially consistent, so agents that share the buffer's memory (<see cref="SharedMemory"/>) may run it at once.
/// <c>wait</c> blocks the agent where the host lets it (<see cref="JSContextOptions.AtomicsWaitBlocks"/>), and
/// <c>waitAsync</c> adds a waiter without blocking; <c>notify</c> wakes either, or its timeout ends it.
/// </summary>
[JSClassGenerator("Atomics"), JSInternalObject]
public partial class JSAtomics : JSObject
{
    private enum ElementKind { Int8, Uint8, Int16, Uint16, Int32, Uint32, BigInt64, BigUint64 }

    private enum BinaryOp { Add, Sub, And, Or, Xor, Exchange }

    // ── Validation (spec evaluation order: TypedArray type BEFORE index coercion,
    //    index coercion BEFORE value coercion) ──────────────────────────────────

    private static JSTypedArray ValidateIntegerTypedArray(JSValue value, bool waitable, out ElementKind kind, bool write = false)
    {
        if (value is not JSTypedArray typedArray)
            throw JSEngine.NewTypeError("Atomics operation requires a TypedArray");

        if (write && typedArray.IsImmutable)
            throw JSEngine.NewTypeError("Atomics operation writes into an immutable ArrayBuffer");

        if (typedArray.buffer.isDetached)
            throw JSEngine.NewTypeError("Atomics operation on a detached ArrayBuffer");

        if (!TryGetIntegerKind(typedArray, out kind))
            throw JSEngine.NewTypeError("Atomics operation requires an integer TypedArray");

        if (waitable && kind != ElementKind.Int32 && kind != ElementKind.BigInt64)
            throw JSEngine.NewTypeError("Atomics.wait requires an Int32Array or BigInt64Array");

        return typedArray;
    }

    private static bool TryGetIntegerKind(JSTypedArray typedArray, out ElementKind kind)
    {
        switch (typedArray)
        {
            case JSInt8Array: kind = ElementKind.Int8; return true;
            case JSUInt8Array: kind = ElementKind.Uint8; return true;
            case JSInt16Array: kind = ElementKind.Int16; return true;
            case JSUInt16Array: kind = ElementKind.Uint16; return true;
            case JSInt32Array: kind = ElementKind.Int32; return true;
            case JSUInt32Array: kind = ElementKind.Uint32; return true;
            case JSBigInt64Array: kind = ElementKind.BigInt64; return true;
            case JSBigUint64Array: kind = ElementKind.BigUint64; return true;
            // Float16/32/64Array and Uint8ClampedArray are not valid atomic element types.
            default: kind = default; return false;
        }
    }

    private static bool IsBigIntKind(ElementKind kind)
        => kind is ElementKind.BigInt64 or ElementKind.BigUint64;

    // ValidateAtomicAccess: the array length is captured BEFORE ToIndex(requestIndex), so the
    // bounds-check uses the length as it was on entry — even if coercing the index runs user code
    // that grows the (growable shared) buffer. This is why e.g. Atomics.wait(ta, {valueOf grows},
    // value, timeout) throws a RangeError without ever coercing value/timeout.
    private static int ValidateAtomicAccess(JSTypedArray typedArray, JSValue requestIndex)
    {
        var length = typedArray.length;
        var accessIndex = IndexArgument(requestIndex);
        if (accessIndex >= length)
            throw JSEngine.NewRangeError("Atomics access index is out of bounds");

        return accessIndex;
    }

    // RevalidateAtomicAccess after value coercion (which may have run user code that
    // detached or shrank the buffer).
    private static void RevalidateAtomicAccess(JSTypedArray typedArray, int index)
    {
        if (typedArray.buffer.isDetached)
            throw JSEngine.NewTypeError("Atomics operation on a detached ArrayBuffer");

        if (index >= typedArray.length)
            throw JSEngine.NewRangeError("Atomics access index is out of bounds");
    }

    // ToIndex (§7.1.22): this engine's ToNumber (valueOf runs once for an object), then the shared
    // library's range rule (SJL-4.5); an index past int.MaxValue is out of every array's bounds.
    private static int IndexArgument(JSValue value)
    {
        if (value == null || value.IsUndefined)
            return 0;

        if (!IntegerConversions.TryToIndex(value.DoubleValue, out var index) || index > int.MaxValue)
            throw JSEngine.NewRangeError("Invalid atomic access index");

        return (int)index;
    }

    // An integer element's bits, in the low 32 bits of a uint: NumericToRawBytes of a Number, which is
    // ToInt8 ... ToUint32 of it, the shared library's (SJL-4.5). Every Number kind's bits are the low
    // bits of ToUint32's, so the arithmetic below is on those, modulo the element's width.
    private static uint ElementBits(double number) => IntegerConversions.ToUint32(number);

    // The element value a kind reads its low bits as.
    private static double ElementValue(ElementKind kind, uint bits) => kind switch
    {
        ElementKind.Int8 => IntegerConversions.ToInt8(bits),
        ElementKind.Uint8 => IntegerConversions.ToUint8(bits),
        ElementKind.Int16 => IntegerConversions.ToInt16(bits),
        ElementKind.Uint16 => IntegerConversions.ToUint16(bits),
        ElementKind.Int32 => IntegerConversions.ToInt32(bits),
        _ => bits,
    };

    // A BigInt kind's 64 bits: ToBigUint64 of the value, and the BigInt the kind reads them as.
    private static ulong BigElementBits(BigInteger value) => IntegerConversions.ToBigUint64(value);

    private static BigInteger BigElementValue(ElementKind kind, ulong bits)
        => kind == ElementKind.BigInt64 ? new BigInteger(unchecked((long)bits)) : new BigInteger(bits);

    // ── Read-modify-write (add/sub/and/or/xor/exchange) ─────────────────────────

    private static JSValue AtomicReadModifyWrite(in Arguments a, BinaryOp op)
    {
        var typedArray = ValidateIntegerTypedArray(a.GetAt(0), waitable: false, out var kind, write: true);
        var index = ValidateAtomicAccess(typedArray, a.GetAt(1));
        var operand = a.GetAt(2) ?? JSUndefined.Value;

        // AtomicReadModifyWrite works on the element's raw bytes: the operand's bits and the old
        // value's, combined modulo the element's width (SJL-4.5). Nothing passes through a double
        // wider than the element, so an operand of 2**53 or 2**63 wraps as ToInt32 wraps it.
        var v = IsBigIntKind(kind)
            ? BigElementBits(JSBigInt.Coerce(operand).value)
            : ElementBits(IntegerConversions.ToIntegerOrInfinity(operand.DoubleValue));
        RevalidateAtomicAccess(typedArray, index);

        ref var element = ref ElementAt(typedArray, index);
        return ValueOf(kind, typedArray.bytesPerElement switch
        {
            1 => ReadModifyWrite(ref element, op, unchecked((byte)v)),
            2 => ReadModifyWrite(ref Unsafe.As<byte, ushort>(ref element), op, unchecked((ushort)v)),
            4 => ReadModifyWrite(ref Unsafe.As<byte, uint>(ref element), op, unchecked((uint)v)),
            _ => ReadModifyWrite(ref Unsafe.As<byte, ulong>(ref element), op, v),
        });
    }

    // ── The element in memory ───────────────────────────────────────────────────

    // The first byte of an element that RevalidateAtomicAccess has found in bounds. A view's offset is a multiple of its
    // element size, and an array's bytes start at a multiple of 8, so the element is aligned.
    private static ref byte ElementAt(JSTypedArray typedArray, int index)
        => ref typedArray.buffer.buffer.AsSpan(typedArray.byteOffset + index * typedArray.bytesPerElement, typedArray.bytesPerElement)[0];

    // The element's bits, in the low bits of a ulong. The fence keeps the read after every earlier atomic write of this
    // agent, which a volatile read alone does not on every processor.
    private static ulong ReadElement(JSTypedArray typedArray, int index)
    {
        ref var element = ref ElementAt(typedArray, index);
        Interlocked.MemoryBarrier();
        return typedArray.bytesPerElement switch
        {
            1 => Volatile.Read(ref element),
            2 => Volatile.Read(ref Unsafe.As<byte, ushort>(ref element)),
            4 => Volatile.Read(ref Unsafe.As<byte, uint>(ref element)),
            _ => Volatile.Read(ref Unsafe.As<byte, ulong>(ref element)),
        };
    }

    private static void WriteElement(JSTypedArray typedArray, int index, ulong bits)
    {
        ref var element = ref ElementAt(typedArray, index);
        switch (typedArray.bytesPerElement)
        {
            case 1: Interlocked.Exchange(ref element, unchecked((byte)bits)); break;
            case 2: Interlocked.Exchange(ref Unsafe.As<byte, ushort>(ref element), unchecked((ushort)bits)); break;
            case 4: Interlocked.Exchange(ref Unsafe.As<byte, uint>(ref element), unchecked((uint)bits)); break;
            default: Interlocked.Exchange(ref Unsafe.As<byte, ulong>(ref element), bits); break;
        }
    }

    private static JSValue ValueOf(ElementKind kind, ulong bits)
        => IsBigIntKind(kind) ? new JSBigInt(BigElementValue(kind, bits)) : new JSNumber(ElementValue(kind, unchecked((uint)bits)));

    private static ulong ReadModifyWrite<T>(ref T element, BinaryOp op, T operand)
        where T : unmanaged, IBinaryInteger<T>
    {
        if (op == BinaryOp.Exchange)
            return ulong.CreateTruncating(Interlocked.Exchange(ref element, operand));

        var old = element;
        while (true)
        {
            // Modulo the element's width.
            var result = unchecked(op switch
            {
                BinaryOp.Add => old + operand,
                BinaryOp.Sub => old - operand,
                BinaryOp.And => old & operand,
                BinaryOp.Or => old | operand,
                _ => old ^ operand,
            });
            var seen = Interlocked.CompareExchange(ref element, result, old);
            if (seen == old)
                return ulong.CreateTruncating(old);

            old = seen;
        }
    }

    [JSExport("add", Length = 3)]
    public static JSValue Add(in Arguments a) => AtomicReadModifyWrite(in a, BinaryOp.Add);

    [JSExport("sub", Length = 3)]
    public static JSValue Sub(in Arguments a) => AtomicReadModifyWrite(in a, BinaryOp.Sub);

    [JSExport("and", Length = 3)]
    public static JSValue And(in Arguments a) => AtomicReadModifyWrite(in a, BinaryOp.And);

    [JSExport("or", Length = 3)]
    public static JSValue Or(in Arguments a) => AtomicReadModifyWrite(in a, BinaryOp.Or);

    [JSExport("xor", Length = 3)]
    public static JSValue Xor(in Arguments a) => AtomicReadModifyWrite(in a, BinaryOp.Xor);

    [JSExport("exchange", Length = 3)]
    public static JSValue Exchange(in Arguments a) => AtomicReadModifyWrite(in a, BinaryOp.Exchange);

    // ── compareExchange ─────────────────────────────────────────────────────────

    [JSExport("compareExchange", Length = 4)]
    public static JSValue CompareExchange(in Arguments a)
    {
        var typedArray = ValidateIntegerTypedArray(a.GetAt(0), waitable: false, out var kind, write: true);
        var index = ValidateAtomicAccess(typedArray, a.GetAt(1));

        // The raw bytes of the expected value are compared with the element's (SJL-4.5).
        ulong expected, replacement;
        if (IsBigIntKind(kind))
        {
            expected = BigElementBits(JSBigInt.Coerce(a.GetAt(2) ?? JSUndefined.Value).value);
            replacement = BigElementBits(JSBigInt.Coerce(a.GetAt(3) ?? JSUndefined.Value).value);
        }
        else
        {
            expected = ElementBits(IntegerConversions.ToIntegerOrInfinity((a.GetAt(2) ?? JSUndefined.Value).DoubleValue));
            replacement = ElementBits(IntegerConversions.ToIntegerOrInfinity((a.GetAt(3) ?? JSUndefined.Value).DoubleValue));
        }

        RevalidateAtomicAccess(typedArray, index);
        ref var element = ref ElementAt(typedArray, index);
        return ValueOf(kind, unchecked(typedArray.bytesPerElement switch
        {
            1 => Interlocked.CompareExchange(ref element, (byte)replacement, (byte)expected),
            2 => Interlocked.CompareExchange(ref Unsafe.As<byte, ushort>(ref element), (ushort)replacement, (ushort)expected),
            4 => Interlocked.CompareExchange(ref Unsafe.As<byte, uint>(ref element), (uint)replacement, (uint)expected),
            _ => Interlocked.CompareExchange(ref Unsafe.As<byte, ulong>(ref element), replacement, expected),
        }));
    }

    // ── load / store ────────────────────────────────────────────────────────────

    [JSExport("load", Length = 2)]
    public static JSValue Load(in Arguments a)
    {
        var typedArray = ValidateIntegerTypedArray(a.GetAt(0), waitable: false, out var kind);
        var index = ValidateAtomicAccess(typedArray, a.GetAt(1));
        RevalidateAtomicAccess(typedArray, index);
        return ValueOf(kind, ReadElement(typedArray, index));
    }

    [JSExport("store", Length = 3)]
    public static JSValue Store(in Arguments a)
    {
        var typedArray = ValidateIntegerTypedArray(a.GetAt(0), waitable: false, out var kind, write: true);
        var index = ValidateAtomicAccess(typedArray, a.GetAt(1));
        var operand = a.GetAt(2) ?? JSUndefined.Value;

        if (IsBigIntKind(kind))
        {
            // store returns the (untruncated) ToBigInt value, not the stored bytes.
            var v = JSBigInt.Coerce(operand);
            RevalidateAtomicAccess(typedArray, index);
            WriteElement(typedArray, index, BigElementBits(v.value));
            return v;
        }
        else
        {
            // store returns 𝔽(ToIntegerOrInfinity(value)) — the integral Number, even
            // though the element only keeps its low bits.
            // ToIntegerOrInfinity, the shared library's (SJL-4.5), normalizes -0 (and any value in
            // (-1, 0) that truncates to zero) to +0, so the returned Number is never -0
            // (test262 Atomics/store/expected-return-value-negative-zero).
            var integer = IntegerConversions.ToIntegerOrInfinity(operand.DoubleValue);
            RevalidateAtomicAccess(typedArray, index);
            WriteElement(typedArray, index, ElementBits(integer));
            return new JSNumber(integer);
        }
    }

    // ── isLockFree ──────────────────────────────────────────────────────────────

    [JSExport("isLockFree", Length = 1)]
    public static JSValue IsLockFree(in Arguments a)
    {
        var size = IntegerConversions.ToIntegerOrInfinity((a.GetAt(0) ?? JSUndefined.Value).DoubleValue);
        return size is 1 or 2 or 4 or 8 ? BooleanTrue : BooleanFalse;
    }

    // ── wait / notify ───────────────────────────────────────────────────────────

    [JSExport("wait", Length = 4)]
    public static JSValue Wait(in Arguments a)
    {
        var (typedArray, index, expected, timeout) = WaitArguments(in a, "wait");
        var buffer = (SharedArrayBuffer)typedArray.buffer;

        // A host whose only agent this is says so: nothing could notify the wait, so it ends as if its timeout had passed.
        if ((JSEngine.Current as JSContext)?.Options.AtomicsWaitBlocks != true)
            return new JSString(ReadElement(typedArray, index) == expected ? "timed-out" : "not-equal");

        var waiter = (BlockedWaiter)buffer.Waiters.AddIf(
            () => ReadElement(typedArray, index) == expected,
            () => new BlockedWaiter(ByteIndexOf(typedArray, index)));
        if (waiter == null)
            return new JSString("not-equal");

        // A waiter that is off the list by the time its timeout has passed was notified.
        return new JSString(waiter.Wait(timeout) || !buffer.Waiters.Remove(waiter) ? "ok" : "timed-out");
    }

    // Atomics.waitAsync( typedArray, index, value, timeout ): like wait, but never blocks the
    // agent — it returns a result record { async, value }. A value mismatch or a zero timeout
    // settles synchronously (async: false); a matching value with a positive timeout yields a
    // promise (async: true) which resolves to "ok" when notify wakes it, or to "timed-out" once the
    // timeout has passed.
    [JSExport("waitAsync", Length = 4)]
    public static JSValue WaitAsync(in Arguments a)
    {
        var (typedArray, index, expected, timeout) = WaitArguments(in a, "waitAsync");
        var waiters = ((SharedArrayBuffer)typedArray.buffer).Waiters;

        if (timeout == 0)
            return WaitAsyncResult(false, new JSString(ReadElement(typedArray, index) == expected ? "timed-out" : "not-equal"));

        Action<JSValue> resolve = null;
        var promise = new JSPromise((onResolve, _) => resolve = onResolve);
        var waiter = (AsyncWaiter)waiters.AddIf(
            () => ReadElement(typedArray, index) == expected,
            () => new AsyncWaiter(ByteIndexOf(typedArray, index), resolve));
        if (waiter == null)
            return WaitAsyncResult(false, new JSString("not-equal"));

        if (!double.IsPositiveInfinity(timeout))
            waiter.EndAfter(timeout, waiters);
        else if (waiter.OtherAgentMayWake)
            waiter.HoldRun();

        return WaitAsyncResult(true, promise);
    }

    // The steps wait and waitAsync share, up to the critical section: the element's address, the bits it is expected to have,
    // and the timeout in milliseconds, which is never negative.
    private static (JSTypedArray TypedArray, int Index, ulong Expected, double Timeout) WaitArguments(in Arguments a, string method)
    {
        var typedArray = ValidateIntegerTypedArray(a.GetAt(0), waitable: true, out var kind);
        if (!typedArray.buffer.isShared)
            throw JSEngine.NewTypeError($"Atomics.{method} requires a SharedArrayBuffer");

        var index = ValidateAtomicAccess(typedArray, a.GetAt(1));
        var value = a.GetAt(2) ?? JSUndefined.Value;
        var expected = kind == ElementKind.BigInt64
            ? BigElementBits(JSBigInt.Coerce(value).value)
            : ElementBits(value.DoubleValue);

        // q = ToNumber(timeout); a NaN timeout means +∞, otherwise it is clamped to ≥ 0.
        var q = (a.GetAt(3) ?? JSUndefined.Value).DoubleValue;
        RevalidateAtomicAccess(typedArray, index);
        return (typedArray, index, expected, double.IsNaN(q) ? double.PositiveInfinity : Math.Max(q, 0));
    }

    private static long ByteIndexOf(JSTypedArray typedArray, int index)
        => typedArray.ByteOffset + (long)index * typedArray.bytesPerElement;

    // The { async, value } result record returned by Atomics.waitAsync.
    private static JSObject WaitAsyncResult(bool async, JSValue value)
    {
        var result = new JSObject();
        result.FastAddValue(KeyStrings.GetOrCreate("async"), async ? BooleanTrue : BooleanFalse, JSPropertyAttributes.EnumerableConfigurableValue);
        result.FastAddValue(KeyStrings.GetOrCreate("value"), value, JSPropertyAttributes.EnumerableConfigurableValue);
        return result;
    }

    [JSExport("notify", Length = 3)]
    public static JSValue Notify(in Arguments a)
    {
        var typedArray = ValidateIntegerTypedArray(a.GetAt(0), waitable: true, out _);
        // The address is the one the view had before the count is converted, which can detach or resize.
        var byteIndex = ByteIndexOf(typedArray, ValidateAtomicAccess(typedArray, a.GetAt(1)));
        var countValue = a.GetAt(2) ?? JSUndefined.Value;
        var count = countValue.IsUndefined
            ? double.PositiveInfinity
            : Math.Max(IntegerConversions.ToIntegerOrInfinity(countValue.DoubleValue), 0);

        if (typedArray.buffer is not SharedArrayBuffer { Waiters: var waiters })
            return new JSNumber(0);

        var woken = waiters.RemoveFirst(byteIndex, count);
        foreach (var waiter in woken)
            waiter.Wake();

        return new JSNumber(woken.Count);
    }

    /// <summary>
    /// <c>Atomics.pause( [ N ] )</c> — a micro-architectural hint that the
    /// current code is in a spin-wait loop. We have nothing to signal, so this
    /// is a no-op that validates its optional argument and returns undefined.
    /// Per sec-atomics.pause: if N is neither undefined nor an integral Number,
    /// throw a TypeError.
    /// </summary>
    [JSExport("pause", Length = 0)]
    public static JSValue Pause(in Arguments a)
    {
        var n = a.GetAt(0);
        if (!n.IsUndefined)
        {
            if (!n.IsNumber)
                throw JSEngine.NewTypeError("Atomics.pause argument must be an integral Number");

            var value = n.DoubleValue;
            if (double.IsNaN(value) || double.IsInfinity(value) || Math.Floor(value) != value)
                throw JSEngine.NewTypeError("Atomics.pause argument must be an integral Number");
        }

        return JSUndefined.Value;
    }
}
