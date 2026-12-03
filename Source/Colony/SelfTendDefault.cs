using ColonyDefaults.Colonists;
using RimWorld;
using Verse;

namespace ColonyDefaults.Colony;

public static class SelfTendDefault
{
    public static void ApplyToJoiner(Pawn pawn)
    {
        ColonyDefaultsSettings settings = ColonyDefaultsMod.Settings;
        if (!settings.applySelfTend || !NewColonistDefaults.GetsJoinDefaults(pawn) || pawn.playerSettings == null || pawn.skills == null || pawn.WorkTypeIsDisabled(WorkTypeDefOf.Doctor))
        {
            return;
        }

        SkillRecord? medicine = pawn.skills.GetSkill(SkillDefOf.Medicine);
        if (medicine != null && !medicine.TotallyDisabled && medicine.Level >= settings.selfTendSkill)
        {
            pawn.playerSettings.selfTend = true;
        }
    }
}
