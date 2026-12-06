using System.Collections.Generic;
using System.Reflection;
using ColonyDefaults.Templates;
using HarmonyLib;
using Verse;

namespace ColonyDefaults.Patches;

// Automatic Foraging's forage spot copy and paste buttons; skipped without that mod.
[HarmonyPatch]
public static class Patch_ForageSpotClipboard_CopyPasteGizmosFor
{
    public static bool Prepare() => ForageSpots.Available;

    public static MethodBase TargetMethod() => AccessTools.Method(ForageSpots.ClipboardType!,"CopyPasteGizmosFor");

    public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result, Thing spot)
    {
        foreach (Gizmo gizmo in __result)
        {
            yield return gizmo;
        }

        if (ForageTemplates.Enabled && spot != null)
        {
            yield return new Command_ForageTemplates(spot);
        }
    }
}
