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

        internal static bool AcceptsTerrain(TerrainDef terrain)
        {
            var isStone = terrain.categoryType == TerrainDef.TerrainCategoryType.Stone;
            return terrain.defName != "AncientMegastructure" && (isStone || AllowedTerrainNames.Contains(terrain.defName));
        }

        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (!AcceptsTerrain(map.terrainGrid.TerrainAt(loc)) || IsTerrainBlocked(map, loc))
                return "MustPlaceForStonySoil".Translate();

            return true;
        }
    }
}
