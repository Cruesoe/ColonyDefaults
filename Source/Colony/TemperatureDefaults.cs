using RimWorld;

namespace ColonyDefaults;

// Starting target temperature for newly built coolers and heaters (and buildings derived from them).
public static class TemperatureDefaults
{
    public static void Apply(CompTempControl comp)
    {
        ColonyDefaultsSettings settings = ColonyDefaultsMod.Settings;
        if (!settings.applyTemperatureDefaults)
        {
            return;
        }

        if (comp.parent is Building_Cooler)
        {
            comp.TargetTemperature = settings.coolerTemperature;
        }
        else if (comp.parent is Building_Heater)
        {
            comp.TargetTemperature = settings.heaterTemperature;
        }
    }
}
