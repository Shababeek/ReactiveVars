using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores a float value.
    /// </summary>

    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/FloatVariable")]
    public class FloatVariable : NumericalVariable<float>
    {
        #region INumericalVariable Implementation

        /// <inheritdoc/>
        public override float AsFloat => Value;

        /// <inheritdoc/>
        public override int AsInt => Mathf.RoundToInt(Value);

        /// <inheritdoc/>
        public override void SetFromFloat(float value) => Value = value;

        /// <inheritdoc/>
        public override void SetFromFloatWithoutNotify(float value) => SetValueWithoutNotify(value);

        /// <inheritdoc/>
        public override void Add(float amount) => Value += amount;

        /// <inheritdoc/>
        public override void Multiply(float factor) => Value *= factor;

        /// <inheritdoc/>
        public override void Clamp(float min, float max) => Value = Mathf.Clamp(Value, min, max);

        #endregion
    }

    /// <summary>
    /// A reference that can point to either a FloatVariable or use a constant float value.
    /// Provides type-safe float variable handling with observable support.
    /// </summary>
    /// <remarks>
    /// This class allows you to reference either a ScriptableObject FloatVariable or use
    /// a constant float value. It's useful for creating flexible systems that can work
    /// with both dynamic and static values.
    /// </remarks>
    [System.Serializable]
    public class FloatReference : VariableReference<float>
    {
    }
}