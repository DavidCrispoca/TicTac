using System.IO;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class SaveSystemTests
    {
        [Test]
        public void SnapshotRoundTrip_PreservesCareerStateAndLootReferences()
        {
            CareerState original = CareerState.CreateNew();
            original.NightNumber = 5;
            original.Money = 4320;
            original.SetReputation(62);
            original.SetSuspicion(41);
            original.TimesCaught = 1;
            original.PocketCapacity = 3;
            original.BackpackCapacity = 9;
            original.CurrentApartment = ApartmentTier.StudioTeusaquillo;
            original.OwnedUpgradeIds.Add("upg_backpack_pro");
            original.FakeDocumentsContactUnlocked = true;
            original.StashedLootToSell.Add(BogotaGameCatalog.FindLootById("corp_watch_exec"));

            GameSaveSnapshot snapshot = GameSaveSnapshot.FromState(original);
            CareerState restored = snapshot.ToState(BogotaGameCatalog.FindLootById);

            Assert.AreEqual(original.NightNumber, restored.NightNumber);
            Assert.AreEqual(original.Money, restored.Money);
            Assert.AreEqual(original.Reputation, restored.Reputation);
            Assert.AreEqual(original.Suspicion, restored.Suspicion);
            Assert.AreEqual(original.TimesCaught, restored.TimesCaught);
            Assert.AreEqual(original.CurrentApartment, restored.CurrentApartment);
            Assert.AreEqual(1, restored.StashedLootToSell.Count);
            Assert.AreEqual("corp_watch_exec", restored.StashedLootToSell[0].Id);
            Assert.IsTrue(restored.OwnsUpgrade("upg_backpack_pro"));
        }

        [Test]
        public void JsonFileSaveRepository_SavesLoadsAndDeletesFile()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"el_servicio_test_{System.Guid.NewGuid():N}.json");
            JsonFileSaveRepository repo = new JsonFileSaveRepository(tempFile);

            try
            {
                Assert.IsFalse(repo.HasSave());

                CareerState state = CareerState.CreateNew();
                state.Money = 1234;
                repo.Save(GameSaveSnapshot.FromState(state));

                Assert.IsTrue(repo.HasSave());
                GameSaveSnapshot loaded = repo.Load();
                Assert.IsNotNull(loaded);
                Assert.AreEqual(1234, loaded.money);

                repo.DeleteSave();
                Assert.IsFalse(repo.HasSave());
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }
    }
}
