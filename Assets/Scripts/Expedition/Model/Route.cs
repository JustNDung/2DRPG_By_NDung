using System;
using System.Collections.Generic;

namespace Ashfall
{
    public enum Species { Prowler, Lantern, Duelist, Warden, Oracle, Regent }

    // World units are source pixels. The continuous road at y=0 always connects both doors.
    public sealed class Route
    {
        public static readonly string[] Regions = { "Russet Hollow", "The Drowned Ward", "Cinder Spire" };
        public static readonly string[] Names = { "Briar Cat", "Lamplost", "Veil Runner", "Thorn Warden", "Tide Oracle", "Cinder Regent" };
        public const int Count = 9;
        public readonly int Index, Width;
        public readonly bool Peril;
        public int Region => Index / 3;
        public bool Boss => Index % 3 == 2;
        public readonly List<(int X, int Y, int Width)> Ledges = new List<(int, int, int)>();
        public readonly List<(Species Kind, int X)> Foes = new List<(Species, int)>();
        public int SpringX { get; private set; }
        public int GateX { get; private set; }
        public int GateY { get; private set; }
        public int WestLift { get; private set; }
        public int EastLift { get; private set; }
        public int LiftY { get; private set; }
        public int CacheX { get; private set; }
        public int CacheY { get; private set; }
        public int BladeX { get; private set; }
        public float BladeY(float time) => 110 + 90 * (float)Math.Cos(time * 2.35 + Index);
        public readonly List<int> Vents = new List<int>();

        // Negative values are the warning interval. Positive values are active.
        public float VentTime(int x, float time) => (time + (x % 11) * .15f) % 3.2f - 2.46f;

        private Route(int index, int width, bool peril)
        {
            Index = index;
            Width = width;
            Peril = peril;
        }

        public static Route Make(int seed, int index, bool peril)
        {
            if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
            var rng = new Random(unchecked(seed * 397 ^ index * 8191 ^ (peril ? 12347 : 0)));
            int spans = index % 3 == 2 ? 3 : rng.Next(4, 7);
            var room = new Route(index, 320 * spans, peril);
            room.GateX = room.Width - 46;
            int spring = rng.Next(spans);
            int lookout = rng.Next(1, spans - 1);
            room.BladeX = 320 * lookout + 162;
            for (int i = 0; i < spans; i++)
            {
                int x = i * 320 + rng.Next(24, 55);
                int low = rng.Next(49, 82);
                bool reverse = rng.Next(2) == 1;
                if (i == spans - 1 && !room.Boss && index != 0)
                {
                    reverse = true;
                    room.GateX = x + 188;
                    room.GateY = low;
                }
                if (index != 0 && i > 0 && i != lookout && (!room.Boss || room.Region > 0))
                    room.Vents.Add(x + 64);
                int highX = x + (reverse ? 0 : 128);
                room.Ledges.Add((x + (reverse ? 128 : 0), low, rng.Next(96, 133)));
                if (spring == i || i == lookout || rng.Next(3) != 0)
                    room.Ledges.Add((highX, low + 66, rng.Next(96, 133)));
                if (spring == i) room.SpringX = highX + 48;
                if (i == lookout)
                {
                    room.CacheX = x + (reverse ? 128 : 0) + 48;
                    room.CacheY = low + 124;
                    room.Ledges.Add((room.CacheX - 48, room.CacheY, 96));
                }
                if (i == 0) room.WestLift = x + (reverse ? 128 : 0) + 52;
                if (i == spans - 1)
                {
                    room.EastLift = x + (reverse ? 0 : 128) + 48;
                    room.LiftY = low + 66;
                    if (!room.Ledges.Exists(p => p.X == room.EastLift - 48))
                        room.Ledges.Add((room.EastLift - 48, room.LiftY, 96));
                }
                if (!room.Boss)
                {
                    int kind = index == 0 && i == 0 ? 0 : rng.Next(index == 0 ? 2 : 3);
                    room.Foes.Add(((Species)kind, i * 320 + rng.Next(240, 260)));
                }
            }
            if (room.Boss)
            {
                room.Foes.Add((Species.Warden + room.Region, 648));
                room.Foes.Add((room.Region == 1 ? Species.Duelist : Species.Prowler, 268));
            }
            if (peril) room.Foes.Add((Species.Lantern, room.Boss ? 330 : 412));
            return room;
        }
    }
}
