using System;
using System.Collections.Generic;
using ColonyDefaults;
using UIRethemed.Core;
using UnityEngine;
using Verse;

namespace ColonyDefaultsUIRethemed;

[StaticConstructorOnStartup]
public static class CoreSettingsPage
{
    private const string NewGameKey = "NewGame";
    private const string ColonistsKey = "Colonists";
    private const string TemplatesKey = "Templates";
    private const float Gap = 12f;
    private const float RowHeight = 28f;

    private static readonly Texture2D NewGameTex = CoreWidgets.Icon("globe");
    private static readonly Texture2D ColonistsTex = CoreWidgets.Icon("users");
    private static readonly Texture2D TemplatesTex = CoreWidgets.Icon("clipboard-text");

    // Every card starts open; a player's collapse lasts for the session.
    private static readonly HashSet<string> open = new HashSet<string> { NewGameKey, ColonistsKey, TemplatesKey };
    private static readonly SettingsCards cards = new SettingsCards("ColonyDefaults", () => open);
    private static readonly Func<float, float, float> leftCards = LeftCards;
    private static readonly Func<float, float, float> rightCards = RightCards;
    private static readonly Action<Listing_Standard> newGameCard = NewGameCard;
    private static readonly Action<Listing_Standard> colonistsCard = ColonistsCard;
    private static readonly Action<Listing_Standard> templatesCard = TemplatesCard;

    private static Vector2 leftScroll;
    private static float leftHeight;
    private static Vector2 rightScroll;
    private static float rightHeight;

    // "n of m on" and "n saved" summaries, built when their count changes.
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
        return cards.Card(y + SettingsCards.CardGap, width, TemplatesKey, TemplatesTex, Texts.Get("ColonyDefaults_BillTemplatesSection"), SavedSummary(), templatesCard);
    }

    private static float RightCards(float y, float width)
    {
        return cards.Card(y, width, ColonistsKey, ColonistsTex, Texts.Get("ColonyDefaults_NewColonistsSection"), OnSummary(DefaultEntry.NewColonists), colonistsCard);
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
        int count = BillTemplates.All.Count;
        if (!savedSummaries.TryGetValue(count, out string? text))
        {
            text = "ColonyDefaults_SavedSummary".Translate(count);
            savedSummaries[count] = text;
        }

        return text;
    }

    private static void NewGameCard(Listing_Standard listing)
    {
        listing.ColumnWidth -= 2f;
        foreach (DefaultEntry entry in DefaultEntry.NewGame)
        {
            Entry(listing, entry);
        }
    }

    private static void ColonistsCard(Listing_Standard listing)
    {
        listing.ColumnWidth -= 2f;
        foreach (DefaultEntry entry in DefaultEntry.NewColonists)
        {
            Entry(listing, entry);
        }
    }

    private static void Entry(Listing_Standard listing, DefaultEntry entry)
    {
        bool on = entry.On;
        SettingsCards.Tick(listing, Texts.Get(entry.labelKey), ref on, Texts.Get(entry.tipKey));
        entry.On = on;
        string clearKey = entry.HasSlaveDefault ? "ColonyDefaults_ClearColonistDefault" : "ColonyDefaults_ClearSaved";
        if (SettingsCards.ResetButton(listing, Texts.Get(clearKey), entry.IsSet, Texts.Get("ColonyDefaults_ClearTip"), Texts.Get("ColonyDefaults_NothingSaved")))
        {
            cards.Later(entry.Clear);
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

        listing.Gap(8f);
    }

    private static void TemplatesCard(Listing_Standard listing)
    {
        listing.ColumnWidth -= 2f;
        ColonyDefaultsSettings settings = ColonyDefaultsMod.Settings;
        bool on = settings.enableBillTemplates;
        SettingsCards.Tick(listing, Texts.Get("ColonyDefaults_EnableBillTemplates"), ref on, Texts.Get("ColonyDefaults_EnableBillTemplatesTip"));
        if (on != settings.enableBillTemplates)
        {
            settings.enableBillTemplates = on;
            ColonyDefaultsMod.Save();
        }

        List<BillTemplate> templates = BillTemplates.All;
        if (templates.Count == 0)
        {
            SettingsCards.Hint(listing, Texts.Get("ColonyDefaults_TemplatesNone"));
            return;
        }

        List<string> labels = SettingsPage.TemplateLabels();
        string delete = Texts.Get("ColonyDefaults_Delete");
        float buttonWidth = CoreWidgets.ButtonWidth(delete, true);
        for (int i = 0; i < templates.Count; i++)
        {
            Rect row = listing.GetRect(RowHeight);
            listing.Gap(2f);
            Theme.Label(new Rect(row.x, row.y, row.width - buttonWidth - 8f, row.height), labels[i], TextAnchor.MiddleLeft, Theme.TextBright);
            if (CoreWidgets.Button(new Rect(row.xMax - buttonWidth, row.y, buttonWidth, row.height), delete, CoreWidgets.DeleteTex, Theme.HighlightRed))
            {
                BillTemplate template = templates[i];
                cards.Confirm("ColonyDefaults_TemplateDeleteConfirm".Translate(template.name), () => BillTemplates.Delete(template));
            }
        }
    }
}
