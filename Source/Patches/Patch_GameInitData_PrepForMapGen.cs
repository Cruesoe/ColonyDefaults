using ColonyDefaults.Colonists;
using ColonyDefaults.Colony;
using HarmonyLib;
using Verse;

namespace ColonyDefaults.Patches;

// Starting colonists get the default schedule and assignments; their work priorities keep the game's skill-based split, set here.
[HarmonyPatch(typeof(GameInitData), nameof(GameInitData.PrepForMapGen))]
public static class Patch_GameInitData_PrepForMapGen
{
    public static void Postfix(GameInitData __instance)
    {
        foreach (Pawn pawn in __instance.startingAndOptionalPawns)
        {
            PawnDefault.Schedule.ApplyToJoiner(pawn);
            PawnDefault.Assignments.ApplyToJoiner(pawn, true);
            SelfTendDefault.ApplyToJoiner(pawn);
        }
    }
}
