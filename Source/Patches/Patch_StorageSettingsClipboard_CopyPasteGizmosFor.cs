using System.Collections.Generic;
using ColonyDefaults.Templates;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(StorageSettingsClipboard), nameof(StorageSettingsClipboard.CopyPasteGizmosFor))]
public static class Patch_StorageSettingsClipboard_CopyPasteGizmosFor
{
    public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, StorageSettings s)
    {
        foreach (Gizmo gizmo in __result)
        {
            yield return gizmo;
        }

        if (StorageTemplates.Enabled && s != null)
        {
            yield return new Command_StorageTemplates(s);
        }
    }
}
