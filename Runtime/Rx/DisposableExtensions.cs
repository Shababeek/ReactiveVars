using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>Ways to tie a subscription to something that will dispose it.</summary>
    public static class DisposableExtensions
    {
        /// <summary>Disposes the subscription together with the group.</summary>
        public static T AddTo<T>(this T disposable, ICollection<IDisposable> group) where T : IDisposable
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            group.Add(disposable);
            return disposable;
        }

        /// <summary>Disposes the subscription when the GameObject is destroyed.</summary>
        public static T AddTo<T>(this T disposable, GameObject owner) where T : IDisposable
        {
            if (!owner)
            {
                disposable.Dispose();
                return disposable;
            }

            if (!owner.TryGetComponent<DisposeOnDestroy>(out var trigger))
            {
                trigger = owner.AddComponent<DisposeOnDestroy>();
                trigger.hideFlags = HideFlags.HideInInspector;
            }

            trigger.Add(disposable);
            return disposable;
        }

        /// <summary>Disposes the subscription when the component's GameObject is destroyed.</summary>
        public static T AddTo<T>(this T disposable, Component owner) where T : IDisposable
        {
            return disposable.AddTo(owner ? owner.gameObject : null);
        }
    }
}
