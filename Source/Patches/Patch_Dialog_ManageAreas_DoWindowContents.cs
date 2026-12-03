using ColonyDefaults.Colony;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(Dialog_ManageAreas), nameof(Dialog_ManageAreas.DoWindowContents))]
public static class Patch_Dialog_ManageAreas_DoWindowContents
{
    public static void Postfix(Rect inRect, Map ___map)
    {
        if (AreaDefaults.Enabled && ___map != null)
        {
            AreaDefaults.DrawButton(inRect, ___map);
        }
    }
}
