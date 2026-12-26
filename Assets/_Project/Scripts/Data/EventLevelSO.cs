using System;
using System.Collections.Generic;
using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Data
{
    [Serializable]
    public sealed class LootEntryData
    {
        public string id;
        public string displayName;
        public int value;
        public LootRarity rarity;
        public StealMinigameType minigameType;
        [Range(1, 5)] public int minigameDifficulty = 1;
    }

    [Serializable]
    public sealed class WaiterTaskEntryData
    {
        public string id;
        public string description;
        public float timeLimitSeconds = 30f;
        public int reputationReward = 5;
        public int tipReward = 40;
        public int abandonSuspicionPenalty = 10;
    }

    [Serializable]
    public sealed class DialogueOptionEntryData
    {
        public string id;
        public string promptText;
        [TextArea(2, 4)] public string responseText;
        public int suspicionDelta;
        public bool givesIntelHint;
        public string hintText;
    }

    [Serializable]
    public sealed class NpcDialogueEntryData
    {
        public string npcId;
        public string displayName;
        public string role;
        [TextArea(2, 4)] public string greeting;
        public List<DialogueOptionEntryData> options = new List<DialogueOptionEntryData>();
    }

    [CreateAssetMenu(fileName = "EventLevel", menuName = "El Servicio/Event Level")]
    public sealed class EventLevelSO : ScriptableObject
    {
        public EventTier tier = EventTier.FamilyEvent;
        public string id;
        public string title;
        public string locationInBogota;
        [TextArea(2, 4)] public string description;
        [TextArea(2, 4)] public string mapPreviewSummary;
        public int basePay;
        [Range(0, 100)] public int minimumReputationRequired;
        public int cameraCount;
        public int guardCount;
        public int requiredWaiterTasks = 2;
        public string backpackHideoutName;
        public List<string> spawnZones = new List<string>();
        public int minRandomLootCount = 3;
        public int maxRandomLootCount = 5;
        public List<LootEntryData> lootPool = new List<LootEntryData>();
        public List<WaiterTaskEntryData> tasks = new List<WaiterTaskEntryData>();
        public List<NpcDialogueEntryData> dialogues = new List<NpcDialogueEntryData>();

        public void ApplyFromDomain(EventLevelDefinition level)
        {
            if (level == null)
            {
                return;
            }

            tier = level.Tier;
            id = level.Id;
            title = level.Title;
            locationInBogota = level.LocationInBogota;
            description = level.Description;
            mapPreviewSummary = level.MapPreviewSummary;
            basePay = level.BasePay;
            minimumReputationRequired = level.MinimumReputationRequired;
            cameraCount = level.CameraCount;
            guardCount = level.GuardCount;
            requiredWaiterTasks = level.RequiredWaiterTasks;
            backpackHideoutName = level.BackpackHideoutName;
            spawnZones = new List<string>(level.SpawnZones);
            minRandomLootCount = level.MinRandomLootCount;
            maxRandomLootCount = level.MaxRandomLootCount;

            lootPool = new List<LootEntryData>();
            for (int i = 0; i < level.LootPool.Count; i++)
            {
                LootItemDefinition item = level.LootPool[i];
                lootPool.Add(new LootEntryData
                {
                    id = item.Id,
                    displayName = item.DisplayName,
                    value = item.Value,
                    rarity = item.Rarity,
                    minigameType = item.MinigameType,
                    minigameDifficulty = item.MinigameDifficulty
                });
            }

            tasks = new List<WaiterTaskEntryData>();
            for (int i = 0; i < level.Tasks.Count; i++)
            {
                WaiterTaskDefinition task = level.Tasks[i];
                tasks.Add(new WaiterTaskEntryData
                {
                    id = task.Id,
                    description = task.Description,
                    timeLimitSeconds = task.TimeLimitSeconds,
                    reputationReward = task.ReputationReward,
                    tipReward = task.TipReward,
                    abandonSuspicionPenalty = task.AbandonSuspicionPenalty
                });
            }

            dialogues = new List<NpcDialogueEntryData>();
            for (int i = 0; i < level.Dialogues.Count; i++)
            {
                NpcDialogueDefinition dlg = level.Dialogues[i];
                NpcDialogueEntryData entry = new NpcDialogueEntryData
                {
                    npcId = dlg.NpcId,
                    displayName = dlg.DisplayName,
                    role = dlg.Role,
                    greeting = dlg.Greeting,
                    options = new List<DialogueOptionEntryData>()
                };

                for (int j = 0; j < dlg.Options.Count; j++)
                {
                    NpcDialogueOption opt = dlg.Options[j];
                    entry.options.Add(new DialogueOptionEntryData
                    {
                        id = opt.Id,
                        promptText = opt.PromptText,
                        responseText = opt.ResponseText,
                        suspicionDelta = opt.SuspicionDelta,
                        givesIntelHint = opt.GivesIntelHint,
                        hintText = opt.HintText
                    });
                }

                dialogues.Add(entry);
            }
        }

        public EventLevelDefinition ToDomain()
        {
            List<LootItemDefinition> pool = new List<LootItemDefinition>(lootPool.Count);
            for (int i = 0; i < lootPool.Count; i++)
            {
                LootEntryData entry = lootPool[i];
                pool.Add(new LootItemDefinition(
                    entry.id,
                    entry.displayName,
                    entry.value,
                    tier,
                    entry.rarity,
                    entry.minigameType,
                    entry.minigameDifficulty));
            }

            List<WaiterTaskDefinition> taskDefs = new List<WaiterTaskDefinition>(tasks.Count);
            for (int i = 0; i < tasks.Count; i++)
            {
                WaiterTaskEntryData t = tasks[i];
                taskDefs.Add(new WaiterTaskDefinition(
                    t.id,
                    t.description,
                    t.timeLimitSeconds,
                    t.reputationReward,
                    t.tipReward,
                    t.abandonSuspicionPenalty));
            }

            List<NpcDialogueDefinition> dialogueDefs = new List<NpcDialogueDefinition>(dialogues.Count);
            for (int i = 0; i < dialogues.Count; i++)
            {
                NpcDialogueEntryData d = dialogues[i];
                List<NpcDialogueOption> optionDefs = new List<NpcDialogueOption>(d.options.Count);
                for (int j = 0; j < d.options.Count; j++)
                {
                    DialogueOptionEntryData o = d.options[j];
                    optionDefs.Add(new NpcDialogueOption(
                        o.id,
                        o.promptText,
                        o.responseText,
                        o.suspicionDelta,
                        o.givesIntelHint,
                        o.hintText));
                }

                dialogueDefs.Add(new NpcDialogueDefinition(
                    d.npcId,
                    d.displayName,
                    d.role,
                    d.greeting,
                    optionDefs));
            }

            return new EventLevelDefinition(
                tier,
                id,
                title,
                locationInBogota,
                description,
                mapPreviewSummary,
                basePay,
                minimumReputationRequired,
                cameraCount,
                guardCount,
                requiredWaiterTasks,
                backpackHideoutName,
                spawnZones,
                pool,
                minRandomLootCount,
                maxRandomLootCount,
                taskDefs,
                dialogueDefs);
        }
    }
}
