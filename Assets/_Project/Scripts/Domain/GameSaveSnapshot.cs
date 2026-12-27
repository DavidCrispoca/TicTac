using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    [Serializable]
    public sealed class BossMessageRecord
    {
        public string id = string.Empty;
        public int nightNumber = 1;
        public string senderName = string.Empty;
        public string subject = string.Empty;
        public string body = string.Empty;
        public int severity;
        public bool isRead;
    }

    [Serializable]
    public sealed class GameSaveSnapshot
    {
        public int schemaVersion = 1;
        public int nightNumber = 1;
        public int money = 200;
        public int reputation = 20;
        public int suspicion;
        public int timesCaught;
        public bool isFiredFromAgency;
        public int pocketCapacity = 2;
        public int backpackCapacity = 6;
        public int currentApartment = (int)ApartmentTier.SharedRoomChapinero;
        public List<string> ownedUpgradeIds = new List<string>();
        public bool fakeDocumentsContactUnlocked;
        public bool fakeDocumentsPurchased;
        public bool presidentialHeistCompleted;
        public bool endingReached;
        public List<string> stashedLootIds = new List<string>();
        public List<BossMessageRecord> inboxMessages = new List<BossMessageRecord>();
        public List<string> seenCutsceneIds = new List<string>();

        public static GameSaveSnapshot FromState(CareerState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            GameSaveSnapshot snapshot = new GameSaveSnapshot
            {
                schemaVersion = 1,
                nightNumber = state.NightNumber,
                money = state.Money,
                reputation = state.Reputation,
                suspicion = state.Suspicion,
                timesCaught = state.TimesCaught,
                isFiredFromAgency = state.IsFiredFromAgency,
                pocketCapacity = state.PocketCapacity,
                backpackCapacity = state.BackpackCapacity,
                currentApartment = (int)state.CurrentApartment,
                ownedUpgradeIds = new List<string>(state.OwnedUpgradeIds),
                fakeDocumentsContactUnlocked = state.FakeDocumentsContactUnlocked,
                fakeDocumentsPurchased = state.FakeDocumentsPurchased,
                presidentialHeistCompleted = state.PresidentialHeistCompleted,
                endingReached = state.EndingReached,
                stashedLootIds = new List<string>(),
                inboxMessages = new List<BossMessageRecord>(),
                seenCutsceneIds = new List<string>(state.SeenCutsceneIds)
            };

            for (int i = 0; i < state.StashedLootToSell.Count; i++)
            {
                if (state.StashedLootToSell[i] != null)
                {
                    snapshot.stashedLootIds.Add(state.StashedLootToSell[i].Id);
                }
            }

            for (int i = 0; i < state.InboxMessages.Count; i++)
            {
                BossMessage msg = state.InboxMessages[i];
                if (msg == null)
                {
                    continue;
                }

                snapshot.inboxMessages.Add(new BossMessageRecord
                {
                    id = msg.Id,
                    nightNumber = msg.NightNumber,
                    senderName = msg.SenderName,
                    subject = msg.Subject,
                    body = msg.Body,
                    severity = (int)msg.Severity,
                    isRead = msg.IsRead
                });
            }

            return snapshot;
        }

        public CareerState ToState(Func<string, LootItemDefinition> lootResolver)
        {
            CareerState state = new CareerState
            {
                NightNumber = Math.Max(1, nightNumber),
                Money = Math.Max(0, money),
                PocketCapacity = Math.Max(1, pocketCapacity),
                BackpackCapacity = Math.Max(2, backpackCapacity),
                TimesCaught = Math.Max(0, timesCaught),
                IsFiredFromAgency = isFiredFromAgency,
                CurrentApartment = Enum.IsDefined(typeof(ApartmentTier), currentApartment)
                    ? (ApartmentTier)currentApartment
                    : ApartmentTier.SharedRoomChapinero,
                OwnedUpgradeIds = ownedUpgradeIds != null ? new List<string>(ownedUpgradeIds) : new List<string>(),
                FakeDocumentsContactUnlocked = fakeDocumentsContactUnlocked,
                FakeDocumentsPurchased = fakeDocumentsPurchased,
                PresidentialHeistCompleted = presidentialHeistCompleted,
                EndingReached = endingReached,
                StashedLootToSell = new List<LootItemDefinition>(),
                InboxMessages = new List<BossMessage>(),
                SeenCutsceneIds = seenCutsceneIds != null ? new List<string>(seenCutsceneIds) : new List<string>()
            };

            state.SetReputation(reputation);
            state.SetSuspicion(suspicion);

            if (stashedLootIds != null && lootResolver != null)
            {
                for (int i = 0; i < stashedLootIds.Count; i++)
                {
                    LootItemDefinition item = lootResolver(stashedLootIds[i]);
                    if (item != null)
                    {
                        state.StashedLootToSell.Add(item);
                    }
                }
            }

            if (inboxMessages != null)
            {
                for (int i = 0; i < inboxMessages.Count; i++)
                {
                    BossMessageRecord rec = inboxMessages[i];
                    if (rec == null)
                    {
                        continue;
                    }

                    BossMessageSeverity severity = Enum.IsDefined(typeof(BossMessageSeverity), rec.severity)
                        ? (BossMessageSeverity)rec.severity
                        : BossMessageSeverity.Notice;

                    state.InboxMessages.Add(new BossMessage(
                        rec.id,
                        rec.nightNumber,
                        rec.senderName,
                        rec.subject,
                        rec.body,
                        severity,
                        rec.isRead));
                }
            }

            return state;
        }
    }
}
