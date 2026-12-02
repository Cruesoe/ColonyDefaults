using System;
using System.Collections.Generic;
using Verse;

namespace ColonyDefaults;

// One default as the settings pages show it: an on/off switch and its saved values, which can be cleared.
public class DefaultEntry
{
    public readonly string labelKey;
    public readonly string tipKey;
    private readonly Func<bool> getOn;
    private readonly Action<bool> setOn;
    private readonly Func<bool> isSet;
    private readonly Action clear;
    private readonly PawnDefault? pawnDefault;

    private DefaultEntry(string labelKey, string tipKey, Func<bool> getOn, Action<bool> setOn, Func<bool> isSet, Action clear, PawnDefault? pawnDefault = null)
    {
        this.labelKey = labelKey;
        this.tipKey = tipKey;
        this.getOn = getOn;
        this.setOn = setOn;
        this.isSet = isSet;
        this.clear = clear;
        this.pawnDefault = pawnDefault;
    }

    private static ColonyDefaultsSettings Settings => ColonyDefaultsMod.Settings;

    public static readonly List<DefaultEntry> NewGame = new List<DefaultEntry>
    {
        new DefaultEntry("ColonyDefaults_ApplyStoryteller", "ColonyDefaults_ApplyStorytellerTip",
            () => Settings.applyStorytellerDefaults, on => Settings.applyStorytellerDefaults = on,
            () => Settings.storytellerDefaults != null, () => Settings.storytellerDefaults = null),
        new DefaultEntry("ColonyDefaults_ApplyWorld", "ColonyDefaults_ApplyWorldTip",
            () => Settings.applyWorldDefaults, on => Settings.applyWorldDefaults = on,
            () => Settings.worldDefaults != null, () => Settings.worldDefaults = null),
        new DefaultEntry("ColonyDefaults_ApplyQuestRewards", "ColonyDefaults_ApplyQuestRewardsTip",
            () => Settings.applyQuestRewardDefaults, on => Settings.applyQuestRewardDefaults = on,
            () => QuestRewardDefaults.IsSet, QuestRewardDefaults.Clear)
    };

    public static readonly List<DefaultEntry> NewColonists = new List<DefaultEntry>
    {
        ForPawns(PawnDefault.Schedule, () => Settings.applyDefaultSchedule, on => Settings.applyDefaultSchedule = on),
        ForPawns(PawnDefault.WorkPriorities, () => Settings.applyDefaultWorkPriorities, on => Settings.applyDefaultWorkPriorities = on),
        ForPawns(PawnDefault.Assignments, () => Settings.applyDefaultAssignments, on => Settings.applyDefaultAssignments = on)
    };

    private static DefaultEntry ForPawns(PawnDefault kind, Func<bool> getOn, Action<bool> setOn)
    {
        return new DefaultEntry(kind.ApplyKey, kind.ApplyTipKey, getOn, setOn, () => kind.IsSet(false), () => kind.Clear(false), kind);
    }

    public bool On
    {
        get => getOn();
        set
        {
            if (value != getOn())
            {
                setOn(value);
                ColonyDefaultsMod.Save();
            }
        }
    }

    public bool IsSet => isSet();

    public bool HasSlaveDefault => pawnDefault != null;

    public bool SlaveIsSet => pawnDefault != null && pawnDefault.IsSet(true);

    public void Clear()
    {
        clear();
        ColonyDefaultsMod.Save();
    }

    public void ClearSlave()
    {
        pawnDefault?.Clear(true);
    }

    public static int CountOn(List<DefaultEntry> entries)
    {
        int count = 0;
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].On)
            {
                count++;
            }
        }

        return count;
    }
}
