using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public sealed class OfferGenerationService
    {
        public const int MinimumReputationForInboundOffers = 15;
        private readonly LootRandomizerService _lootRandomizer;

        public OfferGenerationService(LootRandomizerService lootRandomizer = null)
        {
            _lootRandomizer = lootRandomizer ?? new LootRandomizerService();
        }

        public IReadOnlyList<JobOffer> GenerateNightlyInboundOffers(
            CareerState state,
            IReadOnlyList<EventLevelDefinition> allLevels)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (allLevels == null)
            {
                throw new ArgumentNullException(nameof(allLevels));
            }

            if (state.IsFiredFromAgency || state.Reputation < MinimumReputationForInboundOffers)
            {
                return Array.Empty<JobOffer>();
            }

            List<JobOffer> offers = new List<JobOffer>();
            bool recommendCleanShift = state.Suspicion >= 50;

            for (int i = 0; i < allLevels.Count; i++)
            {
                EventLevelDefinition level = allLevels[i];
                if (state.Reputation < level.MinimumReputationRequired)
                {
                    continue;
                }

                string offerId = $"n{state.NightNumber}_inbound_{(int)level.Tier}_{level.Id}";
                IReadOnlyList<SpawnedLootInstance> loot = _lootRandomizer.GenerateLootForOffer(level, offerId);

                string notes = recommendCleanShift
                    ? "Aviso: la agencia está alerta. Se recomienda cubrir este turno en limpio."
                    : $"Puesto de mochila: {level.BackpackHideoutName}. Botines verificados: {loot.Count}.";

                offers.Add(new JobOffer(
                    offerId,
                    level,
                    OfferSource.InboundAgency,
                    payMultiplier: 1.0f,
                    isCleanShiftRecommended: recommendCleanShift,
                    plannedLoot: loot,
                    mapNotes: notes));
            }

            return offers;
        }

        public IReadOnlyList<JobOffer> SearchManualOffers(
            CareerState state,
            IReadOnlyList<EventLevelDefinition> allLevels)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (allLevels == null)
            {
                throw new ArgumentNullException(nameof(allLevels));
            }

            List<JobOffer> offers = new List<JobOffer>();
            bool allowTier2 = !state.IsFiredFromAgency && state.Reputation >= 40;
            bool recommendCleanShift = state.Suspicion >= 40 || state.IsFiredFromAgency;

            for (int i = 0; i < allLevels.Count; i++)
            {
                EventLevelDefinition level = allLevels[i];
                bool isAllowed = level.Tier == EventTier.FamilyEvent ||
                                 (allowTier2 && level.Tier == EventTier.CorporateEvent);
                if (!isAllowed)
                {
                    continue;
                }

                string offerId = $"n{state.NightNumber}_manual_{(int)level.Tier}_{level.Id}";
                int reducedMaxLoot = Math.Max(1, level.MinRandomLootCount);
                IReadOnlyList<SpawnedLootInstance> loot = _lootRandomizer.GenerateLootForOffer(
                    level,
                    offerId,
                    overrideMaxCount: reducedMaxLoot);

                string notes = state.IsFiredFromAgency
                    ? "Turno conseguido por cuenta propia tras el despido. Paga y botines reducidos."
                    : "Búsqueda manual: menor remuneración y pocos objetos disponibles.";

                offers.Add(new JobOffer(
                    offerId,
                    level,
                    OfferSource.ManualSearch,
                    payMultiplier: 0.65f,
                    isCleanShiftRecommended: recommendCleanShift,
                    plannedLoot: loot,
                    mapNotes: notes));
            }

            return offers;
        }
    }
}
