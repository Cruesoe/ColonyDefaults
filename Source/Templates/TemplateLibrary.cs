using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

public static class TemplateLibrary
{
    public static readonly TemplateStore<BillTemplate> Bills = new TemplateStore<BillTemplate>(() => ColonyDefaultsMod.Settings.billTemplates);
    public static readonly TemplateStore<PolicyTemplate> Policies = new TemplateStore<PolicyTemplate>(() => ColonyDefaultsMod.Settings.policyTemplates);
    public static readonly TemplateStore<StorageTemplate> Storage = new TemplateStore<StorageTemplate>(() => ColonyDefaultsMod.Settings.storageTemplates);
    public static readonly TemplateStore<SurgeryTemplate> Surgery = new TemplateStore<SurgeryTemplate>(() => ColonyDefaultsMod.Settings.surgeryTemplates);
    public static readonly TemplateStore<ForageTemplate> Forage = new TemplateStore<ForageTemplate>(() => ColonyDefaultsMod.Settings.forageTemplates);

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
        rows.AddRange(Bills.All.OrderBy(template => template.name));
        rows.AddRange(Policies.All.OrderBy(template => template.kind).ThenBy(template => template.name));
        rows.AddRange(Storage.All.OrderBy(template => template.name));
        rows.AddRange(Surgery.All.OrderBy(template => template.name));
        rows.AddRange(Forage.All.OrderBy(template => template.name));
        foreach (SavedTemplate template in rows)
        {
            labels.Add(template.RowKey.Translate(template.name, template.Count));
        }
    }

    public static void Delete(SavedTemplate template)
    {
        if (!Bills.Remove(template) && !Policies.Remove(template) && !Storage.Remove(template) && !Surgery.Remove(template))
        {
            Forage.Remove(template);
        }
    }

    public static void ConfirmDelete(SavedTemplate template)
    {
        Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("ColonyDefaults_TemplateDeleteConfirmAny".Translate(template.name), () => Delete(template), destructive: true));
    }
}
