#nullable enable

using BepInEx.Configuration;
using StationGodMCP.Pure;
using StationGodMCP.Pure.Verbs;

namespace StationGodMCP.Api.Shared.Game;

/// <summary>
/// [Agents]: whether agents may press things as a player does. Off until the host switches it on; the game the agent is
/// connected to decides, and only the host presses. A change in the file counts from the next start of the game.
/// </summary>
internal static class PressSettings
{
    private static ConfigEntry<bool>? _press;

    internal static void Load(ConfigFile configuration) =>
        _press = configuration.Bind(PressSwitch.Section, PressSwitch.Name, false,
            "Lets agents press switches and buttons on things in your world, as you do with the mouse. Off: they cannot " +
            "press anything by hand. Only the host's setting counts. Restart the game to apply.");

    /// <summary>The refusal of a press while the setting is off; null when it is on.</summary>
    internal static VerbError? Refused() => PressSwitch.Check(_press is { Value: true });
}
