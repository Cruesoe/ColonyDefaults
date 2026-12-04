using ColonyDefaults.NewGame;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(Page_SelectStoryteller), nameof(Page_SelectStoryteller.DoWindowContents))]
public static class Patch_Page_SelectStoryteller_DoWindowContents
{
    public static void Postfix(Rect rect, StorytellerDef ___storyteller, DifficultyDef ___difficulty, Difficulty ___difficultyValues)
    {
        if (!NewGameDefaults.StorytellerEnabled)
        {
            return;
        }

        Rect button = NewGameDefaults.ButtonRect(rect);
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_SetStorytellerDefaultTip"));
        if (!Widgets.ButtonText(button, Texts.Get("ColonyDefaults_SetAsDefault")))
        {
            return;
        }

        if (___storyteller == null || ___difficulty == null)
        {
            Messages.Message("ColonyDefaults_ChooseDifficultyFirst".Translate(), MessageTypeDefOf.RejectInput, historical: false);
            return;
        }

        GameInitData? init = Find.GameInitData;
        ColonyDefaultsMod.Settings.storytellerDefaults = new StorytellerDefaults
        {
            storyteller = ___storyteller.defName,
            difficulty = ___difficulty.defName,
            difficultySettings = ___difficultyValues != null ? NewGameDefaults.CaptureDifficulty(___difficultyValues) : null,
            anomalyPlaystyle = ___difficultyValues?.AnomalyPlaystyleDef?.defName,
            permadeath = init != null && init.permadeathChosen ? init.permadeath : (bool?)null
        };
        NewGameDefaults.Saved();
    }
}
