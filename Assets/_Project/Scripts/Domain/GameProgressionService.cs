using System;
using System.Collections.Generic;

namespace TicTac.Domain
{
    public sealed class GameProgressionService
    {
        private static readonly StatDelta PostponePersonalDelta = new StatDelta(0, -2, 0, -3);

        private readonly IReadOnlyList<ActConfiguration> _acts;
        private readonly LoanEvaluationService _loanEvaluationService;
        private readonly WeekendActivityService _weekendActivityService;

        public GameSessionState State { get; }

        public ActConfiguration CurrentActConfig => _acts[State.ActIndex];

        public GameProgressionService(
            IReadOnlyList<ActConfiguration> acts = null,
            PlayerStats? initialStats = null)
            : this(acts, initialStats ?? PlayerStats.CreateInitial(), 0)
        {
        }

        private GameProgressionService(
            IReadOnlyList<ActConfiguration> acts,
            PlayerStats initialStats,
            int startingActIndex)
        {
            _acts = acts ?? ActConfiguration.CreateDefaultActs();
            if (_acts.Count == 0)
            {
                throw new ArgumentException("At least one act configuration is required.", nameof(acts));
            }

            int safeIndex = Math.Max(0, Math.Min(_acts.Count - 1, startingActIndex));
            _loanEvaluationService = new LoanEvaluationService();
            _weekendActivityService = new WeekendActivityService();

            PlayerStats startStats = initialStats.WithMaxHealthCap(_acts[safeIndex].MaxHealthCap);
            State = new GameSessionState(startStats, _acts[safeIndex].Act);
            State.ActIndex = safeIndex;
        }

        public void ChooseWorkday(WorkdayChoice choice)
        {
            EnsureTimeRunning();
            if (State.CurrentDay == WorkWeekDay.Weekend)
            {
                throw new InvalidOperationException("Cannot choose a workday shift during the weekend.");
            }

            ActConfiguration act = CurrentActConfig;
            if (choice == WorkdayChoice.FullShift)
            {
                StatDelta payDelta = new StatDelta(
                    act.FullShiftDelta.PhysicalHealth,
                    act.FullShiftDelta.MentalHealth,
                    act.FullShiftDelta.Money + act.BaseFullShiftPay,
                    act.FullShiftDelta.Bonds);
                State.Stats = State.Stats.ApplyDelta(payDelta);
                State.FullDaysWorked++;
            }
            else
            {
                StatDelta skipDelta = new StatDelta(
                    act.SkipShiftDelta.PhysicalHealth,
                    act.SkipShiftDelta.MentalHealth,
                    act.SkipShiftDelta.Money + act.BaseSkipShiftPay,
                    act.SkipShiftDelta.Bonds);
                State.Stats = State.Stats.ApplyDelta(skipDelta);
                State.DaysSkipped++;
            }
        }

        public LoanEvaluationResult ResolveLoanCase(LoanCase loanCase, LoanDecision decision)
        {
            EnsureTimeRunning();
            LoanEvaluationResult result = _loanEvaluationService.Evaluate(loanCase, decision, CurrentActConfig);
            State.Stats = State.Stats.ApplyDelta(result.Delta);
            State.TotalCasesProcessed++;
            if (result.IsCorrect)
            {
                State.TotalCorrectCases++;
            }

            return result;
        }

        public void PostponePersonalItem(string title = "Carta personal")
        {
            EnsureTimeRunning();
            State.PostponedPersonalItems++;
            State.AddPostponedLetter(new PostponedLetterRecord(title, State.CurrentAct, State.ElapsedCalendarDays));
            State.Stats = State.Stats.ApplyDelta(PostponePersonalDelta);
        }

        public WorkWeekDay AdvanceDay()
        {
            EnsureTimeRunning();
            if (State.CurrentDay == WorkWeekDay.Weekend)
            {
                return WorkWeekDay.Weekend;
            }

            State.CurrentDay = (WorkWeekDay)((int)State.CurrentDay + 1);
            return State.CurrentDay;
        }

        public float ComputeEffectiveVisitChance()
        {
            if (State.IsTimeStopped)
            {
                return 0f;
            }

            float bondFactor = 0.4f + 0.6f * (State.Stats.Bonds / 100f);
            return CurrentActConfig.BaseRandomVisitChance * bondFactor;
        }

        public RandomEvent TryTriggerRandomEvent(
            double roll01,
            IReadOnlyList<RandomEvent> pool,
            int selectionIndex)
        {
            if (State.IsTimeStopped || pool == null || pool.Count == 0)
            {
                return null;
            }

            if (roll01 >= ComputeEffectiveVisitChance())
            {
                return null;
            }

            List<RandomEvent> eligible = new List<RandomEvent>();
            for (int i = 0; i < pool.Count; i++)
            {
                RandomEvent candidate = pool[i];
                if (candidate != null && candidate.IsEligibleFor(State.CurrentAct))
                {
                    eligible.Add(candidate);
                }
            }

            if (eligible.Count == 0)
            {
                return null;
            }

            int safeIndex = Math.Abs(selectionIndex) % eligible.Count;
            RandomEvent triggered = eligible[safeIndex];
            State.Stats = State.Stats.ApplyDelta(triggered.Delta);
            return triggered;
        }

        public void CompleteWeekend(WeekendActivity chosenActivity)
        {
            EnsureTimeRunning();
            if (State.CurrentDay != WorkWeekDay.Weekend)
            {
                throw new InvalidOperationException("Cannot complete the weekend before Friday ends.");
            }

            State.LastActTransition = null;
            ActConfiguration finishingAct = CurrentActConfig;
            if (chosenActivity != null)
            {
                State.Stats = _weekendActivityService.Apply(State.Stats, chosenActivity);
            }

            State.Stats = State.Stats.ApplyDelta(new StatDelta(0, 0, -finishingAct.WeeklyLivingCost, 0));
            State.ElapsedCalendarDays += finishingAct.CalendarDaysPerWeekJump;
            State.CurrentDay = WorkWeekDay.Monday;

            if (State.WeekInAct < finishingAct.WeeksInAct)
            {
                State.WeekInAct++;
                return;
            }

            if (State.ActIndex + 1 < _acts.Count)
            {
                State.ActIndex++;
                State.WeekInAct = 1;
                ActConfiguration nextAct = _acts[State.ActIndex];
                State.CurrentAct = nextAct.Act;
                State.Stats = State.Stats.WithMaxHealthCap(nextAct.MaxHealthCap);
                State.LastActTransition = new ActTransitionInfo(
                    finishingAct.Act,
                    nextAct.Act,
                    nextAct.MaxHealthCap,
                    State.ElapsedCalendarDays);
                return;
            }

            State.IsTimeStopped = true;
        }

        public EndingVariant EvaluateEnding()
        {
            PlayerStats stats = State.Stats;
            if (stats.PhysicalHealth <= 25 || stats.MentalHealth <= 25)
            {
                return EndingVariant.WornMachine;
            }

            if (stats.Money >= 400 && stats.Bonds <= 45)
            {
                return EndingVariant.GoldenArchive;
            }

            if (State.DaysSkipped >= State.FullDaysWorked || stats.Bonds >= 55)
            {
                return EndingVariant.LateAttempt;
            }

            return stats.Money >= 250 ? EndingVariant.GoldenArchive : EndingVariant.WornMachine;
        }

        public GameSaveSnapshot CreateSnapshot(
            int highestUnlockedActIndex,
            int caseCursor,
            int eventCursor,
            int letterCursor)
        {
            PostponedLetterDto[] letterDtos = new PostponedLetterDto[State.PostponedLetters.Count];
            for (int i = 0; i < State.PostponedLetters.Count; i++)
            {
                PostponedLetterRecord record = State.PostponedLetters[i];
                letterDtos[i] = new PostponedLetterDto
                {
                    title = record.Title,
                    actIndex = (int)record.Act,
                    elapsedCalendarDays = record.ElapsedCalendarDays
                };
            }

            return new GameSaveSnapshot
            {
                schemaVersion = 1,
                actIndex = State.ActIndex,
                weekInAct = State.WeekInAct,
                currentDay = (int)State.CurrentDay,
                elapsedCalendarDays = State.ElapsedCalendarDays,
                totalCasesProcessed = State.TotalCasesProcessed,
                totalCorrectCases = State.TotalCorrectCases,
                fullDaysWorked = State.FullDaysWorked,
                daysSkipped = State.DaysSkipped,
                postponedPersonalItems = State.PostponedPersonalItems,
                physicalHealth = State.Stats.PhysicalHealth,
                mentalHealth = State.Stats.MentalHealth,
                money = State.Stats.Money,
                bonds = State.Stats.Bonds,
                maxHealthCap = State.Stats.MaxHealthCap,
                isTimeStopped = State.IsTimeStopped,
                highestUnlockedActIndex = Math.Max(highestUnlockedActIndex, State.ActIndex),
                caseCursor = Math.Max(0, caseCursor),
                eventCursor = Math.Max(0, eventCursor),
                letterCursor = Math.Max(0, letterCursor),
                postponedLetters = letterDtos
            };
        }

        public static GameProgressionService FromSnapshot(
            GameSaveSnapshot snapshot,
            IReadOnlyList<ActConfiguration> acts = null)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            IReadOnlyList<ActConfiguration> resolvedActs = acts ?? ActConfiguration.CreateDefaultActs();
            if (resolvedActs.Count == 0)
            {
                throw new ArgumentException("At least one act configuration is required.", nameof(acts));
            }

            int clampedActIndex = Math.Max(0, Math.Min(resolvedActs.Count - 1, snapshot.actIndex));
            ActConfiguration activeAct = resolvedActs[clampedActIndex];
            int clampedWeek = Math.Max(1, Math.Min(activeAct.WeeksInAct, snapshot.weekInAct));
            int clampedDay = Math.Max((int)WorkWeekDay.Monday, Math.Min((int)WorkWeekDay.Weekend, snapshot.currentDay));

            PlayerStats restoredStats = new PlayerStats(
                physicalHealth: snapshot.physicalHealth,
                mentalHealth: snapshot.mentalHealth,
                money: snapshot.money,
                bonds: snapshot.bonds,
                maxHealthCap: activeAct.MaxHealthCap);

            GameProgressionService service = new GameProgressionService(resolvedActs, restoredStats, clampedActIndex);
            service.State.WeekInAct = clampedWeek;
            service.State.CurrentDay = (WorkWeekDay)clampedDay;
            service.State.ElapsedCalendarDays = Math.Max(0, snapshot.elapsedCalendarDays);
            service.State.TotalCasesProcessed = Math.Max(0, snapshot.totalCasesProcessed);
            service.State.TotalCorrectCases = Math.Max(0, snapshot.totalCorrectCases);
            service.State.FullDaysWorked = Math.Max(0, snapshot.fullDaysWorked);
            service.State.DaysSkipped = Math.Max(0, snapshot.daysSkipped);
            service.State.PostponedPersonalItems = Math.Max(0, snapshot.postponedPersonalItems);
            service.State.IsTimeStopped = snapshot.isTimeStopped;

            if (snapshot.postponedLetters != null)
            {
                for (int i = 0; i < snapshot.postponedLetters.Length; i++)
                {
                    PostponedLetterDto dto = snapshot.postponedLetters[i];
                    if (dto == null)
                    {
                        continue;
                    }

                    int safeAct = Math.Max((int)SeasonAct.Spring, Math.Min((int)SeasonAct.Winter, dto.actIndex));
                    service.State.AddPostponedLetter(new PostponedLetterRecord(
                        dto.title,
                        (SeasonAct)safeAct,
                        Math.Max(0, dto.elapsedCalendarDays)));
                }
            }

            return service;
        }

        public static GameProgressionService StartAtAct(
            SeasonAct startingAct,
            IReadOnlyList<ActConfiguration> acts = null)
        {
            IReadOnlyList<ActConfiguration> resolvedActs = acts ?? ActConfiguration.CreateDefaultActs();
            int targetIndex = 0;
            for (int i = 0; i < resolvedActs.Count; i++)
            {
                if (resolvedActs[i].Act == startingAct)
                {
                    targetIndex = i;
                    break;
                }
            }

            ActConfiguration actConfig = resolvedActs[targetIndex];
            int startingMoney = 120 + (int)startingAct * 40;
            int startingBonds = Math.Max(30, 80 - (int)startingAct * 15);
            int elapsedDays;
            switch (startingAct)
            {
                case SeasonAct.Summer:
                    elapsedDays = 14;
                    break;
                case SeasonAct.Autumn:
                    elapsedDays = 42;
                    break;
                case SeasonAct.Winter:
                    elapsedDays = 222;
                    break;
                default:
                    elapsedDays = 0;
                    break;
            }

            PlayerStats stats = new PlayerStats(
                physicalHealth: actConfig.MaxHealthCap,
                mentalHealth: actConfig.MaxHealthCap,
                money: startingMoney,
                bonds: startingBonds,
                maxHealthCap: actConfig.MaxHealthCap);

            GameProgressionService service = new GameProgressionService(resolvedActs, stats, targetIndex);
            service.State.WeekInAct = 1;
            service.State.CurrentDay = WorkWeekDay.Monday;
            service.State.ElapsedCalendarDays = elapsedDays;
            return service;
        }

        private void EnsureTimeRunning()
        {
            if (State.IsTimeStopped)
            {
                throw new InvalidOperationException("Time has stopped. No further actions can be taken.");
            }
        }
    }
}
