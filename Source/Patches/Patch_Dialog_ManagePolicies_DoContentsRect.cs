using System.Collections.Generic;
using System.Reflection;
using ColonyDefaults.Templates;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Patches;

// Each policy window's own override, since the shared generic base method can't be patched per window.
[HarmonyPatch]
public static class Patch_Dialog_ManagePolicies_DoContentsRect
{
    public static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(Dialog_ManageApparelPolicies), "DoContentsRect");
        yield return AccessTools.Method(typeof(Dialog_ManageFoodPolicies), "DoContentsRect");
        yield return AccessTools.Method(typeof(Dialog_ManageDrugPolicies), "DoContentsRect");
        yield return AccessTools.Method(typeof(Dialog_ManageReadingPolicies), "DoContentsRect");
    }

    public static void Postfix(Window __instance, Rect rect)
    {
        if (PolicyTemplates.Enabled)
        {
            PolicyTemplates.DrawButton(__instance, rect);
        }
    }
}
