using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores a Material reference.
    /// </summary>
    [CreateAssetMenu(menuName = "ReactiveVars/Variables/MaterialVariable")]
    public class MaterialVariable : ScriptableVariable<Material>
    {
    }

    /// <summary>
    /// A reference that can point to either a MaterialVariable or use a constant Material value.
    /// </summary>
    [System.Serializable]
    public class MaterialReference : VariableReference<Material>
    {
    }
}
