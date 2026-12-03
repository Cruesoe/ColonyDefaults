using ColonyDefaults.NewGame;
using HarmonyLib;
using RimWorld;

namespace ColonyDefaults.Patches;

[HarmonyPatch(typeof(FactionManager), nameof(FactionManager.Add))]
public static class Patch_FactionManager_Add
{
    public static void Prefix(Faction faction)
    {
        QuestRewardDefaults.Apply(faction);
    }
}
