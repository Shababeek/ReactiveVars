using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores a Vector3 value.
    /// </summary>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/Vector3Variable")]
    public class Vector3Variable : ScriptableVariable<Vector3>
    {
    }

    /// <summary>
    /// A reference that can point to either a Vector3Variable or use a constant Vector3 value.
    /// </summary>
    [System.Serializable]
    public class Vector3Reference : VariableReference<Vector3>
    {
    }
}