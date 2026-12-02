using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ColonyDefaults;

// One saved bill, by defName and name only, so it carries between games; a specific pawn restriction is never kept.
public class BillRecord : IExposable
{
    public string recipe = string.Empty;
    public string? customName;
    public bool suspended;
    public float ingredientSearchRadius = 999f;
    public IntRange allowedSkillRange = new IntRange(0, 20);
    public bool slavesOnly;
    public bool mechsOnly;
    public bool nonMechsOnly;
    public string? style;
    public bool globalStyle = true;

    public List<string> allowedIngredients = new List<string>();
    // Every special filter's state when saved; filters added by mods later keep the recipe's default.
    public Dictionary<string, bool> specialFilters = new Dictionary<string, bool>();
    public FloatRange filterHitPoints = FloatRange.ZeroToOne;
    public QualityRange filterQuality = QualityRange.All;

    // Null for a bill that isn't a production bill.
    public string? repeatMode;
    public int repeatCount = 1;
    public int targetCount = 10;
    public bool pauseWhenSatisfied;
    public int unpauseWhenYouHave = 5;
    public bool includeEquipped;
    public bool includeTainted;
    public FloatRange hpRange = FloatRange.ZeroToOne;
    public QualityRange qualityRange = QualityRange.All;
    public bool limitToAllowedStuff;
    public string? storeMode;
    // Stockpiles and storage groups by their label; matched by label when loaded.
    public string? storeGroup;
    public string? includeGroup;

    public void ExposeData()
    {
        Scribe_Values.Look(ref recipe, "recipe", string.Empty);
        Scribe_Values.Look(ref customName, "customName");
        Scribe_Values.Look(ref suspended, "suspended");
        Scribe_Values.Look(ref ingredientSearchRadius, "ingredientSearchRadius", 999f);
        Scribe_Values.Look(ref allowedSkillRange, "allowedSkillRange", new IntRange(0, 20));
        Scribe_Values.Look(ref slavesOnly, "slavesOnly");
        Scribe_Values.Look(ref mechsOnly, "mechsOnly");
        Scribe_Values.Look(ref nonMechsOnly, "nonMechsOnly");
        Scribe_Values.Look(ref style, "style");
        Scribe_Values.Look(ref globalStyle, "globalStyle", true);
        Scribe_Collections.Look(ref allowedIngredients, "allowedIngredients", LookMode.Value);
        Scribe_Collections.Look(ref specialFilters, "specialFilters", LookMode.Value, LookMode.Value);
        Scribe_Values.Look(ref filterHitPoints, "filterHitPoints", FloatRange.ZeroToOne);
        Scribe_Values.Look(ref filterQuality, "filterQuality", QualityRange.All);
        Scribe_Values.Look(ref repeatMode, "repeatMode");
        Scribe_Values.Look(ref repeatCount, "repeatCount", 1);
        Scribe_Values.Look(ref targetCount, "targetCount", 10);
        Scribe_Values.Look(ref pauseWhenSatisfied, "pauseWhenSatisfied");
        Scribe_Values.Look(ref unpauseWhenYouHave, "unpauseWhenYouHave", 5);
        Scribe_Values.Look(ref includeEquipped, "includeEquipped");
        Scribe_Values.Look(ref includeTainted, "includeTainted");
        Scribe_Values.Look(ref hpRange, "hpRange", FloatRange.ZeroToOne);
        Scribe_Values.Look(ref qualityRange, "qualityRange", QualityRange.All);
        Scribe_Values.Look(ref limitToAllowedStuff, "limitToAllowedStuff");
        Scribe_Values.Look(ref storeMode, "storeMode");
        Scribe_Values.Look(ref storeGroup, "storeGroup");
        Scribe_Values.Look(ref includeGroup, "includeGroup");
        allowedIngredients ??= new List<string>();
        specialFilters ??= new Dictionary<string, bool>();
    }
}
