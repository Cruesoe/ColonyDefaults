using RimWorld;

namespace ColonyDefaults;

public static class PlaySettingsDefaults
{
    public static void Apply(PlaySettings settings)
    {
        ColonyDefaultsSettings saved = ColonyDefaultsMod.Settings;
        if (!saved.applyPlaySettings)
        {
            return;
        }

        settings.autoHomeArea = saved.autoHomeArea;
        settings.autoRebuild = saved.autoRebuild;
        settings.useWorkPriorities = saved.manualPriorities;
    }
}
