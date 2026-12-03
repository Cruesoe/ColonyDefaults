using System.Collections.Generic;
using Verse;

namespace ColonyDefaults.Templates;

public class SurgeryTemplate : SavedTemplate
{
    public List<SurgeryRecord> operations = new List<SurgeryRecord>();

    public override int Count => operations.Count;

    public override string RowKey => "ColonyDefaults_SurgeryTemplateRow";

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Collections.Look(ref operations, "operations", LookMode.Deep);
        operations ??= new List<SurgeryRecord>();
    }
}
