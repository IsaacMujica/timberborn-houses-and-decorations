using System;
using Timberborn.BlockSystem;
using Timberborn.Coordinates;
using Timberborn.GridTraversing;
using Timberborn.LevelVisibilitySystem;
using Timberborn.SingletonSystem;
using Timberborn.TerrainSystem;
using UnityEngine;

namespace HousesAndDecorations
{
    /// <summary>Knows what counts as a wall, and which wall the player points at.</summary>
    public sealed class WallFinder : ILoadableSingleton
    {
        private readonly IBlockService _blocks;
        private readonly ITerrainService _terrain;
        private readonly GridTraversal _gridTraversal;
        private readonly ILevelVisibilityService _visibility;

        public WallFinder(IBlockService blocks, ITerrainService terrain, GridTraversal gridTraversal, ILevelVisibilityService visibility)
        {
            _blocks = blocks;
            _terrain = terrain;
            _gridTraversal = gridTraversal;
            _visibility = visibility;
        }

        /// For the patches, which can't be given services. Each loaded game replaces it.
        internal static WallFinder Current { get; private set; }

        public void Load() => Current = this;

        public bool HasWall(BlockObject item)
        {
            // One step back in the item's own directions, so all four turns and the mirrored form work.
            var back = item.TransformCoordinates(new Vector3Int(0, 1, 0)) - item.TransformCoordinates(Vector3Int.zero);
            var levels = item.GetComponent<HouseDecorWallItemSpec>().WallLevels;
            for (var x = 0; x < item.Blocks.Size.x; x++)
            {
                for (var z = 0; z < levels; z++)
                {
                    if (!IsWall(item.TransformCoordinates(new Vector3Int(x, 0, z)) + back)) return false;
                }
            }

            return true;
        }

        /// <summary>The tile in front of the wall under the pointer, turned to hang on it. False when a floor, a roof or
        /// nothing comes first.</summary>
        public bool TryPlaceOnWall(Ray ray, FlipMode flipMode, out Placement placement)
        {
            placement = default;
            foreach (var step in _gridTraversal.TraverseRay(ray))
            {
                var tile = step.Coordinates;
                if (!_terrain.Contains(new Vector2Int(tile.x, tile.y)) || !_visibility.BlockIsVisible(tile) || !IsWall(tile)) continue;
                if (step.Face.z != 0) return false;
                var front = tile + step.Face;
                if (!_terrain.Contains(new Vector2Int(front.x, front.y))) return false;
                placement = new Placement(front, FacingAwayFrom(step.Face), flipMode);
                return true;
            }

            return false;
        }

        private static Orientation FacingAwayFrom(Vector3Int face)
        {
            foreach (Orientation orientation in Enum.GetValues(typeof(Orientation)))
            {
                if (orientation.Transform(new Vector3Int(0, 1, 0)) == -face) return orientation;
            }

            throw new ArgumentException($"{face} is not the side of a tile.");
        }

        private bool IsWall(Vector3Int tile)
        {
            if (_terrain.Underground(tile)) return true;
            foreach (var other in _blocks.GetObjectsAt(tile))
            {
                if (other.GetComponent<HouseDecorWallItemSpec>() == null
                    && other.PositionedBlocks.TryGetBlock(tile, out var block)
                    && IsBody(other.Blocks, block.Occupation)) return true;
            }

            return false;
        }

        /// <summary>Most work buildings leave the Top of their highest level free, so asking for Middle and Top alone leaves only
        /// houses and other flat roofs. Things without a Top anywhere (campfire, bridge, bench, fence) have no wall. A slim tile
        /// (no Top, no Corners) counts only in a building wider than one tile, so not the head of a lantern or a lever.</summary>
        private static bool IsBody(Blocks blocks, BlockOccupations use)
        {
            if (!use.Intersects(BlockOccupations.Middle)) return false;
            if (use.Intersects(BlockOccupations.Top)) return true;
            if (!use.Intersects(BlockOccupations.Corners) && blocks.Size.x * blocks.Size.y == 1) return false;
            foreach (var block in blocks.GetAllBlocks())
            {
                if (block.Occupation.Intersects(BlockOccupations.Top)) return true;
            }

            return false;
        }
    }
}
