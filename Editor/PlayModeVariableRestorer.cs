using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

[assembly: InternalsVisibleTo("Shababeek.ReactiveVars.EditorTests")]

namespace Shababeek.ReactiveVars.Editors
{
    /// <summary>
    /// Puts variables back to their pre-play values when Play Mode ends, unless a variable is set to
    /// keep its changes, and detaches every subscriber left on events and variables.
    /// </summary>
    [InitializeOnLoad]
    internal static class PlayModeVariableRestorer
    {
        private const string SessionKey = "Shababeek.ReactiveVars.PlayModeSnapshots";

        private static readonly Dictionary<ScriptableVariable, Snapshot> Snapshots = new();

        static PlayModeVariableRestorer()
        {
            LoadFromSession();
            GameEvent.LoadedInEditor = OnEventLoaded;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            AssemblyReloadEvents.beforeAssemblyReload += SaveToSession;
        }

        internal static int SnapshotCount => Snapshots.Count;

        internal static void Capture(ScriptableVariable variable)
        {
            if (!variable || Snapshots.ContainsKey(variable)) return;
            Snapshots[variable] = new Snapshot
            {
                json = EditorJsonUtility.ToJson(variable),
                wasDirty = EditorUtility.IsDirty(variable)
            };
        }

        internal static void RestoreAll()
        {
            foreach (var pair in Snapshots)
            {
                if (pair.Key) Restore(pair.Key, pair.Value);
            }

            Snapshots.Clear();
            SessionState.EraseString(SessionKey);

            foreach (var gameEvent in Resources.FindObjectsOfTypeAll<GameEvent>())
                gameEvent.ClearSubscribers();
        }

        private static void Restore(ScriptableVariable variable, Snapshot snapshot)
        {
            if (variable.PlayModeChanges == PlayModeChanges.Keep) return;

            var chosenDuringPlay = variable.PlayModeChanges;
            EditorJsonUtility.FromJsonOverwrite(snapshot.json, variable);
            if (variable.PlayModeChanges != chosenDuringPlay)
            {
                // The setting itself was switched while playing; that choice is the user's and stays.
                variable.PlayModeChanges = chosenDuringPlay;
                EditorUtility.SetDirty(variable);
            }
            else if (!snapshot.wasDirty)
            {
                EditorUtility.ClearDirty(variable);
            }
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            switch (change)
            {
                case PlayModeStateChange.ExitingEditMode:
                    CaptureLoadedVariables();
                    SaveToSession();
                    break;
                case PlayModeStateChange.EnteredEditMode:
                    RestoreAll();
                    break;
            }
        }

        private static void OnEventLoaded(GameEvent gameEvent)
        {
            // A variable first loaded while playing still holds its saved value at this point.
            if (!EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (gameEvent is ScriptableVariable variable && EditorUtility.IsPersistent(variable)) Capture(variable);
        }

        private static void CaptureLoadedVariables()
        {
            foreach (var variable in Resources.FindObjectsOfTypeAll<ScriptableVariable>())
            {
                if (EditorUtility.IsPersistent(variable)) Capture(variable);
            }
        }

        private static void SaveToSession()
        {
            if (Snapshots.Count == 0) return;

            var stored = new StoredSnapshots();
            foreach (var pair in Snapshots)
            {
                if (!pair.Key) continue;
                stored.items.Add(new StoredSnapshot
                {
                    id = GlobalObjectId.GetGlobalObjectIdSlow(pair.Key).ToString(),
                    json = pair.Value.json,
                    wasDirty = pair.Value.wasDirty
                });
            }

            SessionState.SetString(SessionKey, JsonUtility.ToJson(stored));
        }

        private static void LoadFromSession()
        {
            string saved = SessionState.GetString(SessionKey, string.Empty);
            if (string.IsNullOrEmpty(saved)) return;

            var stored = JsonUtility.FromJson<StoredSnapshots>(saved);
            foreach (var item in stored.items)
            {
                if (!GlobalObjectId.TryParse(item.id, out var id)) continue;
                var variable = GlobalObjectId.GlobalObjectIdentifierToObjectSlow(id) as ScriptableVariable;
                if (variable) Snapshots[variable] = new Snapshot { json = item.json, wasDirty = item.wasDirty };
            }
        }

        private struct Snapshot
        {
            public string json;
            public bool wasDirty;
        }

        [Serializable]
        private class StoredSnapshots
        {
            public List<StoredSnapshot> items = new();
        }

        [Serializable]
        private class StoredSnapshot
        {
            public string id;
            public string json;
            public bool wasDirty;
        }
    }
}
