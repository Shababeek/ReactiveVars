using System;
using System.Globalization;
using Shababeek.Diagnostics;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Base class for scriptable variables that can be observed and raised as game events.
    /// </summary>
    /// <typeparam name="T">The type of value stored by this variable</typeparam>
    /// <remarks>
    /// This generic class combines the functionality of a ScriptableObject variable with
    /// event system integration. It can be observed for value changes and raised as a game event.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create a float variable
    /// var floatVar = ScriptableObject.CreateInstance<ScriptableVariable<float>>();
    /// 
    /// // Subscribe to value changes
    /// floatVar.OnValueChanged.Subscribe(value => Debug.Log($"Value changed to: {value}"));
    /// 
    /// // Set a new value (triggers events)
    /// floatVar.Value = 42f;
    /// </code>
    /// </example>
    public class ScriptableVariable<T> : ScriptableVariable, IObservable<T>
    {
        [Header("Variable Value")] [Tooltip("The current value stored by this scriptable variable.")] [SerializeField]
        protected T value;

        private readonly Subject<T> _onValueChanged = new();

        /// <summary>
        /// Observable stream for when the variable's value changes.
        /// </summary>
        /// <remarks>
        /// Subscribe to this observable to receive notifications whenever the Value property
        /// is set to a new value. This provides reactive programming capabilities.
        /// </remarks>
        public IObservable<T> OnValueChanged => _onValueChanged;

        /// <summary>Gets the value this variable held before the most recent change.</summary>
        public T PreviousValue { get; private set; }

        /// <summary>
        /// Gets or sets the current value of this variable.
        /// </summary>
        /// <remarks>
        /// Setting this property will automatically raise the game event and notify
        /// all subscribers of the value change. Getting the value does not trigger any events.
        /// </remarks>
        public T Value
        {
            get => value;
            set
            {
                PreviousValue = this.value;
                this.value = value;
                Raise();
            }
        }

        /// <summary>Reads the value, so a variable can be used where its value type is expected.</summary>
        public static implicit operator T(ScriptableVariable<T> variable) => variable.Value;

        /// <summary>Sets the value without raising any events or notifying subscribers.</summary>
        public void SetValueWithoutNotify(T newValue)
        {
            value = newValue;
            ActivityMonitor.Report(ActivityKind.Variable, this, "set silently");
        }

        /// <summary>Old name of <see cref="SetValueWithoutNotify"/>.</summary>
        [Obsolete("Use SetValueWithoutNotify.")]
        public void Init(T value) => SetValueWithoutNotify(value);

        /// <summary>
        /// Raises the game event with the current value.
        /// </summary>
        /// <remarks>
        /// This method calls the base Raise() method and then notifies all value change
        /// subscribers with the current value.
        /// </remarks>
        public override void Raise()
        {
            base.Raise();
            _onValueChanged.OnNext(value);
        }

        /// <summary>Sets the value and notifies subscribers once. Same as assigning <see cref="Value"/>.</summary>
        public void Raise(T data)
        {
            Value = data;
        }

        /// <summary>
        /// Subscribes an observer to value change notifications.
        /// </summary>
        /// <param name="observer">The observer to subscribe</param>
        /// <returns>A disposable subscription that can be used to unsubscribe</returns>
        /// <remarks>
        /// This method implements IObservable<T> to allow reactive programming patterns.
        /// The returned disposable should be disposed when no longer needed to prevent memory leaks.
        /// </remarks>
        public IDisposable Subscribe(IObserver<T> observer)
        {
            return OnValueChanged.Subscribe(observer);
        }

        /// <summary>
        /// Returns a string representation of the current value.
        /// </summary>
        /// <returns>A string representation of the value</returns>
        public override string ToString()
        {
            return value?.ToString() ?? "null";
        }

        /// <summary>
        /// Sets the value from an untyped object and notifies subscribers. Numbers and numeric text are
        /// converted to the variable's type. Logs an error when the value cannot be converted.
        /// </summary>
        public override void SetValue(object value)
        {
            if (value is T typedValue)
            {
                Value = typedValue;
            }
            else if (TryConvert(value, out var converted))
            {
                Value = converted;
            }
            else
            {
                Debug.LogError($"Cannot set value of type {value?.GetType()} to '{name}', a ScriptableVariable<{typeof(T).Name}>", this);
            }
        }

        private static bool TryConvert(object value, out T converted)
        {
            converted = default;
            if (!(value is IConvertible) || value is Enum) return false;
            if (!typeof(IConvertible).IsAssignableFrom(typeof(T)) || typeof(T).IsEnum) return false;
            try
            {
                converted = (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
                return true;
            }
            catch (Exception exception) when (exception is FormatException || exception is InvalidCastException || exception is OverflowException)
            {
                return false;
            }
        }


        public override object GetValue()
        {
            return Value;
        }

        /// <summary>Sets the value to the type's default without notifying subscribers.</summary>
        public void ResetToDefault()
        {
            value = default;
        }

        /// <summary>Old name of <see cref="SetValueWithoutNotify"/>.</summary>
        [Obsolete("Use SetValueWithoutNotify.")]
        public void Reset(T value) => SetValueWithoutNotify(value);

        /// <summary>Old name of <see cref="ResetToDefault"/>. Unity also calls it from the Inspector's Reset menu.</summary>
        [Obsolete("Use ResetToDefault.")]
        public void Reset() => ResetToDefault();

        internal override void ClearSubscribers()
        {
            base.ClearSubscribers();
            _onValueChanged.ClearObservers();
        }
    }

    /// <summary>
    /// Abstract base class for all scriptable variables.
    /// </summary>
    /// <remarks>
    /// This class provides the common interface for all scriptable variables, including
    /// the ability to raise game events and access values through object references.
    /// </remarks>
    public abstract class ScriptableVariable : GameEvent
    {
        [Tooltip("What happens in the editor to changes made while playing. Revert puts the value back to what it was when Play Mode started. Keep leaves the changed value in the asset. A build always starts from the saved value.")]
        [SerializeField] private PlayModeChanges playModeChanges = PlayModeChanges.Revert;

        /// <summary>Whether the editor puts this variable back to its pre-play value when Play Mode ends.</summary>
        public PlayModeChanges PlayModeChanges
        {
            get => AlwaysRevertsAfterPlay ? PlayModeChanges.Revert : playModeChanges;
            set => playModeChanges = value;
        }

        /// <summary>True for variables that must never keep Play Mode values, such as scene references.</summary>
        public virtual bool AlwaysRevertsAfterPlay => false;

        /// <summary>
        /// Returns a string representation of the variable's value.
        /// </summary>
        public abstract override string ToString();

        /// <summary>
        /// Sets the variable's value using an object parameter.
        /// </summary>
        public abstract void SetValue(object value);

        /// <summary>
        /// Gets the variable's current value as an object.
        /// </summary>
        public abstract object GetValue();
    }

    /// <summary>What the editor does with changes made to a variable while playing.</summary>
    public enum PlayModeChanges
    {
        /// <summary>Put the value back to what it was when Play Mode started.</summary>
        Revert,

        /// <summary>Leave the changed value in the asset.</summary>
        Keep
    }
}
