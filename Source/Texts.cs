using System.Collections.Generic;
using Verse;

namespace ColonyDefaults;

// Translated on first use and kept for the session, so draw code doesn't translate every frame.
public static class Texts
{
    private static readonly Dictionary<string, string> Keyed = new Dictionary<string, string>();

    public static string Get(string key)
    {
        if (!Keyed.TryGetValue(key, out string? text))
        {
            text = key.Translate();
            Keyed[key] = text;
        }

        return text;
    }
}
