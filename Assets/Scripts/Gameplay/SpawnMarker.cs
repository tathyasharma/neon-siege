using System;
using NeonSiege.Logic;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Telegraph shown before an enemy appears, so nothing spawns on top of the player unannounced.
    /// </summary>
    public class SpawnMarker : MonoBehaviour
    {
        public const float Delay = 0.75f;
        public static int Count { get; private set; }

        EnemyKind kind;
        float speedScale;
        float spawnAt;
        SpriteRenderer ring;
        Color color;

        public static SpawnMarker Create(EnemyKind kind, Vector2 position, Transform parent, float speedScale)
        {
            var go = new GameObject("SpawnMarker_" + kind);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var m = go.AddComponent<SpawnMarker>();
            m.kind = kind;
            m.speedScale = speedScale;
            m.spawnAt = Time.time + Delay;
            m.color = ColorFor(kind);
            m.ring = Visuals.AddSprite(go, SpriteFactory.Shape.Ring, m.color, 1.2f, 2, false);
            return m;
        }

        public static Color ColorFor(EnemyKind kind)
        {
            switch (kind)
            {
                case EnemyKind.Dasher: return Palette.Dasher;
                case EnemyKind.Shooter: return Palette.Shooter;
                case EnemyKind.Tank: return Palette.Tank;
                default: return Palette.Chaser;
            }
        }

        void OnEnable() => Count++;
        void OnDisable() => Count = Math.Max(0, Count - 1);

        public static void ResetCount() => Count = 0;

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying) return;

            float t = 1f - Mathf.Clamp01((spawnAt - Time.time) / Delay);
            // Ring shrinks inward while fading in, then the enemy pops out of the center.
            ring.transform.localScale = Vector3.one * Mathf.Lerp(1.8f, 0.6f, t);
            ring.color = new Color(color.r, color.g, color.b, Mathf.Lerp(0.15f, 0.9f, t));

            if (Time.time >= spawnAt)
            {
                EnemyFactory.Create(kind, transform.position, gm.World, speedScale);
                gm.SpawnBurst(transform.position, color, 8, 4f);
                Destroy(gameObject);
            }
        }
    }
}
