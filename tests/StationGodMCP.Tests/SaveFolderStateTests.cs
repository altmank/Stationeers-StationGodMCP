#nullable enable

using StationGodMCP.Pure;
using Xunit;

namespace StationGodMCP.Tests;

/// <summary>The recorded save folder over a load, a cancelled or failed load, and a new world after it.</summary>
public sealed class SaveFolderStateTests
{
    [Fact]
    public void ANewWorldAfterACancelledLoadDoesNotKeepThatSavesFolder()
    {
        SaveFolderState state = new SaveFolderState();
        state.Loaded("saves/A");

        // The load is cancelled: the game leaves for the menu and clears, then a new world clears again and runs.
        state.Left();
        state.Cleared();
        state.Cleared();
        state.Running();

        Assert.Null(state.Folder);
        Assert.Equal("none", state.How);
    }

    [Fact]
    public void TheClearInsideALoadKeepsItsFolder()
    {
        SaveFolderState state = new SaveFolderState();
        state.Loaded("saves/A");
        state.Cleared();
        state.Running();

        Assert.Equal("saves/A", state.Folder);
        Assert.Equal("loaded save", state.How);
    }

    [Fact]
    public void ALoadStartedWhileTheLastWorldIsLeftKeepsItsFolder()
    {
        SaveFolderState state = new SaveFolderState();
        state.Loaded("saves/A");
        state.Running();
        state.Left();
        state.Loaded("saves/B");
        state.Cleared();
        state.Running();

        Assert.Equal("saves/B", state.Folder);
    }
}
