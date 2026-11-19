using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>Lambda subscriptions and the small set of operators the packages use.</summary>
    public static class ObservableExtensions
    {
        /// <summary>Subscribes without a handler. Use it to start a chain that ends in Do.</summary>
        public static IDisposable Subscribe<T>(this IObservable<T> source)
        {
            return source.Subscribe(new ActionObserver<T>(null, null, null));
        }

        /// <summary>Calls onNext for every value.</summary>
        public static IDisposable Subscribe<T>(this IObservable<T> source, Action<T> onNext)
        {
            return source.Subscribe(new ActionObserver<T>(onNext, null, null));
        }

        /// <summary>Calls onNext for every value and onError if the stream fails.</summary>
        public static IDisposable Subscribe<T>(this IObservable<T> source, Action<T> onNext, Action<Exception> onError)
        {
            return source.Subscribe(new ActionObserver<T>(onNext, onError, null));
        }

        /// <summary>Calls onNext for every value and onCompleted when the stream ends.</summary>
        public static IDisposable Subscribe<T>(this IObservable<T> source, Action<T> onNext, Action onCompleted)
        {
            return source.Subscribe(new ActionObserver<T>(onNext, null, onCompleted));
        }

        /// <summary>Calls onNext for every value, onError on failure and onCompleted at the end.</summary>
        public static IDisposable Subscribe<T>(this IObservable<T> source, Action<T> onNext, Action<Exception> onError,
            Action onCompleted)
        {
            return source.Subscribe(new ActionObserver<T>(onNext, onError, onCompleted));
        }

        /// <summary>Runs an action for every value and passes the value on.</summary>
        public static IObservable<T> Do<T>(this IObservable<T> source, Action<T> action)
        {
            return new RelayObservable<T, T>(source, () => (value, downstream) =>
            {
                action(value);
                downstream.OnNext(value);
            }, action);
        }

        /// <summary>Forwards every value to another observer and passes the value on.</summary>
        public static IObservable<T> Do<T>(this IObservable<T> source, IObserver<T> observer)
        {
            return new RelayObservable<T, T>(source, () => (value, downstream) =>
            {
                observer.OnNext(value);
                downstream.OnNext(value);
            });
        }

        /// <summary>Passes on only the values that match.</summary>
        public static IObservable<T> Where<T>(this IObservable<T> source, Func<T, bool> predicate)
        {
            return new RelayObservable<T, T>(source, () => (value, downstream) =>
            {
                if (predicate(value)) downstream.OnNext(value);
            });
        }

        /// <summary>Drops the value and sends Unit, for callers that only care that something happened.</summary>
        public static IObservable<Unit> AsUnitObservable<T>(this IObservable<T> source)
        {
            return new RelayObservable<T, Unit>(source, () => (_, downstream) => downstream.OnNext(Unit.Default));
        }

        /// <summary>Converts every value.</summary>
        public static IObservable<TResult> Select<T, TResult>(this IObservable<T> source, Func<T, TResult> selector)
        {
            return new RelayObservable<T, TResult>(source,
                () => (value, downstream) => downstream.OnNext(selector(value)));
        }

        /// <summary>Passes on a value only when it differs from the previous one.</summary>
        public static IObservable<T> DistinctUntilChanged<T>(this IObservable<T> source)
        {
            return new RelayObservable<T, T>(source, () =>
            {
                bool hasPrevious = false;
                T previous = default;
                return (value, downstream) =>
                {
                    if (hasPrevious && EqualityComparer<T>.Default.Equals(previous, value)) return;
                    hasPrevious = true;
                    previous = value;
                    downstream.OnNext(value);
                };
            });
        }

        /// <summary>Passes on a value, then ignores further values until the interval has passed (real time).</summary>
        public static IObservable<T> ThrottleFirst<T>(this IObservable<T> source, TimeSpan interval)
        {
            return new RelayObservable<T, T>(source, () =>
            {
                long openAt = 0;
                long intervalTicks = (long)(interval.TotalSeconds * Stopwatch.Frequency);
                return (value, downstream) =>
                {
                    long now = Stopwatch.GetTimestamp();
                    if (now < openAt) return;
                    openAt = now + intervalTicks;
                    downstream.OnNext(value);
                };
            });
        }

        /// <summary>Passes on the first count values, then unsubscribes.</summary>
        public static IObservable<T> Take<T>(this IObservable<T> source, int count)
        {
            return new TakeObservable<T>(source, count);
        }

        /// <summary>Combines two streams into one.</summary>
        public static IObservable<T> Merge<T>(this IObservable<T> first, IObservable<T> second)
        {
            return new MergeObservable<T>(first, second);
        }

        /// <summary>Hides the source type so callers cannot publish to it.</summary>
        public static IObservable<T> AsObservable<T>(this IObservable<T> source)
        {
            return new RelayObservable<T, T>(source, () => (value, downstream) => downstream.OnNext(value));
        }
    }
}
