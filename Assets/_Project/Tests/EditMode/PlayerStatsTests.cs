using NUnit.Framework;
using TicTac.Domain;

namespace TicTac.Tests.EditMode
{
    [TestFixture]
    public sealed class PlayerStatsTests
    {
        [Test]
        public void CreateInitial_SetsExpectedBaselineValues()
        {
            PlayerStats stats = PlayerStats.CreateInitial(150);

            Assert.AreEqual(100, stats.PhysicalHealth);
            Assert.AreEqual(100, stats.MentalHealth);
            Assert.AreEqual(150, stats.Money);
            Assert.AreEqual(80, stats.Bonds);
            Assert.AreEqual(100, stats.MaxHealthCap);
        }

        [Test]
        public void ApplyDelta_ClampsAllStatsWithinBounds()
        {
            PlayerStats stats = PlayerStats.CreateInitial(50);

            PlayerStats drained = stats.ApplyDelta(new StatDelta(-200, -150, -999, -200));
            Assert.AreEqual(0, drained.PhysicalHealth);
            Assert.AreEqual(0, drained.MentalHealth);
            Assert.AreEqual(0, drained.Money);
            Assert.AreEqual(0, drained.Bonds);

            PlayerStats boosted = stats.ApplyDelta(new StatDelta(50, 50, 200, 90));
            Assert.AreEqual(100, boosted.PhysicalHealth);
            Assert.AreEqual(100, boosted.MentalHealth);
            Assert.AreEqual(250, boosted.Money);
            Assert.AreEqual(100, boosted.Bonds);
        }

        [Test]
        public void WithMaxHealthCap_ClampsCurrentHealthDownward()
        {
            PlayerStats stats = PlayerStats.CreateInitial();

            PlayerStats capped = stats.WithMaxHealthCap(75);
            Assert.AreEqual(75, capped.MaxHealthCap);
            Assert.AreEqual(75, capped.PhysicalHealth);
            Assert.AreEqual(75, capped.MentalHealth);

            PlayerStats healed = capped.ApplyDelta(new StatDelta(50, 50, 0, 0));
            Assert.AreEqual(75, healed.PhysicalHealth);
            Assert.AreEqual(75, healed.MentalHealth);
        }

        [Test]
        public void CanAfford_ChecksMoneyAgainstCost()
        {
            PlayerStats stats = PlayerStats.CreateInitial(80);

            Assert.IsTrue(stats.CanAfford(0));
            Assert.IsTrue(stats.CanAfford(80));
            Assert.IsFalse(stats.CanAfford(81));
        }
    }
}
