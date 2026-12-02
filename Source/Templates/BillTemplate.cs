using System.Collections.Generic;
using Verse;

namespace ColonyDefaults;

public class BillTemplate : IExposable
{
    public string name = string.Empty;
    // The workbench it was saved from, to list matching templates first.
    public string? bench;
    public List<BillRecord> bills = new List<BillRecord>();

    public void ExposeData()
    {
        Scribe_Values.Look(ref name, "name", string.Empty);
        Scribe_Values.Look(ref bench, "bench");
        Scribe_Collections.Look(ref bills, "bills", LookMode.Deep);
        bills ??= new List<BillRecord>();
    }
}
