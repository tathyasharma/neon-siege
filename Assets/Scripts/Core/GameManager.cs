using System.Collections.Generic;
using NeonSiege.Logic;
using UnityEngine;

namespace NeonSiege
{
    public enum GameState
    {
        Title,
        Playing,
        Paused,
        GameOver
    }

    /// <summary>
    /// Owns the run: builds the world in code, holds the pools and score, and moves between
    /// Title, Playing, Paused and GameOver. Other scripts reach it through GameManager.Instance.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        const string HighScoreKey = "NeonSiege.HighScore";
        const float PickupDropChance = 0.06f;

        public static GameManager Instance { get; private set; }

        public GameState State { get; private set; } = GameState.Title;
        public bool IsPlaying => State == GameState.Playing;

        public ScoreSystem Score { get; } = new ScoreSystem();
        public int HighScore { get; private set; }
        public bool NewHighScore { get; private set; }

        public Player Player { get; private set; }
        public WaveSpawner Spawner { get; private set; }
        public Transform World { get; private set; }
        public Hud Hud { get; private set; }

        ComponentPool<Bullet> bullets;
        ComponentPool<Debris> debris;
        Transform poolRoot;
        CameraShake shake;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            Application.targetFrameRate = 120;

            SetupCamera();
            Arena.Build(transform);

            World = new GameObject("World").transform;
            World.SetParent(transform, false);

            poolRoot = new GameObject("Pools").transform;
            poolRoot.SetParent(transform, false);

            bullets = new ComponentPool<Bullet>(() =>
            {
                var b = Bullet.CreateTemplate();
                b.transform.SetParent(poolRoot, false);
                b.ReturnToPool = x => bullets.Release(x);
                return b;
            }, 64);

            debris = new ComponentPool<Debris>(() =>
            {
                var d = Debris.CreateTemplate();
                d.transform.SetParent(poolRoot, false);
                d.ReturnToPool = x => debris.Release(x);
                return d;
            }, 128);

            Player = Player.Create(transform);
            Player.ResetForRun();

            Spawner = gameObject.AddComponent<WaveSpawner>();
            Hud = gameObject.AddComponent<Hud>();

            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
            State = GameState.Title;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Time.timeScale = 1f;
        }

        void SetupCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                cam = go.AddComponent<Camera>();
            }

            cam.orthographic = true;
            cam.orthographicSize = 8.2f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.transform.rotation = Quaternion.identity;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Background;

            shake = cam.GetComponent<CameraShake>();
            if (shake == null) shake = cam.gameObject.AddComponent<CameraShake>();
        }

        void Update()
        {
            switch (State)
            {
                case GameState.Title:
                case GameState.GameOver:
                    if (InputReader.ConfirmPressed) StartRun();
                    break;

                case GameState.Playing:
                    Score.Tick(Time.deltaTime);
                    if (InputReader.PausePressed) SetPaused(true);
                    break;

                case GameState.Paused:
                    if (InputReader.PausePressed || InputReader.ConfirmPressed) SetPaused(false);
                    break;
            }
        }

        public void StartRun()
        {
            ClearWorld();
            Score.Reset();
            NewHighScore = false;
            Player.ResetForRun();
            Spawner.ResetRun(System.Environment.TickCount);
            shake.Clear();
            Time.timeScale = 1f;
            State = GameState.Playing;
        }

        void SetPaused(bool paused)
        {
            State = paused ? GameState.Paused : GameState.Playing;
            Time.timeScale = paused ? 0f : 1f;
        }

        public void EndRun()
        {
            if (State != GameState.Playing) return;
            State = GameState.GameOver;
            Shake(0.8f);

            if (Score.Score > HighScore)
            {
                HighScore = Score.Score;
                NewHighScore = true;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
                PlayerPrefs.Save();
            }
        }

        void ClearWorld()
        {
            bullets.ReleaseAll();
            debris.ReleaseAll();
            // Destroy everything spawned during the last run (enemies, markers, pickups).
            var children = new List<GameObject>();
            foreach (Transform child in World) children.Add(child.gameObject);
            foreach (var go in children)
            {
                go.SetActive(false); // removes from Enemy.Active / SpawnMarker.Count right away
                Destroy(go);
            }
        }

        // ---------- Events from gameplay ----------

        public void OnEnemyKilled(Enemy enemy)
        {
            if (State != GameState.Playing) return;

            Score.RegisterKill(enemy.ScoreValue);
            SpawnBurst(enemy.transform.position, enemy.BaseColor, enemy.Kind == EnemyKind.Tank ? 30 : 14, 7f);
            Shake(enemy.Kind == EnemyKind.Tank ? 0.35f : 0.12f);

            if (Random.value < PickupDropChance)
                HealthPickup.Spawn(World, enemy.transform.position);
        }

        public void OnPlayerHit(Vector2 position)
        {
            Score.BreakCombo();
            Shake(0.55f);
            SpawnBurst(position, Color.white, 12, 6f);
        }

        public void OnWaveCleared(int wave)
        {
            int bonus = wave * 250;
            Score.AddBonus(bonus);
            Announce("WAVE " + wave + " CLEAR  +" + bonus);
        }

        public void Announce(string message)
        {
            if (Hud != null) Hud.ShowBanner(message);
        }

        // ---------- Services ----------

        public void SpawnBullet(Vector2 position, Vector2 direction, float speed, int damage, Team team, Color color, float lifetime)
        {
            bullets.Get().Fire(position, direction, speed, damage, team, color, lifetime);
        }

        public void SpawnBurst(Vector2 position, Color color, int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 dir = Random.insideUnitCircle.normalized;
                float s = speed * Random.Range(0.4f, 1f);
                debris.Get().Launch(position, dir * s, color, Random.Range(0.25f, 0.55f), Random.Range(0.08f, 0.2f));
            }
        }

        public void Shake(float trauma)
        {
            if (shake != null) shake.AddTrauma(trauma);
        }

        public int ActiveBulletCount => bullets.ActiveCount;
    }
}
