#nullable enable

using System.Collections.Generic;
using StationGodMCP.Pure.Verbs;

namespace StationGodMCP.Pure;

/// <summary>The host's setting that lets agents press things as a player does, and the refusal while it is off.</summary>
internal static class PressSwitch
{
    internal const string Section = "Agents";
    internal const string Name = "Agents may press switches and click windows";
    internal const string Code = "presses_off";

    internal static VerbError? Check(bool on) => on
        ? null
        : new VerbError(Code,
            $"The setting \"{Name}\" is off, so nothing was pressed. The host switches it on in StationGod's settings, " +
            $"under {Section}; ask the user. Looking (inspect) works without it.");
}

/// <summary>What a thing is to a press: the kinds whose switch arms something or lets gas out.</summary>
internal enum RiskyThing
{
    None,

    /// <summary>Grenade, dynamite, flare: switched on, it burns.</summary>
    Fuse,

    /// <summary>An explosive charge: Activate starts its countdown.</summary>
    Charge,

    /// <summary>A remote detonator: Activate sets off every charge linked to it.</summary>
    Detonator,

    /// <summary>A gas canister: open, it empties into the air.</summary>
    Canister,

    /// <summary>A portable tank: Button2 raises the pressure it lets out up to (its lid, Open, lets nothing out).</summary>
    Tank,

    /// <summary>A helmet or mask on a player's head: open, the suit's air is gone.</summary>
    WornHelmet
}

/// <summary>A press that arms something or lets gas out needs allow: ["danger"]; switching it off again does not.</summary>
internal static class RiskyPress
{
    internal const string Guard = "danger";
    internal const string Code = "press_dangerous";

    /// <param name="action">The interactable's action (InteractableType) by name.</param>
    /// <param name="wanted">The state asked for; null is what a click does.</param>
    internal static VerbError? Check(RiskyThing thing, string action, int state, int? wanted,
        IReadOnlyList<string>? allow, string name)
    {
        string? does = Does(thing, action);
        bool switchesOff = thing is not (RiskyThing.Detonator or RiskyThing.Tank) && (wanted ?? (state == 0 ? 1 : 0)) == 0;
        return does == null || switchesOff || Allow.Lifts(allow, Guard)
            ? null
            : new VerbError(Code, $"This press {does} ({name}). Nothing was pressed; ask the user, then pass " +
                                  $"allow: [\"{Guard}\"].");
    }

    private static string? Does(RiskyThing thing, string action) => (thing, action) switch
    {
        (RiskyThing.Fuse, "OnOff") => "lights it",
        (RiskyThing.Charge, "Activate") => "arms the charge",
        (RiskyThing.Detonator, "Activate") => "sets off every charge linked to it",
        (RiskyThing.Canister, "Open") => "lets the canister's gas out",
        (RiskyThing.Tank, "Button2") => "lets more of the tank's gas out",
        (RiskyThing.WornHelmet, "Open") => "opens a helmet a player wears",
        _ => null
    };
}
