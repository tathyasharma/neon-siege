using System;
using UnityEngine;

namespace NeonSiege
{
    public enum Team
    {
        Player,
        Enemy
    }

    /// <summary>
    /// Shared health component. Bullets and contact damage only talk to this, so they never need
    /// to know whether they hit the player or which enemy type it is.
    /// </summary>
    public class Health : MonoBehaviour
    {
        public Team Team { get; private set; }
        public int Max { get; private set; } = 1;
        public int Current { get; private set; } = 1;
        public bool IsDead => Current <= 0;

        /// <summary>Time.time until which damage is ignored (dash i-frames, post-hit grace).</summary>
        public float InvulnerableUntil { get; set; }
        public bool IsInvulnerable => Time.time < InvulnerableUntil;

        public event Action<int> Damaged;
        public event Action Died;

        public void Init(int max, Team team)
        {
            Max = Mathf.Max(1, max);
            Current = Max;
            Team = team;
            InvulnerableUntil = 0f;
        }

        /// <returns>True if the damage actually landed.</returns>
        public bool TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead || IsInvulnerable) return false;

            Current = Mathf.Max(0, Current - amount);
            Damaged?.Invoke(amount);
            if (Current == 0) Died?.Invoke();
            return true;
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0) return;
            Current = Mathf.Min(Max, Current + amount);
        }
    }
}
