using UnityEngine;
using Verse;

namespace ColonyDefaults;

public class AreaRecord : IExposable
{
    public string label = string.Empty;
    public Color color = Color.red;

    public void ExposeData()
    {
        Scribe_Values.Look(ref label, "label", string.Empty);
        Scribe_Values.Look(ref color, "color", Color.red);
    }
}
