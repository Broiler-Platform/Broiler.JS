using System.Collections.Generic;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Engine;

/// <summary>
/// The table of the variables a direct eval introduces in the body of a function whose body has a variable environment of its
/// own (ECMA-262 10.2.11, step 28: a sloppy function with parameter expressions). It takes the place of the frame's table,
/// which then holds what an eval in the parameter list introduced, when the body begins.
/// </summary>
internal sealed class BodyEvalBindings(Dictionary<uint, JSVariable> parameterBindings, int bodyStart) : Dictionary<uint, JSVariable>
{
    /// <summary>The table of the parameter list, the next environment outward; null where nothing has used it.</summary>
    private Dictionary<uint, JSVariable> ParameterBindings { get; } = parameterBindings;

    /// <summary>Where the body begins in the source: code before it is in the parameter list, outside this environment.</summary>
    private int BodyStart { get; } = bodyStart;

    /// <summary>The table outside <paramref name="bindings"/> in the same frame, or null.</summary>
    internal static Dictionary<uint, JSVariable> OuterOf(Dictionary<uint, JSVariable> bindings)
        => (bindings as BodyEvalBindings)?.ParameterBindings;

    /// <summary>Whether code at <paramref name="position"/> of a frame's source is inside the environment <paramref name="bindings"/> is the table of.</summary>
    internal static bool IsVisibleFrom(Dictionary<uint, JSVariable> bindings, int position)
        => bindings is not BodyEvalBindings body || position >= body.BodyStart;

    /// <summary>
    /// The variable a direct eval introduced under <paramref name="name"/> in a frame's tables, as code at
    /// <paramref name="position"/> of the frame's source sees them. An eval shadow no eval has initialized introduces nothing:
    /// it stands for the binding outside it.
    /// </summary>
    internal static bool TryGetIntroduced(Dictionary<uint, JSVariable> bindings, in KeyString name, out JSVariable variable, int position = int.MaxValue)
    {
        for (var current = bindings; current != null; current = OuterOf(current))
        {
            if (IsVisibleFrom(current, position)
                && current.TryGetValue(name.Key, out variable)
                && variable is not EvalShadowVariable { IsInitialized: false })
            {
                return true;
            }
        }

        variable = null;
        return false;
    }

    /// <summary>
    /// Deletes <paramref name="variable"/> from the one of a frame's tables that holds it; false where none does. A shadow
    /// stays in its table, uninitialised and so looked through: it is what the function's own code was compiled against, and
    /// where a later declaration of the name must go.
    /// </summary>
    internal static bool TryDelete(Dictionary<uint, JSVariable> bindings, in KeyString name, JSVariable variable)
    {
        for (var current = bindings; current != null; current = OuterOf(current))
        {
            if (!current.TryGetValue(name.Key, out var held) || !ReferenceEquals(held, variable))
                continue;

            if (variable is not EvalShadowVariable)
                current.Remove(name.Key);

            return true;
        }

        return false;
    }
}
