using UnityEngine;

namespace CityChase
{
    [RequireComponent(typeof(Animation))]
    public sealed class PoliceSirenAnimation : MonoBehaviour
    {
        private const string ClipName = "PoliceSirenLoop";

        private Animation animationComponent;
        private Transform redLamp;
        private Transform blueLamp;

        public void Setup(Transform redLampTransform, Transform blueLampTransform)
        {
            redLamp = redLampTransform;
            blueLamp = blueLampTransform;
        }

        private void Awake()
        {
            animationComponent = GetComponent<Animation>();
        }

        private void Start()
        {
            if (redLamp == null || blueLamp == null)
            {
                return;
            }

            BuildAndPlay();
        }

        private void BuildAndPlay()
        {
            AnimationClip clip = new AnimationClip
            {
                legacy = true,
                wrapMode = WrapMode.Loop
            };

            AddLampPulse(clip, redLamp.name, redLamp.localScale, true);
            AddLampPulse(clip, blueLamp.name, blueLamp.localScale, false);

            animationComponent.AddClip(clip, ClipName);
            animationComponent.clip = clip;
            animationComponent.wrapMode = WrapMode.Loop;
            animationComponent.Play(ClipName);
        }

        private static void AddLampPulse(AnimationClip clip, string path, Vector3 baseScale, bool startsBright)
        {
            float dim = 0.82f;
            float bright = 1.28f;

            AnimationCurve multiplierCurve = startsBright
                ? new AnimationCurve(
                    new Keyframe(0f, bright),
                    new Keyframe(0.18f, dim),
                    new Keyframe(0.5f, dim),
                    new Keyframe(0.68f, bright),
                    new Keyframe(1f, bright))
                : new AnimationCurve(
                    new Keyframe(0f, dim),
                    new Keyframe(0.18f, bright),
                    new Keyframe(0.5f, bright),
                    new Keyframe(0.68f, dim),
                    new Keyframe(1f, dim));

            clip.SetCurve(path, typeof(Transform), "m_LocalScale.x", ScaleCurve(baseScale.x, multiplierCurve));
            clip.SetCurve(path, typeof(Transform), "m_LocalScale.y", ScaleCurve(baseScale.y, multiplierCurve));
            clip.SetCurve(path, typeof(Transform), "m_LocalScale.z", ScaleCurve(baseScale.z, multiplierCurve));
        }

        private static AnimationCurve ScaleCurve(float baseValue, AnimationCurve multiplierCurve)
        {
            Keyframe[] sourceKeys = multiplierCurve.keys;
            Keyframe[] keys = new Keyframe[sourceKeys.Length];

            for (int i = 0; i < sourceKeys.Length; i++)
            {
                Keyframe source = sourceKeys[i];
                keys[i] = new Keyframe(source.time, baseValue * source.value, 0f, 0f);
            }

            return new AnimationCurve(keys);
        }
    }
}
