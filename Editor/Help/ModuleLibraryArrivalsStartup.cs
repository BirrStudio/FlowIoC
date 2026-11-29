#if UNITY_EDITOR

using System.Collections.Generic;
using System.IO;
using FlowIoC.Editor.AgentRules;
using FlowIoC.Editor.ModuleInstall;

namespace FlowIoC.Editor.Help
{
    /// <summary>
    /// Brings each package's arrivals record up to date when the Editor loads, not only when the
    /// Module Library is drawn. A project that never opened the Library under one version would
    /// otherwise write its first record under the next, and a first record flags nothing - so the
    /// modules that version brought would never be marked NEW. Seeded here, the record names what
    /// the installed version ships, and the next update flags what it adds. A first install still
    /// flags nothing: every module is new to it.
    /// </summary>
    internal class ModuleLibraryArrivalsStartup
    {
        internal void Run()
        {
            string projectRoot = new ProjectRoot().Resolve();
            var seeded = new HashSet<string>();

            foreach (ModulePage page in PackageModuleSections.Found())
            {
                var payload = new ModulePayload(page.GetType().Assembly);

                if (seeded.Add(payload.PackageName + "@" + payload.PackageVersion))
                    Seed(payload, projectRoot);
            }
        }

        /// <summary>One package's record, written the way the Library writes it when it draws.</summary>
        internal void Seed(ModulePayload payload, string projectRoot)
        {
            if (!payload.IsResolved || string.IsNullOrEmpty(payload.PackageName))
                return;

            if (!payload.Source().TryList(out string[] folders, out _))
                return;

            var names = new string[folders.Length];

            for (int index = 0; index < folders.Length; index++)
                names[index] = Path.GetFileName(folders[index]);

            new ModuleLibraryArrivals(payload.PackageName, payload.PackageVersion, projectRoot).NewFolders(names);
        }
    }
}

#endif
