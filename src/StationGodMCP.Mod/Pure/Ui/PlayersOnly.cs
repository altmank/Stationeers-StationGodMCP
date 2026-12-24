#nullable enable

using System;
using System.Collections.Generic;
using System.Reflection;

namespace StationGodMCP.Pure.Ui;

/// <summary>
/// What is a player's to do and refused to an agent, with no setting, no cheats and no allow that opens it: publish to
/// the Workshop, unsubscribe, delete a mod. A button is known by the code it runs, by the names of the methods wired to
/// it, and by the words on it and on what holds it; one of them is enough. Text is read in the game's language, so the
/// words are the second net and the code the first. A console command a mod adds is known by the code it is registered
/// with. What cannot be read is not found: this is a net, not a proof.
/// </summary>
internal static class PlayersOnly
{
    internal const string Code = "players_only";

    /// <summary>The game's own roads (0.2.6437), Type.Method; GameCallsTests looks each up in the game.</summary>
    internal static readonly HashSet<string> Roads = new HashSet<string>(StringComparer.Ordinal)
    {
        "SteamTransport.Workshop_PublishItemAsync", "SteamTransport.Workshop_UnsubscribeAsync",
        "SteamTransport.Workshop_DeleteItemAsync", "WorkshopMenu.PublishMod", "WorkshopMenu.UnsubscribeButton",
        "XmlSaveLoad.PublishSaveToWorkshopTask", "InstructionData.PublishToWorkshop", "InstructionData.DeleteWorkshopItem",
        "ScriptHelpWindow.PublishWorkshopItem", "ScriptHelpWindow.DeleteWorkshopItem", "SaveItem.PublishToWorkshopTask",
        "WorkshopSaveItem.UnsubscribeTask", "ImGuiTerrainUtilityWindow.PublishTask"
    };

    // Steam's own calls (Facepunch.Steamworks as the game has it, Steamworks.NET as a mod may bring it), and LaunchPad's.
    private static readonly HashSet<string> SteamDeeds = new HashSet<string>(StringComparer.Ordinal)
    {
        "Editor.SubmitAsync", "Item.Unsubscribe", "SteamUGC.DeleteFileAsync", "SteamUGC.CreateItem",
        "SteamUGC.SubmitItemUpdate", "SteamUGC.UnsubscribeItem", "SteamUGC.DeleteItem", "Steam.Unsubscribe"
    };

    // The Workshop menu's right button, which publishes, updates or unsubscribes as the mod chosen there wants.
    private const string WorkshopButton = "SelectedModButtonRight";

    private static readonly HashSet<string> Held = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "publish", "republish", "unsubscribe", "uninstall"
    };

    private static readonly HashSet<string> Removes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "delete", "remove"
    };

    private static readonly HashSet<string> Mods = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "mod", "mods" };

    private const string GameCode = "Assembly-CSharp";

    // Code that is not a mod's or the game's own is not looked into: it is large and calls none of the deeds.
    private static readonly string[] Libraries =
    {
        "mscorlib", "netstandard", "System", "Mono.", "Unity", "UniTask", "Newtonsoft", "0Harmony", "BepInEx", "Facepunch",
        "DOTween"
    };

    /// <summary>wired: the methods a click runs. names: the button's label, text key, object name and fields.</summary>
    internal static bool Applies(IReadOnlyList<MethodBase> wired, IReadOnlyList<string> names)
    {
        foreach (string name in names)
        {
            if (name == WorkshopButton || Says(name))
            {
                return true;
            }
        }

        foreach (MethodBase method in wired)
        {
            // An anonymous method carries the name of the one it stands in: <PublishToWorkshop>b__0.
            if (Says(method.Name))
            {
                return true;
            }
        }

        return ButtonDeeds.Of(wired, IsDeed, IsOwnCode, true) != null;
    }

    /// <summary>
    /// Whether a console command does it, by the code it is registered with: its own class's methods, and those handed to
    /// it (the game's BasicCommand holds one), also in a table. The game's own commands do none of it (0.2.6437) and hold
    /// no method of another's.
    /// </summary>
    /// <param name="command">The command as the game keeps it.</param>
    /// <param name="key">What it is called by.</param>
    internal static bool Command(object command, string key)
    {
        List<MethodBase> registered = new List<MethodBase>();
        RegisteredMethods.Add(command, IsModCode, registered);
        return registered.Count > 0 && Runs(registered, key);
    }

    /// <summary>Whether a command with this name that runs these methods, all of mods, does it.</summary>
    internal static bool Runs(IReadOnlyList<MethodBase> registered, string key)
    {
        if (Says(key))
        {
            return true;
        }

        foreach (MethodBase method in registered)
        {
            if (!method.IsSpecialName && Says(method.Name))
            {
                return true;
            }
        }

        return ButtonDeeds.Of(registered, IsDeed, IsModCode, true, ButtonDeeds.CommandDepth) != null;
    }

    internal static string Refusal(string what) =>
        $"{what} publishes to the Workshop, unsubscribes or deletes a mod. Nothing was done, and nothing opens that to an " +
        "agent: tell the user, who does it by hand.";

    private static bool Says(string name) =>
        Words.Any(name, Held) || (Words.Any(name, Removes) && Words.Any(name, Mods));

    private static bool IsDeed(MethodBase method)
    {
        string name = method.DeclaringType?.Name + "." + method.Name;
        return Roads.Contains(name) || SteamDeeds.Contains(name);
    }

    private static bool IsModCode(MethodBase method) => IsModCode(method.Module.Assembly);

    private static bool IsModCode(Assembly code) => IsOwnCode(code) && code.GetName().Name != GameCode;

    private static bool IsOwnCode(MethodBase method) => IsOwnCode(method.Module.Assembly);

    private static bool IsOwnCode(Assembly assembly)
    {
        string code = assembly.GetName().Name;
        foreach (string library in Libraries)
        {
            if (code.StartsWith(library, StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }
}
