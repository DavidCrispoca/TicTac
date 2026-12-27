using System;
using System.Collections.Generic;

namespace ElServicio.Domain
{
    public sealed class CareerState
    {
        public int NightNumber { get; set; } = 1;
        public int Money { get; set; } = 200;
        public int Reputation { get; set; } = 20;
        public int Suspicion { get; set; } = 0;
        public int TimesCaught { get; set; } = 0;
        public bool IsFiredFromAgency { get; set; }
        public int PocketCapacity { get; set; } = 2;
        public int BackpackCapacity { get; set; } = 6;
        public ApartmentTier CurrentApartment { get; set; } = ApartmentTier.SharedRoomChapinero;
        public List<string> OwnedUpgradeIds { get; set; } = new List<string>();
        public bool FakeDocumentsContactUnlocked { get; set; }
        public bool FakeDocumentsPurchased { get; set; }
        public bool PresidentialHeistCompleted { get; set; }
        public bool EndingReached { get; set; }
        public List<LootItemDefinition> StashedLootToSell { get; set; } = new List<LootItemDefinition>();
        public List<BossMessage> InboxMessages { get; set; } = new List<BossMessage>();
        public List<string> SeenCutsceneIds { get; set; } = new List<string>();

        public bool HasSeenCutscene(string cutsceneId)
        {
            if (string.IsNullOrWhiteSpace(cutsceneId))
            {
                return false;
            }

            return SeenCutsceneIds.Contains(cutsceneId);
        }

        public void MarkCutsceneSeen(string cutsceneId)
        {
            if (string.IsNullOrWhiteSpace(cutsceneId) || SeenCutsceneIds.Contains(cutsceneId))
            {
                return;
            }

            SeenCutsceneIds.Add(cutsceneId);
        }

        public void SetReputation(int value)
        {
            Reputation = Math.Clamp(value, 0, 100);
        }

        public void AddReputation(int delta)
        {
            SetReputation(Reputation + delta);
        }

        public void SetSuspicion(int value)
        {
            Suspicion = Math.Clamp(value, 0, 100);
        }

        public void AddSuspicion(int delta)
        {
            SetSuspicion(Suspicion + delta);
        }

        public bool OwnsUpgrade(string upgradeId)
        {
            return OwnedUpgradeIds.Contains(upgradeId);
        }

        public static CareerState CreateNew()
        {
            CareerState state = new CareerState();
            state.InboxMessages.Add(new BossMessage(
                id: "msg_welcome_n1",
                nightNumber: 1,
                senderName: "Coordinación Eventos Bogotá",
                subject: "Bienvenido al equipo de servicio",
                body: "Gracias por sumarte. Empezamos con turnos sencillos en la ciudad. Mantén un buen servicio y te llegarán invitaciones a eventos de mayor perfil.",
                severity: BossMessageSeverity.Notice));
            return state;
        }
    }
}
