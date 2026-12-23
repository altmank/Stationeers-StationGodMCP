#nullable enable

using System;

namespace StationGodMCP.Pure;

/// <summary>Log lines that hold a decimal, written with a point whatever the computer's culture.</summary>
internal static class LogText
{
    /// <summary>A step of work over frames ran longer than its limit; passed: how many more did since the last line.</summary>
    internal static string WorkStep(string body, double ms, double limitMs, int passed) =>
        FormattableString.Invariant($"A work step took {ms:F2} ms ({body}), over {limitMs} ms") +
        (passed > 0 ? $"; {passed} more since the last" : string.Empty) + ".";

    /// <summary>A setting whose value is not used, and what is used instead.</summary>
    internal static string Ignored(string section, string key, double value, double used, string unit = "") =>
        FormattableString.Invariant($"Ignoring invalid [{section}] {key} {value}; using {used}{unit}.");
}
