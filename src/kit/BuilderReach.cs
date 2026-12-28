using System.Collections.Generic;
using HarmonyLib;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockObjectAccesses;
using Timberborn.BlockSystem;
using Timberborn.BuildingsNavigation;
using Timberborn.Common;
using Timberborn.MapStateSystem;
using UnityEngine;

namespace BuildingKit
{
    /// <summary>For the mod's own spec, as the game finds specs by name and two mods can't have the same one.</summary>
    public interface IBuiltFromBelow
    {
        /// <summary>How many levels below the building builders may stand. The game's own buildings have 1.</summary>
        int LevelsBelow { get; }
    }

    /// <summary>Lets builders work from the ground or paths below on something high, with no floor beside it.</summary>
    public sealed class BuilderReach : BaseComponent, IAwakableComponent, IConstructionSiteAccessProvider
    {
        private readonly MapSize _mapSize;
        private BlockObject _blockObject;
        private BlockObjectAccessGenerator _generator;
        private int _levelsBelow;

        public BuilderReach(MapSize mapSize) => _mapSize = mapSize;

        private int Lowest => Mathf.Max(0, _blockObject.CoordinatesAtBaseZ.z - _levelsBelow);

        private int Highest => _mapSize.TotalSize.z - 1;

        public void Awake()
        {
            _blockObject = GetComponent<BlockObject>();
            _generator = GetComponent<BlockObjectAccessGenerator>();
            _levelsBelow = GetComponent<IBuiltFromBelow>().LevelsBelow;
        }

        public IEnumerable<Vector3> GetAccesses() => _generator.GenerateAccesses(Lowest, Highest);

        internal BoundingBox GetAccessBounds() => _generator.GenerateAccessBounds(Lowest, Highest);
    }

    /// <summary>The game watches for new paths only one level below a waiting site. This watches the whole reach.</summary>
    [HarmonyPatch(typeof(ConstructionSiteAccessible), nameof(ConstructionSiteAccessible.OnEnterUnfinishedState))]
    internal static class WatchPathsBelowPatch
    {
        private static void Postfix(ConstructionSiteAccessible __instance, ref BoundingBox ____bounds)
        {
            var reach = __instance.GetComponent<BuilderReach>();
            if (reach != null) ____bounds = reach.GetAccessBounds();
        }
    }
}
