using System.Linq;
using StationGodMCP.Pure;
using Xunit;

namespace StationGodMCP.Tests;

/// <summary>What a line of sight passes over, and when a helmet counts as worn: both go by the slot the thing sits in.</summary>
public class PressSightTests
{
    [Theory]
    [InlineData("GasCanister", false, true)]
    [InlineData("Battery", false, true)]
    [InlineData("Circuitboard", false, true)]
    [InlineData("Crate", false, true)]
    [InlineData("None", false, false)]
    [InlineData("Helmet", false, false)]
    [InlineData("Suit", false, false)]
    [InlineData("Back", false, false)]
    [InlineData("Tool", false, false)]
    [InlineData("None", true, false)]
    [InlineData("GasCanister", true, false)]
    public void OnlyWhatAThingIsAPartOfIsPassedOver(string slot, bool stores, bool passed) =>
        Assert.Equal(passed, SightRule.PassesOver(new[] { new HoldingSlot(slot, stores) }, 0));

    // A canister in a suit that hangs in a suit storage: the suit is passed over, the storage is not.
    [Fact]
    public void WhatHoldsTheMachineIsJudgedByItsOwnSlot()
    {
        HoldingSlot[] chain = { new HoldingSlot("GasCanister", false), new HoldingSlot("Suit", true) };

        Assert.Equal(new[] { true, false }, chain.Select((_, step) => SightRule.PassesOver(chain, step)));
    }

    // Once something stores it, nothing further out is passed over: a crate on its mount hides what lies in it.
    [Fact]
    public void NothingOutsideAStorageIsPassedOver()
    {
        HoldingSlot[] chain = { new HoldingSlot("None", true), new HoldingSlot("Crate", false) };

        Assert.Equal(new[] { false, false }, chain.Select((_, step) => SightRule.PassesOver(chain, step)));
    }

    [Theory]
    [InlineData("Helmet", true, "WornHelmet")]
    [InlineData("None", true, "None")]
    [InlineData("Helmet", false, "None")]
    [InlineData(null, false, "None")]
    public void AHelmetIsWornOnlyInAPlayersHelmetSlot(string? slot, bool player, string kind) =>
        Assert.Equal(kind, RiskyPress.Helmet(slot, player).ToString());
}
