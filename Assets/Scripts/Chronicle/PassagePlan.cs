namespace Ashfall
{
    public enum TaskKind { Lights, Patrol, Roost, Watch }

    // Each digit is the height of a five-unit-wide landing. Zero leaves an opening.
    public sealed class PassagePlan
    {
        public readonly string Name, Profile;
        public readonly TaskKind Goal;
        public readonly FoeKind First, Second;
        public readonly int[] Vents;
        public int Width => Profile.Length * 6 + 10;
        public int X(int i) => 8 + i * 6;
        public float Y(int i) => (Profile[i] - '0') * 2.1f;

        private PassagePlan(string name, string profile, TaskKind goal, FoeKind first, FoeKind second, params int[] vents)
        {
            Name = name;
            Profile = profile;
            Goal = goal;
            First = first;
            Second = second;
            Vents = vents;
        }

        public static readonly PassagePlan[] Vaults = {
            new PassagePlan("East wind cellar", "11232121", TaskKind.Lights, FoeKind.Small, FoeKind.Lizard, 17, 30, 44),
            new PassagePlan("Sunken armory", "12102321", TaskKind.Patrol, FoeKind.Fire, FoeKind.Archer, 12, 24, 36, 48)
        };

        public static readonly PassagePlan[] Rooms = {
            new PassagePlan("Candle lane", "12101", TaskKind.Lights, FoeKind.Small, FoeKind.Small, 21),
            new PassagePlan("Mill yard", "10221", TaskKind.Patrol, FoeKind.Small, FoeKind.Medium, 16),
            new PassagePlan("Crooked boughs", "123210", TaskKind.Roost, FoeKind.Small, FoeKind.Lizard, 13, 30),
            new PassagePlan("The reed beds", "112321", TaskKind.Watch, FoeKind.Medium, FoeKind.Small, 11, 34),
            new PassagePlan("West abutment", "0122101", TaskKind.Patrol, FoeKind.Skeleton, FoeKind.Archer, 20, 34),
            new PassagePlan("The ferry loft", "123321", TaskKind.Lights, FoeKind.Shady, FoeKind.Archer, 14, 26),
            new PassagePlan("Oath keep", "1012321", TaskKind.Watch, FoeKind.Lizard, FoeKind.Skeleton, 15, 37),
            new PassagePlan("Captain's walk", "1234321", TaskKind.Roost, FoeKind.Archer, FoeKind.Shady, 18, 31),
            new PassagePlan("Mirror nursery", "1232121", TaskKind.Lights, FoeKind.Shady, FoeKind.Small, 14, 29, 40),
            new PassagePlan("The hive", "012101", TaskKind.Patrol, FoeKind.Lizard, FoeKind.Dark, 16, 29),
            new PassagePlan("Sap well", "11234321", TaskKind.Roost, FoeKind.Skeleton, FoeKind.Dark, 13, 24, 42),
            new PassagePlan("Fruit market", "1210121", TaskKind.Watch, FoeKind.Lizard, FoeKind.Archer, 12, 37),
            new PassagePlan("The bindery", "1232101", TaskKind.Patrol, FoeKind.Fire, FoeKind.Skeleton, 14, 26, 39),
            new PassagePlan("Ink cistern", "1012321", TaskKind.Lights, FoeKind.Shady, FoeKind.Dark, 12, 24, 36),
            new PassagePlan("Chimney steps", "12343210", TaskKind.Roost, FoeKind.Fire, FoeKind.Archer, 17, 32, 44),
            new PassagePlan("Cinder flue", "1212121", TaskKind.Lights, FoeKind.Skeleton, FoeKind.Lizard, 14, 26, 38),
            new PassagePlan("Vesper hall", "0123210", TaskKind.Watch, FoeKind.Dark, FoeKind.Archer, 15, 34, 41),
            new PassagePlan("The silent nave", "10123210", TaskKind.Patrol, FoeKind.Fire, FoeKind.Dark, 18, 28, 42),
            new PassagePlan("Rope gallery", "12343212", TaskKind.Lights, FoeKind.Shady, FoeKind.Fire, 13, 25, 37),
            new PassagePlan("The last watch", "12100121", TaskKind.Patrol, FoeKind.Skeleton, FoeKind.Dark, 16, 31, 44)
        };
    }
}
