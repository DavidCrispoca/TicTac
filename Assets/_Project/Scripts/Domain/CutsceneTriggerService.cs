namespace ElServicio.Domain
{
    public sealed class CutsceneTriggerService
    {
        public const string UniformId = "cs_01_uniform";
        public const string NotCopsId = "cs_02_not_cops";
        public const string NoReturnId = "cs_03_no_return";
        public const string LastNightId = "cs_04_last_night";
        public const string HallwayStepsId = "cs_05_hallway_steps";

        public string EvaluateNextCutsceneId(
            CareerState state,
            EventTier? lastOfferTier,
            bool wasCaught,
            int stolenCount)
        {
            if (state == null)
            {
                return null;
            }

            if (state.FakeDocumentsPurchased &&
                !state.PresidentialHeistCompleted &&
                !state.HasSeenCutscene(LastNightId))
            {
                return LastNightId;
            }

            if (!state.HasSeenCutscene(NoReturnId) &&
                (state.FakeDocumentsContactUnlocked ||
                 (lastOfferTier == EventTier.VipMoviePremiere && !wasCaught)))
            {
                return NoReturnId;
            }

            if (!state.HasSeenCutscene(NotCopsId) &&
                lastOfferTier == EventTier.CorporateEvent &&
                !wasCaught)
            {
                return NotCopsId;
            }

            if (!state.HasSeenCutscene(UniformId) &&
                lastOfferTier == EventTier.FamilyEvent &&
                !wasCaught &&
                stolenCount > 0)
            {
                return UniformId;
            }

            if (!state.HasSeenCutscene(HallwayStepsId) &&
                state.Suspicion >= 70 &&
                !state.EndingReached)
            {
                return HallwayStepsId;
            }

            return null;
        }
    }
}
