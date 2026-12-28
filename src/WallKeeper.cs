using System.Collections.Generic;
using Timberborn.BlockSystem;
using Timberborn.EntitySystem;
using Timberborn.SingletonSystem;
using Timberborn.TerrainSystem;
using UnityEngine;

namespace HousesAndDecorations
{
    /// <summary>Takes a wall item down when the wall behind it is gone. It looks one frame later, so a wall that is swapped
    /// for another one in a single step keeps its decorations.</summary>
    public sealed class WallKeeper : ILoadableSingleton, IUpdatableSingleton
    {
        private static readonly Vector3Int[] Sides = { Vector3Int.right, Vector3Int.left, Vector3Int.up, Vector3Int.down };

        private readonly EventBus _eventBus;
        private readonly ITerrainService _terrain;
        private readonly IBlockService _blocks;
        private readonly EntityService _entities;
        private readonly WallFinder _walls;
        private readonly HashSet<Vector3Int> _opened = new HashSet<Vector3Int>();
        private readonly HashSet<BlockObject> _falling = new HashSet<BlockObject>();

        public WallKeeper(EventBus eventBus, ITerrainService terrain, IBlockService blocks, EntityService entities, WallFinder walls)
        {
            _eventBus = eventBus;
            _terrain = terrain;
            _blocks = blocks;
            _entities = entities;
            _walls = walls;
        }

        public void Load()
        {
            _eventBus.Register(this);
            _terrain.TerrainHeightChanged += OnTerrainHeightChanged;
        }

        [OnEvent]
        public void OnBlockObjectUnset(BlockObjectUnsetEvent unsetEvent)
        {
            var removed = unsetEvent.BlockObject;
            if (!DecorationSettings.FallWithWall || removed.GetComponent<HouseDecorWallItemSpec>() != null) return;
            _opened.UnionWith(removed.PositionedBlocks.GetAllCoordinates());
        }

        public void UpdateSingleton()
        {
            if (_opened.Count == 0) return;
            foreach (var tile in _opened)
            {
                foreach (var side in Sides)
                {
                    foreach (var item in _blocks.GetObjectsAt(tile + side))
                    {
                        if (item.GetComponent<HouseDecorWallItemSpec>() != null && !_walls.HasWall(item)) _falling.Add(item);
                    }
                }
            }

            _opened.Clear();
            foreach (var item in _falling) _entities.Delete(item);
            _falling.Clear();
        }

        private void OnTerrainHeightChanged(object sender, TerrainHeightChangeEventArgs args)
        {
            var change = args.Change;
            if (!DecorationSettings.FallWithWall || change.SetTerrain) return;
            for (var z = Mathf.Min(change.From, change.To); z <= Mathf.Max(change.From, change.To); z++)
            {
                _opened.Add(new Vector3Int(change.Coordinates.x, change.Coordinates.y, z));
            }
        }
    }
}
