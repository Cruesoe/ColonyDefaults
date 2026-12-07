using System.Collections.Generic;
using ColonyDefaults.Templates;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

// The vanilla look; the UI Rethemed add-on draws its own page when Core is active.
public static class SettingsPage
{
    private const float RowHeight = 30f;
    private const float ButtonWidth = 110f;
    private const float ChoiceWidth = 200f;
    private const float Indent = 24f;

    private static readonly Listing_Standard listing = new Listing_Standard();
    private static Vector2 scroll;
    private static float viewHeight = 600f;

    private static ColonyDefaultsSettings Settings => ColonyDefaultsMod.Settings;

    public static void Draw(Rect inRect)
    {
        Rect view = new Rect(0f, 0f, inRect.width - 16f, viewHeight);
        Widgets.BeginScrollView(inRect, ref scroll, view);
        listing.Begin(view);

        Section("ColonyDefaults_NewGamesSection", DefaultEntry.NewGame);
        Section("ColonyDefaults_NewColonistsSection", DefaultEntry.NewColonists);
        Section("ColonyDefaults_ColonySection", DefaultEntry.Colony);

        Heading("ColonyDefaults_TemplatesSection");
        Switch("ColonyDefaults_EnableBillTemplates", ref Settings.enableBillTemplates);
        Switch("ColonyDefaults_EnablePolicyTemplates", ref Settings.enablePolicyTemplates);
        Switch("ColonyDefaults_EnableStorageTemplates", ref Settings.enableStorageTemplates);
        Switch("ColonyDefaults_EnableSurgeryTemplates", ref Settings.enableSurgeryTemplates);
        if (ForageSpots.Available)
        {
            Switch("ColonyDefaults_EnableForageTemplates", ref Settings.enableForageTemplates);
        }
        else
        {
            Rect row = listing.GetRect(Text.LineHeight);
            listing.Gap(listing.verticalSpacing);
            bool off = false;
            Widgets.CheckboxLabeled(row, Texts.Get("ColonyDefaults_EnableForageTemplates"), ref off, disabled: true);
            TooltipHandler.TipRegion(row, Texts.Get("ColonyDefaults_EnableForageTemplatesNeedsMod"));
        }

        TemplateRows();

        viewHeight = listing.CurHeight + 12f;
        listing.End();
        Widgets.EndScrollView();
    }

    private static void Section(string key, List<DefaultEntry> entries)
    {
        Heading(key);
        foreach (DefaultEntry entry in entries)
        {
            EntryRows(entry);
        }
    }

    private static void Heading(string key)
    {
        listing.Gap(8f);
        Text.Font = GameFont.Medium;
        listing.Label(Texts.Get(key));
        Text.Font = GameFont.Small;
        listing.GapLine(6f);
    }

    private static void Switch(string key, ref bool on)
    {
        bool before = on;
        listing.CheckboxLabeled(Texts.Get(key), ref on, Texts.Get(key + "Tip"));
        if (on != before)
        {
            ColonyDefaultsMod.Save();
        }
    }

    private static void EntryRows(DefaultEntry entry)
    {
        bool on = entry.On;
        listing.CheckboxLabeled(Texts.Get(entry.labelKey), ref on, Texts.Get(entry.tipKey));
        entry.On = on;
        if (entry.CanClear && ClearRow(entry.HasSlaveDefault ? "ColonyDefaults_ColonistDefault" : "ColonyDefaults_SavedDefault", entry.IsSet, true, null))
        {
            entry.Clear();
        }

        if (entry.HasSlaveDefault && ClearRow("ColonyDefaults_SlaveDefault", entry.SlaveIsSet, ModsConfig.IdeologyActive, "ColonyDefaults_SlaveDefaultNeedsIdeology"))
        {
            entry.ClearSlave();
        }

        foreach (DefaultOption option in entry.options)
        {
            OptionRow(option);
        }
    }

    private static void OptionRow(DefaultOption option)
    {
        Rect row = listing.GetRect(RowHeight);
        Rect inner = new Rect(row.x + Indent, row.y, row.width - Indent, row.height);
        string label = Texts.Get(option.labelKey);
        TooltipHandler.TipRegion(row, Texts.Get(option.tipKey));
        switch (option.kind)
        {
            case DefaultOption.Kind.Toggle:
                bool value = option.getBool();
                Widgets.CheckboxLabeled(inner, label, ref value);
                if (value != option.getBool())
                {
                    option.setBool(value);
                }

                break;
            case DefaultOption.Kind.Slider:
                Rect name = inner.LeftHalf();
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(name, label);
                Text.Anchor = TextAnchor.UpperLeft;
                float current = option.getFloat();
                Rect slider = inner.RightHalf();
                float picked = Widgets.HorizontalSlider(new Rect(slider.x, slider.y + 4f, slider.width, slider.height - 4f), current, option.min, option.max, true, option.Text(current), null, null, option.Step);
                if (picked != current)
                {
                    option.setFloat(picked);
                }

                break;
            case DefaultOption.Kind.Choice:
                Text.Anchor = TextAnchor.MiddleLeft;
                Widgets.Label(new Rect(inner.x, inner.y, inner.width - ChoiceWidth - 8f, inner.height), label);
                Text.Anchor = TextAnchor.UpperLeft;
                if (Widgets.ButtonText(new Rect(inner.xMax - ChoiceWidth, inner.y + 2f, ChoiceWidth, inner.height - 4f), option.current()))
                {
                    List<FloatMenuOption> menu = new List<FloatMenuOption>();
                    foreach ((string text, Def? icon, bool _, System.Action pick) in option.choices())
                    {
                        menu.Add(icon is ThingDef thing ? new FloatMenuOption(text, pick, thing) : new FloatMenuOption(text, pick));
                    }

                    Find.WindowStack.Add(new FloatMenu(menu));
                }

                break;
        }
    }

    private static bool ClearRow(string labelKey, bool isSet, bool enabled, string? disabledTipKey)
    {
        Rect row = listing.GetRect(RowHeight);
        Rect label = new Rect(row.x + Indent, row.y, row.width - Indent - ButtonWidth - 8f, row.height);
        if (!enabled)
        {
            GUI.color = Widgets.InactiveColor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(label, Texts.Get(labelKey));
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
            if (disabledTipKey != null)
            {
                TooltipHandler.TipRegion(row, Texts.Get(disabledTipKey));
            }

            return false;
        }

        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(label, Texts.Get(labelKey));
        GUI.color = isSet ? Color.white : Widgets.InactiveColor;
        Text.Anchor = TextAnchor.MiddleRight;
        Widgets.Label(label, Texts.Get(isSet ? "ColonyDefaults_Saved" : "ColonyDefaults_NotSaved"));
        Text.Anchor = TextAnchor.UpperLeft;
        GUI.color = Color.white;
        Rect button = new Rect(row.xMax - ButtonWidth, row.y + 2f, ButtonWidth, row.height - 4f);
        return Widgets.ButtonText(button, Texts.Get("ColonyDefaults_Clear"), active: isSet) && isSet;
    }

    private static void TemplateRows()
    {
        List<SavedTemplate> templates = TemplateLibrary.Rows;
        List<string> labels = TemplateLibrary.Labels;
        if (templates.Count == 0)
        {
            GUI.color = Widgets.InactiveColor;
            listing.Label(Texts.Get("ColonyDefaults_TemplatesNone"));
            GUI.color = Color.white;
            return;
        }

        for (int i = 0; i < templates.Count; i++)
        {
            Rect row = listing.GetRect(RowHeight);
            if (i % 2 == 1)
            {
                Widgets.DrawLightHighlight(row);
            }

            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(row.x + Indent, row.y, row.width - Indent - ButtonWidth - 8f, row.height), labels[i]);
            Text.Anchor = TextAnchor.UpperLeft;
            if (Widgets.ButtonText(new Rect(row.xMax - ButtonWidth, row.y + 2f, ButtonWidth, row.height - 4f), Texts.Get("ColonyDefaults_Delete")))
            {
                TemplateLibrary.ConfirmDelete(templates[i]);
            }
        }
    }
}
