using BuildingKit;
using Timberborn.BlockSystem;
using Timberborn.BlueprintSystem;

namespace HousesAndDecorations
{
    /// <summary>One look of a decoration. All designs of a group share one toolbar button and cost the same.</summary>
    public sealed record HouseDecorDesignSpec : ComponentSpec, IDesignSpec
    {
        [Serialize]
        public string Group { get; init; }

        public string TitleLocKey => "HousesAndDecorations.Design";
    }

    internal static class WallDesigns
    {
        /// <summary>A design may not need more wall than there is.</summary>
        internal static bool Fits(BlockObject item, Design design)
        {
            var wall = design.Tool.Template.GetSpec<HouseDecorWallItemSpec>();
            var now = item.GetComponent<HouseDecorWallItemSpec>();
            return wall == null ? now == null : now != null && wall.WallLevels <= now.WallLevels;
        }
    }
}
