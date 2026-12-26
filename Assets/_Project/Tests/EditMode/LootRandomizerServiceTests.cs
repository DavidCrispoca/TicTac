using System.Collections.Generic;
using System.Linq;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class LootRandomizerServiceTests
    {
        [Test]
        public void GenerateLootForOffer_ReturnsCountWithinLevelBoundsAndFromPool()
        {
            EventLevelDefinition familyLevel = BogotaGameCatalog.GetLevel(EventTier.FamilyEvent);
            LootRandomizerService randomizer = new LootRandomizerService(new SystemRandomProvider(42));

            IReadOnlyList<SpawnedLootInstance> generated = randomizer.GenerateLootForOffer(familyLevel, "test");
            HashSet<string> poolIds = new HashSet<string>(familyLevel.LootPool.Select(x => x.Id));

            Assert.GreaterOrEqual(generated.Count, familyLevel.MinRandomLootCount);
            Assert.LessOrEqual(generated.Count, familyLevel.MaxRandomLootCount);
            Assert.IsTrue(generated.All(item => poolIds.Contains(item.Definition.Id)));
            Assert.IsTrue(generated.All(item => familyLevel.SpawnZones.Contains(item.ZoneName)));
        }

        [Test]
        public void GenerateLootForOffer_ProducesVariationAcrossDifferentSeeds()
        {
            EventLevelDefinition vipLevel = BogotaGameCatalog.GetLevel(EventTier.VipMoviePremiere);
            bool foundDifference = false;

            LootRandomizerService first = new LootRandomizerService(new SystemRandomProvider(1));
            string baseline = string.Join(",", first.GenerateLootForOffer(vipLevel, "base").Select(x => $"{x.Definition.Id}@{x.ZoneName}"));

            for (int seed = 2; seed <= 12; seed++)
            {
                LootRandomizerService other = new LootRandomizerService(new SystemRandomProvider(seed));
                string candidate = string.Join(",", other.GenerateLootForOffer(vipLevel, "cand").Select(x => $"{x.Definition.Id}@{x.ZoneName}"));
                if (candidate != baseline)
                {
                    foundDifference = true;
                    break;
                }
            }

            Assert.IsTrue(foundDifference, "Expected randomized loot sets to vary across different seeds.");
        }

        [Test]
        public void GenerateLootForOffer_SchedulesStaggeredAppearanceTimes()
        {
            EventLevelDefinition corporate = BogotaGameCatalog.GetLevel(EventTier.CorporateEvent);
            LootRandomizerService randomizer = new LootRandomizerService(new SystemRandomProvider(55));
            IReadOnlyList<SpawnedLootInstance> generated = randomizer.GenerateLootForOffer(corporate, "sched");

            Assert.Greater(generated.Count, 1);
            for (int i = 1; i < generated.Count; i++)
            {
                Assert.Greater(generated[i].AppearAtSeconds, generated[i - 1].AppearAtSeconds);
            }

            Assert.IsFalse(string.IsNullOrWhiteSpace(generated[0].ScheduledTimeLabel));
            Assert.IsTrue(generated[0].ScheduledTimeLabel.StartsWith("20:"));
        }
    }
}
