#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace FlowIoC.Editor.CodeGenerator.Menus.Module.DeleteModule
{
    /// <summary>
    /// Takes the instances of a deleted module's prefabs out of the scenes and prefabs outside it -
    /// the module's Root dropped into MainScene, above all.
    ///
    /// Left in place, an instance outlives its prefab as a missing-prefab object, red in the
    /// Hierarchy, and nothing says where it came from. Delete Module unwires a thing from everywhere
    /// it is referenced before it deletes, and an instance is a reference like a sub-context entry.
    ///
    /// The same three cases as the sub-context unwiring: a prefab is a file and is saved, a closed
    /// scene is opened, written and closed again, and an open scene is changed and left dirty for
    /// whoever opened it, because whatever else is unsaved in it is theirs.
    ///
    /// Only instances that can be removed on their own are taken: a scene object, or an object added
    /// to another prefab's instance. An instance nested inside another prefab belongs to that prefab,
    /// and goes when that prefab's own file is visited.
    /// </summary>
    internal class ModulePrefabInstanceRemover
    {
        private readonly ModuleAssetReferences _references;
        private readonly Func<string, IReadOnlyList<string>> _dependenciesOf;

        internal ModulePrefabInstanceRemover()
            : this(new ModuleAssetReferences(), path => AssetDatabase.GetDependencies(path, false))
        {
        }

        internal ModulePrefabInstanceRemover(
            ModuleAssetReferences references, Func<string, IReadOnlyList<string>> dependenciesOf)
        {
            _references = references;
            _dependenciesOf = dependenciesOf;
        }

        /// <summary>One line per instance removed, saying where it was and whether that was saved.</summary>
        internal IReadOnlyList<string> Remove(string moduleAssetPath)
        {
            var lines = new List<string>();

            if (string.IsNullOrEmpty(moduleAssetPath)) return lines;

            string module = moduleAssetPath.Replace('\\', '/').TrimEnd('/') + "/";

            foreach (string assetPath in _references.AssetsPointingInto(moduleAssetPath))
            {
                // A scene that only lists one of the module's contexts names its script and no
                // prefab, and opening it would find nothing to take.
                if (!NamesAPrefabIn(assetPath, module)) continue;

                if (assetPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    RemoveFromPrefab(assetPath, module, lines);
                else if (assetPath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                    RemoveFromScene(assetPath, module, lines);
            }

            return lines;
        }

        private bool NamesAPrefabIn(string assetPath, string module)
        {
            foreach (string dependency in _dependenciesOf(assetPath))
            {
                if (IsPrefabIn(dependency, module)) return true;
            }

            return false;
        }

        private void RemoveFromPrefab(string assetPath, string module, List<string> lines)
        {
            GameObject contents = PrefabUtility.LoadPrefabContents(assetPath);

            try
            {
                List<GameObject> found = InstancesUnder(new[] {contents}, module);

                if (found.Count == 0) return;

                foreach (GameObject instance in found)
                {
                    lines.Add($"Instance removed: {instance.name} from {assetPath}");
                    Object.DestroyImmediate(instance);
                }

                PrefabUtility.SaveAsPrefabAsset(contents, assetPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(contents);
            }
        }

        private void RemoveFromScene(string assetPath, string module, List<string> lines)
        {
            Scene open = SceneManager.GetSceneByPath(assetPath);
            bool wasOpen = open.IsValid() && open.isLoaded;

            Scene scene = wasOpen ? open : EditorSceneManager.OpenScene(assetPath, OpenSceneMode.Additive);

            if (!scene.IsValid()) return;

            List<GameObject> found = InstancesUnder(scene.GetRootGameObjects(), module);

            foreach (GameObject instance in found)
            {
                lines.Add(wasOpen
                    ? $"Instance removed: {instance.name} from {assetPath} (open scene, not saved)"
                    : $"Instance removed: {instance.name} from {assetPath}");

                // Recorded on an open scene, so the removal can be taken back the way any other
                // Hierarchy edit can - the only undo an unsaved scene has.
                if (wasOpen) Undo.DestroyObjectImmediate(instance);
                else Object.DestroyImmediate(instance);
            }

            if (found.Count > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);

                if (!wasOpen) EditorSceneManager.SaveScene(scene);
            }

            if (!wasOpen) EditorSceneManager.CloseScene(scene, true);
        }

        /// <summary>
        /// The outermost instances of the module's prefabs under these objects. An instance found is
        /// not searched further: whatever is under it goes with it.
        /// </summary>
        private List<GameObject> InstancesUnder(IEnumerable<GameObject> roots, string module)
        {
            var found = new List<GameObject>();
            var pending = new Stack<GameObject>(roots);

            while (pending.Count > 0)
            {
                GameObject candidate = pending.Pop();

                if (IsRemovableInstance(candidate, module))
                {
                    found.Add(candidate);
                    continue;
                }

                foreach (Transform child in candidate.transform)
                    pending.Push(child.gameObject);
            }

            return found;
        }

        private bool IsRemovableInstance(GameObject candidate, string module)
        {
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(candidate)) return false;

            if (!IsPrefabIn(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(candidate), module))
                return false;

            Transform parent = candidate.transform.parent;

            return parent == null
                   || !PrefabUtility.IsPartOfPrefabInstance(parent.gameObject)
                   || PrefabUtility.IsAddedGameObjectOverride(candidate);
        }

        private bool IsPrefabIn(string assetPath, string module)
        {
            return !string.IsNullOrEmpty(assetPath)
                   && assetPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)
                   && assetPath.Replace('\\', '/').StartsWith(module, StringComparison.OrdinalIgnoreCase);
        }
    }
}

#endif
