using System.Collections.Generic;
using System.Linq;
using ColonyDefaults.NewGame;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(Page_CreateWorldParams), nameof(Page_CreateWorldParams.DoWindowContents))]
public static class Patch_Page_CreateWorldParams_DoWindowContents
{
    public static void Postfix(
        Rect rect,
        float ___planetCoverage,
        OverallRainfall ___rainfall,
        OverallTemperature ___temperature,
        OverallPopulation ___population,
        LandmarkDensity ___landmarkDensity,
        float ___pollution,
        List<FactionDef> ___factions)
    {
        if (!NewGameDefaults.WorldEnabled)
        {
            return;
        }

        NewFactionOffer.OpenPending();

        Rect button = NewGameDefaults.ButtonRect(rect);
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_SetWorldDefaultTip"));
        if (!Widgets.ButtonText(button, Texts.Get("ColonyDefaults_SetAsDefault")))
        {
            return;
        }

        GameInitData? init = Find.GameInitData;
        ColonyDefaultsMod.Settings.worldDefaults = new WorldDefaults
        {
            planetCoverage = ___planetCoverage,
            rainfall = ___rainfall,
            temperature = ___temperature,
            population = ___population,
            landmarkDensity = ___landmarkDensity,
            pollution = ___pollution,
            mapSize = init?.mapSize ?? 250,
            startingSeason = init?.startingSeason ?? Season.Undefined,
            factions = (___factions ?? new List<FactionDef>())
                .Where(f => f.displayInFactionSelection)
                .Select(f => f.defName)
                .ToList(),
            knownFactions = NewFactionOffer.SelectableFactionNames()
        };
        NewGameDefaults.Saved();
    }
}
