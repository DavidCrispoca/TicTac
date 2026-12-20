using System;
using System.IO;
using NUnit.Framework;
using TicTac.Data;
using TicTac.Domain;

namespace TicTac.Tests.EditMode
{
    [TestFixture]
    public sealed class SaveSystemTests
    {
        [Test]
        public void CreateSnapshotAndFromSnapshot_RoundTripsFullSessionState()
        {
            GameProgressionService original = new GameProgressionService();
            original.ChooseWorkday(WorkdayChoice.FullShift);
            original.PostponePersonalItem("Invitación a cenar");
            original.AdvanceDay();
            original.ChooseWorkday(WorkdayChoice.SkipShift);
            original.AdvanceDay();

            GameSaveSnapshot snapshot = original.CreateSnapshot(
                highestUnlockedActIndex: 2,
                caseCursor: 5,
                eventCursor: 3,
                letterCursor: 1);

            GameProgressionService restored = GameProgressionService.FromSnapshot(snapshot);

            Assert.AreEqual(original.State.ActIndex, restored.State.ActIndex);
            Assert.AreEqual(original.State.CurrentAct, restored.State.CurrentAct);
            Assert.AreEqual(original.State.WeekInAct, restored.State.WeekInAct);
            Assert.AreEqual(original.State.CurrentDay, restored.State.CurrentDay);
            Assert.AreEqual(original.State.ElapsedCalendarDays, restored.State.ElapsedCalendarDays);
            Assert.AreEqual(original.State.FullDaysWorked, restored.State.FullDaysWorked);
            Assert.AreEqual(original.State.DaysSkipped, restored.State.DaysSkipped);
            Assert.AreEqual(original.State.PostponedPersonalItems, restored.State.PostponedPersonalItems);
            Assert.AreEqual(original.State.Stats.PhysicalHealth, restored.State.Stats.PhysicalHealth);
            Assert.AreEqual(original.State.Stats.MentalHealth, restored.State.Stats.MentalHealth);
            Assert.AreEqual(original.State.Stats.Money, restored.State.Stats.Money);
            Assert.AreEqual(original.State.Stats.Bonds, restored.State.Stats.Bonds);
            Assert.AreEqual(original.State.Stats.MaxHealthCap, restored.State.Stats.MaxHealthCap);
            Assert.AreEqual(1, restored.State.PostponedLetters.Count);
            Assert.AreEqual("Invitación a cenar", restored.State.PostponedLetters[0].Title);
            Assert.AreEqual(2, snapshot.highestUnlockedActIndex);
            Assert.AreEqual(5, snapshot.caseCursor);
            Assert.AreEqual(3, snapshot.eventCursor);
            Assert.AreEqual(1, snapshot.letterCursor);
        }

        [Test]
        public void StartAtAct_InitializesRequestedSeasonWithExpectedCap()
        {
            GameProgressionService autumn = GameProgressionService.StartAtAct(SeasonAct.Autumn);

            Assert.AreEqual(SeasonAct.Autumn, autumn.State.CurrentAct);
            Assert.AreEqual(2, autumn.State.ActIndex);
            Assert.AreEqual(75, autumn.State.Stats.MaxHealthCap);
            Assert.AreEqual(WorkWeekDay.Monday, autumn.State.CurrentDay);
            Assert.Greater(autumn.State.ElapsedCalendarDays, 0);
        }

        [Test]
        public void JsonFileSaveRepository_HandlesSaveLoadDeleteAndCorruptFile()
        {
            string tempDir = Path.Combine(Path.GetTempPath(), $"tictac_test_{Guid.NewGuid():N}");
            string tempFile = Path.Combine(tempDir, "save.json");
            JsonFileSaveRepository repo = new JsonFileSaveRepository(
                customFilePath: tempFile,
                serialize: snap => $"{snap.actIndex}|{snap.highestUnlockedActIndex}|{snap.postponedLetters.Length}|{snap.postponedLetters[0].title}",
                deserialize: raw =>
                {
                    string[] parts = raw.Split('|');
                    if (parts.Length != 4)
                    {
                        throw new FormatException("Invalid save format.");
                    }

                    return new GameSaveSnapshot
                    {
                        actIndex = int.Parse(parts[0]),
                        highestUnlockedActIndex = int.Parse(parts[1]),
                        postponedLetters = new[]
                        {
                            new PostponedLetterDto { title = parts[3] }
                        }
                    };
                },
                logWarning: _ => { });

            try
            {
                Assert.IsFalse(repo.HasSave());
                Assert.IsNull(repo.Load());

                GameProgressionService service = GameProgressionService.StartAtAct(SeasonAct.Summer);
                service.PostponePersonalItem("Dos entradas para el concierto");
                GameSaveSnapshot snapshot = service.CreateSnapshot(1, 2, 1, 1);

                repo.Save(snapshot);
                Assert.IsTrue(repo.HasSave());

                GameSaveSnapshot loaded = repo.Load();
                Assert.IsNotNull(loaded);
                Assert.AreEqual((int)SeasonAct.Summer, loaded.actIndex);
                Assert.AreEqual(1, loaded.highestUnlockedActIndex);
                Assert.AreEqual(1, loaded.postponedLetters.Length);
                Assert.AreEqual("Dos entradas para el concierto", loaded.postponedLetters[0].title);

                File.WriteAllText(tempFile, "{ invalid json :::");
                Assert.IsNull(repo.Load());

                repo.DeleteSave();
                Assert.IsFalse(repo.HasSave());
            }
            finally
            {
                if (Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }
    }
}
