using HarmonyLib;
using RimWorld;

namespace ColonyDefaults;

[HarmonyPatch(typeof(BillUtility), nameof(BillUtility.MakeNewBill))]
public static class Patch_BillUtility_MakeNewBill
{
    public static void Postfix(Bill __result)
    {
        NewBillDefaults.Apply(__result);
    }
}
