using HarmonyLib;
using RimWorld;

namespace ColonyDefaults;

// Made with every Game; a loaded save then reads its own values over these.
[HarmonyPatch(typeof(PlaySettings), MethodType.Constructor)]
public static class Patch_PlaySettings_Ctor
{
    public static void Postfix(PlaySettings __instance)
    {
        MedicalDefaults.Apply(__instance);
        PlaySettingsDefaults.Apply(__instance);
    }
}
