using UnityEngine;

namespace NeonSiege
{
    /// <summary>Helpers for building entities in code: sprite plus soft glow plus trigger physics body.</summary>
    public static class Visuals
    {
        public static SpriteRenderer AddSprite(GameObject go, SpriteFactory.Shape shape, Color color, float size, int order, bool glow)
        {
            var body = new GameObject("Body");
            body.transform.SetParent(go.transform, false);
            body.transform.localScale = Vector3.one * size;
            var sr = body.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Get(shape);
            sr.color = color;
            sr.sortingOrder = order;

            if (glow)
            {
                var g = new GameObject("Glow");
                g.transform.SetParent(go.transform, false);
                g.transform.localScale = Vector3.one * size * 2.6f;
                var gsr = g.AddComponent<SpriteRenderer>();
                gsr.sprite = SpriteFactory.Get(SpriteFactory.Shape.Glow);
                gsr.color = new Color(color.r, color.g, color.b, 0.35f);
                gsr.sortingOrder = order - 1;
            }

            return sr;
        }

        /// <summary>
        /// Dynamic body with zero gravity and a trigger collider. Dynamic (not kinematic) so trigger
        /// callbacks fire between any pair of entities without extra physics settings.
        /// </summary>
        public static Rigidbody2D AddTriggerBody(GameObject go, float radius, bool continuous)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep; // keep trigger stay events firing while idle
            rb.collisionDetectionMode = continuous ? CollisionDetectionMode2D.Continuous : CollisionDetectionMode2D.Discrete;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = radius;
            return rb;
        }
    }
}
