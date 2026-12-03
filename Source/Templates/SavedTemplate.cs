using Verse;

namespace ColonyDefaults;

public abstract class SavedTemplate : IExposable
{
    public string name = string.Empty;

    // Bumped whenever any template is saved or deleted, so cached labels know to rebuild.
    public static int Revision;

    public abstract int Count { get; }

    // Translation key for the "name (n things)" row on the settings page.
    public abstract string RowKey { get; }

    public virtual void ExposeData()
    {
        Scribe_Values.Look(ref name, "name", string.Empty);
    }
}
