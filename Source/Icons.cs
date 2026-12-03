using ColonyDefaults.Templates;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

[StaticConstructorOnStartup]
public static class Icons
{
    public static readonly Texture2D MakeDefault = ContentFinder<Texture2D>.Get("UI/Buttons/MakeDefault", reportFailure: false) ?? TexButton.Save;
    public static readonly Texture2D BillTemplates = ContentFinder<Texture2D>.Get("ColonyDefaults/BillTemplates");
}
