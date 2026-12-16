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
            Check(room.Ledges.All(p => p.Y <= 90 || room.Ledges.Any(q =>
                q.Y < p.Y && p.Y - q.Y <= 85 && Math.Abs(p.X - q.X) <= 145)), "Unreachable ledge");
        }
        Console.WriteLine("18,000 route checks passed.");
    }
}
