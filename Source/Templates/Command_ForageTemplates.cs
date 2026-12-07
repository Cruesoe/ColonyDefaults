using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Templates;

public class Command_ForageTemplates : Command
{
    private readonly Thing spot;

    public Command_ForageTemplates(Thing spot)
    {
        this.spot = spot;
        icon = Icons.BillTemplates;
        defaultLabel = Texts.Get("ColonyDefaults_ForageTemplates");
        defaultDesc = Texts.Get("ColonyDefaults_ForageTemplatesTip");
    }

    public override bool InheritInteractionsFrom(Gizmo other) => false;

    public override void ProcessGroupInput(Event ev, List<Gizmo> group)
    {
        base.ProcessGroupInput(ev, group);
        List<Thing> targets = new List<Thing> { spot };
        foreach (Gizmo gizmo in group)
        {
            if (gizmo is Command_ForageTemplates other && !targets.Contains(other.spot))
            {
                targets.Add(other.spot);
            }
        }

        ForageTemplates.OpenMenu(targets);
    }
}
