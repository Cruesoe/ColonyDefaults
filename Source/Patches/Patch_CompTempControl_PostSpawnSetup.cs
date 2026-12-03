using ColonyDefaults.Colony;
using HarmonyLib;
using RimWorld;

namespace ColonyDefaults.Patches;

// Only a building that has never had a target temperature; reinstalled and loaded ones keep theirs.
[HarmonyPatch(typeof(CompTempControl), nameof(CompTempControl.PostSpawnSetup))]
public static class Patch_CompTempControl_PostSpawnSetup
{
    private const float Unset = -2000f;

    public static void Prefix(CompTempControl __instance, ref bool __state)
    {
        __state = __instance.TargetTemperature < Unset;
    }

    public static void Postfix(CompTempControl __instance, bool respawningAfterLoad, bool __state)
    {
        if (__state && !respawningAfterLoad)
        {
            TemperatureDefaults.Apply(__instance);
        }
    }
}
