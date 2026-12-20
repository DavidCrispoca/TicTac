using System;
using TicTac.Domain;
using UnityEngine;

namespace TicTac.Data
{
    [Serializable]
    public struct LoanDocumentData
    {
        public DocumentType type;
        public string holderName;
        public string documentNumber;
        public bool isExpired;
        public bool isMissing;
        public bool hasForgeryFlag;
        [TextArea(2, 4)] public string summary;

        public LoanDocument ToDomain()
        {
            return new LoanDocument(
                type: type,
                holderName: holderName,
                documentNumber: documentNumber,
                isExpired: isExpired,
                isMissing: isMissing,
                hasForgeryFlag: hasForgeryFlag,
                summary: summary);
        }
    }

    [CreateAssetMenu(fileName = "LoanCase", menuName = "TicTac/Data/Loan Case")]
    public sealed class LoanCaseSO : ScriptableObject
    {
        public string caseId;
        public string applicantName;
        [Min(0)] public int requestedAmount;
        public bool isPersonalConnection;
        public LoanDecision expectedDecision = LoanDecision.Approve;
        public int moralMentalDelta;
        public LoanDocumentData[] documents = Array.Empty<LoanDocumentData>();

        public LoanCase ToDomain()
        {
            LoanDocument[] domainDocs = new LoanDocument[documents.Length];
            for (int i = 0; i < documents.Length; i++)
            {
                domainDocs[i] = documents[i].ToDomain();
            }

            return new LoanCase(
                caseId: caseId,
                applicantName: applicantName,
                requestedAmount: requestedAmount,
                isPersonalConnection: isPersonalConnection,
                expectedDecision: expectedDecision,
                moralMentalDelta: moralMentalDelta,
                documents: domainDocs);
        }
    }
}
