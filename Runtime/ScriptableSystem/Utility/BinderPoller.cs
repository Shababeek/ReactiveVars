using System;
using System.Collections.Generic;
using UnityEngine;

[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Shababeek.ReactiveVars.Tests")]

namespace Shababeek.ReactiveVars
{
    internal interface IPolledBinder
    {
        void Poll();
    }

    /// <summary>
    /// Runs every binder that is set to Poll from one Update, so binders in Subscribe mode cost nothing per frame.
    /// Created on demand and hidden.
    /// </summary>
    [AddComponentMenu("")]
    [DefaultExecutionOrder(-100)]
    internal sealed class BinderPoller : MonoBehaviour
    {
        private static readonly List<IPolledBinder> Binders = new();
        private static BinderPoller _instance;
        private static bool _hasGaps;

        internal static int Count
        {
            get
            {
                int count = 0;
                foreach (var binder in Binders)
                    if (binder != null) count++;
                return count;
            }
        }

        internal static void Register(IPolledBinder binder)
        {
            if (!Application.isPlaying || Binders.Contains(binder)) return;
            Binders.Add(binder);
            if (!_instance) CreateInstance();
            _instance.enabled = true;
        }

        internal static void Unregister(IPolledBinder binder)
        {
            int index = Binders.IndexOf(binder);
            if (index < 0) return;

            // Left as a gap so a binder can disable itself, or another, while the list is being walked.
            Binders[index] = null;
            _hasGaps = true;
        }

        internal static void PollAll()
        {
            int count = Binders.Count;
            for (int i = 0; i < count; i++)
            {
                var binder = Binders[i];
                if (binder == null) continue;
                try
                {
                    binder.Poll();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }

            if (!_hasGaps) return;
            Binders.RemoveAll(binder => binder == null);
            _hasGaps = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForNewSession()
        {
            Binders.Clear();
            _instance = null;
            _hasGaps = false;
        }

        private static void CreateInstance()
        {
            var host = new GameObject("Reactive Vars Binder Poller") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<BinderPoller>();
        }

        private void Update()
        {
            PollAll();
            if (Binders.Count == 0) enabled = false;
        }
    }
}
