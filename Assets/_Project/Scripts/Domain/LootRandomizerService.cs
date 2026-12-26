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

            List<LootItemDefinition> selected = new List<LootItemDefinition>(count);
            for (int i = 0; i < count; i++)
            {
                selected.Add(i < poolCopy.Count
                    ? poolCopy[i]
                    : level.LootPool[_random.Next(0, level.LootPool.Count)]);
            }

            // Place lower-value items earlier and higher-value items later in the night.
            selected.Sort((a, b) => a.Value.CompareTo(b.Value));

            IReadOnlyList<string> zones = level.SpawnZones.Count > 0
                ? level.SpawnZones
                : new[] { "Salón principal" };

            List<SpawnedLootInstance> spawned = new List<SpawnedLootInstance>(count);
            float scheduledSeconds = 0f;

            for (int i = 0; i < count; i++)
            {
                if (i == 0)
                {
                    scheduledSeconds = _random.Next(0, 9);
                }
                else
                {
                    scheduledSeconds += _random.Next(16, 27);
                }

                LootItemDefinition definition = selected[i];
                string zone = zones[_random.Next(0, zones.Count)];
                string instanceId = $"{offerPrefix}_loot_{i + 1}_{definition.Id}";
                spawned.Add(new SpawnedLootInstance(instanceId, definition, zone, scheduledSeconds));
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
