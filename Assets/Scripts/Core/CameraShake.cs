using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Trauma based screen shake: events add "trauma" (0..1), shake strength is trauma squared
    /// so small hits feel subtle and big hits feel heavy. Perlin noise keeps the motion smooth.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        public float maxOffset = 0.45f;
        public float maxAngle = 3f;
        public float decayPerSecond = 1.6f;

        float trauma;
        Vector3 basePosition;
        float seed;

        void Awake()
        {
            basePosition = transform.localPosition;
            seed = Random.value * 100f;
        }

        public void AddTrauma(float amount)
        {
            trauma = Mathf.Clamp01(trauma + amount);
        }

        public void Clear()
        {
            trauma = 0f;
            transform.localPosition = basePosition;
            transform.localRotation = Quaternion.identity;
        }

        void LateUpdate()
        {
            if (trauma <= 0f) return;

            float shake = trauma * trauma;
            float t = Time.unscaledTime * 25f;
            float x = (Mathf.PerlinNoise(seed, t) * 2f - 1f) * maxOffset * shake;
            float y = (Mathf.PerlinNoise(seed + 1f, t) * 2f - 1f) * maxOffset * shake;
            float angle = (Mathf.PerlinNoise(seed + 2f, t) * 2f - 1f) * maxAngle * shake;

            transform.localPosition = basePosition + new Vector3(x, y, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);

            trauma = Mathf.Max(0f, trauma - decayPerSecond * Time.unscaledDeltaTime);
            if (trauma <= 0f) Clear();
        }
    }
}
