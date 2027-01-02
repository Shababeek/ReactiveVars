using System;
using Shababeek.Diagnostics;
using Shababeek.ReactiveVars.Rx;
using UnityEngine;
using UnityEngine.Events;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Base class for game events that can be raised and observed with data.
    /// </summary>
    /// <typeparam name="T">The type of data associated with this event</typeparam>
    /// <remarks>
    /// This generic class extends GameEvent to support events with data payloads.
    /// It provides both UnityEvent integration and IObservable support.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create a float event
    /// var floatEvent = ScriptableObject.CreateInstance<GameEvent<float>>();
    /// 
    /// // Subscribe to the event
    /// floatEvent.OnRaisedData.Subscribe(value => Debug.Log($"Received: {value}"));
    /// 
    /// // Raise the event with data
    /// floatEvent.Raise(42f);
    /// </code>
    /// </example>
    [Serializable]
    public abstract class GameEvent<T> : GameEvent
    {
        private readonly Subject<T> _onRaised = new();
        
        /// <summary>
        /// Observable stream for when this event is raised with data.
        /// </summary>
        /// <remarks>
        /// Subscribe to this observable to receive notifications when the event is raised.
        /// This provides a reactive programming approach to event handling.
        /// </remarks>
        public IObservable<T> OnRaisedData => _onRaised;

        /// <summary>Not used by the package. Kept, with a default, so existing subclasses that override it still compile.</summary>
        protected virtual T DefaultValue => default;
        

        
        /// <summary>
        /// Raises the event with the provided data.
        /// </summary>
        /// <param name="data">The data to raise the event with</param>
        /// <remarks>
        /// This method raises both the base event and the data event with the specified value.
        /// Any errors during the raise process are logged but do not prevent the event from firing.
        /// </remarks>
        public void Raise(T data)
        {
            Raise();
            _onRaised.OnNext(data);
        }

        internal override void ClearSubscribers()
        {
            base.ClearSubscribers();
            _onRaised.ClearObservers();
        }
    }

    /// <summary>
    /// Base class for game events that can be raised and observed without data.
    /// </summary>
    /// <remarks>
    /// This class provides the foundation for the event system, integrating Unity's event system
    /// with observables. It can be used directly for simple events or extended for events with data.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Create a simple event
    /// var event = ScriptableObject.CreateInstance<GameEvent>();
    /// 
    /// // Subscribe to the event
    /// event.OnRaised.Subscribe(_ => Debug.Log("Event raised!"));
    /// 
    /// // Raise the event
    /// event.Raise();
    /// </code>
    /// </example>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Events/GameEvent")]
    public class GameEvent : ScriptableObject
    {
        [Header("Event Configuration")]
        [Tooltip("Unity event that will be invoked when this game event is raised. Connect other systems here through the inspector.")]
        [SerializeField] protected UnityEvent onRaised = new();
        
        /// <summary>
        /// Observable stream for when this event is raised.
        /// </summary>
        /// <remarks>
        /// Subscribe to this observable to receive notifications when the event is raised.
        /// This provides a reactive programming approach to event handling.
        /// </remarks>
        public IObservable<Unit> OnRaised => onRaised.AsObservable();
        
        /// <summary>
        /// Raises the event, invoking all subscribers.
        /// </summary>
        /// <remarks>
        /// This method invokes the UnityEvent, which can trigger connected systems
        /// in the inspector, and notifies all subscribers.
        /// </remarks>
        public virtual void Raise()
        {
            if (this is ScriptableVariable) ActivityMonitor.Report(ActivityKind.Variable, this, "changed");
            else ActivityMonitor.Report(ActivityKind.Event, this, "raised");
            onRaised.Invoke();
        }

#if UNITY_EDITOR
        internal static Action<GameEvent> LoadedInEditor;
#endif

        protected virtual void OnEnable()
        {
#if UNITY_EDITOR
            LoadedInEditor?.Invoke(this);
#endif
        }

        internal virtual void ClearSubscribers()
        {
            onRaised.RemoveAllListeners();
        }
    }
}