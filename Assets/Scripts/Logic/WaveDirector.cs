using System;
using System.Collections.Generic;

namespace NeonSiege.Logic
{
    public enum EnemyKind
    {
        Chaser,
        Dasher,
        Shooter,
        Tank
    }

    /// <summary>
    /// Decides what each wave contains. Every wave gets a "threat budget" and spends it on enemies
    /// it has unlocked so far. Seeded RNG means the same seed always produces the same run,
    /// which makes balancing and testing reproducible.
    /// </summary>
    public class WaveDirector
    {
        struct EnemyCost
        {
            public EnemyKind Kind;
            public int Cost;
            public int UnlockWave;
        }

        static readonly EnemyCost[] Catalog =
        {
            new EnemyCost { Kind = EnemyKind.Chaser, Cost = 1, UnlockWave = 1 },
            new EnemyCost { Kind = EnemyKind.Dasher, Cost = 2, UnlockWave = 3 },
            new EnemyCost { Kind = EnemyKind.Shooter, Cost = 3, UnlockWave = 4 },
            new EnemyCost { Kind = EnemyKind.Tank, Cost = 5, UnlockWave = 6 },
        };

        readonly Random rng;

        public WaveDirector(int seed)
        {
            rng = new Random(seed);
        }

        public static int CostOf(EnemyKind kind)
        {
            foreach (var entry in Catalog)
                if (entry.Kind == kind) return entry.Cost;
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        public static int UnlockWaveOf(EnemyKind kind)
        {
            foreach (var entry in Catalog)
                if (entry.Kind == kind) return entry.UnlockWave;
            throw new ArgumentOutOfRangeException(nameof(kind));
        }

        /// <summary>Linear growth plus a bump every 5 waves so difficulty comes in steps players can feel.</summary>
        public static int BudgetFor(int wave)
        {
            if (wave < 1) throw new ArgumentOutOfRangeException(nameof(wave));
            return 5 + wave * 3 + (wave / 5) * 5;
        }

        /// <summary>Seconds between spawns. Gets faster each wave but never below a floor.</summary>
        public static float SpawnIntervalFor(int wave)
        {
            if (wave < 1) throw new ArgumentOutOfRangeException(nameof(wave));
            return Math.Max(0.25f, 1.1f - wave * 0.06f);
        }

        /// <summary>Enemy speed multiplier for a wave, capped so late waves stay readable.</summary>
        public static float SpeedScaleFor(int wave)
        {
            if (wave < 1) throw new ArgumentOutOfRangeException(nameof(wave));
            return Math.Min(1.6f, 1f + (wave - 1) * 0.04f);
        }

        public List<EnemyKind> BuildWave(int wave)
        {
            int budget = BudgetFor(wave);
            var result = new List<EnemyKind>();
            var affordable = new List<EnemyCost>(Catalog.Length);

            while (true)
            {
                affordable.Clear();
                foreach (var entry in Catalog)
                    if (entry.UnlockWave <= wave && entry.Cost <= budget)
                        affordable.Add(entry);

                if (affordable.Count == 0) break;

                var pick = affordable[rng.Next(affordable.Count)];
                result.Add(pick.Kind);
                budget -= pick.Cost;
            }

            // Shuffle (Fisher-Yates) so big enemies are not always at the end of the queue.
            for (int i = result.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (result[i], result[j]) = (result[j], result[i]);
            }

            return result;
        }
    }
}
