using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace ColonyDefaults;

[HarmonyPatch(typeof(Dialog_BillConfig), nameof(Dialog_BillConfig.DoWindowContents))]
public static class Patch_Dialog_BillConfig_DoWindowContents
{
    public static void Postfix(Rect inRect, Bill_Production ___bill)
    {
        if (NewBillDefaults.Enabled && ___bill != null)
        {
            NewBillDefaults.DrawButton(inRect, ___bill);
        }
    }
}
