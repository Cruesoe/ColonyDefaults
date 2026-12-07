using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

// Stockpiles and storage groups are saved by their label and matched by label when loaded.
public static class SlotGroupLabels
{
    public static string? Label(ISlotGroup? group)
    {
        return group == null ? null : SlotGroup.GetGroupLabel(group);
    }

    public static ISlotGroup? Find(Map? map, string? label)
    {
        if (label == null || map == null)
        {
            return null;
        }

        foreach (SlotGroup slotGroup in map.haulDestinationManager.AllGroupsListInPriorityOrder)
        {
            ISlotGroup group = slotGroup.StorageGroup != null ? slotGroup.StorageGroup : slotGroup;
            if (SlotGroup.GetGroupLabel(group) == label)
            {
                return group;
            }
        }

        return null;
    }
}
