using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimTerra
{
    internal class RimTerraSettings : ModSettings
    {
        public string Prerequisite = TerraformingResearch.DefaultPrerequisite;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref Prerequisite, "terraformingPrerequisite", TerraformingResearch.DefaultPrerequisite);
        }
    }

    public class RimTerra : Mod
    {
        private readonly RimTerraSettings _settings;
        private readonly TerraformingResearch _research = new TerraformingResearch();
        private readonly QuickSearchWidget _search = new QuickSearchWidget();
        private ResearchProjectDef _selected;
        private List<ResearchProjectDef> _projects;
        private List<ResearchProjectDef> _matches;
        private Vector2 _scroll;

        public RimTerra(ModContentPack content) : base(content)
        {
            _settings = GetSettings<RimTerraSettings>();
            // The mod constructor runs before research definitions have been loaded.
            LongEventHandler.ExecuteWhenFinished(() => _selected = _research.Apply(_settings.Prerequisite));
        }

        public override string SettingsCategory() => Content.Name;

        public override void WriteSettings()
        {
            _selected = _research.Apply(_settings.Prerequisite);
            _projects = null;
            _matches = null;
            _search.Reset();
            base.WriteSettings();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            if (_projects == null)
            {
                _projects = TerraformingResearch.EligibleProjects()
                    .OrderByDescending(p => p.defName == TerraformingResearch.DefaultPrerequisite)
                    .ThenBy(p => p.label)
                    .ToList();
                FilterProjects();
            }

            var listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label(_selected == null
                ? "RimTerra_Unrestricted".Translate()
                : "RimTerra_Requires".Translate(_selected.LabelCap));
            listing.Label("RimTerra_Help".Translate());
            listing.Gap();
            if (listing.RadioButton("RimTerra_None".Translate(), _selected == null))
                Select(null);

            listing.GapLine();
            _search.OnGUI(listing.GetRect(QuickSearchWidget.WidgetHeight), FilterProjects);
            listing.Gap();
            if (_matches.Count == 0)
                listing.Label("RimTerra_NoResults".Translate());
            else
                DrawProjects(listing.GetRect(inRect.height - listing.CurHeight));
            listing.End();
        }

        private void FilterProjects()
        {
            _scroll = Vector2.zero;
            _matches = _projects.Where(p => _search.filter.Matches(p.label) ||
                _search.filter.Matches(p.defName) || _search.filter.Matches(p.modContentPack?.Name)).ToList();
            _search.noResultsMatched = _matches.Count == 0;
        }

        private void DrawProjects(Rect rect)
        {
            const float rowHeight = 32f;
            var view = new Rect(0f, 0f, rect.width - 20f, _matches.Count * rowHeight);
            Widgets.BeginScrollView(rect, ref _scroll, view);
            int firstRow = Mathf.Max(0, (int)(_scroll.y / rowHeight));
            int endRow = Mathf.Min(_matches.Count, Mathf.CeilToInt((_scroll.y + rect.height) / rowHeight));
            for (int i = firstRow; i < endRow; i++)
            {
                var project = _matches[i];
                var row = new Rect(0f, i * rowHeight, view.width, rowHeight);
                var label = project.defName == TerraformingResearch.DefaultPrerequisite
                    ? "RimTerra_Default".Translate(project.LabelCap)
                    : project.LabelCap;
                if (project.modContentPack != null && !project.modContentPack.IsCoreMod)
                    label += "  (" + project.modContentPack.Name + ")";

                Widgets.DrawHighlightIfMouseover(row);
                TooltipHandler.TipRegion(row, project.defName);
                if (Widgets.RadioButtonLabeled(row, label.ToString().Truncate(row.width - 32f), project == _selected))
                    Select(project);
            }
            Widgets.EndScrollView();
        }

        private void Select(ResearchProjectDef project)
        {
            _selected = project;
            _settings.Prerequisite = project?.defName ?? string.Empty;
        }
    }
}