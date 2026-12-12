using System.Collections.Generic;
using Verse;

namespace RimTerra.PlaceWorkers
{
    public sealed class PlaceWorker_StonySoil : PlaceWorkerBase
    {
        private static readonly HashSet<string> AllowedTerrainNames = new HashSet<string>
        {
            "Sand",
            "PackedDirt",
            "DryLakeBed"
        };

        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            var terrain = map.terrainGrid.TerrainAt(loc);
            var isStone = terrain.categoryType == TerrainDef.TerrainCategoryType.Stone;
            var allowed = isStone || AllowedTerrainNames.Contains(terrain.defName);

            if (!allowed || terrain.defName == "AncientMegastructure" || IsTerrainBlocked(map, loc))
                return "MustPlaceForStonySoil".Translate();

            return true;
        }
    }
}
