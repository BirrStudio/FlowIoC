#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.IO;
using FlowIoC.Editor.ModuleCards;

namespace FlowIoC.Editor.ModuleInstall
{
    /// <summary>
    /// Copies one of the modules FlowIoC ships into the project, and then does the three things a
    /// module needs beyond its files: the module index, the log channel, and the settings file that
    /// tells Rider what the module's namespaces are.
    ///
    /// Copying alone would leave a folder that looks like a module and behaves like none - the
    /// generators would not find it, FlowModule would not name it, and its namespaces would carry
    /// the Scripts folder in the middle of them.
    /// </summary>
    internal class ModuleInstaller
    {
        internal const string TargetFolder = "Assets/Modules";

        private readonly string _projectRoot;
        private readonly ModulesSource _source;
        private readonly ProjectAsmdefs _asmdefs;
        private readonly Action<string> _register;
        private readonly ModuleCardVersionLine _version = new ModuleCardVersionLine();
        private readonly ModuleCardFile _card = new ModuleCardFile();
        private readonly ModuleCardRequiresLine _requires = new ModuleCardRequiresLine();

        internal ModuleInstaller(string projectRoot, ModulesSource source)
            : this(projectRoot, source, null)
        {
        }

        /// <summary>
        /// The same installer with the Editor half handed in. Copying files is the part worth
        /// testing, and it cannot be reached from a test while importing assets and rebuilding the
        /// module index are welded to it.
        /// </summary>
        internal ModuleInstaller(string projectRoot, ModulesSource source, Action<string> register)
            : this(projectRoot, source, new ProjectAsmdefs(projectRoot), register)
        {
        }

        /// <summary>
        /// The same installer sharing one walk of the project's asmdefs with everything else that
        /// asks what is installed. The Help window hands every module page the same one, so the
        /// sixteen of them cost one walk between them rather than one each.
        /// </summary>
        internal ModuleInstaller(string projectRoot, ModulesSource source, ProjectAsmdefs asmdefs,
            Action<string> register)
        {
            _projectRoot = projectRoot;
            _source = source;
            _asmdefs = asmdefs;
            _register = register ?? Register;
        }

        internal string TargetOf(string moduleFolderName) =>
            Path.Combine(_projectRoot, TargetFolder, moduleFolderName);

        internal bool IsInstalled(string moduleFolderName) =>
            InstalledAt(moduleFolderName) != null;

        /// <summary>
        /// The folder the module sits in inside this project, or null when it is not here.
        ///
        /// The lookup is by assembly name, not by folder name. Once installed the folder belongs
        /// to the game, which is free to rename it or move it somewhere that suits the project
        /// better - and a check that only looked for the name the module shipped under would call
        /// that "not installed" and offer to install a second copy. Two copies means two asmdefs
        /// claiming one assembly name, which stops the whole project compiling. The assembly name
        /// is what would collide, so it is what is compared.
        /// </summary>
        internal string InstalledAt(string moduleFolderName) =>
            _asmdefs.FolderOf(ShippedAssemblyName(moduleFolderName));

        internal string ShippedPathOf(string moduleFolderName) => _source.PathOf(moduleFolderName);

        /// <summary>The installed card's version, 0.0.0 when it has none, null when the module is not here.</summary>
        internal string InstalledVersionOf(string moduleFolderName)
        {
            string folder = InstalledAt(moduleFolderName);

            return folder == null ? null : _version.Read(_card.Read(folder));
        }

        /// <summary>
        /// The module in the project is the game's own and only shares this module's assembly
        /// name: the package's copy carries a version, and the one here carries neither a
        /// version nor the shipped record an install leaves beside its card. Offering an update
        /// over it would overwrite a different module file by file, so nothing is offered. A
        /// module that installs once has no version on either side and is never one of these.
        /// </summary>
        internal bool IsUnrelatedCopy(string moduleFolderName)
        {
            string folder = InstalledAt(moduleFolderName);

            if (folder == null || ShippedVersionOf(moduleFolderName) == ModuleCardVersionLine.NONE)
                return false;

            return _version.Read(_card.Read(folder)) == ModuleCardVersionLine.NONE
                   && !File.Exists(Path.Combine(folder, ShippedRecord.FILE_NAME));
        }

        /// <summary>The shipped card's version, or 0.0.0 when it has none.</summary>
        internal string ShippedVersionOf(string moduleFolderName) =>
            _version.Read(_card.Read(ShippedPathOf(moduleFolderName)));

        /// <summary>
        /// The assembly the shipped module declares. A module folder holds exactly one asmdef at
        /// its top - the ones for its Shared, Signals and test assemblies sit deeper - so anything else is
        /// a payload this installer does not understand and is reported as nothing.
        /// </summary>
        private string ShippedAssemblyName(string moduleFolderName)
        {
            string root = _source.PathOf(moduleFolderName);

            if (!Directory.Exists(root))
                return null;

            string[] asmdefs = Directory.GetFiles(root, "*.asmdef", SearchOption.TopDirectoryOnly);

            return asmdefs.Length == 1 ? _asmdefs.NameIn(asmdefs[0]) : null;
        }

        /// <summary>
        /// The shipped modules this one names on a Requires line - on its own card or on the card of
        /// any part of it, a plug's included - in the order found, itself left out.
        /// </summary>
        internal IReadOnlyList<string> RequirementsOf(string moduleFolderName)
        {
            var required = new List<string>();
            string root = _source.PathOf(moduleFolderName);

            if (!Directory.Exists(root))
                return required;

            string[] cards = Directory.GetFiles(root, ModuleCardFile.FILE_NAME, SearchOption.AllDirectories);
            Array.Sort(cards, StringComparer.Ordinal);

            foreach (string card in cards)
            foreach (string module in _requires.Read(File.ReadAllText(card)))
            {
                if (module != moduleFolderName && !required.Contains(module))
                    required.Add(module);
            }

            return required;
        }

        /// <summary>The required modules this project does not have yet, theirs included.</summary>
        internal IReadOnlyList<string> MissingRequirementsOf(string moduleFolderName)
        {
            var missing = new List<string>();
            CollectMissing(moduleFolderName, missing, new HashSet<string> {moduleFolderName});

            return missing;
        }

        private void CollectMissing(string moduleFolderName, List<string> missing, HashSet<string> seen)
        {
            foreach (string required in RequirementsOf(moduleFolderName))
            {
                if (!seen.Add(required))
                    continue;

                // A requirement's own requirements come first, so they install in an order that compiles.
                CollectMissing(required, missing, seen);

                if (!IsInstalled(required))
                    missing.Add(required);
            }
        }

        /// <summary>
        /// Installs every required module the project does not have, and returns those it
        /// installed. Stops at the first that fails, with its reason.
        /// </summary>
        internal bool TryInstallRequirements(string moduleFolderName, out IReadOnlyList<string> installed,
            out string error)
        {
            var done = new List<string>();
            installed = done;
            error = null;

            foreach (string required in MissingRequirementsOf(moduleFolderName))
            {
                if (!TryCopy(required, out error))
                {
                    error = $"'{moduleFolderName}' requires '{required}', which could not be installed: {error}";
                    return false;
                }

                done.Add(required);
            }

            return true;
        }

        /// <summary>A path written from the project root, for a message a reader has to act on.</summary>
        internal string ProjectRelative(string fullPath)
        {
            string root = _projectRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            return fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase)
                ? fullPath.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .Replace(Path.DirectorySeparatorChar, '/')
                : fullPath;
        }

        /// <summary>
        /// Installs the module, or explains why it could not. A module already in the project is
        /// left exactly as it is: the copy in the project is the one the game has been editing,
        /// and overwriting it would throw that away.
        /// </summary>
        internal bool TryInstall(string moduleFolderName, out string error) =>
            TryInstall(moduleFolderName, out _, out error);

        /// <summary>
        /// The same install, with the required modules it installed first: a module whose asmdef
        /// references a module the project does not have would stop the whole project compiling.
        /// </summary>
        internal bool TryInstall(string moduleFolderName, out IReadOnlyList<string> requirementsInstalled,
            out string error)
        {
            requirementsInstalled = Array.Empty<string>();

            // Checked before any requirement is copied, so a refusal leaves the project as it was.
            if (!CanCopy(moduleFolderName, out error))
                return false;

            if (!TryInstallRequirements(moduleFolderName, out requirementsInstalled, out error))
                return false;

            return TryCopy(moduleFolderName, out error);
        }

        private bool CanCopy(string moduleFolderName, out string error)
        {
            error = null;

            string source = _source.PathOf(moduleFolderName);

            if (!Directory.Exists(source))
            {
                error = $"FlowIoC ships no module called '{moduleFolderName}'. Looked in '{source}'.";
                return false;
            }

            string installedAt = InstalledAt(moduleFolderName);

            if (installedAt != null)
            {
                error = $"'{moduleFolderName}' is already in this project, at "
                        + $"{ProjectRelative(installedAt)}. Delete it first if you want the shipped "
                        + "copy back.";
                return false;
            }

            string target = TargetOf(moduleFolderName);

            // Nothing declares the module's assembly, and yet the folder it installs to is taken.
            // Copying into it would either fail halfway or mix two modules together, so it is left
            // for whoever put it there to sort out.
            if (Directory.Exists(target))
            {
                error = $"{TargetFolder}/{moduleFolderName} already exists but declares no "
                        + $"'{ShippedAssemblyName(moduleFolderName)}' assembly. Move or delete it "
                        + "before installing.";
                return false;
            }

            return true;
        }

        private bool TryCopy(string moduleFolderName, out string error)
        {
            if (!CanCopy(moduleFolderName, out error))
                return false;

            string source = _source.PathOf(moduleFolderName);
            string target = TargetOf(moduleFolderName);

            try
            {
                Directory.CreateDirectory(Path.Combine(_projectRoot, TargetFolder));
                CopyTree(source, target);
            }
            catch (Exception exception)
            {
                error = $"FlowIoC could not copy '{moduleFolderName}': {exception.Message}";
                return false;
            }

            // The project now declares one more assembly, and whoever shares the walk asks next.
            _asmdefs.Invalidate();
            _register(moduleFolderName);

            return true;
        }

        /// <summary>What turns the copied folder into a module the rest of the Editor knows about.</summary>
        private void Register(string moduleFolderName) =>
            new InstalledModuleRegistrar().Register(TargetFolder + "/" + moduleFolderName, "installed");

        private static void CopyTree(string source, string target) => new PayloadCopier().CopyTree(source, target);
    }
}

#endif