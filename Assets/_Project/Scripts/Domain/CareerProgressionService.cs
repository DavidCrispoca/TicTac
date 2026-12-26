using System;

namespace ElServicio.Domain
{
    public sealed class CareerProgressionService
    {
        public int EscapeMoneyTarget { get; }
        public int FakeDocumentsCost { get; }
        public int FakeDocumentsReputationUnlock { get; }
        public int RehireReputationThreshold { get; }
        public int FireCaughtThreshold { get; }

        public CareerProgressionService(
            int escapeMoneyTarget = 15000,
            int fakeDocumentsCost = 4500,
            int fakeDocumentsReputationUnlock = 55,
            int rehireReputationThreshold = 25,
            int fireCaughtThreshold = 3)
        {
            EscapeMoneyTarget = Math.Max(1000, escapeMoneyTarget);
            FakeDocumentsCost = Math.Max(500, fakeDocumentsCost);
            FakeDocumentsReputationUnlock = Math.Clamp(fakeDocumentsReputationUnlock, 0, 100);
            RehireReputationThreshold = Math.Clamp(rehireReputationThreshold, 0, 100);
            FireCaughtThreshold = Math.Max(1, fireCaughtThreshold);
        }

        public void ApplyEventOutcome(CareerState state, JobOffer offer, EventOutcome outcome)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (offer == null)
            {
                throw new ArgumentNullException(nameof(offer));
            }

            if (outcome == null)
            {
                throw new ArgumentNullException(nameof(outcome));
            }

            int previousSuspicion = state.Suspicion;

            if (!outcome.WasCaught)
            {
                state.Money += Math.Max(0, outcome.EarnedPay + outcome.TipsEarned);
                for (int i = 0; i < outcome.StashedLoot.Count; i++)
                {
                    if (outcome.StashedLoot[i] != null)
                    {
                        state.StashedLootToSell.Add(outcome.StashedLoot[i]);
                    }
                }

                if (offer.LevelDefinition.Tier == EventTier.PresidentialInauguration)
                {
                    state.PresidentialHeistCompleted = true;
                }
            }
            else
            {
                state.TimesCaught++;
            }

            state.AddReputation(outcome.ReputationDelta);
            state.AddSuspicion(outcome.SuspicionDelta);

            if (state.IsFiredFromAgency)
            {
                if (outcome.WasCleanShift && state.Reputation >= RehireReputationThreshold)
                {
                    state.IsFiredFromAgency = false;
                    state.TimesCaught = 0;
                    state.SetSuspicion(Math.Min(state.Suspicion, 35));
                    AddBossMessage(
                        state,
                        BossMessageSeverity.Notice,
                        "Segunda oportunidad",
                        "Tus últimos turnos limpios llegaron a nuestros oídos. Volvemos a enviarte ofertas básicas desde esta noche.");
                }
            }
            else if (state.Suspicion >= 100 || state.TimesCaught >= FireCaughtThreshold)
            {
                state.IsFiredFromAgency = true;
                state.SetReputation(5);
                AddBossMessage(
                    state,
                    BossMessageSeverity.Fired,
                    "Contrato terminado",
                    "Hay demasiados reportes y pérdidas en los eventos donde trabajaste. Quedas fuera de la agencia; deberás rebuscar turnos por tu cuenta desde cero.");
            }
            else
            {
                TryQueueSuspicionMessage(state, previousSuspicion, outcome.WasCleanShift);
            }

            state.NightNumber++;
        }

        public int SellAllStashedLoot(CareerState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            int total = 0;
            for (int i = 0; i < state.StashedLootToSell.Count; i++)
            {
                total += state.StashedLootToSell[i].Value;
            }

            state.Money += total;
            state.StashedLootToSell.Clear();
            return total;
        }

        public bool TryPurchaseUpgrade(CareerState state, ApartmentUpgradeDefinition upgrade)
        {
            if (state == null || upgrade == null)
            {
                return false;
            }

            if (state.OwnsUpgrade(upgrade.Id) || state.Money < upgrade.Cost)
            {
                return false;
            }

            state.Money -= upgrade.Cost;
            state.OwnedUpgradeIds.Add(upgrade.Id);
            state.PocketCapacity += upgrade.PocketCapacityBonus;
            state.BackpackCapacity += upgrade.BackpackCapacityBonus;
            return true;
        }

        public bool TryMoveToApartment(CareerState state, ApartmentDefinition target)
        {
            if (state == null || target == null)
            {
                return false;
            }

            if (target.Tier <= state.CurrentApartment || state.Money < target.PurchaseCost)
            {
                return false;
            }

            state.Money -= target.PurchaseCost;
            state.CurrentApartment = target.Tier;
            return true;
        }

        public bool TryUnlockFakeDocumentsContact(CareerState state)
        {
            if (state == null || state.FakeDocumentsContactUnlocked)
            {
                return false;
            }

            if (state.Reputation < FakeDocumentsReputationUnlock && state.Money < FakeDocumentsCost)
            {
                return false;
            }

            state.FakeDocumentsContactUnlocked = true;
            state.InboxMessages.Add(new BossMessage(
                id: $"msg_contact_docs_{state.NightNumber}",
                nightNumber: state.NightNumber,
                senderName: "Contacto anónimo",
                subject: "Papeles para salir de Bogotá",
                body: $"Si de verdad quieres empezar de nuevo afuera, tengo pasaporte e identidad listos por ${FakeDocumentsCost:N0}. Avísame cuando tengas el dinero.",
                severity: BossMessageSeverity.Notice));
            return true;
        }

        public bool TryPurchaseFakeDocuments(CareerState state)
        {
            if (state == null || state.FakeDocumentsPurchased)
            {
                return false;
            }

            if (!state.FakeDocumentsContactUnlocked || state.Money < FakeDocumentsCost)
            {
                return false;
            }

            state.Money -= FakeDocumentsCost;
            state.FakeDocumentsPurchased = true;
            return true;
        }

        public bool CanTriggerEscapeEnding(CareerState state)
        {
            if (state == null)
            {
                return false;
            }

            return state.Money >= EscapeMoneyTarget &&
                   state.FakeDocumentsPurchased &&
                   state.PresidentialHeistCompleted;
        }

        public bool TryTriggerEscapeEnding(CareerState state)
        {
            if (!CanTriggerEscapeEnding(state))
            {
                return false;
            }

            state.EndingReached = true;
            return true;
        }

        public void SleepAndAdvanceNight(CareerState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            // Resting refreshes nightly offers and character shop stock,
            // but suspicion only drops by covering clean shifts as a waiter.
            state.NightNumber++;
        }

        private void TryQueueSuspicionMessage(CareerState state, int previousSuspicion, bool wasCleanShift)
        {
            if (wasCleanShift && previousSuspicion >= 35 && state.Suspicion < previousSuspicion)
            {
                AddBossMessage(
                    state,
                    BossMessageSeverity.Notice,
                    "Buen turno",
                    "Todo salió en orden esta noche. Si sigues así, las cosas se van a calmar.");
                return;
            }

            if (previousSuspicion < 35 && state.Suspicion >= 35)
            {
                AddBossMessage(
                    state,
                    BossMessageSeverity.Notice,
                    "Algo extraño en los reportes",
                    "Dos clientes mencionaron objetos perdidos tras el último evento. Por ahora es solo un comentario, pero cuida tus turnos.");
            }
            else if (previousSuspicion < 60 && state.Suspicion >= 60)
            {
                AddBossMessage(
                    state,
                    BossMessageSeverity.Warning,
                    "Advertencia de coordinación",
                    "Ya son demasiadas coincidencias. Te recomiendo cubrir los próximos eventos completamente limpio si quieres seguir recibiendo contratos VIP.");
            }
            else if (previousSuspicion < 80 && state.Suspicion >= 80)
            {
                AddBossMessage(
                    state,
                    BossMessageSeverity.Critical,
                    "Sospecha directa",
                    "La gerencia pidió revisar tus horarios y movimientos. Un error más o una sola queja grave y te sacamos de la lista.");
            }
        }

        private static void AddBossMessage(
            CareerState state,
            BossMessageSeverity severity,
            string subject,
            string body)
        {
            string id = $"msg_boss_n{state.NightNumber}_{state.InboxMessages.Count + 1}";
            state.InboxMessages.Add(new BossMessage(
                id,
                state.NightNumber,
                "Coordinación Eventos Bogotá",
                subject,
                body,
                severity));
        }
    }
}
