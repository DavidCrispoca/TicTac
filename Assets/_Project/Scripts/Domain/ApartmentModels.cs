using System;

namespace ElServicio.Domain
{
    public sealed class ApartmentDefinition
    {
        public ApartmentTier Tier { get; }
        public string Id { get; }
        public string DisplayName { get; }
        public string DistrictInBogota { get; }
        public int PurchaseCost { get; }
        public int GridWidth { get; }
        public int GridHeight { get; }
        public string Description { get; }
        public string LonelinessNote { get; }

        public ApartmentDefinition(
            ApartmentTier tier,
            string id,
            string displayName,
            string districtInBogota,
            int purchaseCost,
            int gridWidth,
            int gridHeight,
            string description,
            string lonelinessNote)
        {
            Tier = tier;
            Id = id ?? throw new ArgumentNullException(nameof(id));
            DisplayName = displayName ?? id;
            DistrictInBogota = districtInBogota ?? "Bogotá";
            PurchaseCost = Math.Max(0, purchaseCost);
            GridWidth = Math.Max(3, gridWidth);
            GridHeight = Math.Max(3, gridHeight);
            Description = description ?? string.Empty;
            LonelinessNote = lonelinessNote ?? string.Empty;
        }
    }

    public sealed class ApartmentUpgradeDefinition
    {
        public string Id { get; }
        public string DisplayName { get; }
        public int Cost { get; }
        public int PocketCapacityBonus { get; }
        public int BackpackCapacityBonus { get; }
        public string Description { get; }
        public ShopItemCategory Category { get; }

        public ApartmentUpgradeDefinition(
            string id,
            string displayName,
            int cost,
            int pocketCapacityBonus,
            int backpackCapacityBonus,
            string description,
            ShopItemCategory category = ShopItemCategory.Character)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            DisplayName = displayName ?? id;
            Cost = Math.Max(0, cost);
            PocketCapacityBonus = Math.Max(0, pocketCapacityBonus);
            BackpackCapacityBonus = Math.Max(0, backpackCapacityBonus);
            Description = description ?? string.Empty;
            Category = category;
        }
    }

    public sealed class BossMessage
    {
        public string Id { get; }
        public int NightNumber { get; }
        public string SenderName { get; }
        public string Subject { get; }
        public string Body { get; }
        public BossMessageSeverity Severity { get; }
        public bool IsRead { get; set; }

        public BossMessage(
            string id,
            int nightNumber,
            string senderName,
            string subject,
            string body,
            BossMessageSeverity severity,
            bool isRead = false)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            NightNumber = Math.Max(1, nightNumber);
            SenderName = senderName ?? "Agencia";
            Subject = subject ?? string.Empty;
            Body = body ?? string.Empty;
            Severity = severity;
            IsRead = isRead;
        }
    }
}
