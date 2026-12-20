using System;

namespace TicTac.Domain
{
    public readonly struct StatDelta
    {
        public static StatDelta Zero => new StatDelta(0, 0, 0, 0);

        public int PhysicalHealth { get; }
        public int MentalHealth { get; }
        public int Money { get; }
        public int Bonds { get; }

        public StatDelta(int physicalHealth, int mentalHealth, int money, int bonds)
        {
            PhysicalHealth = physicalHealth;
            MentalHealth = mentalHealth;
            Money = money;
            Bonds = bonds;
        }
    }

    public readonly struct PlayerStats
    {
        public int PhysicalHealth { get; }
        public int MentalHealth { get; }
        public int Money { get; }
        public int Bonds { get; }
        public int MaxHealthCap { get; }

        public PlayerStats(int physicalHealth, int mentalHealth, int money, int bonds, int maxHealthCap)
        {
            MaxHealthCap = Math.Max(10, Math.Min(100, maxHealthCap));
            PhysicalHealth = Math.Max(0, Math.Min(MaxHealthCap, physicalHealth));
            MentalHealth = Math.Max(0, Math.Min(MaxHealthCap, mentalHealth));
            Money = Math.Max(0, money);
            Bonds = Math.Max(0, Math.Min(100, bonds));
        }

        public static PlayerStats CreateInitial(int startingMoney = 120)
        {
            return new PlayerStats(
                physicalHealth: 100,
                mentalHealth: 100,
                money: startingMoney,
                bonds: 80,
                maxHealthCap: 100);
        }

        public bool CanAfford(int cost)
        {
            return cost <= 0 || Money >= cost;
        }

        public PlayerStats ApplyDelta(StatDelta delta)
        {
            return new PlayerStats(
                physicalHealth: PhysicalHealth + delta.PhysicalHealth,
                mentalHealth: MentalHealth + delta.MentalHealth,
                money: Money + delta.Money,
                bonds: Bonds + delta.Bonds,
                maxHealthCap: MaxHealthCap);
        }

        public PlayerStats WithMaxHealthCap(int newCap)
        {
            int clampedCap = Math.Max(10, Math.Min(100, newCap));
            return new PlayerStats(
                physicalHealth: Math.Min(PhysicalHealth, clampedCap),
                mentalHealth: Math.Min(MentalHealth, clampedCap),
                money: Money,
                bonds: Bonds,
                maxHealthCap: clampedCap);
        }
    }
}
