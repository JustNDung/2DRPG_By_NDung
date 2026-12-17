using System;
using System.Linq;
using Ashfall;

static class Program
{
    static void Check(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    static void Main()
    {
        for (int seed = 0; seed < 1000; seed++)
        for (int index = 0; index < Route.Count; index++)
        foreach (bool peril in new[] { false, true })
        {
            var room = Route.Make(seed, index, peril);
            var copy = Route.Make(seed, index, peril);
            Check(room.Ledges.SequenceEqual(copy.Ledges) && room.Foes.SequenceEqual(copy.Foes), "Replay");
            Check(room.Foes.Count(f => f.Kind >= Species.Warden) == (index % 3 == 2 ? 1 : 0), "Gatekeeper");
            Check(room.Foes.All(f => f.X >= 240 && f.X < room.Width - 60), "Spawn clearance");
            Check(room.Ledges.All(p => p.X >= 0 && p.X + p.Width <= room.Width), "Outside room");
            Check(room.GateY == 0 || room.Ledges.Any(p => p.Y == room.GateY && p.X < room.GateX &&
                p.X + p.Width > room.GateX && p.Y <= 90), "Gate landing");
            Check(room.Ledges.All(p => p.Y <= 90 || room.Ledges.Any(q =>
                q.Y < p.Y && p.Y - q.Y <= 85 && Math.Abs(p.X - q.X) <= 145)), "Unreachable ledge");
            Check(room.Ledges.Any(p => p.X + 48 == room.EastLift && p.Y == room.LiftY), "Arch landing");
            Check(room.Ledges.Any(p => p.X + 48 == room.CacheX && p.Y == room.CacheY), "Cache landing");
            Check(Math.Abs(room.BladeX - room.WestLift) > 80 && Math.Abs(room.BladeX - room.EastLift) > 80,
                "Blade on arch");
        }
        Console.WriteLine("18,000 route checks passed.");
        var battle = new Encounter();
        battle.Begin(135790);
        battle.X = battle.Room.WestLift;
        Check(battle.UseLift() && battle.NearEast && !battle.AtGate && !battle.Clear, "Lift skipped combat");
        Check(battle.UseLift() && battle.NearWest && battle.Grounded, "Lift return");
        battle.Pause = .03f;
        battle.Tick(new Command { Dash = true });
        for (int i = 0; i < 6; i++) battle.Tick(default);
        Check(battle.Dash > 0, "Dropped dash during hit pause");
        battle.Begin(135790);
        battle.Hp = 30;
        battle.X = battle.Room.CacheX;
        battle.Y = battle.Room.CacheY;
        battle.Tick(default);
        battle.Tick(default);
        Check(battle.Hp == 55 && !battle.Cache && battle.Energy == 50, "Single-use cache");
        battle.X = battle.Room.BladeX;
        battle.Y = 0;
        battle.Elapsed = (float)Math.PI / 2.35f;
        battle.Tick(default);
        Check(battle.Hp == 46, "Blade collision");
        battle.Begin(72);
        battle.Enter(Route.Make(72, 0, false));
        battle.Tick(new Command { Jump = true, Hold = true });
        for (int i = 0; i < 48; i++) battle.Tick(new Command { Hold = true });
        Check(battle.Y > 95, "Full jump");
        for (int i = 0; i < 140; i++) battle.Tick(default);
        Check(battle.Grounded, "Landing");
        battle.Tick(new Command { Dash = true });
        for (int i = 0; i < 28; i++) battle.Tick(default);
        Check(battle.X > 150 && battle.Dash <= 0 && battle.Cooldown > 0, "Dash");
        for (int i = 0; i < 9000; i++) battle.Tick(default);
        Check(battle.Hp == 0, "Defeat");
        Console.WriteLine("Movement and defeat passed.");
        for (int seed = 1; seed <= 30; seed++)
        {
            battle.Begin(seed);
            Check(battle.Hp == 100 && battle.Kills == 0 && battle.Ranks.Sum() == 0, "Retry");
            for (int room = 0; room < Route.Count; room++)
            {
                Check(battle.Room.Index == room && battle.Offer(true) != battle.Offer(false), "Route choice");
                for (int i = 0; i < 7200 && !battle.AtGate && battle.Hp > 0; i++)
                    battle.Tick(Pilot.Read(battle));
                Check(battle.AtGate, $"Seed {seed}, room {room}, HP {battle.Hp}");
                int previous = battle.Ranks.Sum();
                bool risk = room == 1 || room == 3;
                battle.Advance(risk);
                Check(battle.Ranks.Sum() == previous + (room == 8 ? 0 : risk ? 2 : 1), "Draft");
            }
        }
        Console.WriteLine("30 complete mixed-path runs passed.");
        var slots = System.IO.File.ReadLines("Assets/Scenes/MainScene.unity")
            .Where(line => line.StartsWith("  skillName: ")).Select(line => line.Substring(13).Trim()).ToHashSet();
        var taught = Chronicle.Levels.SelectMany(level => Chronicle.Skills(level.Index)).ToHashSet();
        Check(slots.Count == 24 && taught.SetEquals(slots), "Skill keys drifted: " + string.Join(", ", slots.Except(taught)));
        foreach (var level in Chronicle.Levels)
        {
            Check(Chronicle.Levels[level.Index] == level && level.Width >= 30 && level.Guard.Length > 0, "Chapter order");
            var kit = Chronicle.Skills(level.Index).ToArray();
            Check(kit.Count(k => k.EndsWith(" sword")) <= 1, "Conflicting sword forms");
            Check(!kit.Contains("Mirage blink") || !kit.Contains("Controlled destruction"), "Blink cancelled");
        }
        Check(Chronicle.Levels.SelectMany(l => l.Guard).Distinct().Count() == Enum.GetValues<FoeKind>().Length, "Enemy roster");
        Console.WriteLine("10 stages, 24 campaign skills and all 10 enemy prefabs covered.");
        Check(PassagePlan.Rooms.Length == Chronicle.Levels.Length * 2, "Missing approach");
        Check(PassagePlan.Rooms.Select(p => p.Name).Distinct().Count() == 20, "Duplicate room");
        foreach (var room in PassagePlan.Rooms.Concat(PassagePlan.Vaults))
        {
            Check(room.Width < 70 && room.Vents.All(x => x > 8 && x < room.Width - 5), room.Name + " unsafe gate");
            Check(room.Profile.All(c => c >= '0' && c <= '4'), "Invalid height");
            // A 15 unit/s jump under 3.5x gravity reaches about 3.1 units.
            var reachable = Enumerable.Range(0, room.Profile.Length).Where(i => room.Y(i) <= 2.2f).ToHashSet();
            for (int step = 0; step < room.Profile.Length; step++)
                for (int i = 0; i < room.Profile.Length; i++)
                    if (reachable.Any(j => Math.Abs(room.X(i) - room.X(j)) <= 6 && room.Y(i) - room.Y(j) < 2.3f))
                        reachable.Add(i);
            Check(reachable.Count == room.Profile.Length, room.Name + " isolated ledge");
        }
        Console.WriteLine("20 approaches and two castle vaults have reachable ledges and clear gate landings.");
        var pictures = new System.Collections.Generic.HashSet<int>();
        var data = System.IO.File.ReadAllLines("Assets/Resources/Memories.asset");
        int count = data.Count(line => line.Contains("fileID: 2800000"));
        Check(count == 564 && data.Count(line => line.Contains("fileID: 8300000")) == 42, "Asset coverage");
        for (int i = 0; i < count / MemoryBoard.Pairs; i++)
        {
            var board = new MemoryBoard(i, count);
            foreach (var group in Enumerable.Range(0, 12).GroupBy(n => board.Cards[n]))
            {
                Check(group.Count() == 2 && pictures.Add(group.Key), "Pair deal");
                Check(board.Choose(group.First()) && !board.Choose(group.First()) && board.Choose(group.Last()), "Flip");
            }
            Check(board.Complete && board.Turns == 6, "Completion");
        }
        Check(count == pictures.Count, "Missing art");
        Console.WriteLine("All 94 memory sets solved.");
    }
}
