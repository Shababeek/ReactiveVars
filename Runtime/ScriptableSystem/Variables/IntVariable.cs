using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores an integer value.
    /// </summary>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/IntVariable")]
    public class IntVariable : NumericalVariable<int>
    {
        #region INumericalVariable Implementation

        /// <inheritdoc/>
        public override float AsFloat => Value;

        /// <inheritdoc/>
        public override int AsInt => Value;

        /// <inheritdoc/>
        public override void SetFromFloat(float value) => Value = Mathf.RoundToInt(value);

        /// <inheritdoc/>
        public override void SetFromFloatWithoutNotify(float value) => SetValueWithoutNotify(Mathf.RoundToInt(value));

        /// <inheritdoc/>
        public override void Add(float amount) => Value += Mathf.RoundToInt(amount);

        /// <inheritdoc/>
        public override void Multiply(float factor) => Value = Mathf.RoundToInt(Value * factor);

        /// <inheritdoc/>
        public override void Clamp(float min, float max) => Value = Mathf.Clamp(Value, Mathf.RoundToInt(min), Mathf.RoundToInt(max));

        #endregion

        #region Int-Specific Methods

        /// <summary>
        /// Increments the integer value by 1.
        /// </summary>
        public void Increment()
        {
            Value++;
        }

        /// <summary>
        /// Decrements the integer value by 1.
        /// </summary>
        public void Decrement()
        {
            Value--;
        }

        /// <summary>
        /// Adds an integer amount to the current value.
        /// </summary>
        /// <param name="amount">The integer amount to add</param>
        public void Add(int amount)
        {
            Value += amount;
        }

        /// <summary>
        /// Clamps the value between integer min and max bounds.
        /// </summary>
        /// <param name="min">The minimum allowed value</param>
        /// <param name="max">The maximum allowed value</param>
        public void Clamp(int min, int max)
        {
            Value = Mathf.Clamp(Value, min, max);
        }

        #endregion
    }

    /// <summary>
    /// A reference that can point to either an IntVariable or use a constant integer value.
    /// </summary>
    [System.Serializable]
    public class IntReference : VariableReference<int>
    {
    }
}