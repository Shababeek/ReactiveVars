using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Works out a number from two inputs and writes it to an Int or Float variable,
    /// for example health divided by max health.
    /// </summary>
    [AddComponentMenu("ReactiveVars/Drivers/Computed Number Driver")]
    public class ComputedNumberDriver : ComputedDriver<ScriptableVariable>
    {
        [Tooltip("Int or Float variable that receives the result.")]
        [SerializeField] private ScriptableVariable variable;

        [Tooltip("First input. A constant or an Int or Float variable.")]
        [SerializeField] private NumericalReference a = new NumericalReference();

        [Tooltip("How the two inputs are combined.")]
        [SerializeField] private NumberOperation operation = NumberOperation.Divide;

        [Tooltip("Second input. A constant or an Int or Float variable.")]
        [SerializeField] private NumericalReference b = new NumericalReference();

        private bool _hasWritten;

        protected override ScriptableVariable Variable => variable;

        protected override void OnEnable()
        {
            _hasWritten = false;
            base.OnEnable();
        }

        protected override void WatchInputs()
        {
            Watch(a);
            Watch(b);
        }

        public override void Recompute()
        {
            if (!(variable is INumericalVariable output)) return;

            float result = Compute(a.Value, operation, b.Value);
            if (_hasWritten && Mathf.Approximately(output.AsFloat, result)) return;

            _hasWritten = true;
            if (SilentUpdates) output.SetFromFloatWithoutNotify(result);
            else output.SetFromFloat(result);
        }

        /// <summary>Combines two numbers. Dividing by zero gives zero.</summary>
        public static float Compute(float a, NumberOperation operation, float b)
        {
            switch (operation)
            {
                case NumberOperation.Add: return a + b;
                case NumberOperation.Subtract: return a - b;
                case NumberOperation.Multiply: return a * b;
                case NumberOperation.Divide: return Mathf.Approximately(b, 0f) ? 0f : a / b;
                case NumberOperation.Percent: return Mathf.Approximately(b, 0f) ? 0f : a / b * 100f;
                case NumberOperation.Min: return Mathf.Min(a, b);
                case NumberOperation.Max: return Mathf.Max(a, b);
                case NumberOperation.Average: return (a + b) * 0.5f;
                default: return a;
            }
        }
    }

    public enum NumberOperation
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        [Tooltip("A as a percentage of B: A / B x 100.")]
        Percent,
        Min,
        Max,
        Average
    }
}
