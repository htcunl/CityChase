using System;
using UnityEngine;

namespace CityChase
{
    public sealed class PoliceCarAI : MonoBehaviour
    {
        private ArcadeVehicle vehicle;
        private Transform target;
        private Rigidbody targetBody;
        private Rigidbody body;
        private float stunTimer;
        private bool isDefeated;
        private Vector3 lastPosition;
        private float stuckTimer;
        private float reverseUntil;
        private float ramUntil;

        public int MaxHealth => 7;
        public int CurrentHealth { get; private set; } = 7;

        public void Setup(ArcadeVehicle vehicleController, Transform chaseTarget)
        {
            vehicle = vehicleController;
            target = chaseTarget;
            targetBody = chaseTarget.GetComponent<Rigidbody>();
            body = vehicleController != null ? vehicleController.Body : GetComponent<Rigidbody>();
            CurrentHealth = MaxHealth;
            lastPosition = transform.position;
        }

        public void ApplyStun(float duration)
        {
            stunTimer = Mathf.Max(stunTimer, duration);
            if (vehicle != null && vehicle.Body != null)
            {
                vehicle.Body.velocity *= 0.3f;
            }

            CityChaseGame.Instance?.ShowMessage("Polis araci sersemledi.");
        }

        public void TakeHit()
        {
            if (isDefeated)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0, CurrentHealth - 1);
            ApplyStun(1.25f);
            CityChaseGame.Instance?.AddScore(25);

            if (CurrentHealth <= 0)
            {
                isDefeated = true;
                if (vehicle != null && vehicle.Body != null)
                {
                    vehicle.Body.velocity = Vector3.zero;
                }

                CityChaseGame.Instance?.HandlePoliceDefeated();
                return;
            }

            CityChaseGame.Instance?.ShowMessage("Polis can kaybetti. Kalan can: " + CurrentHealth + "/7");
        }

        private void Update()
        {
            if (stunTimer > 0f)
            {
                stunTimer -= Time.deltaTime;
            }

            if (vehicle == null || isDefeated)
            {
                return;
            }

            Vector3 planarCurrent = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 planarLast = new Vector3(lastPosition.x, 0f, lastPosition.z);
            float movedDistance = Vector3.Distance(planarCurrent, planarLast);

            if (vehicle.Speed > 5f && movedDistance < 0.04f)
            {
                stuckTimer += Time.deltaTime;
            }
            else
            {
                stuckTimer = Mathf.Max(0f, stuckTimer - (Time.deltaTime * 2.5f));
            }

            if (stuckTimer > 1.3f)
            {
                reverseUntil = Time.time + 0.8f;
                stuckTimer = 0f;
            }

            if (target != null && Vector3.Distance(transform.position, target.position) < 14f)
            {
                ramUntil = Time.time + 0.5f;
            }

            lastPosition = transform.position;
        }

        private void FixedUpdate()
        {
            if (vehicle == null || target == null)
            {
                return;
            }

            if (isDefeated || (CityChaseGame.Instance != null && CityChaseGame.Instance.IsGameOver))
            {
                vehicle.SetInput(0f, 0f, true);
                return;
            }

            if (stunTimer > 0f)
            {
                vehicle.SetInput(0f, 0f, true);
                return;
            }

            Vector3 chasePoint = CalculateChasePoint();
            Vector3 toTarget = chasePoint - transform.position;
            toTarget.y = 0f;

            Vector3 localTarget = transform.InverseTransformPoint(chasePoint);
            float distance = toTarget.magnitude;
            float angleToTarget = Mathf.Atan2(localTarget.x, Mathf.Max(0.1f, localTarget.z)) * Mathf.Rad2Deg;
            float steer = Mathf.Clamp(angleToTarget / 22f, -1f, 1f);
            float catchUpFactor = Mathf.InverseLerp(12f, 90f, distance);
            float throttle = Mathf.Lerp(0.84f, 1f, catchUpFactor);
            bool brake = false;

            ProbeObstacles(out float obstacleDistance, out float avoidSteer, out bool blockingObstacle);
            steer = Mathf.Clamp((steer * 1.2f) + avoidSteer, -1f, 1f);

            if (blockingObstacle)
            {
                float obstacleSlowdown = Mathf.InverseLerp(3.5f, 18f, obstacleDistance);
                throttle *= obstacleSlowdown;
                brake = obstacleDistance < 6f && distance > 8f;
            }

            if (Mathf.Abs(angleToTarget) > 82f && vehicle.Speed > 42f)
            {
                brake = true;
            }

            if (Mathf.Abs(angleToTarget) > 110f && distance < 16f)
            {
                throttle *= 0.42f;
            }

            if (distance < 16f)
            {
                throttle = Mathf.Max(throttle, 0.95f);
                brake = false;
            }

            if (Time.time < ramUntil)
            {
                throttle = 1f;
                brake = false;
            }

            if (Time.time < reverseUntil || (localTarget.z < -6f && Mathf.Abs(angleToTarget) > 120f))
            {
                throttle = -0.45f;
                steer = Mathf.Sign(Mathf.Approximately(localTarget.x, 0f) ? 1f : localTarget.x);
                brake = false;
            }

            vehicle.SetInput(throttle, steer, brake);

            if (distance < 7.5f)
            {
                CityChaseGame.Instance?.DamagePlayer(14f * Time.fixedDeltaTime);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.GetComponent<PlayerCarController>() != null)
            {
                float damage = Mathf.Clamp(collision.relativeVelocity.magnitude * 0.5f, 12f, 26f);
                CityChaseGame.Instance?.DamagePlayer(damage);
            }
        }

        private Vector3 CalculateChasePoint()
        {
            Vector3 predictedPoint = target.position;
            Vector3 targetVelocity = Vector3.zero;

            if (targetBody != null)
            {
                targetVelocity = targetBody.velocity;
                targetVelocity.y = 0f;
            }

            float policeSpeed = vehicle == null ? 0f : vehicle.Speed;
            float speedFactor = Mathf.InverseLerp(0f, 120f, targetVelocity.magnitude);
            float relativeSpeedFactor = Mathf.InverseLerp(0f, 60f, Mathf.Max(0f, policeSpeed - targetVelocity.magnitude));
            float leadTime = Mathf.Lerp(0.24f, 0.95f, speedFactor);
            leadTime += relativeSpeedFactor * 0.18f;
            predictedPoint += targetVelocity * leadTime;
            predictedPoint += target.forward * Mathf.Lerp(2f, 8f, speedFactor);

            if (Vector3.Distance(transform.position, target.position) < 18f)
            {
                predictedPoint -= target.forward * 1.5f;
            }

            predictedPoint.y = transform.position.y;

            return predictedPoint;
        }

        private void ProbeObstacles(out float obstacleDistance, out float avoidSteer, out bool blockingObstacle)
        {
            float speedRatio = vehicle == null ? 0f : Mathf.InverseLerp(0f, 46f, vehicle.Speed);
            float lookDistance = Mathf.Lerp(10f, 24f, speedRatio);
            Vector3 origin = (body != null ? body.worldCenterOfMass : transform.position) + Vector3.up * 0.25f;

            bool centerHit = TryRay(origin + transform.forward * 1.6f, transform.forward, lookDistance, out float centerDistance, out Collider centerCollider);
            bool leftHit = TryRay(origin - transform.right * 0.9f, transform.forward, lookDistance, out float leftDistance, out Collider leftCollider);
            bool rightHit = TryRay(origin + transform.right * 0.9f, transform.forward, lookDistance, out float rightDistance, out Collider rightCollider);

            bool centerBlocks = centerHit && !IsChaseTarget(centerCollider);
            bool leftBlocks = leftHit && !IsChaseTarget(leftCollider);
            bool rightBlocks = rightHit && !IsChaseTarget(rightCollider);

            obstacleDistance = centerBlocks ? centerDistance : lookDistance;
            blockingObstacle = centerBlocks;
            avoidSteer = 0f;

            if (leftBlocks || rightBlocks)
            {
                avoidSteer = leftDistance < rightDistance ? 0.75f : -0.75f;
            }
        }

        private bool TryRay(Vector3 origin, Vector3 direction, float distance, out float hitDistance, out Collider hitCollider)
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
                Collider collider = hits[i].collider;
                if (collider == null || collider.transform.IsChildOf(transform))
                {
                    continue;
                }

                hitDistance = hits[i].distance;
                hitCollider = collider;
                return true;
            }

            hitDistance = distance;
            hitCollider = null;
            return false;
        }

        private bool IsChaseTarget(Collider collider)
        {
            if (collider == null || target == null)
            {
                return false;
            }

            Transform colliderTransform = collider.transform;
            return colliderTransform == target || colliderTransform.IsChildOf(target);
        }
    }
}
