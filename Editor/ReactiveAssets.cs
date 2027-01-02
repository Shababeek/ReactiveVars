using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Shababeek.ReactiveVars.Editors
{
    /// <summary>Finds or creates variables and events from code, so tools never make a second one with the same name.</summary>
    public static class ReactiveAssets
    {
        private static readonly Dictionary<string, Type> VariableTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            { "bool", typeof(BoolVariable) },
            { "int", typeof(IntVariable) },
            { "float", typeof(FloatVariable) },
            { "text", typeof(TextVariable) },
            { "string", typeof(TextVariable) },
            { "vector2", typeof(Vector2Variable) },
            { "vector3", typeof(Vector3Variable) },
            { "color", typeof(ColorVariable) }
        };

        /// <summary>The variable type for a short name such as "float" or "bool". Null when unknown.</summary>
        public static Type TypeOf(string shortName) => VariableTypes.TryGetValue(shortName ?? string.Empty, out var type) ? type : null;

        /// <summary>The short names <see cref="TypeOf"/> understands.</summary>
        public static IEnumerable<string> TypeNames => VariableTypes.Keys;

        /// <summary>
        /// Returns the variable with this exact name: first from the container, then from anywhere in the
        /// project, and otherwise creates it in the container. Throws when the name belongs to another type.
        /// </summary>
        public static ScriptableVariable GetOrCreateVariable(string name, Type type, string containerPath, out bool created)
        {
            created = false;
            var existing = FindExact<ScriptableVariable>(name, containerPath);
            if (existing != null)
            {
                if (type.IsInstanceOfType(existing)) return existing;
                throw new InvalidOperationException($"'{name}' already exists as a {existing.GetType().Name} in {AssetDatabase.GetAssetPath(existing)}, but a {type.Name} is needed.");
            }

            var container = GetOrCreateContainer(containerPath);
            var variable = (ScriptableVariable)ScriptableObject.CreateInstance(type);
            variable.name = name;
            AssetDatabase.AddObjectToAsset(variable, container);
            container.EditorAddVariable(variable);
            AssetDatabase.SaveAssetIfDirty(container);
            created = true;
            return variable;
        }

        /// <summary>Returns the event with this exact name from the container or the project, or creates it in the container.</summary>
        public static GameEvent GetOrCreateEvent(string name, string containerPath, out bool created)
        {
            created = false;
            var existing = FindExact<GameEvent>(name, containerPath);
            if (existing != null) return existing;

            var container = GetOrCreateContainer(containerPath);
            var gameEvent = ScriptableObject.CreateInstance<GameEvent>();
            gameEvent.name = name;
            AssetDatabase.AddObjectToAsset(gameEvent, container);
            container.EditorAddEvent(gameEvent);
            AssetDatabase.SaveAssetIfDirty(container);
            created = true;
            return gameEvent;
        }

        /// <summary>
        /// Finds an asset or sub-asset by exact name, preferring the one in <paramref name="preferredPath"/>.
        /// Throws when several files outside it have one. Returns null when there is none.
        /// </summary>
        public static T FindExact<T>(string name, string preferredPath = null) where T : ScriptableObject
        {
            if (!string.IsNullOrEmpty(preferredPath))
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(preferredPath))
                    if (asset is T match && match.name == name) return match;

            var found = new List<T>();
            foreach (string guid in new HashSet<string>(AssetDatabase.FindAssets($"{name} t:{nameof(ScriptableObject)}")))
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                    if (asset is T match && match.name == name && !found.Contains(match)) found.Add(match);

            if (found.Count <= 1) return found.Count == 0 ? null : found[0];
            var paths = found.ConvertAll(asset => AssetDatabase.GetAssetPath(asset));
            throw new InvalidOperationException($"{found.Count} assets are named '{name}': {string.Join(", ", paths)}. Use a name that is not taken, or a container that holds the right one.");
        }

        /// <summary>Loads the Variable Container at a path, or creates it with any missing folders.</summary>
        public static VariableContainer GetOrCreateContainer(string path)
        {
            var container = AssetDatabase.LoadAssetAtPath<VariableContainer>(path);
            if (container != null) return container;
            if (AssetDatabase.LoadMainAssetAtPath(path) != null)
                throw new InvalidOperationException($"'{path}' exists but is not a Variable Container.");

            EnsureFolder(Path.GetDirectoryName(path));
            container = ScriptableObject.CreateInstance<VariableContainer>();
            AssetDatabase.CreateAsset(container, path);
            return container;
        }

        /// <summary>Creates a project folder and its parents when missing.</summary>
        public static void EnsureFolder(string folder)
        {
            folder = (folder ?? string.Empty).Replace('\\', '/');
            if (folder.Length == 0 || AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
