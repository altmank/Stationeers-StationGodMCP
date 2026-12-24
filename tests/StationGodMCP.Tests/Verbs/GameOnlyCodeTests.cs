#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using StationGodMCP.Pure.Verbs;
using StationGodMCP.Tests.CatalogueChecks;
using Xunit;

namespace StationGodMCP.Tests.Verbs;

/// <summary>Checks on the source of what only runs in the game.</summary>
public sealed class GameOnlyCodeTests
{
    private static string Mod => Path.Combine(CatalogueFiles.RepositoryRoot(), "src", "StationGodMCP.Mod");

    // The sidecar sends confirm: false for a report to every what that takes confirm. A handler that does not read it
    // would act on it.
    [Fact]
    public void EveryHandlerOfAWhatThatTakesConfirmReadsIt()
    {
        List<string> handlers = Directory.EnumerateFiles(Mod, "*.cs", SearchOption.AllDirectories)
            .Where(file => !file.Contains(Path.DirectorySeparatorChar + "Generated" + Path.DirectorySeparatorChar))
            .Select(File.ReadAllText).Where(text => Regex.IsMatch(text, @"\.Report\b")).ToList();

        Assert.Empty(VerbSurface.Verbs.SelectMany(verb => verb.Whats).Where(what => what.Takes("confirm"))
            .Select(what => string.Concat(what.Key.Split('.', '_').Select(word => char.ToUpperInvariant(word[0]) + word[1..])) + "Options")
            .Where(options => !handlers.Any(text => Regex.IsMatch(text, $@"\b{options}\b"))));
    }

    // Unity refuses an instanced draw without graphics, every frame while a ghost stands.
    [Fact]
    public void NothingIsDrawnWithoutGraphicsAndNothingInstancedWithoutInstancing()
    {
        string source = File.ReadAllText(Path.Combine(Mod, "Api", "Shared", "Game", "Highlights.cs"));
        int flush = source.IndexOf("internal void Flush(", StringComparison.Ordinal);
        int draw = source.IndexOf("Graphics.DrawMesh", flush, StringComparison.Ordinal);
        string before = source[flush..draw];

        Assert.Matches(@"graphicsDeviceType == GraphicsDeviceType\.Null\)\s*\{\s*return;", before);
        Assert.Contains("instanced &= SystemInfo.supportsInstancing;", before);
    }
}
