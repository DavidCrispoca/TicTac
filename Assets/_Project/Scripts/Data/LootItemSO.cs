using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Data
{
    [CreateAssetMenu(fileName = "LootItem", menuName = "El Servicio/Loot Item")]
    public sealed class LootItemSO : ScriptableObject
    {
        public string id;
        public string displayName;
        public int value;
        public EventTier minTier = EventTier.FamilyEvent;
        public LootRarity rarity = LootRarity.Common;
        public StealMinigameType minigameType = StealMinigameType.KeySequence;
        [Range(1, 5)] public int minigameDifficulty = 1;

        public void ApplyFromDomain(LootItemDefinition item)
        {
            if (item == null)
            {
                return;
            }

            id = item.Id;
            displayName = item.DisplayName;
            value = item.Value;
            minTier = item.MinTier;
            rarity = item.Rarity;
            minigameType = item.MinigameType;
            minigameDifficulty = item.MinigameDifficulty;
        }

        public LootItemDefinition ToDomain()
        {
            return new LootItemDefinition(
                id,
                displayName,
                value,
                minTier,
                rarity,
                minigameType,
                minigameDifficulty);
        }
    }
}
