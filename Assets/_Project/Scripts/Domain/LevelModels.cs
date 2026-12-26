using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public sealed class WaiterTaskDefinition
    {
        public string Id { get; }
        public string Description { get; }
        public float TimeLimitSeconds { get; }
        public int ReputationReward { get; }
        public int TipReward { get; }
        public int AbandonSuspicionPenalty { get; }

        public WaiterTaskDefinition(
            string id,
            string description,
            float timeLimitSeconds,
            int reputationReward,
            int tipReward,
            int abandonSuspicionPenalty)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Description = description ?? string.Empty;
            TimeLimitSeconds = Math.Max(5f, timeLimitSeconds);
            ReputationReward = Math.Max(0, reputationReward);
            TipReward = Math.Max(0, tipReward);
            AbandonSuspicionPenalty = Math.Max(0, abandonSuspicionPenalty);
        }
    }

    public sealed class NpcDialogueOption
    {
        public string Id { get; }
        public string PromptText { get; }
        public string ResponseText { get; }
        public int SuspicionDelta { get; }
        public bool GivesIntelHint { get; }
        public string HintText { get; }

        public NpcDialogueOption(
            string id,
            string promptText,
            string responseText,
            int suspicionDelta,
            bool givesIntelHint = false,
            string hintText = "")
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            PromptText = promptText ?? string.Empty;
            ResponseText = responseText ?? string.Empty;
            SuspicionDelta = suspicionDelta;
            GivesIntelHint = givesIntelHint;
            HintText = hintText ?? string.Empty;
        }
    }

    public sealed class NpcDialogueDefinition
    {
        public string NpcId { get; }
        public string DisplayName { get; }
        public string Role { get; }
        public string Greeting { get; }
        public IReadOnlyList<NpcDialogueOption> Options { get; }

        public NpcDialogueDefinition(
            string npcId,
            string displayName,
            string role,
            string greeting,
            IReadOnlyList<NpcDialogueOption> options)
        {
            NpcId = npcId ?? throw new ArgumentNullException(nameof(npcId));
            DisplayName = displayName ?? string.Empty;
            Role = role ?? string.Empty;
            Greeting = greeting ?? string.Empty;
            Options = options ?? Array.Empty<NpcDialogueOption>();
        }
    }

    public sealed class EventLevelDefinition
    {
        public EventTier Tier { get; }
        public string Id { get; }
        public string Title { get; }
        public string LocationInBogota { get; }
        public string Description { get; }
        public string MapPreviewSummary { get; }
        public int BasePay { get; }
        public int MinimumReputationRequired { get; }
        public int CameraCount { get; }
        public int GuardCount { get; }
        public int RequiredWaiterTasks { get; }
        public string BackpackHideoutName { get; }
        public IReadOnlyList<string> SpawnZones { get; }
        public IReadOnlyList<LootItemDefinition> LootPool { get; }
        public int MinRandomLootCount { get; }
        public int MaxRandomLootCount { get; }
        public IReadOnlyList<WaiterTaskDefinition> Tasks { get; }
        public IReadOnlyList<NpcDialogueDefinition> Dialogues { get; }

        public EventLevelDefinition(
            EventTier tier,
            string id,
            string title,
            string locationInBogota,
            string description,
            string mapPreviewSummary,
            int basePay,
            int minimumReputationRequired,
            int cameraCount,
            int guardCount,
            int requiredWaiterTasks,
            string backpackHideoutName,
            IReadOnlyList<string> spawnZones,
            IReadOnlyList<LootItemDefinition> lootPool,
            int minRandomLootCount,
            int maxRandomLootCount,
            IReadOnlyList<WaiterTaskDefinition> tasks,
            IReadOnlyList<NpcDialogueDefinition> dialogues)
        {
            Tier = tier;
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Title = title ?? id;
            LocationInBogota = locationInBogota ?? "Bogotá";
            Description = description ?? string.Empty;
            MapPreviewSummary = mapPreviewSummary ?? string.Empty;
            BasePay = Math.Max(0, basePay);
            MinimumReputationRequired = Math.Clamp(minimumReputationRequired, 0, 100);
            CameraCount = Math.Max(0, cameraCount);
            GuardCount = Math.Max(0, guardCount);
            RequiredWaiterTasks = Math.Max(1, requiredWaiterTasks);
            BackpackHideoutName = backpackHideoutName ?? "Cuarto de servicio";
            SpawnZones = spawnZones ?? new[] { "Salón principal" };
            LootPool = lootPool ?? Array.Empty<LootItemDefinition>();
            MinRandomLootCount = Math.Max(0, minRandomLootCount);
            MaxRandomLootCount = Math.Max(MinRandomLootCount, maxRandomLootCount);
            Tasks = tasks ?? Array.Empty<WaiterTaskDefinition>();
            Dialogues = dialogues ?? Array.Empty<NpcDialogueDefinition>();
        }
    }

    public sealed class JobOffer
    {
        public string OfferId { get; }
        public EventLevelDefinition LevelDefinition { get; }
        public OfferSource Source { get; }
        public float PayMultiplier { get; }
        public bool IsCleanShiftRecommended { get; }
        public IReadOnlyList<SpawnedLootInstance> PlannedLoot { get; }
        public string MapNotes { get; }

        public int EffectiveBasePay => (int)Math.Round(LevelDefinition.BasePay * PayMultiplier);

        public JobOffer(
            string offerId,
            EventLevelDefinition levelDefinition,
            OfferSource source,
            float payMultiplier,
            bool isCleanShiftRecommended,
            IReadOnlyList<SpawnedLootInstance> plannedLoot,
            string mapNotes)
        {
            OfferId = offerId ?? throw new ArgumentNullException(nameof(offerId));
            LevelDefinition = levelDefinition ?? throw new ArgumentNullException(nameof(levelDefinition));
            Source = source;
            PayMultiplier = Math.Max(0.1f, payMultiplier);
            IsCleanShiftRecommended = isCleanShiftRecommended;
            PlannedLoot = plannedLoot ?? Array.Empty<SpawnedLootInstance>();
            MapNotes = mapNotes ?? string.Empty;
        }
    }
}
