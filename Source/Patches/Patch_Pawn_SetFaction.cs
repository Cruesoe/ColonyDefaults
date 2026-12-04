using ColonyDefaults.Colonists;
using ColonyDefaults.Colony;
using HarmonyLib;
using Verse;

namespace ColonyDefaults.Patches;

// Pawns switching into the player faction (recruits, slaves, refugees); a prisoner here is being enslaved and keeps the slave medical default.
[HarmonyPatch(typeof(Pawn), nameof(Pawn.SetFaction))]
public static class Patch_Pawn_SetFaction
{
    public static void Prefix(Pawn __instance, ref NewColonistDefaults.JoinState __state)
    {
        __state.wasPlayer = NewColonistDefaults.IsPlayerPawn(__instance);
        __state.wasPrisoner = __instance.IsPrisoner;
    }

    public static void Postfix(Pawn __instance, NewColonistDefaults.JoinState __state)
    {
        if (__state.wasPlayer || !NewColonistDefaults.IsPlayerPawn(__instance))
        {
            return;
        }

        PawnDefault.Schedule.ApplyToJoiner(__instance);
        PawnDefault.Assignments.ApplyToJoiner(__instance, !__state.wasPrisoner);
        SelfTendDefault.ApplyToJoiner(__instance);
    }
}
