using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Function;

/// <summary>An object whose constructor reads its new target's <c>prototype</c> itself, among the steps where it belongs.</summary>
internal interface IReadsNewTargetPrototype
{
    /// <summary>
    /// Gives the value read, once, to the [[Construct]] that sets the object's prototype, so that a getter runs once; null
    /// where the constructor read none.
    /// </summary>
    JSValue TakeNewTargetPrototype();
}

/// <summary>
/// The new target of the native constructor that runs, taken before a conversion of its arguments runs a script's code, on whose
/// entry the engine forgets the construction in progress.
/// </summary>
internal readonly struct NewTargetPrototypeRead(JSValue newTarget)
{
    internal static NewTargetPrototypeRead Capture()
        => new((JSEngine.Current as IJSExecutionContext)?.CurrentNewTarget);

    /// <summary>Get(newTarget, "prototype"), or null where there is no new target.</summary>
    internal JSValue Read() => newTarget is JSObject ? newTarget[KeyStrings.prototype] : null;
}
