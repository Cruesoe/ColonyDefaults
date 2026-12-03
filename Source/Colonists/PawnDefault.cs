using Verse;

namespace ColonyDefaults.Colonists;

// One for colonists and one for slaves; a joining slave gets the colonist default when no slave default is set.
public abstract class PawnDefault
{
    public static readonly ScheduleDefault Schedule = new ScheduleDefault();
    public static readonly WorkPrioritiesDefault WorkPriorities = new WorkPrioritiesDefault();
    public static readonly AssignmentsDefault Assignments = new AssignmentsDefault();

    public abstract bool Enabled { get; }

    // Key suffix for this default's texts: ColonyDefaults_<Key>Tip, _<Key>Set, _<Key>Loaded, _<Key>Title, _<Key>WindowTip, _Apply<Key>, _Apply<Key>Tip.
    public abstract string Key { get; }

    private string? applyKey;
    private string? applyTipKey;
    private string? titleKey;
    private string? windowTipKey;

    public string ApplyKey => applyKey ??= "ColonyDefaults_Apply" + Key;

    public string ApplyTipKey => applyTipKey ??= "ColonyDefaults_Apply" + Key + "Tip";

    public string TitleKey => titleKey ??= "ColonyDefaults_" + Key + "Title";

    public string WindowTipKey => windowTipKey ??= "ColonyDefaults_" + Key + "WindowTip";

    public abstract bool IsSet(bool slave);

    public abstract bool CanUse(Pawn pawn);

    public abstract bool Matches(Pawn pawn, bool slave);

    public abstract void SetFrom(Pawn pawn, bool slave);

    // Ignores Enabled: loading by hand always works.
    public abstract void Load(Pawn pawn, bool slave);

    public abstract void Clear(bool slave);

    public void ApplyToJoiner(Pawn pawn)
    {
        if (!Enabled || !NewColonistDefaults.GetsJoinDefaults(pawn))
        {
            return;
        }

        bool slave = NewColonistDefaults.JoinsAsSlave(pawn) && IsSet(true);
        if (IsSet(slave) && CanUse(pawn))
        {
            Load(pawn, slave);
        }
    }
}
