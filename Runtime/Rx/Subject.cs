using System;
using UnityEngine;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>
    /// An event stream you can both publish to and subscribe to. A subscriber that throws is logged
    /// and skipped; the others still receive the value. Subscribers whose Unity object was destroyed
    /// without disposing the subscription are removed.
    /// </summary>
    public sealed class Subject<T> : IObservable<T>, IObserver<T>, IDisposable
    {
        private static readonly IObserver<T>[] NoObservers = Array.Empty<IObserver<T>>();

        private IObserver<T>[] _observers = NoObservers;
        private bool _stopped;

        /// <summary>True while at least one subscriber is attached.</summary>
        public bool HasObservers => _observers.Length > 0;

        /// <summary>Sends a value to every subscriber.</summary>
        public void OnNext(T value)
        {
            // Subscribing and unsubscribing replace the array, so this loop always sees a stable list.
            var observers = _observers;
            for (int i = 0; i < observers.Length; i++)
            {
                var observer = observers[i];
                if (observer is ISubscriberLiveness liveness && liveness.IsDead)
                {
                    RemoveDead(observer);
                    continue;
                }

                try
                {
                    observer.OnNext(value);
                }
                catch (MissingReferenceException)
                {
                    RemoveDead(observer);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        /// <summary>Reports an error to every subscriber and ends the stream.</summary>
        public void OnError(Exception error)
        {
            var observers = Stop();
            for (int i = 0; i < observers.Length; i++)
            {
                try
                {
                    observers[i].OnError(error);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        /// <summary>Tells every subscriber the stream has ended.</summary>
        public void OnCompleted()
        {
            var observers = Stop();
            for (int i = 0; i < observers.Length; i++)
            {
                try
                {
                    observers[i].OnCompleted();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }

        /// <summary>Attaches a subscriber. Dispose the result to detach it.</summary>
        public IDisposable Subscribe(IObserver<T> observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            if (_stopped)
            {
                observer.OnCompleted();
                return Disposable.Empty;
            }

            var current = _observers;
            var grown = new IObserver<T>[current.Length + 1];
            Array.Copy(current, grown, current.Length);
            grown[current.Length] = observer;
            _observers = grown;
            return new Subscription(this, observer);
        }

        /// <summary>Detaches every subscriber and ignores further values.</summary>
        public void Dispose()
        {
            Stop();
        }

        internal void ClearObservers()
        {
            _observers = NoObservers;
        }

        private IObserver<T>[] Stop()
        {
            var observers = _observers;
            _observers = NoObservers;
            _stopped = true;
            return observers;
        }

        private void RemoveDead(IObserver<T> observer)
        {
            Remove(observer);
            Debug.LogWarning(
                $"Removed a subscriber of {typeof(T).Name} whose object was destroyed without disposing its subscription.");
        }

        private void Remove(IObserver<T> observer)
        {
            var current = _observers;
            int index = Array.IndexOf(current, observer);
            if (index < 0) return;
            if (current.Length == 1)
            {
                _observers = NoObservers;
                return;
            }

            var shrunk = new IObserver<T>[current.Length - 1];
            Array.Copy(current, 0, shrunk, 0, index);
            Array.Copy(current, index + 1, shrunk, index, current.Length - index - 1);
            _observers = shrunk;
        }

        private sealed class Subscription : IDisposable
        {
            private Subject<T> _subject;
            private IObserver<T> _observer;

            public Subscription(Subject<T> subject, IObserver<T> observer)
            {
                _subject = subject;
                _observer = observer;
            }

            public void Dispose()
            {
                if (_subject == null) return;
                _subject.Remove(_observer);
                _subject = null;
                _observer = null;
            }
        }
    }

    internal interface ISubscriberLiveness
    {
        bool IsDead { get; }
    }
}
