using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using ColonyDefaults;
using HarmonyLib;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ColonyDefaultsUIRethemed;

// Adds the defaults button beside the settings gear on UI Rethemed - Work's, Schedule's and Assign's title bars, which replace the vanilla tables and their default column, and the templates button on UI Rethemed - Assign's policy windows.
[StaticConstructorOnStartup]
public static class TitleBarDefaults
{
    private const float ButtonSize = 24f;
    private const float Gap = 4f;

    private static readonly Texture2D Icon = CoreWidgets.Icon("user-plus");
    private static readonly Texture2D TemplatesIcon = CoreWidgets.Icon("clipboard-text");

    // The default or policy window drawing its title bar; set only for that call.
    private static PawnDefault? drawing;
    private static Window? policyWindow;
    private static bool failed;

    static TitleBarDefaults()
    {
        Harmony harmony = new Harmony("cruesoe.colonydefaults.uirethemed");
        HarmonyMethod postfix = new HarmonyMethod(typeof(TitleBarDefaults), nameof(TitleBarPostfix));
        int patched = 0;

        // The private overload does the drawing; the public ones are patched too in case it is inlined into them. Whichever runs first draws.
        foreach (MethodInfo method in typeof(CoreWidgets).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
        {
            if (method.Name == "TitleBar" && method.ReturnType == typeof(Rect) && method.GetParameters().Length >= 7)
            {
                harmony.Patch(method, postfix: postfix);
                patched++;
            }
        }

        if (patched == 0)
        {
            Log.Warning("[Colony Defaults] UI Rethemed - Core's title bar was not found; the defaults button is not shown on UI Rethemed windows.");
            return;
        }

        Hook(harmony, "UIRethemed.Work.WorkTab", nameof(EnterWork));
        Hook(harmony, "UIRethemed.Schedule.ScheduleTab", nameof(EnterSchedule));
        Hook(harmony, "UIRethemed.Assign.AssignTab", nameof(EnterAssign));
        Hook(harmony, "UIRethemed.Assign.PolicyWindow", nameof(EnterPolicy), "Frame");
    }

    // Each window's own title bar method; skipped when that UI Rethemed mod isn't active.
    private static void Hook(Harmony harmony, string typeName, string prefix, string methodName = "TitleBar")
    {
        Type? type = AccessTools.TypeByName(typeName);
        MethodInfo? method = type != null ? AccessTools.Method(type, methodName) : null;
        if (method != null)
        {
            harmony.Patch(method, prefix: new HarmonyMethod(typeof(TitleBarDefaults), prefix), finalizer: new HarmonyMethod(typeof(TitleBarDefaults), nameof(Leave)));
        }
    }

    private static void EnterWork()
    {
        drawing = PawnDefault.WorkPriorities;
    }

    private static void EnterSchedule()
    {
        drawing = PawnDefault.Schedule;
    }

    private static void EnterAssign()
    {
        drawing = PawnDefault.Assignments;
    }

    private static void EnterPolicy(Window window)
    {
        policyWindow = window;
    }

    private static Exception? Leave(Exception? __exception)
    {
        drawing = null;
        policyWindow = null;
        return __exception;
    }

    private static void TitleBarPostfix(ref Rect __result)
    {
        PawnDefault? kind = drawing;
        Window? window = policyWindow;
        drawing = null;
        policyWindow = null;
        if (failed || __result.width < ButtonSize + Gap || (kind == null || !kind.Enabled) && (window == null || !PolicyTemplates.Enabled))
        {
            return;
        }

        try
        {
            Rect button = new Rect(__result.xMax - ButtonSize, Mathf.Round(__result.center.y - ButtonSize / 2f), ButtonSize, ButtonSize);
            if (kind != null)
            {
                Draw(button, kind);
            }
            else
            {
                DrawPolicy(button, window!);
            }

            __result.width -= ButtonSize + Gap;
        }
        catch (Exception ex)
        {
            failed = true;
            Log.Error("[Colony Defaults] The defaults button on UI Rethemed windows failed and is off for this session: " + ex);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Draw(Rect button, PawnDefault kind)
    {
        if (CoreWidgets.HeaderButton(button, Icon, Theme.HighlightGray, Texts.Get(kind.TitleKey), Texts.Get(kind.WindowTipKey), 14f))
        {
            SoundDefOf.Tick_High.PlayOneShotOnCamera();
            List<Pawn> pawns = new List<Pawn>(PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists);
            Find.WindowStack.Add(new FloatMenu(DefaultsMenu.ForWindow(kind, pawns)));
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void DrawPolicy(Rect button, Window window)
    {
        if (CoreWidgets.HeaderButton(button, TemplatesIcon, Theme.HighlightGray, Texts.Get("ColonyDefaults_Templates"), Texts.Get("ColonyDefaults_PolicyTemplatesTip"), 14f))
        {
            SoundDefOf.Tick_High.PlayOneShotOnCamera();
            Failsafe.Later(() => PolicyTemplates.OpenMenu(window));
        }
    }
}
