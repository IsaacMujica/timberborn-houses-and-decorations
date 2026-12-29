using Bindito.Core;
using BuildingKit;
using ModSettings.Core;
using Timberborn.Modding;
using Timberborn.SettingsSystem;

namespace HousesAndDecorations.Settings
{
    public sealed class SettingsConfigurator : Configurator
    {
        protected override void Configure() => Bind<DecorationModSettings>().AsSingleton();
    }

    public sealed class DecorationModSettings : ModSettingsOwner
    {
        public DecorationModSettings(ISettings settings, ModSettingsOwnerRegistry registry, ModRepository repository)
            : base(settings, registry, repository)
        {
        }

        protected override string ModId => "LocalAI.HousesAndDecorations";

        public override ModSettingsContext ChangeableOn => ModSettingsContext.All;

        public ModSetting<bool> FallWithWall { get; } =
            new ModSetting<bool>(true, ModSettingDescriptor.CreateLocalized("HousesAndDecorations.Setting.FallWithWall"));

        /// <summary>Off by default with Better Toolbar, on without it. A town that is open keeps its buttons until the next load.</summary>
        public ModSetting<bool> GroupDesigns { get; } =
            new ModSetting<bool>(DesignButtons.GroupedByDefault, ModSettingDescriptor.CreateLocalized("HousesAndDecorations.Setting.GroupDesigns"));

        protected override void OnAfterLoad()
        {
            GroupDesigns.ValueChanged += (_, _) => Apply();
            FallWithWall.ValueChanged += (_, _) => Apply();
            Apply();
        }

        private void Apply()
        {
            DecorationSettings.FallWithWall = FallWithWall.Value;
            DesignButtons.Grouped = GroupDesigns.Value;
        }
    }
}
