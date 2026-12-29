using System;
using System.Collections.Generic;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockObjectTools;
using Timberborn.BlockSystem;
using Timberborn.CoreUI;
using Timberborn.EntityPanelSystem;
using Timberborn.Localization;
using Timberborn.SingletonSystem;
using Timberborn.TemplateSystem;
using Timberborn.ToolPanelSystem;
using Timberborn.ToolSystem;
using Timberborn.TooltipSystem;
using UnityEngine.UIElements;

namespace BuildingKit
{
    /// <summary>A title and one picture button per design. Needs PanelStyle.cs.</summary>
    internal sealed class DesignGrid
    {
        private const float ButtonSize = 46f;
        private const int PerRow = 6;

        private readonly ILoc _loc;
        private readonly ITooltipRegistrar _tooltips;
        private readonly Label _title = PanelStyle.Text();
        private readonly VisualElement _row = PanelStyle.Row(PerRow * (ButtonSize + 4f));

        internal VisualElement Root { get; } = PanelStyle.Box();

        internal DesignGrid(ILoc loc, ITooltipRegistrar tooltips)
        {
            _loc = loc;
            _tooltips = tooltips;
            Root.name = "DesignPictures";   // scripted tests look for it
            Root.Add(_title);
            Root.Add(_row);
        }

        internal void Hide()
        {
            Root.ToggleDisplayStyle(false);
            _row.Clear();
        }

        internal void Show(string titleLocKey, IReadOnlyList<Design> designs, string chosenTemplate, Action<Design> onPicked)
        {
            _row.Clear();
            foreach (var design in designs)
            {
                var chosen = design.TemplateName == chosenTemplate;
                var name = _loc.T(design.Label.DisplayNameLocKey);
                if (chosen) _title.text = _loc.T(titleLocKey, name);
                var button = PanelStyle.Picture(design.Label.Icon.Asset, ButtonSize, chosen ? (Action)null : () => onPicked(design));
                PanelStyle.Frame(button, chosen);
                _tooltips.Register(button, name);
                _row.Add(button);
            }

            Root.ToggleDisplayStyle(designs.Count > 1);
        }
    }

    /// <summary>Beside the rotate and flip buttons while such a building is being placed. Not shown when every design has its own
    /// toolbar button.</summary>
    public sealed class DesignToolFragment : IToolFragment
    {
        private readonly DesignGrid _grid;
        private readonly DesignCatalog _catalog;
        private readonly ToolService _tools;
        private readonly EventBus _eventBus;

        public DesignToolFragment(ILoc loc, ITooltipRegistrar tooltips, DesignCatalog catalog, ToolService tools, EventBus eventBus)
        {
            _grid = new DesignGrid(loc, tooltips);
            _catalog = catalog;
            _tools = tools;
            _eventBus = eventBus;
        }

        public VisualElement InitializeFragment()
        {
            _eventBus.Register(this);
            return _grid.Root;
        }

        [OnEvent]
        public void OnToolEntered(ToolEnteredEvent toolEntered)
        {
            var template = (toolEntered.Tool as BlockObjectTool)?.Template;
            var spec = template?.GetSpec<IDesignSpec>();
            if (spec == null || !_catalog.Grouped) _grid.Hide();
            else _grid.Show(spec.TitleLocKey, _catalog.In(spec.Group), template.GetSpec<TemplateSpec>().TemplateName, design => _tools.SwitchTool(design.Tool));
        }

        [OnEvent]
        public void OnToolExited(ToolExitedEvent toolExited) => _grid.Hide();
    }

    /// <summary>On a finished building: click a picture to change its design. Leave it out where designs may not be changed later.</summary>
    public sealed class DesignFragment : IEntityPanelFragment
    {
        private readonly DesignGrid _grid;
        private readonly DesignCatalog _catalog;
        private readonly DesignChanger _changer;
        private BlockObject _item;
        private IDesignSpec _spec;
        private bool _shown;

        public DesignFragment(ILoc loc, ITooltipRegistrar tooltips, DesignCatalog catalog, DesignChanger changer)
        {
            _grid = new DesignGrid(loc, tooltips);
            _catalog = catalog;
            _changer = changer;
        }

        public VisualElement InitializeFragment() => _grid.Root;

        public void ShowFragment(BaseComponent entity)
        {
            _spec = entity.GetComponent<IDesignSpec>();
            _item = _spec == null ? null : entity.GetComponent<BlockObject>();
            _shown = false;
            UpdateFragment();
        }

        public void ClearFragment()
        {
            _item = null;
            _shown = false;
            _grid.Hide();
        }

        public void UpdateFragment()
        {
            // An unfinished building gets its pictures when the builders are done.
            if (_shown || !_item || !_item.IsFinished) return;
            _shown = true;
            var item = _item;
            var fitting = new List<Design>();
            foreach (var design in _catalog.In(_spec.Group))
            {
                if (_changer.Fits(item, design)) fitting.Add(design);
            }

            _grid.Show(_spec.TitleLocKey, fitting, item.GetComponent<TemplateSpec>().TemplateName, design => _changer.Change(item, design));
        }
    }
}
