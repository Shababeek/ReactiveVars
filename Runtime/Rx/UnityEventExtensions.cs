using System;
using UnityEngine;
using UnityEngine.Events;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>Exposes UnityEvents as event streams.</summary>
    public static class UnityEventExtensions
    {
        /// <summary>A stream that sends a value each time the event is invoked.</summary>
        public static IObservable<Unit> AsObservable(this UnityEvent unityEvent)
        {
            return new UnityEventObservable(unityEvent);
        }

        /// <summary>A stream that sends the event's argument each time it is invoked.</summary>
        public static IObservable<T> AsObservable<T>(this UnityEvent<T> unityEvent)
        {
            return new UnityEventObservable<T>(unityEvent);
        }

        internal static bool Deliver<T>(IObserver<T> observer, T value)
        {
            if (observer is ISubscriberLiveness liveness && liveness.IsDead) return false;
            try
            {
                observer.OnNext(value);
            }
            catch (MissingReferenceException)
            {
                return false;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }

            return true;
        }

        private sealed class UnityEventObservable : IObservable<Unit>
        {
            private readonly UnityEvent _event;

            public UnityEventObservable(UnityEvent unityEvent)
            {
                _event = unityEvent ?? throw new ArgumentNullException(nameof(unityEvent));
            }

            public IDisposable Subscribe(IObserver<Unit> observer)
            {
                UnityAction handler = null;
                handler = () =>
                {
                    if (!Deliver(observer, Unit.Default)) Detach(handler);
                };
                _event.AddListener(handler);
                return Disposable.Create(() => _event.RemoveListener(handler));
            }

            private void Detach(UnityAction handler)
            {
                _event.RemoveListener(handler);
                Debug.LogWarning("Removed a UnityEvent subscriber whose object was destroyed without disposing its subscription.");
            }
        }

        private sealed class UnityEventObservable<T> : IObservable<T>
        {
            private readonly UnityEvent<T> _event;

            public UnityEventObservable(UnityEvent<T> unityEvent)
            {
                _event = unityEvent ?? throw new ArgumentNullException(nameof(unityEvent));
            }

            public IDisposable Subscribe(IObserver<T> observer)
            {
                UnityAction<T> handler = null;
                handler = value =>
                {
                    if (!Deliver(observer, value)) Detach(handler);
                };
                _event.AddListener(handler);
                return Disposable.Create(() => _event.RemoveListener(handler));
            }

            private void Detach(UnityAction<T> handler)
            {
                _event.RemoveListener(handler);
                Debug.LogWarning($"Removed a UnityEvent<{typeof(T).Name}> subscriber whose object was destroyed without disposing its subscription.");
            }
        }
    }
}
