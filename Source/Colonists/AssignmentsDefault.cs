using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ColonyDefaults.Colonists;

public class AssignmentsDefault : PawnDefault
{
    private static ColonyDefaultsSettings Settings => ColonyDefaultsMod.Settings;

    public override bool Enabled => Settings.applyDefaultAssignments;

    public override string Key => "Assignments";

    private static AssignDefaults? Get(bool slave) => slave ? Settings.defaultAssignmentsSlave : Settings.defaultAssignments;

    public override bool IsSet(bool slave) => Get(slave) != null;

    public override bool CanUse(Pawn pawn)
    {
        return NewColonistDefaults.IsColonyHumanlike(pawn) && pawn.outfits != null && Current.Game != null;
    }

    // A prisoner being enslaved keeps the slave medical default the game gives them.
    public void ApplyToJoiner(Pawn pawn, bool includeMedicalCare)
    {
        if (!Enabled || !NewColonistDefaults.GetsJoinDefaults(pawn))
        {
            return;
        }

        bool slave = NewColonistDefaults.JoinsAsSlave(pawn) && IsSet(true);
        if (IsSet(slave) && CanUse(pawn))
        {
            Load(pawn, slave, includeMedicalCare);
        }
    }

    // Runs for every Assign tab row each frame: reads the pawn directly and never creates stock entries.
    public override bool Matches(Pawn pawn, bool slave)
    {
        AssignDefaults? defaults = Get(slave);
        if (defaults == null || !CanUse(pawn))
        {
            return false;
        }

        Pawn_PlayerSettings? settings = pawn.playerSettings;
        if (settings != null)
        {
            if (defaults.hostilityResponse is { } response && CanUse(pawn, response) && settings.hostilityResponse != response)
            {
                return false;
            }

            if (defaults.medicalCare is { } care && !pawn.IsSlave && settings.medCare != care)
            {
                return false;
            }
        }

        Game game = Current.Game;
        if (!SamePolicy(defaults.apparelPolicy, pawn.outfits.CurrentApparelPolicy, game.outfitDatabase.AllOutfits)
            || !SamePolicy(defaults.foodPolicy, pawn.foodRestriction?.CurrentFoodPolicy, game.foodRestrictionDatabase.AllFoodRestrictions)
            || !SamePolicy(defaults.drugPolicy, pawn.drugs?.CurrentPolicy, game.drugPolicyDatabase.AllPolicies)
            || !SamePolicy(defaults.readingPolicy, pawn.reading?.CurrentPolicy, game.readingPolicyDatabase.AllReadingPolicies))
        {
            return false;
        }

        if (pawn.inventoryStock != null)
        {
            List<InventoryStockGroupDef> groups = DefDatabase<InventoryStockGroupDef>.AllDefsListForReading;
            for (int i = 0; i < groups.Count; i++)
            {
                InventoryStockGroupDef group = groups[i];
                ReadStock(pawn.inventoryStock, group, out ThingDef? thing, out int count);
                if (defaults.stockCounts.TryGetValue(group.defName, out int savedCount) && ClampCount(group, savedCount) != count)
                {
                    return false;
                }

                if (defaults.stockThings.TryGetValue(group.defName, out string? savedThing)
                    && thing?.defName != savedThing
                    && CachedStockThing(defaults, group, savedThing) != null)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public override void SetFrom(Pawn pawn, bool slave)
    {
        Pawn_PlayerSettings? settings = pawn.playerSettings;
        AssignDefaults captured = new AssignDefaults
        {
            // Left out for a pawn who can't fight, whose only choices are ignore or flee.
            hostilityResponse = pawn.WorkTagIsDisabled(WorkTags.Violent) ? null : settings?.hostilityResponse,

            // A slave's medical care follows the game's slave default, not a colonist's.
            medicalCare = pawn.IsSlave ? null : settings?.medCare,

            apparelPolicy = pawn.outfits?.CurrentApparelPolicy?.label,
            foodPolicy = pawn.foodRestriction?.CurrentFoodPolicy?.label,
            drugPolicy = pawn.drugs?.CurrentPolicy?.label,
            readingPolicy = pawn.reading?.CurrentPolicy?.label
        };

        if (pawn.inventoryStock != null)
        {
            foreach (InventoryStockGroupDef group in DefDatabase<InventoryStockGroupDef>.AllDefsListForReading)
            {
                ReadStock(pawn.inventoryStock, group, out ThingDef? thing, out int count);
                if (thing != null)
                {
                    captured.stockThings[group.defName] = thing.defName;
                }

                captured.stockCounts[group.defName] = count;
            }
        }

        if (slave)
        {
            Settings.defaultAssignmentsSlave = captured;
        }
        else
        {
            Settings.defaultAssignments = captured;
        }

        ColonyDefaultsMod.Save();
    }

    public override void Load(Pawn pawn, bool slave)
    {
        Load(pawn, slave, true);
    }

    private void Load(Pawn pawn, bool slave, bool includeMedicalCare)
    {
        AssignDefaults? defaults = Get(slave);
        if (defaults == null || !CanUse(pawn))
        {
            return;
        }

        if (pawn.playerSettings != null)
        {
            if (defaults.hostilityResponse is { } response && CanUse(pawn, response))
            {
                pawn.playerSettings.hostilityResponse = response;
            }

            if (defaults.medicalCare is { } care && includeMedicalCare && !pawn.IsSlave)
            {
                pawn.playerSettings.medCare = care;
            }
        }

        Game game = Current.Game;
        ApparelPolicy? apparel = FindPolicy(game.outfitDatabase.AllOutfits, defaults.apparelPolicy);
        if (apparel != null)
        {
            pawn.outfits.CurrentApparelPolicy = apparel;
        }

        FoodPolicy? food = FindPolicy(game.foodRestrictionDatabase.AllFoodRestrictions, defaults.foodPolicy);
        if (food != null && pawn.foodRestriction != null)
        {
            pawn.foodRestriction.CurrentFoodPolicy = food;
        }

        DrugPolicy? drugs = FindPolicy(game.drugPolicyDatabase.AllPolicies, defaults.drugPolicy);
        if (drugs != null && pawn.drugs != null)
        {
            pawn.drugs.CurrentPolicy = drugs;
        }

        ReadingPolicy? reading = FindPolicy(game.readingPolicyDatabase.AllReadingPolicies, defaults.readingPolicy);
        if (reading != null && pawn.reading != null)
        {
            pawn.reading.CurrentPolicy = reading;
        }

        if (pawn.inventoryStock != null)
        {
            foreach (InventoryStockGroupDef group in DefDatabase<InventoryStockGroupDef>.AllDefsListForReading)
            {
                ReadStock(pawn.inventoryStock, group, out ThingDef? currentThing, out int currentCount);
                if (defaults.stockThings.TryGetValue(group.defName, out string? thingName))
                {
                    ThingDef? thing = UsableStockThing(group, thingName);
                    if (thing != null && thing != currentThing)
                    {
                        pawn.inventoryStock.SetThingForGroup(group, thing);
                    }
                }

                if (defaults.stockCounts.TryGetValue(group.defName, out int count) && ClampCount(group, count) != currentCount)
                {
                    pawn.inventoryStock.SetCountForGroup(group, count);
                }
            }
        }
    }

    public override void Clear(bool slave)
    {
        if (slave)
        {
            Settings.defaultAssignmentsSlave = null;
        }
        else
        {
            Settings.defaultAssignments = null;
        }

        ColonyDefaultsMod.Save();
    }

    // What the game reports for a group, without GetCurrentEntryFor storing a default entry on the pawn.
    private static void ReadStock(Pawn_InventoryStockTracker stock, InventoryStockGroupDef group, out ThingDef? thing, out int count)
    {
        if (stock.stockEntries.TryGetValue(group, out InventoryStockEntry? entry))
        {
            thing = entry.thingDef;
            count = entry.count;
        }
        else
        {
            thing = group.DefaultThingDef;
            count = group.min;
        }
    }

    private static int ClampCount(InventoryStockGroupDef group, int count)
    {
        return count < group.min ? group.min : count > group.max ? group.max : count;
    }

    private static ThingDef? UsableStockThing(InventoryStockGroupDef group, string defName)
    {
        ThingDef? thing = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
        return thing != null && group.thingDefs.Contains(thing) ? thing : null;
    }

    private static ThingDef? CachedStockThing(AssignDefaults defaults, InventoryStockGroupDef group, string defName)
    {
        if (!defaults.resolvedStockThings.TryGetValue(group.defName, out ThingDef? thing))
        {
            thing = UsableStockThing(group, defName);
            defaults.resolvedStockThings[group.defName] = thing;
        }

        return thing;
    }

    private static bool CanUse(Pawn pawn, HostilityResponseMode mode)
    {
        return mode != HostilityResponseMode.Attack || !pawn.WorkTagIsDisabled(WorkTags.Violent);
    }

    // A saved name this colony has no policy for can't apply, so it doesn't count as a mismatch.
    private static bool SamePolicy<T>(string? saved, Policy? current, List<T> policies) where T : Policy
    {
        return saved == null || current?.label == saved || FindPolicy(policies, saved) == null;
    }

    private static T? FindPolicy<T>(List<T> policies, string? label) where T : Policy
    {
        if (label == null)
        {
            return null;
        }

        for (int i = 0; i < policies.Count; i++)
        {
            if (policies[i].label == label)
            {
                return policies[i];
            }
        }

        return null;
    }
}
