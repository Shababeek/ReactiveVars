using System;
using UnityEngine;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>Disposes the subscriptions tied to this GameObject when it is destroyed. Added automatically by AddTo.</summary>
    [AddComponentMenu("")]
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class DisposeOnDestroy : MonoBehaviour
    {
        private readonly CompositeDisposable _subscriptions = new();

        /// <summary>Ties a subscription to this GameObject's lifetime.</summary>
        public void Add(IDisposable subscription) => _subscriptions.Add(subscription);

        private void OnDestroy() => _subscriptions.Dispose();
    }
}
