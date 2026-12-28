using System;
using System.IO;
using System.Reflection;
using Bindito.Core;

namespace BuildingKit
{
    /// <summary>Adds the settings page when eMka's Mod Settings is installed. Its part of the mod is kept in a .bin file, because the game
    /// would load a .dll at once and fail without Mod Settings. For Mod.dll the file is Mod.ModSettings.bin, with the configurator
    /// Mod.Settings.SettingsConfigurator in it. Needs ProblemLog.cs.</summary>
    internal static class OptionalModSettings
    {
        private static readonly string Mod = typeof(OptionalModSettings).Assembly.GetName().Name;
        private static Assembly _assembly;

        /// <summary>Call it in a configurator of "Game" and in one of "MainMenu": OptionalModSettings.Install(modPath, Install).</summary>
        internal static void Install(string modPath, Action<IConfigurator> install)
        {
            try
            {
                if (Find("ModSettings.Core") == null) return;
                if (_assembly == null)
                {
                    AppDomain.CurrentDomain.AssemblyResolve += (_, args) => Find(new AssemblyName(args.Name).Name);
                    _assembly = Assembly.Load(File.ReadAllBytes(Path.Combine(modPath, Mod + ".ModSettings.bin")));
                }

                install((IConfigurator)Activator.CreateInstance(_assembly.GetType(Mod + ".Settings.SettingsConfigurator", true)));
            }
            catch (Exception error)
            {
                ProblemLog.Once("the settings page could not be added", error);
            }
        }

        private static Assembly Find(string name)
        {
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.GetName().Name == name) return assembly;
            }

            return null;
        }
    }
}
