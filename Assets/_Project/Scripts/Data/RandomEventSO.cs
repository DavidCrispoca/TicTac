using TicTac.Domain;
using UnityEngine;

namespace TicTac.Data
{
    [CreateAssetMenu(fileName = "RandomEvent", menuName = "TicTac/Data/Random Event")]
    public sealed class RandomEventSO : ScriptableObject
    {
        public string eventId;
        public string title;
        [TextArea(2, 4)] public string description;
        public bool isPositiveVisit = true;
        public StatDeltaData delta;
        public SeasonAct minAct = SeasonAct.Spring;
        public SeasonAct maxAct = SeasonAct.Winter;

        public RandomEvent ToDomain()
        {
            return new RandomEvent(
                eventId: eventId,
                title: title,
                description: description,
                isPositiveVisit: isPositiveVisit,
                delta: delta.ToDomain(),
                minAct: minAct,
                maxAct: maxAct);
        }
    }
}
