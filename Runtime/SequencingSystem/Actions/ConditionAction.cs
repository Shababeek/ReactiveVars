using UnityEngine;

namespace Shababeek.Sequencing
{
    /// <summary>Completes the step once a variable matches a value, for example when Pressure is above 0.8.</summary>
    [AddComponentMenu("Shababeek/Sequencing/Actions/ConditionAction")]
    public class ConditionAction : AbstractSequenceAction
    {
        [Tooltip("The variable to watch and the value that completes the step. Counts as met when it is already true as the step starts.")]
        [SerializeField] private BranchCondition condition = new();

        /// <summary>The condition that completes the step.</summary>
        public BranchCondition Condition => condition;

        // Checked once per frame and not on the change itself, so the step is never completed while it is still starting.
        private void Update()
        {
            if (Started && condition.Variable != null && condition.Evaluate()) CompleteStep();
        }

        protected override void OnStepStatusChanged(SequenceStatus status)
        {
            if (status == SequenceStatus.Started && condition.Variable == null)
                Debug.LogWarning($"ConditionAction on '{name}' has no variable, so it never completes its step.", this);
        }
    }
}
