using System;
using TicTac.Domain;

namespace TicTac.Data
{
    [Serializable]
    public struct StatDeltaData
    {
        public int physicalHealth;
        public int mentalHealth;
        public int money;
        public int bonds;

        public StatDelta ToDomain()
        {
            return new StatDelta(physicalHealth, mentalHealth, money, bonds);
        }

        public static StatDeltaData FromDomain(StatDelta delta)
        {
            return new StatDeltaData
            {
                physicalHealth = delta.PhysicalHealth,
                mentalHealth = delta.MentalHealth,
                money = delta.Money,
                bonds = delta.Bonds
            };
        }
    }
}
