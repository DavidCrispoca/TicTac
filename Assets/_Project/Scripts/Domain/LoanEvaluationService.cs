using System;

namespace TicTac.Domain
{
    public readonly struct LoanEvaluationResult
    {
        public bool IsCorrect { get; }
        public LoanDecision ExpectedDecision { get; }
        public LoanDecision ActualDecision { get; }
        public StatDelta Delta { get; }

        public LoanEvaluationResult(
            bool isCorrect,
            LoanDecision expectedDecision,
            LoanDecision actualDecision,
            StatDelta delta)
        {
            IsCorrect = isCorrect;
            ExpectedDecision = expectedDecision;
            ActualDecision = actualDecision;
            Delta = delta;
        }
    }

    public sealed class LoanEvaluationService
    {
        private const int WrongDecisionMentalPenalty = -4;

        public LoanEvaluationResult Evaluate(LoanCase loanCase, LoanDecision decision, ActConfiguration act)
        {
            if (loanCase == null)
            {
                throw new ArgumentNullException(nameof(loanCase));
            }

            if (act == null)
            {
                throw new ArgumentNullException(nameof(act));
            }

            bool isCorrect = decision == loanCase.ExpectedDecision;
            int moneyDelta = isCorrect ? act.CorrectCaseBonus : -act.WrongCasePenalty;
            int mentalDelta = isCorrect ? 0 : WrongDecisionMentalPenalty;

            if (decision == LoanDecision.Deny && loanCase.MoralMentalDelta != 0)
            {
                mentalDelta += loanCase.MoralMentalDelta;
            }

            StatDelta delta = new StatDelta(0, mentalDelta, moneyDelta, 0);
            return new LoanEvaluationResult(isCorrect, loanCase.ExpectedDecision, decision, delta);
        }
    }
}
