using System;
using System.Collections.Generic;
using System.Linq;
using OwnToolbarGroup;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.Buildings;
using Timberborn.ConstructionSites;
using Timberborn.EntitySystem;
using Timberborn.RecoverableGoodSystem;
using Timberborn.SelectionSystem;
using Timberborn.SingletonSystem;
using Timberborn.TemplateSystem;
using Timberborn.ToolButtonSystem;
using Timberborn.ToolSystem;
using UnityEngine;

namespace BuildingKit
{
    /// <summary>For the mod's own spec. The spec's class name must start with the mod's name: the game finds specs by class name alone,
    /// and of two mods with the same one only the last keeps its own.</summary>
    public interface IDesignSpec
    {
        /// <summary>All buildings of a group share one toolbar button.</summary>
        string Group { get; }

        /// <summary>Text over the pictures, with {0} for the name of the chosen one, such as "Design: {0}".</summary>
        string TitleLocKey { get; }
    }

    public sealed class Design
    {
        public BlockObjectTool Tool { get; }
        public ToolButton Button { get; }
        public LabeledEntitySpec Label { get; }
        public string TemplateName { get; }

        internal Design(ToolButton button, BlockObjectTool tool)
        {
            Button = button;
            Tool = tool;
            Label = tool.Template.GetSpec<LabeledEntitySpec>();
            TemplateName = tool.Template.GetSpec<TemplateSpec>().TemplateName;
        }
    }

    /// <summary>The player's switch: one toolbar button per group of designs, or a button for every design. The mod's settings page
    /// sets it; until the player does, it follows Better Toolbar, which has room and filters for all of them. Needs ToolbarGroup.cs.</summary>
    public static class DesignButtons
    {
        private static bool? _grouped;

        public static bool GroupedByDefault => !ToolbarGroupModifier.HasBetterToolbar();

        /// <summary>Read once per load, by DesignCatalog.</summary>
        public static bool Grouped
        {
            get => _grouped ?? GroupedByDefault;
            set => _grouped = value;
        }
    }

    /// <summary>Every design is a building of its own with its own tool, so saves, copying and safe removal work as the game
    /// does them. While designs are grouped, this leaves a single button per group in the toolbar: that of the design used last.</summary>
    public sealed class DesignCatalog : ILoadableSingleton, IPostLoadableSingleton
    {
        private readonly ToolButtonService _toolButtons;
        private readonly EventBus _eventBus;
        private readonly Dictionary<string, List<Design>> _groups = new Dictionary<string, List<Design>>();
        private readonly Dictionary<string, Design> _shown = new Dictionary<string, Design>();

        public DesignCatalog(ToolButtonService toolButtons, EventBus eventBus)
        {
            _toolButtons = toolButtons;
            _eventBus = eventBus;
        }

        internal IEnumerable<string> Groups => _groups.Keys;

        internal bool Grouped { get; private set; }

        public void Load() => _eventBus.Register(this);

        public void PostLoad()
        {
            Grouped = DesignButtons.Grouped;
            foreach (var button in _toolButtons.ToolButtons)
            {
                if (!(button.Tool is BlockObjectTool tool)) continue;
                var group = tool.Template.GetSpec<IDesignSpec>()?.Group;
                if (group == null) continue;
                if (!_groups.TryGetValue(group, out var designs)) _groups[group] = designs = new List<Design>();
                designs.Add(new Design(button, tool));
            }

            foreach (var pair in _groups)
            {
                pair.Value.Sort((a, b) => a.Tool.Template.ToolOrder.CompareTo(b.Tool.Template.ToolOrder));
                if (!Grouped) continue;
                _shown[pair.Key] = pair.Value[0];
                foreach (var hidden in pair.Value.Skip(1)) hidden.Button.Root.RemoveFromHierarchy();
            }

            // A scripted test reads this line.
            Debug.Log($"{typeof(DesignCatalog).Assembly.GetName().Name}: {_groups.Values.Sum(designs => designs.Count)} designs in {_groups.Count} groups, "
                + (Grouped ? "one toolbar button per group." : "one toolbar button per design."));
        }

        internal IReadOnlyList<Design> In(string group) => _groups.TryGetValue(group, out var designs) ? designs : (IReadOnlyList<Design>)Array.Empty<Design>();

        [OnEvent]
        public void OnToolEntered(ToolEnteredEvent toolEntered)
        {
            if (!(toolEntered.Tool is BlockObjectTool tool)) return;
            var group = tool.Template.GetSpec<IDesignSpec>()?.Group;
            if (group == null || !_shown.TryGetValue(group, out var old) || old.Tool == tool) return;
            var place = old.Button.Root.parent;
            var chosen = _groups[group].First(design => design.Tool == tool);
            if (place != null)
            {
                place.Insert(place.IndexOf(old.Button.Root), chosen.Button.Root);
                old.Button.Root.RemoveFromHierarchy();
            }

            _shown[group] = chosen;
        }
    }

    /// <summary>Puts another design of the same group in the place of a finished one. No goods are used or given back, so both must
    /// cost the same. What the mod keeps in its own components of the old one is not carried over.</summary>
    public sealed class DesignChanger
    {
        private readonly EntityService _entities;
        private readonly ConstructionFactory _factory;
        private readonly EntitySelectionService _selection;
        private readonly IBlockService _blocks;

        public DesignChanger(EntityService entities, ConstructionFactory factory, EntitySelectionService selection, IBlockService blocks)
        {
            _entities = entities;
            _factory = factory;
            _selection = selection;
            _blocks = blocks;
        }

        /// <summary>A mod's own condition on top of the ones in Fits, given the standing building and the design. Set it in StartMod.</summary>
        public static Func<BlockObject, Design, bool> AlsoNeeds { get; set; }

        /// <summary>True when the design costs the same, needs no tile or use that the building doesn't already have, and still carries
        /// what stands on it.</summary>
        internal bool Fits(BlockObject item, Design design)
        {
            var from = item.GetComponent<BlockObjectSpec>();
            var to = design.Tool.Template.GetSpec<BlockObjectSpec>();
            if (!FitsInPlace(from, to) || !CostsTheSame(item.GetComponent<BuildingSpec>(), design.Tool.Template.GetSpec<BuildingSpec>())) return false;
            if (AlsoNeeds != null && !AlsoNeeds(item, design)) return false;
            return CarriesAsMuch(from, to) || !CarriesSomething(item);
        }

        internal void Change(BlockObject item, Design design)
        {
            // Something may have been built on it since the pictures were shown.
            if (!item || !item.IsFinished || !Fits(item, design)) return;
            var placement = item.Placement;
            item.GetComponent<RecoverableGoodProvider>().DisableGoodRecovery();
            _entities.Delete(item);
            _selection.Select(_factory.CreateAsFinished(new EntitySetup.Builder(design.Tool.Template.Blueprint), placement));
        }

        internal static bool FitsInPlace(BlockObjectSpec from, BlockObjectSpec to)
        {
            if (from.Size != to.Size || from.Blocks.Length != to.Blocks.Length) return false;
            for (var k = 0; k < to.Blocks.Length; k++)
            {
                if ((to.Blocks[k].Occupations & ~from.Blocks[k].Occupations) != 0 || to.Blocks[k].MatterBelow != from.Blocks[k].MatterBelow) return false;
            }

            return true;
        }

        internal static bool CostsTheSame(BuildingSpec now, BuildingSpec then) => now.BuildingCost.Length == then.BuildingCost.Length
            && now.BuildingCost.All(good => then.BuildingCost.Any(other => other.Id == good.Id && other.Amount == good.Amount));

        internal static bool CarriesAsMuch(BlockObjectSpec from, BlockObjectSpec to)
        {
            for (var k = 0; k < to.Blocks.Length; k++)
            {
                if (to.Blocks[k].Stackable != from.Blocks[k].Stackable) return false;
            }

            return true;
        }

        private bool CarriesSomething(BlockObject item)
        {
            foreach (var tile in item.PositionedBlocks.GetAllCoordinates())
            {
                var above = tile + Vector3Int.forward;
                foreach (var other in _blocks.GetObjectsAt(above))
                {
                    if (other != item && other.PositionedBlocks.GetFoundationCoordinates().Contains(above)) return true;
                }
            }

            return false;
        }
    }
}
