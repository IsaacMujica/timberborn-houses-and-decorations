using System;
using System.Collections.Generic;
using HarmonyLib;
using Timberborn.BlockSystem;
using Timberborn.EntitySystem;
using Timberborn.TerrainPhysics;

namespace BuildingKit
{
    /// <summary>After loading, the game deletes every building it can't reach upwards from the ground, tile by tile. This keeps
    /// the ones a mod vouches for. What stands on such a building is still deleted, unless it is kept too.</summary>
    public static class KeptOnLoad
    {
        private static readonly List<Func<BlockObject, bool>> Rules = new List<Func<BlockObject, bool>>();

        /// <summary>Call it once, in StartMod. The rule must not keep anything of a town, as it outlives it.</summary>
        public static void Add(Func<BlockObject, bool> keep) => Rules.Add(keep);

        [HarmonyPatch(typeof(TerrainPhysicsPostLoader), "RemoveBlockObjects")]
        private static class Patch
        {
            private static void Prefix(EntityRegistry ____entityRegistry, HashSet<BlockObject> ____validBlockObjects)
            {
                foreach (var entity in ____entityRegistry.Entities)
                {
                    var blockObject = entity.GetComponent<BlockObject>();
                    if (blockObject == null || ____validBlockObjects.Contains(blockObject)) continue;
                    foreach (var keep in Rules)
                    {
                        if (!keep(blockObject)) continue;
                        ____validBlockObjects.Add(blockObject);
                        break;
                    }
                }
            }
        }
    }
}
