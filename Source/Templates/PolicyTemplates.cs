using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Templates;

public static class PolicyTemplates
{
    private const float ButtonWidth = 200f;

    private static readonly Dictionary<Type, System.Reflection.PropertyInfo?> selected = new Dictionary<Type, System.Reflection.PropertyInfo?>();

    public static bool Enabled => ColonyDefaultsMod.Settings.enablePolicyTemplates;

    public static void DrawButton(Window window, Rect contents)
    {
        Text.Font = GameFont.Small;
        Rect button = new Rect(contents.x - ButtonWidth - 10f, contents.yMax + 10f, ButtonWidth, Window.CloseButSize.y);
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_PolicyTemplatesTip"));
        if (Widgets.ButtonText(button, Texts.Get("ColonyDefaults_Templates")))
        {
            OpenMenu(window);
        }
    }

    private static System.Reflection.PropertyInfo? Property(Window window)
    {
        Type type = window.GetType();
        if (!selected.TryGetValue(type, out System.Reflection.PropertyInfo? property))
        {
            property = AccessTools.Property(type, "SelectedPolicy");
            selected[type] = property;
        }

        return property;
    }

    public static void OpenMenu(Window window)
    {
        System.Reflection.PropertyInfo? property = Property(window);
        if (property == null || Current.Game == null)
        {
            return;
        }

        Policy? policy = property.GetValue(window) as Policy;
        string kind = KindOf(window);
        List<PolicyTemplate> templates = TemplateLibrary.Policies.All.Where(template => template.kind == kind).OrderBy(template => template.name).ToList();
        TemplateMenu.Open(
            Texts.Get("ColonyDefaults_Templates"),
            policy != null ? "ColonyDefaults_PolicyTemplateSave".Translate(policy.label) : "ColonyDefaults_PolicyTemplateSave".Translate("-"),
            policy == null ? "ColonyDefaults_NoPolicySelected".Translate().ToString() : null,
            name => Save(name, policy!),
            policy?.label ?? string.Empty,
            templates,
            template => "ColonyDefaults_PolicyTemplateLoad".Translate(template.name),
            _ => null,
            template => Load(template, window, property));
    }

    private static string KindOf(Window window)
    {
        Type? type = window.GetType();
        while (type != null)
        {
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Dialog_ManagePolicies<>))
            {
                return type.GetGenericArguments()[0].Name;
            }

            type = type.BaseType;
        }

        return string.Empty;
    }

    private static void Save(string name, Policy policy)
    {
        PolicyTemplate template = new PolicyTemplate { name = name, kind = policy.GetType().Name };
        switch (policy)
        {
            case ApparelPolicy apparel:
                template.filter = FilterRecord.Capture(apparel.filter);
                break;
            case FoodPolicy food:
                template.filter = FilterRecord.Capture(food.filter);
                break;
            case ReadingPolicy reading:
                template.filter = FilterRecord.Capture(reading.defFilter);
                template.effectFilter = reading.effectFilter != null ? FilterRecord.Capture(reading.effectFilter) : null;
                break;
            case DrugPolicy drug:
                for (int i = 0; i < drug.Count; i++)
                {
                    if (drug[i].drug != null)
                    {
                        template.drugs.Add(DrugRecord.Capture(drug[i]));
                    }
                }

                break;
            default:
                return;
        }

        TemplateLibrary.Policies.Put(template);
        Messages.Message("ColonyDefaults_PolicyTemplateSaved".Translate(policy.label, name), MessageTypeDefOf.SilentInput, historical: false);
    }

    private static void Load(PolicyTemplate template, Window window, System.Reflection.PropertyInfo property)
    {
        Policy? policy = Create(template.kind);
        if (policy == null)
        {
            return;
        }

        Restore(template, policy);
        policy.label = UniqueLabel(template.name, template.kind);
        property.SetValue(window, policy);
        Messages.Message("ColonyDefaults_PolicyTemplateLoaded".Translate(template.name), MessageTypeDefOf.SilentInput, historical: false);
    }

    // The template's name, numbered when a policy of that kind already has it, as the game numbers new policies.
    private static string UniqueLabel(string name, string kind)
    {
        List<Policy> existing = Existing(kind);
        string label = name;
        for (int i = 2; existing.Any(policy => policy.label == label); i++)
        {
            label = name + " " + i;
        }

        return label;
    }

    private static List<Policy> Existing(string kind)
    {
        Game game = Current.Game;
        return kind switch
        {
            nameof(ApparelPolicy) => game.outfitDatabase.AllOutfits.Cast<Policy>().ToList(),
            nameof(FoodPolicy) => game.foodRestrictionDatabase.AllFoodRestrictions.Cast<Policy>().ToList(),
            nameof(DrugPolicy) => game.drugPolicyDatabase.AllPolicies.Cast<Policy>().ToList(),
            nameof(ReadingPolicy) => game.readingPolicyDatabase.AllReadingPolicies.Cast<Policy>().ToList(),
            _ => new List<Policy>()
        };
    }

    private static Policy? Create(string kind)
    {
        Game game = Current.Game;
        return kind switch
        {
            nameof(ApparelPolicy) => game.outfitDatabase.MakeNewOutfit(),
            nameof(FoodPolicy) => game.foodRestrictionDatabase.MakeNewFoodRestriction(),
            nameof(DrugPolicy) => game.drugPolicyDatabase.MakeNewDrugPolicy(),
            nameof(ReadingPolicy) => game.readingPolicyDatabase.MakeNewReadingPolicy(),
            _ => null
        };
    }

    private static void Restore(PolicyTemplate template, Policy policy)
    {
        switch (policy)
        {
            case ApparelPolicy apparel:
                template.filter?.Restore(apparel.filter, null);
                break;
            case FoodPolicy food:
                template.filter?.Restore(food.filter, null);
                break;
            case ReadingPolicy reading:
                template.filter?.Restore(reading.defFilter, null);
                if (reading.effectFilter != null)
                {
                    template.effectFilter?.Restore(reading.effectFilter, null);
                }

                break;
            case DrugPolicy drug:
                Dictionary<string, DrugRecord> records = new Dictionary<string, DrugRecord>();
                foreach (DrugRecord record in template.drugs)
                {
                    records[record.drug] = record;
                }

                for (int i = 0; i < drug.Count; i++)
                {
                    if (drug[i].drug != null && records.TryGetValue(drug[i].drug.defName, out DrugRecord? found))
                    {
                        found.Restore(drug[i]);
                    }
                }

                break;
        }
    }
}
