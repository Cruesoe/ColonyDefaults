using System.Reflection;
using ColonyDefaults.NewGame;
using HarmonyLib;

namespace ColonyDefaults.Patches;

// Worldbuilder's generate-from-preset path; skipped without Worldbuilder.
[HarmonyPatch]
public static class Patch_WorldGeneratorUtility_GenerateWorldFromPreset
{
    public static bool Prepare() => WorldbuilderGeneration.Available;

    public static MethodBase TargetMethod() => AccessTools.Method(WorldbuilderGeneration.UtilityType!, "GenerateWorldFromPreset");

    public static void Prefix(object preset) => WorldbuilderGeneration.Begin(preset);
}
