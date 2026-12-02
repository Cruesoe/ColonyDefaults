using RimWorld;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

// Bright when the pawn matches the saved default; slave rows use the slave default.
public abstract class PawnColumnWorker_Default : PawnColumnWorker
{
    private const float IconSize = 20f;

    // Indexed by (slave ? 2 : 0) + (matches ? 1 : 0); built on first use.
    private readonly string?[] tips = new string?[4];

    protected abstract PawnDefault Kind { get; }

    public override bool VisibleCurrently => Kind.Enabled && base.VisibleCurrently;

    public override void DoCell(Rect rect, Pawn pawn, PawnTable table)
    {
        if (!Kind.CanUse(pawn))
        {
            return;
        }

        Rect button = new Rect(rect.x + (rect.width - IconSize) / 2f, rect.y + (rect.height - IconSize) / 2f, IconSize, IconSize);
        bool slave = pawn.IsSlave;
        bool isDefault = Kind.Matches(pawn, slave);
        if (Widgets.ButtonImage(button, Icons.MakeDefault, isDefault ? Color.white : Widgets.InactiveColor, tooltip: Tip(slave, isDefault)))
        {
            Find.WindowStack.Add(new FloatMenu(DefaultsMenu.ForPawn(Kind, pawn, table.PawnsListForReading)));
        }
    }

    private string Tip(bool slave, bool isDefault)
    {
        int index = (slave ? 2 : 0) + (isDefault ? 1 : 0);
        if (tips[index] == null)
        {
            string tip = ("ColonyDefaults_" + Kind.Key + "Tip").Translate();
            if (slave)
            {
                tip += "\n\n" + "ColonyDefaults_SlaveTip".Translate();
            }

            if (isDefault)
            {
                tip += "\n\n" + "ColonyDefaults_MatchesTip".Translate();
            }

            tips[index] = tip;
        }

        return tips[index]!;
    }

    public override int GetMinWidth(PawnTable table)
    {
        return Mathf.Max(base.GetMinWidth(table), Mathf.CeilToInt(IconSize) + 4);
    }

    public override int GetMaxWidth(PawnTable table)
    {
        return Mathf.Min(base.GetMaxWidth(table), GetMinWidth(table));
    }
}
