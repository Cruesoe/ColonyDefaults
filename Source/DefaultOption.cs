using System;
using System.Collections.Generic;
using Verse;

namespace ColonyDefaults;

// A value under a default on the settings pages: a tick, a slider or a choice from a list.
public class DefaultOption
{
    public enum Kind
    {
        Toggle,
        Slider,
        Choice
    }

    public readonly Kind kind;
    public readonly string labelKey;
    public readonly string tipKey;

    public Func<bool> getBool = () => false;
    public Action<bool> setBool = _ => { };

    public Func<float> getFloat = () => 0f;
    public Action<float> setFloat = _ => { };
    public float min;
    public float max;
    public float step = 1f;
    public float usual;
    public Func<float, string> format = value => value.ToString();

    public Func<string> current = () => string.Empty;
    // Each choice's label, icon (may be null) and whether it's the current one; picking calls pick.
    public Func<List<(string label, Def? icon, bool on, Action pick)>> choices = () => new List<(string, Def?, bool, Action)>();
    // Phosphor icon name for the UI Rethemed page.
    public string iconName = "list";

    // Text as a delegate made once, for slider widgets that take one every frame.
    public readonly Func<float, string> textFunc;

    private float lastValue = float.NaN;
    private string lastText = string.Empty;

    public DefaultOption(Kind kind, string labelKey, string tipKey)
    {
        this.kind = kind;
        this.labelKey = labelKey;
        this.tipKey = tipKey;
        textFunc = Text;
    }

    // Formatted only when the value changes, so draw code doesn't build the text every frame.
    public string Text(float value)
    {
        if (value != lastValue)
        {
            lastValue = value;
            lastText = format(value);
        }

        return lastText;
    }
}
