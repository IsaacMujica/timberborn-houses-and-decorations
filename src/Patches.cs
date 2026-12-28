using System.Collections.Generic;
using HarmonyLib;
using Timberborn.AreaSelectionSystem;
using Timberborn.BlockSystem;
using Timberborn.Coordinates;
using UnityEngine;

namespace HousesAndDecorations
{
    /// <summary>The game only offers tiles on top of ground or roofs, at that height. A wall item goes in front of the wall
    /// the player points at, at the height pointed at.</summary>
    [HarmonyPatch(typeof(AreaPicker), "GetBlocks")]
    internal static class PointAtWallPatch
    {
        private static bool Prefix(Ray startRay, PlaceableBlockObjectSpec blockObjectSpec, FlipMode flipMode, ref IEnumerable<Placement> __result)
        {
            if (blockObjectSpec.GetSpec<HouseDecorWallItemSpec>() == null || WallFinder.Current == null) return true;
            if (!WallFinder.Current.TryPlaceOnWall(startRay, flipMode, out var placement)) return true;
            __result = new[] { placement };
            return false;
        }
    }

    /// <summary>The game shows a red preview only for buildings that stand on something, and hides all others.</summary>
    [HarmonyPatch(typeof(BlockObject), nameof(BlockObject.IsAlmostValid))]
    internal static class ShowRedPreviewPatch
    {
        private static void Postfix(BlockObject __instance, ref bool __result)
        {
            if (!__result && __instance.IsPreview && __instance.GetComponent<HouseDecorWallItemSpec>() != null) __result = true;
        }
    }
}
