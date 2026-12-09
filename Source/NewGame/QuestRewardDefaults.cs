using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ColonyDefaults.NewGame;

public static class QuestRewardDefaults
{
    private const float ButtonWidth = 160f;
    private const float ButtonHeight = 32f;

    // Set by a skin that drew its own button in this DoWindowContents call; the next DrawSaveButton consumes it.
    public static bool DrawnBySkin;

    public static bool Enabled => ColonyDefaultsMod.Settings.applyQuestRewardDefaults;

    public static bool IsSet => ColonyDefaultsMod.Settings.defaultGoodwillRewards.Count > 0
        || ColonyDefaultsMod.Settings.defaultRoyalFavorRewards.Count > 0;

    public static void SaveCurrent()
    {
        Dictionary<string, bool> goodwill = new Dictionary<string, bool>(ColonyDefaultsMod.Settings.defaultGoodwillRewards);
        Dictionary<string, bool> royalFavor = new Dictionary<string, bool>(ColonyDefaultsMod.Settings.defaultRoyalFavorRewards);
        foreach (Faction faction in Find.FactionManager.AllFactionsVisibleInViewOrder)
        {
            if (faction.IsPlayer)
            {
                continue;
            }

            // Keyed by faction def, so factions of the same type share defaults.
            string defName = faction.def.defName;
            if (faction.CanEverGiveGoodwillRewards)
            {
                goodwill[defName] = faction.allowGoodwillRewards;
            }

            if (faction.def.HasRoyalTitles)
            {
                royalFavor[defName] = faction.allowRoyalFavorRewards;
            }
        }

        ColonyDefaultsMod.Settings.defaultGoodwillRewards = goodwill;
        ColonyDefaultsMod.Settings.defaultRoyalFavorRewards = royalFavor;
        ColonyDefaultsMod.Save();
        SoundDefOf.Tick_High.PlayOneShotOnCamera();
        Messages.Message("ColonyDefaults_QuestRewardDefaultsSaved".Translate(), MessageTypeDefOf.PositiveEvent, historical: false);
    }

    public static void Apply(Faction faction)
    {
        if (!Enabled || faction.def == null)
        {
            return;
        }

        string defName = faction.def.defName;
        if (ColonyDefaultsMod.Settings.defaultGoodwillRewards.TryGetValue(defName, out bool allowGoodwill))
        {
            faction.allowGoodwillRewards = allowGoodwill;
        }

        if (ColonyDefaultsMod.Settings.defaultRoyalFavorRewards.TryGetValue(defName, out bool allowRoyalFavor))
        {
            faction.allowRoyalFavorRewards = allowRoyalFavor;
        }
    }

    public static void Clear()
    {
        ColonyDefaultsMod.Settings.defaultGoodwillRewards.Clear();
        ColonyDefaultsMod.Settings.defaultRoyalFavorRewards.Clear();
        ColonyDefaultsMod.Save();
    }

    public static void DrawSaveButton(Rect inRect)
    {
        if (DrawnBySkin)
        {
            DrawnBySkin = false;
            return;
        }

        if (!Enabled)
        {
            return;
        }

        Rect button = new Rect(inRect.xMax - ButtonWidth, inRect.y + 4f, ButtonWidth, ButtonHeight);
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_SetQuestRewardDefaultsTip"));
        if (Widgets.ButtonText(button, Texts.Get("ColonyDefaults_SetAsDefault")))
        {
            SaveCurrent();
        }
    }
}
