using System;
using NUnit.Framework;
using TicTac.Domain;

namespace TicTac.Tests.EditMode
{
    [TestFixture]
    public sealed class LoanEvaluationServiceTests
    {
        private LoanEvaluationService _service;
        private ActConfiguration _summerAct;

        [SetUp]
        public void SetUp()
        {
            _service = new LoanEvaluationService();
            _summerAct = ActConfiguration.CreateDefaultActs()[1];
        }

        [Test]
        public void Evaluate_ReturnsBonusForAllFourCorrectDecisions()
        {
            LoanDecision[] decisions =
            {
                LoanDecision.Approve,
                LoanDecision.Deny,
                LoanDecision.EscalateToSuperior,
                LoanDecision.ReturnForCorrection
            };

            for (int i = 0; i < decisions.Length; i++)
            {
                LoanDecision expected = decisions[i];
                LoanCase loanCase = new LoanCase(
                    caseId: $"CASE-{i}",
                    applicantName: "Test Applicant",
                    requestedAmount: 5000,
                    isPersonalConnection: false,
                    expectedDecision: expected,
                    moralMentalDelta: 0,
                    documents: Array.Empty<LoanDocument>());

                LoanEvaluationResult result = _service.Evaluate(loanCase, expected, _summerAct);

                Assert.IsTrue(result.IsCorrect);
                Assert.AreEqual(_summerAct.CorrectCaseBonus, result.Delta.Money);
                Assert.AreEqual(0, result.Delta.MentalHealth);
            }
        }

        [Test]
        public void Evaluate_AppliesPenaltyAndMentalHitOnWrongDecision()
        {
            LoanCase loanCase = new LoanCase(
                caseId: "CASE-ERR",
                applicantName: "Alex Rivera",
                requestedAmount: 2000,
                isPersonalConnection: false,
                expectedDecision: LoanDecision.ReturnForCorrection,
                moralMentalDelta: 0,
                documents: Array.Empty<LoanDocument>());

            LoanEvaluationResult result = _service.Evaluate(loanCase, LoanDecision.Approve, _summerAct);

            Assert.IsFalse(result.IsCorrect);
            Assert.AreEqual(-_summerAct.WrongCasePenalty, result.Delta.Money);
            Assert.AreEqual(-4, result.Delta.MentalHealth);
        }

        [Test]
        public void Evaluate_AppliesMoralMentalDeltaOnHardDenial()
        {
            LoanCase loanCase = new LoanCase(
                caseId: "CASE-MORAL",
                applicantName: "Old Friend",
                requestedAmount: 3500,
                isPersonalConnection: true,
                expectedDecision: LoanDecision.Deny,
                moralMentalDelta: -7,
                documents: Array.Empty<LoanDocument>());

            LoanEvaluationResult result = _service.Evaluate(loanCase, LoanDecision.Deny, _summerAct);

            Assert.IsTrue(result.IsCorrect);
            Assert.AreEqual(_summerAct.CorrectCaseBonus, result.Delta.Money);
            Assert.AreEqual(-7, result.Delta.MentalHealth);
        }
    }
}
