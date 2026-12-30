using System;
using System.IO;
using System.Reflection;
using Bindito.Core;
using BuildingKit;
using HarmonyLib;
using Timberborn.BlockSystem;
using Timberborn.EntityPanelSystem;
using Timberborn.ModManagerScene;
using Timberborn.Particles;
using Timberborn.TemplateInstantiation;
using Timberborn.ToolPanelSystem;

namespace HousesAndDecorations
{
    public sealed class HousesAndDecorationsStarter : IModStarter
    {
        internal static string ModPath { get; private set; }

        public void StartMod(IModEnvironment modEnvironment)
        {
            ModPath = modEnvironment.ModPath;
            DesignChanger.AlsoNeeds = WallDesigns.Fits;
            KeptOnLoad.Add(item => item.GetComponent<HouseDecorWallItemSpec>() != null);
            new Harmony("LocalAI.HousesAndDecorations").PatchAll(typeof(HousesAndDecorationsStarter).Assembly);
        }
    }

    [Context("Game")]
    public sealed class HousesAndDecorationsConfigurator : Configurator
    {
        protected override void Configure()
        {
            Bind<WallFinder>().AsSingleton();
            Bind<WallKeeper>().AsSingleton();
            Bind<BuilderReach>().AsTransient();
            Bind<DesignCatalog>().AsSingleton();
            Bind<DesignChanger>().AsSingleton();
            Bind<DesignToolFragment>().AsSingleton();
            Bind<DesignFragment>().AsSingleton();
            Bind<HouseDecorCosyHome>().AsTransient();
            Bind<CosyHomeFragment>().AsSingleton();
            MultiBind<IBlockObjectValidator>().To<WallBehindValidator>().AsSingleton();
            MultiBind<TemplateModule>().ToProvider<Templates>().AsSingleton();
            MultiBind<ToolPanelModule>().ToProvider<ToolPanels>().AsSingleton();
            MultiBind<EntityPanelModule>().ToProvider<EntityPanels>().AsSingleton();
            OptionalModSettings.Install(HousesAndDecorationsStarter.ModPath, Install);
        }

        private sealed class Templates : IProvider<TemplateModule>
        {
            public TemplateModule Get()
            {
                var builder = new TemplateModule.Builder();
                builder.AddDecorator<HouseDecorWallItemSpec, BuilderReach>();
                builder.AddDecorator<HouseDecorCosyHomeSpec, HouseDecorCosyHome>();
                builder.AddDecorator<HouseDecorCosyHome, ParticlesCache>();
                return builder.Build();
            }
        }

        private sealed class ToolPanels : IProvider<ToolPanelModule>
        {
            private readonly DesignToolFragment _designs;

            public ToolPanels(DesignToolFragment designs) => _designs = designs;

            public ToolPanelModule Get()
            {
                var builder = new ToolPanelModule.Builder();
                builder.AddFragment(_designs, 25);
                return builder.Build();
            }
        }

        private sealed class EntityPanels : IProvider<EntityPanelModule>
        {
            private readonly DesignFragment _designs;
            private readonly CosyHomeFragment _cosyHome;

            public EntityPanels(DesignFragment designs, CosyHomeFragment cosyHome)
            {
                _designs = designs;
                _cosyHome = cosyHome;
            }

            public EntityPanelModule Get()
            {
                var builder = new EntityPanelModule.Builder();
                builder.AddMiddleFragment(_designs);
                builder.AddMiddleFragment(_cosyHome);
                return builder.Build();
            }
        }
    }

    [Context("MainMenu")]
    public sealed class HousesAndDecorationsMenuConfigurator : Configurator
    {
        protected override void Configure() => OptionalModSettings.Install(HousesAndDecorationsStarter.ModPath, Install);
    }
}
