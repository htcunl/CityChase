using UnityEngine;

namespace CityChase
{
    [RequireComponent(typeof(Collider))]
    public sealed class VehicleImpactEffects : MonoBehaviour
    {
        private static ParticleSystem template;

        [SerializeField] private float minImpactSpeed = 9f;
        [SerializeField] private float cooldown = 0.18f;

        private float nextEffectTime;

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.contactCount == 0 || Time.time < nextEffectTime)
            {
                return;
            }

            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < minImpactSpeed)
            {
                return;
            }

            ContactPoint contact = collision.GetContact(0);
            SpawnEffect(contact.point + (contact.normal * 0.04f), Quaternion.LookRotation(contact.normal), impactSpeed);
            nextEffectTime = Time.time + cooldown;
        }

        public static void SpawnEffect(Vector3 position, Quaternion rotation, float impactSpeed)
        {
            ParticleSystem source = GetTemplate();
            ParticleSystem effect = Instantiate(source, position, rotation);
            effect.gameObject.SetActive(true);

            float intensity = Mathf.InverseLerp(8f, 32f, impactSpeed);
            var main = effect.main;
            main.startSpeed = new ParticleSystem.MinMaxCurve(Mathf.Lerp(3f, 8f, intensity), Mathf.Lerp(7f, 16f, intensity));
            main.startSize = new ParticleSystem.MinMaxCurve(Mathf.Lerp(0.08f, 0.14f, intensity), Mathf.Lerp(0.18f, 0.32f, intensity));
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, Mathf.Lerp(0.3f, 0.55f, intensity));

            effect.Emit(Mathf.RoundToInt(Mathf.Lerp(10f, 28f, intensity)));
            effect.Play();

            Destroy(effect.gameObject, 2f);
        }

        private static ParticleSystem GetTemplate()
        {
            if (template != null)
            {
                return template;
            }

            GameObject root = new GameObject("Crash Impact Template");
            root.SetActive(false);
            root.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(root);

            ParticleSystem particleSystem = root.AddComponent<ParticleSystem>();
            var main = particleSystem.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.55f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 0.9f;
            main.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.82f, 0.35f, 0.95f),
                new Color(0.35f, 0.35f, 0.35f, 0.85f));

            var emission = particleSystem.emission;
            emission.enabled = false;

            var shape = particleSystem.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 20f;
            shape.radius = 0.06f;

            var colorOverLifetime = particleSystem.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(1f, 0.88f, 0.42f), 0f),
                    new GradientColorKey(new Color(0.48f, 0.48f, 0.48f), 0.65f),
                    new GradientColorKey(new Color(0.12f, 0.12f, 0.12f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0.95f, 0f),
                    new GradientAlphaKey(0.7f, 0.4f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = gradient;

            var sizeOverLifetime = particleSystem.sizeOverLifetime;
            sizeOverLifetime.enabled = true;
            sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(
                1f,
                new AnimationCurve(
                    new Keyframe(0f, 0.8f),
                    new Keyframe(0.45f, 1f),
                    new Keyframe(1f, 0.15f)));

            ParticleSystemRenderer renderer = particleSystem.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.material = new Material(Shader.Find("Particles/Standard Unlit"));

            template = particleSystem;
            return template;
        }
    }
}
