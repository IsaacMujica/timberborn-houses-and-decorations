using Timberborn.BlockSystem;

namespace BuildingKit
{
    /// <summary>A rule for where the player may place something. The game also asks its validators while a save loads, when
    /// neighbours may not be there yet, and deletes what fails. So this asks the mod only about previews.</summary>
    public abstract class PlacementRule : IBlockObjectValidator
    {
        public bool IsValid(BlockObject blockObject, out string errorMessage)
        {
            errorMessage = blockObject.IsPreview ? GetRefusal(blockObject) : null;
            return errorMessage == null;
        }

        /// <summary>The translated reason for the player, an empty text to refuse without one, or null when it may be placed.</summary>
        protected abstract string GetRefusal(BlockObject preview);
    }
}
