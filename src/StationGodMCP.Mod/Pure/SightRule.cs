#nullable enable

using System;
using System.Collections.Generic;

namespace StationGodMCP.Pure;

/// <summary>A slot a thing sits in: its kind (Slot.Class by name), and whether its owner keeps things (locker, crate).</summary>
internal readonly struct HoldingSlot
{
    internal HoldingSlot(string kind, bool stores)
    {
        Kind = kind;
        Stores = stores;
    }

    internal string Kind { get; }

    internal bool Stores { get; }
}

/// <summary>
/// What holds a thing hides it, unless the thing is a part of it: a canister in its tank connector, a chip in its
/// housing. A locker, a crate or a suit storage only keeps things, so it blocks the view like a wall.
/// </summary>
internal static class SightRule
{
    /// <summary>The slots a machine works with (Slot.Class); GameCallsTests looks each up in the game.</summary>
    internal static readonly HashSet<string> PartSlots = new HashSet<string>(StringComparer.Ordinal)
    {
        "GasFilter", "GasCanister", "Motherboard", "Circuitboard", "DataDisk", "Battery", "Appliance", "Torpedo",
        "Cartridge", "Magazine", "Circuit", "ProgrammableChip", "DirtCanister", "SensorProcessingUnit",
        "LiquidCanister", "SoundCartridge", "DrillHead", "ScanningHead", "SuitMod", "Crate", "Portables",
        "RocketPayload"
    };

    /// <summary>chain: the slots from the thing outwards. Whether the owner of the one at step is passed over.</summary>
    internal static bool PassesOver(IReadOnlyList<HoldingSlot> chain, int step)
    {
        for (int index = 0; index <= step; index++)
        {
            if (chain[index].Stores || !PartSlots.Contains(chain[index].Kind))
            {
                return false;
            }
        }

        return true;
    }
}
