#nullable enable

using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using StationGodMCP.Pure;
using StationGodMCP.Pure.RemoteView;
using Xunit;

namespace StationGodMCP.Tests;

/// <summary>A ghost file that could not be read whole is put aside before the board is written over it.</summary>
public sealed class GhostBoardFileTests : IDisposable
{
    private const string Good =
        "{\"id\": 1, \"prefab_hash\": 5, \"position\": [0, 0, 0], \"euler\": [0, 0, 0], \"tint\": [1, 1, 1, 1]}";

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "sg-ghosts-" + Guid.NewGuid().ToString("N"));
    private readonly string _path;
    private readonly GhostBoardFile _file = new GhostBoardFile();

    public GhostBoardFileTests()
    {
        Directory.CreateDirectory(_folder);
        _path = Path.Combine(_folder, "stationgod-ghosts.json");
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AnUnreadableFileIsKeptWhenTheBoardIsWritten(bool ghostStillPlaced)
    {
        string old = "{\"ghosts\": [" + Good + ",]";
        File.WriteAllText(_path, old);
        Assert.ThrowsAny<JsonException>(() => _file.Read(_path, out _));

        string? kept = _file.Write(_path, ghostStillPlaced ? OneGhost() : new GhostBoard());

        Assert.NotNull(kept);
        Assert.Equal(old, File.ReadAllText(kept!));
        Assert.Equal(ghostStillPlaced, File.Exists(_path));
    }

    [Theory]
    [InlineData("{\"ghosts\": [" + Good + ", {\"id\": 2}]}")]
    [InlineData("{\"ghosts\": {\"1\": " + Good + "}}")]
    public void AFileReadOnlyInPartIsKept(string old)
    {
        File.WriteAllText(_path, old);
        GhostBoard board = _file.Read(_path, out _);
        board.Add(Ghost(9), out _);

        _file.Write(_path, board);

        Assert.Contains(Directory.GetFiles(_folder), file => File.ReadAllText(file) == old);
    }

    [Fact]
    public void ACopyIsMadeOncePerBadReadAndNeverOverAnother()
    {
        foreach (string old in new[] { "first", "second" })
        {
            File.WriteAllText(_path, old);
            Assert.ThrowsAny<JsonException>(() => _file.Read(_path, out _));
            _file.Write(_path, OneGhost());
            Assert.Null(_file.Write(_path, OneGhost()));
        }

        string[] texts = Directory.GetFiles(_folder).Select(File.ReadAllText).ToArray();
        Assert.Contains("first", texts);
        Assert.Contains("second", texts);
        Assert.Equal(3, texts.Length);
    }

    [Fact]
    public void AFileThatReadWholeIsWrittenOverWithNoCopy()
    {
        File.WriteAllText(_path, "{\"ghosts\": [" + Good + "]}");
        GhostBoard board = _file.Read(_path, out int skipped);
        board.Add(Ghost(9), out _);

        Assert.Equal(0, skipped);
        Assert.Null(_file.Write(_path, board));
        Assert.Equal(_path, Assert.Single(Directory.GetFiles(_folder)));
        Assert.Equal(2, new GhostBoardFile().Read(_path, out _).Count);

        _file.Write(_path, new GhostBoard());
        Assert.Empty(Directory.GetFiles(_folder));
    }

    private static GhostBoard OneGhost()
    {
        GhostBoard board = new GhostBoard();
        board.Add(Ghost(9), out _);
        return board;
    }

    private static BoardGhost Ghost(int x) => new BoardGhost(0, 5, "StructurePump", 0, new Vec3(x, 0, 0),
        new Vec3(0, 0, 0), new Rgba(0.2f, 0.9f, 1f, 0.4f), GhostSource.Player, "host", null, 1);
}
