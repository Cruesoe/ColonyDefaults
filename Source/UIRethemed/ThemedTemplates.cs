using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using ColonyDefaults;
using ColonyDefaults.Colony;
using ColonyDefaults.NewGame;
using ColonyDefaults.Templates;
using HarmonyLib;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonyDefaultsUIRethemed;

// The set-as-default and template buttons on UI Rethemed windows that replace vanilla ones: Core's manage areas window, UI Rethemed - Quests' reward preferences and UI Rethemed - Inspector Tabs' operations list.
[StaticConstructorOnStartup]
public static class ThemedTemplates
{
    private const float Gap = 8f;

    private static readonly Texture2D TemplatesIcon = CoreWidgets.Icon("clipboard-text");

    // The pawn whose operations the health tab is drawing; set only for that call.
    private static Pawn? operationsPawn;
    private static bool failed;

    static ThemedTemplates()
    {
        Harmony harmony = new Harmony("cruesoe.colonydefaults.uirethemed.templates");
        MethodInfo? footer = AccessTools.Method(typeof(ManageAreasWindow), "Footer");
        if (footer != null)
        {
            harmony.Patch(footer, postfix: new HarmonyMethod(typeof(ThemedTemplates), nameof(AreasFooterPostfix)));
        }

        Type? rewardPrefs = AccessTools.TypeByName("UIRethemed.Quests.RewardPrefs");
        MethodInfo? rewardDraw = rewardPrefs != null ? AccessTools.Method(rewardPrefs, "Draw", new[] { typeof(Window), typeof(Rect) }) : null;
        if (rewardDraw != null)
        {
            harmony.Patch(rewardDraw, postfix: new HarmonyMethod(typeof(ThemedTemplates), nameof(RewardPrefsPostfix)));
        }

        Type? healthTab = AccessTools.TypeByName("UIRethemed.InspectorTabs.HealthTab");
        MethodInfo? operations = healthTab != null ? AccessTools.Method(healthTab, "DrawOperations") : null;
        MethodInfo? addButton = healthTab != null ? AccessTools.Method(healthTab, "AddOperationButton") : null;
        if (operations != null && addButton != null)
        {
            harmony.Patch(operations, prefix: new HarmonyMethod(typeof(ThemedTemplates), nameof(EnterOperations)), finalizer: new HarmonyMethod(typeof(ThemedTemplates), nameof(LeaveOperations)));
            harmony.Patch(addButton, prefix: new HarmonyMethod(typeof(ThemedTemplates), nameof(AddOperationPrefix)));
        }
    }

    private static void AreasFooterPostfix(Rect footer, Map ___map)
    {
        if (failed || !AreaDefaults.Enabled || ___map == null)
        {
            return;
        }

        try
        {
            DrawAreasButton(footer, ___map);
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DrawAreasButton(Rect footer, Map map)
    {
        string label = Texts.Get("ColonyDefaults_SetAsDefault");
        float width = CoreWidgets.ButtonWidth(label, false);
        Rect button = new Rect(footer.xMax - 160f - Gap - width, footer.y, width, footer.height);
        if (CoreWidgets.Button(button, label, null, null, true, Texts.Get("ColonyDefaults_SetAreaDefaultsTip"), GameFont.Small, null, false, true))
        {
            Failsafe.Later(() => AreaDefaults.SaveCurrent(map));
        }
    }

    // Draw returns false when UI Rethemed - Quests failed and fell back to the vanilla window.
    private static void RewardPrefsPostfix(Rect inRect, bool __result)
    {
        if (failed || !__result || !QuestRewardDefaults.Enabled)
        {
            return;
        }

        try
        {
            DrawRewardsButton(inRect);
            QuestRewardDefaults.DrawnBySkin = true;
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    // Right end of Quests' footer row, which is inset 6 from the window and centers its Close button.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DrawRewardsButton(Rect inRect)
    {
        Rect inner = inRect.ContractedBy(6f);
        string label = Texts.Get("ColonyDefaults_SetAsDefault");
        float width = CoreWidgets.ButtonWidth(label, false);
        Rect button = new Rect(inner.xMax - width, inner.yMax - 34f, width, 34f);
        if (CoreWidgets.Button(button, label, null, Theme.HighlightGray, true, Texts.Get("ColonyDefaults_SetQuestRewardDefaultsTip"), GameFont.Small, null, false, true))
        {
            Failsafe.Later(QuestRewardDefaults.SaveCurrent);
        }
    }

    private static void EnterOperations(Pawn pawn)
    {
        operationsPawn = pawn;
    }

    private static Exception? LeaveOperations(Exception? __exception)
    {
        operationsPawn = null;
        return __exception;
    }

    private static void AddOperationPrefix(ref Rect rect)
    {
        Pawn? pawn = operationsPawn;
        if (failed || pawn == null || !SurgeryTemplates.Enabled)
        {
            return;
        }

        try
        {
            string label = Texts.Get("ColonyDefaults_Templates");
            float width = CoreWidgets.ButtonWidth(label, true);
            if (rect.width < width * 2f)
            {
                return;
            }

            DrawSurgeryButton(new Rect(rect.xMax - width, rect.y, width, rect.height), label, pawn);
            rect.width -= width + 4f;
        }
        catch (Exception ex)
        {
            Fail(ex);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DrawSurgeryButton(Rect button, string label, Pawn pawn)
    {
        if (CoreWidgets.Button(button, label, TemplatesIcon, null, true, Texts.Get("ColonyDefaults_SurgeryTemplatesTip"), GameFont.Small, Texts.Get("ColonyDefaults_SurgeryTemplates"), false, true))
        {
            Failsafe.Later(() => SurgeryTemplates.OpenMenu(pawn));
        }
    }

    private static void Fail(Exception ex)
    {
        failed = true;
        Log.Error("[Colony Defaults] A button on a UI Rethemed window failed and is off for this session: " + ex);
    }
}
