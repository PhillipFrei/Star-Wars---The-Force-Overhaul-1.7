using System;

namespace ProjectJedi;

// Shared by the real ForceAbility and the headless regression harness.
// PawnAbility persists cooldown ticks across saves; a positive remaining
// cooldown is also evidence that a resumed burst has already been settled.
internal sealed class ForceCastSettlement
{
    private bool committed;
    internal void Begin() => committed = false;
    internal bool TryCommit(int remainingTicks)
    {
        if (committed || remainingTicks > 0) return false;
        committed = true;
        return true;
    }
    internal bool MayRefund(int remainingTicks, bool requested)
        => requested && !committed && remainingTicks <= 0;
    internal static float EnergyCost(float baseCost, int efficiency)
        => Math.Max(0f, baseCost * (1f - 0.15f * Math.Max(0, efficiency)));
}