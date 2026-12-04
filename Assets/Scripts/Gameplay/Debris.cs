using System;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>Pooled spark used for hit and death bursts. No physics, just drifts, shrinks and fades.</summary>
    public class Debris : MonoBehaviour
    {
        public Action<Debris> ReturnToPool;

        SpriteRenderer sprite;
        Vector2 velocity;
        Color color;
        float age;
        float lifetime;
        float startSize;

        public static Debris CreateTemplate()
        {
            var go = new GameObject("Debris");
            var d = go.AddComponent<Debris>();
            d.sprite = go.AddComponent<SpriteRenderer>();
            d.sprite.sprite = SpriteFactory.Get(SpriteFactory.Shape.Square);
            d.sprite.sortingOrder = 30;
            return d;
        }

        public void Launch(Vector2 position, Vector2 startVelocity, Color tint, float life, float size)
        {
            transform.position = position;
            transform.rotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(0f, 360f));
            velocity = startVelocity;
            color = tint;
            lifetime = life;
            startSize = size;
            age = 0f;
            Apply(0f);
        }

        void Update()
        {
            age += Time.deltaTime;
            if (age >= lifetime)
            {
                ReturnToPool?.Invoke(this);
                return;
            }

            transform.position += (Vector3)(velocity * Time.deltaTime);
            velocity *= Mathf.Max(0f, 1f - 4f * Time.deltaTime); // drag
            Apply(age / lifetime);
        }

        void Apply(float t)
        {
            float k = 1f - t;
            transform.localScale = Vector3.one * startSize * k;
            sprite.color = new Color(color.r, color.g, color.b, k);
        }
    }
}
