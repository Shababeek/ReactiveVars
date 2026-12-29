using System;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Base for drivers whose output is worked out from other variables.
    /// Recomputes when an input raises, and optionally every frame.
    /// </summary>
    public abstract class ComputedDriver<T> : VariableDriver<T>, IPolledBinder where T : ScriptableVariable
    {
        [Tooltip("Also recompute every frame. Needed when an input is written with Silent Updates.")]
        [SerializeField] private bool everyFrame;

        private CompositeDisposable _subscriptions;

        /// <summary>Works out the result and writes it to the output variable.</summary>
        public abstract void Recompute();

        /// <summary>Subscribe <see cref="Recompute"/> to every input by calling <see cref="Watch"/>.</summary>
        protected abstract void WatchInputs();

        protected override void OnEnable()
        {
            base.OnEnable();
            _subscriptions = new CompositeDisposable();
            if (Variable == null) return;

            WatchInputs();
            if (everyFrame) BinderPoller.Register(this);
            Recompute();
        }

        protected virtual void OnDisable()
        {
            _subscriptions?.Dispose();
            BinderPoller.Unregister(this);
        }

        protected void Watch(ScriptableVariable input)
        {
            if (input == null) return;
            input.OnRaised.Subscribe(_ => Recompute()).AddTo(_subscriptions);
        }

        protected void Watch(NumericalReference input)
        {
            if (input != null && !input.UseConstant) Watch(input.Variable);
        }

        void IPolledBinder.Poll() => Recompute();
    }
}
