using System;
using System.Collections.Generic;
using ColonyDefaults;
using ColonyDefaults.Templates;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonyDefaultsUIRethemed;

[StaticConstructorOnStartup]
public static class CoreSettingsPage
{
    private const string NewGameKey = "NewGame";
    private const string ColonistsKey = "Colonists";
    private const string ColonyKey = "Colony";
    private const string TemplatesKey = "Templates";
    private const float Gap = 12f;
    private const float RowHeight = 28f;

    private static readonly Texture2D NewGameTex = CoreWidgets.Icon("globe");
    private static readonly Texture2D ColonistsTex = CoreWidgets.Icon("users");
    private static readonly Texture2D ColonyTex = CoreWidgets.Icon("house-line");
    private static readonly Texture2D TemplatesTex = CoreWidgets.Icon("clipboard-text");

    // Every card starts open; a player's collapse lasts for the session.
    private static readonly HashSet<string> open = new HashSet<string> { NewGameKey, ColonistsKey, ColonyKey, TemplatesKey };
    private static readonly SettingsCards cards = new SettingsCards("ColonyDefaults", () => open);
    private static readonly Func<float, float, float> leftCards = LeftCards;
    private static readonly Func<float, float, float> rightCards = RightCards;
    private static readonly Action<Listing_Standard> newGameCard = listing => EntriesCard(listing, DefaultEntry.NewGame);
    private static readonly Action<Listing_Standard> colonistsCard = listing => EntriesCard(listing, DefaultEntry.NewColonists);
    private static readonly Action<Listing_Standard> colonyCard = listing => EntriesCard(listing, DefaultEntry.Colony);
    private static readonly Action<Listing_Standard> templatesCard = TemplatesCard;

    private static readonly Dictionary<DefaultOption, Func<List<ChoiceSection>>> choiceMenus = new Dictionary<DefaultOption, Func<List<ChoiceSection>>>();
    private static readonly Dictionary<string, Texture2D> optionIcons = new Dictionary<string, Texture2D>();

    private static Vector2 leftScroll;
    private static float leftHeight;
    private static Vector2 rightScroll;
    private static float rightHeight;

    private static readonly Dictionary<int, string> onSummaries = new Dictionary<int, string>();
    private static readonly Dictionary<int, string> savedSummaries = new Dictionary<int, string>();
    private static string? category;

    static CoreSettingsPage()
    {
        SettingsWindow.UseTheme(ColonyDefaultsMod.Instance);
        ColonyDefaultsMod.ThemedSettings = Draw;
    }

    public static void Draw(Rect rect)
    {
        float half = Mathf.Floor((rect.width - Gap) / 2f);
        try
        {
            leftHeight = cards.Column(new Rect(rect.x, rect.y, half, rect.height), ref leftScroll, leftHeight, leftCards);
            rightHeight = cards.Column(new Rect(rect.xMax - half, rect.y, half, rect.height), ref rightScroll, rightHeight, rightCards);
        }
        finally
        {
            Theme.CloseScrolls();
            Theme.Reset();
        }

        cards.Finish();
        SettingsCards.ThemeButton(rect, category ??= ColonyDefaultsMod.Instance.SettingsCategory());
    }

    private static float LeftCards(float y, float width)
    {
        y = cards.Card(y, width, NewGameKey, NewGameTex, Texts.Get("ColonyDefaults_NewGamesSection"), OnSummary(DefaultEntry.NewGame), newGameCard);
        return cards.Card(y + SettingsCards.CardGap, width, TemplatesKey, TemplatesTex, Texts.Get("ColonyDefaults_TemplatesSection"), SavedSummary(), templatesCard);
    }

    private static float RightCards(float y, float width)
    {
        y = cards.Card(y, width, ColonistsKey, ColonistsTex, Texts.Get("ColonyDefaults_NewColonistsSection"), OnSummary(DefaultEntry.NewColonists), colonistsCard);
        return cards.Card(y + SettingsCards.CardGap, width, ColonyKey, ColonyTex, Texts.Get("ColonyDefaults_ColonySection"), OnSummary(DefaultEntry.Colony), colonyCard);
    }

    private static string OnSummary(List<DefaultEntry> entries)
    {
        int key = DefaultEntry.CountOn(entries) * 100 + entries.Count;
        if (!onSummaries.TryGetValue(key, out string? text))
        {
            text = "ColonyDefaults_OnSummary".Translate(key / 100, entries.Count);
            onSummaries[key] = text;
        }

        return text;
    }

    private static string SavedSummary()
    {
        int count = TemplateLibrary.Rows.Count;
        if (!savedSummaries.TryGetValue(count, out string? text))
        {
            text = "ColonyDefaults_SavedSummary".Translate(count);
            savedSummaries[count] = text;
        }

        return text;
    }

    private static void EntriesCard(Listing_Standard listing, List<DefaultEntry> entries)
    {
        listing.ColumnWidth -= 2f;
        foreach (DefaultEntry entry in entries)
        {
            Entry(listing, entry);
        }
    }

    private static void Entry(Listing_Standard listing, DefaultEntry entry)
    {
        bool on = entry.On;
        SettingsCards.Tick(listing, Texts.Get(entry.labelKey), ref on, Texts.Get(entry.tipKey));
        entry.On = on;
        if (entry.CanClear)
        {
            string clearKey = entry.HasSlaveDefault ? "ColonyDefaults_ClearColonistDefault" : "ColonyDefaults_ClearSaved";
            if (SettingsCards.ResetButton(listing, Texts.Get(clearKey), entry.IsSet, Texts.Get("ColonyDefaults_ClearTip"), Texts.Get("ColonyDefaults_NothingSaved")))
            {
                cards.Later(entry.Clear);
            }
        }

        if (entry.HasSlaveDefault)
        {
            bool ideology = ModsConfig.IdeologyActive;
            string nothing = Texts.Get(ideology ? "ColonyDefaults_NothingSaved" : "ColonyDefaults_SlaveDefaultNeedsIdeology");
            if (SettingsCards.ResetButton(listing, Texts.Get("ColonyDefaults_ClearSlaveDefault"), ideology && entry.SlaveIsSet, Texts.Get("ColonyDefaults_ClearTip"), nothing))
            {
                cards.Later(entry.ClearSlave);
            }
        }

        if (entry.options.Count > 0)
        {
            Options(listing, entry.options);
        }

        listing.Gap(8f);
    }

    private static void Options(Listing_Standard listing, List<DefaultOption> options)
    {
        float rail = SettingsCards.SubTickRail(listing);
        foreach (DefaultOption option in options)
        {
            string label = Texts.Get(option.labelKey);
            string tip = Texts.Get(option.tipKey);
            switch (option.kind)
            {
                case DefaultOption.Kind.Toggle:
                    bool value = option.getBool();
                    SettingsCards.SubTick(listing, ref rail, label, ref value, tip);
                    if (value != option.getBool())
                    {
                        option.setBool(value);
                    }

                    break;
                case DefaultOption.Kind.Slider:
                    cards.Slider(listing, label, tip, option.getFloat(), option.min, option.max, option.Step, option.textFunc, option.usual, option.setFloat);
                    break;
                case DefaultOption.Kind.Choice:
                    Rect line = listing.GetRect(RowHeight);
                    listing.Gap(2f);
                    cards.Dropdown(line, label, option.current(), IconFor(option), tip, MenuFor(option));
                    break;
            }
        }
    }

    private static Texture2D IconFor(DefaultOption option)
    {
        if (!optionIcons.TryGetValue(option.iconName, out Texture2D? icon))
        {
            icon = CoreWidgets.Icon(option.iconName);
            optionIcons[option.iconName] = icon;
        }

        return icon;
    }

    private static Func<List<ChoiceSection>> MenuFor(DefaultOption option)
    {
        if (!choiceMenus.TryGetValue(option, out Func<List<ChoiceSection>>? menu))
        {
            menu = () =>
            {
                ChoiceSection section = new ChoiceSection();
                foreach ((string text, Def? icon, bool on, Action pick) in option.choices())
                {
                    section.items.Add(new ChoiceItem
                    {
                        label = text,
                        icon = icon is ThingDef thing ? thing.uiIcon : null,
                        iconAsIs = true,
                        on = on,
                        tick = true,
                        action = pick
                    });
                }

                return new List<ChoiceSection> { section };
            };
            choiceMenus[option] = menu;
        }

        return menu;
    }

    private static void Switch(Listing_Standard listing, string key, ref bool on)
    {
        bool before = on;
        SettingsCards.Tick(listing, Texts.Get(key), ref on, Texts.Get(key + "Tip"));
        if (on != before)
        {
            ColonyDefaultsMod.Save();
        }
    }

    private static void TemplatesCard(Listing_Standard listing)
    {
        listing.ColumnWidth -= 2f;
        ColonyDefaultsSettings settings = ColonyDefaultsMod.Settings;
        Switch(listing, "ColonyDefaults_EnableBillTemplates", ref settings.enableBillTemplates);
        Switch(listing, "ColonyDefaults_EnablePolicyTemplates", ref settings.enablePolicyTemplates);
        Switch(listing, "ColonyDefaults_EnableStorageTemplates", ref settings.enableStorageTemplates);
        Switch(listing, "ColonyDefaults_EnableSurgeryTemplates", ref settings.enableSurgeryTemplates);
        if (ForageSpots.Available)
        {
            Switch(listing, "ColonyDefaults_EnableForageTemplates", ref settings.enableForageTemplates);
        }
        else
        {
            bool off = false;
            SettingsCards.Tick(listing, null!, Theme.TextDim, Texts.Get("ColonyDefaults_EnableForageTemplates"), ref off, Texts.Get("ColonyDefaults_EnableForageTemplatesNeedsMod"), false);
        }

        listing.Gap(6f);

        List<SavedTemplate> templates = TemplateLibrary.Rows;
        if (templates.Count == 0)
        {
            SettingsCards.Hint(listing, Texts.Get("ColonyDefaults_TemplatesNone"));
            return;
        }

        List<string> labels = TemplateLibrary.Labels;
        string delete = Texts.Get("ColonyDefaults_Delete");
        float buttonWidth = CoreWidgets.ButtonWidth(delete, true);
        for (int i = 0; i < templates.Count; i++)
        {
            Rect row = listing.GetRect(RowHeight);
            listing.Gap(2f);
            Theme.Label(new Rect(row.x, row.y, row.width - buttonWidth - 8f, row.height), labels[i], TextAnchor.MiddleLeft, Theme.TextBright);
            if (CoreWidgets.Button(new Rect(row.xMax - buttonWidth, row.y, buttonWidth, row.height), delete, CoreWidgets.DeleteTex, Theme.HighlightRed))
            {
                SavedTemplate template = templates[i];
                cards.Confirm("ColonyDefaults_TemplateDeleteConfirmAny".Translate(template.name), () => TemplateLibrary.Delete(template));
            }
        }
    }
}
