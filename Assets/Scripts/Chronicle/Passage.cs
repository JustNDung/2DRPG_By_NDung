using System.Collections.Generic;
using UnityEngine;

namespace Ashfall
{
    internal sealed class Passage
    {
        private readonly StageSet world;
        private readonly PassagePlan plan;
        private readonly List<Vector2> lights = new List<Vector2>();
        private readonly List<EnemyStats> sentries = new List<EnemyStats>();
        private readonly int stage, room;
        public readonly float Start, Exit;
        private readonly Vector2 perch, lift;
        private readonly SpriteRenderer door;
        private float time, held, hurtUntil;
        private bool usedLift, atLift, atExit;
        public bool Open { get; private set; }
        public string Name => plan.Name;
        public string Goal
        {
            get
            {
                if (atExit && Open) return "[E]   Travel through the gate";
                if (atLift) return "[E]   Ride the blue gate  +30 HP";
                if (Open) return "Gate open    /    Travel east >";
                switch (plan.Goal)
                {
                    case TaskKind.Lights: return "Touch the high lights    " + lights.Count + " left";
                    case TaskKind.Roost: return "Reach the golden summit";
                    case TaskKind.Watch: return $"Hold the blue circle    {held:0.0} / 6";
                    default: return "Defeat the sentries    " + Remaining() + " left";
                }
            }
        }

        public Passage(StageSet set, int index, int number, ChapterAssets kit, ExpeditionArt art, bool vault = false)
        {
            world = set;
            stage = index;
            room = number;
            plan = vault ? PassagePlan.Vaults[number] : PassagePlan.Rooms[index * 2 + number];
            Start = (number - (vault ? 5 : 2)) * 80;
            Exit = Start + plan.Width - 3;
            world.Hall(Start, plan.Width, number);
            int top = 0, first = -1, last = 0;
            for (int i = 0; i < plan.Profile.Length; i++)
            {
                float y = plan.Y(i);
                if (y == 0) continue;
                if (first < 0) first = i;
                last = i;
                if (y > plan.Y(top)) top = i;
                world.Ground(Start + plan.X(i), y, 5.25f);
            }
            Vector2 Point(int i) => new Vector2(Start + plan.X(i), plan.Y(i) + 1.15f);
            if (plan.Goal == TaskKind.Lights) { lights.Add(Point(first)); lights.Add(Point(last)); }
            if (plan.Goal == TaskKind.Roost || plan.Goal == TaskKind.Lights) lights.Add(Point(top));
            if (plan.Goal == TaskKind.Watch)
                world.Draw(kit.pulses[1], Start + plan.Width / 2, 0, 7, 2, "Decoration Back", 6).color = StageSet.Blue;
            lift = new Vector2(Start + 6, 1);
            perch = Point(last);
            usedLift = room == 0;
            if (!usedLift)
                world.Draw(art.door, lift.x, 0, 2, 3.25f, "Decoration Back", 8).color = StageSet.Blue;
            door = world.Draw(art.door, Exit, 0, 2.6f, 4, "Decoration Back", 9);
            door.color = new Color(.58f, .49f, .64f);
            foreach (int vent in plan.Vents)
                world.Draw(art.brick, Start + vent, -.24f, 2.1f, .32f, "Ground", 5).color = Color.gray;
        }

        public void Populate(ChapterAssets kit, Transform parent = null)
        {
            void Guard(FoeKind kind, float x)
            {
                var go = Object.Instantiate(kit.enemies[(int)kind], new Vector3(Start + x, 1.55f), Quaternion.identity, parent);
                var stats = go.GetComponent<EnemyStats>();
                stats.maxHp.SetDefaultValue(46 + stage * 7);
                stats.physicalDamage.SetDefaultValue(9 + stage);
                stats.magicalDamage.SetDefaultValue(4);
                go.SetActive(true);
                sentries.Add(stats);
            }
            Guard(plan.First, 17);
            Guard(plan.Second, plan.Width - 8);
            if (stage >= 3 && plan.Goal == TaskKind.Patrol) Guard(FoeKind.Shady, plan.Width * .57f);
        }

        private int Remaining()
        {
            int alive = 0;
            foreach (var guard in sentries) if (guard && guard.isActiveAndEnabled && !guard.isDead) alive++;
            return alive;
        }

        private float Phase(int vent) => (time + (vent % 7) * .33f) % 3.6f - 2.95f;

        public bool Tick(Player hero, bool interact)
        {
            Vector2 p = hero.transform.position;
            time += Time.deltaTime;
            atExit = Mathf.Abs(p.x - Exit) < 2 && p.y < 3.3f;
            atLift = !usedLift && Vector2.Distance(p, lift) < 1.85f;
            if (atLift && interact)
            {
                usedLift = true;
                atLift = false;
                world.Warp(hero, perch);
                hero.characterStats.IncreaseHealthBy(30);
                return false;
            }
            foreach (int x in plan.Vents)
                if (Phase(x) >= 0 && p.y < 2.4f && Mathf.Abs(p.x - Start - x) < 1.15f && time >= hurtUntil)
                {
                    hero.characterStats.TakeDamage(13 + stage);
                    hurtUntil = time + .9f;
                }
            if (hero.characterStats.isDead) return false;
            for (int i = lights.Count - 1; i >= 0; i--)
                if (Vector2.Distance(p, lights[i]) < 1.45f && p.y >= lights[i].y - .75f)
                {
                    lights.RemoveAt(i);
                    AudioManager.instance.PlaySFX(7, null);
                    hero.characterStats.IncreaseHealthBy(12);
                }
            if (Mathf.Abs(p.x - Start - plan.Width / 2) < 3.5f && p.y < 3) held += Time.deltaTime;
            if (!Open)
            {
                Open = plan.Goal == TaskKind.Watch ? held >= 6 :
                    plan.Goal == TaskKind.Patrol ? Remaining() == 0 : lights.Count == 0;
                if (Open)
                {
                    door.color = StageSet.Blue;
                    AudioManager.instance.PlaySFX(5, null);
                }
            }
            return Open && atExit && interact;
        }

        public void Paint(ChapterPanel panel)
        {
            foreach (var light in lights) panel.Beacon(light, false, time);
            if (!usedLift) panel.Beacon(lift + Vector2.up * 1.6f, true, time);
            if (Open) panel.Beacon(new Vector2(Exit, 3.4f), true, time);
            foreach (int x in plan.Vents) panel.Spikes(Start + x, Phase(x));
        }
    }
}
