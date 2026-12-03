using RimWorld;

namespace ColonyDefaults.Colony;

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
