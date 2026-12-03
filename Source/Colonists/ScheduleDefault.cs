using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults.Colonists;

// Stored as TimeAssignmentDef defNames; unknown names apply as Anything.
public class ScheduleDefault : PawnDefault
{
    private const int HoursPerDay = 24;

    private static ColonyDefaultsSettings Settings => ColonyDefaultsMod.Settings;

    public override bool Enabled => Settings.applyDefaultSchedule;

    public override string Key => "Schedule";

    private static List<string>? Get(bool slave) => slave ? Settings.defaultScheduleSlave : Settings.defaultSchedule;

    public override bool IsSet(bool slave) => Get(slave) is { Count: HoursPerDay };

    public override bool CanUse(Pawn pawn) => pawn.timetable?.times != null && NewColonistDefaults.IsColonyHumanlike(pawn);

    public override bool Matches(Pawn pawn, bool slave)
    {
        List<string>? schedule = Get(slave);
        List<TimeAssignmentDef>? times = pawn.timetable?.times;
        if (schedule is not { Count: HoursPerDay } || times == null || times.Count != HoursPerDay)
        {
            return false;
        }

        for (int hour = 0; hour < HoursPerDay; hour++)
        {
            if (times[hour]?.defName != schedule[hour])
            {
                return false;
            }
        }

        return true;
    }

    public override void SetFrom(Pawn pawn, bool slave)
    {
        List<string> schedule = pawn.timetable.times
            .Select(assignment => (assignment ?? TimeAssignmentDefOf.Anything).defName)
            .ToList();
        if (slave)
        {
            Settings.defaultScheduleSlave = schedule;
        }
        else
        {
            Settings.defaultSchedule = schedule;
        }

        ColonyDefaultsMod.Save();
    }

    public override void Load(Pawn pawn, bool slave)
    {
        List<string>? schedule = Get(slave);
        if (schedule is not { Count: HoursPerDay } || !CanUse(pawn))
        {
            return;
        }

        List<TimeAssignmentDef> times = pawn.timetable!.times;
        times.Clear();
        for (int hour = 0; hour < HoursPerDay; hour++)
        {
            times.Add(DefDatabase<TimeAssignmentDef>.GetNamedSilentFail(schedule[hour]) ?? TimeAssignmentDefOf.Anything);
        }
    }

    public override void Clear(bool slave)
    {
        if (slave)
        {
            Settings.defaultScheduleSlave = null;
        }
        else
        {
            Settings.defaultSchedule = null;
        }

        ColonyDefaultsMod.Save();
    }
}
