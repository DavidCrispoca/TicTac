using TicTac.Domain;
using UnityEngine;

namespace TicTac.Data
{
    [CreateAssetMenu(fileName = "WeekendActivity", menuName = "TicTac/Data/Weekend Activity")]
    public sealed class WeekendActivitySO : ScriptableObject
    {
        public string activityId;
        public string title;
        [TextArea(2, 4)] public string description;
        [Min(0)] public int moneyCost;
        public StatDeltaData delta;

        public WeekendActivity ToDomain()
        {
            return new WeekendActivity(
                activityId: activityId,
                title: title,
                description: description,
                moneyCost: moneyCost,
                delta: delta.ToDomain());
        }
    }
}
