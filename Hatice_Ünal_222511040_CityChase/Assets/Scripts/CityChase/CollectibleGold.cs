using UnityEngine;

namespace CityChase
{
    public sealed class CollectibleGold : MonoBehaviour
    {
        private Vector3 startPosition;

        private void Awake()
        {
            startPosition = transform.position;
        }

        private void Update()
        {
            transform.position = startPosition + new Vector3(0f, Mathf.Sin(Time.time * 2.5f) * 0.25f, 0f);
            transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerCarController>() == null)
            {
                return;
            }

            CityChaseGame.Instance?.AddGold(1);
            Destroy(gameObject);
        }
    }
}
