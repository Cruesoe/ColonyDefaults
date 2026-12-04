using ColonyDefaults.Colony;
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(Dialog_MedicalDefaults), nameof(Dialog_MedicalDefaults.DoWindowContents))]
public static class Patch_Dialog_MedicalDefaults_DoWindowContents
{
    public static void Postfix(Rect inRect)
    {
        if (MedicalDefaults.Enabled)
        {
            MedicalDefaults.DrawButton(inRect);
        }
    }
}
