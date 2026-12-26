using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public sealed class ShopRotationService
    {
        private readonly IRandomProvider _random;

        public ShopRotationService(IRandomProvider randomProvider = null)
        {
            _random = randomProvider ?? new SystemRandomProvider();
        }

        public IReadOnlyList<ApartmentUpgradeDefinition> GenerateNightlyCharacterStock(
            CareerState state,
            IReadOnlyList<ApartmentUpgradeDefinition> allUpgrades,
            int maxItems = 3)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (allUpgrades == null || maxItems <= 0)
            {
                return Array.Empty<ApartmentUpgradeDefinition>();
            }

            List<ApartmentUpgradeDefinition> candidates = new List<ApartmentUpgradeDefinition>();
            for (int i = 0; i < allUpgrades.Count; i++)
            {
                ApartmentUpgradeDefinition item = allUpgrades[i];
                if (item != null && item.Category == ShopItemCategory.Character && !state.OwnsUpgrade(item.Id))
                {
                    candidates.Add(item);
                }
            }

            for (int i = candidates.Count - 1; i > 0; i--)
            {
                int swapIndex = _random.Next(0, i + 1);
                (candidates[i], candidates[swapIndex]) = (candidates[swapIndex], candidates[i]);
            }

            int count = Math.Min(maxItems, candidates.Count);
            List<ApartmentUpgradeDefinition> result = new List<ApartmentUpgradeDefinition>(count);
            for (int i = 0; i < count; i++)
            {
                result.Add(candidates[i]);
            }

            return result;
        }

        public IReadOnlyList<ApartmentUpgradeDefinition> GetAvailableHomeUpgrades(
            CareerState state,
            IReadOnlyList<ApartmentUpgradeDefinition> allUpgrades)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (allUpgrades == null)
            {
                return Array.Empty<ApartmentUpgradeDefinition>();
            }

            List<ApartmentUpgradeDefinition> result = new List<ApartmentUpgradeDefinition>();
            for (int i = 0; i < allUpgrades.Count; i++)
            {
                ApartmentUpgradeDefinition item = allUpgrades[i];
                if (item != null && item.Category == ShopItemCategory.Home && !state.OwnsUpgrade(item.Id))
                {
                    result.Add(item);
                }
            }

            return result;
        }
    }
}
