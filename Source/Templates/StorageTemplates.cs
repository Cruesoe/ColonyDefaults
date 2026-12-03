using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

public static class StorageTemplates
{
    public static bool Enabled => ColonyDefaultsMod.Settings.enableStorageTemplates;

    // targets: every selected stockpile or storage building's settings; saving uses the first.
    public static void OpenMenu(List<StorageSettings> targets)
    {
        StorageSettings first = targets[0];
        List<StorageTemplate> templates = TemplateLibrary.Storage.All.OrderBy(template => template.name).ToList();
        TemplateMenu.Open(
            Texts.Get("ColonyDefaults_StorageTemplates"),
            "ColonyDefaults_StorageTemplateSave".Translate(),
            null,
            name => Save(name, first),
            OwnerLabel(first),
            templates,
            template => "ColonyDefaults_StorageTemplateLoad".Translate(template.name),
            _ => null,
            template => Load(template, targets));
    }

    private static string OwnerLabel(StorageSettings settings)
    {
        return settings.owner switch
        {
            ISlotGroupParent parent => parent.SlotYielderLabel(),
            Thing thing => thing.LabelCap,
            _ => string.Empty
        };
    }

    private static void Save(string name, StorageSettings settings)
    {
        TemplateLibrary.Storage.Put(new StorageTemplate { name = name, filter = FilterRecord.Capture(settings.filter), priority = settings.Priority });
        Messages.Message("ColonyDefaults_StorageTemplateSaved".Translate(name), MessageTypeDefOf.SilentInput, historical: false);
    }

    // Builds each result on a spare copy and copies it in once, as the game's own paste does.
    private static void Load(StorageTemplate template, List<StorageSettings> targets)
    {
        foreach (StorageSettings target in targets)
        {
            StorageSettings copy = new StorageSettings();
            copy.CopyFrom(target);
            template.filter.Restore(copy.filter, target.owner?.GetParentStoreSettings()?.filter);
            copy.Priority = template.priority;
            target.CopyFrom(copy);
        }

        Messages.Message("ColonyDefaults_StorageTemplateLoaded".Translate(template.name), MessageTypeDefOf.SilentInput, historical: false);
    }
}
