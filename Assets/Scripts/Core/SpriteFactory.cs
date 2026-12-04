using System.Collections.Generic;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Generates simple anti-aliased shapes at runtime so the project needs no art assets.
    /// Every sprite is 1 world unit wide (64 px at 64 pixels per unit) and cached after first use.
    /// </summary>
    public static class SpriteFactory
    {
        public enum Shape
        {
            Circle,
            Ring,
            Square,
            Triangle,
            Glow
        }

        const int Size = 64;
        static readonly Dictionary<Shape, Sprite> Cache = new Dictionary<Shape, Sprite>();

        public static Sprite Get(Shape shape)
        {
            if (Cache.TryGetValue(shape, out var cached) && cached != null) return cached;

            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "Generated_" + shape
            };

            var pixels = new Color32[Size * Size];
            float pixel = 2f / Size; // width of one pixel in [-1, 1] space

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float u = (x + 0.5f) / Size * 2f - 1f;
                    float v = (y + 0.5f) / Size * 2f - 1f;
                    float alpha = Coverage(shape, u, v, pixel);
                    pixels[y * Size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(alpha) * 255f));
                }
            }

            tex.SetPixels32(pixels);
            tex.Apply(false, true);

            var sprite = Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size);
            sprite.name = tex.name;
            Cache[shape] = sprite;
            return sprite;
        }

        /// <summary>Signed distance style coverage: 1 inside, 0 outside, smooth across one pixel.</summary>
        static float Coverage(Shape shape, float u, float v, float pixel)
        {
            switch (shape)
            {
                case Shape.Circle:
                {
                    float d = Mathf.Sqrt(u * u + v * v);
                    return Edge(0.95f - d, pixel);
                }
                case Shape.Ring:
                {
                    float d = Mathf.Sqrt(u * u + v * v);
                    return Edge(0.95f - d, pixel) * Edge(d - 0.75f, pixel);
                }
                case Shape.Square:
                {
                    float d = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v));
                    return Edge(0.9f - d, pixel);
                }
                case Shape.Triangle:
                {
                    // Points along +X so rotating the transform to face a direction "just works".
                    float back = u + 0.8f;                        // inside when > 0
                    float sides = (0.9f - u) * 0.53f - Mathf.Abs(v); // inside when > 0
                    return Edge(Mathf.Min(back, sides), pixel);
                }
                case Shape.Glow:
                {
                    float d = Mathf.Sqrt(u * u + v * v);
                    float t = Mathf.Clamp01(1f - d);
                    return t * t;
                }
                default:
                    return 0f;
            }
        }

        static float Edge(float distanceInside, float pixel) => Mathf.Clamp01(distanceInside / pixel + 0.5f);
    }
}
