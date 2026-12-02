using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.Sound;

namespace ColonyDefaults;

// Menus are built on click only.
public static class DefaultsMenu
{
    // For one pawn's row: set from, load onto, load onto every other pawn of the same kind, clear.
    public static List<FloatMenuOption> ForPawn(PawnDefault kind, Pawn pawn, IEnumerable<Pawn> table)
    {
        bool slave = pawn.IsSlave;
        bool isSet = kind.IsSet(slave);
        bool isDefault = kind.Matches(pawn, slave);
        string alreadyMatches = Suffix("ColonyDefaults_AlreadyMatches".Translate());
        string noDefault = Suffix("ColonyDefaults_NotSet".Translate());

        string setLabel = Label("MenuSet", slave);
        FloatMenuOption set = isDefault
            ? new FloatMenuOption(setLabel + alreadyMatches, null)
            : new FloatMenuOption(setLabel, () => SetFrom(kind, pawn, slave));

        string loadLabel = Label("MenuLoad", slave);
        FloatMenuOption load = !isSet
            ? new FloatMenuOption(loadLabel + noDefault, null)
            : isDefault
                ? new FloatMenuOption(loadLabel + alreadyMatches, null)
                : new FloatMenuOption(loadLabel, () =>
                {
                    kind.Load(pawn, slave);
                    SoundDefOf.Tick_High.PlayOneShotOnCamera();
                    Messages.Message(("ColonyDefaults_" + kind.Key + "Loaded").Translate(pawn.LabelShortCap), MessageTypeDefOf.SilentInput, historical: false);
                });

        return new List<FloatMenuOption> { set, load, LoadAll(kind, table, slave), Clear(kind, slave) };
    }

    // For a whole window: set from a picked pawn, load onto everyone, clear; slave entries only when there are slaves.
    public static List<FloatMenuOption> ForWindow(PawnDefault kind, List<Pawn> pawns)
    {
        bool anySlaves = false;
        bool anyColonists = false;
        for (int i = 0; i < pawns.Count; i++)
        {
            if (!kind.CanUse(pawns[i]))
            {
                continue;
            }

            if (pawns[i].IsSlave)
            {
                anySlaves = true;
            }
            else
            {
                anyColonists = true;
            }
        }

        List<FloatMenuOption> options = new List<FloatMenuOption>();
        AddWindowOptions(options, kind, pawns, false, anyColonists);
        if (anySlaves || kind.IsSet(true))
        {
            AddWindowOptions(options, kind, pawns, true, anySlaves);
        }

        return options;
    }

    private static void AddWindowOptions(List<FloatMenuOption> options, PawnDefault kind, List<Pawn> pawns, bool slave, bool anyPawns)
    {
        string setLabel = Label("MenuSetFrom", slave);
        options.Add(anyPawns
            ? new FloatMenuOption(setLabel, () => Find.WindowStack.Add(new FloatMenu(PawnPicker(kind, pawns, slave))))
            : new FloatMenuOption(setLabel + Suffix((slave ? "ColonyDefaults_NoSlaves" : "ColonyDefaults_NoColonists").Translate()), null));
        options.Add(LoadAll(kind, pawns, slave));
        options.Add(Clear(kind, slave));
    }

    private static List<FloatMenuOption> PawnPicker(PawnDefault kind, List<Pawn> pawns, bool slave)
    {
        List<FloatMenuOption> options = new List<FloatMenuOption>();
        foreach (Pawn pawn in pawns)
        {
            if (pawn.IsSlave == slave && kind.CanUse(pawn))
            {
                options.Add(new FloatMenuOption(pawn.LabelShortCap, () => SetFrom(kind, pawn, slave), pawn, UnityEngine.Color.white));
            }
        }

        return options;
    }

    private static void SetFrom(PawnDefault kind, Pawn pawn, bool slave)
    {
        kind.SetFrom(pawn, slave);
        SoundDefOf.Tick_High.PlayOneShotOnCamera();
        string forWhom = (slave ? "ColonyDefaults_ForSlaves" : "ColonyDefaults_ForColonists").Translate();
        Messages.Message(("ColonyDefaults_" + kind.Key + "Set").Translate(pawn.LabelShortCap, forWhom), MessageTypeDefOf.SilentInput, historical: false);
    }

    private static FloatMenuOption LoadAll(PawnDefault kind, IEnumerable<Pawn> pawns, bool slave)
    {
        string label = Label("MenuLoadAll", slave);
        if (!kind.IsSet(slave))
        {
            return new FloatMenuOption(label + Suffix("ColonyDefaults_NotSet".Translate()), null);
        }

        // A copy, since loading changes what they match.
        List<Pawn> others = new List<Pawn>();
        foreach (Pawn other in pawns)
        {
            if (other.IsSlave == slave && kind.CanUse(other) && !kind.Matches(other, slave))
            {
                others.Add(other);
            }
        }

        if (others.Count == 0)
        {
            return new FloatMenuOption(label + Suffix("ColonyDefaults_AllMatch".Translate()), null);
        }

        return new FloatMenuOption(label + Suffix(others.Count.ToString()), () =>
        {
            foreach (Pawn other in others)
            {
                kind.Load(other, slave);
            }

            SoundDefOf.Tick_High.PlayOneShotOnCamera();
            Messages.Message("ColonyDefaults_LoadedAll".Translate(others.Count), MessageTypeDefOf.SilentInput, historical: false);
        });
    }

    private static FloatMenuOption Clear(PawnDefault kind, bool slave)
    {
        string label = Label("MenuClear", slave);
        if (!kind.IsSet(slave))
        {
            return new FloatMenuOption(label + Suffix("ColonyDefaults_NotSet".Translate()), null);
        }

        return new FloatMenuOption(label, () =>
        {
            kind.Clear(slave);
            SoundDefOf.Tick_Low.PlayOneShotOnCamera();
        });
    }

    private static string Label(string key, bool slave)
    {
        return ("ColonyDefaults_" + key + (slave ? "Slave" : string.Empty)).Translate();
    }

    private static string Suffix(string text) => " (" + text + ")";
}
