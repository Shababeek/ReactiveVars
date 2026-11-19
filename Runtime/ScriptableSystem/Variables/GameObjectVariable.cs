using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores a GameObject reference with helper methods.
    /// </summary>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/GameObjectVariable")]
    public class GameObjectVariable : ScriptableVariable<GameObject>
    {
        /// <inheritdoc/>
        public override bool AlwaysRevertsAfterPlay => true;

        /// <summary>
        /// Sets the active state of the GameObject.
        /// </summary>
        public void SetActive(bool active)
        {
            if (Value != null)
            {
                Value.SetActive(active);
            }
        }

        /// <summary>
        /// Gets a component of the specified type from the GameObject.
        /// </summary>
        public T GetComponent<T>() where T : Component
        {
            return Value != null ? Value.GetComponent<T>() : null;
        }

        /// <summary>
        /// Checks if the GameObject has a component of the specified type.
        /// </summary>
        public bool HasComponent<T>() where T : Component
        {
            return Value != null && Value.GetComponent<T>() != null;
        }

        /// <summary>
        /// Gets the Transform component of the GameObject.
        /// </summary>
        public Transform Transform => Value != null ? Value.transform : null;
        
        /// <summary>
        /// Gets whether the GameObject is active in the hierarchy.
        /// </summary>
        public bool IsActive => Value != null && Value.activeInHierarchy;
    }
}