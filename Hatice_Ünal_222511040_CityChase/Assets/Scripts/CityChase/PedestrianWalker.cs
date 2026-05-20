using UnityEngine;
namespace CityChase
{
    public sealed class PedestrianWalker : MonoBehaviour
    {
        private Vector3[] path;
        private int currentIndex;
        private float speed = 2f;

        public void Setup(Vector3[] route, int startIndex, float moveSpeed)
        {
            path = route;
            currentIndex = route.Length == 0 ? 0 : startIndex % route.Length;
            speed = moveSpeed;
        }

        private void Update()
        {
            if (path == null || path.Length == 0)
            {
                return;
            }

            Vector3 target = path[currentIndex];
            target.y = transform.position.y;

            Vector3 nextPosition = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            Vector3 direction = nextPosition - transform.position;
            if (direction.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction.normalized, Vector3.up),
                    6f * Time.deltaTime);
            }

            transform.position = nextPosition;

            if (Vector3.Distance(transform.position, target) < 0.15f)
            {
                currentIndex = (currentIndex + 1) % path.Length;
            }
        }
    }
}
