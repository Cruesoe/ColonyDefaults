using System.Collections.Generic;
using Verse;

namespace ColonyDefaults;

// Mod settings load before defs exist, so every def is stored by defName.
public class ColonyDefaultsSettings : ModSettings
{
    public bool applyStorytellerDefaults = true;
    public bool applyWorldDefaults = true;
    public bool applyQuestRewardDefaults = true;
    public StorytellerDefaults? storytellerDefaults;
    public WorldDefaults? worldDefaults;
    public Dictionary<string, bool> defaultGoodwillRewards = new Dictionary<string, bool>();
    public Dictionary<string, bool> defaultRoyalFavorRewards = new Dictionary<string, bool>();

    public bool applyDefaultSchedule = true;
    public List<string>? defaultSchedule;
    public List<string>? defaultScheduleSlave;
    public bool applyDefaultWorkPriorities = true;
    public Dictionary<string, int>? defaultWorkPriorities;
    public Dictionary<string, int>? defaultWorkPrioritiesSlave;
    public bool applyDefaultAssignments = true;
    public AssignDefaults? defaultAssignments;
    public AssignDefaults? defaultAssignmentsSlave;

    public bool enableBillTemplates = true;
    public List<BillTemplate> billTemplates = new List<BillTemplate>();

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref applyStorytellerDefaults, "applyStorytellerDefaults", true);
        Scribe_Values.Look(ref applyWorldDefaults, "applyWorldDefaults", true);
        Scribe_Values.Look(ref applyQuestRewardDefaults, "applyQuestRewardDefaults", true);
        Scribe_Deep.Look(ref storytellerDefaults, "storytellerDefaults");
        Scribe_Deep.Look(ref worldDefaults, "worldDefaults");
        Scribe_Collections.Look(ref defaultGoodwillRewards, "defaultGoodwillRewards", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref defaultRoyalFavorRewards, "defaultRoyalFavorRewards", LookMode.Value, LookMode.Value);

        Scribe_Values.Look(ref applyDefaultSchedule, "applyDefaultSchedule", true);
        Scribe_Collections.Look(ref defaultSchedule, "defaultSchedule", LookMode.Value);
        Scribe_Collections.Look(ref defaultScheduleSlave, "defaultScheduleSlave", LookMode.Value);
        Scribe_Values.Look(ref applyDefaultWorkPriorities, "applyDefaultWorkPriorities", true);
        Scribe_Collections.Look(ref defaultWorkPriorities, "defaultWorkPriorities", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref defaultWorkPrioritiesSlave, "defaultWorkPrioritiesSlave", LookMode.Value, LookMode.Value);
        Scribe_Values.Look(ref applyDefaultAssignments, "applyDefaultAssignments", true);
        Scribe_Deep.Look(ref defaultAssignments, "defaultAssignments");
        Scribe_Deep.Look(ref defaultAssignmentsSlave, "defaultAssignmentsSlave");

        Scribe_Values.Look(ref enableBillTemplates, "enableBillTemplates", true);
        Scribe_Collections.Look(ref billTemplates, "billTemplates", LookMode.Deep);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            defaultGoodwillRewards ??= new Dictionary<string, bool>();
            defaultRoyalFavorRewards ??= new Dictionary<string, bool>();
            billTemplates ??= new List<BillTemplate>();
            billTemplates.RemoveAll(template => template == null);
        }
    }
}
