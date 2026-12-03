using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ColonyDefaults;

// Named allowed areas, by label and color, made on every new player home map in place of the game's single unnamed one.
public static class AreaDefaults
{
    private const float ButtonWidth = 120f;

    public static bool Enabled => ColonyDefaultsMod.Settings.applyAreaDefaults;

    public static bool IsSet => ColonyDefaultsMod.Settings.defaultAreas is { Count: > 0 };

    public static void Clear()
    {
        ColonyDefaultsMod.Settings.defaultAreas = null;
    }

    // Areas are left empty; the player draws them on the map.
    public static void Apply(AreaManager manager)
    {
        List<AreaRecord>? saved = ColonyDefaultsMod.Settings.defaultAreas;
        Map map = manager.map;
        if (!Enabled || saved == null || saved.Count == 0 || map.wasSpawnedViaGravShipLanding || !map.IsPlayerHome)
        {
            return;
        }

        List<Area_Allowed> existing = new List<Area_Allowed>();
        foreach (Area area in manager.AllAreas)
        {
            if (area is Area_Allowed allowed)
            {
                existing.Add(allowed);
            }
        }

        for (int i = 0; i < saved.Count; i++)
        {
            Area_Allowed? area = i < existing.Count ? existing[i] : null;
            if (area == null && !manager.TryMakeNewAllowed(out area))
            {
                break;
            }

            area.SetLabel(saved[i].label);
            area.SetColor(saved[i].color);
        }
    }

    public static void SaveCurrent(Map map)
    {
        List<AreaRecord> saved = new List<AreaRecord>();
        foreach (Area area in map.areaManager.AllAreas)
        {
            if (area is Area_Allowed allowed)
            {
                saved.Add(new AreaRecord { label = allowed.Label, color = allowed.Color });
            }
        }

        ColonyDefaultsMod.Settings.defaultAreas = saved;
        ColonyDefaultsMod.Save();
        SoundDefOf.Tick_High.PlayOneShotOnCamera();
        Messages.Message("ColonyDefaults_AreaDefaultsSaved".Translate(saved.Count), MessageTypeDefOf.PositiveEvent, historical: false);
    }

    // Bottom left, level with the window's close button.
    public static void DrawButton(Rect inRect, Map map)
    {
        Rect button = new Rect(inRect.x, inRect.yMax - Window.CloseButSize.y + 3f, ButtonWidth, Window.CloseButSize.y);
        Text.Font = GameFont.Small;
        TooltipHandler.TipRegion(button, Texts.Get("ColonyDefaults_SetAreaDefaultsTip"));
        if (Widgets.ButtonText(button, Texts.SetAsDefault))
        {
            SaveCurrent(map);
        }
    }
}
