using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

// Automatic Foraging's forage spot, reached by reflection; inert without that mod.
public static class ForageSpots
{
    public static readonly Type? ClipboardType = AccessTools.TypeByName("AutomaticForaging.ForageSpotClipboard");

    private static readonly Type? spotType = AccessTools.TypeByName("AutomaticForaging.Building_ForageSpot");
    private static readonly PropertyInfo? plantFilter = Property("PlantFilter");
    private static readonly PropertyInfo? fixedPlantFilter = Property("FixedPlantFilter");
    private static readonly FieldInfo? repeatMode = Field("repeatMode");
    private static readonly FieldInfo? repeatCount = Field("repeatCount");
    private static readonly FieldInfo? targetCount = Field("targetCount");
    private static readonly FieldInfo? pauseWhenSatisfied = Field("pauseWhenSatisfied");
    private static readonly FieldInfo? unpauseWhenYouHave = Field("unpauseWhenYouHave");
    private static readonly FieldInfo? gatherRadius = Field("gatherRadius");
    private static readonly FieldInfo? storeAtSpot = Field("storeAtSpot");
    private static readonly FieldInfo? storeMode = Field("storeMode");
    private static readonly FieldInfo? storeGroup = Field("storeGroup");
    private static readonly FieldInfo? includeGroup = Field("includeGroup");
    private static readonly MethodInfo? setStoreAtSpot = Method("SetStoreAtSpot");
    private static readonly MethodInfo? setStoreMode = Method("SetStoreMode");
    private static readonly MethodInfo? setIncludeGroup = Method("SetIncludeGroup");
    private static readonly MethodInfo? notifySettingsChanged = Method("Notify_SettingsChanged");

    public static readonly bool Available = ClipboardType != null && AccessTools.Method(ClipboardType, "CopyPasteGizmosFor") != null
        && plantFilter != null && fixedPlantFilter != null && repeatMode != null && repeatCount != null && targetCount != null
        && pauseWhenSatisfied != null && unpauseWhenYouHave != null && gatherRadius != null && storeAtSpot != null && storeMode != null
        && storeGroup != null && includeGroup != null && setStoreAtSpot != null && setStoreMode != null && setIncludeGroup != null
        && notifySettingsChanged != null;

    private static PropertyInfo? Property(string name) => spotType != null ? AccessTools.Property(spotType, name) : null;

    private static FieldInfo? Field(string name) => spotType != null ? AccessTools.Field(spotType, name) : null;

    private static MethodInfo? Method(string name) => spotType != null ? AccessTools.Method(spotType, name) : null;

    public static ForageTemplate Capture(Thing spot, string name)
    {
        return new ForageTemplate
        {
            name = name,
            plants = FilterRecord.Capture(PlantFilter(spot)),
            repeatMode = ((BillRepeatModeDef?)repeatMode!.GetValue(spot))?.defName,
            repeatCount = (int)repeatCount!.GetValue(spot)!,
            targetCount = (int)targetCount!.GetValue(spot)!,
            pauseWhenSatisfied = (bool)pauseWhenSatisfied!.GetValue(spot)!,
            unpauseWhenYouHave = (int)unpauseWhenYouHave!.GetValue(spot)!,
            gatherRadius = (float)gatherRadius!.GetValue(spot)!,
            storeAtSpot = (bool)storeAtSpot!.GetValue(spot)!,
            storeMode = ((BillStoreModeDef?)storeMode!.GetValue(spot))?.defName,
            storeGroup = SlotGroupLabels.Label((ISlotGroup?)storeGroup!.GetValue(spot)),
            includeGroup = SlotGroupLabels.Label((ISlotGroup?)includeGroup!.GetValue(spot))
        };
    }

    // Plants that don't grow on the spot's map are left out; a stockpile not found by name falls back to the best stockpile.
    public static void Restore(Thing spot, ForageTemplate template)
    {
        template.plants.Restore(PlantFilter(spot), GrowsHere(spot));
        BillRepeatModeDef? mode = template.repeatMode != null ? DefDatabase<BillRepeatModeDef>.GetNamedSilentFail(template.repeatMode) : null;
        if (mode != null)
        {
            repeatMode!.SetValue(spot, mode);
        }

        repeatCount!.SetValue(spot, template.repeatCount);
        targetCount!.SetValue(spot, template.targetCount);
        pauseWhenSatisfied!.SetValue(spot, template.pauseWhenSatisfied);
        unpauseWhenYouHave!.SetValue(spot, template.unpauseWhenYouHave);
        gatherRadius!.SetValue(spot, template.gatherRadius);

        BillStoreModeDef? store = template.storeMode != null ? DefDatabase<BillStoreModeDef>.GetNamedSilentFail(template.storeMode) : null;
        if (template.storeAtSpot)
        {
            setStoreAtSpot!.Invoke(spot, null);
        }
        else if (store == BillStoreModeDefOf.SpecificStockpile)
        {
            ISlotGroup? group = SlotGroupLabels.Find(spot.Map, template.storeGroup);
            setStoreMode!.Invoke(spot, group != null ? new object[] { store, group } : new object?[] { BillStoreModeDefOf.BestStockpile, null });
        }
        else if (store != null)
        {
            setStoreMode!.Invoke(spot, new object?[] { store, null });
        }

        setIncludeGroup!.Invoke(spot, new object?[] { SlotGroupLabels.Find(spot.Map, template.includeGroup) });
        notifySettingsChanged!.Invoke(spot, null);
    }

    // How many of the template's plants grow on the spot's map.
    public static int GrowingCount(Thing spot, ForageTemplate template)
    {
        ThingFilter? grows = GrowsHere(spot);
        int count = 0;
        foreach (string defName in template.plants.allowed)
        {
            ThingDef? def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def != null && grows != null && grows.Allows(def))
            {
                count++;
            }
        }

        return count;
    }

    private static ThingFilter PlantFilter(Thing spot) => (ThingFilter)plantFilter!.GetValue(spot)!;

    private static ThingFilter? GrowsHere(Thing spot) => (ThingFilter?)fixedPlantFilter!.GetValue(spot);
}
