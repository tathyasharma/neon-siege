using UnityEngine;

namespace NeonSiege
{
    /// <summary>Keeps a medium distance, strafes around the player and fires a 3 bullet spread.</summary>
    public class ShooterEnemy : Enemy
    {
        const float PreferredMin = 5f;
        const float PreferredMax = 8f;
        const float FireInterval = 2.2f;
        const float BulletSpeed = 7.5f;
        const float SpreadDegrees = 14f;

        float nextFireTime;
        float strafeSign;

        protected override float MoveSpeed => 2.4f;

        protected override void OnSetup()
        {
            ScoreValue = 200;
            nextFireTime = Time.time + Random.Range(1.2f, 2.2f);
            strafeSign = Random.value < 0.5f ? -1f : 1f;
        }

        protected override void Think(Vector2 playerPosition, float dt)
        {
            Vector2 toPlayer = playerPosition - body.position;
            float distance = toPlayer.magnitude;
            Vector2 dir = distance > 0.001f ? toPlayer / distance : Vector2.right;
            Vector2 side = new Vector2(-dir.y, dir.x) * strafeSign;

            Vector2 move;
            if (distance > PreferredMax) move = dir;
            else if (distance < PreferredMin) move = -dir;
            else move = side * 0.8f;

            Step(move, MoveSpeed, dt);
            sprite.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + 45f);

            if (Time.time >= nextFireTime && distance < 12f)
            {
                nextFireTime = Time.time + FireInterval;
                if (Random.value < 0.3f) strafeSign = -strafeSign;
                var gm = GameManager.Instance;
                for (int i = -1; i <= 1; i++)
                {
                    Vector2 shot = Quaternion.Euler(0f, 0f, i * SpreadDegrees) * dir;
                    gm.SpawnBullet(body.position + dir * (Radius + 0.2f), shot, BulletSpeed, 1, Team.Enemy, Palette.EnemyBullet, 3f);
                }
            }
        }
    }
}
