using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ColonyDefaults.Templates;

// A thing filter by defName; special filters added by mods after saving keep their current state when restored.
public class FilterRecord : IExposable
{
    public List<string> allowed = new List<string>();
    public Dictionary<string, bool> specialFilters = new Dictionary<string, bool>();
    public FloatRange hitPoints = FloatRange.ZeroToOne;
    public QualityRange quality = QualityRange.All;

    public static FilterRecord Capture(ThingFilter filter)
    {
        FilterRecord record = new FilterRecord
        {
            hitPoints = filter.AllowedHitPointsPercents,
            quality = filter.AllowedQualityLevels
        };
        foreach (ThingDef def in filter.AllowedThingDefs)
        {
            record.allowed.Add(def.defName);
        }

        foreach (SpecialThingFilterDef special in DefDatabase<SpecialThingFilterDef>.AllDefsListForReading)
        {
            record.specialFilters[special.defName] = filter.Allows(special);
        }

        return record;
    }

    // Works on a copy and copies it back once, so the filter's change callback runs once. Defs the parent filter doesn't allow are left out.
    public void Restore(ThingFilter filter, ThingFilter? parent)
    {
        ThingFilter copy = new ThingFilter();
        copy.CopyAllowancesFrom(filter);
        HashSet<string> wanted = new HashSet<string>(allowed);
        foreach (ThingDef def in new List<ThingDef>(copy.AllowedThingDefs))
        {
            if (!wanted.Contains(def.defName))
            {
                copy.SetAllow(def, false);
            }
        }

        foreach (string defName in allowed)
        {
            ThingDef? def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def != null && (parent == null || parent.Allows(def)))
            {
                copy.SetAllow(def, true);
            }
        }

        foreach (KeyValuePair<string, bool> entry in specialFilters)
        {
            SpecialThingFilterDef? special = DefDatabase<SpecialThingFilterDef>.GetNamedSilentFail(entry.Key);
            if (special != null)
            {
                copy.SetAllow(special, entry.Value);
            }
        }

        copy.AllowedHitPointsPercents = hitPoints;
        copy.AllowedQualityLevels = quality;
        filter.CopyAllowancesFrom(copy);
    }

    public void ExposeData()
    {
        ExposeFields("allowed", "specialFilters", "hitPoints", "quality");
    }

    // Saves the fields directly into the owner's node; bill records keep their own labels.
    public void ExposeFields(string allowedLabel, string specialLabel, string hitPointsLabel, string qualityLabel)
    {
        Scribe_Collections.Look(ref allowed, allowedLabel, LookMode.Value);
        Scribe_Collections.Look(ref specialFilters, specialLabel, LookMode.Value, LookMode.Value);
        Scribe_Values.Look(ref hitPoints, hitPointsLabel, FloatRange.ZeroToOne);
        Scribe_Values.Look(ref quality, qualityLabel, QualityRange.All);
        allowed ??= new List<string>();
        specialFilters ??= new Dictionary<string, bool>();
    }
}
