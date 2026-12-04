using System.Linq;
using NeonSiege.Logic;
using NUnit.Framework;

namespace NeonSiege.Tests
{
    public class WaveDirectorTests
    {
        [Test]
        public void Budget_GrowsEveryWave()
        {
            for (int wave = 1; wave < 50; wave++)
                Assert.Greater(WaveDirector.BudgetFor(wave + 1), WaveDirector.BudgetFor(wave), "wave " + wave);
        }

        [Test]
        public void SpawnInterval_NeverDropsBelowFloor()
        {
            for (int wave = 1; wave < 200; wave++)
                Assert.GreaterOrEqual(WaveDirector.SpawnIntervalFor(wave), 0.25f);
        }

        [Test]
        public void SpeedScale_IsCapped()
        {
            Assert.AreEqual(1f, WaveDirector.SpeedScaleFor(1), 1e-5);
            Assert.LessOrEqual(WaveDirector.SpeedScaleFor(500), 1.6f);
        }

        [Test]
        public void WaveOne_OnlyHasChasers()
        {
            var wave = new WaveDirector(123).BuildWave(1);
            Assert.IsNotEmpty(wave);
            Assert.That(wave, Has.All.EqualTo(EnemyKind.Chaser));
        }

        [Test]
        public void Waves_NeverContainLockedEnemies()
        {
            var director = new WaveDirector(7);
            for (int wave = 1; wave <= 30; wave++)
            {
                foreach (var kind in director.BuildWave(wave))
                    Assert.LessOrEqual(WaveDirector.UnlockWaveOf(kind), wave, kind + " in wave " + wave);
            }
        }

        [Test]
        public void Waves_SpendExactlyTheirBudget()
        {
            // Chasers cost 1, so leftover budget can always be spent: total cost must equal the budget.
            var director = new WaveDirector(99);
            for (int wave = 1; wave <= 30; wave++)
            {
                int spent = director.BuildWave(wave).Sum(WaveDirector.CostOf);
                Assert.AreEqual(WaveDirector.BudgetFor(wave), spent, "wave " + wave);
            }
        }

        [Test]
        public void SameSeed_GivesSameWaves()
        {
            var a = new WaveDirector(42);
            var b = new WaveDirector(42);
            for (int wave = 1; wave <= 15; wave++)
                CollectionAssert.AreEqual(a.BuildWave(wave), b.BuildWave(wave));
        }

        [Test]
        public void InvalidWave_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => WaveDirector.BudgetFor(0));
        }
    }
}
