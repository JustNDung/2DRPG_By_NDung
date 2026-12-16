using static System.Math;

namespace Ashfall
{
    public sealed partial class Encounter
    {
        private void Think(Foe f)
        {
            f.Hurt -= Step;
            f.Moving = false;
            float distance = Abs(X - f.X);
            if (distance > 345 && !f.Boss && f.Windup == 0) return;
            f.Timer -= Step;
            if (f.Windup > 0)
            {
                if (Dash > 0 && !echo && distance < 32 && Abs(Y - f.Height) < 55)
                {
                    echo = true;
                    Charge(40);
                    Cooldown = 0;
                    Emit(Cue.Echo);
                    Strike(f, 18);
                    f.Timer = .5f;
                    f.Windup = 0;
                    return;
                }
                if (f.Timer <= 0)
                {
                    Release(f);
                    f.Turn++;
                    f.Timer = f.Angry ? .65f : 1.05f;
                    f.Recovery = .32f;
                    f.Windup = 0;
                }
                return;
            }
            f.Recovery -= Step;
            if (f.Recovery > 0) return;
            f.Facing = X > f.X ? 1 : -1;
            bool ranged = f.Kind == Species.Lantern || f.Kind >= Species.Oracle;
            int range = ranged ? 305 : f.Kind == Species.Prowler ? 72 : 125;
            if (distance > (ranged ? 190 : 38))
            {
                f.Moving = true;
                float speed = f.Kind == Species.Prowler ? 96 : ranged ? 42 : 76;
                f.X += f.Facing * speed * Step;
            }
            if (distance > range || f.Timer > 0) return;
            f.Target = X;
            f.Windup = f.Timer = (ranged ? .83f : .58f) * (f.Angry ? .78f : 1);
        }

        private void Release(Foe f)
        {
            Feedback?.Invoke(Cue.Cast, f.X, f.Height + 26);
            switch (f.Kind)
            {
                case Species.Prowler:
                case Species.Duelist:
                case Species.Warden:
                    float from = f.X;
                    int reach = f.Kind == Species.Prowler ? 64 : 116;
                    f.X = Max(20, Min(Room.Width - 20, from + f.Facing * reach));
                    float dx = (X - from) * f.Facing;
                    if (dx >= -12 && dx < reach + 20 && Y < 42) Hurt(f.Boss ? 18 : 11);
                    if (f.Kind == Species.Warden && (f.Angry || f.Turn % 2 == 1))
                        foreach (int dir in new[] { -1, 1 }) Orb(f, dir * 155, 0, 10);
                    break;
                case Species.Lantern:
                    Orb(f, f.Facing * 149, -25, 6);
                    break;
                case Species.Oracle:
                    for (int i = -1; i <= (f.Angry ? 2 : 1); i++)
                        Orb(f, f.Facing * 171, i * 55, 8);
                    if (f.Angry) f.X = Room.Width - f.X;
                    break;
                case Species.Regent:
                    foreach (int offset in Marks(f))
                        Hazards.Add(new Hazard { X = f.Target + offset, Life = .23f, Pillar = true, Radius = 19 });
                    if (f.Angry || f.Turn % 2 == 1) Orb(f, f.Facing * 190, 0, 10);
                    break;
            }
        }

        public static int[] Marks(Foe f) => f.Angry ? Triple : Single;
        private static readonly int[] Single = { 0 }, Triple = { -100, 0, 100 };

        private void Orb(Foe f, float vx, float vy, int radius)
        {
            Hazards.Add(new Hazard { X = f.X, Y = f.Height + 20, Vx = vx, Vy = vy, Radius = radius, Life = 3 });
        }
    }
}
