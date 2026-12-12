using System.Collections.Generic;
using Verse;

namespace RimTerra.PlaceWorkers
{
    public sealed class PlaceWorker_StonySoil : PlaceWorkerBase
    {
        private static readonly HashSet<string> AllowedTerrainNames = new HashSet<string>
        {
            "Sand",
            "PackedDirt"
        };

        internal static bool AcceptsTerrain(TerrainDef terrain)
        {
            return terrain.categoryType == TerrainDef.TerrainCategoryType.Stone || AllowedTerrainNames.Contains(terrain.defName);
        }

        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (!AcceptsTerrain(map.terrainGrid.TerrainAt(loc)) || IsTerrainBlocked(map, loc))
                return "MustPlaceForStonySoil".Translate();

            return true;
        }
    }
}
