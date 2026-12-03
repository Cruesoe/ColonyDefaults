using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ColonyDefaults;

// The default medical care levels in the game's medical defaults window, applied when a new game's play settings are made.
public static class MedicalDefaults
{
    private const float ButtonWidth = 120f;

    private static readonly string[] Fields =
    {
        "defaultCareForColonist", "defaultCareForPrisoner", "defaultCareForSlave", "defaultCareForTamedAnimal",
        "defaultCareForFriendlyFaction", "defaultCareForNeutralFaction", "defaultCareForHostileFaction",
        "defaultCareForNoFaction", "defaultCareForWildlife", "defaultCareForEntities", "defaultCareForGhouls"
    };

    private static readonly AccessTools.FieldRef<PlaySettings, MedicalCareCategory>[] Refs = Array.ConvertAll(Fields, AccessTools.FieldRefAccess<PlaySettings, MedicalCareCategory>);

    public static bool Enabled => ColonyDefaultsMod.Settings.applyMedicalDefaults;

    public static bool IsSet => ColonyDefaultsMod.Settings.medicalDefaults is { Count: > 0 };

    public static void Clear()
    {
        ColonyDefaultsMod.Settings.medicalDefaults = null;
    }

    public static void Apply(PlaySettings settings)
    {
        Dictionary<string, string>? saved = ColonyDefaultsMod.Settings.medicalDefaults;
        if (!Enabled || saved == null)
        {
            return;
        }

        for (int i = 0; i < Fields.Length; i++)
        {
            if (saved.TryGetValue(Fields[i], out string? value) && Enum.TryParse(value, out MedicalCareCategory category))
            {
                Refs[i](settings) = category;
            }
        }
    }

    private static void SaveCurrent()
    {
        Dictionary<string, string> saved = new Dictionary<string, string>();
        for (int i = 0; i < Fields.Length; i++)
        {
            saved[Fields[i]] = Refs[i](Find.PlaySettings).ToString();
        }

        ColonyDefaultsMod.Settings.medicalDefaults = saved;
        ColonyDefaultsMod.Save();
        SoundDefOf.Tick_High.PlayOneShotOnCamera();
        Messages.Message("ColonyDefaults_MedicalDefaultsSaved".Translate(), MessageTypeDefOf.PositiveEvent, historical: false);
    }

    // Bottom left, level with the window's OK button.
    public static void DrawButton(Rect inRect)
    {
        Rect button = new Rect(inRect.x, inRect.yMax - Window.CloseButSize.y + 3f, ButtonWidth, Window.CloseButSize.y);
        Text.Font = GameFont.Small;
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_SetMedicalDefaultsTip"));
        if (Widgets.ButtonText(button, Texts.SetAsDefault))
        {
            SaveCurrent();
        }
    }
}
