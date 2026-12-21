using System;
using System.Collections.Generic;

namespace Broiler.JavaScript.Runtime;

/// <summary>
/// A spread argument, <c>...value</c>, of a call. Constructing one iterates the value (ECMA-262 13.3.8.1), so that the
/// iteration runs where the spread stands: before a later argument is evaluated, or a generator suspends in one.
/// </summary>
public class JSSpreadValue : JSValue
{
    public JSSpreadValue(JSValue value) : base(null)
    {
        Value = value;

        var enumerator = value.GetIterableEnumerator();
        while (enumerator.MoveNext(out var item))
            Items.Add(item);
    }

    /// <summary>The values the iteration gave.</summary>
    internal List<JSValue> Items { get; } = [];

    public override int Length { get => Value.Length; set { } }

    public override JSValue this[uint key] { 
        get => Value[key]; 
        set => Value[key] = value; 
    }


    public override bool BooleanValue => throw new NotImplementedException();

    public JSValue Value { get; }

    public override bool Equals(JSValue value) => throw new NotImplementedException();

    public override JSValue InvokeFunction(in Arguments a) => throw new NotImplementedException();

    public override bool StrictEquals(JSValue value) => throw new NotImplementedException();

    public override JSValue TypeOf() => throw new NotImplementedException();

    internal override PropertyKey ToKey(bool create = true) => throw new NotImplementedException();
}
