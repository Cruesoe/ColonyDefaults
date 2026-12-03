using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using ColonyDefaults;
using HarmonyLib;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonyDefaultsUIRethemed;

// The set-as-default and template buttons on UI Rethemed windows that replace vanilla ones: Core's manage areas window and UI Rethemed - Inspector Tabs' operations list.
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

    // Left of the window's 160 wide close button.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DrawAreasButton(Rect footer, Map map)
    {
        string label = Texts.SetAsDefault;
        float width = CoreWidgets.ButtonWidth(label, false);
        Rect button = new Rect(footer.xMax - 160f - Gap - width, footer.y, width, footer.height);
        if (CoreWidgets.Button(button, label, null, null, true, Texts.Get("ColonyDefaults_SetAreaDefaultsTip"), GameFont.Small, null, false, true))
        {
            Failsafe.Later(() => AreaDefaults.SaveCurrent(map));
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

    // Takes room from the right of the add operation button for the templates button.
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
