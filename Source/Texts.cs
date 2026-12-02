using System.Collections.Generic;
using Verse;

namespace ColonyDefaults;

// Translated on first use and kept for the session, so draw code doesn't translate every frame.
public static class Texts
{
    private static readonly Dictionary<string, string> Keyed = new Dictionary<string, string>();

    public static string Get(string key)
    {
        if (!Keyed.TryGetValue(key, out string? text))
        {
            text = key.Translate();
            Keyed[key] = text;
        }

        return text;
    }

    private static string? setAsDefault;
    private static string? setStorytellerDefaultTip;
    private static string? setWorldDefaultTip;
    private static string? setQuestRewardDefaultsTip;
    private static string? newFactionsTitle;
    private static string? newFactionsLater;
    private static string? billTemplates;
    private static string? billTemplatesTip;

    public static string SetAsDefault => setAsDefault ??= "ColonyDefaults_SetAsDefault".Translate();

    public static string SetStorytellerDefaultTip => setStorytellerDefaultTip ??= "ColonyDefaults_SetStorytellerDefaultTip".Translate();

    public static string SetWorldDefaultTip => setWorldDefaultTip ??= "ColonyDefaults_SetWorldDefaultTip".Translate();

    public static string SetQuestRewardDefaultsTip => setQuestRewardDefaultsTip ??= "ColonyDefaults_SetQuestRewardDefaultsTip".Translate();

    public static string NewFactionsTitle => newFactionsTitle ??= "ColonyDefaults_NewFactionsTitle".Translate();

    public static string NewFactionsLater => newFactionsLater ??= "ColonyDefaults_NewFactionsLater".Translate();

    public static string BillTemplates => billTemplates ??= "ColonyDefaults_BillTemplates".Translate();

    public static string BillTemplatesTip => billTemplatesTip ??= "ColonyDefaults_BillTemplatesTip".Translate();
}
