using System;
using Ashfall;

public static class Pilot
{
    public static Command Read(Encounter b)
    {
        Foe near = null;
        foreach (var f in b.Enemies)
            if (near == null || Math.Abs(f.X - b.X) < Math.Abs(near.X - b.X)) near = f;
        if (near == null) return new Command { Move = 1 };
        float dx = near.X - b.X;
        bool dodge = near.Progress > .55f && Math.Abs(dx) < 70;
        return new Command {
            Move = dodge || Math.Abs(dx) > 31 ? Math.Sign(dx) : 0,
            Attack = Math.Abs(dx) < 55, Dash = dodge, Pulse = b.Energy >= 100 && Math.Abs(dx) < 135
        };
    }
}
