using RimWorld;
using Verse;

namespace ColonyDefaults;

// Turns self-tend on for joining colonists and slaves whose Medicine skill is at least the set level; pawns who can't doctor are skipped, as the health tab does.
public static class SelfTendDefault
{
    public static void ApplyToJoiner(Pawn pawn)
    {
        ColonyDefaultsSettings settings = ColonyDefaultsMod.Settings;
        if (!settings.applySelfTend || !NewColonistDefaults.IsColonyHumanlike(pawn) || pawn.playerSettings == null || pawn.skills == null || pawn.WorkTypeIsDisabled(WorkTypeDefOf.Doctor))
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
