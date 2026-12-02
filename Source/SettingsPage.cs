using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ColonyDefaults;

public static class SettingsPage
{
    private const float RowHeight = 30f;
    private const float ButtonWidth = 110f;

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

        Heading(listing, "ColonyDefaults_NewGamesSection");
        listing.CheckboxLabeled(Texts.Get("ColonyDefaults_EnableNewGameDefaults"), ref Settings.enableNewGameDefaults, Texts.Get("ColonyDefaults_EnableNewGameDefaultsTip"));
        if (ClearRow(listing, "ColonyDefaults_StorytellerDefault", Settings.storytellerDefaults != null))
        {
            Settings.storytellerDefaults = null;
            ColonyDefaultsMod.Save();
        }

        if (ClearRow(listing, "ColonyDefaults_WorldDefault", Settings.worldDefaults != null))
        {
            Settings.worldDefaults = null;
            ColonyDefaultsMod.Save();
        }

        if (ClearRow(listing, "ColonyDefaults_QuestRewardDefault", QuestRewardDefaults.IsSet))
        {
            QuestRewardDefaults.Clear();
        }

        Heading(listing, "ColonyDefaults_NewColonistsSection");
        PawnDefaultRows(listing, PawnDefault.Schedule, ref Settings.applyDefaultSchedule);
        PawnDefaultRows(listing, PawnDefault.WorkPriorities, ref Settings.applyDefaultWorkPriorities);
        PawnDefaultRows(listing, PawnDefault.Assignments, ref Settings.applyDefaultAssignments);

        Heading(listing, "ColonyDefaults_BillTemplatesSection");
        listing.CheckboxLabeled(Texts.Get("ColonyDefaults_EnableBillTemplates"), ref Settings.enableBillTemplates, Texts.Get("ColonyDefaults_EnableBillTemplatesTip"));
        TemplateRows(listing);

        viewHeight = listing.CurHeight + 12f;
        listing.End();
        Widgets.EndScrollView();
    }

    private static void Heading(Listing_Standard listing, string key)
    {
        listing.Gap(8f);
        Text.Font = GameFont.Medium;
        listing.Label(Texts.Get(key));
        Text.Font = GameFont.Small;
        listing.GapLine(6f);
    }

    private static void PawnDefaultRows(Listing_Standard listing, PawnDefault kind, ref bool apply)
    {
        listing.CheckboxLabeled(Texts.Get(kind.ApplyKey), ref apply, Texts.Get(kind.ApplyTipKey));
        if (ClearRow(listing, "ColonyDefaults_ColonistDefault", kind.IsSet(false)))
        {
            kind.Clear(false);
        }

        if (ClearRow(listing, "ColonyDefaults_SlaveDefault", kind.IsSet(true), ModsConfig.IdeologyActive, "ColonyDefaults_SlaveDefaultNeedsIdeology"))
        {
            kind.Clear(true);
        }
    }

    // An indented "<label>: saved/none" line with a Clear button; true when Clear is clicked. A disabled row is greyed with a tooltip naming what it needs.
    private static bool ClearRow(Listing_Standard listing, string labelKey, bool isSet, bool enabled = true, string? disabledTipKey = null)
    {
        Rect row = listing.GetRect(RowHeight);
        if (!enabled)
        {
            GUI.color = Widgets.InactiveColor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(row.x + 24f, row.y, row.width - 24f, row.height), Texts.Get(labelKey));
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = Color.white;
            if (disabledTipKey != null)
            {
                TooltipHandler.TipRegion(row, Texts.Get(disabledTipKey));
            }

            return false;
        }

        Rect label = new Rect(row.x + 24f, row.y, row.width - 24f - ButtonWidth - 8f, row.height);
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

    private static void TemplateRows(Listing_Standard listing)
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
            Widgets.Label(new Rect(row.x + 24f, row.y, row.width - 24f - ButtonWidth - 8f, row.height), templateRows[i]);
            Text.Anchor = TextAnchor.UpperLeft;
            if (Widgets.ButtonText(new Rect(row.xMax - ButtonWidth, row.y + 2f, ButtonWidth, row.height - 4f), Texts.Get("ColonyDefaults_Delete")))
            {
                BillTemplateButton.ConfirmDelete(templates[i]);
            }
        }
    }
}
