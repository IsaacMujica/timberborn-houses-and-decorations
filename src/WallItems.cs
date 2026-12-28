using BuildingKit;
using Timberborn.BlockSystem;
using Timberborn.BlueprintSystem;
using Timberborn.Localization;

namespace HousesAndDecorations
{
    /// <summary>A decoration that hangs on the wall behind it, so it needs no ground below.</summary>
    public sealed record HouseDecorWallItemSpec : ComponentSpec, IBuiltFromBelow
    {
        /// <summary>How many levels of the item need a wall, counted from its bottom. A small roof over a door may reach
        /// above the house.</summary>
        [Serialize]
        public int WallLevels { get; init; }

        public int LevelsBelow => 4;
    }

    /// <summary>Refuses a wall item where any of its tiles has no wall behind it.</summary>
    public sealed class WallBehindValidator : PlacementRule
    {
        private readonly WallFinder _walls;
        private readonly ILoc _loc;

        public WallBehindValidator(WallFinder walls, ILoc loc)
        {
            _walls = walls;
            _loc = loc;
        }

        protected override string GetRefusal(BlockObject preview) =>
            preview.GetComponent<HouseDecorWallItemSpec>() == null || _walls.HasWall(preview) ? null : _loc.T("HousesAndDecorations.NeedsWall");
    }
}
