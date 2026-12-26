namespace ElServicio.Domain
{
    public enum EventTier
    {
        FamilyEvent = 1,
        CorporateEvent = 2,
        VipMoviePremiere = 3,
        PresidentialInauguration = 4
    }

    public enum GamePhase
    {
        HomeNight,
        EventPreparation,
        EventActive,
        EventSummary,
        EndingEscaped
    }

    public enum OfferSource
    {
        InboundAgency,
        ManualSearch
    }

    public enum LootRarity
    {
        Common,
        Medium,
        High,
        Legendary
    }

    public enum StealMinigameType
    {
        KeySequence,
        MousePrecision
    }

    public enum DetectionSource
    {
        Camera,
        Guard,
        Guest,
        SuspiciousDialogue
    }

    public enum ApartmentTier
    {
        SharedRoomChapinero = 1,
        StudioTeusaquillo = 2,
        LoftUsaquen = 3,
        PenthouseRosales = 4
    }

    public enum BossMessageSeverity
    {
        Notice,
        Warning,
        Critical,
        Fired
    }

    public enum ShopItemCategory
    {
        Home,
        Character
    }

    public enum ApartmentInteractableType
    {
        None,
        Laptop,
        BunkBed,
        Kitchen
    }
}
