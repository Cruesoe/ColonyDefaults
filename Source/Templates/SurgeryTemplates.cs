using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

public static class SurgeryTemplates
{
    // Matches the operations tab's Add bill button.
    private const float AddBillWidth = 150f;
    private const float ButtonSize = 29f;

    public static bool Enabled => ColonyDefaultsMod.Settings.enableSurgeryTemplates;

    public static void DrawButton(Rect leftRect, float y, Pawn pawn)
    {
        Rect button = new Rect(leftRect.x - 9f + AddBillWidth + 6f, y, ButtonSize, ButtonSize);
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_SurgeryTemplatesTip"));
        if (Widgets.ButtonImageFitted(button, Icons.BillTemplates, Color.white))
        {
            OpenMenu(pawn);
        }
    }

    public static void OpenMenu(Pawn pawn)
    {
        List<SurgeryTemplate> templates = TemplateLibrary.Surgery.All.OrderBy(template => template.name).ToList();
        bool full = pawn.BillStack.Count >= BillStack.MaxCount;
        TemplateMenu.Open(
            Texts.Get("ColonyDefaults_SurgeryTemplates"),
            "ColonyDefaults_SurgeryTemplateSave".Translate(),
            pawn.BillStack.Count == 0 ? "ColonyDefaults_NoOperations".Translate().ToString() : null,
            name => Save(name, pawn),
            pawn.LabelShort,
            templates,
            template => "ColonyDefaults_SurgeryTemplateLoad".Translate(template.name, UsableCount(template, pawn), template.operations.Count),
            template => full ? "ColonyDefaults_TemplateFull".Translate().ToString() : UsableCount(template, pawn) == 0 ? "ColonyDefaults_SurgeryNoneHere".Translate().ToString() : null,
            template => Load(template, pawn));
    }

    private static void Save(string name, Pawn pawn)
    {
        SurgeryTemplate template = new SurgeryTemplate { name = name };
        foreach (Bill bill in pawn.BillStack.Bills)
        {
            if (bill is Bill_Medical medical && !medical.deleted && medical.recipe != null)
            {
                template.operations.Add(new SurgeryRecord
                {
                    recipe = medical.recipe.defName,
                    part = medical.Part?.def.defName,
                    partLabel = medical.Part?.Label,
                    suspended = medical.suspended
                });
            }
        }

        TemplateLibrary.Surgery.Put(template);
        Messages.Message("ColonyDefaults_SurgeryTemplateSaved".Translate(template.operations.Count, name), MessageTypeDefOf.SilentInput, historical: false);
    }

    private static int UsableCount(SurgeryTemplate template, Pawn pawn)
    {
        int count = 0;
        List<BodyPartRecord> used = new List<BodyPartRecord>();
        foreach (SurgeryRecord record in template.operations)
        {
            if (Usable(record, pawn, used, out _, out _))
            {
                count++;
            }
        }

        return count;
    }

    // The same checks the operations tab's Add bill menu makes; operations that need a choice from the player (xenogerms) are skipped. used holds parts already taken by earlier operations in the template.
    private static bool Usable(SurgeryRecord record, Pawn pawn, List<BodyPartRecord> used, out RecipeDef? recipe, out BodyPartRecord? part)
    {
        part = null;
        recipe = DefDatabase<RecipeDef>.GetNamedSilentFail(record.recipe);
        if (recipe == null || !pawn.def.AllRecipes.Contains(recipe) || !recipe.AvailableNow || recipe.Worker is Recipe_ImplantXenogerm || !recipe.Worker.AvailableReport(pawn).Accepted)
        {
            return false;
        }

        if (!recipe.targetsBodyPart)
        {
            return recipe.addsHediff == null || !pawn.health.hediffSet.HasHediff(recipe.addsHediff);
        }

        if (record.part == null)
        {
            return false;
        }

        BodyPartRecord? sameDef = null;
        foreach (BodyPartRecord candidate in recipe.Worker.GetPartsToApplyOn(pawn, recipe))
        {
            if (candidate.def.defName != record.part || used.Contains(candidate) || !recipe.AvailableOnNow(pawn, candidate))
            {
                continue;
            }

            if (candidate.Label == record.partLabel)
            {
                part = candidate;
                break;
            }

            sameDef ??= candidate;
        }

        part ??= sameDef;
        if (part == null)
        {
            return false;
        }

        used.Add(part);
        return true;
    }

    // Appends after the pawn's own operations, past the bill limit nothing is added.
    private static void Load(SurgeryTemplate template, Pawn pawn)
    {
        int added = 0;
        List<string> skipped = new List<string>();
        List<BodyPartRecord> used = new List<BodyPartRecord>();
        foreach (SurgeryRecord record in template.operations)
        {
            if (pawn.BillStack.Count >= BillStack.MaxCount || !Usable(record, pawn, used, out RecipeDef? recipe, out BodyPartRecord? part))
            {
                RecipeDef? def = DefDatabase<RecipeDef>.GetNamedSilentFail(record.recipe);
                skipped.Add(def?.LabelCap ?? record.recipe);
                continue;
            }

            Bill_Medical bill = HealthCardUtility.CreateSurgeryBill(pawn, recipe!, part, null, added == 0);
            bill.suspended = record.suspended;
            added++;
        }

        string text = "ColonyDefaults_SurgeryTemplateLoaded".Translate(added, template.name);
        if (skipped.Count > 0)
        {
            text += " " + "ColonyDefaults_TemplateSkipped".Translate(skipped.ToCommaList());
        }

        Messages.Message(text, added > 0 ? MessageTypeDefOf.SilentInput : MessageTypeDefOf.RejectInput, historical: false);
    }
}
