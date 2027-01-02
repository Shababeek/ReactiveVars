using System;
using System.Collections.Generic;
using System.Diagnostics;
using Shababeek.ReactiveVars;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Shababeek.Diagnostics
{
    /// <summary>What kind of thing an activity entry is about.</summary>
    public enum ActivityKind
    {
        Variable,
        Event,
        Step,
        Interactable,
        Button,
        Socket
    }

    /// <summary>
    /// Journal of what happened while playing: variable changes, raised events, sequence steps, grabs,
    /// button presses and socketing. Editor only: in a build nothing is kept and <see cref="Report"/>
    /// compiles away at its call sites.
    /// </summary>
    public static class ActivityMonitor
    {
        /// <summary>One thing that happened. Rapid changes of one variable are merged into one entry.</summary>
        public sealed class Entry
        {
            /// <summary>Running number. A merged entry takes a new number, so it shows up as new.</summary>
            public int Id;
            /// <summary>What the entry is about.</summary>
            public ActivityKind Kind;
            /// <summary>The variable, event, step or component. May be destroyed later.</summary>
            public Object Source;
            /// <summary>Name of the source when it was reported.</summary>
            public string Name;
            /// <summary>What happened, such as "changed" or "grabbed by Right".</summary>
            public string What;
            /// <summary>A variable's value after the change, otherwise null.</summary>
            public string Value;
            /// <summary>A variable's value after the first of the merged changes.</summary>
            public string FirstValue;
            /// <summary>How many reports were merged into this entry.</summary>
            public int Count = 1;
            /// <summary>Game time of the last report.</summary>
            public float Time;
        }

#if UNITY_EDITOR
        private const int HistorySize = 2000;
        private const float MergeWindow = 0.25f;
        private const int MergeLookback = 32;

        private static readonly List<Entry> History = new();
        private static int _lastId;

        /// <summary>Raised after an entry is added or merged.</summary>
        public static event Action<Entry> Reported;

        /// <summary>True while activity is being kept. Off until something calls <see cref="StartRecording"/>.</summary>
        public static bool IsRecording { get; private set; }

        /// <summary>Kept entries, oldest first.</summary>
        public static IReadOnlyList<Entry> Entries => History;

        /// <summary>Number of the newest entry. Pass it to <see cref="Since"/> later to read only what is new.</summary>
        public static int LastId => _lastId;

        /// <summary>Starts keeping activity. Lasts until play mode ends.</summary>
        public static void StartRecording() => IsRecording = true;

        /// <summary>Entries with a number above <paramref name="id"/>, oldest first.</summary>
        public static List<Entry> Since(int id) => History.FindAll(entry => entry.Id > id);

        /// <summary>How often a source was reported after an entry number, merged reports included.</summary>
        public static int CountSince(int id, Object source)
        {
            int count = 0;
            for (int i = History.Count - 1; i >= 0 && History[i].Id > id; i--)
                if (ReferenceEquals(History[i].Source, source)) count += History[i].Count;
            return count;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Clear()
        {
            History.Clear();
            Reported = null;
            IsRecording = false;
            _lastId = 0;
        }

        private static void Add(ActivityKind kind, Object source, string what)
        {
            string value = kind == ActivityKind.Variable ? ((ScriptableVariable)source).ToString() : null;
            var entry = kind == ActivityKind.Variable ? TakeRecent(source) : null;
            if (entry == null) entry = new Entry { Kind = kind, Source = source, Name = source.name, FirstValue = value };
            else entry.Count++;

            entry.Id = ++_lastId;
            entry.What = what;
            entry.Value = value;
            entry.Time = Time.time;

            if (History.Count >= HistorySize) History.RemoveRange(0, HistorySize / 4);
            History.Add(entry);
            Reported?.Invoke(entry);
        }

        private static Entry TakeRecent(Object source)
        {
            int oldest = Mathf.Max(0, History.Count - MergeLookback);
            for (int i = History.Count - 1; i >= oldest; i--)
            {
                var entry = History[i];
                if (!ReferenceEquals(entry.Source, source)) continue;
                if (Time.time - entry.Time > MergeWindow) return null;
                History.RemoveAt(i);
                return entry;
            }

            return null;
        }
#else
        /// <summary>Always false in a build.</summary>
        public static bool IsRecording => false;
#endif

        /// <summary>Notes that something happened. Does nothing unless recording, and is removed from builds.</summary>
        [Conditional("UNITY_EDITOR")]
        public static void Report(ActivityKind kind, Object source, string what)
        {
#if UNITY_EDITOR
            if (IsRecording && Application.isPlaying && source) Add(kind, source, what);
#endif
        }
    }
}
