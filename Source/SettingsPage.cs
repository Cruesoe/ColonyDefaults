using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

// The vanilla look; the UI Rethemed add-on draws its own page when Core is active.
public static class SettingsPage
{
    private const float RowHeight = 30f;
    private const float ButtonWidth = 110f;
    private const float Indent = 24f;

    private static readonly Listing_Standard listing = new Listing_Standard();
    private static Vector2 scroll;
    private static float viewHeight = 600f;

    // Template row labels, rebuilt when a template is saved or deleted.
    private static readonly List<string> templateRows = new List<string>();
    private static int templateRevision = -1;

    private static ColonyDefaultsSettings Settings => ColonyDefaultsMod.Settings;

    public static void Draw(Rect inRect)
    {
        Rect view = new Rect(0f, 0f, inRect.width - 16f, viewHeight);
        Widgets.BeginScrollView(inRect, ref scroll, view);
        listing.Begin(view);

        Heading("ColonyDefaults_NewGamesSection");
        foreach (DefaultEntry entry in DefaultEntry.NewGame)
        {
            EntryRows(entry);
        }

        Heading("ColonyDefaults_NewColonistsSection");
        foreach (DefaultEntry entry in DefaultEntry.NewColonists)
        {
            EntryRows(entry);
        }

        Heading("ColonyDefaults_BillTemplatesSection");
        listing.CheckboxLabeled(Texts.Get("ColonyDefaults_EnableBillTemplates"), ref Settings.enableBillTemplates, Texts.Get("ColonyDefaults_EnableBillTemplatesTip"));
        TemplateRows();

        viewHeight = listing.CurHeight + 12f;
        listing.End();
        Widgets.EndScrollView();
    }

    private static void Heading(string key)
    {
        listing.Gap(8f);
        Text.Font = GameFont.Medium;
        listing.Label(Texts.Get(key));
        Text.Font = GameFont.Small;
        listing.GapLine(6f);
    }

    private static void EntryRows(DefaultEntry entry)
    {
        bool on = entry.On;
        listing.CheckboxLabeled(Texts.Get(entry.labelKey), ref on, Texts.Get(entry.tipKey));
        entry.On = on;
        if (ClearRow(entry.HasSlaveDefault ? "ColonyDefaults_ColonistDefault" : "ColonyDefaults_SavedDefault", entry.IsSet, true, null))
        {
            entry.Clear();
        }

        if (entry.HasSlaveDefault && ClearRow("ColonyDefaults_SlaveDefault", entry.SlaveIsSet, ModsConfig.IdeologyActive, "ColonyDefaults_SlaveDefaultNeedsIdeology"))
        {
            entry.ClearSlave();
        }
    }

    // An indented "<label>: saved/none" line with a Clear button; true when Clear is clicked. A disabled row is greyed with a tooltip naming what it needs.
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

    public static List<string> TemplateLabels()
    {
        List<BillTemplate> templates = BillTemplates.All;
        if (templateRevision != BillTemplates.Revision || templateRows.Count != templates.Count)
        {
            templateRevision = BillTemplates.Revision;
            templateRows.Clear();
            foreach (BillTemplate template in templates)
            {
                templateRows.Add("ColonyDefaults_TemplateRow".Translate(template.name, template.bills.Count));
            }
        }

        return templateRows;
    }

    private static void TemplateRows()
    {
        List<BillTemplate> templates = BillTemplates.All;
        List<string> labels = TemplateLabels();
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
                BillTemplateButton.ConfirmDelete(templates[i]);
            }
        }
    }
}
