using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores a boolean value.
    /// </summary>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/BoolVariable")]
    public class BoolVariable : ScriptableVariable<bool>
    {
        /// <summary>
        /// Toggles the boolean value (true becomes false, false becomes true).
        /// </summary>
        public void Toggle()
        {
            Value = !Value;
        }

        /// <summary>True when the variable is assigned, like any Unity object. Read <see cref="ScriptableVariable{T}.Value"/> for the stored bool.</summary>
        public static implicit operator bool(BoolVariable variable) => (Object)variable != null;
    }

    /// <summary>
    /// A reference that can point to either a BoolVariable or use a constant boolean value.
    /// </summary>
    [System.Serializable]
    public class BoolReference : VariableReference<bool>
    {
    }
}