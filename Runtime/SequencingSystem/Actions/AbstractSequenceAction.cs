using System;
using Shababeek.ReactiveVars;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;
using UnityEngine.Serialization;

namespace Shababeek.Sequencing
{
    /// <summary>
    /// Base class for all sequence actions that respond to step status changes.
    /// Provides common subscription management and lifecycle handling.
    /// </summary>
    public abstract class AbstractSequenceAction : MonoBehaviour
    {
        [Tooltip("The step associated with this action.")]
        [SerializeField] private Step step;

        [Tooltip("Whether this action has been started.")]
        [ReadOnly][SerializeField] private bool started;
        

        /// <summary>
        /// Main disposable for the action's lifetime (OnEnable to OnDisable).
        /// </summary>
        private CompositeDisposable _disposable;

        /// <summary>
        /// Disposable for subscriptions that should only be active during step execution.
        /// Automatically disposed when step completes or becomes inactive.
        /// </summary>
        protected CompositeDisposable StepDisposable;

        /// <summary>
        /// Gets whether this action has been started.
        /// </summary>
        protected bool Started => started;

        /// <summary>
        /// Gets or sets the step associated with this action. Can be changed while the action is enabled.
        /// </summary>
        public Step Step
        {
            get => step;
            set
            {
                if (step == value) return;
                bool listening = _disposable != null;
                if (listening) StopListening();
                step = value;
                if (listening) StartListening();
            }
        }

        /// <summary>Starts listening to the step. An override must call the base.</summary>
        protected virtual void OnEnable()
        {
            StartListening();
            if (!step) Debug.LogWarning($"{GetType().Name} on '{name}' has no step assigned, so it does nothing.", this);
        }

        /// <summary>Stops listening to the step. An override must call the base.</summary>
        protected virtual void OnDisable() => StopListening();

        private void StartListening()
        {
            _disposable = new CompositeDisposable();
            started = false;
            if (step) step.OnRaised.Do(ChangeStatus).Subscribe().AddTo(_disposable);
        }

        private void StopListening()
        {
            DisposeStepSubscriptions();
            _disposable?.Dispose();
            _disposable = null;
        }

        private void ChangeStatus(SequenceStatus status)
        {
            switch (status)
            {
                case SequenceStatus.Inactive:
                case SequenceStatus.Completed:
                    started = false;
                    DisposeStepSubscriptions();
                    break;
                case SequenceStatus.Started:
                    started = true;
                    InitializeStepSubscriptions();
                    break;
            }
            OnStepStatusChanged(status);
        }
        
        private void InitializeStepSubscriptions()
        {
            DisposeStepSubscriptions();
            StepDisposable = new CompositeDisposable();
        }


        private void DisposeStepSubscriptions()
        {
            StepDisposable?.Dispose();
            StepDisposable = null;
        }

        /// <summary>
        /// Completes the step. Convenience method for derived classes.
        /// </summary>
        protected void CompleteStep()
        {
            if (step) step.CompleteStep();
        }

        /// <summary>
        /// Called when the associated step's status changes.
        /// </summary>
        protected abstract void OnStepStatusChanged(SequenceStatus status);
    }
}