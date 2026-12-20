using System;
using System.Collections.Generic;

namespace TicTac.Domain
{
    public sealed class ActConfiguration
    {
        public SeasonAct Act { get; }
        public int WeeksInAct { get; }
        public float DayDurationSeconds { get; }
        public int MaxHealthCap { get; }
        public float BaseRandomVisitChance { get; }
        public int CalendarDaysPerWeekJump { get; }
        public int BaseFullShiftPay { get; }
        public int BaseSkipShiftPay { get; }
        public int CorrectCaseBonus { get; }
        public int WrongCasePenalty { get; }
        public int WeeklyLivingCost { get; }
        public StatDelta FullShiftDelta { get; }
        public StatDelta SkipShiftDelta { get; }
        public IReadOnlyList<LoanDecision> EnabledDecisions { get; }

        public ActConfiguration(
            SeasonAct act,
            int weeksInAct,
            float dayDurationSeconds,
            int maxHealthCap,
            float baseRandomVisitChance,
            int calendarDaysPerWeekJump,
            int baseFullShiftPay,
            int baseSkipShiftPay,
            int correctCaseBonus,
            int wrongCasePenalty,
            int weeklyLivingCost,
            StatDelta fullShiftDelta,
            StatDelta skipShiftDelta,
            IReadOnlyList<LoanDecision> enabledDecisions)
        {
            if (weeksInAct <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weeksInAct), "Weeks in act must be positive.");
            }

            if (dayDurationSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(dayDurationSeconds), "Day duration must be positive.");
            }

            Act = act;
            WeeksInAct = weeksInAct;
            DayDurationSeconds = dayDurationSeconds;
            MaxHealthCap = Math.Max(10, Math.Min(100, maxHealthCap));
            BaseRandomVisitChance = Math.Max(0f, Math.Min(1f, baseRandomVisitChance));
            CalendarDaysPerWeekJump = Math.Max(1, calendarDaysPerWeekJump);
            BaseFullShiftPay = Math.Max(0, baseFullShiftPay);
            BaseSkipShiftPay = Math.Max(0, baseSkipShiftPay);
            CorrectCaseBonus = Math.Max(0, correctCaseBonus);
            WrongCasePenalty = Math.Max(0, wrongCasePenalty);
            WeeklyLivingCost = Math.Max(0, weeklyLivingCost);
            FullShiftDelta = fullShiftDelta;
            SkipShiftDelta = skipShiftDelta;
            EnabledDecisions = enabledDecisions ?? Array.Empty<LoanDecision>();
        }

        public bool IsDecisionEnabled(LoanDecision decision)
        {
            for (int i = 0; i < EnabledDecisions.Count; i++)
            {
                if (EnabledDecisions[i] == decision)
                {
                    return true;
                }
            }

            return false;
        }

        public static IReadOnlyList<ActConfiguration> CreateDefaultActs()
        {
            return new List<ActConfiguration>
            {
                new ActConfiguration(
                    act: SeasonAct.Spring,
                    weeksInAct: 2,
                    dayDurationSeconds: 150f,
                    maxHealthCap: 100,
                    baseRandomVisitChance: 0.65f,
                    calendarDaysPerWeekJump: 7,
                    baseFullShiftPay: 45,
                    baseSkipShiftPay: 15,
                    correctCaseBonus: 12,
                    wrongCasePenalty: 8,
                    weeklyLivingCost: 60,
                    fullShiftDelta: new StatDelta(-6, -5, 0, -2),
                    skipShiftDelta: new StatDelta(2, 3, 0, 1),
                    enabledDecisions: new[]
                    {
                        LoanDecision.Approve,
                        LoanDecision.Deny,
                        LoanDecision.ReturnForCorrection
                    }),
                new ActConfiguration(
                    act: SeasonAct.Summer,
                    weeksInAct: 2,
                    dayDurationSeconds: 120f,
                    maxHealthCap: 90,
                    baseRandomVisitChance: 0.45f,
                    calendarDaysPerWeekJump: 14,
                    baseFullShiftPay: 60,
                    baseSkipShiftPay: 18,
                    correctCaseBonus: 16,
                    wrongCasePenalty: 12,
                    weeklyLivingCost: 95,
                    fullShiftDelta: new StatDelta(-9, -8, 0, -4),
                    skipShiftDelta: new StatDelta(2, 2, 0, 0),
                    enabledDecisions: new[]
                    {
                        LoanDecision.Approve,
                        LoanDecision.Deny,
                        LoanDecision.EscalateToSuperior,
                        LoanDecision.ReturnForCorrection
                    }),
                new ActConfiguration(
                    act: SeasonAct.Autumn,
                    weeksInAct: 2,
                    dayDurationSeconds: 85f,
                    maxHealthCap: 75,
                    baseRandomVisitChance: 0.22f,
                    calendarDaysPerWeekJump: 90,
                    baseFullShiftPay: 75,
                    baseSkipShiftPay: 20,
                    correctCaseBonus: 18,
                    wrongCasePenalty: 16,
                    weeklyLivingCost: 120,
                    fullShiftDelta: new StatDelta(-12, -11, 0, -6),
                    skipShiftDelta: new StatDelta(1, 1, 0, -1),
                    enabledDecisions: new[]
                    {
                        LoanDecision.Approve,
                        LoanDecision.Deny,
                        LoanDecision.EscalateToSuperior,
                        LoanDecision.ReturnForCorrection
                    }),
                new ActConfiguration(
                    act: SeasonAct.Winter,
                    weeksInAct: 1,
                    dayDurationSeconds: 50f,
                    maxHealthCap: 55,
                    baseRandomVisitChance: 0.08f,
                    calendarDaysPerWeekJump: 365,
                    baseFullShiftPay: 80,
                    baseSkipShiftPay: 15,
                    correctCaseBonus: 15,
                    wrongCasePenalty: 20,
                    weeklyLivingCost: 130,
                    fullShiftDelta: new StatDelta(-15, -14, 0, -8),
                    skipShiftDelta: new StatDelta(0, 0, 0, -2),
                    enabledDecisions: new[]
                    {
                        LoanDecision.Approve,
                        LoanDecision.Deny,
                        LoanDecision.EscalateToSuperior,
                        LoanDecision.ReturnForCorrection
                    })
            };
        }
    }
}
