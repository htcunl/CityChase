using UnityEngine;

namespace CityChase
{
    public sealed class WorldBillboard : MonoBehaviour
    {
        [SerializeField] private float bobHeight = 0.22f;
        [SerializeField] private float bobSpeed = 2.6f;

        private Vector3 baseLocalPosition;

        private void Awake()
        {
            baseLocalPosition = transform.localPosition;
        }

        private void LateUpdate()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            transform.localPosition = baseLocalPosition + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
            Vector3 directionToCamera = camera.transform.position - transform.position;
            directionToCamera.y = 0f;
            if (directionToCamera.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(directionToCamera.normalized, Vector3.up);
            }
        }
    }
}
