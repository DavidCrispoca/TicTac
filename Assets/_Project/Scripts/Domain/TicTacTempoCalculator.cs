using System;

namespace ElServicio.Domain
{
    public static class TicTacTempoCalculator
    {
        public static float CalculateCutsceneBpm(float startBpm, float endBpm, float normalizedProgress)
        {
            float t = Clamp(normalizedProgress, 0f, 1f);
            float bpm = startBpm + (endBpm - startBpm) * t;
            return Clamp(bpm, 28f, 165f);
        }

        public static float CalculateEventBpm(
            EventTier tier,
            float elapsedSeconds,
            int carriedLootCount,
            int sessionSuspicion,
            bool minigameActive,
            bool hasUrgentTask)
        {
            float baseBpm = tier switch
            {
                EventTier.FamilyEvent => 36f,
                EventTier.CorporateEvent => 52f,
                EventTier.VipMoviePremiere => 70f,
                EventTier.PresidentialInauguration => 88f,
                _ => 36f
            };

            float timeBoost = Math.Min(18f, Math.Max(0f, elapsedSeconds) * 0.15f);
            float lootBoost = Math.Min(30f, Math.Max(0, carriedLootCount) * 10f);
            float suspicionBoost = Math.Clamp(sessionSuspicion, 0, 100) * 0.22f;
            float minigameBoost = minigameActive ? 28f : 0f;
            float urgentTaskBoost = hasUrgentTask ? 12f : 0f;

            float total = baseBpm + timeBoost + lootBoost + suspicionBoost + minigameBoost + urgentTaskBoost;
            return Clamp(total, 32f, 160f);
        }

        public static float BpmToIntervalSeconds(float bpm)
        {
            return 60f / Clamp(bpm, 25f, 170f);
        }

        public static float CalculateAnxietyFactor(float bpm)
        {
            return Clamp((bpm - 36f) / (145f - 36f), 0f, 1f);
        }

        private static float Clamp(float value, float min, float max)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                return min;
            }

            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }
    }
}
