using Verse;

namespace ColonyDefaults.Colony;

public class BillDefaults : IExposable
{
    // BestStockpile or DropOnFloor; a specific stockpile isn't kept.
    public string? storeMode;
    public float ingredientSearchRadius = 999f;
    public IntRange allowedSkillRange = new IntRange(0, 20);

    public void ExposeData()
    {
        Scribe_Values.Look(ref storeMode, "storeMode");
        Scribe_Values.Look(ref ingredientSearchRadius, "ingredientSearchRadius", 999f);
        Scribe_Values.Look(ref allowedSkillRange, "allowedSkillRange", new IntRange(0, 20));
    }
}
