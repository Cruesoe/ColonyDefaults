using Verse;

namespace ColonyDefaults.Templates;

// One queued operation; the body part by def and label, matched against the target pawn's parts when loaded.
public class SurgeryRecord : IExposable
{
    public string recipe = string.Empty;
    public string? part;
    public string? partLabel;
    public bool suspended;

    public void ExposeData()
    {
        Scribe_Values.Look(ref recipe, "recipe", string.Empty);
        Scribe_Values.Look(ref part, "part");
        Scribe_Values.Look(ref partLabel, "partLabel");
        Scribe_Values.Look(ref suspended, "suspended");
    }
}
