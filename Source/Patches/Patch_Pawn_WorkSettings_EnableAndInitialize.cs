using ColonyDefaults.Colonists;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ColonyDefaults.Patches;

// Runs once, when a pawn first becomes able to work for the colony; after UI Rethemed - Work's passion-based start priorities.
[HarmonyPatch(typeof(Pawn_WorkSettings), nameof(Pawn_WorkSettings.EnableAndInitialize))]
public static class Patch_Pawn_WorkSettings_EnableAndInitialize
{
    [HarmonyPriority(Priority.Low)]
    public static void Postfix(Pawn ___pawn)
    {
        PawnDefault.WorkPriorities.ApplyToJoiner(___pawn);
    }
}
