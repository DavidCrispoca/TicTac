namespace TicTac.Domain
{
    public enum SeasonAct
    {
        Spring = 0,
        Summer = 1,
        Autumn = 2,
        Winter = 3
    }

    public enum WorkWeekDay
    {
        Monday = 0,
        Tuesday = 1,
        Wednesday = 2,
        Thursday = 3,
        Friday = 4,
        Weekend = 5
    }

    public enum WorkdayChoice
    {
        FullShift = 0,
        SkipShift = 1
    }

    public enum LoanDecision
    {
        Approve = 0,
        Deny = 1,
        EscalateToSuperior = 2,
        ReturnForCorrection = 3
    }

    public enum DocumentType
    {
        ApplicationLetter = 0,
        Identification = 1,
        Passport = 2,
        IncomeCertificate = 3,
        ResidenceCertificate = 4,
        GuarantorCertificate = 5
    }

    public enum EndingVariant
    {
        GoldenArchive = 0,
        WornMachine = 1,
        LateAttempt = 2
    }
}
