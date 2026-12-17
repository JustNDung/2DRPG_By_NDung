using System;
using System.Collections.Generic;
using static System.Math;

namespace Ashfall
{
    public struct Command
    {
        public int Move;
        public bool Jump, Hold, Drop, Dash, Attack, Pulse;
    }

    public enum Cue { Jump, Land, Dash, Cut, Hit, Broken, Wound, Heal, Echo, Pulse, Cast }

    public sealed class Foe
    {
        public Species Kind;
        public float X, Timer, Windup, Hurt, Recovery, Target;
        public int Hp, MaxHp, Turn, Facing = -1;
        public bool Boss => Kind >= Species.Warden;
        public bool Angry => Boss && Hp * 2 <= MaxHp;
        public bool Moving;
        public float Height => Kind == Species.Lantern ? 38 : 0;
        public float Progress => Windup > 0 ? 1 - Timer / Windup : 0;
    }

    public sealed class Hazard
    {
        public float X, Y, Vx, Vy, Life, Radius;
        public bool Pillar;
    }

    public sealed partial class Encounter
    {
        public const float Step = 1f / 120;
        public readonly List<Foe> Enemies = new List<Foe>();
        public readonly List<Hazard> Hazards = new List<Hazard>();
        public event Action<Cue, float, float> Feedback;
        public Route Room { get; private set; }
        public int Hp = 100, MaxHp = 100, Energy, Facing, Combo, Kills;
        public float X, Y, Vy, Dash, Cooldown, Invulnerable, Swing, Pause, Elapsed;
        public bool Grounded, Moving, Spring, Cache;
        public bool NearWest => Abs(X - Room.WestLift) < 28 && Y < 30;
        public bool NearEast => Abs(X - Room.EastLift) < 28 && Abs(Y - Room.LiftY) < 30;
        private bool queuedPulse, queuedDash;

        public bool UseLift()
        {
            if (Hp <= 0 || (!NearWest && !NearEast)) return false;
            bool eastbound = NearWest;
            X = eastbound ? Room.EastLift : Room.WestLift;
            Y = eastbound ? Room.LiftY : 0;
            Swing = Dash = Vy = dropTimer = 0;
            Grounded = true;
            Invulnerable = Max(Invulnerable, .45f);
            Emit(Cue.Heal);
            return true;
        }
        public int SpringY { get; private set; }
        public bool Clear => Enemies.Count == 0;
        public bool AtGate => Clear && Abs(X - Room.GateX) < 41 && Abs(Y - Room.GateY) < 45;
        public float DashDelay = .84f;
        private float coyote, buffer, chain, attackBuffer, dropTimer;
        private bool struck, echo;

        public void Enter(Route room)
        {
            Room = room;
            X = 68;
            Facing = 1;
            Grounded = Spring = Cache = true;
            queuedPulse = queuedDash = false;
            Moving = echo = false;
            Y = Vy = Dash = Cooldown = Invulnerable = Swing = Pause = Elapsed = 0;
            coyote = buffer = chain = attackBuffer = dropTimer = 0;
            Enemies.Clear();
            Hazards.Clear();
            SpringY = room.Ledges.Find(p => p.X + 48 == room.SpringX).Y + 17;
            foreach (var spawn in room.Foes)
            {
                int hp = new[] { 30, 34, 48, 154, 204, 270 }[(int)spawn.Kind];
                if (!room.Boss) hp += room.Region * 6;
                Enemies.Add(new Foe { Kind = spawn.Kind, Hp = hp, MaxHp = hp, X = spawn.X, Timer = .55f });
            }
        }

        public void Tick(Command input)
        {
            if (Hp <= 0) return;
            if (input.Jump) buffer = .13f;
            if (input.Attack) attackBuffer = .14f;
            queuedPulse |= input.Pulse;
            queuedDash |= input.Dash;
            if (Pause > 0) { Pause -= Step; return; }
            input.Pulse = queuedPulse;
            input.Dash = queuedDash;
            queuedPulse = queuedDash = false;
            Elapsed += Step;
            Invulnerable -= Step;
            Cooldown -= Step;
            chain -= Step;
            Swing -= Step;
            Dash -= Step;
            Travel(input);
            if (Cache && Abs(X - Room.CacheX) < 24 && Abs(Y - Room.CacheY) < 16)
            {
                Cache = false;
                Heal(25);
                Charge(50);
            }
            if (Abs(X - Room.BladeX) < 22 && Abs(Y + 17 - Room.BladeY(Elapsed)) < 28) Hurt(9);
            foreach (int vent in Room.Vents)
                if (Y < 38 && Abs(X - vent) < 30 && Room.VentTime(vent, Elapsed) >= 0)
                    Hurt(10);
            if (input.Pulse && Energy >= 100)
            {
                Energy = 0;
                Invulnerable = .38f;
                Hazards.Clear();
                Emit(Cue.Pulse);
                foreach (var foe in Enemies)
                    if (Abs(foe.X - X) < 160) Strike(foe, 42);
            }
            Slash(input.Move);
            for (int i = Enemies.Count - 1; i >= 0; i--)
            {
                var foe = Enemies[i];
                if (foe.Hp > 0) Think(foe);
                if (foe.Hp > 0) continue;
                Feedback?.Invoke(Cue.Broken, foe.X, foe.Height + 20);
                Kills++;
                OnKill();
                Enemies.RemoveAt(i);
            }
            if (Clear) Hazards.Clear();
            for (int i = Hazards.Count - 1; i >= 0; i--)
            {
                var h = Hazards[i];
                h.X += h.Vx * Step;
                h.Y += h.Vy * Step;
                h.Life -= Step;
                bool hit = Abs(h.X - X) < h.Radius + 8 && (h.Pillar || Abs(h.Y - Y - 17) < h.Radius + 15);
                if (hit) Hurt(13);
                if (h.Life <= 0 || (hit && !h.Pillar)) Hazards.RemoveAt(i);
            }
            if (Hp > 0 && Spring && Abs(X - Room.SpringX) < 20 && Abs(Y + 16 - SpringY) < 25)
            {
                Spring = false;
                Heal(18);
                Charge(25);
            }
        }

        private void Travel(Command input)
        {
            if (Dash <= 0 && input.Move != 0 && Swing <= .12f) Facing = input.Move;
            if (input.Dash && Cooldown <= 0)
            {
                if (input.Move != 0) Facing = input.Move;
                Cooldown = DashDelay;
                Dash = .155f;
                Invulnerable = Max(Invulnerable, .23f);
                echo = false;
                Swing = Vy = 0;
                Emit(Cue.Dash);
            }
            Moving = input.Move != 0;
            float speed = Dash > 0 ? Facing * 620 : input.Move * (Swing > .1f ? 109 : 187);
            X = Max(14, Min(Room.Width - 14, X + speed * Step));
            if (Dash > 0) return;
            if (Grounded) coyote = .095f;
            dropTimer -= Step;
            if (buffer > 0 && coyote > 0)
            {
                if (input.Drop && Y > 0) { dropTimer = .16f; Vy = -75; }
                else { Vy = 492; Emit(Cue.Jump); }
                coyote = buffer = 0;
                Grounded = false;
            }
            coyote -= Step;
            buffer -= Step;
            float previous = Y;
            Vy -= (Vy > 0 && !input.Hold ? 2300 : 1160) * Step;
            Y += Vy * Step;
            float floor = 0;
            if (dropTimer <= 0)
                foreach (var p in Room.Ledges)
                    if (X >= p.X - 5 && X <= p.X + p.Width + 5 && previous >= p.Y)
                        floor = Max(floor, p.Y);
            if (Y <= floor && Vy <= 0)
            {
                if (!Grounded && Vy < -170) Emit(Cue.Land);
                Y = floor;
                Vy = 0;
                Grounded = true;
            }
            else Grounded = false;
        }

        private void Slash(int move)
        {
            if (attackBuffer > 0 && Swing <= 0 && Dash <= 0)
            {
                Combo = chain > 0 ? (Combo + 1) % 3 : 0;
                Swing = Combo == 2 ? .36f : .27f;
                chain = .64f;
                attackBuffer = 0;
                struck = false;
                if (move == 0)
                    foreach (var f in Enemies)
                        if (Abs(f.X - X) < 60 && f.X != X) { Facing = Sign(f.X - X); break; }
                Emit(Cue.Cut);
            }
            attackBuffer -= Step;
            if (Swing <= 0 || struck || Swing > (Combo == 2 ? .24f : .205f)) return;
            struck = true;
            foreach (var f in Enemies)
            {
                float dx = (f.X - X) * Facing;
                if (dx < -19 || dx > (Combo == 2 ? 78 : 63) || Abs(Y - f.Height) > (f.Boss ? 68 : 47)) continue;
                Strike(f, Damage(Combo));
                Charge(13 + 5 * Ranks[(int)Relic.Bell]);
            }
        }

        private void Strike(Foe foe, int amount)
        {
            if (foe.Hp <= 0) return;
            foe.Hp -= amount;
            foe.Hurt = .13f;
            Pause = Max(Pause, foe.Hp <= 0 ? .055f : .027f);
            Feedback?.Invoke(Cue.Hit, foe.X, foe.Height + 20);
        }

        private void Hurt(int amount)
        {
            if (Invulnerable > 0 || Hp <= 0) return;
            Hp = Max(0, Hp - amount);
            Invulnerable = .85f;
            Pause = .055f;
            Emit(Cue.Wound);
        }

        public void Heal(int amount) { Hp = Min(MaxHp, Hp + amount); Emit(Cue.Heal); }
        private void Charge(int amount) => Energy = Min(100, Energy + amount);
        private void Emit(Cue cue) => Feedback?.Invoke(cue, X, Y + 16);
    }
}
