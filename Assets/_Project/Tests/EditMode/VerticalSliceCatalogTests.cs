using System.Collections.Generic;
using NUnit.Framework;
using TicTac.Data;
using TicTac.Domain;

namespace TicTac.Tests.EditMode
{
    [TestFixture]
    public sealed class VerticalSliceCatalogTests
    {
        [Test]
        public void CreateSampleCases_CoversAllFourDecisionsAndKeyDocuments()
        {
            IReadOnlyList<LoanCase> cases = VerticalSliceCatalog.CreateSampleCases();
            Assert.GreaterOrEqual(cases.Count, 8);

            HashSet<LoanDecision> decisions = new HashSet<LoanDecision>();
            HashSet<DocumentType> docTypes = new HashSet<DocumentType>();

            for (int i = 0; i < cases.Count; i++)
            {
                decisions.Add(cases[i].ExpectedDecision);
                for (int d = 0; d < cases[i].Documents.Count; d++)
                {
                    docTypes.Add(cases[i].Documents[d].Type);
                }
            }

            Assert.IsTrue(decisions.Contains(LoanDecision.Approve));
            Assert.IsTrue(decisions.Contains(LoanDecision.Deny));
            Assert.IsTrue(decisions.Contains(LoanDecision.EscalateToSuperior));
            Assert.IsTrue(decisions.Contains(LoanDecision.ReturnForCorrection));

            Assert.IsTrue(docTypes.Contains(DocumentType.ApplicationLetter));
            Assert.IsTrue(docTypes.Contains(DocumentType.Identification));
            Assert.IsTrue(docTypes.Contains(DocumentType.Passport));
            Assert.IsTrue(docTypes.Contains(DocumentType.IncomeCertificate));
            Assert.IsTrue(docTypes.Contains(DocumentType.ResidenceCertificate));
            Assert.IsTrue(docTypes.Contains(DocumentType.GuarantorCertificate));
        }

        [Test]
        public void CreateWeekendActivities_ReturnsFourAndIntegratesWithProgression()
        {
            IReadOnlyList<WeekendActivity> activities = VerticalSliceCatalog.CreateWeekendActivities();
            Assert.AreEqual(4, activities.Count);

            GameProgressionService service = new GameProgressionService();
            while (service.State.CurrentDay != WorkWeekDay.Weekend)
            {
                service.ChooseWorkday(WorkdayChoice.FullShift);
                service.AdvanceDay();
            }

            int bondsBefore = service.State.Stats.Bonds;
            service.CompleteWeekend(activities[0]);
            Assert.Greater(service.State.Stats.Bonds, bondsBefore);
            Assert.AreEqual(WorkWeekDay.Monday, service.State.CurrentDay);
        }

        [Test]
        public void RandomEventsAndEndingNarratives_ArePopulated()
        {
            IReadOnlyList<RandomEvent> events = VerticalSliceCatalog.CreateRandomEvents();
            Assert.GreaterOrEqual(events.Count, 4);

            bool hasSpringEvent = false;
            bool hasWinterEvent = false;
            for (int i = 0; i < events.Count; i++)
            {
                if (events[i].IsEligibleFor(SeasonAct.Spring))
                {
                    hasSpringEvent = true;
                }

                if (events[i].IsEligibleFor(SeasonAct.Winter))
                {
                    hasWinterEvent = true;
                }
            }

            Assert.IsTrue(hasSpringEvent);
            Assert.IsTrue(hasWinterEvent);

            EndingVariant[] variants =
            {
                EndingVariant.GoldenArchive,
                EndingVariant.WornMachine,
                EndingVariant.LateAttempt
            };

            for (int i = 0; i < variants.Length; i++)
            {
                EndingNarrative narrative = VerticalSliceCatalog.GetEndingNarrative(variants[i]);
                Assert.IsFalse(string.IsNullOrWhiteSpace(narrative.Title));
                Assert.IsFalse(string.IsNullOrWhiteSpace(narrative.Body));
            }
        }
    }
}
