using System;
using System.Collections.Generic;
using ColonyDefaults.Colonists;
using ColonyDefaults.Colony;
using ColonyDefaults.NewGame;
using Verse;

namespace ColonyDefaults;

public class DefaultEntry
{
    public readonly string labelKey;
    public readonly string tipKey;
    private readonly Func<bool> getOn;
    private readonly Action<bool> setOn;
    private readonly Func<bool>? isSet;
    private readonly Action? clear;
    private readonly PawnDefault? pawnDefault;
    public readonly List<DefaultOption> options;

    private DefaultEntry(string labelKey, string tipKey, Func<bool> getOn, Action<bool> setOn, Func<bool>? isSet, Action? clear, PawnDefault? pawnDefault = null, List<DefaultOption>? options = null)
    {
        this.labelKey = labelKey;
        this.tipKey = tipKey;
        this.getOn = getOn;
        this.setOn = setOn;
        this.isSet = isSet;
        this.clear = clear;
        this.pawnDefault = pawnDefault;
        this.options = options ?? new List<DefaultOption>();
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
            () => QuestRewardDefaults.IsSet, QuestRewardDefaults.Clear),
        new DefaultEntry("ColonyDefaults_ApplyMedical", "ColonyDefaults_ApplyMedicalTip",
            () => Settings.applyMedicalDefaults, on => Settings.applyMedicalDefaults = on,
            () => MedicalDefaults.IsSet, MedicalDefaults.Clear),
        new DefaultEntry("ColonyDefaults_ApplyPlaySettings", "ColonyDefaults_ApplyPlaySettingsTip",
            () => Settings.applyPlaySettings, on => Settings.applyPlaySettings = on, null, null, null, new List<DefaultOption>
            {
                Toggle("ColonyDefaults_AutoHomeArea", "ColonyDefaults_AutoHomeAreaTip", () => Settings.autoHomeArea, on => Settings.autoHomeArea = on),
                Toggle("ColonyDefaults_AutoRebuild", "ColonyDefaults_AutoRebuildTip", () => Settings.autoRebuild, on => Settings.autoRebuild = on),
                Toggle("ColonyDefaults_ManualPriorities", "ColonyDefaults_ManualPrioritiesTip", () => Settings.manualPriorities, on => Settings.manualPriorities = on)
            })
    };

    public static readonly List<DefaultEntry> NewColonists = new List<DefaultEntry>
    {
        ForPawns(PawnDefault.Schedule, () => Settings.applyDefaultSchedule, on => Settings.applyDefaultSchedule = on),
        ForPawns(PawnDefault.WorkPriorities, () => Settings.applyDefaultWorkPriorities, on => Settings.applyDefaultWorkPriorities = on),
        ForPawns(PawnDefault.Assignments, () => Settings.applyDefaultAssignments, on => Settings.applyDefaultAssignments = on),
        new DefaultEntry("ColonyDefaults_ApplySelfTend", "ColonyDefaults_ApplySelfTendTip",
            () => Settings.applySelfTend, on => Settings.applySelfTend = on, null, null, null, new List<DefaultOption>
            {
                new DefaultOption(DefaultOption.Kind.Slider, "ColonyDefaults_SelfTendSkill", "ColonyDefaults_SelfTendSkillTip")
                {
                    getFloat = () => Settings.selfTendSkill,
                    setFloat = value => Settings.selfTendSkill = (int)value,
                    min = 0f,
                    max = 20f,
                    usual = 6f,
                    format = value => ((int)value).ToString()
                }
            })
    };

    public static readonly List<DefaultEntry> Colony = new List<DefaultEntry>
    {
        new DefaultEntry("ColonyDefaults_ApplyAreas", "ColonyDefaults_ApplyAreasTip",
            () => Settings.applyAreaDefaults, on => Settings.applyAreaDefaults = on,
            () => AreaDefaults.IsSet, AreaDefaults.Clear),
        new DefaultEntry("ColonyDefaults_ApplyBills", "ColonyDefaults_ApplyBillsTip",
            () => Settings.applyBillDefaults, on => Settings.applyBillDefaults = on,
            () => NewBillDefaults.IsSet, NewBillDefaults.Clear),
        new DefaultEntry("ColonyDefaults_ApplyTemperatures", "ColonyDefaults_ApplyTemperaturesTip",
            () => Settings.applyTemperatureDefaults, on => Settings.applyTemperatureDefaults = on, null, null, null, new List<DefaultOption>
            {
                Temperature("ColonyDefaults_CoolerTemperature", () => Settings.coolerTemperature, value => Settings.coolerTemperature = value),
                Temperature("ColonyDefaults_HeaterTemperature", () => Settings.heaterTemperature, value => Settings.heaterTemperature = value)
            }),
        new DefaultEntry("ColonyDefaults_ApplyPlant", "ColonyDefaults_ApplyPlantTip",
            () => Settings.applyPlantDefault, on => Settings.applyPlantDefault = on, null, null, null, new List<DefaultOption>
            {
                new DefaultOption(DefaultOption.Kind.Choice, "ColonyDefaults_DefaultPlant", "ColonyDefaults_DefaultPlantTip")
                {
                    current = () => PlantDefault.Plant?.LabelCap.ToString() ?? Texts.Get("ColonyDefaults_GameChoice"),
                    choices = PlantChoices,
                    iconName = "plant"
                }
            })
    };

    private static DefaultOption Toggle(string labelKey, string tipKey, Func<bool> get, Action<bool> set)
    {
        return new DefaultOption(DefaultOption.Kind.Toggle, labelKey, tipKey) { getBool = get, setBool = set };
    }

    private static DefaultOption Temperature(string labelKey, Func<float> get, Action<float> set)
    {
        return new DefaultOption(DefaultOption.Kind.Slider, labelKey, "ColonyDefaults_TemperatureTip")
        {
            getFloat = get,
            setFloat = set,
            min = -50f,
            max = 50f,
            usual = 21f,
            stepFunc = TemperatureStep,
            format = value => value.ToStringTemperature("F0")
        };
    }

    // One degree in the unit the player reads; stored values stay in Celsius.
    private static float TemperatureStep()
    {
        return Prefs.TemperatureMode == TemperatureDisplayMode.Fahrenheit ? 5f / 9f : 1f;
    }

    private static List<(string label, Def? icon, bool on, Action pick)> PlantChoices()
    {
        ThingDef? currentPlant = PlantDefault.Plant;
        List<(string, Def?, bool, Action)> list = new List<(string, Def?, bool, Action)>
        {
            (Texts.Get("ColonyDefaults_GameChoice"), null, currentPlant == null, () => Settings.defaultPlant = null)
        };
        foreach (ThingDef plant in PlantDefault.Choices())
        {
            list.Add((plant.LabelCap, plant, plant == currentPlant, () => Settings.defaultPlant = plant.defName));
        }

        return list;
    }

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

    public bool CanClear => isSet != null;

    public bool IsSet => isSet != null && isSet();

    public bool HasSlaveDefault => pawnDefault != null;

    public bool SlaveIsSet => pawnDefault != null && pawnDefault.IsSet(true);

    public void Clear()
    {
        clear?.Invoke();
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
