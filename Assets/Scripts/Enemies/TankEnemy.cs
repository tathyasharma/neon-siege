using NeonSiege.Logic;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>Slow and tough. Splits into three chasers when destroyed.</summary>
    public class TankEnemy : Enemy
    {
        const int SplitCount = 3;

        protected override float MoveSpeed => 1.5f;

        protected override void OnSetup()
        {
            ScoreValue = 400;
            contactDamage = 2;
        }

        protected override void Think(Vector2 playerPosition, float dt)
        {
            Step((playerPosition - body.position).normalized, MoveSpeed, dt);
            sprite.transform.Rotate(0f, 0f, 40f * dt);
        }

        protected override void OnDeath()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            for (int i = 0; i < SplitCount; i++)
            {
                float angle = i * Mathf.PI * 2f / SplitCount;
                Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.7f;
                EnemyFactory.Create(EnemyKind.Chaser, Arena.Clamp(body.position + offset, 0.4f), gm.World, speedScale);
            }
        }
    }
}
