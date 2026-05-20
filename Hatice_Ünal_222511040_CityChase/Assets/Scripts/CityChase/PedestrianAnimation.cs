using UnityEngine;

namespace CityChase
{
    [RequireComponent(typeof(Animator))]
    public sealed class PedestrianAnimation : MonoBehaviour
    {
        private Animator animator;
        private RuntimeAnimatorController controller;
        private Quaternion baseLocalRotation;
        private Vector3 baseLocalPosition;
        private float animationSpeed = 1f;

        public void Setup(float moveSpeed, RuntimeAnimatorController animatorController)
        {
            controller = animatorController;
            float normalizedSpeed = Mathf.InverseLerp(1.5f, 3f, moveSpeed);
            animationSpeed = Mathf.Lerp(0.9f, 1.45f, normalizedSpeed);

            if (animator != null)
            {
                ApplyAnimator();
            }
        }

        private void Awake()
        {
            animator = GetComponent<Animator>();
            baseLocalRotation = transform.localRotation;
            baseLocalPosition = transform.localPosition;
        }

        private void Start()
        {
            ApplyAnimator();
        }

        private void Update()
        {
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                return;
            }

            float cycle = Time.time * (6.2f * animationSpeed);
            transform.localPosition = baseLocalPosition + Vector3.right * (Mathf.Sin(cycle) * 0.04f);
            transform.localRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(cycle * 0.5f) * 4.5f);
        }

        private void ApplyAnimator()
        {
            if (animator == null)
            {
                return;
            }

            animator.applyRootMotion = false;
            animator.speed = animationSpeed;

            if (controller == null)
            {
                return;
            }

            animator.runtimeAnimatorController = controller;
            animator.Update(0f);
        }
    }
}
