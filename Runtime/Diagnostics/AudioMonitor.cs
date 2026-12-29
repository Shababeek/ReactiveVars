using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Shababeek.Diagnostics
{
    /// <summary>
    /// Reports every sound that starts or stops, with the object that plays it, so tools and
    /// playtest agents can "hear" the game as data. Editor only: in a build nothing is tracked
    /// and <see cref="Report"/> compiles away at its call sites.
    /// </summary>
    public static class AudioMonitor
    {
        /// <summary>One sound the monitor noticed.</summary>
        public sealed class Sound
        {
            /// <summary>Running number, unique per play session.</summary>
            public int Id;

            /// <summary>Clip name, or "(one-shot)" when the clip could not be identified.</summary>
            public string Clip;

            /// <summary>The source that played it. May be destroyed later.</summary>
            public AudioSource Source;

            /// <summary>Hierarchy path of the playing object, captured at start.</summary>
            public string EmitterPath;

            /// <summary>Last known world position of the playing object.</summary>
            public Vector3 Position;

            /// <summary>Unscaled time the sound started.</summary>
            public float StartTime;

            /// <summary>Unscaled time it stopped, or -1 while it is still playing.</summary>
            public float EndTime = -1f;

            /// <summary>True for a looping source.</summary>
            public bool Loop;

            /// <summary>Source volume times the one-shot volume scale.</summary>
            public float Volume;

            /// <summary>True when it was played with PlayOneShot.</summary>
            public bool OneShot;

            /// <summary>Estimated loudness at the audio listener when the sound started, 0 to 1.</summary>
            public float LoudnessAtStart;

            /// <summary>True while the sound is still playing.</summary>
            public bool IsPlaying => EndTime < 0f;

            /// <summary>Current world position, following the emitter while it exists.</summary>
            public Vector3 CurrentPosition
            {
                get
                {
                    // An ended sound stays where it was heard; its emitter may have moved on or been pooled.
                    if (IsPlaying && Source != null) Position = Source.transform.position;
                    return Position;
                }
            }

            /// <summary>
            /// Rough loudness at a listener position, 0 to 1, from volume, mute, spatial blend and
            /// distance rolloff. Good enough to tell audible from inaudible, not a mix meter.
            /// </summary>
            public float LoudnessAt(Vector3 listener)
            {
                if (Source == null) return Volume;
                if (Source.mute || !Source.isActiveAndEnabled) return 0f;

                float distance = Vector3.Distance(listener, CurrentPosition);
                float min = Mathf.Max(0.01f, Source.minDistance);
                float max = Mathf.Max(min + 0.01f, Source.maxDistance);
                float rolloff = Source.rolloffMode == AudioRolloffMode.Linear
                    ? 1f - Mathf.InverseLerp(min, max, distance)
                    : Mathf.Clamp01(min / Mathf.Max(min, distance));

                float spatial = Mathf.Lerp(1f, rolloff, Source.spatialBlend);
                return Mathf.Clamp01(Volume * spatial);
            }
        }

#if UNITY_EDITOR
        private const int HistorySize = 300;
        private const float ScanInterval = 0.05f;
        private const float RefreshInterval = 0.5f;

        private sealed class Tracked
        {
            public Sound Current;
            public AudioClip Clip;
            public float LastTime;
            public float OneShotUntil;
        }

        private static readonly Dictionary<AudioSource, Tracked> Sources = new();
        private static readonly List<Sound> ActiveSounds = new();
        private static readonly List<Sound> History = new();
        private static readonly List<AudioSource> Stale = new();
        private static AudioSource[] _known = Array.Empty<AudioSource>();
        private static Runner _runner;
        private static AudioListener _listener;
        private static int _nextId = 1;
        private static float _nextRefresh;

        /// <summary>Raised when a sound starts.</summary>
        public static event Action<Sound> Started;

        /// <summary>Raised when a sound stops.</summary>
        public static event Action<Sound> Stopped;

        /// <summary>Sounds playing right now.</summary>
        public static IReadOnlyList<Sound> Active => ActiveSounds;

        /// <summary>The most recent sounds, oldest first, including ones that have ended.</summary>
        public static IReadOnlyList<Sound> Recent => History;

        /// <summary>True while the monitor is scanning.</summary>
        public static bool IsRunning => _runner != null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Sources.Clear();
            ActiveSounds.Clear();
            OneShots.Clear();
            History.Clear();
            _known = Array.Empty<AudioSource>();
            _runner = null;
            _nextId = 1;
            _nextRefresh = 0f;
            Started = null;
            Stopped = null;
        }

        /// <summary>Starts scanning. Safe to call more than once.</summary>
        public static void Begin()
        {
            if (!Application.isPlaying || _runner != null) return;
            var host = new GameObject("[AudioMonitor]") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(host);
            _runner = host.AddComponent<Runner>();
        }

        /// <summary>Stops scanning and forgets what is playing.</summary>
        public static void End()
        {
            if (_runner != null) UnityEngine.Object.Destroy(_runner.gameObject);
            _runner = null;
            Sources.Clear();
            ActiveSounds.Clear();
        }

        private static void ReportOneShot(AudioSource source, AudioClip clip, float volumeScale)
        {
            if (_runner == null || source == null || clip == null) return;
            if (!Sources.TryGetValue(source, out var tracked))
            {
                tracked = new Tracked();
                Sources[source] = tracked;
            }

            // The scan would otherwise see this source go busy and report it a second time, unnamed.
            tracked.OneShotUntil = Mathf.Max(tracked.OneShotUntil, Time.unscaledTime + clip.length + 0.1f);
            var sound = Open(source, clip.name, source.volume * volumeScale, false, true);
            OneShots.Add((sound, Time.unscaledTime + clip.length));
        }

        private static readonly List<(Sound sound, float endsAt)> OneShots = new();

        private static Sound Open(AudioSource source, string clipName, float volume, bool loop, bool oneShot)
        {
            var sound = new Sound
            {
                Id = _nextId++,
                Clip = clipName,
                Source = source,
                EmitterPath = PathOf(source.transform),
                Position = source.transform.position,
                StartTime = Time.unscaledTime,
                Loop = loop,
                Volume = volume,
                OneShot = oneShot
            };
            if (_listener == null) _listener = UnityEngine.Object.FindFirstObjectByType<AudioListener>();
            sound.LoudnessAtStart = _listener != null ? sound.LoudnessAt(_listener.transform.position) : volume;
            ActiveSounds.Add(sound);
            History.Add(sound);
            if (History.Count > HistorySize) History.RemoveAt(0);
            Started?.Invoke(sound);
            return sound;
        }

        private static void Close(Sound sound)
        {
            if (sound == null || !sound.IsPlaying) return;
            if (sound.Source != null) sound.Position = sound.Source.transform.position;
            sound.EndTime = Time.unscaledTime;
            ActiveSounds.Remove(sound);
            Stopped?.Invoke(sound);
        }

        private static void Scan()
        {
            float now = Time.unscaledTime;
            if (now >= _nextRefresh)
            {
                _nextRefresh = now + RefreshInterval;
                _known = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            }

            // Tracked one-shots have a known length: retire them when it runs out.
            for (int i = OneShots.Count - 1; i >= 0; i--)
            {
                if (now < OneShots[i].endsAt) continue;
                var shot = OneShots[i].sound;
                OneShots.RemoveAt(i);
                Close(shot);
            }

            foreach (var source in _known)
            {
                if (source == null) continue;
                if (!Sources.TryGetValue(source, out var tracked))
                {
                    tracked = new Tracked();
                    Sources[source] = tracked;
                }

                bool playing = source.isPlaying;
                bool inOneShot = now < tracked.OneShotUntil;
                var clip = source.clip;
                float time = playing && clip != null ? source.time : 0f;

                // A non-looping clip whose playhead jumped back was started again.
                bool restarted = playing && tracked.Current != null && tracked.Clip == clip && !source.loop
                                 && time + 0.02f < tracked.LastTime;
                bool changed = playing && tracked.Current != null && tracked.Clip != clip;

                if (tracked.Current != null && (!playing || restarted || changed))
                {
                    Close(tracked.Current);
                    tracked.Current = null;
                }

                if (playing && tracked.Current == null && !inOneShot)
                {
                    // Busy with no clip assigned means PlayOneShot from a call site that does not report.
                    bool unnamed = clip == null;
                    tracked.Current = Open(source, unnamed ? "(one-shot)" : clip.name, source.volume, source.loop, unnamed);
                    tracked.Clip = clip;
                }

                tracked.LastTime = time;
            }

            Stale.Clear();
            foreach (var pair in Sources)
            {
                if (pair.Key != null) continue;
                Close(pair.Value.Current);
                Stale.Add(pair.Key);
            }

            foreach (var gone in Stale) Sources.Remove(gone);
        }

        private static string PathOf(Transform transform)
        {
            string path = transform.name;
            int depth = 0;
            for (var parent = transform.parent; parent != null && depth < 3; parent = parent.parent, depth++)
                path = parent.name + "/" + path;
            return path;
        }

        private sealed class Runner : MonoBehaviour
        {
            private float _nextScan;

            private void Update()
            {
                if (Time.unscaledTime < _nextScan) return;
                _nextScan = Time.unscaledTime + ScanInterval;
                Scan();
            }
        }
#endif

        /// <summary>
        /// Tells the monitor which clip a PlayOneShot call played. Call sites compile to nothing
        /// outside the editor.
        /// </summary>
        [Conditional("UNITY_EDITOR")]
        public static void Report(AudioSource source, AudioClip clip, float volumeScale = 1f)
        {
#if UNITY_EDITOR
            ReportOneShot(source, clip, volumeScale);
#endif
        }
    }
}

/// <summary>PlayOneShot variants that also tell <see cref="Shababeek.Diagnostics.AudioMonitor"/> what played.</summary>
public static class TrackedAudioExtensions
{
    /// <summary>Plays a one-shot and reports it to the audio monitor in the editor.</summary>
    public static void PlayOneShotTracked(this AudioSource source, AudioClip clip)
    {
        source.PlayOneShot(clip);
        Shababeek.Diagnostics.AudioMonitor.Report(source, clip, 1f);
    }

    /// <summary>Plays a one-shot at a volume scale and reports it to the audio monitor in the editor.</summary>
    public static void PlayOneShotTracked(this AudioSource source, AudioClip clip, float volumeScale)
    {
        source.PlayOneShot(clip, volumeScale);
        Shababeek.Diagnostics.AudioMonitor.Report(source, clip, volumeScale);
    }
}
