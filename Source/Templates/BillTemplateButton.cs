using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

// Sits left of the vanilla paste button, past Better Workbench Management's copy and link buttons when it's active.
public static class BillTemplateButton
{
    private const float Gap = 4f;
    private const string BetterWorkbenchManagement = "falconne.BWM";
    private const string NiceBillTab = "Andromeda.NiceBillTab";

    private static readonly AccessTools.FieldRef<Vector2> WinSize = AccessTools.StaticFieldRefAccess<Vector2>(AccessTools.Field(typeof(ITab_Bills), "WinSize"));
    private static readonly AccessTools.FieldRef<float> PasteX = AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(ITab_Bills), "PasteX"));
    private static readonly AccessTools.FieldRef<float> PasteY = AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(ITab_Bills), "PasteY"));
    private static readonly AccessTools.FieldRef<float> PasteSize = AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(ITab_Bills), "PasteSize"));
    private static readonly AccessTools.FieldRef<InspectTabBase, Vector2> TabSize = AccessTools.FieldRefAccess<InspectTabBase, Vector2>("size");

    // Resolved on first draw, after the mod list is final; lives for the session.
    private static int layout = -1;

    private static int Layout
    {
        get
        {
            if (layout < 0)
            {
                layout = ModsConfig.IsActive(NiceBillTab) ? 2 : ModsConfig.IsActive(BetterWorkbenchManagement) ? 1 : 0;
            }

            return layout;
        }
    }

    public static void Draw(ITab_Bills tab, Building_WorkTable table)
    {
        float size = PasteSize();
        Rect rect = Layout == 2
            ? new Rect(TabSize(tab).x - 24f * 5f, 0f, 24f, 24f)
            : new Rect(WinSize().x - PasteX() - (size + Gap) * (Layout == 1 ? 3f : 1f), PasteY(), size, size);
        if (Mouse.IsOver(rect))
        {
            TooltipHandler.TipRegion(rect, Texts.BillTemplatesTip);
        }

        if (Widgets.ButtonImageFitted(rect, Icons.BillTemplates, Color.white))
        {
            Find.WindowStack.Add(new FloatMenu(Menu(table), Texts.BillTemplates));
        }
    }

    private static List<FloatMenuOption> Menu(Building_WorkTable table)
    {
        List<FloatMenuOption> options = new List<FloatMenuOption>();
        string saveLabel = "ColonyDefaults_TemplateSave".Translate();
        options.Add(table.billStack.Count == 0
            ? new FloatMenuOption(saveLabel + " (" + "ColonyDefaults_TemplateNoBills".Translate() + ")", null)
            : new FloatMenuOption(saveLabel, () => AskName(table)));

        List<BillTemplate> templates = BillTemplates.All
            .OrderByDescending(template => template.bench == table.def.defName)
            .ThenBy(template => template.name)
            .ToList();
        if (templates.Count == 0)
        {
            options.Add(new FloatMenuOption("ColonyDefaults_TemplateNone".Translate(), null));
            return options;
        }

        bool full = table.billStack.Count >= BillStack.MaxCount;
        foreach (BillTemplate template in templates)
        {
            int usable = BillTemplates.UsableCount(template, table);
            string label = "ColonyDefaults_TemplateLoad".Translate(template.name, usable, template.bills.Count);
            if (full)
            {
                options.Add(new FloatMenuOption(label + " (" + "ColonyDefaults_TemplateFull".Translate() + ")", null));
            }
            else if (usable == 0)
            {
                options.Add(new FloatMenuOption(label + " (" + "ColonyDefaults_TemplateNoneHere".Translate() + ")", null));
            }
            else
            {
                options.Add(new FloatMenuOption(label, () => BillTemplates.Load(template, table)));
            }
        }

        options.Add(new FloatMenuOption("ColonyDefaults_TemplateDelete".Translate(), () => Find.WindowStack.Add(new FloatMenu(DeleteMenu(templates)))));
        return options;
    }

    private static void AskName(Building_WorkTable table)
    {
        Find.WindowStack.Add(new Dialog_NameEntry(table.def.LabelCap, "ColonyDefaults_TemplateName".Translate(), name =>
        {
            if (BillTemplates.Named(name) == null)
            {
                BillTemplates.Save(name, table);
                return;
            }

            Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("ColonyDefaults_TemplateReplace".Translate(name), () => BillTemplates.Save(name, table), destructive: true));
        }));
    }

    private static List<FloatMenuOption> DeleteMenu(List<BillTemplate> templates)
    {
        List<FloatMenuOption> options = new List<FloatMenuOption>();
        foreach (BillTemplate template in templates)
        {
            options.Add(new FloatMenuOption(template.name, () => ConfirmDelete(template)));
        }

        return options;
    }

    public static void ConfirmDelete(BillTemplate template)
    {
        Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("ColonyDefaults_TemplateDeleteConfirm".Translate(template.name), () => BillTemplates.Delete(template), destructive: true));
    }
}
