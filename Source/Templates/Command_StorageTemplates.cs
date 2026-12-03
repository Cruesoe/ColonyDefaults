using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Templates;

public class Command_StorageTemplates : Command
{
    private readonly StorageSettings settings;

    public Command_StorageTemplates(StorageSettings settings)
    {
        this.settings = settings;
        icon = Icons.BillTemplates;
        defaultLabel = Texts.Get("ColonyDefaults_StorageTemplates");
        defaultDesc = Texts.Get("ColonyDefaults_StorageTemplatesTip");
    }

    public override bool InheritInteractionsFrom(Gizmo other) => false;

    public override void ProcessGroupInput(Event ev, List<Gizmo> group)
    {
        base.ProcessGroupInput(ev, group);
        List<StorageSettings> targets = new List<StorageSettings> { settings };
        foreach (Gizmo gizmo in group)
        {
            if (gizmo is Command_StorageTemplates other && !targets.Contains(other.settings))
            {
                targets.Add(other.settings);
            }
        }

        StorageTemplates.OpenMenu(targets);
    }
}
