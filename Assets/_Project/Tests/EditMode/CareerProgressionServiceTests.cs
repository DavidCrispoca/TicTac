using System.Linq;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class CareerProgressionServiceTests
    {
        [Test]
        public void ApplyEventOutcome_QueuesBossMessagesAndFiresWhenCaughtThresholdReached()
        {
            CareerProgressionService progression = new CareerProgressionService();
            CareerState state = CareerState.CreateNew();
            EventLevelDefinition level = BogotaGameCatalog.GetLevel(EventTier.FamilyEvent);
            JobOffer offer = new JobOffer("o1", level, OfferSource.InboundAgency, 1f, false, new SpawnedLootInstance[0], string.Empty);

            EventOutcome noticeOutcome = new EventOutcome(false, false, null, string.Empty, 1, 0, new LootItemDefinition[0], 200, 0, 0, 40);
            progression.ApplyEventOutcome(state, offer, noticeOutcome);
            Assert.AreEqual(40, state.Suspicion);
            Assert.IsTrue(state.InboxMessages.Any(m => m.Severity == BossMessageSeverity.Notice && m.NightNumber == 1));

            EventOutcome caughtOutcome = new EventOutcome(false, true, DetectionSource.Camera, "Camera", 0, 0, new LootItemDefinition[0], 0, 0, -10, 35);
            progression.ApplyEventOutcome(state, offer, caughtOutcome);
            progression.ApplyEventOutcome(state, offer, caughtOutcome);

            Assert.IsTrue(state.IsFiredFromAgency);
            Assert.AreEqual(5, state.Reputation);
            Assert.IsTrue(state.InboxMessages.Any(m => m.Severity == BossMessageSeverity.Fired));
        }

        [Test]
        public void UpgradesAndApartmentMove_SpendMoneyAndApplyBonuses()
        {
            CareerProgressionService progression = new CareerProgressionService();
            CareerState state = CareerState.CreateNew();
            state.Money = 5000;

            ApartmentUpgradeDefinition bagUpgrade = BogotaGameCatalog.GetAllUpgrades().First(u => u.Id == "upg_backpack_pro");
            Assert.IsTrue(progression.TryPurchaseUpgrade(state, bagUpgrade));
            Assert.AreEqual(9, state.BackpackCapacity);
            Assert.IsFalse(progression.TryPurchaseUpgrade(state, bagUpgrade));

            ApartmentDefinition studio = BogotaGameCatalog.GetApartment(ApartmentTier.StudioTeusaquillo);
            Assert.IsTrue(progression.TryMoveToApartment(state, studio));
            Assert.AreEqual(ApartmentTier.StudioTeusaquillo, state.CurrentApartment);
        }

        [Test]
        public void EscapeEnding_RequiresMoneyFakeDocumentsAndPresidentialHeist()
        {
            CareerProgressionService progression = new CareerProgressionService();
            CareerState state = CareerState.CreateNew();
            state.SetReputation(80);
            state.Money = 20000;

            Assert.IsFalse(progression.CanTriggerEscapeEnding(state));
            Assert.IsTrue(progression.TryUnlockFakeDocumentsContact(state));
            Assert.IsTrue(progression.TryPurchaseFakeDocuments(state));
            Assert.IsFalse(progression.CanTriggerEscapeEnding(state));

            EventLevelDefinition presLevel = BogotaGameCatalog.GetLevel(EventTier.PresidentialInauguration);
            JobOffer presOffer = new JobOffer("pres", presLevel, OfferSource.InboundAgency, 1f, false, new SpawnedLootInstance[0], string.Empty);
            EventOutcome presOutcome = new EventOutcome(false, false, null, string.Empty, 3, 0, new LootItemDefinition[0], 1800, 200, 5, 10);
            progression.ApplyEventOutcome(state, presOffer, presOutcome);

            Assert.IsTrue(state.PresidentialHeistCompleted);
            Assert.IsTrue(progression.CanTriggerEscapeEnding(state));
            Assert.IsTrue(progression.TryTriggerEscapeEnding(state));
            Assert.IsTrue(state.EndingReached);
        }

        [Test]
        public void Rehiring_OccursAfterCleanShiftsWhileFired()
        {
            CareerProgressionService progression = new CareerProgressionService();
            CareerState state = CareerState.CreateNew();
            state.IsFiredFromAgency = true;
            state.SetReputation(20);
            state.SetSuspicion(60);

            EventLevelDefinition level = BogotaGameCatalog.GetLevel(EventTier.FamilyEvent);
            JobOffer manualOffer = new JobOffer("m1", level, OfferSource.ManualSearch, 0.65f, true, new SpawnedLootInstance[0], string.Empty);
            EventOutcome cleanOutcome = new EventOutcome(true, false, null, string.Empty, 2, 0, new LootItemDefinition[0], 140, 50, 8, -25);

            progression.ApplyEventOutcome(state, manualOffer, cleanOutcome);
            Assert.IsFalse(state.IsFiredFromAgency);
            Assert.AreEqual(0, state.TimesCaught);
        }

        [Test]
        public void SleepAndAdvanceNight_IncrementsNightAndPreservesSuspicion()
        {
            CareerProgressionService progression = new CareerProgressionService();
            CareerState state = CareerState.CreateNew();
            state.NightNumber = 3;
            state.SetSuspicion(55);

            progression.SleepAndAdvanceNight(state);

            Assert.AreEqual(4, state.NightNumber);
            Assert.AreEqual(55, state.Suspicion);
        }
    }
}
