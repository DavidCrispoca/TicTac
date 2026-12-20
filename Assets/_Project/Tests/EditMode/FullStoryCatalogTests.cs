using System.Collections.Generic;
using NUnit.Framework;
using TicTac.Data;
using TicTac.Domain;

namespace TicTac.Tests.EditMode
{
    [TestFixture]
    public sealed class FullStoryCatalogTests
    {
        [Test]
        public void CreateCasesForAct_CoversAllSeasonsDecisionsAndReasons()
        {
            SeasonAct[] acts =
            {
                SeasonAct.Spring,
                SeasonAct.Summer,
                SeasonAct.Autumn,
                SeasonAct.Winter
            };

            HashSet<LoanDecision> allDecisions = new HashSet<LoanDecision>();

            for (int i = 0; i < acts.Length; i++)
            {
                SeasonAct act = acts[i];
                IReadOnlyList<LoanCase> cases = FullStoryCatalog.CreateCasesForAct(act);
                Assert.GreaterOrEqual(cases.Count, 4);

                for (int c = 0; c < cases.Count; c++)
                {
                    LoanCase loanCase = cases[c];
                    allDecisions.Add(loanCase.ExpectedDecision);
                    Assert.IsFalse(string.IsNullOrWhiteSpace(loanCase.FeedbackReason));

                    if (act == SeasonAct.Spring)
                    {
                        Assert.AreNotEqual(LoanDecision.EscalateToSuperior, loanCase.ExpectedDecision);
                    }
                }
            }

            Assert.IsTrue(allDecisions.Contains(LoanDecision.Approve));
            Assert.IsTrue(allDecisions.Contains(LoanDecision.Deny));
            Assert.IsTrue(allDecisions.Contains(LoanDecision.EscalateToSuperior));
            Assert.IsTrue(allDecisions.Contains(LoanDecision.ReturnForCorrection));
        }

        [Test]
        public void CreatePersonalLetters_RecordsInPostponedArchive()
        {
            IReadOnlyList<PersonalLetterEntry> letters = FullStoryCatalog.CreatePersonalLetters();
            Assert.GreaterOrEqual(letters.Count, 6);

            GameProgressionService service = new GameProgressionService();
            service.PostponePersonalItem(letters[0].Title);
            service.PostponePersonalItem(letters[1].Title);

            Assert.AreEqual(2, service.State.PostponedPersonalItems);
            Assert.AreEqual(2, service.State.PostponedLetters.Count);
            Assert.AreEqual(letters[0].Title, service.State.PostponedLetters[0].Title);
            Assert.AreEqual(SeasonAct.Spring, service.State.PostponedLetters[0].Act);
        }

        [Test]
        public void CreateWeekendActivitiesForAct_AlwaysIncludesFreeOption()
        {
            SeasonAct[] acts =
            {
                SeasonAct.Spring,
                SeasonAct.Summer,
                SeasonAct.Autumn,
                SeasonAct.Winter
            };

            for (int i = 0; i < acts.Length; i++)
            {
                IReadOnlyList<WeekendActivity> options = FullStoryCatalog.CreateWeekendActivitiesForAct(acts[i]);
                Assert.AreEqual(4, options.Count);

                bool hasFree = false;
                for (int o = 0; o < options.Count; o++)
                {
                    if (options[o].MoneyCost == 0)
                    {
                        hasFree = true;
                    }
                }

                Assert.IsTrue(hasFree);
            }
        }

        [Test]
        public void FullPlaythrough_EmitsThreeActTransitionsAndStopsTime()
        {
            GameProgressionService service = new GameProgressionService();
            List<ActTransitionInfo> transitions = new List<ActTransitionInfo>();

            while (!service.State.IsTimeStopped)
            {
                while (service.State.CurrentDay != WorkWeekDay.Weekend)
                {
                    service.ChooseWorkday(WorkdayChoice.FullShift);
                    service.AdvanceDay();
                }

                service.CompleteWeekend(null);
                if (service.State.LastActTransition.HasValue)
                {
                    transitions.Add(service.State.LastActTransition.Value);
                }
            }

            Assert.AreEqual(3, transitions.Count);
            Assert.AreEqual(SeasonAct.Summer, transitions[0].ToAct);
            Assert.AreEqual(SeasonAct.Autumn, transitions[1].ToAct);
            Assert.AreEqual(SeasonAct.Winter, transitions[2].ToAct);
            Assert.IsTrue(service.State.IsTimeStopped);
        }
    }
}
