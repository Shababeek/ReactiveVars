using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>A group of subscriptions that are disposed together.</summary>
    public sealed class CompositeDisposable : ICollection<IDisposable>, IDisposable
    {
        private readonly List<IDisposable> _items = new();
        private bool _disposed;

        /// <summary>Number of subscriptions held.</summary>
        public int Count => _items.Count;

        /// <summary>True after Dispose. Anything added later is disposed straight away.</summary>
        public bool IsDisposed => _disposed;

        bool ICollection<IDisposable>.IsReadOnly => false;

        /// <summary>Adds a subscription to the group.</summary>
        public void Add(IDisposable item)
        {
            if (item == null) return;
            if (_disposed)
            {
                item.Dispose();
                return;
            }

            _items.Add(item);
        }

        /// <summary>Removes a subscription from the group and disposes it.</summary>
        public bool Remove(IDisposable item)
        {
            if (!_items.Remove(item)) return false;
            item.Dispose();
            return true;
        }

        /// <summary>Disposes every subscription. The group can be used again.</summary>
        public void Clear()
        {
            DisposeItems();
        }

        /// <summary>Disposes every subscription and closes the group.</summary>
        public void Dispose()
        {
            _disposed = true;
            DisposeItems();
        }

        /// <inheritdoc/>
        public bool Contains(IDisposable item) => _items.Contains(item);

        /// <inheritdoc/>
        public void CopyTo(IDisposable[] array, int arrayIndex) => _items.CopyTo(array, arrayIndex);

        /// <inheritdoc/>
        public IEnumerator<IDisposable> GetEnumerator() => _items.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();

        private void DisposeItems()
        {
            if (_items.Count == 0) return;
            var items = _items.ToArray();
            _items.Clear();
            for (int i = 0; i < items.Length; i++)
            {
                try
                {
                    items[i].Dispose();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
