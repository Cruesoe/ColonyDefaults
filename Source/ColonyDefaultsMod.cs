using System;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

public class ColonyDefaultsMod : Mod
{
    public static ColonyDefaultsMod Instance = null!;
    public static ColonyDefaultsSettings Settings = null!;

    public ColonyDefaultsMod(ModContentPack content) : base(content)
    {
        Instance = this;
        Settings = GetSettings<ColonyDefaultsSettings>();
        new Harmony("cruesoe.colonydefaults").PatchAll(typeof(ColonyDefaultsMod).Assembly);
    }

    public override string SettingsCategory() => "ColonyDefaults_ModName".Translate();

    // Set by the UI Rethemed add-on when Core is active; cleared for the session if it fails.
    public static Action<Rect>? ThemedSettings;

    public override void DoSettingsWindowContents(Rect inRect)
    {
        if (ThemedSettings != null)
        {
            try
            {
                ThemedSettings(inRect);
                return;
            }
            catch (Exception ex)
            {
                ThemedSettings = null;
                Log.Warning("[Colony Defaults] The UI Rethemed settings page failed; using the vanilla page for this session. " + ex);
            }
        }

        SettingsPage.Draw(inRect);
    }

    public static void Save()
    {
        Instance.WriteSettings();
    }
}
