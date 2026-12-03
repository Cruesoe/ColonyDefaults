using ColonyDefaults.Templates;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(ITab_Bills), "FillTab")]
public static class Patch_ITab_Bills_FillTab
{
    public static void Postfix(ITab_Bills __instance)
    {
        if (ColonyDefaultsMod.Settings.enableBillTemplates && Find.Selector.SingleSelectedThing is Building_WorkTable table)
        {
            BillTemplateButton.Draw(__instance, table);
        }
    }
}
