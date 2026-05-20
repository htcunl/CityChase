using UnityEngine;

namespace CityChase
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Projectile : MonoBehaviour
    {
        private Rigidbody body;
        private Collider ownCollider;
        private Vector3 velocity;
        private Vector3 lastPosition;
        private float lifeRemaining = 3.5f;
        private bool resolved;

        public void Launch(Vector3 velocity, Collider[] ignoredColliders)
        {
            body = GetComponent<Rigidbody>();
            this.velocity = velocity;
            body.isKinematic = true;
            body.useGravity = false;
            ownCollider = GetComponent<Collider>();
            if (ownCollider != null)
            {
                ownCollider.isTrigger = true;
            }

            lastPosition = transform.position;

            for (int i = 0; i < ignoredColliders.Length; i++)
            {
                if (ignoredColliders[i] != null && ownCollider != null)
                {
                    Physics.IgnoreCollision(ownCollider, ignoredColliders[i], true);
                }
            }
        }

        private void Update()
        {
            if (resolved)
            {
                return;
            }

            float stepDistance = velocity.magnitude * Time.deltaTime;
            if (stepDistance <= 0.001f)
            {
                return;
            }

            Vector3 direction = velocity.normalized;
            if (TryTraceHit(direction, stepDistance, out Collider hitCollider, out Vector3 hitPoint))
            {
                transform.position = hitPoint;
                ResolveHit(hitCollider);
                return;
            }

            transform.position += velocity * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            lastPosition = transform.position;
            lifeRemaining -= Time.deltaTime;

            if (lifeRemaining <= 0f)
            {
                Destroy(gameObject);
            }
        }

        private bool TryTraceHit(Vector3 direction, float stepDistance, out Collider hitCollider, out Vector3 hitPoint)
        {
            RaycastHit[] hits = Physics.SphereCastAll(
                lastPosition,
                0.22f,
                direction,
                stepDistance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            float closestDistance = float.MaxValue;
            hitCollider = null;
            hitPoint = transform.position + (direction * stepDistance);

            for (int i = 0; i < hits.Length; i++)
            {
                Collider candidate = hits[i].collider;
                if (candidate == null || candidate == ownCollider || candidate.GetComponentInParent<PlayerCarController>() != null)
                {
                    continue;
                }

                if (hits[i].distance < closestDistance)
                {
                    closestDistance = hits[i].distance;
                    hitCollider = candidate;
                    hitPoint = hits[i].point;
                }
            }

            return hitCollider != null;
        }

        private void OnCollisionEnter(Collision collision)
        {
            ResolveHit(collision.collider);
        }

        private void OnTriggerEnter(Collider other)
        {
            ResolveHit(other);
        }

        private void ResolveHit(Collider other)
        {
            if (resolved || other == null || other.GetComponentInParent<PlayerCarController>() != null)
            {
                return;
            }

            resolved = true;

            PoliceCarAI police = other.GetComponentInParent<PoliceCarAI>();
            if (police != null)
            {
                VehicleImpactEffects.SpawnEffect(transform.position, Quaternion.LookRotation(-transform.forward), 14f);
                police.TakeHit();
                Destroy(gameObject);
                return;
            }

            TrafficCarAI traffic = other.GetComponentInParent<TrafficCarAI>();
            if (traffic != null)
            {
                VehicleImpactEffects.SpawnEffect(transform.position, Quaternion.LookRotation(-transform.forward), 11f);
                traffic.DisableForSeconds(3f);
                CityChaseGame.Instance?.AddScore(10);
                Destroy(gameObject);
                return;
            }

            if (other.GetComponentInParent<CollectibleGold>() != null)
            {
                return;
            }

            Destroy(gameObject);
        }
    }
}
