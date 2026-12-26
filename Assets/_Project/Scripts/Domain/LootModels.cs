using System;

namespace ElServicio.Domain
{
    public sealed class LootItemDefinition
    {
        public string Id { get; }
        public string DisplayName { get; }
        public int Value { get; }
        public EventTier MinTier { get; }
        public LootRarity Rarity { get; }
        public StealMinigameType MinigameType { get; }
        public int MinigameDifficulty { get; }

        public LootItemDefinition(
            string id,
            string displayName,
            int value,
            EventTier minTier,
            LootRarity rarity,
            StealMinigameType minigameType,
            int minigameDifficulty)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Loot id cannot be empty.", nameof(id));
            }

            Id = id;
            DisplayName = displayName ?? id;
            Value = Math.Max(0, value);
            MinTier = minTier;
            Rarity = rarity;
            MinigameType = minigameType;
            MinigameDifficulty = Math.Clamp(minigameDifficulty, 1, 5);
        }
    }

    public sealed class SpawnedLootInstance
    {
        public const int StartHour = 20;
        public const float GameMinutesPerRealSecond = 2f;

        public string InstanceId { get; }
        public LootItemDefinition Definition { get; }
        public string ZoneName { get; }
        public float AppearAtSeconds { get; }
        public string ScheduledTimeLabel => FormatNightClock(AppearAtSeconds);
        public bool IsCarried { get; internal set; }
        public bool IsStashedInBackpack { get; internal set; }
        public bool IsLost { get; internal set; }

        public bool IsAvailableToSteal => !IsCarried && !IsStashedInBackpack && !IsLost;

        public bool IsAvailableAt(float elapsedSeconds)
        {
            return IsAvailableToSteal && elapsedSeconds >= AppearAtSeconds;
        }

        public SpawnedLootInstance(
            string instanceId,
            LootItemDefinition definition,
            string zoneName,
            float appearAtSeconds = 0f)
        {
            InstanceId = instanceId ?? throw new ArgumentNullException(nameof(instanceId));
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            ZoneName = zoneName ?? "Salón principal";
            AppearAtSeconds = Math.Max(0f, appearAtSeconds);
        }

        public static string FormatNightClock(float elapsedSeconds)
        {
            int totalMinutes = (int)Math.Floor(Math.Max(0f, elapsedSeconds) * GameMinutesPerRealSecond);
            int hour = (StartHour + totalMinutes / 60) % 24;
            int minute = totalMinutes % 60;
            return $"{hour:00}:{minute:00}";
        }
    }
}
