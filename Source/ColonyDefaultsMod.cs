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

    public override void DoSettingsWindowContents(Rect inRect)
    {
        SettingsPage.Draw(inRect);
    }

    public static void Save()
    {
        Instance.WriteSettings();
    }
}
