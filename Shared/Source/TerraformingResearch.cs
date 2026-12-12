using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimTerra
{
    internal sealed class TerraformingResearch
    {
        public const string DefaultPrerequisite = "DeepDrilling";
        private const string ProjectName = "Terraforming";
        private string _managedPrerequisite = DefaultPrerequisite;

        public static IEnumerable<ResearchProjectDef> EligibleProjects()
        {
            // Exclude the entire branch that depends on Terraforming, including hidden links.
            var projects = DefDatabase<ResearchProjectDef>.AllDefsListForReading;
            var excluded = new HashSet<ResearchProjectDef> { DefDatabase<ResearchProjectDef>.GetNamedSilentFail(ProjectName) };
            int previousCount;
            do
            {
                previousCount = excluded.Count;
                foreach (var project in projects)
                {
                    if (project.prerequisites?.Exists(excluded.Contains) == true ||
                        project.hiddenPrerequisites?.Exists(excluded.Contains) == true)
                        excluded.Add(project);
                }
            } while (previousCount != excluded.Count);

            return projects.Where(p => !excluded.Contains(p) && p.Cost > 0 && !string.IsNullOrWhiteSpace(p.label));
        }

        public ResearchProjectDef Apply(string prerequisite)
        {
            var terraforming = DefDatabase<ResearchProjectDef>.GetNamedSilentFail(ProjectName);
            if (terraforming == null)
            {
                Log.Warning("[RimTerra] Terraforming is missing from the research tree. Skipping the prerequisite setting.");
                return null;
            }

            ResearchProjectDef selected = null;
            if (!string.IsNullOrEmpty(prerequisite))
            {
                var eligible = EligibleProjects();
                selected = eligible.FirstOrDefault(p => p.defName == prerequisite);
                if (selected == null)
                {
                    selected = eligible.FirstOrDefault(p => p.defName == DefaultPrerequisite);
                    Log.Warning($"[RimTerra] Research '{prerequisite}' is unavailable. Using {selected?.defName ?? "no prerequisite"} for Terraforming.");
                }
            }

            // Replace only RimTerra's link. Other mods may have added their own requirements.
            if (terraforming.prerequisites == null)
                terraforming.prerequisites = new List<ResearchProjectDef>();

            var requirements = terraforming.prerequisites;
            if (_managedPrerequisite != null && _managedPrerequisite != selected?.defName)
            {
                requirements.RemoveAll(p => p.defName == _managedPrerequisite);
                _managedPrerequisite = null;
            }

            if (selected != null && !requirements.Contains(selected))
            {
                requirements.Add(selected);
                _managedPrerequisite = selected.defName;
            }

            PauseIfBlocked();
            return selected;
        }

        public static void PauseIfBlocked()
        {
            var manager = Current.Game?.researchManager;
            var current = manager?.GetProject();
            if (current?.defName == ProjectName && !current.PrerequisitesCompleted)
                manager.StopProject(current);
        }
    }

    // A different prerequisite may have been selected while this colony was unloaded.
    public sealed class TerraformingGameComponent : GameComponent
    {
        public TerraformingGameComponent(Game game) { }

        public override void LoadedGame()
        {
            TerraformingResearch.PauseIfBlocked();
        }
    }
}
