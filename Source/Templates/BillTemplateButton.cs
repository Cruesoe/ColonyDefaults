using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Templates;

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

    // Resolved on first draw, after the mod list is final.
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
            TooltipHandler.TipRegion(rect, Texts.Get("ColonyDefaults_BillTemplatesTip"));
        }

        if (Widgets.ButtonImageFitted(rect, Icons.BillTemplates, Color.white))
        {
            BillTemplates.OpenMenu(table);
        }
    }
}
