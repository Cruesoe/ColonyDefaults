using ColonyDefaults.Templates;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(HealthCardUtility), "DrawMedOperationsTab")]
public static class Patch_HealthCardUtility_DrawMedOperationsTab
{
    public static void Postfix(Rect leftRect, Thing thingForMedBills, float __result)
    {
        if (SurgeryTemplates.Enabled && thingForMedBills is Pawn pawn && pawn.BillStack != null)
        {
            SurgeryTemplates.DrawButton(leftRect, __result, pawn);
        }
    }
}
