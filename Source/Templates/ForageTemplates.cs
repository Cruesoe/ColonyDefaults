using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

public static class ForageTemplates
{
    public static bool Enabled => ColonyDefaultsMod.Settings.enableForageTemplates && ForageSpots.Available;

    // targets: every selected forage spot; saving uses the first.
    public static void OpenMenu(List<Thing> targets)
    {
        Thing first = targets[0];
        List<ForageTemplate> templates = TemplateLibrary.Forage.All.OrderBy(template => template.name).ToList();
        TemplateMenu.Open(
            Texts.Get("ColonyDefaults_ForageTemplates"),
            "ColonyDefaults_ForageTemplateSave".Translate(),
            null,
            name => Save(name, first),
            first.LabelCap,
            templates,
            template => "ColonyDefaults_ForageTemplateLoad".Translate(template.name, ForageSpots.GrowingCount(first, template), template.Count),
            template => template.Count > 0 && ForageSpots.GrowingCount(first, template) == 0 ? "ColonyDefaults_ForageTemplateNoneHere".Translate().ToString() : null,
            template => Load(template, targets));
    }

    private static void Save(string name, Thing spot)
    {
        TemplateLibrary.Forage.Put(ForageSpots.Capture(spot, name));
        Messages.Message("ColonyDefaults_ForageTemplateSaved".Translate(name), MessageTypeDefOf.SilentInput, historical: false);
    }

    private static void Load(ForageTemplate template, List<Thing> targets)
    {
        int skipped = 0;
        foreach (Thing spot in targets)
        {
            skipped = System.Math.Max(skipped, template.Count - ForageSpots.GrowingCount(spot, template));
            ForageSpots.Restore(spot, template);
        }

        string text = "ColonyDefaults_ForageTemplateLoaded".Translate(template.name);
        if (skipped > 0)
        {
            text += " " + "ColonyDefaults_ForageTemplateSkipped".Translate(skipped);
        }

        Messages.Message(text, MessageTypeDefOf.SilentInput, historical: false);
    }
}
