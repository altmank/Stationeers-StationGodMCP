using StationGodMCP.Pure;
using StationGodMCP.Pure.Verbs;
using Xunit;

namespace StationGodMCP.Tests;

/// <summary>What holds an agent's press back before the game is asked: the host's setting, and allow for a dangerous one.</summary>
public class PressGateTests
{
    [Fact]
    public void WithTheSettingOffAPressIsRefusedAndTheRefusalNamesIt()
    {
        VerbError refused = Assert.IsType<VerbError>(PressSwitch.Check(false));

        Assert.Equal("presses_off", refused.Code);
        Assert.Contains("\"Agents may press switches\"", refused.Message);
        Assert.Contains(PressSwitch.Section, refused.Message);
        Assert.Contains("net.xceled.stationeers.stationgodmcp.cfg", refused.Message);
        Assert.Contains("starts the game again", refused.Message);
        Assert.Null(PressSwitch.Check(true));
    }

    [Theory]
    [InlineData("Fuse", "OnOff", 0, null, true)]
    [InlineData("Fuse", "OnOff", 1, null, false)]
    [InlineData("Fuse", "OnOff", 0, 1, true)]
    [InlineData("Fuse", "OnOff", 1, 0, false)]
    [InlineData("Charge", "Activate", 0, null, true)]
    [InlineData("Charge", "Activate", 1, null, false)]
    [InlineData("Charge", "OnOff", 0, null, false)]
    [InlineData("Detonator", "Activate", 0, null, true)]
    [InlineData("Detonator", "Activate", 1, null, true)]
    [InlineData("Detonator", "OnOff", 0, null, false)]
    [InlineData("Canister", "Open", 0, null, true)]
    [InlineData("Canister", "Open", 0, 1, true)]
    [InlineData("Canister", "Open", 1, null, false)]
    [InlineData("Tank", "Button2", 0, null, true)]
    [InlineData("Tank", "Button1", 0, null, false)]
    [InlineData("Tank", "Open", 0, null, false)]
    [InlineData("WornHelmet", "Open", 0, null, true)]
    [InlineData("WornHelmet", "Open", 1, null, false)]
    [InlineData("None", "OnOff", 0, null, false)]
    [InlineData("None", "Open", 0, null, false)]
    public void WhatArmsOrLetsOutNeedsAllowAndUndoingItDoesNot(string kind, string action, int state, int? wanted, bool held)
    {
        RiskyThing thing = System.Enum.Parse<RiskyThing>(kind);

        VerbError? refused = RiskyPress.Check(thing, action, state, wanted, null, "Grenade");

        Assert.Equal(held, refused != null);
        Assert.Null(RiskyPress.Check(thing, action, state, wanted, new[] { "danger" }, "Grenade"));
        if (refused != null)
        {
            Assert.Equal("press_dangerous", refused.Code);
            Assert.Contains("Grenade", refused.Message);
            Assert.Contains("allow: [\"danger\"]", refused.Message);
        }
    }
}
