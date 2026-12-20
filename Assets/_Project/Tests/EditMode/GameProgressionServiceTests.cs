using System;
using System.Collections.Generic;
using NUnit.Framework;
using TicTac.Domain;

namespace TicTac.Tests.EditMode
{
    [TestFixture]
    public sealed class GameProgressionServiceTests
    {
        [Test]
        public void ChooseWorkday_FullShiftPaysMoreAndDrainsMoreThanSkip()
        {
            GameProgressionService fullService = new GameProgressionService();
            GameProgressionService skipService = new GameProgressionService();

            fullService.ChooseWorkday(WorkdayChoice.FullShift);
            skipService.ChooseWorkday(WorkdayChoice.SkipShift);

            Assert.Greater(fullService.State.Stats.Money, skipService.State.Stats.Money);
            Assert.Less(fullService.State.Stats.PhysicalHealth, skipService.State.Stats.PhysicalHealth);
            Assert.Less(fullService.State.Stats.MentalHealth, skipService.State.Stats.MentalHealth);
            Assert.AreEqual(1, fullService.State.FullDaysWorked);
            Assert.AreEqual(1, skipService.State.DaysSkipped);
        }

        [Test]
        public void CompleteWeekend_DeductsLivingCostAndRejectsUnaffordableActivity()
        {
            PlayerStats poorStats = PlayerStats.CreateInitial(30);
            GameProgressionService service = new GameProgressionService(initialStats: poorStats);
            AdvanceToWeekend(service, WorkdayChoice.SkipShift);

            WeekendActivity expensive = new WeekendActivity(
                activityId: "TRIP",
                title: "Weekend Getaway",
                description: "Short escape from the desk.",
                moneyCost: 200,
                delta: new StatDelta(10, 20, 0, 20));

            Assert.Throws<InvalidOperationException>(() => service.CompleteWeekend(expensive));

            int moneyBefore = service.State.Stats.Money;
            int livingCost = service.CurrentActConfig.WeeklyLivingCost;
            service.CompleteWeekend(null);

            Assert.AreEqual(Math.Max(0, moneyBefore - livingCost), service.State.Stats.Money);
            Assert.AreEqual(WorkWeekDay.Monday, service.State.CurrentDay);
            Assert.AreEqual(2, service.State.WeekInAct);
        }

        [Test]
        public void ComputeEffectiveVisitChance_DecaysWithActsAndLowBonds()
        {
            IReadOnlyList<ActConfiguration> acts = ActConfiguration.CreateDefaultActs();
            GameProgressionService highBondSpring = new GameProgressionService(
                acts,
                new PlayerStats(100, 100, 120, 100, 100));
            GameProgressionService lowBondSpring = new GameProgressionService(
                acts,
                new PlayerStats(100, 100, 120, 10, 100));

            float springHigh = highBondSpring.ComputeEffectiveVisitChance();
            float springLow = lowBondSpring.ComputeEffectiveVisitChance();
            Assert.Greater(springHigh, springLow);

            RandomEvent[] pool =
            {
                new RandomEvent("EV-1", "Window Hello", "A friend waves.", true, new StatDelta(0, 5, 0, 6), SeasonAct.Spring, SeasonAct.Summer)
            };

            RandomEvent triggered = highBondSpring.TryTriggerRandomEvent(0.05, pool, 0);
            Assert.IsNotNull(triggered);
            Assert.IsNull(highBondSpring.TryTriggerRandomEvent(0.99, pool, 0));

            // Advance into Summer to verify act decay.
            AdvanceToWeekend(highBondSpring, WorkdayChoice.FullShift);
            highBondSpring.CompleteWeekend(null);
            AdvanceToWeekend(highBondSpring, WorkdayChoice.FullShift);
            highBondSpring.CompleteWeekend(null);

            Assert.AreEqual(SeasonAct.Summer, highBondSpring.State.CurrentAct);
            Assert.Less(highBondSpring.ComputeEffectiveVisitChance(), springHigh);
        }

        [Test]
        public void FullPlaythrough_ReducesHealthCapAcceleratesCalendarAndStopsTime()
        {
            GameProgressionService service = new GameProgressionService();
            int[] observedCaps = new int[4];
            int previousDays = 0;

            for (int actIdx = 0; actIdx < 4; actIdx++)
            {
                observedCaps[actIdx] = service.State.Stats.MaxHealthCap;
                int weeks = service.CurrentActConfig.WeeksInAct;

                for (int w = 0; w < weeks; w++)
                {
                    AdvanceToWeekend(service, WorkdayChoice.FullShift);
                    service.CompleteWeekend(null);
                    Assert.Greater(service.State.ElapsedCalendarDays, previousDays);
                    previousDays = service.State.ElapsedCalendarDays;
                }
            }

            Assert.AreEqual(new[] { 100, 90, 75, 55 }, observedCaps);
            Assert.IsTrue(service.State.IsTimeStopped);
            Assert.AreEqual(0f, service.ComputeEffectiveVisitChance());
            Assert.Throws<InvalidOperationException>(() => service.ChooseWorkday(WorkdayChoice.FullShift));
        }

        [Test]
        public void EvaluateEnding_ReturnsExpectedVariants()
        {
            GameProgressionService golden = new GameProgressionService(
                initialStats: new PlayerStats(60, 60, 500, 30, 100));
            Assert.AreEqual(EndingVariant.GoldenArchive, golden.EvaluateEnding());

            GameProgressionService worn = new GameProgressionService(
                initialStats: new PlayerStats(20, 50, 350, 40, 100));
            Assert.AreEqual(EndingVariant.WornMachine, worn.EvaluateEnding());

            GameProgressionService late = new GameProgressionService(
                initialStats: new PlayerStats(70, 70, 120, 70, 100));
            late.ChooseWorkday(WorkdayChoice.SkipShift);
            Assert.AreEqual(EndingVariant.LateAttempt, late.EvaluateEnding());
        }

        private static void AdvanceToWeekend(GameProgressionService service, WorkdayChoice choice)
        {
            while (service.State.CurrentDay != WorkWeekDay.Weekend)
            {
                service.ChooseWorkday(choice);
                service.AdvanceDay();
            }
        }
    }
}
