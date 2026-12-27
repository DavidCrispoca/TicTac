using System.IO;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class GameSaveSlotServiceTests
    {
        [Test]
        public void SingleSlot_StartsEmpty_AndLoadReturnsNull()
        {
            string tempFile = CreateTempPath();
            GameSaveSlotService service = new GameSaveSlotService(new JsonFileSaveRepository(tempFile));

            try
            {
                Assert.IsFalse(service.HasSavedGame());
                Assert.IsNull(service.PeekSummary());
                Assert.IsNull(service.LoadSavedGame());
            }
            finally
            {
                Cleanup(tempFile);
            }
        }

        [Test]
        public void StartNewGame_PersistsFreshState_AndOverwritesPreviousSave()
        {
            string tempFile = CreateTempPath();
            GameSaveSlotService service = new GameSaveSlotService(new JsonFileSaveRepository(tempFile));

            try
            {
                CareerState first = service.StartNewGame();
                Assert.IsTrue(service.HasSavedGame());

                first.NightNumber = 6;
                first.Money = 5400;
                first.SetReputation(72);
                first.CurrentApartment = ApartmentTier.LoftUsaquen;
                first.OwnedUpgradeIds.Add("upg_backpack_pro");
                service.SaveCurrentGame(first);

                SavedGameSummary summary = service.PeekSummary();
                Assert.IsNotNull(summary);
                Assert.AreEqual(6, summary.NightNumber);
                Assert.AreEqual(5400, summary.Money);
                Assert.AreEqual(ApartmentTier.LoftUsaquen, summary.CurrentApartment);

                CareerState reloaded = service.LoadSavedGame();
                Assert.IsNotNull(reloaded);
                Assert.AreEqual(6, reloaded.NightNumber);
                Assert.AreEqual(5400, reloaded.Money);
                Assert.IsTrue(reloaded.OwnsUpgrade("upg_backpack_pro"));

                // Starting a new game deletes the previous save and writes a clean slot
                CareerState fresh = service.StartNewGame();
                Assert.AreEqual(1, fresh.NightNumber);
                Assert.AreEqual(200, fresh.Money);
                Assert.AreEqual(ApartmentTier.SharedRoomChapinero, fresh.CurrentApartment);
                Assert.AreEqual(0, fresh.OwnedUpgradeIds.Count);

                CareerState reloadedFresh = service.LoadSavedGame();
                Assert.IsNotNull(reloadedFresh);
                Assert.AreEqual(1, reloadedFresh.NightNumber);
                Assert.AreEqual(200, reloadedFresh.Money);
                Assert.AreEqual(ApartmentTier.SharedRoomChapinero, reloadedFresh.CurrentApartment);
                Assert.AreEqual(0, reloadedFresh.OwnedUpgradeIds.Count);
            }
            finally
            {
                Cleanup(tempFile);
            }
        }

        private static string CreateTempPath()
        {
            return Path.Combine(Path.GetTempPath(), $"tictac_slot_test_{System.Guid.NewGuid():N}.json");
        }

        private static void Cleanup(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
