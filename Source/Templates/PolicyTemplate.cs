using System.Collections.Generic;
using Verse;

namespace ColonyDefaults.Templates;

// An apparel, food, drug or reading policy; kind is the policy class name.
public class PolicyTemplate : SavedTemplate
{
    public string kind = string.Empty;
    public FilterRecord? filter;
    // Reading policies only: the book effects filter.
    public FilterRecord? effectFilter;
    public List<DrugRecord> drugs = new List<DrugRecord>();

    public override int Count => drugs.Count > 0 ? drugs.Count : filter?.allowed.Count ?? 0;

    public override string RowKey => "ColonyDefaults_PolicyTemplateRow_" + kind;

    public override bool SameSlot(SavedTemplate other) => other is PolicyTemplate policy && policy.kind == kind && policy.name == name;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref kind, "kind", string.Empty);
        Scribe_Deep.Look(ref filter, "filter");
        Scribe_Deep.Look(ref effectFilter, "effectFilter");
        Scribe_Collections.Look(ref drugs, "drugs", LookMode.Deep);
        drugs ??= new List<DrugRecord>();
    }
}
