using Shababeek.ReactiveVars;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;

namespace Shababeek.Sequencing
{
    /// <summary>Completes the step when a Game Event is raised while the step is running.</summary>
    [AddComponentMenu("Shababeek/Sequencing/Actions/GameEventAction")]
    public class GameEventAction : AbstractSequenceAction
    {
        [Tooltip("The event that completes the step.")]
        [SerializeField] private GameEvent gameEvent;

        /// <summary>The event that completes the step.</summary>
        public GameEvent GameEvent => gameEvent;

        protected override void OnStepStatusChanged(SequenceStatus status)
        {
            if (status != SequenceStatus.Started) return;
            if (gameEvent == null)
            {
                Debug.LogWarning($"GameEventAction on '{name}' has no event, so it never completes its step.", this);
                return;
            }

            gameEvent.OnRaised.Do(_ => CompleteStep()).Subscribe().AddTo(StepDisposable);
        }
    }
}
