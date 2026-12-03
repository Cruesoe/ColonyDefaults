using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults;

// The save, load and delete menu shared by the policy, storage and surgery template buttons.
public static class TemplateMenu
{
    public static void Open<T>(string title, string saveLabel, string? cantSave, Action<string> save, string defaultName, List<T> templates, Func<T, string> loadLabel, Func<T, string?> cantLoad, Action<T> load) where T : SavedTemplate
    {
        List<FloatMenuOption> options = new List<FloatMenuOption>
        {
            cantSave != null
                ? new FloatMenuOption(saveLabel + " (" + cantSave + ")", null)
                : new FloatMenuOption(saveLabel, () => AskName(defaultName, templates, save))
        };

        if (templates.Count == 0)
        {
            options.Add(new FloatMenuOption("ColonyDefaults_TemplateNone".Translate(), null));
        }
        else
        {
            foreach (T template in templates)
            {
                string label = loadLabel(template);
                string? reason = cantLoad(template);
                options.Add(reason != null
                    ? new FloatMenuOption(label + " (" + reason + ")", null)
                    : new FloatMenuOption(label, () => load(template)));
            }

            options.Add(new FloatMenuOption("ColonyDefaults_TemplateDelete".Translate(), () => Find.WindowStack.Add(new FloatMenu(DeleteMenu(templates)))));
        }

        Find.WindowStack.Add(new FloatMenu(options, title));
    }

    private static void AskName<T>(string defaultName, List<T> templates, Action<string> save) where T : SavedTemplate
    {
        Find.WindowStack.Add(new Dialog_NameEntry(defaultName, "ColonyDefaults_TemplateName".Translate(), name =>
        {
            if (!templates.Any(template => template.name == name))
            {
                save(name);
                return;
            }

            Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("ColonyDefaults_TemplateReplaceAny".Translate(name), () => save(name), destructive: true));
        }));
    }

    private static List<FloatMenuOption> DeleteMenu<T>(List<T> templates) where T : SavedTemplate
    {
        List<FloatMenuOption> options = new List<FloatMenuOption>();
        foreach (T template in templates)
        {
            options.Add(new FloatMenuOption(template.name, () => TemplateLibrary.ConfirmDelete(template)));
        }

        return options;
    }
}
