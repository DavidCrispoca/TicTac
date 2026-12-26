using System.Collections.Generic;
using System.Linq;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class ShopRotationServiceTests
    {
        [Test]
        public void GenerateNightlyCharacterStock_ReturnsOnlyUnownedCharacterItemsWithinLimit()
        {
            ShopRotationService rotation = new ShopRotationService(new SystemRandomProvider(21));
            CareerState state = CareerState.CreateNew();
            state.OwnedUpgradeIds.Add("upg_jacket_lining");

            IReadOnlyList<ApartmentUpgradeDefinition> stock = rotation.GenerateNightlyCharacterStock(
                state,
                BogotaGameCatalog.GetAllUpgrades(),
                maxItems: 3);

            Assert.AreEqual(3, stock.Count);
            Assert.IsTrue(stock.All(item => item.Category == ShopItemCategory.Character));
            Assert.IsFalse(stock.Any(item => item.Id == "upg_jacket_lining"));
        }

        [Test]
        public void GenerateNightlyCharacterStock_VariesAcrossSeeds()
        {
            CareerState state = CareerState.CreateNew();
            IReadOnlyList<ApartmentUpgradeDefinition> catalog = BogotaGameCatalog.GetAllUpgrades();

            string first = string.Join(",", new ShopRotationService(new SystemRandomProvider(1))
                .GenerateNightlyCharacterStock(state, catalog, 3)
                .Select(i => i.Id));

            bool changed = false;
            for (int seed = 2; seed <= 12; seed++)
            {
                string candidate = string.Join(",", new ShopRotationService(new SystemRandomProvider(seed))
                    .GenerateNightlyCharacterStock(state, catalog, 3)
                    .Select(i => i.Id));
                if (candidate != first)
                {
                    changed = true;
                    break;
                }
            }

            Assert.IsTrue(changed, "Expected character shop rotation to vary when sleeping/refreshing stock.");
        }

        [Test]
        public void GetAvailableHomeUpgrades_ReturnsOnlyHomeCategory()
        {
            ShopRotationService rotation = new ShopRotationService();
            CareerState state = CareerState.CreateNew();
            state.OwnedUpgradeIds.Add("upg_desk_lamp");

            IReadOnlyList<ApartmentUpgradeDefinition> homeItems = rotation.GetAvailableHomeUpgrades(
                state,
                BogotaGameCatalog.GetAllUpgrades());

            Assert.IsTrue(homeItems.Count > 0);
            Assert.IsTrue(homeItems.All(item => item.Category == ShopItemCategory.Home));
            Assert.IsFalse(homeItems.Any(item => item.Id == "upg_desk_lamp"));
        }
    }
}
