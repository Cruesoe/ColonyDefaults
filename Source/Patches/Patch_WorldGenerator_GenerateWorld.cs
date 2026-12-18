using System.Collections.Generic;
using ColonyDefaults.NewGame;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;

namespace ColonyDefaults.Patches;

// Acts only on a world Worldbuilder generates from a preset without the world page.
[HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GenerateWorld))]
public static class Patch_WorldGenerator_GenerateWorld
{
    public static bool Prepare() => WorldbuilderGeneration.Available;

    public static void Prefix(
        ref float planetCoverage,
        ref OverallRainfall overallRainfall,
        ref OverallTemperature overallTemperature,
        ref OverallPopulation population,
        ref LandmarkDensity landmarkDensity,
        List<FactionDef> factions,
        ref float pollution)
    {
        WorldbuilderGeneration.Apply(ref planetCoverage, ref overallRainfall, ref overallTemperature, ref population, ref landmarkDensity, factions, ref pollution);
    }
}
