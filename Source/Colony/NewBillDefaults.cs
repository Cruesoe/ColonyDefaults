using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ColonyDefaults;

// Where new production bills store their products, their ingredient radius and skill range. Mech gestation bills are left alone.
public static class NewBillDefaults
{
    private const float ButtonWidth = 160f;

    public static bool Enabled => ColonyDefaultsMod.Settings.applyBillDefaults;

    public static bool IsSet => ColonyDefaultsMod.Settings.billDefaults != null;

    public static void Clear()
    {
        ColonyDefaultsMod.Settings.billDefaults = null;
    }

    public static void Apply(Bill bill)
    {
        BillDefaults? saved = ColonyDefaultsMod.Settings.billDefaults;
        if (!Enabled || saved == null || bill is not Bill_Production production || bill is Bill_Mech)
        {
            return;
        }

        production.ingredientSearchRadius = saved.ingredientSearchRadius;
        production.allowedSkillRange = saved.allowedSkillRange;
        BillStoreModeDef? storeMode = saved.storeMode != null ? DefDatabase<BillStoreModeDef>.GetNamedSilentFail(saved.storeMode) : null;
        if (storeMode != null && storeMode != BillStoreModeDefOf.SpecificStockpile)
        {
            production.SetStoreMode(storeMode);
        }
    }

    private static void SaveFrom(Bill_Production bill)
    {
        BillStoreModeDef? mode = bill.GetStoreMode();
        ColonyDefaultsMod.Settings.billDefaults = new BillDefaults
        {
            storeMode = mode == BillStoreModeDefOf.DropOnFloor ? mode.defName : BillStoreModeDefOf.BestStockpile.defName,
            ingredientSearchRadius = bill.ingredientSearchRadius,
            allowedSkillRange = bill.allowedSkillRange
        };
        ColonyDefaultsMod.Save();
        SoundDefOf.Tick_High.PlayOneShotOnCamera();
        Messages.Message("ColonyDefaults_BillDefaultsSaved".Translate(), MessageTypeDefOf.PositiveEvent, historical: false);
    }

    // Bottom right, level with the window's close button.
    public static void DrawButton(Rect inRect, Bill_Production bill)
    {
        if (bill is Bill_Mech)
        {
            return;
        }

        Rect button = new Rect(inRect.xMax - ButtonWidth, inRect.yMax - Window.CloseButSize.y + 3f, ButtonWidth, Window.CloseButSize.y);
        Text.Font = GameFont.Small;
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_SetBillDefaultsTip"));
        if (Widgets.ButtonText(button, Texts.SetAsDefault))
        {
            SaveFrom(bill);
        }
    }
}
