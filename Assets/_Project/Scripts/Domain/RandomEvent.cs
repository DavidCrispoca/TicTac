namespace TicTac.Domain
{
    public sealed class RandomEvent
    {
        public string EventId { get; }
        public string Title { get; }
        public string Description { get; }
        public bool IsPositiveVisit { get; }
        public StatDelta Delta { get; }
        public SeasonAct MinAct { get; }
        public SeasonAct MaxAct { get; }

        public RandomEvent(
            string eventId,
            string title,
            string description,
            bool isPositiveVisit,
            StatDelta delta,
            SeasonAct minAct,
            SeasonAct maxAct)
        {
            EventId = eventId ?? string.Empty;
            Title = title ?? string.Empty;
            Description = description ?? string.Empty;
            IsPositiveVisit = isPositiveVisit;
            Delta = delta;
            MinAct = minAct;
            MaxAct = maxAct;
        }

        public bool IsEligibleFor(SeasonAct act)
        {
            return act >= MinAct && act <= MaxAct;
        }
    }
}
