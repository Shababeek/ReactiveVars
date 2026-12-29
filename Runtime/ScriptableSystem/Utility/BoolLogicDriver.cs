using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Combines several BoolVariables into one, for example "door unlocked AND power on".
    /// </summary>
    [AddComponentMenu("ReactiveVars/Drivers/Bool Logic Driver")]
    public class BoolLogicDriver : ComputedDriver<BoolVariable>
    {
        [Tooltip("The BoolVariable that receives the result.")]
        [SerializeField] private BoolVariable variable;

        [Tooltip("How the inputs are combined.")]
        [SerializeField] private BoolOperation operation = BoolOperation.All;

        [Tooltip("The BoolVariables to combine. Empty slots are ignored.")]
        [SerializeField] private BoolVariable[] inputs = new BoolVariable[0];

        private bool _hasWritten;

        protected override BoolVariable Variable => variable;

        protected override void OnEnable()
        {
            _hasWritten = false;
            base.OnEnable();
        }

        protected override void WatchInputs()
        {
            foreach (var input in inputs) Watch(input);
        }

        public override void Recompute()
        {
            if (variable == null) return;

            int assigned = 0, trueCount = 0;
            foreach (var input in inputs)
            {
                if (input == null) continue;
                assigned++;
                if (input.Value) trueCount++;
            }

            bool result = Combine(operation, trueCount, assigned);
            if (_hasWritten && variable.Value == result) return;

            _hasWritten = true;
            if (SilentUpdates) variable.SetValueWithoutNotify(result);
            else variable.Value = result;
        }

        /// <summary>Applies the operation given how many of the inputs are true. With no inputs the result is false.</summary>
        public static bool Combine(BoolOperation operation, int trueCount, int inputCount)
        {
            if (inputCount == 0) return false;
            switch (operation)
            {
                case BoolOperation.All: return trueCount == inputCount;
                case BoolOperation.Any: return trueCount > 0;
                case BoolOperation.None: return trueCount == 0;
                case BoolOperation.ExactlyOne: return trueCount == 1;
                default: return false;
            }
        }
    }

    public enum BoolOperation
    {
        [Tooltip("True when every input is true (AND).")]
        All,
        [Tooltip("True when at least one input is true (OR).")]
        Any,
        [Tooltip("True when every input is false (NOR).")]
        None,
        [Tooltip("True when exactly one input is true.")]
        ExactlyOne
    }
}
