using UnityEngine;

namespace NeonSiege
{
    /// <summary>Playfield bounds plus the code that draws the border and floor grid.</summary>
    public static class Arena
    {
        public static readonly Vector2 HalfSize = new Vector2(13f, 7.2f);

        public static Vector2 Clamp(Vector2 point, float radius)
        {
            return new Vector2(
                Mathf.Clamp(point.x, -HalfSize.x + radius, HalfSize.x - radius),
                Mathf.Clamp(point.y, -HalfSize.y + radius, HalfSize.y - radius));
        }

        public static bool Contains(Vector2 point, float margin)
        {
            return Mathf.Abs(point.x) <= HalfSize.x + margin && Mathf.Abs(point.y) <= HalfSize.y + margin;
        }

        /// <summary>Random point just inside one of the four walls.</summary>
        public static Vector2 RandomEdgePoint(float inset)
        {
            float w = HalfSize.x - inset;
            float h = HalfSize.y - inset;
            switch (Random.Range(0, 4))
            {
                case 0: return new Vector2(Random.Range(-w, w), h);
                case 1: return new Vector2(Random.Range(-w, w), -h);
                case 2: return new Vector2(-w, Random.Range(-h, h));
                default: return new Vector2(w, Random.Range(-h, h));
            }
        }

        public static Transform Build(Transform parent)
        {
            var root = new GameObject("Arena").transform;
            root.SetParent(parent, false);

            var sprite = SpriteFactory.Get(SpriteFactory.Shape.Square);
            var gridColor = new Color(0.25f, 0.2f, 0.55f, 0.18f);
            var wallColor = new Color(0.45f, 0.9f, 1f, 0.9f);

            // Floor grid
            for (float x = -HalfSize.x; x <= HalfSize.x + 0.01f; x += 1f)
                Bar(root, sprite, new Vector2(x, 0f), new Vector2(0.03f, HalfSize.y * 2f), gridColor, -10);
            for (float y = -HalfSize.y; y <= HalfSize.y + 0.01f; y += 1f)
                Bar(root, sprite, new Vector2(0f, y), new Vector2(HalfSize.x * 2f, 0.03f), gridColor, -10);

            // Walls (a wide faint bar under a thin bright one reads as a glow)
            float t = 0.12f;
            Vector2[] centers =
            {
                new Vector2(0f, HalfSize.y), new Vector2(0f, -HalfSize.y),
                new Vector2(-HalfSize.x, 0f), new Vector2(HalfSize.x, 0f)
            };
            Vector2[] sizes =
            {
                new Vector2(HalfSize.x * 2f + t, t), new Vector2(HalfSize.x * 2f + t, t),
                new Vector2(t, HalfSize.y * 2f + t), new Vector2(t, HalfSize.y * 2f + t)
            };
            for (int i = 0; i < 4; i++)
            {
                Vector2 glowSize = sizes[i] + new Vector2(sizes[i].x > sizes[i].y ? 0f : 0.35f, sizes[i].x > sizes[i].y ? 0.35f : 0f);
                Bar(root, sprite, centers[i], glowSize, new Color(wallColor.r, wallColor.g, wallColor.b, 0.15f), -6);
                Bar(root, sprite, centers[i], sizes[i], wallColor, -5);
            }

            return root;
        }

        static void Bar(Transform parent, Sprite sprite, Vector2 center, Vector2 size, Color color, int order)
        {
            var go = new GameObject("Bar");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            // Square sprite covers 0.9 of its 1 unit quad, so scale up slightly to hit exact size.
            go.transform.localScale = new Vector3(size.x / 0.9f, size.y / 0.9f, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = order;
        }
    }
}
