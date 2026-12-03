using ColonyDefaults.Colony;
using HarmonyLib;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(AreaManager), nameof(AreaManager.AddStartingAreas))]
public static class Patch_AreaManager_AddStartingAreas
{
    public static void Postfix(AreaManager __instance)
    {
        AreaDefaults.Apply(__instance);
    }
}
