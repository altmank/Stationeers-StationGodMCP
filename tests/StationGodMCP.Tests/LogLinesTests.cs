#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using StationGodMCP.Pure;
using StationGodMCP.Tests.CatalogueChecks;
using Xunit;

namespace StationGodMCP.Tests;

/// <summary>
/// The mod's log lines, read from its source: they go through StationGod's BepInEx log source (Unity's own log never
/// reaches BepInEx's LogOutput.log), write decimals with a point on every computer, and name an object as Prefab#Id.
/// </summary>
public sealed class LogLinesTests
{
    /// <summary>One exception: errors are also written to Unity's log, the only one the game's console shows.</summary>
    [Fact]
    public void OnlyErrorsForTheGamesConsoleGoThroughUnitysLog()
    {
        List<string> unity = ModSource.Instance.Files.SelectMany(file => file.Root.DescendantNodes()
                .OfType<InvocationExpressionSyntax>().Select(call => call.Expression.ToString())
                .Where(called => called.Contains("Debug.Log") || called.Contains("unityLogger"))
                .Select(called => $"{file.Path}: {called}")).ToList();

        Assert.Equal(new[] { "StationGodMod.cs: Debug.LogError" }, unity);
    }

    [Fact]
    public void ALoggedDecimalIsWrittenWithoutTheComputersCulture()
    {
        Assert.Empty(Logged().Where(hole => hole.Hole.FormatClause is { } format &&
                format.FormatStringToken.ValueText.Length > 1 && "FN".Contains(format.FormatStringToken.ValueText[0]) &&
                format.FormatStringToken.ValueText[1] != '0' &&
                !hole.Hole.Ancestors().OfType<InvocationExpressionSyntax>()
                    .Any(call => call.Expression.ToString().EndsWith("Invariant", StringComparison.Ordinal)))
            .Select(hole => hole.Where));
    }

    [Fact]
    public void AnObjectIsNamedByItsPrefabAndId()
    {
        List<string> bare = new List<string>();
        foreach ((string where, InterpolationSyntax hole) in Logged())
        {
            string text = hole.Expression.ToString();
            if (!text.EndsWith(".ReferenceId", StringComparison.Ordinal) && !text.EndsWith(".OldId", StringComparison.Ordinal))
            {
                continue;
            }

            SyntaxList<InterpolatedStringContentSyntax> parts = ((InterpolatedStringExpressionSyntax)hole.Parent!).Contents;
            int at = parts.IndexOf(hole);
            if (at < 2 || parts[at - 1].ToString() != "#" || !parts[at - 2].ToString().EndsWith("PrefabName}", StringComparison.Ordinal))
            {
                bare.Add(where);
            }
        }

        Assert.Empty(bare);
    }

    [Fact]
    public void DecimalsKeepTheirPointOnAGermanComputer()
    {
        CultureInfo before = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("de-DE");
        try
        {
            Assert.Equal("A work step took 12.34 ms (lint), over 1.5 ms; 2 more since the last.",
                LogText.WorkStep("lint", 12.341, 1.5, 2));
            Assert.Equal("Ignoring invalid [Performance] RequestBudgetMs -0.5; using 4.5 ms.",
                LogText.Ignored("Performance", "RequestBudgetMs", -0.5, 4.5, " ms"));
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
        }
    }

    // Every value written into a line by StationGodMod.Log, LogWarning or LogError.
    private static IEnumerable<(string Where, InterpolationSyntax Hole)> Logged() =>
        from file in ModSource.Instance.Files
        from call in file.Root.DescendantNodes().OfType<InvocationExpressionSyntax>()
        where call.Expression.ToString().Split('.').Last() is "Log" or "LogWarning" or "LogError"
        from hole in call.ArgumentList.DescendantNodes().OfType<InterpolationSyntax>()
        select ($"{file.Path}: {hole}", hole);
}
