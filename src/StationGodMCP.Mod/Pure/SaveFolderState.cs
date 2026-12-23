#nullable enable

namespace StationGodMCP.Pure;

/// <summary>
/// Which save folder the world is known to have (SaveFolders holds the game's side): the folder of the save a load was
/// given, or the one a save created. A clear-all while a load runs is part of that load and keeps the folder; any other
/// one (back to the menu, a new world) forgets it.
/// </summary>
internal sealed class SaveFolderState
{
    private bool _loading;

    internal string? Folder { get; private set; }

    /// <summary>"loaded save", "new save" or "none".</summary>
    internal string How { get; private set; } = "none";

    internal void Loaded(string? folder)
    {
        Folder = folder;
        How = "loaded save";
        _loading = true;
    }

    internal void Created(string folder)
    {
        Folder = folder;
        How = "new save";
    }

    /// <summary>
    /// The game is leaving for the menu, also from a load that was cancelled or failed: the clear-all that follows is no
    /// longer part of a load. The folder itself stays until then.
    /// </summary>
    internal void Left() => _loading = false;

    internal void Cleared()
    {
        if (!_loading)
        {
            Folder = null;
            How = "none";
        }
    }

    /// <summary>The world runs: its load is over.</summary>
    internal void Running() => _loading = false;
}
