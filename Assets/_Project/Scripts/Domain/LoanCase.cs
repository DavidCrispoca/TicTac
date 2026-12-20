using System;
using System.Collections.Generic;

namespace TicTac.Domain
{
    public sealed class LoanDocument
    {
        public DocumentType Type { get; }
        public string HolderName { get; }
        public string DocumentNumber { get; }
        public bool IsExpired { get; }
        public bool IsMissing { get; }
        public bool HasForgeryFlag { get; }
        public string Summary { get; }

        public LoanDocument(
            DocumentType type,
            string holderName,
            string documentNumber,
            bool isExpired,
            bool isMissing,
            bool hasForgeryFlag,
            string summary)
        {
            Type = type;
            HolderName = holderName ?? string.Empty;
            DocumentNumber = documentNumber ?? string.Empty;
            IsExpired = isExpired;
            IsMissing = isMissing;
            HasForgeryFlag = hasForgeryFlag;
            Summary = summary ?? string.Empty;
        }
    }

    public sealed class LoanCase
    {
        public string CaseId { get; }
        public string ApplicantName { get; }
        public int RequestedAmount { get; }
        public bool IsPersonalConnection { get; }
        public LoanDecision ExpectedDecision { get; }
        public int MoralMentalDelta { get; }
        public IReadOnlyList<LoanDocument> Documents { get; }
        public string FeedbackReason { get; }

        public LoanCase(
            string caseId,
            string applicantName,
            int requestedAmount,
            bool isPersonalConnection,
            LoanDecision expectedDecision,
            int moralMentalDelta,
            IReadOnlyList<LoanDocument> documents,
            string feedbackReason = "")
        {
            CaseId = caseId ?? string.Empty;
            ApplicantName = applicantName ?? string.Empty;
            RequestedAmount = Math.Max(0, requestedAmount);
            IsPersonalConnection = isPersonalConnection;
            ExpectedDecision = expectedDecision;
            MoralMentalDelta = moralMentalDelta;
            Documents = documents ?? Array.Empty<LoanDocument>();
            FeedbackReason = feedbackReason ?? string.Empty;
        }
    }
}
