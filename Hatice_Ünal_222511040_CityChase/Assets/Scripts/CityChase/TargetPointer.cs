using UnityEngine;

namespace CityChase
{
    public sealed class TargetPointer : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 3.2f, 0f);
        [SerializeField] private float followLerp = 10f;

        private Transform followTarget;
        private Vector3 smoothedPosition;

        public void Setup(Transform owner, Transform objectiveTarget)
        {
            followTarget = owner;
            target = objectiveTarget;
            if (owner != null)
            {
                smoothedPosition = owner.position + localOffset;
            }
        }

        private void LateUpdate()
        {
            if (followTarget == null || target == null)
            {
                return;
            }

            Vector3 desiredPosition = followTarget.position + localOffset;
            smoothedPosition = Vector3.Lerp(smoothedPosition, desiredPosition, followLerp * Time.deltaTime);
            transform.position = smoothedPosition + Vector3.up * (Mathf.Sin(Time.time * 3.2f) * 0.14f);

            Vector3 toTarget = target.position - followTarget.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            }
        }
    }
}
