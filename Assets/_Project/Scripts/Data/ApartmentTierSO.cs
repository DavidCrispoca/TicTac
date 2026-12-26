using ElServicio.Domain;
using UnityEngine;

namespace ElServicio.Data
{
    [CreateAssetMenu(fileName = "ApartmentTier", menuName = "El Servicio/Apartment Tier")]
    public sealed class ApartmentTierSO : ScriptableObject
    {
        public ApartmentTier tier = ApartmentTier.SharedRoomChapinero;
        public string id;
        public string displayName;
        public string districtInBogota;
        public int purchaseCost;
        public int gridWidth = 6;
        public int gridHeight = 6;
        [TextArea(2, 4)] public string description;
        [TextArea(2, 4)] public string lonelinessNote;

        public void ApplyFromDomain(ApartmentDefinition def)
        {
            if (def == null)
            {
                return;
            }

            tier = def.Tier;
            id = def.Id;
            displayName = def.DisplayName;
            districtInBogota = def.DistrictInBogota;
            purchaseCost = def.PurchaseCost;
            gridWidth = def.GridWidth;
            gridHeight = def.GridHeight;
            description = def.Description;
            lonelinessNote = def.LonelinessNote;
        }

        public ApartmentDefinition ToDomain()
        {
            return new ApartmentDefinition(
                tier,
                id,
                displayName,
                districtInBogota,
                purchaseCost,
                gridWidth,
                gridHeight,
                description,
                lonelinessNote);
        }
    }
}
