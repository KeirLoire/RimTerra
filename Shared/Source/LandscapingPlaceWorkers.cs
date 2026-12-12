using Verse;

namespace RimTerra.PlaceWorkers
{
    public sealed class PlaceWorker_ShallowWater : PlaceWorkerBase
    {
        private static bool CanDigPond(TerrainDef terrain)
        {
            if (terrain.IsWater || terrain.IsRiver || terrain.IsOcean)
                return false;

            // Reuse the terrain rules without requiring the research for making those soils.
            return PlaceWorker_StonySoil.AcceptsTerrain(terrain)
                || PlaceWorker_RichSoil.AcceptsTerrain(terrain)
                || terrain.defName == "Gravel"
                || terrain.defName == "SoilRich"
                || terrain.defName == "FungalGravel"
                || terrain.defName == "Mud";
        }

        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (!CanDigPond(map.terrainGrid.TerrainAt(loc)) || IsTerrainBlocked(map, loc))
                return "RimTerra_WaterRequiresLand".Translate();

            return true;
        }
    }

    public sealed class PlaceWorker_BiomeSoil : PlaceWorkerBase
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            var source = map.terrainGrid.TerrainAt(loc).defName;
            var allowed = source == "Gravel" || source == "Soil" || source == "SoilRich";

            if (!allowed || IsTerrainBlocked(map, loc))
                return "RimTerra_BiomeSoilRequiresSoil".Translate();

            return true;
        }
    }
}
