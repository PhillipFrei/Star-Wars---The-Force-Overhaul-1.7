using System.Linq;
using AbilityUser;
using HarmonyLib;
using Verse;

namespace ProjectJedi;

// Draft: settle only once per cast, when the first shot is actually launched.
[HarmonyPatch(typeof(Verb_UseAbility), nameof(Verb_UseAbility.WarmupComplete))]
internal static class ForceCastBeginPatch
{
    private static void Prefix(Verb_UseAbility __instance)
    {
        if (__instance.Ability is ForceAbility ability) ability.BeginCast();
    }
}

[HarmonyPatch(typeof(Verb_UseAbility), nameof(Verb_UseAbility.TryLaunchProjectileCheck))]
internal static class ForceCastProjectileCommitPatch
{
    private static void Postfix(Verb_UseAbility __instance, bool __result)
    {
        if (__result && __instance.Ability is ForceAbility ability)
            ability.CommitSuccessfulCast();
    }
}

// JecsTools' direct-effect path never sets its result flag. All three Force Rage
// abilities use this path. A delivered attempt costs energy even if resisted.
[HarmonyPatch(typeof(Verb_UseAbility), nameof(Verb_UseAbility.PostCastShot))]
internal static class ForceCastDirectCommitPatch
{
    private static void Postfix(Verb_UseAbility __instance, ref bool outResult)
    {
        if (__instance.Ability is not ForceAbility ability || __instance.UseAbilityProps.defaultProjectile != null)
            return;
        if (!__instance.TargetsAoE.Any(t => t.Thing is Pawn pawn && !pawn.Dead)) return;
        outResult = true;
        ability.CommitSuccessfulCast();
    }
}
