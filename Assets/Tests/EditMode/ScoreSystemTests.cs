using NeonSiege.Logic;
using NUnit.Framework;

namespace NeonSiege.Tests
{
    public class ScoreSystemTests
    {
        [Test]
        public void FirstKill_AddsBaseValue_AtMultiplierOne()
        {
            var s = new ScoreSystem();
            s.RegisterKill(100);
            Assert.AreEqual(100, s.Score);
            Assert.AreEqual(1, s.Multiplier);
        }

        [Test]
        public void Multiplier_GoesUp_AfterEnoughKillsInCombo()
        {
            var s = new ScoreSystem();
            for (int i = 0; i < ScoreSystem.KillsNeededAt(1); i++) s.RegisterKill(100);
            Assert.AreEqual(2, s.Multiplier);

            s.RegisterKill(100);
            Assert.AreEqual(200 + 200, s.Score, "third kill should be worth double");
        }

        [Test]
        public void Combo_Expires_AfterWindow()
        {
            var s = new ScoreSystem();
            s.RegisterKill(10);
            s.RegisterKill(10);
            Assert.AreEqual(2, s.Multiplier);

            s.Tick(ScoreSystem.ComboWindow + 0.01f);
            Assert.AreEqual(1, s.Multiplier);
            Assert.AreEqual(0f, s.ComboTimer);
        }

        [Test]
        public void Combo_StaysAlive_WhileKillsKeepComing()
        {
            var s = new ScoreSystem();
            s.RegisterKill(10);
            s.RegisterKill(10);
            s.Tick(ScoreSystem.ComboWindow * 0.9f);
            s.RegisterKill(10);
            s.Tick(ScoreSystem.ComboWindow * 0.9f);
            Assert.AreEqual(2, s.Multiplier);
        }

        [Test]
        public void BreakCombo_ResetsMultiplier_ButKeepsScore()
        {
            var s = new ScoreSystem();
            for (int i = 0; i < 6; i++) s.RegisterKill(10);
            int before = s.Score;
            s.BreakCombo();
            Assert.AreEqual(1, s.Multiplier);
            Assert.AreEqual(before, s.Score);
            Assert.GreaterOrEqual(s.BestMultiplier, 2);
        }

        [Test]
        public void Multiplier_IsCapped()
        {
            var s = new ScoreSystem();
            for (int i = 0; i < 500; i++) s.RegisterKill(1);
            Assert.AreEqual(ScoreSystem.MaxMultiplier, s.Multiplier);
            Assert.AreEqual(0, s.KillsToNextMultiplier);
        }

        [Test]
        public void Bonus_IsNotMultiplied()
        {
            var s = new ScoreSystem();
            for (int i = 0; i < 2; i++) s.RegisterKill(0);
            Assert.AreEqual(2, s.Multiplier);
            s.AddBonus(500);
            Assert.AreEqual(500, s.Score);
        }

        [Test]
        public void Reset_ClearsEverything()
        {
            var s = new ScoreSystem();
            for (int i = 0; i < 10; i++) s.RegisterKill(50);
            s.Reset();
            Assert.AreEqual(0, s.Score);
            Assert.AreEqual(0, s.Kills);
            Assert.AreEqual(1, s.Multiplier);
            Assert.AreEqual(1, s.BestMultiplier);
        }
    }
}
