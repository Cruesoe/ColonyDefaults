using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults;

// The plant new growing zones start with, when it can be sown in the ground and its research is done; otherwise the game's own choice.
public static class PlantDefault
{
    private static ThingDef? cached;
    private static string? cachedName;

    public static ThingDef? Plant
    {
        get
        {
            string? name = ColonyDefaultsMod.Settings.defaultPlant;
            if (name != cachedName)
            {
                cachedName = name;
                cached = name != null ? DefDatabase<ThingDef>.GetNamedSilentFail(name) : null;
            }

            return cached;
        }
    }

    public static void Apply(Zone_Growing zone, Map? map)
    {
        ThingDef? plant = Plant;
        if (!ColonyDefaultsMod.Settings.applyPlantDefault || plant?.plant == null || map == null || !plant.plant.sowTags.Contains("Ground") || !Command_SetPlantToGrow.IsPlantAvailable(plant, map))
        {
            return;
        }

        zone.SetPlantDefToGrow(plant);
    }

    // Every plant that can be sown in a growing zone, by label; built when the choice opens.
    public static List<ThingDef> Choices()
    {
        return DefDatabase<ThingDef>.AllDefsListForReading
            .Where(def => def.category == ThingCategory.Plant && def.plant != null && def.plant.sowTags.Contains("Ground"))
            .OrderBy(def => def.label)
            .ToList();
    }
}
