using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class TicTacTempoCalculatorTests
    {
        [Test]
        public void CalculateCutsceneBpm_InterpolatesAndClampsProperly()
        {
            Assert.AreEqual(44f, TicTacTempoCalculator.CalculateCutsceneBpm(44f, 60f, -0.5f), 0.001f);
            Assert.AreEqual(52f, TicTacTempoCalculator.CalculateCutsceneBpm(44f, 60f, 0.5f), 0.001f);
            Assert.AreEqual(60f, TicTacTempoCalculator.CalculateCutsceneBpm(44f, 60f, 1.5f), 0.001f);
            Assert.AreEqual(165f, TicTacTempoCalculator.CalculateCutsceneBpm(140f, 200f, 1f), 0.001f);
        }

        [Test]
        public void CalculateEventBpm_ScalesSlowToFastByTierAndTension()
        {
            float familyStart = TicTacTempoCalculator.CalculateEventBpm(EventTier.FamilyEvent, 0f, 0, 0, false, false);
            float corpStart = TicTacTempoCalculator.CalculateEventBpm(EventTier.CorporateEvent, 0f, 0, 0, false, false);
            float vipStart = TicTacTempoCalculator.CalculateEventBpm(EventTier.VipMoviePremiere, 0f, 0, 0, false, false);
            float presStart = TicTacTempoCalculator.CalculateEventBpm(EventTier.PresidentialInauguration, 0f, 0, 0, false, false);

            Assert.AreEqual(36f, familyStart, 0.001f);
            Assert.Less(familyStart, corpStart);
            Assert.Less(corpStart, vipStart);
            Assert.Less(vipStart, presStart);

            float familyWithTime = TicTacTempoCalculator.CalculateEventBpm(EventTier.FamilyEvent, 60f, 0, 0, false, false);
            float familyWithLoot = TicTacTempoCalculator.CalculateEventBpm(EventTier.FamilyEvent, 60f, 2, 0, false, false);
            float familyWithSuspicion = TicTacTempoCalculator.CalculateEventBpm(EventTier.FamilyEvent, 60f, 2, 50, false, false);
            float familyUrgent = TicTacTempoCalculator.CalculateEventBpm(EventTier.FamilyEvent, 60f, 2, 50, false, true);
            float familyMinigame = TicTacTempoCalculator.CalculateEventBpm(EventTier.FamilyEvent, 60f, 2, 50, true, true);

            Assert.Greater(familyWithTime, familyStart);
            Assert.Greater(familyWithLoot, familyWithTime);
            Assert.Greater(familyWithSuspicion, familyWithLoot);
            Assert.Greater(familyUrgent, familyWithSuspicion);
            Assert.Greater(familyMinigame, familyUrgent);
            Assert.LessOrEqual(familyMinigame, 160f);
        }

        [Test]
        public void BpmHelpers_ReturnExpectedIntervalAndAnxietyFactor()
        {
            Assert.AreEqual(1.0f, TicTacTempoCalculator.BpmToIntervalSeconds(60f), 0.001f);
            Assert.AreEqual(0.5f, TicTacTempoCalculator.BpmToIntervalSeconds(120f), 0.001f);

            Assert.AreEqual(0f, TicTacTempoCalculator.CalculateAnxietyFactor(30f), 0.001f);
            Assert.Greater(TicTacTempoCalculator.CalculateAnxietyFactor(90f), 0.4f);
            Assert.AreEqual(1f, TicTacTempoCalculator.CalculateAnxietyFactor(160f), 0.001f);
        }

        [Test]
        public void CutsceneCatalog_AcceleratesBpmAcrossScenes()
        {
            IReadOnlyList<CutsceneDefinition> all = CutsceneCatalog.GetAll();
            Assert.AreEqual(5, all.Count);

            for (int i = 0; i < 4; i++)
            {
                Assert.Greater(all[i].EndTickBpm, all[i].StartTickBpm);
                if (i > 0)
                {
                    Assert.Greater(all[i].StartTickBpm, all[i - 1].StartTickBpm);
                }
            }

            // Scene 5 (critical suspicion) should be high tension
            Assert.GreaterOrEqual(all[4].StartTickBpm, 100f);
            Assert.Greater(all[4].EndTickBpm, all[4].StartTickBpm);
        }
    }
}
