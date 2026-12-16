using System;

namespace Ashfall
{
    public sealed partial class Encounter
    {
        public enum Relic { Ember, Bell, Spur, Heart, Fang, Glass }
        public static readonly string[] Titles = { "Ember Edge", "Echo Bell", "Wind Spurs", "Ironheart", "Briar Fang", "Sun Glass" };
        public static readonly string[] Effects = { "+3 damage per strike", "+5 charge per hit", "12% faster dash recovery", "+16 max health and heal", "Heal 3 on each kill", "+12 finisher damage" };
        public readonly int[] Ranks = new int[Titles.Length];
        public int Seed { get; private set; }

        public void Begin(int seed)
        {
            Seed = seed;
            Array.Clear(Ranks, 0, Ranks.Length);
            DashDelay = .84f;
            MaxHp = Hp = 100;
            Kills = Energy = 0;
            Enter(Route.Make(seed, 0, false));
        }

        public int Offer(bool peril)
        {
            var rng = new Random(unchecked(Seed + Room.Index * 65537));
            int left = rng.Next(Titles.Length);
            return peril ? (left + rng.Next(1, Titles.Length)) % Titles.Length : left;
        }

        public void Advance(bool peril)
        {
            if (!AtGate || Room.Index >= Route.Count - 1 || Hp <= 0) return;
            int pick = Offer(peril);
            int amount = peril ? 2 : 1;
            Ranks[pick] += amount;
            if (pick == (int)Relic.Heart) MaxHp += 16 * amount;
            if (pick == (int)Relic.Spur) DashDelay = .84f * (float)Math.Pow(.88, Ranks[pick]);
            Heal((peril ? 0 : 22) + (pick == (int)Relic.Heart ? 16 * amount : 0));
            Enter(Route.Make(Seed, Room.Index + 1, peril));
        }

        private int Damage(int combo) => 3 * Ranks[(int)Relic.Ember] +
            (combo == 2 ? 25 + 12 * Ranks[(int)Relic.Glass] : 15);

        private void OnKill()
        {
            int amount = Ranks[(int)Relic.Fang] * 3;
            if (amount > 0 && Hp > 0) Heal(amount);
        }
    }
}
