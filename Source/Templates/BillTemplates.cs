using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

public static class BillTemplates
{
    public static void OpenMenu(Building_WorkTable table)
    {
        List<BillTemplate> templates = TemplateLibrary.Bills.All
            .OrderByDescending(template => template.bench == table.def.defName)
            .ThenBy(template => template.name)
            .ToList();
        bool full = table.billStack.Count >= BillStack.MaxCount;
        TemplateMenu.Open(
            Texts.Get("ColonyDefaults_BillTemplates"),
            "ColonyDefaults_TemplateSave".Translate(),
            table.billStack.Count == 0 ? "ColonyDefaults_TemplateNoBills".Translate().ToString() : null,
            name => Save(name, table),
            table.def.LabelCap,
            templates,
            template => "ColonyDefaults_TemplateLoad".Translate(template.name, UsableCount(template, table), template.bills.Count),
            template => full ? "ColonyDefaults_TemplateFull".Translate().ToString() : UsableCount(template, table) == 0 ? "ColonyDefaults_TemplateNoneHere".Translate().ToString() : null,
            template => Load(template, table));
    }

    private static void Save(string name, Building_WorkTable table)
    {
        BillTemplate template = new BillTemplate { name = name, bench = table.def.defName };
        foreach (Bill bill in table.billStack.Bills)
        {
            if (!bill.deleted && bill.recipe != null)
            {
                template.bills.Add(Capture(bill));
            }
        }

        TemplateLibrary.Bills.Put(template);
        Messages.Message("ColonyDefaults_TemplateSaved".Translate(name, template.bills.Count), MessageTypeDefOf.SilentInput, historical: false);
    }

    private static bool Usable(BillRecord record, Building_WorkTable table, out RecipeDef? recipe)
    {
        recipe = DefDatabase<RecipeDef>.GetNamedSilentFail(record.recipe);
        return recipe != null && table.def.AllRecipes.Contains(recipe) && recipe.AvailableNow && recipe.AvailableOnNow(table);
    }

    private static int UsableCount(BillTemplate template, Building_WorkTable table)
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
    private static void Load(BillTemplate template, Building_WorkTable table)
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
            record.ingredients = FilterRecord.Capture(bill.ingredientFilter);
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
        if (bill.ingredientFilter != null)
        {
            record.ingredients.Restore(bill.ingredientFilter, bill.recipe.fixedIngredientFilter);
        }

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
