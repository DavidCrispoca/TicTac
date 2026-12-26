using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public sealed class LootRandomizerService
    {
        private readonly IRandomProvider _random;

        public LootRandomizerService(IRandomProvider randomProvider = null)
        {
            _random = randomProvider ?? new SystemRandomProvider();
        }

        public IReadOnlyList<SpawnedLootInstance> GenerateLootForOffer(
            EventLevelDefinition level,
            string offerPrefix,
            int? overrideMaxCount = null)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            if (level.LootPool.Count == 0 || level.MaxRandomLootCount <= 0)
            {
                return Array.Empty<SpawnedLootInstance>();
            }

            int maxCount = overrideMaxCount.HasValue
                ? Math.Min(level.MaxRandomLootCount, Math.Max(0, overrideMaxCount.Value))
                : level.MaxRandomLootCount;
            int minCount = Math.Min(level.MinRandomLootCount, maxCount);

            if (maxCount == 0)
            {
                return Array.Empty<SpawnedLootInstance>();
            }

            int count = minCount == maxCount
                ? minCount
                : _random.Next(minCount, maxCount + 1);

            List<LootItemDefinition> poolCopy = new List<LootItemDefinition>(level.LootPool);
            Shuffle(poolCopy);

            IReadOnlyList<string> zones = level.SpawnZones.Count > 0
                ? level.SpawnZones
                : new[] { "Salón principal" };

            List<SpawnedLootInstance> spawned = new List<SpawnedLootInstance>(count);
            for (int i = 0; i < count; i++)
            {
                LootItemDefinition definition = i < poolCopy.Count
                    ? poolCopy[i]
                    : level.LootPool[_random.Next(0, level.LootPool.Count)];

                string zone = zones[_random.Next(0, zones.Count)];
                string instanceId = $"{offerPrefix}_loot_{i + 1}_{definition.Id}";
                spawned.Add(new SpawnedLootInstance(instanceId, definition, zone));
            }

            return spawned;
        }

        private void Shuffle<T>(IList<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int swapIndex = _random.Next(0, i + 1);
                (items[i], items[swapIndex]) = (items[swapIndex], items[i]);
            }
        }
    }
}
