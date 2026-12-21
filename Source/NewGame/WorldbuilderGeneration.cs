using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace ColonyDefaults.NewGame;

// Worldbuilder can generate a world from a preset without opening the world page; the defaults then fill what the preset doesn't save.
public static class WorldbuilderGeneration
{
    public static readonly Type? UtilityType = AccessTools.TypeByName("Worldbuilder.WorldGeneratorUtility");

    public static bool Available => UtilityType != null;

    // Set from Worldbuilder's call until the world it queued is generated or the world page opens.
    private static bool pending;
    private static bool presetTerrain;
    private static bool presetFactions;

    public static void Begin(object? preset)
    {
        pending = true;
        Traverse traverse = Traverse.Create(preset);
        presetTerrain = preset != null && traverse.Field("saveTerrain").GetValue<bool>() && traverse.Field("worldInfo").GetValue() != null;
        presetFactions = preset != null && traverse.Field("saveFactions").GetValue<bool>() && traverse.Field("savedFactionDefs").GetValue() != null;
    }

    public static void Clear() => pending = false;

    public static void Apply(
        ref float planetCoverage,
        ref OverallRainfall overallRainfall,
        ref OverallTemperature overallTemperature,
        ref OverallPopulation population,
        ref LandmarkDensity landmarkDensity,
        List<FactionDef>? factions,
        ref float pollution)
    {
        if (!pending)
        {
            return;
        }

        pending = false;
        WorldDefaults? defaults = ColonyDefaultsMod.Settings.worldDefaults;
        if (!NewGameDefaults.WorldEnabled || defaults == null)
        {
            return;
        }

        if (!presetTerrain)
        {
            planetCoverage = defaults.planetCoverage;
            overallRainfall = defaults.rainfall;
            overallTemperature = defaults.temperature;
            population = defaults.population;
            if (ModsConfig.OdysseyActive)
            {
                landmarkDensity = defaults.landmarkDensity;
            }

            if (ModsConfig.BiotechActive)
            {
                pollution = defaults.pollution;
            }
        }

        if (Find.GameInitData != null)
        {
            Find.GameInitData.mapSize = defaults.mapSize;
            Find.GameInitData.startingSeason = defaults.startingSeason;
        }

        if (!presetFactions && factions != null)
        {
            ApplyFactions(defaults, factions);
        }
    }

    // With no world page to offer them on, factions mods added since the default was saved are kept at the game's counts.
    private static void ApplyFactions(WorldDefaults defaults, List<FactionDef> factions)
    {
        List<FactionDef> gameFactions = new List<FactionDef>(factions);
        NewGameDefaults.ApplyFactions(factions, new List<FactionDef>());
        if (defaults.knownFactions == null)
        {
            return;
        }

        HashSet<string> known = new HashSet<string>(defaults.knownFactions);
        factions.AddRange(gameFactions.Where(f => f.displayInFactionSelection && !known.Contains(f.defName)));
    }
}
