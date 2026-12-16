using System;

namespace Ashfall
{
    public sealed class MemoryBoard
    {
        public const int Pairs = 6;
        public readonly int[] Cards = new int[Pairs * 2];
        public readonly bool[] Matched = new bool[Pairs * 2];
        public int First { get; private set; } = -1;
        public int Second { get; private set; } = -1;
        public int Turns { get; private set; }
        public int Found { get; private set; }
        public bool Complete => Found == Pairs;
        public readonly int Page;

        public MemoryBoard(int page, int count)
        {
            Page = page;
            var random = new Random(617 + page);
            // Deal across folders rather than putting consecutive frames side by side.
            for (int i = 0; i < Cards.Length; i++)
                Cards[i] = (page * Pairs + i % Pairs) * 101 % count;
            for (int i = Cards.Length - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int value = Cards[i];
                Cards[i] = Cards[j];
                Cards[j] = value;
            }
        }

        public bool Choose(int slot)
        {
            if (Matched[slot] || slot == First || Second >= 0) return false;
            if (First < 0) First = slot;
            else
            {
                Second = slot;
                Turns++;
                if (Cards[First] == Cards[Second])
                {
                    Matched[First] = Matched[Second] = true;
                    Found++;
                    Hide();
                }
            }
            return true;
        }

        public void Hide() { First = Second = -1; }
    }
}
