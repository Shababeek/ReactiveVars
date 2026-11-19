using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores a Sprite reference.
    /// </summary>
    [CreateAssetMenu(menuName = "ReactiveVars/Variables/SpriteVariable")]
    public class SpriteVariable : ScriptableVariable<Sprite>
    {
    }

    /// <summary>
    /// A reference that can point to either a SpriteVariable or use a constant Sprite value.
    /// </summary>
    [System.Serializable]
    public class SpriteReference : VariableReference<Sprite>
    {
    }
}
