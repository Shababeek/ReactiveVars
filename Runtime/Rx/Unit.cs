using System;

namespace Shababeek.ReactiveVars.Rx
{
    /// <summary>The value carried by events that have no data.</summary>
    [Serializable]
    public readonly struct Unit : IEquatable<Unit>
    {
        /// <summary>The only value of this type.</summary>
        public static readonly Unit Default = default;

        /// <inheritdoc/>
        public bool Equals(Unit other) => true;

        /// <inheritdoc/>
        public override bool Equals(object obj) => obj is Unit;

        /// <inheritdoc/>
        public override int GetHashCode() => 0;

        /// <inheritdoc/>
        public override string ToString() => "()";
    }
}
