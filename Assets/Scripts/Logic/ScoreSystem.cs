using System;

namespace NeonSiege.Logic
{
    /// <summary>
    /// Pure C# scoring rules (no UnityEngine dependency) so they can be unit tested in EditMode.
    /// Kills inside the combo window build a multiplier; getting hit or letting the window lapse resets it.
    /// </summary>
    public class ScoreSystem
    {
        public const float ComboWindow = 2.5f;
        public const int MaxMultiplier = 8;

        public int Score { get; private set; }
        public int Multiplier { get; private set; } = 1;
        public float ComboTimer { get; private set; }
        public int Kills { get; private set; }
        public int BestMultiplier { get; private set; } = 1;

        /// <summary>Kills still needed at the current multiplier before it goes up.</summary>
        public int KillsToNextMultiplier => Multiplier >= MaxMultiplier ? 0 : KillsNeededAt(Multiplier) - killsAtCurrentLevel;

        /// <summary>0..1, how much of the combo window is left. Handy for UI bars.</summary>
        public float ComboFraction => ComboTimer / ComboWindow;

        int killsAtCurrentLevel;

        /// <summary>Each multiplier level needs a few more kills than the last.</summary>
        public static int KillsNeededAt(int multiplier) => multiplier * 2;

        public void RegisterKill(int baseValue)
        {
            if (baseValue < 0) throw new ArgumentOutOfRangeException(nameof(baseValue));

            Kills++;
            Score += baseValue * Multiplier;
            ComboTimer = ComboWindow;

            if (Multiplier >= MaxMultiplier) return;

            killsAtCurrentLevel++;
            if (killsAtCurrentLevel >= KillsNeededAt(Multiplier))
            {
                Multiplier++;
                killsAtCurrentLevel = 0;
                if (Multiplier > BestMultiplier) BestMultiplier = Multiplier;
            }
        }

        /// <summary>Flat bonus (wave clear etc). Not affected by the multiplier.</summary>
        public void AddBonus(int amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Score += amount;
        }

        public void Tick(float deltaTime)
        {
            if (ComboTimer <= 0f) return;
            ComboTimer -= deltaTime;
            if (ComboTimer <= 0f) BreakCombo();
        }

        public void BreakCombo()
        {
            ComboTimer = 0f;
            Multiplier = 1;
            killsAtCurrentLevel = 0;
        }

        public void Reset()
        {
            Score = 0;
            Kills = 0;
            BestMultiplier = 1;
            BreakCombo();
        }
    }
}
