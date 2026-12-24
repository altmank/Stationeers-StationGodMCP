#nullable enable

using System.Collections.Generic;
using Assets.Scripts.Objects.Entities;
using Newtonsoft.Json.Linq;
using StationGodMCP.Api;
using StationGodMCP.Api.Shared;
using StationGodMCP.Api.Shared.Game;
using StationGodMCP.Api.Views;
using StationGodMCP.Pure.Facts;
using StationGodMCP.Pure.Verbs;

namespace StationGodMCP.Verbs;

/// <summary>
/// write interact (catalogue write.json): a press of one thing's switch or button as the player makes it. The game is
/// asked first whether the press works and refuses with its own text (not_accepted); out of reach is out_of_range
/// and behind something press_blocked unless forced; what arms or lets gas out needs allow; then the press is made. Only
/// with the host's setting (PressSwitch), and as a player other than the call's own only as a cheat. Answers {thing, interactable, before, after, player, message}. Host only;
/// cannot be undone.
/// </summary>
[ReplyFact(FactRule.Live, "what it changes, read and checked when it acts")]
internal static class WriteInteract
{
    internal static VerbOutcome Run(WriteInteractOptions options)
    {
        if (PressSettings.Refused() is { } off)
        {
            return new VerbOutcome.Refused(off);
        }

        string label = WriteInteractOptions.Spec.Label;
        List<OptionProblem> problems = new List<OptionProblem>();
        string? name = NameOf(options.Interactable);
        if (name == null)
        {
            problems.Add(new OptionProblem("interactable", "is a name or an index (inspect device include interactables)"));
        }

        if (options.State is long state && (state < 0 || state > 100))
        {
            problems.Add(new OptionProblem("state", "is a small non-negative integer"));
        }

        if (problems.Count > 0)
        {
            return new VerbOutcome.Refused(OptionProblem.Refusal(label, problems));
        }

        Human player = options.AsPlayer == null ? PlayerOrigin.RequireHuman() : MovablePlayers.Find(options.AsPlayer);
        // With force the dispatcher has gated and listed the call as a cheat already.
        bool asAnother = options.Force != true && options.AsPlayer != null && player != PlayerOrigin.Own();
        string cheat = label + " as another player";
        if (asAnother && Cheats.Main.Admit(cheat, acts: true) is { } refusal)
        {
            return new VerbOutcome.Refused(refusal);
        }

        Assets.Scripts.Objects.Thing thing =
            GameLookup.RequireThing(TargetIds.Of(options.Selector.Ids!.Ids[0], label));
        InteractedView pressed = Interactables.Press(thing, name!, (int?)options.State, options.Hand == "held",
            options.Force == true, player, options.Allow);
        if (asAnother)
        {
            Cheats.Main.Ran(cheat);
        }

        return new VerbOutcome.Answered(pressed);
    }

    private static string? NameOf(JToken? token) =>
        token?.Type switch
        {
            JTokenType.String => ((string)token!).Trim().Length > 0 ? ((string)token!).Trim() : null,
            JTokenType.Integer => ((long)token!).ToString(System.Globalization.CultureInfo.InvariantCulture),
            _ => null
        };
}
