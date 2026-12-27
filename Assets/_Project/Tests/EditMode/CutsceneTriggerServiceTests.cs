using System.Collections.Generic;
using ElServicio.Data;
using ElServicio.Domain;
using NUnit.Framework;

namespace ElServicio.Tests.EditMode
{
    public sealed class CutsceneTriggerServiceTests
    {
        [Test]
        public void CutsceneCatalog_ContainsAllFiveCutscenesWithValidLinesAndPaths()
        {
            IReadOnlyList<CutsceneDefinition> all = CutsceneCatalog.GetAll();
            Assert.AreEqual(5, all.Count);

            for (int i = 0; i < all.Count; i++)
            {
                CutsceneDefinition def = all[i];
                Assert.IsFalse(string.IsNullOrWhiteSpace(def.Id));
                Assert.IsFalse(string.IsNullOrWhiteSpace(def.Title));
                Assert.IsFalse(string.IsNullOrWhiteSpace(def.BackgroundResourcePath));
                Assert.IsFalse(string.IsNullOrWhiteSpace(def.AmbientResourcePath));
                Assert.Greater(def.Lines.Count, 0);
                Assert.AreSame(def, CutsceneCatalog.GetById(def.Id));

                for (int j = 0; j < def.Lines.Count; j++)
                {
                    Assert.IsFalse(string.IsNullOrWhiteSpace(def.Lines[j].Text));
                    Assert.IsFalse(string.IsNullOrWhiteSpace(def.Lines[j].VoiceResourcePath));
                }
            }
        }

        [Test]
        public void EvaluateNextCutsceneId_TriggersEachMilestoneOnceInPriorityOrder()
        {
            CutsceneTriggerService service = new CutsceneTriggerService();
            CareerState state = CareerState.CreateNew();

            // Clean family shift with no thefts -> no cutscene
            Assert.IsNull(service.EvaluateNextCutsceneId(state, EventTier.FamilyEvent, false, 0));

            // First theft in family event -> UniformId
            Assert.AreEqual(
                CutsceneTriggerService.UniformId,
                service.EvaluateNextCutsceneId(state, EventTier.FamilyEvent, false, 1));
            state.MarkCutsceneSeen(CutsceneTriggerService.UniformId);
            Assert.IsNull(service.EvaluateNextCutsceneId(state, EventTier.FamilyEvent, false, 2));

            // Corporate event completed -> NotCopsId
            Assert.AreEqual(
                CutsceneTriggerService.NotCopsId,
                service.EvaluateNextCutsceneId(state, EventTier.CorporateEvent, false, 0));
            state.MarkCutsceneSeen(CutsceneTriggerService.NotCopsId);

            // Fake documents contact unlocked -> NoReturnId
            state.FakeDocumentsContactUnlocked = true;
            Assert.AreEqual(
                CutsceneTriggerService.NoReturnId,
                service.EvaluateNextCutsceneId(state, EventTier.FamilyEvent, false, 0));
            state.MarkCutsceneSeen(CutsceneTriggerService.NoReturnId);

            // High suspicion >= 70 -> HallwayStepsId
            state.SetSuspicion(75);
            Assert.AreEqual(
                CutsceneTriggerService.HallwayStepsId,
                service.EvaluateNextCutsceneId(state, EventTier.FamilyEvent, false, 0));

            // Fake documents purchased takes priority over HallwayStepsId
            state.FakeDocumentsPurchased = true;
            Assert.AreEqual(
                CutsceneTriggerService.LastNightId,
                service.EvaluateNextCutsceneId(state, EventTier.FamilyEvent, false, 0));
            state.MarkCutsceneSeen(CutsceneTriggerService.LastNightId);

            // Next check falls through to HallwayStepsId
            Assert.AreEqual(
                CutsceneTriggerService.HallwayStepsId,
                service.EvaluateNextCutsceneId(state, EventTier.FamilyEvent, false, 0));
            state.MarkCutsceneSeen(CutsceneTriggerService.HallwayStepsId);

            Assert.IsNull(service.EvaluateNextCutsceneId(state, EventTier.VipMoviePremiere, false, 3));
        }

        [Test]
        public void GameSaveSnapshot_RoundTripsSeenCutsceneIds_AndToleratesNull()
        {
            CareerState state = CareerState.CreateNew();
            state.MarkCutsceneSeen(CutsceneTriggerService.UniformId);
            state.MarkCutsceneSeen(CutsceneTriggerService.NotCopsId);
            state.MarkCutsceneSeen(CutsceneTriggerService.UniformId); // duplicate ignored

            Assert.AreEqual(2, state.SeenCutsceneIds.Count);

            GameSaveSnapshot snapshot = GameSaveSnapshot.FromState(state);
            CareerState restored = snapshot.ToState(BogotaGameCatalog.FindLootById);
            Assert.IsTrue(restored.HasSeenCutscene(CutsceneTriggerService.UniformId));
            Assert.IsTrue(restored.HasSeenCutscene(CutsceneTriggerService.NotCopsId));
            Assert.IsFalse(restored.HasSeenCutscene(CutsceneTriggerService.LastNightId));

            // Legacy save with null list
            snapshot.seenCutsceneIds = null;
            CareerState legacyRestored = snapshot.ToState(BogotaGameCatalog.FindLootById);
            Assert.IsNotNull(legacyRestored.SeenCutsceneIds);
            Assert.AreEqual(0, legacyRestored.SeenCutsceneIds.Count);
        }
    }
}
