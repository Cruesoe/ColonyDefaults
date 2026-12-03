using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ColonyDefaults;

// Every stockpile and storage building that shows the copy and paste settings buttons.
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
