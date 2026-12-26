using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class EventSessionServiceTests
    {
        private static JobOffer CreateFamilyOffer()
        {
            EventLevelDefinition level = BogotaGameCatalog.GetLevel(EventTier.FamilyEvent);
            LootRandomizerService randomizer = new LootRandomizerService(new SystemRandomProvider(11));
            IReadOnlyList<SpawnedLootInstance> loot = randomizer.GenerateLootForOffer(level, "offer_test");
            return new JobOffer("offer_test", level, OfferSource.InboundAgency, 1.0f, false, loot, string.Empty);
        }

        [Test]
        public void TryStealLoot_EnforcesPocketCapacityAndStashesIntoBackpack()
        {
            JobOffer offer = CreateFamilyOffer();
            EventSessionService session = new EventSessionService(offer, pocketCapacity: 1, backpackCapacity: 3);
            session.AdvanceTime(200f);

            bool first = session.TryStealLoot(offer.PlannedLoot[0].InstanceId, false, true, out _);
            bool second = session.TryStealLoot(offer.PlannedLoot[1].InstanceId, false, true, out _);
            Assert.IsTrue(first);
            Assert.IsFalse(second);

            int stashed = session.StashCarriedLootInBackpack(out _);
            Assert.AreEqual(1, stashed);
            Assert.AreEqual(0, session.CarriedLoot.Count);
            Assert.AreEqual(1, session.StashedLoot.Count);

            bool third = session.TryStealLoot(offer.PlannedLoot[1].InstanceId, true, true, out _);
            Assert.IsTrue(third);
        }

        [Test]
        public void TryStealLoot_BlocksStealingBeforeScheduledAppearanceTime()
        {
            EventLevelDefinition level = BogotaGameCatalog.GetLevel(EventTier.FamilyEvent);
            SpawnedLootInstance lateLoot = new SpawnedLootInstance("late_1", level.LootPool[0], "Sala principal", appearAtSeconds: 40f);
            JobOffer offer = new JobOffer("o_late", level, OfferSource.InboundAgency, 1.0f, false, new[] { lateLoot }, string.Empty);
            EventSessionService session = new EventSessionService(offer, pocketCapacity: 2, backpackCapacity: 4);

            Assert.IsFalse(session.TryStealLoot("late_1", false, true, out string blockedMsg));
            Assert.IsTrue(blockedMsg.Contains(lateLoot.ScheduledTimeLabel));

            float prev = session.ElapsedSeconds;
            session.AdvanceTime(42f);
            var newlyAppeared = session.GetNewlyAppearedLoot(prev);
            Assert.AreEqual(1, newlyAppeared.Count);
            Assert.IsTrue(session.TryStealLoot("late_1", false, true, out _));
        }

        [Test]
        public void FailedMinigameInFrontOfNpc_ExpelsPlayerAndLosesCarriedLoot()
        {
            JobOffer offer = CreateFamilyOffer();
            EventSessionService session = new EventSessionService(offer, pocketCapacity: 2, backpackCapacity: 4);
            session.AdvanceTime(200f);

            Assert.IsTrue(session.TryStealLoot(offer.PlannedLoot[0].InstanceId, false, true, out _));
            Assert.IsFalse(session.TryStealLoot(offer.PlannedLoot[1].InstanceId, true, false, out _));

            EventOutcome outcome = session.BuildOutcome();
            Assert.IsTrue(outcome.WasCaught);
            Assert.AreEqual(DetectionSource.Guest, outcome.ExpulsionSource);
            Assert.AreEqual(0, outcome.EarnedPay);
            Assert.AreEqual(0, session.CarriedLoot.Count);
        }

        [Test]
        public void DialogueOption_WithHighSuspicion_TriggersDetection()
        {
            JobOffer offer = CreateFamilyOffer();
            EventSessionService session = new EventSessionService(offer, pocketCapacity: 2, backpackCapacity: 4);

            NpcDialogueOption risky = new NpcDialogueOption("opt_risk", "Risky", "Security!", 26);
            session.ApplyDialogueOption(risky);

            Assert.IsTrue(session.IsExpelled);
            Assert.AreEqual(DetectionSource.SuspiciousDialogue, session.ExpulsionSource);
        }

        [Test]
        public void CleanShift_WithCompletedTasksAndNoThefts_ReducesSuspicion()
        {
            JobOffer offer = CreateFamilyOffer();
            EventSessionService session = new EventSessionService(offer, pocketCapacity: 2, backpackCapacity: 4);

            session.CompleteWaiterTask(offer.LevelDefinition.Tasks[0]);
            session.CompleteWaiterTask(offer.LevelDefinition.Tasks[1]);

            EventOutcome outcome = session.BuildOutcome();
            Assert.IsTrue(outcome.WasCleanShift);
            Assert.Less(outcome.SuspicionDelta, 0);
            Assert.Greater(outcome.ReputationDelta, 0);
        }

        [Test]
        public void AbandoningTask_IncreasesSessionSuspicion()
        {
            JobOffer offer = CreateFamilyOffer();
            EventSessionService session = new EventSessionService(offer, pocketCapacity: 2, backpackCapacity: 4);

            session.AbandonWaiterTask(offer.LevelDefinition.Tasks[0]);
            Assert.Greater(session.SessionSuspicion, 0);
            Assert.AreEqual(1, session.AbandonedTasks);
        }
    }
}
