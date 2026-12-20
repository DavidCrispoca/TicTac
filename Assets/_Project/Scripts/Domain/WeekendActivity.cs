using System;

namespace TicTac.Domain
{
    public sealed class WeekendActivity
    {
        public string ActivityId { get; }
        public string Title { get; }
        public string Description { get; }
        public int MoneyCost { get; }
        public StatDelta Delta { get; }

        public WeekendActivity(
            string activityId,
            string title,
            string description,
            int moneyCost,
            StatDelta delta)
        {
            ActivityId = activityId ?? string.Empty;
            Title = title ?? string.Empty;
            Description = description ?? string.Empty;
            MoneyCost = Math.Max(0, moneyCost);
            Delta = delta;
        }
    }

    public sealed class WeekendActivityService
    {
        public bool CanSelect(PlayerStats stats, WeekendActivity activity)
        {
            if (activity == null)
            {
                return true;
            }

            return stats.CanAfford(activity.MoneyCost);
        }

        public PlayerStats Apply(PlayerStats stats, WeekendActivity activity)
        {
            if (activity == null)
            {
                return stats;
            }

            if (!CanSelect(stats, activity))
            {
                throw new InvalidOperationException(
                    $"Cannot afford weekend activity '{activity.ActivityId}' costing {activity.MoneyCost}.");
            }

            PlayerStats afterCost = stats.ApplyDelta(new StatDelta(0, 0, -activity.MoneyCost, 0));
            return afterCost.ApplyDelta(activity.Delta);
        }
    }
}
