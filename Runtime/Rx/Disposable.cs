using System;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>Ready-made disposables.</summary>
    public static class Disposable
    {
        /// <summary>A disposable that does nothing.</summary>
        public static readonly IDisposable Empty = new EmptyDisposable();

        /// <summary>A disposable that runs the action once, the first time it is disposed.</summary>
        public static IDisposable Create(Action onDispose) => new ActionDisposable(onDispose);

        private sealed class EmptyDisposable : IDisposable
        {
            public void Dispose() { }
        }

        private sealed class ActionDisposable : IDisposable
        {
            private Action _onDispose;

            public ActionDisposable(Action onDispose) => _onDispose = onDispose;

            public void Dispose()
            {
                var action = _onDispose;
                _onDispose = null;
                action?.Invoke();
            }
        }
    }
}
