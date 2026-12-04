using System;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>Pooled projectile used by both the player and shooter enemies.</summary>
    public class Bullet : MonoBehaviour
    {
        public Action<Bullet> ReturnToPool;

        Rigidbody2D body;
        SpriteRenderer sprite;
        Vector2 velocity;
        float despawnAt;
        int damage;
        Team team;
        bool live;

        public static Bullet CreateTemplate()
        {
            var go = new GameObject("Bullet");
            var bullet = go.AddComponent<Bullet>();
            bullet.sprite = Visuals.AddSprite(go, SpriteFactory.Shape.Circle, Color.white, 0.28f, 20, true);
            bullet.body = Visuals.AddTriggerBody(go, 0.14f, true);
            return bullet;
        }

        public void Fire(Vector2 position, Vector2 direction, float speed, int damageAmount, Team owner, Color color, float lifetime)
        {
            transform.position = position;
            body.position = position;
            velocity = direction.normalized * speed;
            damage = damageAmount;
            team = owner;
            despawnAt = Time.time + lifetime;
            live = true;

            sprite.color = color;
            // Stretch along travel direction so fast bullets read as streaks.
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
            sprite.transform.localScale = new Vector3(0.42f, 0.24f, 1f);
        }

        void FixedUpdate()
        {
            if (!live) return;
            if (Time.time >= despawnAt || !Arena.Contains(body.position, 0.5f))
            {
                Despawn();
                return;
            }
            body.MovePosition(body.position + velocity * Time.fixedDeltaTime);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!live) return;

            var target = other.GetComponentInParent<Health>();
            if (target == null || target.Team == team || target.IsDead) return;

            target.TakeDamage(damage);
            if (GameManager.Instance != null)
                GameManager.Instance.SpawnBurst(body.position, sprite.color, 3, 3f);
            Despawn();
        }

        public void Despawn()
        {
            if (!live) return;
            live = false;
            ReturnToPool?.Invoke(this);
        }
    }
}
