using System.Collections.Generic;
using NeonSiege.Logic;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Base class for all enemies. Handles health, hit flash, contact damage, separation and death.
    /// Subclasses only decide how to move (and shoot) by overriding Think.
    /// </summary>
    public abstract class Enemy : MonoBehaviour
    {
        /// <summary>Live enemies. Used for wave clear checks and separation steering.</summary>
        public static readonly List<Enemy> Active = new List<Enemy>();

        public EnemyKind Kind { get; private set; }
        public int ScoreValue { get; protected set; } = 100;
        public float Radius { get; private set; }
        public Color BaseColor { get; private set; }

        protected Rigidbody2D body;
        protected Health health;
        protected SpriteRenderer sprite;
        protected float speedScale = 1f;
        protected int contactDamage = 1;

        float flashUntil;

        protected abstract float MoveSpeed { get; }

        public void Setup(EnemyKind kind, SpriteRenderer spriteRenderer, Rigidbody2D rb, float radius, int maxHealth, float waveSpeedScale)
        {
            Kind = kind;
            sprite = spriteRenderer;
            body = rb;
            Radius = radius;
            BaseColor = spriteRenderer.color;
            speedScale = waveSpeedScale;

            health = gameObject.AddComponent<Health>();
            health.Init(maxHealth, Team.Enemy);
            health.Damaged += _ => flashUntil = Time.time + 0.06f;
            health.Died += Die;

            OnSetup();
        }

        protected virtual void OnSetup() { }

        void OnEnable() => Active.Add(this);
        void OnDisable() => Active.Remove(this);

        void Update()
        {
            if (sprite != null)
                sprite.color = Time.time < flashUntil ? Color.white : BaseColor;
        }

        void FixedUpdate()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying || body == null) return;

            Vector2 target = gm.Player != null && gm.Player.isActiveAndEnabled
                ? (Vector2)gm.Player.transform.position
                : body.position;

            Think(target, Time.fixedDeltaTime);
        }

        /// <summary>Per physics step behaviour. Call Step to actually move.</summary>
        protected abstract void Think(Vector2 playerPosition, float dt);

        protected void Step(Vector2 desiredDirection, float speed, float dt)
        {
            Vector2 dir = desiredDirection + Separation() * 1.2f;
            if (dir.sqrMagnitude > 1f) dir.Normalize();
            body.MovePosition(Arena.Clamp(body.position + dir * speed * speedScale * dt, Radius));
        }

        /// <summary>
        /// Push away from nearby enemies so groups spread out instead of stacking into one blob.
        /// O(n^2) overall, fine for the few dozen enemies a wave has.
        /// </summary>
        Vector2 Separation()
        {
            Vector2 push = Vector2.zero;
            Vector2 me = body.position;
            for (int i = 0; i < Active.Count; i++)
            {
                var other = Active[i];
                if (other == this || other.body == null) continue;
                Vector2 delta = me - other.body.position;
                float minDist = Radius + other.Radius + 0.15f;
                float sq = delta.sqrMagnitude;
                if (sq > minDist * minDist || sq < 0.0001f) continue;
                float dist = Mathf.Sqrt(sq);
                push += delta / dist * (1f - dist / minDist);
            }
            return push;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            var player = other.GetComponentInParent<Player>();
            if (player == null) return;
            player.Health.TakeDamage(contactDamage);
        }

        protected virtual void OnDeath() { }

        void Die()
        {
            OnDeath();
            var gm = GameManager.Instance;
            if (gm != null) gm.OnEnemyKilled(this);
            Destroy(gameObject);
        }
    }
}
