using UnityEngine;

namespace CityChase
{
    public sealed class PlayerCarController : MonoBehaviour
    {
        private ArcadeVehicle vehicle;
        private Transform firePoint;
        private float nextFireTime;
        private PoliceCarAI cachedPolice;

        public void Setup(ArcadeVehicle vehicleController)
        {
            vehicle = vehicleController;
        }

        private void Awake()
        {
            firePoint = new GameObject("FirePoint").transform;
            firePoint.SetParent(transform);
            firePoint.localPosition = new Vector3(0f, 0.6f, 2.4f);
            firePoint.localRotation = Quaternion.identity;
        }

        private void Update()
        {
            if (vehicle == null)
            {
                return;
            }

            if (CityChaseGame.Instance != null && CityChaseGame.Instance.IsGameOver)
            {
                vehicle.SetInput(0f, 0f, true);
                return;
            }

            float throttle = 0f;
            if (Input.GetKey(KeyCode.UpArrow))
            {
                throttle += 1f;
            }

            if (Input.GetKey(KeyCode.DownArrow))
            {
                throttle -= 1f;
            }

            float steer = 0f;
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                steer -= 1f;
            }

            if (Input.GetKey(KeyCode.RightArrow))
            {
                steer += 1f;
            }

            bool brake = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            vehicle.SetInput(throttle, steer, brake);

            if ((Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.RightControl)) && Time.time >= nextFireTime)
            {
                Fire();
            }
        }

        private void Fire()
        {
            nextFireTime = Time.time + 0.18f;

            Vector3 launchDirection = GetAimDirection();

            GameObject projectileGo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            projectileGo.name = "Projectile";
            projectileGo.transform.position = firePoint.position;
            projectileGo.transform.localScale = Vector3.one * 0.45f;
            projectileGo.transform.rotation = Quaternion.LookRotation(launchDirection, Vector3.up);

            Renderer renderer = projectileGo.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = new Color(1f, 0.75f, 0.15f);
            }

            Rigidbody body = projectileGo.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.isKinematic = true;

            Projectile projectile = projectileGo.AddComponent<Projectile>();
            projectile.Launch(
                (launchDirection * 118f) + (vehicle.Body.velocity * 0.35f),
                GetComponentsInChildren<Collider>());
        }

        private Vector3 GetAimDirection()
        {
            if (cachedPolice == null)
            {
                cachedPolice = FindAnyObjectByType<PoliceCarAI>();
            }

            Vector3 forwardDirection = transform.forward;
            if (cachedPolice == null)
            {
                return forwardDirection;
            }

            Vector3 aimPoint = cachedPolice.transform.position + Vector3.up * 0.7f;
            Rigidbody policeBody = cachedPolice.GetComponent<Rigidbody>();
            if (policeBody != null)
            {
                aimPoint += policeBody.velocity * 0.12f;
            }

            Vector3 toPolice = aimPoint - firePoint.position;
            float distance = toPolice.magnitude;
            if (distance < 2f || distance > 140f)
            {
                return forwardDirection;
            }

            Vector3 directionToPolice = toPolice / distance;
            float angle = Vector3.Angle(forwardDirection, directionToPolice);
            if (angle > 22f)
            {
                return forwardDirection;
            }

            return directionToPolice;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.relativeVelocity.magnitude > 12f)
            {
                CityChaseGame.Instance?.DamagePlayer(6f);
            }
        }
    }
}
