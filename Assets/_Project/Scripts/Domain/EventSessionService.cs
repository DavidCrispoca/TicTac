using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public enum EventLogCategory
    {
        Service,
        Theft,
        Stash,
        Dialogue,
        Alert
    }

    public sealed class EventLogEntry
    {
        public string ClockTime { get; }
        public EventLogCategory Category { get; }
        public string Title { get; }
        public string Detail { get; }

        public EventLogEntry(string clockTime, EventLogCategory category, string title, string detail)
        {
            ClockTime = clockTime ?? "20:00";
            Category = category;
            Title = title ?? string.Empty;
            Detail = detail ?? string.Empty;
        }
    }

    public sealed class EventOutcome
    {
        public bool WasCleanShift { get; }
        public bool WasCaught { get; }
        public DetectionSource? ExpulsionSource { get; }
        public string ExpulsionReason { get; }
        public int CompletedTasks { get; }
        public int AbandonedTasks { get; }
        public IReadOnlyList<LootItemDefinition> StashedLoot { get; }
        public int EarnedPay { get; }
        public int TipsEarned { get; }
        public int ReputationDelta { get; }
        public int SuspicionDelta { get; }
        public string FinalClockTime { get; }
        public int StolenCount { get; }
        public IReadOnlyList<LootItemDefinition> ConfiscatedLoot { get; }
        public IReadOnlyList<string> CollectedHints { get; }
        public IReadOnlyList<EventLogEntry> ActivityLog { get; }

        public EventOutcome(
            bool wasCleanShift,
            bool wasCaught,
            DetectionSource? expulsionSource,
            string expulsionReason,
            int completedTasks,
            int abandonedTasks,
            IReadOnlyList<LootItemDefinition> stashedLoot,
            int earnedPay,
            int tipsEarned,
            int reputationDelta,
            int suspicionDelta,
            string finalClockTime = "20:00",
            int stolenCount = 0,
            IReadOnlyList<LootItemDefinition> confiscatedLoot = null,
            IReadOnlyList<string> collectedHints = null,
            IReadOnlyList<EventLogEntry> activityLog = null)
        {
            WasCleanShift = wasCleanShift;
            WasCaught = wasCaught;
            ExpulsionSource = expulsionSource;
            ExpulsionReason = expulsionReason ?? string.Empty;
            CompletedTasks = completedTasks;
            AbandonedTasks = abandonedTasks;
            StashedLoot = stashedLoot ?? Array.Empty<LootItemDefinition>();
            EarnedPay = earnedPay;
            TipsEarned = tipsEarned;
            ReputationDelta = reputationDelta;
            SuspicionDelta = suspicionDelta;
            FinalClockTime = string.IsNullOrWhiteSpace(finalClockTime) ? "20:00" : finalClockTime;
            StolenCount = stolenCount;
            ConfiscatedLoot = confiscatedLoot ?? Array.Empty<LootItemDefinition>();
            CollectedHints = collectedHints ?? Array.Empty<string>();
            ActivityLog = activityLog ?? Array.Empty<EventLogEntry>();
        }
    }

    public sealed class EventSessionService
    {
        private readonly List<SpawnedLootInstance> _carriedLoot = new List<SpawnedLootInstance>();
        private readonly List<SpawnedLootInstance> _stashedLoot = new List<SpawnedLootInstance>();
        private readonly List<LootItemDefinition> _confiscatedLoot = new List<LootItemDefinition>();
        private readonly List<string> _collectedHints = new List<string>();
        private readonly List<EventLogEntry> _activityLog = new List<EventLogEntry>();
        private int _stolenCount;
        private int _sessionSuspicion;
        private int _tipsEarned;
        private int _reputationDelta;

        public JobOffer Offer { get; }
        public int PocketCapacity { get; }
        public int BackpackCapacity { get; }
        public IReadOnlyList<SpawnedLootInstance> CarriedLoot => _carriedLoot;
        public IReadOnlyList<SpawnedLootInstance> StashedLoot => _stashedLoot;
        public IReadOnlyList<string> CollectedHints => _collectedHints;
        public int CompletedTasks { get; private set; }
        public int AbandonedTasks { get; private set; }
        public int SessionSuspicion => _sessionSuspicion;
        public int TipsEarned => _tipsEarned;
        public float ElapsedSeconds { get; private set; }
        public string FormattedClockTime => SpawnedLootInstance.FormatNightClock(ElapsedSeconds);
        public bool WasCaught { get; private set; }
        public bool IsExpelled { get; private set; }
        public DetectionSource? ExpulsionSource { get; private set; }
        public string ExpulsionReason { get; private set; } = string.Empty;

        public void AdvanceTime(float deltaSeconds)
        {
            if (deltaSeconds > 0f && !IsExpelled)
            {
                ElapsedSeconds += deltaSeconds;
            }
        }

        public IReadOnlyList<SpawnedLootInstance> GetNewlyAppearedLoot(float previousElapsedSeconds)
        {
            List<SpawnedLootInstance> appeared = null;
            for (int i = 0; i < Offer.PlannedLoot.Count; i++)
            {
                SpawnedLootInstance item = Offer.PlannedLoot[i];
                if (item.IsAvailableToSteal &&
                    item.AppearAtSeconds > previousElapsedSeconds &&
                    item.AppearAtSeconds <= ElapsedSeconds)
                {
                    if (appeared == null)
                    {
                        appeared = new List<SpawnedLootInstance>();
                    }

                    appeared.Add(item);
                }
            }

            return appeared ?? (IReadOnlyList<SpawnedLootInstance>)Array.Empty<SpawnedLootInstance>();
        }

        public bool CanCarryMore => _carriedLoot.Count < PocketCapacity;
        public int RemainingBackpackSpace => Math.Max(0, BackpackCapacity - _stashedLoot.Count);

        public EventSessionService(JobOffer offer, int pocketCapacity, int backpackCapacity)
        {
            Offer = offer ?? throw new ArgumentNullException(nameof(offer));
            PocketCapacity = Math.Max(1, pocketCapacity);
            BackpackCapacity = Math.Max(1, backpackCapacity);
        }

        public bool TryStealLoot(
            string lootInstanceId,
            bool inFrontOfNpc,
            bool minigameSucceeded,
            out string feedback)
        {
            if (IsExpelled)
            {
                feedback = "Has sido expulsado del evento.";
                return false;
            }

            if (!CanCarryMore)
            {
                feedback = $"Bolsillos llenos ({_carriedLoot.Count}/{PocketCapacity}). Guarda el botín en la mochila.";
                return false;
            }

            SpawnedLootInstance target = FindLootInstance(lootInstanceId);
            if (target == null || !target.IsAvailableToSteal)
            {
                feedback = "Este objeto ya no está disponible.";
                return false;
            }

            if (ElapsedSeconds < target.AppearAtSeconds)
            {
                feedback = $"Este objeto aparecerá a las {target.ScheduledTimeLabel}.";
                return false;
            }

            if (inFrontOfNpc && !minigameSucceeded)
            {
                RegisterDetection(DetectionSource.Guest, $"Te sorprendieron intentando robar: {target.Definition.DisplayName}.");
                feedback = ExpulsionReason;
                return false;
            }

            target.IsCarried = true;
            _carriedLoot.Add(target);
            _stolenCount++;

            if (inFrontOfNpc)
            {
                _sessionSuspicion += 8;
                feedback = $"Robaste {target.Definition.DisplayName} frente a un invitado. Riesgo elevado.";
            }
            else
            {
                _sessionSuspicion += 4;
                feedback = $"Robaste {target.Definition.DisplayName} en sigilo ({_carriedLoot.Count}/{PocketCapacity}).";
            }

            RecordEvent(
                EventLogCategory.Theft,
                target.Definition.DisplayName,
                $"{(inFrontOfNpc ? "Frente a invitado" : "En sigilo")} · ${target.Definition.Value:N0}");

            return true;
        }

        public int StashCarriedLootInBackpack(out string feedback)
        {
            if (IsExpelled)
            {
                feedback = "No puedes usar la mochila tras ser expulsado.";
                return 0;
            }

            if (_carriedLoot.Count == 0)
            {
                feedback = "No llevas objetos en los bolsillos.";
                return 0;
            }

            int stashedNow = 0;
            while (_carriedLoot.Count > 0 && _stashedLoot.Count < BackpackCapacity)
            {
                SpawnedLootInstance item = _carriedLoot[0];
                _carriedLoot.RemoveAt(0);
                item.IsCarried = false;
                item.IsStashedInBackpack = true;
                _stashedLoot.Add(item);
                stashedNow++;
            }

            if (stashedNow > 0)
            {
                RecordEvent(
                    EventLogCategory.Stash,
                    $"Guardado en {Offer.LevelDefinition.BackpackHideoutName}",
                    $"{stashedNow} objeto(s)");
            }

            if (_carriedLoot.Count > 0)
            {
                feedback = $"Guardaste {stashedNow} objeto(s). Mochila llena ({_stashedLoot.Count}/{BackpackCapacity}).";
            }
            else
            {
                feedback = $"Guardaste {stashedNow} objeto(s) en la mochila ({_stashedLoot.Count}/{BackpackCapacity}).";
            }

            return stashedNow;
        }

        public void CompleteWaiterTask(WaiterTaskDefinition task)
        {
            if (task == null || IsExpelled)
            {
                return;
            }

            CompletedTasks++;
            _reputationDelta += task.ReputationReward;
            _tipsEarned += task.TipReward;
            RecordEvent(
                EventLogCategory.Service,
                task.Description,
                $"+${task.TipReward:N0} propina · Rep +{task.ReputationReward}");
        }

        public void AbandonWaiterTask(WaiterTaskDefinition task)
        {
            if (task == null || IsExpelled)
            {
                return;
            }

            AbandonedTasks++;
            _reputationDelta -= Math.Max(4, task.ReputationReward);
            _sessionSuspicion += task.AbandonSuspicionPenalty;
            RecordEvent(
                EventLogCategory.Alert,
                $"Tarea abandonada: {task.Description}",
                $"Sospecha +{task.AbandonSuspicionPenalty}");

            if (_sessionSuspicion >= 100)
            {
                RegisterDetection(DetectionSource.Guard, "Abandonaste demasiadas tareas y el encargado alertó a seguridad.");
            }
        }

        public string ApplyDialogueOption(NpcDialogueOption option)
        {
            if (option == null || IsExpelled)
            {
                return string.Empty;
            }

            _sessionSuspicion = Math.Max(0, _sessionSuspicion + option.SuspicionDelta);

            if (option.GivesIntelHint && !string.IsNullOrWhiteSpace(option.HintText))
            {
                if (!_collectedHints.Contains(option.HintText))
                {
                    _collectedHints.Add(option.HintText);
                }
            }

            string detail = BuildDialogueDetail(option);
            RecordEvent(EventLogCategory.Dialogue, option.PromptText, detail);

            if (option.SuspicionDelta >= 25 || _sessionSuspicion >= 100)
            {
                RegisterDetection(
                    DetectionSource.SuspiciousDialogue,
                    "Tu conversación levantó demasiadas sospechas y llamaron a seguridad.");
            }

            return option.ResponseText;
        }

        public void RegisterDetection(DetectionSource source, string reason = null)
        {
            if (IsExpelled)
            {
                return;
            }

            WasCaught = true;
            IsExpelled = true;
            ExpulsionSource = source;
            ExpulsionReason = string.IsNullOrWhiteSpace(reason)
                ? DefaultReasonFor(source)
                : reason;

            for (int i = 0; i < _carriedLoot.Count; i++)
            {
                _confiscatedLoot.Add(_carriedLoot[i].Definition);
                _carriedLoot[i].IsCarried = false;
                _carriedLoot[i].IsLost = true;
            }

            _carriedLoot.Clear();
            _sessionSuspicion += 30;
            _reputationDelta -= 18;
            RecordEvent(EventLogCategory.Alert, ExpulsionReason, "Expulsado del evento");
        }

        public EventOutcome BuildOutcome()
        {
            bool wasCleanShift = !WasCaught && _stolenCount == 0 && CompletedTasks >= Offer.LevelDefinition.RequiredWaiterTasks;

            int earnedPay = WasCaught
                ? 0
                : Offer.EffectiveBasePay;
            int earnedTips = WasCaught ? 0 : _tipsEarned;

            int finalSuspicionDelta;
            if (WasCaught)
            {
                finalSuspicionDelta = Math.Max(30, _sessionSuspicion);
            }
            else if (wasCleanShift)
            {
                finalSuspicionDelta = Math.Min(-20, -25 + _sessionSuspicion);
            }
            else
            {
                int theftTrace = _stolenCount * 6;
                finalSuspicionDelta = theftTrace + _sessionSuspicion;
            }

            int finalReputationDelta = _reputationDelta;
            if (wasCleanShift)
            {
                finalReputationDelta += 8;
            }
            else if (!WasCaught && CompletedTasks >= Offer.LevelDefinition.RequiredWaiterTasks)
            {
                finalReputationDelta += 4;
            }
            else if (!WasCaught && CompletedTasks < Offer.LevelDefinition.RequiredWaiterTasks)
            {
                finalReputationDelta -= 6;
            }

            List<LootItemDefinition> stashedDefs = new List<LootItemDefinition>(_stashedLoot.Count);
            if (!WasCaught)
            {
                for (int i = 0; i < _stashedLoot.Count; i++)
                {
                    stashedDefs.Add(_stashedLoot[i].Definition);
                }
            }

            return new EventOutcome(
                wasCleanShift: wasCleanShift,
                wasCaught: WasCaught,
                expulsionSource: ExpulsionSource,
                expulsionReason: ExpulsionReason,
                completedTasks: CompletedTasks,
                abandonedTasks: AbandonedTasks,
                stashedLoot: stashedDefs,
                earnedPay: earnedPay,
                tipsEarned: earnedTips,
                reputationDelta: finalReputationDelta,
                suspicionDelta: finalSuspicionDelta,
                finalClockTime: FormattedClockTime,
                stolenCount: _stolenCount,
                confiscatedLoot: _confiscatedLoot.ToArray(),
                collectedHints: _collectedHints.ToArray(),
                activityLog: _activityLog.ToArray());
        }

        private void RecordEvent(EventLogCategory category, string title, string detail)
        {
            _activityLog.Add(new EventLogEntry(FormattedClockTime, category, title, detail));
        }

        private static string BuildDialogueDetail(NpcDialogueOption option)
        {
            List<string> parts = new List<string>(2);
            if (option.SuspicionDelta != 0)
            {
                parts.Add($"Sospecha {option.SuspicionDelta:+0;-0;0}");
            }

            if (option.GivesIntelHint)
            {
                parts.Add("Pista obtenida");
            }

            return parts.Count > 0 ? string.Join(" · ", parts) : "Sin impacto";
        }

        private SpawnedLootInstance FindLootInstance(string lootInstanceId)
        {
            for (int i = 0; i < Offer.PlannedLoot.Count; i++)
            {
                if (Offer.PlannedLoot[i].InstanceId == lootInstanceId)
                {
                    return Offer.PlannedLoot[i];
                }
            }

            return null;
        }

        private static string DefaultReasonFor(DetectionSource source)
        {
            return source switch
            {
                DetectionSource.Camera => "Una cámara de seguridad registró tu movimiento.",
                DetectionSource.Guard => "Un guardia te sorprendió con el botín.",
                DetectionSource.Guest => "Un invitado te descubrió robando.",
                DetectionSource.SuspiciousDialogue => "Un comentario imprudente alertó al anfitrión.",
                _ => "Fuiste descubierto y expulsado del evento."
            };
        }
    }
}
