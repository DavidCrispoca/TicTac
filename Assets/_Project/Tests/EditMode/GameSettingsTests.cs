using System.IO;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class GameSettingsTests
    {
        [Test]
        public void Sanitize_ClampsOutOfRangeValuesAndFixesInvalidEnums()
        {
            GameSettingsData data = new GameSettingsData
            {
                masterVolume = 2.5f,
                musicVolume = -0.3f,
                sfxVolume = float.NaN,
                displayMode = 99,
                resolutionIndex = 42,
                targetFrameRate = 75,
                cameraSmoothness = 99f
            };

            data.Sanitize();

            Assert.AreEqual(1f, data.masterVolume, 0.001f);
            Assert.AreEqual(0f, data.musicVolume, 0.001f);
            Assert.AreEqual(0f, data.sfxVolume, 0.001f);
            Assert.AreEqual((int)DisplayWindowMode.Fullscreen, data.displayMode);
            Assert.AreEqual(GameSettingsData.ResolutionPresets.Length - 1, data.resolutionIndex);
            Assert.AreEqual(60, data.targetFrameRate);
            Assert.AreEqual(12f, data.cameraSmoothness, 0.001f);
        }

        [Test]
        public void GetMinigameTimeMultiplier_ReturnsExpectedValues()
        {
            GameSettingsData data = GameSettingsData.CreateDefault();
            Assert.AreEqual(1.0f, data.GetMinigameTimeMultiplier(), 0.001f);

            data.extendedMinigameTime = true;
            Assert.AreEqual(1.25f, data.GetMinigameTimeMultiplier(), 0.001f);
        }

        [Test]
        public void JsonFileSettingsRepository_RoundTripAndCorruptFallback()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"tictac_settings_test_{System.Guid.NewGuid():N}.json");
            JsonFileSettingsRepository repo = new JsonFileSettingsRepository(tempFile, logWarning: _ => { });

            try
            {
                GameSettingsData initial = repo.Load();
                Assert.AreEqual(0.8f, initial.masterVolume, 0.001f);
                Assert.IsTrue(initial.vSyncEnabled);

                GameSettingsData custom = GameSettingsData.CreateDefault();
                custom.masterVolume = 0.45f;
                custom.displayMode = (int)DisplayWindowMode.Windowed;
                custom.resolutionIndex = 0;
                custom.vSyncEnabled = false;
                custom.targetFrameRate = 120;
                custom.showControlHints = false;
                custom.cameraSmoothness = 9.5f;
                custom.extendedMinigameTime = true;
                repo.Save(custom);

                GameSettingsData loaded = repo.Load();
                Assert.AreEqual(0.45f, loaded.masterVolume, 0.001f);
                Assert.AreEqual(DisplayWindowMode.Windowed, loaded.GetDisplayMode());
                Assert.AreEqual((1280, 720), loaded.GetResolutionDimensions());
                Assert.IsFalse(loaded.vSyncEnabled);
                Assert.AreEqual(120, loaded.targetFrameRate);
                Assert.IsFalse(loaded.showControlHints);
                Assert.AreEqual(9.5f, loaded.cameraSmoothness, 0.001f);
                Assert.IsTrue(loaded.extendedMinigameTime);

                // Corrupt JSON falls back cleanly to defaults
                File.WriteAllText(tempFile, "{ invalid json !!!");
                GameSettingsData fallback = repo.Load();
                Assert.AreEqual(0.8f, fallback.masterVolume, 0.001f);
                Assert.IsTrue(fallback.vSyncEnabled);

                repo.Delete();
                Assert.IsFalse(File.Exists(tempFile));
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
