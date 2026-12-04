using NeonSiege.Logic;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>One place that knows how each enemy type looks and how tough it is.</summary>
    public static class EnemyFactory
    {
        public static Enemy Create(EnemyKind kind, Vector2 position, Transform parent, float speedScale)
        {
            var go = new GameObject(kind.ToString());
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            Enemy enemy;
            SpriteRenderer sr;
            float radius;
            int hp;

            switch (kind)
            {
                case EnemyKind.Dasher:
                    enemy = go.AddComponent<DasherEnemy>();
                    sr = Visuals.AddSprite(go, SpriteFactory.Shape.Triangle, Palette.Dasher, 0.85f, 5, true);
                    radius = 0.35f;
                    hp = 3;
                    break;
                case EnemyKind.Shooter:
                    enemy = go.AddComponent<ShooterEnemy>();
                    sr = Visuals.AddSprite(go, SpriteFactory.Shape.Square, Palette.Shooter, 0.8f, 5, true);
                    radius = 0.4f;
                    hp = 4;
                    break;
                case EnemyKind.Tank:
                    enemy = go.AddComponent<TankEnemy>();
                    sr = Visuals.AddSprite(go, SpriteFactory.Shape.Ring, Palette.Tank, 1.6f, 5, true);
                    radius = 0.75f;
                    hp = 14;
                    break;
                default:
                    enemy = go.AddComponent<ChaserEnemy>();
                    sr = Visuals.AddSprite(go, SpriteFactory.Shape.Circle, Palette.Chaser, 0.7f, 5, true);
                    radius = 0.32f;
                    hp = 2;
                    break;
            }

            var rb = Visuals.AddTriggerBody(go, radius, false);
            enemy.Setup(kind, sr, rb, radius, hp, speedScale);
            return enemy;
        }
    }
}
