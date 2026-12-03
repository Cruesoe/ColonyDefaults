using System.Collections.Generic;
using Verse;

namespace ColonyDefaults.Colonists;

// Keyed by WorkTypeDef defName; work types that no longer exist or the pawn can't do are skipped.
public class WorkPrioritiesDefault : PawnDefault
{
    private static ColonyDefaultsSettings Settings => ColonyDefaultsMod.Settings;

    public override bool Enabled => Settings.applyDefaultWorkPriorities;

    public override string Key => "WorkPriorities";

    private static Dictionary<string, int>? Get(bool slave) => slave ? Settings.defaultWorkPrioritiesSlave : Settings.defaultWorkPriorities;

    public override bool IsSet(bool slave) => Get(slave) is { Count: > 0 };

    public override bool CanUse(Pawn pawn)
    {
        return pawn.workSettings != null && pawn.workSettings.EverWork && NewColonistDefaults.IsColonyHumanlike(pawn);
    }

    public override bool Matches(Pawn pawn, bool slave)
    {
        Dictionary<string, int>? priorities = Get(slave);
        if (priorities is not { Count: > 0 } || pawn.workSettings == null || !pawn.workSettings.EverWork)
        {
            return false;
        }

        bool comparedAny = false;
        List<WorkTypeDef> workTypes = DefDatabase<WorkTypeDef>.AllDefsListForReading;
        for (int i = 0; i < workTypes.Count; i++)
        {
            WorkTypeDef workType = workTypes[i];
            if (pawn.WorkTypeIsDisabled(workType) || !priorities.TryGetValue(workType.defName, out int priority))
            {
                continue;
            }

            if (pawn.workSettings.GetPriority(workType) != priority)
            {
                return false;
            }

            comparedAny = true;
        }

        return comparedAny;
    }

    public override void SetFrom(Pawn pawn, bool slave)
    {
        Dictionary<string, int> priorities = new Dictionary<string, int>();
        foreach (WorkTypeDef workType in DefDatabase<WorkTypeDef>.AllDefsListForReading)
        {
            if (!pawn.WorkTypeIsDisabled(workType))
            {
                priorities[workType.defName] = pawn.workSettings.GetPriority(workType);
            }
        }

        if (slave)
        {
            Settings.defaultWorkPrioritiesSlave = priorities;
        }
        else
        {
            Settings.defaultWorkPriorities = priorities;
        }

        ColonyDefaultsMod.Save();
    }

    public override void Load(Pawn pawn, bool slave)
    {
        Dictionary<string, int>? priorities = Get(slave);
        if (priorities is not { Count: > 0 } || !CanUse(pawn))
        {
            return;
        }

        foreach (KeyValuePair<string, int> entry in priorities)
        {
            WorkTypeDef? workType = DefDatabase<WorkTypeDef>.GetNamedSilentFail(entry.Key);
            if (workType == null || entry.Value < 0 || pawn.WorkTypeIsDisabled(workType))
            {
                continue;
            }

            pawn.workSettings.SetPriority(workType, entry.Value);
        }
    }

    public override void Clear(bool slave)
    {
        if (slave)
        {
            Settings.defaultWorkPrioritiesSlave = null;
        }
        else
        {
            Settings.defaultWorkPriorities = null;
        }

        ColonyDefaultsMod.Save();
    }
}
