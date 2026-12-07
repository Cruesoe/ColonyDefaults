using System.Collections.Generic;
using ColonyDefaults.Colonists;
using ColonyDefaults.Colony;
using ColonyDefaults.NewGame;
using ColonyDefaults.Templates;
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
    public bool applyMedicalDefaults = true;
    // PlaySettings field name to MedicalCareCategory name.
    public Dictionary<string, string>? medicalDefaults;
    public bool applyPlaySettings = true;
    public bool autoHomeArea = true;
    public bool autoRebuild;
    public bool manualPriorities;

    public bool applyDefaultSchedule = true;
    public List<string>? defaultSchedule;
    public List<string>? defaultScheduleSlave;
    public bool applyDefaultWorkPriorities = true;
    public Dictionary<string, int>? defaultWorkPriorities;
    public Dictionary<string, int>? defaultWorkPrioritiesSlave;
    public bool applyDefaultAssignments = true;
    public AssignDefaults? defaultAssignments;
    public AssignDefaults? defaultAssignmentsSlave;
    public bool applySelfTend;
    public int selfTendSkill = 6;

    public bool applyAreaDefaults = true;
    public List<AreaRecord>? defaultAreas;
    public bool applyBillDefaults = true;
    public BillDefaults? billDefaults;
    public bool applyTemperatureDefaults;
    public float coolerTemperature = 21f;
    public float heaterTemperature = 21f;
    public bool applyPlantDefault = true;
    public string? defaultPlant;

    public bool enableBillTemplates = true;
    public List<BillTemplate> billTemplates = new List<BillTemplate>();
    public bool enablePolicyTemplates = true;
    public List<PolicyTemplate> policyTemplates = new List<PolicyTemplate>();
    public bool enableStorageTemplates = true;
    public List<StorageTemplate> storageTemplates = new List<StorageTemplate>();
    public bool enableSurgeryTemplates = true;
    public List<SurgeryTemplate> surgeryTemplates = new List<SurgeryTemplate>();
    public bool enableForageTemplates = true;
    public List<ForageTemplate> forageTemplates = new List<ForageTemplate>();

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
        Scribe_Values.Look(ref applyMedicalDefaults, "applyMedicalDefaults", true);
        Scribe_Collections.Look(ref medicalDefaults, "medicalDefaults", LookMode.Value, LookMode.Value);
        Scribe_Values.Look(ref applyPlaySettings, "applyPlaySettings", true);
        Scribe_Values.Look(ref autoHomeArea, "autoHomeArea", true);
        Scribe_Values.Look(ref autoRebuild, "autoRebuild");
        Scribe_Values.Look(ref manualPriorities, "manualPriorities");

        Scribe_Values.Look(ref applyDefaultSchedule, "applyDefaultSchedule", true);
        Scribe_Collections.Look(ref defaultSchedule, "defaultSchedule", LookMode.Value);
        Scribe_Collections.Look(ref defaultScheduleSlave, "defaultScheduleSlave", LookMode.Value);
        Scribe_Values.Look(ref applyDefaultWorkPriorities, "applyDefaultWorkPriorities", true);
        Scribe_Collections.Look(ref defaultWorkPriorities, "defaultWorkPriorities", LookMode.Value, LookMode.Value);
        Scribe_Collections.Look(ref defaultWorkPrioritiesSlave, "defaultWorkPrioritiesSlave", LookMode.Value, LookMode.Value);
        Scribe_Values.Look(ref applyDefaultAssignments, "applyDefaultAssignments", true);
        Scribe_Deep.Look(ref defaultAssignments, "defaultAssignments");
        Scribe_Deep.Look(ref defaultAssignmentsSlave, "defaultAssignmentsSlave");
        Scribe_Values.Look(ref applySelfTend, "applySelfTend");
        Scribe_Values.Look(ref selfTendSkill, "selfTendSkill", 6);

        Scribe_Values.Look(ref applyAreaDefaults, "applyAreaDefaults", true);
        Scribe_Collections.Look(ref defaultAreas, "defaultAreas", LookMode.Deep);
        Scribe_Values.Look(ref applyBillDefaults, "applyBillDefaults", true);
        Scribe_Deep.Look(ref billDefaults, "billDefaults");
        Scribe_Values.Look(ref applyTemperatureDefaults, "applyTemperatureDefaults");
        Scribe_Values.Look(ref coolerTemperature, "coolerTemperature", 21f);
        Scribe_Values.Look(ref heaterTemperature, "heaterTemperature", 21f);
        Scribe_Values.Look(ref applyPlantDefault, "applyPlantDefault", true);
        Scribe_Values.Look(ref defaultPlant, "defaultPlant");

        Scribe_Values.Look(ref enableBillTemplates, "enableBillTemplates", true);
        Scribe_Collections.Look(ref billTemplates, "billTemplates", LookMode.Deep);
        Scribe_Values.Look(ref enablePolicyTemplates, "enablePolicyTemplates", true);
        Scribe_Collections.Look(ref policyTemplates, "policyTemplates", LookMode.Deep);
        Scribe_Values.Look(ref enableStorageTemplates, "enableStorageTemplates", true);
        Scribe_Collections.Look(ref storageTemplates, "storageTemplates", LookMode.Deep);
        Scribe_Values.Look(ref enableSurgeryTemplates, "enableSurgeryTemplates", true);
        Scribe_Collections.Look(ref surgeryTemplates, "surgeryTemplates", LookMode.Deep);
        Scribe_Values.Look(ref enableForageTemplates, "enableForageTemplates", true);
        Scribe_Collections.Look(ref forageTemplates, "forageTemplates", LookMode.Deep);

        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            defaultGoodwillRewards ??= new Dictionary<string, bool>();
            defaultRoyalFavorRewards ??= new Dictionary<string, bool>();
            billTemplates ??= new List<BillTemplate>();
            billTemplates.RemoveAll(template => template == null);
            policyTemplates ??= new List<PolicyTemplate>();
            policyTemplates.RemoveAll(template => template == null);
            storageTemplates ??= new List<StorageTemplate>();
            storageTemplates.RemoveAll(template => template == null);
            surgeryTemplates ??= new List<SurgeryTemplate>();
            surgeryTemplates.RemoveAll(template => template == null);
            forageTemplates ??= new List<ForageTemplate>();
            forageTemplates.RemoveAll(template => template == null);
            defaultAreas?.RemoveAll(area => area == null);
        }
    }
}
