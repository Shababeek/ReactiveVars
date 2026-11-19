using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>Scriptable variable that stores a Vector2 value.</summary>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/Vector2Variable")]
    public class Vector2Variable : ScriptableVariable<Vector2>
    {
    }

    /// <summary>A reference that can point to either a Vector2Variable or use a constant Vector2 value.</summary>
    [System.Serializable]
    public class Vector2Reference : VariableReference<Vector2>
    {
    }
}
