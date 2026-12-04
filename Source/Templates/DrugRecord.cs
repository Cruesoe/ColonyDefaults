using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

public class DrugRecord : IExposable
{
    public string drug = string.Empty;
    public bool allowedForAddiction;
    public bool allowedForJoy;
    public bool allowScheduled;
    public float daysFrequency = 1f;
    public float onlyIfMoodBelow = 1f;
    public float onlyIfJoyBelow = 1f;
    public int takeToInventory;

    public static DrugRecord Capture(DrugPolicyEntry entry)
    {
        return new DrugRecord
        {
            drug = entry.drug.defName,
            allowedForAddiction = entry.allowedForAddiction,
            allowedForJoy = entry.allowedForJoy,
            allowScheduled = entry.allowScheduled,
            daysFrequency = entry.daysFrequency,
            onlyIfMoodBelow = entry.onlyIfMoodBelow,
            onlyIfJoyBelow = entry.onlyIfJoyBelow,
            takeToInventory = entry.takeToInventory
        };
    }

    public void Restore(DrugPolicyEntry entry)
    {
        entry.allowedForAddiction = allowedForAddiction;
        entry.allowedForJoy = allowedForJoy;
        entry.allowScheduled = allowScheduled;
        entry.daysFrequency = daysFrequency;
        entry.onlyIfMoodBelow = onlyIfMoodBelow;
        entry.onlyIfJoyBelow = onlyIfJoyBelow;
        entry.takeToInventory = takeToInventory;
        entry.takeToInventoryTempBuffer = null;
    }

    public void ExposeData()
    {
        Scribe_Values.Look(ref drug, "drug", string.Empty);
        Scribe_Values.Look(ref allowedForAddiction, "allowedForAddiction");
        Scribe_Values.Look(ref allowedForJoy, "allowedForJoy");
        Scribe_Values.Look(ref allowScheduled, "allowScheduled");
        Scribe_Values.Look(ref daysFrequency, "daysFrequency", 1f);
        Scribe_Values.Look(ref onlyIfMoodBelow, "onlyIfMoodBelow", 1f);
        Scribe_Values.Look(ref onlyIfJoyBelow, "onlyIfJoyBelow", 1f);
        Scribe_Values.Look(ref takeToInventory, "takeToInventory");
    }
}
