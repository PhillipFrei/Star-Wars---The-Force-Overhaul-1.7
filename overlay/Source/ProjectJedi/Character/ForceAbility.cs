using System.Text;
using AbilityUser;
using RimWorld;
using UnityEngine;
using Verse;

namespace ProjectJedi;

public sealed class ForceAbility : PawnAbility
{
    public ForceAbility()
    {
    }

    public ForceAbility(CompAbilityUser AbilityUser) : base(AbilityUser)
    {
        this.AbilityUser = AbilityUser as CompForceUser;
    }


    public ForceAbility(AbilityData abilityData) : base(abilityData)
    {
        AbilityUser =
            abilityData.Pawn.AllComps.FirstOrDefault(x => x.GetType() == abilityData.AbilityClass) as CompForceUser;
    }

    private CompForceUser ForceUser => ForceUtility.GetForceUser(Pawn);
    private ForceAbilityDef ForceDef => Def as ForceAbilityDef;

    private float ActualForceCost => ForceCastSettlement.EnergyCost(ForceDef?.forcePoolCost ?? 0f, ForceUser?.ForceSkillLevel("PJ_ForcePool") ?? 0);

    private readonly ForceCastSettlement settlement = new();

    // Called at the start of every warmup completion, before any burst shot.
    internal void BeginCast() => settlement.Begin();

    // Job completion can be skipped if a successful cast immediately starts a new job.
    // Settlement is instead triggered by the first successful shot.
    public override void PostAbilityAttempt() { }

    internal void CommitSuccessfulCast()
    {
        if (!settlement.TryCommit(CooldownTicksLeft)) return;
        var fp = Pawn.needs?.TryGetNeed<Need_ForcePool>();
        var before = fp?.CurLevel ?? -1f;
        var cost = Mathf.Max(0f, ActualForceCost);
        base.PostAbilityAttempt();
        fp?.UseForcePower(cost);
        var user = ForceUser;
        if (ForceDef != null && user != null && ForceDef.changedAlignmentType != ForceAlignmentType.None)
        {
            user.AlignmentValue += ForceDef.changedAlignmentRate;
            user.UpdateAlignment();
        }
        if (Prefs.DevMode)
            Log.Message($"[Force Overhaul AP02] CAST {Def.defName} pawn={Pawn.thingIDNumber} cooldown={CooldownTicksLeft}/{MaxCastingTicks} energy={before:F4}->{(fp?.CurLevel ?? -1f):F4} cost={cost:F4}");
    }

    public override void Notify_AbilityFailed(bool refund)
    {
        // A later failure in a burst must not undo the cost/cooldown of a successful shot.
        var canRefund = settlement.MayRefund(CooldownTicksLeft, refund);
        if (Prefs.DevMode)
            Log.Message($"[Force Overhaul AP02] FAILED {Def.defName} cooldown={CooldownTicksLeft} refund={canRefund}");
        base.Notify_AbilityFailed(canRefund);
    }

    /// <summary>
    ///     Shows the required alignment (optional),
    ///     alignment change (optional),
    ///     and the force pool usage
    /// </summary>
    /// <returns></returns>
    public override string PostAbilityVerbCompDesc(VerbProperties_Ability verbDef)
    {
        var result = "";
        if (verbDef is not { abilityDef: ForceAbilityDef forceDef })
        {
            return result;
        }

        var postDesc = new StringBuilder();
        var alignDesc = "";
        var changeDesc = "";

        if (forceDef.changedAlignmentType != ForceAlignmentType.None)
        {
            alignDesc = "ForceAbilityDescAlign".Translate(forceDef.requiredAlignmentType.ToString());
        }

        if (forceDef.changedAlignmentType != ForceAlignmentType.None)
        {
            changeDesc = "ForceAbilityDescChange".Translate(forceDef.changedAlignmentType.ToString(),
                Mathf.Abs(forceDef.changedAlignmentRate).ToString("0.##"));
        }

        string pointsDesc;

        if (ForceUser?.ForceSkillLevel("PJ_ForcePool") > 0)
        {
            var poolCost = forceDef.forcePoolCost -
                           (forceDef.forcePoolCost * (0.15f * ForceUser.ForceSkillLevel("PJ_ForcePool")));
            pointsDesc =
                "ForceAbilityDescOriginPoints".Translate(Mathf.Abs(forceDef.forcePoolCost).ToString("0.##"))
                + "\n" +
                "ForceAbilityDescNewPoints".Translate(poolCost.ToString("0.##"))
                ;
        }
        else
        {
            pointsDesc = "ForceAbilityDescPoints".Translate(Mathf.Abs(forceDef.forcePoolCost).ToString("0.##"));
        }

        if (alignDesc != "")
        {
            postDesc.AppendLine(alignDesc);
        }

        if (changeDesc != "")
        {
            postDesc.AppendLine(changeDesc);
        }

        if (pointsDesc != "")
        {
            postDesc.AppendLine(pointsDesc);
        }

        result = postDesc.ToString();

        return result;
    }

    public override bool CanCastPowerCheck(AbilityContext context, out string reason)
    {
        if (!base.CanCastPowerCheck(context, out reason))
        {
            return false;
        }

        reason = "";
        if (Def is not ForceAbilityDef forceDef)
        {
            return true;
        }

        if (forceDef.requiredAlignmentType != ForceAlignmentType.None)
        {
            if (forceDef.requiredAlignmentType != ForceUtility.GetForceAlignmentType(Pawn))
            {
                reason = "PJ_WrongAlignment".Translate(Pawn.LabelShort);
                return false;
            }
        }

        if (ForceUser?.ForcePool != null)
        {
            if (forceDef.forcePoolCost > 0 &&
                ActualForceCost > Pawn.GetForcePool()?.CurLevel)
            {
                reason = "PJ_DrainedForcePool".Translate(Pawn.LabelShort);
                return false;
            }
        }

        if (AbilityUser?.Pawn?.apparel?.WornApparel == null ||
            !(AbilityUser?.Pawn?.apparel?.WornApparelCount > 0))
        {
            return true;
        }

        if (AbilityUser?.Pawn?.apparel?.WornApparel?.FirstOrDefault(x =>
                x.def == ThingDefOf.Apparel_ShieldBelt) == null)
        {
            return true;
        }

        reason = "PJ_UsingShieldBelt".Translate(Pawn.LabelShort);
        return false;
    }

    public override bool CanOverpowerTarget(AbilityContext context, LocalTargetInfo target, out string reason)
    {
        reason = "";
        if (target.Thing is not PawnGhost)
        {
            return base.CanOverpowerTarget(context, target, out reason);
        }

        Messages.Message(
            "PJ_ForceResisted".Translate(target.Thing.LabelShort, AbilityUser.Pawn.LabelShort, Def.label),
            MessageTypeDefOf.NegativeEvent);
        return false;
    }
}
