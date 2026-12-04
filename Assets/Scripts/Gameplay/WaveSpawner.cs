using System.Collections.Generic;
using NeonSiege.Logic;
using UnityEngine;

namespace NeonSiege
{
    /// <summary>
    /// Runs the wave loop: short break, announce wave, drip feed its enemies at the edges,
    /// wait until everything is dead, award a clear bonus, repeat.
    /// The "what spawns" decision lives in WaveDirector (pure C#, unit tested); this class only handles timing.
    /// </summary>
    public class WaveSpawner : MonoBehaviour
    {
        const float FirstBreak = 1.5f;
        const float BetweenWaves = 2.5f;
        const float MinDistanceFromPlayer = 4f;

        public int Wave { get; private set; }
        public bool InBreak { get; private set; }
        public int RemainingToSpawn => pending.Count;

        readonly Queue<EnemyKind> pending = new Queue<EnemyKind>();
        WaveDirector director;
        float breakEndsAt;
        float nextSpawnAt;

        public void ResetRun(int seed)
        {
            director = new WaveDirector(seed);
            Wave = 0;
            pending.Clear();
            StartBreak(FirstBreak);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsPlaying || director == null) return;

            if (InBreak)
            {
                if (Time.time >= breakEndsAt) StartNextWave(gm);
                return;
            }

            if (pending.Count > 0 && Time.time >= nextSpawnAt)
            {
                SpawnOne(gm, pending.Dequeue());
                nextSpawnAt = Time.time + WaveDirector.SpawnIntervalFor(Wave);
            }

            bool waveCleared = pending.Count == 0 && SpawnMarker.Count == 0 && Enemy.Active.Count == 0;
            if (waveCleared)
            {
                gm.OnWaveCleared(Wave);
                StartBreak(BetweenWaves);
            }
        }

        void StartBreak(float seconds)
        {
            InBreak = true;
            breakEndsAt = Time.time + seconds;
        }

        void StartNextWave(GameManager gm)
        {
            Wave++;
            InBreak = false;
            foreach (var kind in director.BuildWave(Wave)) pending.Enqueue(kind);
            nextSpawnAt = Time.time + 0.3f;
            gm.Announce("WAVE " + Wave);
        }

        void SpawnOne(GameManager gm, EnemyKind kind)
        {
            Vector2 playerPos = gm.Player != null ? (Vector2)gm.Player.transform.position : Vector2.zero;
            Vector2 point = Arena.RandomEdgePoint(1f);

            // Try a few times to find a spot that is not right next to the player.
            for (int i = 0; i < 8 && (point - playerPos).sqrMagnitude < MinDistanceFromPlayer * MinDistanceFromPlayer; i++)
                point = Arena.RandomEdgePoint(1f);

            SpawnMarker.Create(kind, point, gm.World, WaveDirector.SpeedScaleFor(Wave));
        }
    }
}
