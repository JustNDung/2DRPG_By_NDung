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
        }
        Console.WriteLine("18,000 route checks passed.");
        var battle = new Encounter();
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
    }
}
