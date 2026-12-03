using ColonyDefaults.Colony;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(Designator_ZoneAdd_Growing), "MakeNewZone")]
public static class Patch_Designator_ZoneAdd_Growing_MakeNewZone
{
    public static void Postfix(Zone __result)
    {
        if (__result is Zone_Growing zone)
        {
            PlantDefault.Apply(zone, Find.CurrentMap);
        }
    }
}
