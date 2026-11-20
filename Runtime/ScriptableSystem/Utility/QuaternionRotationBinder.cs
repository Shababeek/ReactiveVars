using UnityEngine;

namespace Shababeek.ReactiveVars
{
    /// <summary>
    /// Binds a QuaternionVariable to a transform's rotation.
    /// </summary>
    [AddComponentMenu("ReactiveVars/Binders/Quaternion Rotation Binder")]
    public class QuaternionRotationBinder : VariableBinder<QuaternionVariable>
    {
        [Tooltip("Variable holding the rotation to apply.")]
        [SerializeField] private QuaternionVariable variable;

        [Header("Target")]
        [Tooltip("The transform to rotate. Uses this object's transform if not set.")]
        [SerializeField] private Transform target;

        [Tooltip("Apply to the local rotation instead of the world rotation.")]
        [SerializeField] private bool useLocalRotation = false;

        [Header("Interpolation")]
        [Tooltip("Ease toward the new value instead of snapping to it.")]
        [SerializeField] private bool smooth = false;
        [Tooltip("How fast the value eases toward its target. Higher is faster.")]
        [SerializeField] private float speed = 10f;

        private Quaternion _targetRotation;

        protected override QuaternionVariable Variable => variable;

        protected override void Bind()
        {
            if (target == null) target = transform;
            _targetRotation = variable.Value;
            ApplyRotation(_targetRotation);
        }

        protected override void OnVariableChanged()
        {
            _targetRotation = variable.Value;
            if (!smooth) ApplyRotation(_targetRotation);
        }

        private void Update()
        {
            if (!smooth) return;

            Quaternion current = useLocalRotation ? target.localRotation : target.rotation;
            Quaternion next = Quaternion.Slerp(current, _targetRotation, speed * Time.deltaTime);
            ApplyRotation(next);
        }

        private void ApplyRotation(Quaternion rotation)
        {
            if (useLocalRotation)
                target.localRotation = rotation;
            else
                target.rotation = rotation;
        }

        /// <summary>Snaps to the current target rotation immediately.</summary>
        public void SnapToTarget()
        {
            ApplyRotation(_targetRotation);
        }
    }
}
