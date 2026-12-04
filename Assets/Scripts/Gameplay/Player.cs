using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Twin stick controller: WASD to move, mouse to aim, hold click to fire, Space to dash.
    /// Dashing gives brief invulnerability, so it is both movement and a defensive tool.
    /// </summary>
    public class Player : MonoBehaviour
    {
        public const int MaxHealth = 5;
        public const float Radius = 0.35f;
        const float MoveSpeed = 7.5f;
        const float FireInterval = 0.11f;
        const float BulletSpeed = 21f;
        const float SpreadDegrees = 2.5f;
        const float DashSpeed = 24f;
        const float DashDuration = 0.14f;
        const float DashCooldown = 0.9f;
        const float HitGrace = 1.1f;

        public Health Health { get; private set; }

        /// <summary>0 right after dashing, 1 when the dash is ready again.</summary>
        public float DashReady01 => Mathf.Clamp01(1f - (nextDashTime - Time.time) / DashCooldown);

        Rigidbody2D body;
        Transform ship;
        SpriteRenderer shipSprite;
        Vector2 aim = Vector2.right;
        Vector2 dashDirection;
        float nextFireTime;
        float nextDashTime;
        float dashEndTime;

        bool IsDashing => Time.time < dashEndTime;

        public static Player Create(Transform parent)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(parent, false);
            var p = go.AddComponent<Player>();
            p.shipSprite = Visuals.AddSprite(go, SpriteFactory.Shape.Triangle, Palette.Player, 0.9f, 10, true);
            p.ship = p.shipSprite.transform;
            p.body = Visuals.AddTriggerBody(go, Radius, false);
            p.Health = go.AddComponent<Health>();
            p.Health.Damaged += p.OnDamaged;
            p.Health.Died += p.OnDied;
            return p;
        }

        public void ResetForRun()
        {
            Health.Init(MaxHealth, Team.Player);
            transform.position = Vector3.zero;
            body.position = Vector2.zero;
            aim = Vector2.right;
            nextFireTime = 0f;
            nextDashTime = 0f;
            dashEndTime = 0f;
            shipSprite.enabled = true;
            gameObject.SetActive(true);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;

            UpdateAim();

            if (InputReader.DashPressed && Time.time >= nextDashTime)
                StartDash();

            if (InputReader.FireHeld && Time.time >= nextFireTime && !IsDashing)
                Fire(gm);

            // Blink while invulnerable after a hit (not during dash, that has its own look).
            bool blinking = Health.IsInvulnerable && !IsDashing;
            shipSprite.enabled = !blinking || Mathf.Repeat(Time.time * 14f, 1f) > 0.5f;
            shipSprite.color = IsDashing ? Color.white : Palette.Player;
        }

        void FixedUpdate()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;

            Vector2 velocity = IsDashing ? dashDirection * DashSpeed : InputReader.Move * MoveSpeed;
            body.MovePosition(Arena.Clamp(body.position + velocity * Time.fixedDeltaTime, Radius));
        }

        void UpdateAim()
        {
            var cam = Camera.main;
            if (cam == null) return;

            Vector3 screen = InputReader.PointerScreenPosition;
            screen.z = -cam.transform.position.z;
            Vector2 world = cam.ScreenToWorldPoint(screen);
            Vector2 dir = world - (Vector2)transform.position;
            if (dir.sqrMagnitude > 0.01f) aim = dir.normalized;

            ship.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);
        }

        void StartDash()
        {
            Vector2 move = InputReader.Move;
            dashDirection = move.sqrMagnitude > 0.01f ? move.normalized : aim;
            dashEndTime = Time.time + DashDuration;
            nextDashTime = Time.time + DashCooldown;
            Health.InvulnerableUntil = Mathf.Max(Health.InvulnerableUntil, dashEndTime + 0.05f);
            GameManager.Instance.SpawnBurst(transform.position, Palette.Player, 6, 4f);
        }

        void Fire(GameManager gm)
        {
            nextFireTime = Time.time + FireInterval;
            float angle = Random.Range(-SpreadDegrees, SpreadDegrees);
            Vector2 dir = Quaternion.Euler(0f, 0f, angle) * aim;
            gm.SpawnBullet((Vector2)transform.position + aim * 0.55f, dir, BulletSpeed, 1, Team.Player, Palette.PlayerBullet, 1.2f);
            gm.Shake(0.03f);
        }

        void OnDamaged(int amount)
        {
            Health.InvulnerableUntil = Time.time + HitGrace;
            GameManager.Instance.OnPlayerHit(transform.position);
        }

        void OnDied()
        {
            GameManager.Instance.SpawnBurst(transform.position, Palette.Player, 40, 9f);
            gameObject.SetActive(false);
            GameManager.Instance.EndRun();
        }
    }
}
