using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Immediate mode HUD (OnGUI). Chosen on purpose: zero scene setup, zero package dependencies.
    /// Everything scales with screen height so it looks the same at 720p and 4K.
    /// </summary>
    public class Hud : MonoBehaviour
    {
        const float BannerDuration = 1.8f;

        string bannerText;
        float bannerShownAt = -10f;
        GUIStyle style;
        float lastScale = -1f;

        public void ShowBanner(string text)
        {
            bannerText = text;
            bannerShownAt = Time.unscaledTime;
        }

        void OnGUI()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            float s = Screen.height / 1080f;
            EnsureStyle(s);

            switch (gm.State)
            {
                case GameState.Title:
                    DrawTitle(gm, s);
                    break;
                case GameState.Playing:
                    DrawGameplay(gm, s);
                    DrawBanner(s);
                    break;
                case GameState.Paused:
                    DrawGameplay(gm, s);
                    Dim(0.55f);
                    Centered("PAUSED", 0.45f, 90, s, Color.white);
                    Centered("Esc or Enter to resume", 0.55f, 34, s, new Color(1f, 1f, 1f, 0.7f));
                    break;
                case GameState.GameOver:
                    DrawGameplay(gm, s);
                    Dim(0.6f);
                    DrawGameOver(gm, s);
                    break;
            }
        }

        void EnsureStyle(float scale)
        {
            if (style != null && Mathf.Approximately(scale, lastScale)) return;
            lastScale = scale;
            style = new GUIStyle(GUI.skin.label) { richText = false, wordWrap = false, fontStyle = FontStyle.Bold };
        }

        void DrawTitle(GameManager gm, float s)
        {
            Dim(0.45f);
            float pulse = 0.75f + Mathf.Sin(Time.unscaledTime * 3f) * 0.25f;
            Centered("NEON SIEGE", 0.3f, 130, s, Palette.Player);
            Centered("Survive the waves. Chain kills for a bigger multiplier.", 0.42f, 32, s, new Color(1f, 1f, 1f, 0.85f));
            Centered("WASD move    Mouse aim    Hold click to shoot    Space to dash", 0.5f, 28, s, new Color(1f, 1f, 1f, 0.7f));
            Centered("Press ENTER to start", 0.64f, 44, s, new Color(1f, 1f, 1f, pulse));
            if (gm.HighScore > 0)
                Centered("High score  " + gm.HighScore.ToString("N0"), 0.74f, 30, s, Palette.Shooter);
        }

        void DrawGameplay(GameManager gm, float s)
        {
            var score = gm.Score;
            float pad = 28f * s;

            // Score and multiplier (top left)
            Label(new Rect(pad, pad, 800f * s, 70f * s), score.Score.ToString("N0"), 58, s, Color.white, TextAnchor.UpperLeft);
            if (score.Multiplier > 1)
            {
                Label(new Rect(pad, pad + 68f * s, 300f * s, 50f * s), "x" + score.Multiplier, 40, s, Palette.Shooter, TextAnchor.UpperLeft);
                Bar(new Rect(pad + 90f * s, pad + 86f * s, 180f * s, 10f * s), score.ComboFraction, Palette.Shooter);
            }

            // Wave (top right)
            string wave = gm.Spawner.Wave > 0 ? "WAVE " + gm.Spawner.Wave : "GET READY";
            Label(new Rect(Screen.width - 500f * s - pad, pad, 500f * s, 60f * s), wave, 44, s, Palette.Player, TextAnchor.UpperRight);
            Label(new Rect(Screen.width - 500f * s - pad, pad + 54f * s, 500f * s, 40f * s),
                "best " + gm.HighScore.ToString("N0"), 26, s, new Color(1f, 1f, 1f, 0.5f), TextAnchor.UpperRight);

            // Health pips and dash meter (bottom left)
            var hp = gm.Player.Health;
            float pip = 34f * s;
            float y = Screen.height - pad - pip;
            for (int i = 0; i < hp.Max; i++)
            {
                var c = i < hp.Current ? Palette.Player : new Color(1f, 1f, 1f, 0.15f);
                Fill(new Rect(pad + i * (pip + 10f * s), y, pip, pip), c);
            }
            Label(new Rect(pad, y - 44f * s, 200f * s, 40f * s), "DASH", 24, s, new Color(1f, 1f, 1f, 0.6f), TextAnchor.LowerLeft);
            Bar(new Rect(pad + 80f * s, y - 26f * s, 160f * s, 10f * s), gm.Player.DashReady01, Color.white);
        }

        void DrawBanner(float s)
        {
            float t = (Time.unscaledTime - bannerShownAt) / BannerDuration;
            if (t < 0f || t > 1f || string.IsNullOrEmpty(bannerText)) return;
            float alpha = t < 0.15f ? t / 0.15f : 1f - Mathf.InverseLerp(0.7f, 1f, t);
            Centered(bannerText, 0.22f, 64, s, new Color(1f, 1f, 1f, alpha));
        }

        void DrawGameOver(GameManager gm, float s)
        {
            var score = gm.Score;
            Centered("GAME OVER", 0.28f, 110, s, Palette.Tank);
            Centered(score.Score.ToString("N0"), 0.42f, 80, s, Color.white);
            Centered("wave " + gm.Spawner.Wave + "    kills " + score.Kills + "    best combo x" + score.BestMultiplier,
                0.52f, 32, s, new Color(1f, 1f, 1f, 0.75f));
            if (gm.NewHighScore)
                Centered("NEW HIGH SCORE", 0.6f, 44, s, Palette.Shooter);
            float pulse = 0.75f + Mathf.Sin(Time.unscaledTime * 3f) * 0.25f;
            Centered("Press ENTER or R to play again", 0.72f, 40, s, new Color(1f, 1f, 1f, pulse));
        }

        // ---------- Drawing helpers ----------

        void Centered(string text, float yFraction, int size, float s, Color color)
        {
            var rect = new Rect(0f, Screen.height * yFraction - size * s, Screen.width, size * s * 2f);
            Label(rect, text, size, s, color, TextAnchor.MiddleCenter);
        }

        void Label(Rect rect, string text, int size, float s, Color color, TextAnchor anchor)
        {
            style.fontSize = Mathf.Max(8, Mathf.RoundToInt(size * s));
            style.alignment = anchor;

            // Cheap drop shadow for readability over busy backgrounds.
            style.normal.textColor = new Color(0f, 0f, 0f, color.a * 0.6f);
            GUI.Label(new Rect(rect.x + 2f * s, rect.y + 2f * s, rect.width, rect.height), text, style);
            style.normal.textColor = color;
            GUI.Label(rect, text, style);
        }

        static void Fill(Rect rect, Color color)
        {
            var old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = old;
        }

        static void Bar(Rect rect, float fraction, Color color)
        {
            Fill(rect, new Color(1f, 1f, 1f, 0.12f));
            Fill(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(fraction), rect.height), color);
        }

        static void Dim(float alpha)
        {
            Fill(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, alpha));
        }
    }
}
