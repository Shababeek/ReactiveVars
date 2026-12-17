using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shababeek.ReactiveVars.Rx
{
    public static partial class Observable
    {
        /// <summary>Sends one value on the next frame, then completes.</summary>
        public static IObservable<Unit> NextFrame() => new NextFrameObservable();

        /// <summary>Sends the frame count every Update.</summary>
        public static IObservable<long> EveryUpdate() => new EveryUpdateObservable();

        /// <summary>Wraps a C# event as a stream; unsubscribing removes the handler.</summary>
        public static IObservable<T> FromEvent<T>(Action<Action<T>> addHandler, Action<Action<T>> removeHandler)
        {
            if (addHandler == null) throw new ArgumentNullException(nameof(addHandler));
            if (removeHandler == null) throw new ArgumentNullException(nameof(removeHandler));
            return new FromEventObservable<T>(addHandler, removeHandler);
        }

        private sealed class NextFrameObservable : IObservable<Unit>
        {
            public IDisposable Subscribe(IObserver<Unit> observer)
            {
                if (observer == null) throw new ArgumentNullException(nameof(observer));
                IDisposable registration = null;
                registration = FrameDriver.Register(observer, () =>
                {
                    registration.Dispose();
                    observer.OnNext(Unit.Default);
                    observer.OnCompleted();
                });
                return registration;
            }
        }

        private sealed class EveryUpdateObservable : IObservable<long>
        {
            public IDisposable Subscribe(IObserver<long> observer)
            {
                if (observer == null) throw new ArgumentNullException(nameof(observer));
                return FrameDriver.Register(observer, () => observer.OnNext(Time.frameCount));
            }
        }

        private sealed class FromEventObservable<T> : IObservable<T>
        {
            private readonly Action<Action<T>> _addHandler;
            private readonly Action<Action<T>> _removeHandler;

            public FromEventObservable(Action<Action<T>> addHandler, Action<Action<T>> removeHandler)
            {
                _addHandler = addHandler;
                _removeHandler = removeHandler;
            }

            public IDisposable Subscribe(IObserver<T> observer)
            {
                if (observer == null) throw new ArgumentNullException(nameof(observer));
                Action<T> handler = observer.OnNext;
                _addHandler(handler);
                return Disposable.Create(() => _removeHandler(handler));
            }
        }
    }

    /// <summary>Frame-polled operators for Unity objects.</summary>
    public static class FrameObservableExtensions
    {
        /// <summary>Sends the selected value now and whenever it changes (checked every Update). Completes when the source is destroyed.</summary>
        public static IObservable<TProperty> ObserveEveryValueChanged<TSource, TProperty>(this TSource source,
            Func<TSource, TProperty> selector, IEqualityComparer<TProperty> comparer = null) where TSource : class
        {
            if (selector == null) throw new ArgumentNullException(nameof(selector));
            return new EveryValueChangedObservable<TSource, TProperty>(source, selector,
                comparer ?? EqualityComparer<TProperty>.Default);
        }

        private sealed class EveryValueChangedObservable<TSource, TProperty> : IObservable<TProperty>
            where TSource : class
        {
            private readonly TSource _source;
            private readonly Func<TSource, TProperty> _selector;
            private readonly IEqualityComparer<TProperty> _comparer;

            public EveryValueChangedObservable(TSource source, Func<TSource, TProperty> selector,
                IEqualityComparer<TProperty> comparer)
            {
                _source = source;
                _selector = selector;
                _comparer = comparer;
            }

            public IDisposable Subscribe(IObserver<TProperty> observer)
            {
                if (observer == null) throw new ArgumentNullException(nameof(observer));
                if (IsGone())
                {
                    observer.OnCompleted();
                    return Disposable.Empty;
                }

                TProperty last = _selector(_source);
                observer.OnNext(last);

                IDisposable registration = null;
                registration = FrameDriver.Register(observer, () =>
                {
                    if (IsGone())
                    {
                        registration.Dispose();
                        observer.OnCompleted();
                        return;
                    }

                    TProperty current = _selector(_source);
                    if (_comparer.Equals(current, last)) return;
                    last = current;
                    observer.OnNext(current);
                });
                return registration;
            }

            private bool IsGone() =>
                _source == null || (_source is UnityEngine.Object unityObject && unityObject == null);
        }
    }

    /// <summary>Hidden object that ticks frame-based streams. Created on first use.</summary>
    [AddComponentMenu("")]
    internal sealed class FrameDriver : MonoBehaviour
    {
        private static FrameDriver _instance;
        private readonly List<Entry> _entries = new();
        private bool _hasDisposed;

        public static IDisposable Register(object observer, Action tick)
        {
            var entry = new Entry(observer, tick);
            GetInstance()._entries.Add(entry);
            return entry;
        }

        private static FrameDriver GetInstance()
        {
            if (_instance != null) return _instance;
            var go = new GameObject("[Rx FrameDriver]") { hideFlags = HideFlags.HideAndDontSave };
            if (Application.isPlaying) DontDestroyOnLoad(go);
            _instance = go.AddComponent<FrameDriver>();
            return _instance;
        }

        private void Update()
        {
            // Entries added during this loop start ticking next frame.
            int count = _entries.Count;
            for (int i = 0; i < count; i++)
            {
                var entry = _entries[i];
                if (entry.Disposed) continue;
                if (entry.Observer is ISubscriberLiveness liveness && liveness.IsDead)
                {
                    entry.Dispose();
                    continue;
                }

                try
                {
                    entry.Tick();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }

            if (!_hasDisposed) return;
            _hasDisposed = false;
            _entries.RemoveAll(e => e.Disposed);
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }

        private sealed class Entry : IDisposable
        {
            public readonly object Observer;
            public readonly Action Tick;
            public bool Disposed { get; private set; }

            public Entry(object observer, Action tick)
            {
                Observer = observer;
                Tick = tick;
            }

            public void Dispose()
            {
                if (Disposed) return;
                Disposed = true;
                if (_instance != null) _instance._hasDisposed = true;
            }
        }
    }
}
