using System.Linq;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class EventFloorplanCatalogTests
    {
        [Test]
        public void Floorplans_StrictlyScaleAreaRoomsAndCrowdAcrossTiers()
        {
            EventFloorplanDefinition fam = EventFloorplanCatalog.GetFloorplan(EventTier.FamilyEvent);
            EventFloorplanDefinition corp = EventFloorplanCatalog.GetFloorplan(EventTier.CorporateEvent);
            EventFloorplanDefinition vip = EventFloorplanCatalog.GetFloorplan(EventTier.VipMoviePremiere);
            EventFloorplanDefinition pres = EventFloorplanCatalog.GetFloorplan(EventTier.PresidentialInauguration);

            Assert.Less(fam.TotalArea, corp.TotalArea);
            Assert.Less(corp.TotalArea, vip.TotalArea);
            Assert.Less(vip.TotalArea, pres.TotalArea);

            Assert.AreEqual(4, fam.Rooms.Count);
            Assert.AreEqual(6, corp.Rooms.Count);
            Assert.AreEqual(8, vip.Rooms.Count);
            Assert.AreEqual(10, pres.Rooms.Count);

            Assert.Less(fam.AmbientNpcCount, corp.AmbientNpcCount);
            Assert.Less(corp.AmbientNpcCount, vip.AmbientNpcCount);
            Assert.Less(vip.AmbientNpcCount, pres.AmbientNpcCount);
        }

        [Test]
        public void EveryFloorplan_HasConnectedSeparateStorageRoomContainingSuitcase()
        {
            EventTier[] tiers =
            {
                EventTier.FamilyEvent,
                EventTier.CorporateEvent,
                EventTier.VipMoviePremiere,
                EventTier.PresidentialInauguration
            };

            foreach (EventTier tier in tiers)
            {
                EventFloorplanDefinition fp = EventFloorplanCatalog.GetFloorplan(tier);
                RoomDefinition storage = fp.GetStorageRoom();
                Assert.IsNotNull(storage, $"Missing separate storage room for {tier}.");
                Assert.IsFalse(storage.IsEntryRoom, $"Storage room must be separate from entry room for {tier}.");
                Assert.IsTrue(storage.Contains(fp.SuitcaseX, fp.SuitcaseY), $"Suitcase must sit inside storage room for {tier}.");

                bool isConnected = fp.Doorways.Any(d => d.RoomAId == storage.Id || d.RoomBId == storage.Id);
                Assert.IsTrue(isConnected, $"Storage room must be connected by a doorway for {tier}.");
            }
        }

        [Test]
        public void EveryLevelSpawnZone_MapsToNonStorageRoomInFloorplan()
        {
            foreach (EventLevelDefinition level in BogotaGameCatalog.GetAllLevels())
            {
                EventFloorplanDefinition fp = EventFloorplanCatalog.GetFloorplan(level.Tier);
                foreach (string zone in level.SpawnZones)
                {
                    RoomDefinition room = fp.Rooms.FirstOrDefault(r => r.DisplayName == zone);
                    Assert.IsNotNull(room, $"Zone '{zone}' in level '{level.Id}' not found in floorplan.");
                    Assert.IsFalse(room.IsStorageRoom, $"Loot zone '{zone}' should not be inside the storage room.");
                }
            }
        }
    }
}
