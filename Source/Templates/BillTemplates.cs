using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ColonyDefaults;

public static class BillTemplates
{
    public static List<BillTemplate> All => ColonyDefaultsMod.Settings.billTemplates;

    // Bumped whenever a template is saved or deleted, so cached labels know to rebuild.
    public static int Revision;

    public static BillTemplate? Named(string name)
    {
        for (int i = 0; i < All.Count; i++)
        {
            if (All[i].name == name)
            {
                return All[i];
            }
        }

        return null;
    }

    public static void Save(string name, Building_WorkTable table)
    {
        BillTemplate template = new BillTemplate { name = name, bench = table.def.defName };
        foreach (Bill bill in table.billStack.Bills)
        {
            if (!bill.deleted && bill.recipe != null)
            {
                template.bills.Add(Capture(bill));
            }
        }

        BillTemplate? existing = Named(name);
        if (existing != null)
        {
            All[All.IndexOf(existing)] = template;
        }
        else
        {
            All.Add(template);
        }

        Revision++;
        ColonyDefaultsMod.Save();
        Messages.Message("ColonyDefaults_TemplateSaved".Translate(name, template.bills.Count), MessageTypeDefOf.SilentInput, historical: false);
    }

    public static void Delete(BillTemplate template)
    {
        All.Remove(template);
        Revision++;
        ColonyDefaultsMod.Save();
    }

    public static bool Usable(BillRecord record, Building_WorkTable table, out RecipeDef? recipe)
    {
        recipe = DefDatabase<RecipeDef>.GetNamedSilentFail(record.recipe);
        return recipe != null && table.def.AllRecipes.Contains(recipe) && recipe.AvailableNow && recipe.AvailableOnNow(table);
    }

    public static int UsableCount(BillTemplate template, Building_WorkTable table)
    {
        int count = 0;
        foreach (BillRecord record in template.bills)
        {
            if (Usable(record, table, out _))
            {
                count++;
            }
        }

        return count;
    }

    // Appends after the bench's own bills; bills the bench can't make, or past the bill limit, are skipped and named.
    public static void Load(BillTemplate template, Building_WorkTable table)
    {
        int added = 0;
        List<string> skipped = new List<string>();
        foreach (BillRecord record in template.bills)
        {
            if (!Usable(record, table, out RecipeDef? recipe) || table.billStack.Count >= BillStack.MaxCount)
            {
                skipped.Add(record.customName ?? recipe?.LabelCap ?? record.recipe);
                continue;
            }

            Bill bill = recipe!.MakeNewBill();
            Restore(bill, record, table);
            table.billStack.AddBill(bill);
            added++;
        }

        string text = "ColonyDefaults_TemplateLoaded".Translate(added, template.name);
        if (skipped.Count > 0)
        {
            text += " " + "ColonyDefaults_TemplateSkipped".Translate(skipped.ToCommaList());
        }

        Messages.Message(text, added > 0 ? MessageTypeDefOf.SilentInput : MessageTypeDefOf.RejectInput, historical: false);
    }

    private static BillRecord Capture(Bill bill)
    {
        BillRecord record = new BillRecord
        {
            recipe = bill.recipe.defName,
            suspended = bill.suspended,
            ingredientSearchRadius = bill.ingredientSearchRadius,
            allowedSkillRange = bill.allowedSkillRange,
            slavesOnly = bill.SlavesOnly,
            mechsOnly = bill.MechsOnly,
            nonMechsOnly = bill.NonMechsOnly,
            style = bill.style?.defName,
            globalStyle = bill.globalStyle
        };

        if (bill.ingredientFilter != null)
        {
            foreach (ThingDef def in bill.ingredientFilter.AllowedThingDefs)
            {
                record.allowedIngredients.Add(def.defName);
            }

            foreach (SpecialThingFilterDef special in DefDatabase<SpecialThingFilterDef>.AllDefsListForReading)
            {
                record.specialFilters[special.defName] = bill.ingredientFilter.Allows(special);
            }

            record.filterHitPoints = bill.ingredientFilter.AllowedHitPointsPercents;
            record.filterQuality = bill.ingredientFilter.AllowedQualityLevels;
        }

        if (bill is Bill_Production production)
        {
            if (production.RenamableLabel != production.BaseLabel)
            {
                record.customName = production.RenamableLabel;
            }

            record.repeatMode = production.repeatMode?.defName;
            record.repeatCount = production.repeatCount;
            record.targetCount = production.targetCount;
            record.pauseWhenSatisfied = production.pauseWhenSatisfied;
            record.unpauseWhenYouHave = production.unpauseWhenYouHave;
            record.includeEquipped = production.includeEquipped;
            record.includeTainted = production.includeTainted;
            record.hpRange = production.hpRange;
            record.qualityRange = production.qualityRange;
            record.limitToAllowedStuff = production.limitToAllowedStuff;
            record.storeMode = production.GetStoreMode()?.defName;
            record.storeGroup = GroupLabel(production.GetSlotGroup());
            record.includeGroup = GroupLabel(production.GetIncludeSlotGroup());
        }

        return record;
    }

    private static void Restore(Bill bill, BillRecord record, Building_WorkTable table)
    {
        bill.suspended = record.suspended;
        bill.ingredientSearchRadius = record.ingredientSearchRadius;
        bill.allowedSkillRange = record.allowedSkillRange;
        if (record.slavesOnly)
        {
            bill.SetAnySlaveRestriction();
        }
        else if (record.mechsOnly)
        {
            bill.SetAnyMechRestriction();
        }
        else if (record.nonMechsOnly)
        {
            bill.SetAnyNonMechRestriction();
        }

        ThingStyleDef? style = record.style != null ? DefDatabase<ThingStyleDef>.GetNamedSilentFail(record.style) : null;
        if (style != null)
        {
            bill.style = style;
        }

        bill.globalStyle = record.globalStyle;
        RestoreFilter(bill, record);

        if (bill is not Bill_Production production || record.repeatMode == null)
        {
            return;
        }

        if (record.customName != null)
        {
            production.RenamableLabel = record.customName;
        }

        production.repeatMode = DefDatabase<BillRepeatModeDef>.GetNamedSilentFail(record.repeatMode) ?? production.repeatMode;
        production.repeatCount = record.repeatCount;
        production.targetCount = record.targetCount;
        production.pauseWhenSatisfied = record.pauseWhenSatisfied;
        production.unpauseWhenYouHave = record.unpauseWhenYouHave;
        production.includeEquipped = record.includeEquipped;
        production.includeTainted = record.includeTainted;
        production.hpRange = record.hpRange;
        production.qualityRange = record.qualityRange;
        production.limitToAllowedStuff = record.limitToAllowedStuff;

        BillStoreModeDef? storeMode = record.storeMode != null ? DefDatabase<BillStoreModeDef>.GetNamedSilentFail(record.storeMode) : null;
        if (storeMode == BillStoreModeDefOf.SpecificStockpile)
        {
            ISlotGroup? group = FindGroup(table, record.storeGroup);
            if (group != null && production.recipe.WorkerCounter.CanPossiblyStore(production, group))
            {
                production.SetStoreMode(storeMode, group);
            }
        }
        else if (storeMode != null)
        {
            production.SetStoreMode(storeMode);
        }

        ISlotGroup? include = FindGroup(table, record.includeGroup);
        if (include != null)
        {
            production.SetIncludeGroup(include);
        }
    }

    private static void RestoreFilter(Bill bill, BillRecord record)
    {
        ThingFilter? filter = bill.ingredientFilter;
        if (filter == null)
        {
            return;
        }

        HashSet<string> wanted = new HashSet<string>(record.allowedIngredients);
        foreach (ThingDef def in new List<ThingDef>(filter.AllowedThingDefs))
        {
            if (!wanted.Contains(def.defName))
            {
                filter.SetAllow(def, false);
            }
        }

        ThingFilter? fixedFilter = bill.recipe.fixedIngredientFilter;
        foreach (string defName in record.allowedIngredients)
        {
            ThingDef? def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def != null && (fixedFilter == null || fixedFilter.Allows(def)))
            {
                filter.SetAllow(def, true);
            }
        }

        foreach (KeyValuePair<string, bool> entry in record.specialFilters)
        {
            SpecialThingFilterDef? special = DefDatabase<SpecialThingFilterDef>.GetNamedSilentFail(entry.Key);
            if (special != null)
            {
                filter.SetAllow(special, entry.Value);
            }
        }

        filter.AllowedHitPointsPercents = record.filterHitPoints;
        filter.AllowedQualityLevels = record.filterQuality;
    }

    private static string? GroupLabel(ISlotGroup? group)
    {
        return group == null ? null : SlotGroup.GetGroupLabel(group);
    }

    private static ISlotGroup? FindGroup(Building_WorkTable table, string? label)
    {
        if (label == null || table.Map == null)
        {
            return null;
        }

        foreach (SlotGroup slotGroup in table.Map.haulDestinationManager.AllGroupsListInPriorityOrder)
        {
            ISlotGroup group = slotGroup.StorageGroup != null ? slotGroup.StorageGroup : slotGroup;
            if (SlotGroup.GetGroupLabel(group) == label)
            {
                return group;
            }
        }

        return null;
    }
}
