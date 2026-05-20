using System;
using UnityEngine;

namespace CityChase
{
    public sealed class TrafficCarAI : MonoBehaviour
    {
        private ArcadeVehicle vehicle;
        private Rigidbody body;
        private Vector3[] path;
        private int currentIndex;
        private float cruiseSpeed;
        private float disabledUntil;
        private float reverseUntil;
        private float stuckTimer;
        private Vector3 lastPosition;

        public void Setup(Vector3[] route, int startIndex, float moveSpeed)
        {
            path = route;
            currentIndex = route.Length == 0 ? 0 : startIndex % route.Length;
            cruiseSpeed = moveSpeed;
        }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            if (body != null && body.isKinematic)
            {
                body.isKinematic = false;
            }

            vehicle = GetComponent<ArcadeVehicle>();
            if (body == null || vehicle == null)
            {
                enabled = false;
                return;
            }

            lastPosition = transform.position;
        }

        public void DisableForSeconds(float duration)
        {
            disabledUntil = Mathf.Max(disabledUntil, Time.time + duration);
            if (body != null)
            {
                body.velocity *= 0.35f;
            }
        }

        private void Update()
        {
            if (vehicle == null)
            {
                return;
            }

            Vector3 planarCurrent = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 planarLast = new Vector3(lastPosition.x, 0f, lastPosition.z);
            float movedDistance = Vector3.Distance(planarCurrent, planarLast);

            if (vehicle.Speed > 4f && movedDistance < 0.03f)
            {
                stuckTimer += Time.deltaTime;
            }
            else
            {
                stuckTimer = Mathf.Max(0f, stuckTimer - (Time.deltaTime * 2.2f));
            }

            if (stuckTimer > 1.6f)
            {
                reverseUntil = Time.time + 0.7f;
                stuckTimer = 0f;
            }

            lastPosition = transform.position;
        }

        private void FixedUpdate()
        {
            if (path == null || path.Length == 0 || vehicle == null)
            {
                return;
            }

            if (Time.time < disabledUntil)
            {
                vehicle.SetInput(0f, 0f, true);
                return;
            }

            Vector3 target = path[currentIndex];
            target.y = transform.position.y;

            Vector3 flatOffset = target - transform.position;
            flatOffset.y = 0f;

            if (flatOffset.magnitude < 5f)
            {
                currentIndex = (currentIndex + 1) % path.Length;
                target = path[currentIndex];
                target.y = transform.position.y;
            }

            Vector3 localTarget = transform.InverseTransformPoint(target);
            float angleToTarget = Mathf.Atan2(localTarget.x, Mathf.Max(0.1f, localTarget.z)) * Mathf.Rad2Deg;
            float steer = Mathf.Clamp(angleToTarget / 28f, -1f, 1f);
            float throttle = 1f;
            bool brake = false;

            ProbeTraffic(out float obstacleDistance, out float avoidSteer, out bool hardBlock);
            steer = Mathf.Clamp(steer + avoidSteer, -1f, 1f);

            if (hardBlock)
            {
                throttle = 0f;
                brake = true;
            }
            else if (obstacleDistance < 18f)
            {
                throttle = Mathf.InverseLerp(4f, 18f, obstacleDistance);
                brake = obstacleDistance < 8f;
            }

            if (vehicle.Speed > cruiseSpeed + 3f)
            {
                throttle = 0f;
                brake = true;
            }
            else if (vehicle.Speed > cruiseSpeed)
            {
                throttle = Mathf.Min(throttle, 0.18f);
            }

            if (Mathf.Abs(angleToTarget) > 48f && vehicle.Speed > cruiseSpeed * 0.85f)
            {
                brake = true;
            }

            if (Time.time < reverseUntil || (localTarget.z < -3f && Mathf.Abs(angleToTarget) > 110f))
            {
                throttle = -0.35f;
                steer = Mathf.Sign(Mathf.Approximately(localTarget.x, 0f) ? 1f : localTarget.x);
                brake = false;
            }

            vehicle.SetInput(throttle, steer, brake);
        }

        private void ProbeTraffic(out float obstacleDistance, out float avoidSteer, out bool hardBlock)
        {
            float speedRatio = vehicle == null ? 0f : Mathf.InverseLerp(0f, 24f, vehicle.Speed);
            float lookDistance = Mathf.Lerp(8f, 18f, speedRatio);
            Vector3 origin = body.worldCenterOfMass + transform.forward * 1.2f + Vector3.up * 0.2f;

            bool centerHit = TryRay(origin, transform.forward, lookDistance, out float centerDistance);
            bool leftHit = TryRay(origin - transform.right * 0.7f, transform.forward, lookDistance, out float leftDistance);
            bool rightHit = TryRay(origin + transform.right * 0.7f, transform.forward, lookDistance, out float rightDistance);

            obstacleDistance = centerHit ? centerDistance : lookDistance;
            avoidSteer = 0f;

            if (leftHit || rightHit)
            {
                avoidSteer = leftDistance < rightDistance ? 0.7f : -0.7f;
            }

            hardBlock = centerHit && obstacleDistance < 4.5f;
        }

        private bool TryRay(Vector3 origin, Vector3 direction, float distance, out float hitDistance)
        {
            RaycastHit[] hits = Physics.RaycastAll(
                origin,
                direction,
                distance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

            for (int i = 0; i < hits.Length; i++)
            {
                Collider hitCollider = hits[i].collider;
                if (hitCollider == null || hitCollider.transform.IsChildOf(transform))
                {
                    continue;
                }

                hitDistance = hits[i].distance;
                return true;
            }

            hitDistance = distance;
            return false;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.GetComponent<PlayerCarController>() != null)
            {
                float damage = Mathf.Clamp(collision.relativeVelocity.magnitude * 0.35f, 6f, 18f);
                CityChaseGame.Instance?.DamagePlayer(damage);
            }

            if (collision.relativeVelocity.magnitude > 8f)
            {
                disabledUntil = Mathf.Max(disabledUntil, Time.time + 0.35f);
            }
        }
    }
}
