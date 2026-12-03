using System.Collections.Generic;
using Verse;

namespace ColonyDefaults.Templates;

public class BillTemplate : SavedTemplate
{
    // The workbench it was saved from, to list matching templates first.
    public string? bench;
    public List<BillRecord> bills = new List<BillRecord>();

    public override int Count => bills.Count;

    public override string RowKey => "ColonyDefaults_TemplateRow";

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref bench, "bench");
        Scribe_Collections.Look(ref bills, "bills", LookMode.Deep);
        bills ??= new List<BillRecord>();
    }
}
