using Bindito.Core;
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

        protected override void OnAfterLoad()
        {
            FallWithWall.ValueChanged += (_, _) => Apply();
            Apply();
        }

        private void Apply() => DecorationSettings.FallWithWall = FallWithWall.Value;
    }
}
