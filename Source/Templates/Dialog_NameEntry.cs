using System;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

public class Dialog_NameEntry : Window
{
    private const int MaxNameLength = 40;
    private const string ControlName = "ColonyDefaults_NameEntry";

    private readonly string prompt;
    private readonly string cancelLabel;
    private readonly string acceptLabel;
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
        forcePause = false;
        closeOnClickedOutside = true;
        absorbInputAroundWindow = true;
        doCloseX = true;
    }

    public override Vector2 InitialSize => new Vector2(360f, 150f);

    private bool Valid => !name.Trim().NullOrEmpty();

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

        if (Widgets.ButtonText(buttons.RightHalf().ContractedBy(4f, 0f), acceptLabel, active: Valid))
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
