using UnityEngine;

namespace CityChase
{
    public sealed class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 14f, -30f);

        [SerializeField] private float positionLerp = 5f;
        [SerializeField] private float rotationLerp = 7f;
        [SerializeField] private float collisionProbeRadius = 0.6f;
        [SerializeField] private float collisionPadding = 0.85f;

        public void SnapNow()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desiredPosition = CalculateDesiredPosition();
            transform.position = desiredPosition;
            transform.rotation = CalculateDesiredRotation(desiredPosition);
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desiredPosition = CalculateDesiredPosition();
            transform.position = Vector3.Lerp(transform.position, desiredPosition, positionLerp * Time.deltaTime);

            Quaternion desiredRotation = CalculateDesiredRotation(transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationLerp * Time.deltaTime);
        }

        private Vector3 CalculateDesiredPosition()
        {
            Vector3 flattenedForward = Vector3.ProjectOnPlane(target.forward, Vector3.up).normalized;
            if (flattenedForward.sqrMagnitude < 0.001f)
            {
                flattenedForward = Vector3.forward;
            }

            Vector3 flattenedRight = Vector3.Cross(Vector3.up, flattenedForward).normalized;
            Vector3 desiredPosition = target.position
                + (flattenedRight * offset.x)
                + (Vector3.up * offset.y)
                + (flattenedForward * offset.z);

            Vector3 anchor = target.position + Vector3.up * 2.8f;
            Vector3 toCamera = desiredPosition - anchor;
            float distance = toCamera.magnitude;
            if (distance < 0.01f)
            {
                return desiredPosition;
            }

            RaycastHit[] hits = Physics.SphereCastAll(
                anchor,
                collisionProbeRadius,
                toCamera.normalized,
                distance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            float closestDistance = float.MaxValue;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider collider = hits[i].collider;
                if (collider == null || collider.transform == target || collider.transform.IsChildOf(target))
                {
                    continue;
                }

                if (hits[i].distance < closestDistance)
                {
                    closestDistance = hits[i].distance;
                }
            }

            if (closestDistance < float.MaxValue)
            {
                return anchor + (toCamera.normalized * Mathf.Max(1.5f, closestDistance - collisionPadding));
            }

            return desiredPosition;
        }

        private Quaternion CalculateDesiredRotation(Vector3 cameraPosition)
        {
            Vector3 flattenedForward = Vector3.ProjectOnPlane(target.forward, Vector3.up).normalized;
            if (flattenedForward.sqrMagnitude < 0.001f)
            {
                flattenedForward = Vector3.forward;
            }

            Vector3 lookPoint = target.position + (flattenedForward * 14f) + Vector3.up * 3.1f;
            return Quaternion.LookRotation(lookPoint - cameraPosition, Vector3.up);
        }
    }
}
