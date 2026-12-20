using TicTac.Domain;
using UnityEngine;

namespace TicTac.Data
{
    [CreateAssetMenu(fileName = "ActConfig", menuName = "TicTac/Data/Act Config")]
    public sealed class ActConfigSO : ScriptableObject
    {
        public SeasonAct act = SeasonAct.Spring;
        [Min(1)] public int weeksInAct = 2;
        [Min(1f)] public float dayDurationSeconds = 150f;
        [Range(10, 100)] public int maxHealthCap = 100;
        [Range(0f, 1f)] public float baseRandomVisitChance = 0.65f;
        [Min(1)] public int calendarDaysPerWeekJump = 7;
        [Min(0)] public int baseFullShiftPay = 45;
        [Min(0)] public int baseSkipShiftPay = 15;
        [Min(0)] public int correctCaseBonus = 12;
        [Min(0)] public int wrongCasePenalty = 8;
        [Min(0)] public int weeklyLivingCost = 60;
        public StatDeltaData fullShiftDelta;
        public StatDeltaData skipShiftDelta;
        public LoanDecision[] enabledDecisions =
        {
            LoanDecision.Approve,
            LoanDecision.Deny,
            LoanDecision.ReturnForCorrection
        };

        public ActConfiguration ToDomain()
        {
            return new ActConfiguration(
                act: act,
                weeksInAct: weeksInAct,
                dayDurationSeconds: dayDurationSeconds,
                maxHealthCap: maxHealthCap,
                baseRandomVisitChance: baseRandomVisitChance,
                calendarDaysPerWeekJump: calendarDaysPerWeekJump,
                baseFullShiftPay: baseFullShiftPay,
                baseSkipShiftPay: baseSkipShiftPay,
                correctCaseBonus: correctCaseBonus,
                wrongCasePenalty: wrongCasePenalty,
                weeklyLivingCost: weeklyLivingCost,
                fullShiftDelta: fullShiftDelta.ToDomain(),
                skipShiftDelta: skipShiftDelta.ToDomain(),
                enabledDecisions: enabledDecisions);
        }

        public void ApplyFromDomain(ActConfiguration config)
        {
            act = config.Act;
            weeksInAct = config.WeeksInAct;
            dayDurationSeconds = config.DayDurationSeconds;
            maxHealthCap = config.MaxHealthCap;
            baseRandomVisitChance = config.BaseRandomVisitChance;
            calendarDaysPerWeekJump = config.CalendarDaysPerWeekJump;
            baseFullShiftPay = config.BaseFullShiftPay;
            baseSkipShiftPay = config.BaseSkipShiftPay;
            correctCaseBonus = config.CorrectCaseBonus;
            wrongCasePenalty = config.WrongCasePenalty;
            weeklyLivingCost = config.WeeklyLivingCost;
            fullShiftDelta = StatDeltaData.FromDomain(config.FullShiftDelta);
            skipShiftDelta = StatDeltaData.FromDomain(config.SkipShiftDelta);

            LoanDecision[] decisions = new LoanDecision[config.EnabledDecisions.Count];
            for (int i = 0; i < config.EnabledDecisions.Count; i++)
            {
                decisions[i] = config.EnabledDecisions[i];
            }

            enabledDecisions = decisions;
        }
    }
}
