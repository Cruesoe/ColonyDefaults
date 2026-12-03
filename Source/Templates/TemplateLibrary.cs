using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults;

public static class TemplateLibrary
{
    public static readonly TemplateStore<PolicyTemplate> Policies = new TemplateStore<PolicyTemplate>(() => ColonyDefaultsMod.Settings.policyTemplates);
    public static readonly TemplateStore<StorageTemplate> Storage = new TemplateStore<StorageTemplate>(() => ColonyDefaultsMod.Settings.storageTemplates);
    public static readonly TemplateStore<SurgeryTemplate> Surgery = new TemplateStore<SurgeryTemplate>(() => ColonyDefaultsMod.Settings.surgeryTemplates);

    // Every saved template and its settings row label, rebuilt when a template is saved or deleted.
    private static readonly List<SavedTemplate> rows = new List<SavedTemplate>();
    private static readonly List<string> labels = new List<string>();
    private static int revision = -1;

    public static List<SavedTemplate> Rows
    {
        get
        {
            Rebuild();
            return rows;
        }
    }

    public static List<string> Labels
    {
        get
        {
            Rebuild();
            return labels;
        }
    }

    private static void Rebuild()
    {
        if (revision == SavedTemplate.Revision)
        {
            return;
        }

        revision = SavedTemplate.Revision;
        rows.Clear();
        labels.Clear();
        ColonyDefaultsSettings settings = ColonyDefaultsMod.Settings;
        rows.AddRange(settings.billTemplates.OrderBy(template => template.name));
        rows.AddRange(settings.policyTemplates.OrderBy(template => template.kind).ThenBy(template => template.name));
        rows.AddRange(settings.storageTemplates.OrderBy(template => template.name));
        rows.AddRange(settings.surgeryTemplates.OrderBy(template => template.name));
        foreach (SavedTemplate template in rows)
        {
            labels.Add(template.RowKey.Translate(template.name, template.Count));
        }
    }

    public static void Delete(SavedTemplate template)
    {
        if (template is BillTemplate bill)
        {
            BillTemplates.Delete(bill);
        }
        else if (!Policies.Remove(template) && !Storage.Remove(template))
        {
            Surgery.Remove(template);
        }
    }

    public static void ConfirmDelete(SavedTemplate template)
    {
        Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("ColonyDefaults_TemplateDeleteConfirmAny".Translate(template.name), () => Delete(template), destructive: true));
    }
}
