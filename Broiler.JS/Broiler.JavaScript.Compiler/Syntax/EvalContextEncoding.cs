using System;
using System.Collections.Generic;
using Broiler.ECMAScript.Syntax;

namespace Broiler.JavaScript.Compiler;

/// <summary>
/// The constants a compiled direct eval passes for its eval code's request (milestone SJL-15.5, commit 1; rows DE3 and
/// FF6): the caller's records, the declarative Environment Records between the call and its VariableEnvironment
/// (<see cref="InheritedContext.CallerScopes"/>), as an array of strings, and the four inherited flags as one integer;
/// and their decoding into the library's <see cref="InheritedContext"/>.
/// </summary>
/// <remarks>
/// <para>
/// <b>The records.</b> Null is "no caller's records" (the request does not describe the caller); an empty array is the
/// empty list, an indirect eval's. Each element is one record: <c>c:</c> for a <c>Catch</c> clause's record or
/// <c>b:</c> for any other, then every name it binds, joined by commas (no IdentifierName holds a comma), in the order
/// the model gives them.
/// </para>
/// <para>
/// <b>The flags.</b> Bit 4 (<see cref="Described"/>) says the caller's model described the call, and bits 0 to 3 are
/// <see cref="InheritedContext.InFunction"/>, <see cref="InheritedContext.InMethod"/>,
/// <see cref="InheritedContext.InDerivedConstructor"/> and <see cref="InheritedContext.InClassFieldInitializer"/>; so a
/// call at a script's top level is 16, not 0. A value with bit 4 clear is "not described": the request then takes the
/// flags the compiled call passes as before, as code compiled against the older <c>DirectEvalSupport.Execute</c>
/// overloads passes them. The engine holds both around the eval code's compile alone
/// (<c>JSContext.CompileDirectEvalCodeAt</c>), and an indirect eval's code is held at <see cref="TopLevel"/> with the
/// empty list (<c>JSContext.EvaluateIndirectEvalCode</c>, which writes the same value).
/// </para>
/// </remarks>
internal static class EvalContextEncoding
{
    internal const int InFunction = 1;
    internal const int InMethod = 2;
    internal const int InDerivedConstructor = 4;
    internal const int InClassFieldInitializer = 8;
    internal const int Described = 16;

    /// <summary>The context of code at a script's or a module's top level, and of an indirect eval's code: described, every flag false.</summary>
    internal const int TopLevel = Described;

    private const string CatchRecord = "c:";
    private const string OtherRecord = "b:";

    /// <summary>Whether <paramref name="inheritedContext"/> was described by the caller's model.</summary>
    internal static bool IsDescribed(int inheritedContext) => (inheritedContext & Described) != 0;

    /// <summary>The described value of the four flags.</summary>
    internal static int Encode(bool inFunction, bool inMethod, bool inDerivedConstructor, bool inClassFieldInitializer)
        => Described
            | (inFunction ? InFunction : 0)
            | (inMethod ? InMethod : 0)
            | (inDerivedConstructor ? InDerivedConstructor : 0)
            | (inClassFieldInitializer ? InClassFieldInitializer : 0);

    /// <summary>The records as the compiled call passes them; null for null.</summary>
    internal static string[] EncodeScopes(IReadOnlyList<CallerScope> scopes)
    {
        if (scopes == null)
            return null;

        var encoded = new string[scopes.Count];
        for (var i = 0; i < encoded.Length; i++)
        {
            var scope = scopes[i];
            encoded[i] = (scope.IsCatch ? CatchRecord : OtherRecord) + string.Join(",", scope.Names);
        }

        return encoded;
    }

    /// <summary>The library's records for <paramref name="encoded"/>; null for null.</summary>
    /// <exception cref="ArgumentException">An element is not a record as <see cref="EncodeScopes"/> writes one.</exception>
    internal static IReadOnlyList<CallerScope> DecodeScopes(string[] encoded)
    {
        if (encoded == null)
            return null;

        var scopes = new CallerScope[encoded.Length];
        for (var i = 0; i < scopes.Length; i++)
        {
            var record = encoded[i];
            if (record == null || record.Length < CatchRecord.Length
                || !(record.StartsWith(CatchRecord, StringComparison.Ordinal) || record.StartsWith(OtherRecord, StringComparison.Ordinal)))
                throw new ArgumentException("A caller's record is written as 'c:' or 'b:' and its names.", nameof(encoded));

            var names = record.Length == CatchRecord.Length
                ? Array.Empty<string>()
                : record.Substring(CatchRecord.Length).Split(',');
            scopes[i] = new CallerScope
            {
                Names = names,
                IsCatch = record.StartsWith(CatchRecord, StringComparison.Ordinal),
            };
        }

        return scopes;
    }

    /// <summary>
    /// Eval code's inherited context: the flags of <paramref name="inheritedContext"/> when it is described, otherwise the
    /// four flags given, with the visible private names and the caller's records.
    /// </summary>
    internal static InheritedContext Decode(int inheritedContext, bool inFunction, bool inMethod, bool inDerivedConstructor, bool inClassFieldInitializer, IReadOnlyList<string> visiblePrivateNames, string[] callerScopes)
    {
        if (IsDescribed(inheritedContext))
        {
            inFunction = (inheritedContext & InFunction) != 0;
            inMethod = (inheritedContext & InMethod) != 0;
            inDerivedConstructor = (inheritedContext & InDerivedConstructor) != 0;
            inClassFieldInitializer = (inheritedContext & InClassFieldInitializer) != 0;
        }

        return new InheritedContext
        {
            InFunction = inFunction,
            InMethod = inMethod,
            InDerivedConstructor = inDerivedConstructor,
            InClassFieldInitializer = inClassFieldInitializer,
            VisiblePrivateNames = visiblePrivateNames,
            CallerScopes = DecodeScopes(callerScopes),
        };
    }
}
