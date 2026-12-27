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

        [Test]
        public void BuildOutcome_RecordsCompleteActivityLogConfiscatedLootAndHints()
        {
            JobOffer offer = CreateFamilyOffer();
            EventSessionService session = new EventSessionService(offer, pocketCapacity: 2, backpackCapacity: 4);
            session.AdvanceTime(200f);

            // Service task
            session.CompleteWaiterTask(offer.LevelDefinition.Tasks[0]);

            // Stealth theft + stash in suitcase
            Assert.IsTrue(session.TryStealLoot(offer.PlannedLoot[0].InstanceId, false, true, out _));
            Assert.AreEqual(1, session.StashCarriedLootInBackpack(out _));

            // Second stealth theft (stays in pockets, will be confiscated)
            SpawnedLootInstance confiscatedTarget = offer.PlannedLoot[1];
            Assert.IsTrue(session.TryStealLoot(confiscatedTarget.InstanceId, false, true, out _));

            // Dialogue with intel hint
            NpcDialogueOption hintOption = new NpcDialogueOption(
                "opt_hint",
                "Ask about coats",
                "Down the corridor.",
                suspicionDelta: 5,
                givesIntelHint: true,
                hintText: "Coats are near the back corridor.");
            session.ApplyDialogueOption(hintOption);

            // Failed minigame expels player and confiscates carried loot
            Assert.IsFalse(session.TryStealLoot(offer.PlannedLoot[2].InstanceId, true, false, out _));

            EventOutcome outcome = session.BuildOutcome();
            Assert.IsFalse(string.IsNullOrWhiteSpace(outcome.FinalClockTime));
            Assert.AreEqual(2, outcome.StolenCount);
            Assert.AreEqual(1, outcome.ConfiscatedLoot.Count);
            Assert.AreEqual(confiscatedTarget.Definition.Id, outcome.ConfiscatedLoot[0].Id);
            Assert.AreEqual(1, outcome.CollectedHints.Count);
            Assert.AreEqual("Coats are near the back corridor.", outcome.CollectedHints[0]);

            bool hasService = false;
            bool hasTheft = false;
            bool hasStash = false;
            bool hasDialogue = false;
            bool hasAlert = false;

            for (int i = 0; i < outcome.ActivityLog.Count; i++)
            {
                switch (outcome.ActivityLog[i].Category)
                {
                    case EventLogCategory.Service: hasService = true; break;
                    case EventLogCategory.Theft: hasTheft = true; break;
                    case EventLogCategory.Stash: hasStash = true; break;
                    case EventLogCategory.Dialogue: hasDialogue = true; break;
                    case EventLogCategory.Alert: hasAlert = true; break;
                }
            }

            Assert.IsTrue(hasService);
            Assert.IsTrue(hasTheft);
            Assert.IsTrue(hasStash);
            Assert.IsTrue(hasDialogue);
            Assert.IsTrue(hasAlert);
        }
    }
}
