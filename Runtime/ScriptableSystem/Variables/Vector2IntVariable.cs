using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>Scriptable variable that stores a Vector2Int value.</summary>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/Vector2IntVariable")]
    public class Vector2IntVariable : ScriptableVariable<Vector2Int>
    {
    }

    /// <summary>A reference that can point to either a Vector2IntVariable or use a constant Vector2Int value.</summary>
    [System.Serializable]
    public class Vector2IntReference : VariableReference<Vector2Int>
    {
    }
}
