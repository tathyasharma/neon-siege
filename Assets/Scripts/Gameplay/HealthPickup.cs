using UnityEngine;

namespace NeonSiege
{
    /// <summary>Occasional enemy drop that restores one health. Blinks before expiring.</summary>
    public class HealthPickup : MonoBehaviour
    {
        const float Lifetime = 8f;
        float expireAt;
        SpriteRenderer sprite;

        public static HealthPickup Spawn(Transform parent, Vector2 position)
        {
            var go = new GameObject("HealthPickup");
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var p = go.AddComponent<HealthPickup>();
            p.sprite = Visuals.AddSprite(go, SpriteFactory.Shape.Ring, Palette.Pickup, 0.6f, 8, true);
            Visuals.AddTriggerBody(go, 0.35f, false);
            p.expireAt = Time.time + Lifetime;
            return p;
        }

        void Update()
        {
            float left = expireAt - Time.time;
            if (left <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            float pulse = 1f + Mathf.Sin(Time.time * 6f) * 0.12f;
            transform.localScale = Vector3.one * pulse;
            sprite.enabled = left > 2f || Mathf.Repeat(Time.time * 8f, 1f) > 0.4f;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<Player>();
            if (player == null || player.Health.IsDead) return;

            player.Health.Heal(1);
            GameManager.Instance.SpawnBurst(transform.position, Palette.Pickup, 10, 5f);
            Destroy(gameObject);
        }
    }
}
