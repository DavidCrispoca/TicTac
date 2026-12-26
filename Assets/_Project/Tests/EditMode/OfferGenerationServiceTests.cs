using System.Collections.Generic;
using System.Linq;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class OfferGenerationServiceTests
    {
        [Test]
        public void GenerateNightlyInboundOffers_ScalesAvailableLevelsByReputation()
        {
            OfferGenerationService service = new OfferGenerationService(new LootRandomizerService(new SystemRandomProvider(7)));
            IReadOnlyList<EventLevelDefinition> allLevels = BogotaGameCatalog.GetAllLevels();

            CareerState lowRep = CareerState.CreateNew();
            lowRep.SetReputation(20);
            IReadOnlyList<JobOffer> offersLow = service.GenerateNightlyInboundOffers(lowRep, allLevels);
            Assert.AreEqual(1, offersLow.Count);
            Assert.AreEqual(EventTier.FamilyEvent, offersLow[0].LevelDefinition.Tier);

            CareerState highRep = CareerState.CreateNew();
            highRep.SetReputation(85);
            IReadOnlyList<JobOffer> offersHigh = service.GenerateNightlyInboundOffers(highRep, allLevels);
            Assert.AreEqual(4, offersHigh.Count);
        }

        [Test]
        public void GenerateNightlyInboundOffers_RecommendsCleanShiftWhenSuspicionIsHigh()
        {
            OfferGenerationService service = new OfferGenerationService(new LootRandomizerService(new SystemRandomProvider(3)));
            CareerState state = CareerState.CreateNew();
            state.SetReputation(40);
            state.SetSuspicion(65);

            IReadOnlyList<JobOffer> offers = service.GenerateNightlyInboundOffers(state, BogotaGameCatalog.GetAllLevels());
            Assert.IsTrue(offers.Count > 0);
            Assert.IsTrue(offers.All(o => o.IsCleanShiftRecommended));
        }

        [Test]
        public void GenerateNightlyInboundOffers_ReturnsEmptyWhenFired_AndManualSearchIsDegraded()
        {
            OfferGenerationService service = new OfferGenerationService(new LootRandomizerService(new SystemRandomProvider(9)));
            IReadOnlyList<EventLevelDefinition> allLevels = BogotaGameCatalog.GetAllLevels();

            CareerState fired = CareerState.CreateNew();
            fired.IsFiredFromAgency = true;
            fired.SetReputation(5);

            IReadOnlyList<JobOffer> inbound = service.GenerateNightlyInboundOffers(fired, allLevels);
            Assert.AreEqual(0, inbound.Count);

            IReadOnlyList<JobOffer> manual = service.SearchManualOffers(fired, allLevels);
            Assert.AreEqual(1, manual.Count);
            Assert.AreEqual(OfferSource.ManualSearch, manual[0].Source);
            Assert.AreEqual(EventTier.FamilyEvent, manual[0].LevelDefinition.Tier);
            Assert.Less(manual[0].EffectiveBasePay, manual[0].LevelDefinition.BasePay);
        }
    }
}
