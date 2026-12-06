using Verse;

namespace ColonyDefaults.Templates;

// A forage spot's settings, except whether foraging is allowed there.
public class ForageTemplate : SavedTemplate
{
    public FilterRecord plants = new FilterRecord();
    public string? repeatMode;
    public int repeatCount;
    public int targetCount = 50;
    public bool pauseWhenSatisfied;
    public int unpauseWhenYouHave = 25;
    public float gatherRadius = 30f;
    public bool storeAtSpot = true;
    public string? storeMode;
    public string? storeGroup;
    public string? includeGroup;

    public override int Count => plants.allowed.Count;

    public override string RowKey => "ColonyDefaults_ForageTemplateRow";

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Deep.Look(ref plants, "plants");
        Scribe_Values.Look(ref repeatMode, "repeatMode");
        Scribe_Values.Look(ref repeatCount, "repeatCount");
        Scribe_Values.Look(ref targetCount, "targetCount", 50);
        Scribe_Values.Look(ref pauseWhenSatisfied, "pauseWhenSatisfied");
        Scribe_Values.Look(ref unpauseWhenYouHave, "unpauseWhenYouHave", 25);
        Scribe_Values.Look(ref gatherRadius, "gatherRadius", 30f);
        Scribe_Values.Look(ref storeAtSpot, "storeAtSpot", true);
        Scribe_Values.Look(ref storeMode, "storeMode");
        Scribe_Values.Look(ref storeGroup, "storeGroup");
        Scribe_Values.Look(ref includeGroup, "includeGroup");
        plants ??= new FilterRecord();
    }
}
