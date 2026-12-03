using Verse;

namespace ColonyDefaults.Colonists;

public static class NewColonistDefaults
{
    // The pawn whose SetGuestStatus is making them a slave; set only for that call, while it joins the faction.
    public static Pawn? Enslaving;

    // Uses Faction.IsPlayer rather than Faction.OfPlayer, which isn't safe while a save loads.
    public static bool IsPlayerPawn(Pawn pawn)
    {
        return pawn.Faction != null && pawn.Faction.IsPlayer;
    }

    // Colonists and slaves; not colony mechs or mutants, whose work and policies the game handles itself.
    public static bool IsColonyHumanlike(Pawn pawn)
    {
        return pawn.RaceProps.Humanlike && !pawn.IsMutant && IsPlayerPawn(pawn);
    }

    // Babies born into the colony are left to the game; the menus can still load defaults onto them.
    public static bool GetsJoinDefaults(Pawn pawn)
    {
        return IsColonyHumanlike(pawn) && !pawn.DevelopmentalStage.Baby();
    }

    // Enslaving joins the faction before the slave status is set, so IsSlave alone misses it.
    public static bool JoinsAsSlave(Pawn pawn)
    {
        return pawn.IsSlave || Enslaving == pawn;
    }

    public struct JoinState
    {
        public bool wasPlayer;
        public bool wasPrisoner;
    }
}
