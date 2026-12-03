using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

public class StorageTemplate : SavedTemplate
{
    public FilterRecord filter = new FilterRecord();
    public StoragePriority priority = StoragePriority.Normal;

    public override int Count => filter.allowed.Count;

    public override string RowKey => "ColonyDefaults_StorageTemplateRow";

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Deep.Look(ref filter, "filter");
        Scribe_Values.Look(ref priority, "priority", StoragePriority.Normal);
        filter ??= new FilterRecord();
    }
}
