using System;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>Ready-made event streams.</summary>
    public static partial class Observable
    {
        /// <summary>A stream that never sends a value and ends immediately.</summary>
        public static IObservable<T> Empty<T>() => EmptyObservable<T>.Instance;

        private sealed class EmptyObservable<T> : IObservable<T>
        {
            public static readonly EmptyObservable<T> Instance = new();

            public IDisposable Subscribe(IObserver<T> observer)
            {
                observer.OnCompleted();
                return Disposable.Empty;
            }
        }
    }

    internal sealed class RelayObservable<TSource, TResult> : IObservable<TResult>
    {
        private readonly IObservable<TSource> _source;
        private readonly Func<Action<TSource, IObserver<TResult>>> _createStep;
        private readonly Delegate _handler;

        public RelayObservable(IObservable<TSource> source, Func<Action<TSource, IObserver<TResult>>> createStep,
            Delegate handler = null)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _createStep = createStep;
            _handler = handler;
        }

        public IDisposable Subscribe(IObserver<TResult> observer)
        {
            if (observer == null) throw new ArgumentNullException(nameof(observer));
            return _source.Subscribe(new RelayObserver<TSource, TResult>(observer, _createStep(), _handler));
        }
    }

    internal sealed class RelayObserver<TSource, TResult> : IObserver<TSource>, ISubscriberLiveness
    {
        private readonly IObserver<TResult> _downstream;
        private readonly Action<TSource, IObserver<TResult>> _step;
        private readonly Delegate _handler;

        public RelayObserver(IObserver<TResult> downstream, Action<TSource, IObserver<TResult>> step,
            Delegate handler = null)
        {
            _downstream = downstream;
            _step = step;
            _handler = handler;
        }

        public bool IsDead =>
            (_handler != null && _handler.Target is UnityEngine.Object target && target == null) ||
            (_downstream is ISubscriberLiveness liveness && liveness.IsDead);

        public void OnNext(TSource value) => _step(value, _downstream);

        public void OnError(Exception error) => _downstream.OnError(error);

        public void OnCompleted() => _downstream.OnCompleted();
    }

    internal sealed class ActionObserver<T> : IObserver<T>, ISubscriberLiveness
    {
        private readonly Action<T> _onNext;
        private readonly Action<Exception> _onError;
        private readonly Action _onCompleted;

        public ActionObserver(Action<T> onNext, Action<Exception> onError, Action onCompleted)
        {
            _onNext = onNext;
            _onError = onError;
            _onCompleted = onCompleted;
        }

        public bool IsDead => _onNext != null && _onNext.Target is UnityEngine.Object target && target == null;

        public void OnNext(T value) => _onNext?.Invoke(value);

        public void OnError(Exception error)
        {
            if (_onError != null) _onError(error);
            else UnityEngine.Debug.LogException(error);
        }

        public void OnCompleted() => _onCompleted?.Invoke();
    }

    internal sealed class TakeObservable<T> : IObservable<T>
    {
        private readonly IObservable<T> _source;
        private readonly int _count;

        public TakeObservable(IObservable<T> source, int count)
        {
            _source = source ?? throw new ArgumentNullException(nameof(source));
            _count = count;
        }

        public IDisposable Subscribe(IObserver<T> observer)
        {
            if (_count <= 0)
            {
                observer.OnCompleted();
                return Disposable.Empty;
            }

            var taker = new TakeObserver(observer, _count);
            taker.Attach(_source.Subscribe(taker));
            return taker;
        }

        private sealed class TakeObserver : IObserver<T>, ISubscriberLiveness, IDisposable
        {
            private readonly IObserver<T> _downstream;
            private IDisposable _subscription;
            private int _remaining;
            private bool _finished;

            public TakeObserver(IObserver<T> downstream, int count)
            {
                _downstream = downstream;
                _remaining = count;
            }

            public bool IsDead => _downstream is ISubscriberLiveness liveness && liveness.IsDead;

            public void Attach(IDisposable subscription)
            {
                // The source may already have delivered every value while subscribing.
                if (_finished) subscription.Dispose();
                else _subscription = subscription;
            }

            public void OnNext(T value)
            {
                if (_finished) return;
                _remaining--;
                bool last = _remaining <= 0;
                if (last) Finish();
                _downstream.OnNext(value);
                if (last) _downstream.OnCompleted();
            }

            public void OnError(Exception error)
            {
                if (_finished) return;
                Finish();
                _downstream.OnError(error);
            }

            public void OnCompleted()
            {
                if (_finished) return;
                Finish();
                _downstream.OnCompleted();
            }

            public void Dispose() => Finish();

            private void Finish()
            {
                _finished = true;
                _subscription?.Dispose();
                _subscription = null;
            }
        }
    }

    internal sealed class MergeObservable<T> : IObservable<T>
    {
        private readonly IObservable<T> _first;
        private readonly IObservable<T> _second;

        public MergeObservable(IObservable<T> first, IObservable<T> second)
        {
            _first = first ?? throw new ArgumentNullException(nameof(first));
            _second = second ?? throw new ArgumentNullException(nameof(second));
        }

        public IDisposable Subscribe(IObserver<T> observer)
        {
            var relay = new RelayObserver<T, T>(observer, (value, downstream) => downstream.OnNext(value));
            var both = new CompositeDisposable();
            both.Add(_first.Subscribe(relay));
            both.Add(_second.Subscribe(relay));
            return both;
        }
    }
}
