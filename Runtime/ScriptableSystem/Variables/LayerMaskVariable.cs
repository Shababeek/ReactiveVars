using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Scriptable variable that stores a LayerMask with layer manipulation methods.
    /// </summary>
    [CreateAssetMenu(menuName = "Shababeek/ReactiveVars/Variables/LayerMaskVariable")]
    public class LayerMaskVariable : ScriptableVariable<LayerMask>
    {
        /// <summary>
        /// Adds a layer to the mask by layer index.
        /// </summary>
        public void AddLayer(int layer)
        {
            Value |= (1 << layer);
        }

        /// <summary>
        /// Removes a layer from the mask by layer index.
        /// </summary>
        public void RemoveLayer(int layer)
        {
            Value &= ~(1 << layer);
        }

        /// <summary>
        /// Toggles a layer in the mask by layer index.
        /// </summary>
        public void ToggleLayer(int layer)
        {
            Value ^= (1 << layer);
        }

        /// <summary>
        /// Checks if the mask contains a specific layer by layer index.
        /// </summary>
        public bool ContainsLayer(int layer)
        {
            return (Value & (1 << layer)) != 0;
        }

        /// <summary>
        /// Adds a layer to the mask by layer name.
        /// </summary>
        public void AddLayer(string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer != -1)
                AddLayer(layer);
        }

        /// <summary>
        /// Removes a layer from the mask by layer name.
        /// </summary>
        public void RemoveLayer(string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer != -1)
                RemoveLayer(layer);
        }

        /// <summary>
        /// Checks if the mask contains a specific layer by layer name.
        /// </summary>
        public bool ContainsLayer(string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            return layer != -1 && ContainsLayer(layer);
        }

        /// <summary>
        /// Clears all layers from the mask.
        /// </summary>
        public void Clear()
        {
            Value = 0;
        }

        /// <summary>
        /// Sets all layers in the mask.
        /// </summary>
        public void SetAll()
        {
            Value = -1;
        }

        /// <summary>
        /// Gets the number of layers in the mask.
        /// </summary>
        public int LayerCount
        {
            get
            {
                int count = 0;
                int mask = Value;
                while (mask != 0)
                {
                    count++;
                    mask &= mask - 1; // Remove the lowest set bit
                }

                return count;
            }
        }
    }

    /// <summary>
    /// A reference that can point to either a LayerMaskVariable or use a constant LayerMask value.
    /// </summary>
    [System.Serializable]
    public class LayerMaskReference : VariableReference<LayerMask>
    {
    }
}