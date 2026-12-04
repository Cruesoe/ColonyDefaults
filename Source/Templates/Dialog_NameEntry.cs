using System;
using System.Text.RegularExpressions;
using UnityEngine;
using Verse;

namespace ColonyDefaults.Templates;

public class Dialog_NameEntry : Window
{
    private const int MaxNameLength = 40;
    private const string ControlName = "ColonyDefaults_NameEntry";

    // The characters the game's policy rename box accepts, since policy templates load under their template name.
    private static readonly Regex ValidName = new Regex(@"^[\p{L}0-9 '\-]*$");

    private readonly string prompt;
    private readonly string cancelLabel;
    private readonly string acceptLabel;
    private readonly string invalidTip;
    private readonly Action<string> accept;
    private string name;
    private bool focused;

    public Dialog_NameEntry(string name, string prompt, Action<string> accept)
    {
        this.name = name;
        this.prompt = prompt;
        this.accept = accept;
        cancelLabel = "Cancel".Translate();
        acceptLabel = "OK".Translate();
        invalidTip = "InvalidName".Translate();
        forcePause = false;
        closeOnClickedOutside = true;
        absorbInputAroundWindow = true;
        doCloseX = true;
    }

    public override Vector2 InitialSize => new Vector2(360f, 150f);

    private bool Valid => !name.Trim().NullOrEmpty() && ValidName.IsMatch(name);

    public override void DoWindowContents(Rect inRect)
    {
        Text.Font = GameFont.Small;
        Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, 26f), prompt);
        GUI.SetNextControlName(ControlName);
        name = Widgets.TextField(new Rect(inRect.x, inRect.y + 30f, inRect.width, 30f), name);
        if (name.Length > MaxNameLength)
        {
            name = name.Substring(0, MaxNameLength);
        }

        if (!focused)
        {
            UI.FocusControl(ControlName, this);
            focused = true;
        }

        Rect buttons = new Rect(inRect.x, inRect.yMax - 32f, inRect.width, 32f);
        if (Widgets.ButtonText(buttons.LeftHalf().ContractedBy(4f, 0f), cancelLabel))
        {
            Close();
        }

        Rect accept = buttons.RightHalf().ContractedBy(4f, 0f);
        if (!Valid && !name.Trim().NullOrEmpty())
        {
            TooltipHandler.TipRegion(accept, invalidTip);
        }

        if (Widgets.ButtonText(accept, acceptLabel, active: Valid))
        {
            OnAcceptKeyPressed();
        }
    }

    public override void OnAcceptKeyPressed()
    {
        if (!Valid)
        {
            return;
        }

        accept(name.Trim());
        Close();
    }
}
