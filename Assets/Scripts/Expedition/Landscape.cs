using UnityEngine;
using static UnityEngine.Mathf;

namespace Ashfall
{
    internal class Landscape : Canvas2D
    {
        private float Ground = 305;
        private readonly Particle[] sparks = new Particle[144];
        private int slot;
        private float shake, scroll, echo, pulse, pulseX, pulseY, wound;
        protected float clock;
        public bool Calm;
        private struct Particle { public float x, y, dx, dy, life; public Color color; }

        public Landscape(ExpeditionArt assets) : base(assets) { }

        public void Reset()
        {
            Ground = 305;
            scroll = pulse = echo = shake = wound = 0;
            System.Array.Clear(sparks, 0, sparks.Length);
        }

        public void Burst(Cue cue, float x, float y)
        {
            bool heavy = cue == Cue.Broken || cue == Cue.Wound || cue == Cue.Pulse;
            if (heavy) shake = 3;
            if (cue == Cue.Hit) shake = 1.6f;
            if (cue == Cue.Wound) wound = .32f;
            if (cue == Cue.Echo) echo = .68f;
            if (cue == Cue.Pulse) { pulse = .38f; pulseX = x; pulseY = y; }
            if (cue == Cue.Cut || cue == Cue.Cast) return;
            Color color = cue == Cue.Wound ? Red : cue == Cue.Hit || cue == Cue.Broken ? Gold : Mint;
            if (cue == Cue.Land || cue == Cue.Jump) { y -= 14; color = Soft; }
            int count = Calm ? 3 : heavy ? 23 : 9;
            for (int i = 0; i < count; i++)
            {
                float a = i * 2.4f;
                float speed = 32 + i * 6;
                sparks[slot++ % sparks.Length] = new Particle { x = x, y = y, dx = Cos(a) * speed,
                    dy = Sin(a) * speed + 44, life = .18f + i % 5 * .049f, color = color };
            }
        }

        public void Animate(Encounter b, float dt)
        {
            clock += dt;
            if (b.Room == null) return;
            Ground = Lerp(Ground, 305 + Max(0, b.Y - 172), 1 - Exp(-14 * dt));
            scroll = Lerp(scroll, Clamp(b.X - 300, 0, b.Room.Width - 640), 1 - Exp(-10 * dt));
            shake = Max(0, shake - 23 * dt);
            echo -= dt;
            wound -= dt;
            pulse -= dt;
            for (int i = 0; i < sparks.Length; i++)
            {
                ref Particle p = ref sparks[i];
                if (p.life <= 0) continue;
                p.x += p.dx * dt;
                p.y += p.dy * dt;
                p.dy -= 235 * dt;
                p.life -= dt;
            }
        }

        private void Sky(int region, float cam, bool title)
        {
            bool trees = region == 0;
            var layers = trees ? art.grove : art.castle;
            Color tint = trees ? C(0xffdbc4) : region == 1 ? White : C(0xff9074);
            Box(0, 0, 640, 360, C(0x14203a));
            for (int i = 0; i < 3; i++)
            {
                float offset = Round(cam * (.06f + i * .13f)) % 640;
                float h = trees ? 360 : i == 0 ? 360 : i == 1 ? 262 : 60;
                if (i == 2 && !trees) break;
                for (int copy = -1; copy <= 1; copy++)
                    Image(layers[i], copy * 640 - offset, 360 - h, 640, h, tint, flip: title);
            }
            if (region == 2) Box(0, 0, 640, 360, Alpha(C(0x8e1f1d), .37f));
            Box(0, 0, 640, 360, Alpha(Ink, trees ? .40f : .14f));
            for (int i = 0; i < 48; i++)
            {
                float t = Calm ? 0 : clock;
                float x = Repeat(i * 137 - cam * .46f + Sin(t + i) * 9, 640);
                float y = 330 - Repeat(i * 37 + t * (6 + i % 9), 310);
                Color c = Alpha(region == 1 ? Mint : Gold, .5f + .34f * Sin(t * 2 + i));
                if (i % 5 == 0) Glow(x, y, 14, c);
                Box(x, y, 1 + i % 2, 2, c);
            }
        }

        protected void Cover()
        {
            Sky(1, 0, true);
            Glow(426, 85, 218, Alpha(Mint, .26f));
            for (int i = 0; i < 12; i++)
            {
                Image(art.floor, 349 + i * 32, 266, 32, 32, C(0xb7c7ee));
                Image(art.brick, 349 + i * 32, 298, 32, 32, C(0x686885));
                Image(art.brick, 349 + i * 32, 330, 32, 32, C(0x555577));
            }
            Image(art.flag, 385, 281, 46, 80, White);
            Image(art.lamp, 555, 152, 46, 114, White);
            Glow(578, 177, 150, Alpha(Gold, .7f));
            Image(art.grass, 524, 249, 31, 18, White);
            Hero(447, 266, (int)(clock * 7) % 6, true, White, 2.6f);
            Shade(490, Ink);
            Shade(367, Alpha(Ink, .8f));
        }

        public void Snap(Encounter run)
        {
            scroll = Clamp(run.X - 300, 0, run.Room.Width - 640);
            Ground = 305 + Max(0, run.Y - 172);
        }

        private void Arch(float x, float y)
        {
            if (x < -42 || x > 682) return;
            Image(art.door, x - 19, y - 58, 38, 58, Mint);
            Glow(x, y - 27, 85, Alpha(Mint, .68f));
            for (int i = 0; i < 9; i++)
            {
                float a = i * .698f + (Calm ? 0 : clock);
                Gem(x + 14 * Cos(a), y - 25 + 21 * Sin(a), 2, Paper);
            }
        }

        private void Crossing(Encounter run, float cam)
        {
            var room = run.Room;
            Arch(room.WestLift - cam, Ground);
            Arch(room.EastLift - cam, Ground - room.LiftY);
            if (run.Cache)
            {
                float x = room.CacheX - cam, y = Ground - room.CacheY - 20;
                Glow(x, y, 61, Alpha(Gold, .8f));
                Gem(x, y, 10, Ink);
                Gem(x, y, 8, Gold);
                Gem(x, y, 4, Paper);
            }
            float bx = room.BladeX - cam;
            if (bx < -20 || bx > 660) return;
            float by = Ground - room.BladeY(run.Elapsed);
            Box(bx - 1, 0, 3, by, Ink);
            for (int i = 0; i < by; i += 9) Box(bx - 2, i, 5, 4, Soft);
            Glow(bx, by, 62, Alpha(Red, .62f));
            for (int i = 0; i < 8; i++)
            {
                float angle = i * PI / 4 + (Calm ? 0 : run.Elapsed * 4);
                Gem(bx + 12 * Cos(angle), by + 12 * Sin(angle), 5, Red);
            }
            Gem(bx, by, 14, Ink);
            Gem(bx, by, 10, Red);
            Gem(bx, by, 5, Gold);
        }

        protected void World(Encounter b)
        {
            float cam = Round(scroll + (Calm ? 0 : Sin(clock * 163) * shake));
            var room = b.Room;
            int region = room.Region;
            Sky(region, cam, false);
            Color stone = region == 0 ? C(0xf8ce99) : region == 1 ? C(0xb6d6ff) : C(0xffad87);
            for (int i = 0; i < room.Width; i += 32)
            {
                float x = i - cam;
                if (x < -45 || x > 660) continue;
                if (i % 320 == 128)
                {
                    Image(art.lamp, x, Ground - 68, 28, 69, stone);
                    Glow(x + 14, Ground - 51, Calm ? 86 : 86 + 8 * Sin(i + clock * 4), Alpha(Gold, .58f));
                }
                if (i % 160 == 32)
                    Image(region == 0 ? art.grass : art.rock, x, Ground - 15, 30, 17, stone);
                Image(art.floor, x, Ground, 32, 32, stone);
                Image(art.brick, x, Ground + 32, 32, 32, stone * .7f + new Color(0,0,0,.3f));
            }
            foreach (var p in room.Ledges)
            {
                float x = p.X - cam, y = Ground - p.Y;
                for (int k = 0; k < 4; k++) Image(art.floor, x + k * p.Width / 4f, y, p.Width / 4f, 15, stone);
                Box(x, y, p.Width, 1, region == 1 ? Mint : Gold);
                if (region != 0 && p.Y > 90)
                    Image(region == 1 ? art.flag : art.redFlag, x + 7, y + 10, 19, 34, stone);
            }
            Crossing(b, cam);
            foreach (int vent in room.Vents)
            {
                float x = vent - cam;
                float phase = room.VentTime(vent, b.Elapsed);
                Box(x - 24, Ground, 48, 5, phase < -.75f ? Ink : Red);
                if (phase < -.75f) continue;
                Glow(x, Ground - 9, 96, Alpha(Red, .62f));
                for (int k = -2; k <= 2; k++)
                {
                    float h = phase < 0 ? 8 : 37 + Sin(phase * 22 + k) * 4;
                    Box(x + k * 10 - 3, Ground - h, 6, h, phase < 0 ? Red : Gold);
                    Gem(x + k * 10, Ground - h, 4, Red);
                }
            }
            float gate = room.GateX - cam, gateY = Ground - room.GateY;
            Image(art.door, gate - 21, gateY - 67, 42, 67, b.Clear ? White : Soft);
            if (b.Clear)
            {
                Glow(gate, gateY - 36, 118, Mint);
                Gem(gate, gateY - 82, 5, Mint);
            }
            if (b.Spring)
            {
                float sx = room.SpringX - cam, sy = Ground - b.SpringY + Sin(clock * 3) * 3;
                Glow(sx, sy, 52, Alpha(Mint, .82f));
                Icon(6, 9, sx - 10, sy - 10, 20);
            }
            bool left = false, right = false;
            foreach (var f in b.Enemies)
            {
                left |= f.X < cam;
                right |= f.X > cam + 640;
                Enemy(f, cam, b.Elapsed);
            }
            if (left) Marker(8, "<");
            if (right) Marker(611, ">");
            foreach (var h in b.Hazards)
            {
                float x = h.X - cam, y = Ground - h.Y;
                if (h.Pillar)
                {
                    Box(x - 19, 0, 38, Ground, Alpha(Red, .75f));
                    Box(x - 4, 0, 8, Ground, Paper);
                }
                else
                {
                    Glow(x, y, 57, Red);
                    Gem(x, y, (int)h.Radius, Red);
                    Gem(x, y, 4, Paper);
                }
            }
            float px = b.X - cam, py = Ground - b.Y;
            int frame = (int)(b.Elapsed * 8) % 6;
            if (b.Moving) frame = 6 + (int)(b.Elapsed * 14) % 8;
            if (!b.Grounded) frame = (b.Vy > 0 ? 41 : 46) + (int)(b.Elapsed * 10) % 3;
            if (b.Swing > 0)
                frame = b.Combo == 2 ? 83 - (int)(b.Swing * 18) :
                    b.Combo == 1 ? 25 - (int)(b.Swing * 14) : 21 - (int)(b.Swing * 29);
            if (b.Dash > 0)
            {
                frame = 72 - (int)(b.Dash * 24);
                for (int i = 3; i >= 1; i--) Hero(px - b.Facing * i * 15, py, frame, b.Facing < 0, Alpha(Mint, .5f / i));
            }
            Glow(px, py - 21, 70, Alpha(Gold, .32f));
            Hero(px, py, b.Hp == 0 ? 35 : frame, b.Facing < 0,
                b.Invulnerable > 0 && b.Dash <= 0 && (int)(clock * 16) % 2 == 0 ? Alpha(White, .55f) : White);
            Gem(px, py - 53, 3, Gold);
            foreach (var p in sparks)
                if (p.life > 0) Box(p.x - cam, Ground - p.y, 3, 2, Alpha(p.color, Min(1, p.life * 6)));
            if (pulse > 0)
            {
                float radius = 160 * (1 - Pow(pulse / .38f, 3));
                for (int i = 0; i < 72; i++)
                    Box(pulseX - cam + Cos(i * PI / 36) * radius, Ground - pulseY + Sin(i * PI / 36) * radius,
                        5, 4, Alpha(Mint, pulse * 2.5f));
            }
            if (echo > 0) Label("ECHO +40", px - 51, py - 72, 102, 11, Mint, TextAnchor.MiddleCenter, true);
            if (wound > 0 && !Calm) Box(0, 0, 640, 360, Alpha(Red, wound * .42f));
        }

        private void Marker(int x, string direction)
        {
            Box(x, 198, 21, 21, Ink);
            Label(direction, x, 208, 21, 14, Red, TextAnchor.MiddleCenter, true);
        }

        private void Hero(float x, float y, int frame, bool flip, Color tint, float size = 1.32f) =>
            Image(art.hero, x - (flip ? 42 : 27) * size, y - 43 * size, 69 * size, 44 * size, tint, frame, 6, 17, flip);

        private void Enemy(Foe f, float cam, float time)
        {
            float x = f.X - cam, y = Ground - f.Height;
            if (x < -105 || x > 745) return;
            bool flip = f.Facing < 0;
            bool cast = f.Windup > 0;
            float t = f.Progress;
            Color tint = f.Hurt > 0 ? Red : White;
            int step = (int)(time * 10);
            if (cast)
            {
                Glow(x, y - 26, 117, Alpha(Red, .45f + t * .5f));
                if (f.Kind == Species.Regent)
                    foreach (int offset in Encounter.Marks(f))
                    {
                        float mark = f.Target + offset - cam;
                        Box(mark - 19, 0, 38, Ground, Alpha(Red, .13f + .26f * t));
                        Box(mark - 19, Ground - 4, 38, 4, Red);
                    }
                if (f.Kind == Species.Prowler || f.Kind == Species.Warden || f.Kind == Species.Duelist)
                {
                    float reach = f.Kind == Species.Prowler ? 64 : 116;
                    Box(x - (flip ? reach : 0), Ground - 4, reach, 4, Red);
                }
            }
            Glow(x, y - 22, 84, Alpha(f.Boss ? C(0xd5a8ff) : Soft, .45f));
            switch (f.Kind)
            {
                case Species.Prowler:
                    Image(art.cat[step % 4], x - 40, y - 44 - (cast ? Sin(t * PI) * 9 : 0), 80, 44, tint, flip: !flip);
                    break;
                case Species.Lantern:
                    Image(art.ghost[step % 4], x - 16, y - 51 + Sin(time * 4) * 4, 32, 56, tint, flip: flip);
                    break;
                case Species.Duelist:
                    Image(cast ? art.slash : f.Moving ? art.sprint : art.runner, x - 86, y - 105, 172, 172, tint,
                        cast ? (int)(t * 6) : step % 8, cast ? 6 : 8, 1, flip);
                    break;
                case Species.Warden:
                    Image(art.warden, x - 79, y - 110, 144, 144, tint,
                        cast ? 46 + (int)(t * 12) : f.Moving ? 23 + step % 6 : step % 9, 23, 5, flip);
                    break;
                case Species.Oracle:
                    Image(cast ? art.tide : art.oracle, x - 84, y - 116, 168, 168, tint,
                        cast ? (int)(t * 13) : step % 10, cast ? 13 : 10, 1, flip);
                    break;
                case Species.Regent:
                    Image(cast ? art.fire : art.regent, x - 138, y - 184, 275, 275, tint,
                        cast ? (int)(t * 8) : step % 8, 8, 1, flip);
                    break;
            }
            float bar = y - (f.Boss ? 82 : f.Kind == Species.Prowler ? 40 : 54);
            if (!f.Boss)
            {
                Box(x - 17, bar, 34, 5, Ink);
                Box(x - 16, bar + 1, 32f * f.Hp / f.MaxHp, 3, Red);
            }
            if (cast)
            {
                Gem(x, bar - 12, 9, Red);
                Label("!", x - 9, bar - 12, 18, 12, Ink, TextAnchor.MiddleCenter, true);
            }
        }
    }
}
