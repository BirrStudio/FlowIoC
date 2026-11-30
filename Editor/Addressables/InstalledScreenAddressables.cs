#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;

namespace FlowIoC.Editor.Addressables
{
    /// <summary>
    /// What a module that has just landed in the project needs from Addressables: every screen
    /// prefab outside a Resources folder, by its own name in its screen's group, and every file in
    /// a screen module's Art folder beside it - the loading screen's background is one. Found by
    /// convention rather than from a list in the payload, which would be one more file to keep in
    /// step. Every install runs it - the setup set's, a module page's Install, a group's Install
    /// All - so a screen a Library module ships opens in the game as it did where it was made.
    /// Only the folder that was installed is walked: a game's own screens are not its business.
    /// </summary>
    internal class InstalledScreenAddressables
    {
        private readonly ScreenAddressableEntries _entries = new ScreenAddressableEntries();

        /// <summary>The entries the module at moduleFolder needs, asset paths relative to the project.</summary>
        internal IReadOnlyList<ScreenAddressableEntry> Plan(string projectRoot, string moduleFolder)
        {
            var planned = new List<ScreenAddressableEntry>();

            if (!Directory.Exists(moduleFolder))
                return planned;

            foreach (string prefab in Directory.GetFiles(moduleFolder, "*Screen.prefab", SearchOption.AllDirectories))
            {
                if (!_entries.IsAddressable(prefab))
                    continue;

                ScreenAddressableEntry entry = _entries.For(Path.GetFileNameWithoutExtension(prefab));
                entry.AssetPath = AssetPath(projectRoot, prefab);
                planned.Add(entry);
            }

            foreach (string artFolder in Directory.GetDirectories(moduleFolder, "Art", SearchOption.AllDirectories))
            {
                string screen = _entries.ScreenOfArtFolder(artFolder);

                if (screen == null)
                    continue;

                foreach (string art in Directory.GetFiles(artFolder))
                {
                    if (!art.EndsWith(".meta", StringComparison.OrdinalIgnoreCase))
                        planned.Add(_entries.ForArt(screen, AssetPath(projectRoot, art)));
                }
            }

            return planned;
        }

        /// <summary>
        /// Registers what each installed module needs and saves once. The modules must already be
        /// imported, so each asset has a GUID to register.
        /// </summary>
        internal void Register(string projectRoot, IEnumerable<string> moduleFolders)
        {
            var addressables = new ScreenAddressables();
            var registered = false;

            foreach (string folder in moduleFolders)
            {
                foreach (ScreenAddressableEntry entry in Plan(projectRoot, folder))
                {
                    addressables.Register(entry);
                    registered = true;
                }
            }

            // ScreenAddressables leaves saving to its caller, so the whole set is written once.
            if (registered)
                AssetDatabase.SaveAssets();
        }

        private static string AssetPath(string projectRoot, string fullPath)
        {
            string assets = Path.Combine(projectRoot, "Assets");

            return "Assets" + fullPath.Substring(assets.Length).Replace(Path.DirectorySeparatorChar, '/');
        }
    }
}

#endif
