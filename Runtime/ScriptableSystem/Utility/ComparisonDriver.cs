using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Compares a number with a threshold and writes the result to a BoolVariable,
    /// for example "health below 20" into IsLowHealth.
    /// </summary>
    [AddComponentMenu("ReactiveVars/Drivers/Comparison Driver")]
    public class ComparisonDriver : ComputedDriver<BoolVariable>
    {
        [Tooltip("The BoolVariable that receives the result of the comparison.")]
        [SerializeField] private BoolVariable variable;

        [Tooltip("Int or Float variable to compare.")]
        [SerializeField] private ScriptableVariable source;

        [Tooltip("How the source is compared with the threshold.")]
        [SerializeField] private NumberComparison comparison = NumberComparison.LessThan;

        [Tooltip("The value to compare against. A constant or another Int or Float variable.")]
        [SerializeField] private NumericalReference threshold = new NumericalReference();

        [Tooltip("How close two values must be to count as equal. Used by Equals and Not Equals.")]
        [SerializeField] private float tolerance = 0.0001f;

        private bool _hasWritten;

        protected override BoolVariable Variable => variable;

        protected override void OnEnable()
        {
            _hasWritten = false;
            base.OnEnable();
        }

        protected override void WatchInputs()
        {
            Watch(source);
            Watch(threshold);
        }

        public override void Recompute()
        {
            if (variable == null || !(source is INumericalVariable number)) return;

            bool result = Compare(number.AsFloat, comparison, threshold.Value, tolerance);
            if (_hasWritten && variable.Value == result) return;

            _hasWritten = true;
            if (SilentUpdates) variable.SetValueWithoutNotify(result);
            else variable.Value = result;
        }

        /// <summary>Compares two numbers. Equals and Not Equals use the tolerance.</summary>
        public static bool Compare(float value, NumberComparison comparison, float threshold, float tolerance = 0.0001f)
        {
            switch (comparison)
            {
                case NumberComparison.LessThan: return value < threshold;
                case NumberComparison.LessOrEqual: return value <= threshold;
                case NumberComparison.GreaterThan: return value > threshold;
                case NumberComparison.GreaterOrEqual: return value >= threshold;
                case NumberComparison.Equals: return Mathf.Abs(value - threshold) <= tolerance;
                case NumberComparison.NotEquals: return Mathf.Abs(value - threshold) > tolerance;
                default: return false;
            }
        }
    }

    public enum NumberComparison
    {
        LessThan,
        LessOrEqual,
        GreaterThan,
        GreaterOrEqual,
        Equals,
        NotEquals
    }
}
