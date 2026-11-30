#if UNITY_EDITOR

using System.Collections.Generic;
using FlowIoC.Editor.Addressables;
using FlowIoC.Editor.AgentRules;
using FlowIoC.Editor.ModuleInstall;

namespace FlowIoC.Editor.Help
{
    /// <summary>
    /// The first page of a group of modules a package ships together - the Publishing Modules -
    /// with an Install All button that copies in every module of the group the project does not
    /// have. The pages of the group are found by their <see cref="ModulePage.Category"/>, so the
    /// overview names its modules only for the order they install in.
    /// </summary>
    internal abstract class ModuleCategoryOverview : HelpPage
    {
        private HelpAction _install;
        private bool _anyMissing;
        private double _checkedAt = double.NegativeInfinity;

        protected ModuleCategoryOverview() : base(null)
        {
        }

        /// <summary>
        /// Install All while a module of the group is missing, Installed once none is. The answer
        /// is cached for a second: the banner asks every repaint, and each asking walks the
        /// project's asmdefs.
        /// </summary>
        public override HelpAction Action =>
            _install ??= new HelpAction(
                () => Missing() ? "Install All " + Category : "Installed",
                Missing,
                InstallAllFromPackage);

        private bool Missing()
        {
            if (UnityEditor.EditorApplication.timeSinceStartup - _checkedAt < 1d)
                return _anyMissing;

            ModuleInstaller installer = Installer();
            _anyMissing = installer != null && AnyMissing(installer);
            _checkedAt = UnityEditor.EditorApplication.timeSinceStartup;

            return _anyMissing;
        }

        /// <summary>The installer over the package this overview ships in, or null outside one.</summary>
        private ModuleInstaller Installer()
        {
            var payload = new ModulePayload(GetType().Assembly);

            return payload.IsResolved
                ? new ModuleInstaller(new ProjectRoot().Resolve(), payload.Source())
                : null;
        }

        private void InstallAllFromPackage()
        {
            _checkedAt = double.NegativeInfinity;

            ModuleInstaller installer = Installer();

            if (installer == null)
                return;

            IReadOnlyList<string> installed = InstallAll(installer);
            UnityEditor.AssetDatabase.Refresh();

            // Their screens are addressable the way a module page's Install makes them.
            var folders = new List<string>();

            foreach (string folder in installed)
                folders.Add(installer.TargetOf(folder));

            new InstalledScreenAddressables().Register(new ProjectRoot().Resolve(), folders);

            UnityEditor.EditorUtility.DisplayDialog(
                "Install All " + Category,
                installed.Count == 0
                    ? "Every module of the group is already in the project."
                    : "Installed " + string.Join(", ", installed) + ". Each module's page has its setup steps.",
                "OK");
        }

        /// <summary>The category its module pages name.</summary>
        public abstract string Category { get; }

        /// <summary>The group's module folders, in the order Install All copies them in.</summary>
        public abstract IReadOnlyList<string> ModuleFolderNames { get; }

        /// <summary>Whether any module of the group is missing from the project.</summary>
        internal bool AnyMissing(ModuleInstaller installer)
        {
            foreach (string folder in ModuleFolderNames)
            {
                if (!installer.IsInstalled(folder))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Copies in each module of the group the project does not have, in order, and returns
        /// those it installed. A module already in the project is left exactly as it is. The caller
        /// refreshes the AssetDatabase once afterwards.
        /// </summary>
        internal IReadOnlyList<string> InstallAll(ModuleInstaller installer)
        {
            var installed = new List<string>();

            foreach (string folder in ModuleFolderNames)
            {
                if (installer.IsInstalled(folder))
                    continue;

                if (installer.TryInstall(folder, out string error))
                    installed.Add(folder);
                else
                    UnityEngine.Debug.LogError($"<color=cyan>[FlowIoC]</color> Install All {Category} - {error}");
            }

            return installed;
        }
    }
}

#endif
