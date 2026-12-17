using System.Collections.Generic;
using UnityEngine;

namespace Ashfall
{
    internal sealed class CastleWalks
    {
        private readonly StageSet scenery;
        private readonly List<Vector2> traps = new List<Vector2>();
        private readonly List<Vector2> lights = new List<Vector2>();
        private float safeUntil;
        public int Count => traps.Count;

        // Scan the actual patrol floors so an edited tilemap cannot bury a balcony.
        public CastleWalks(ChapterAssets kit, ExpeditionArt art, Vector2[] hearths)
        {
            var parent = new GameObject("Watch walks").transform;
            scenery = new StageSet(parent, Chronicle.Levels[3], kit, art, SetMode.Balconies);
            var guards = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            System.Array.Sort(guards, (a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            int ground = LayerMask.GetMask("Ground");
            foreach (var guard in guards)
            {
                if (guard is Enemy_BringerOfDeath) continue;
                var hit = Physics2D.Raycast(guard.transform.position, Vector2.down, 6, ground);
                if (!hit || hit.normal.y < .95f || hit.collider.usedByEffector) continue;
                Vector2 floor = hit.point;
                if (floor.x < hearths[0].x + 8 || floor.x > hearths[1].x + 40) continue;
                if (System.Array.Exists(hearths, p => Vector2.Distance(p, floor) < 8)) continue;
                if (traps.Exists(p => Vector2.Distance(p, floor) < 11)) continue;
                if (Physics2D.OverlapBox(floor + Vector2.up * 2.75f, new Vector2(7, 5.1f), 0, ground)) continue;
                // Both sides must allow the player to land safely beyond the trap.
                if (!Footing(floor, -3, ground) || !Footing(floor, 3, ground)) continue;
                traps.Add(floor);
                lights.Add(floor + Vector2.up * 3.55f);
                scenery.Ground(floor.x, floor.y + 2.25f, 5);
                scenery.Draw(art.brick, floor.x, floor.y - .16f, 2, .23f, "Ground", 7);
                for (int dir = -1; dir <= 1; dir += 2)
                    scenery.Draw(Count % 2 == 0 ? art.flag : art.redFlag, floor.x + dir * 2,
                        floor.y + .12f, 1.1f, 1.85f, "Decoration Back", 1);
            }
        }

        private static bool Footing(Vector2 floor, float dx, int mask)
        {
            var hit = Physics2D.Raycast(floor + new Vector2(dx, .4f), Vector2.down, .8f, mask);
            return hit && hit.normal.y > .95f;
        }

        private static float Phase(Vector2 floor) => (Time.time + Mathf.Abs(floor.x)) % 4 - 3.35f;

        public void Tick(Player hero)
        {
            Vector2 p = hero.transform.position;
            foreach (var tile in traps)
                if (Mathf.Abs(tile.x - p.x) < 1.1f && p.y > tile.y && p.y < tile.y + 2.4f &&
                    Phase(tile) >= 0 && Time.time >= safeUntil)
                {
                    safeUntil = Time.time + 1;
                    hero.characterStats.TakeDamage(10);
                }
            for (int i = lights.Count - 1; i >= 0; i--)
                if (Vector2.Distance(p, lights[i]) < 1.3f && !hero.characterStats.isDead)
                {
                    hero.characterStats.IncreaseHealthBy(20);
                    PlayerManager.instance.currency += 25;
                    lights.RemoveAt(i);
                    AudioManager.instance.PlaySFX(7, null);
                }
        }

        public void Paint(ChapterPanel panel, Vector2 camera)
        {
            foreach (var light in lights)
                if (Mathf.Abs(camera.x - light.x) < 35) panel.Beacon(light, false, Time.time);
            foreach (var trap in traps)
                if (Mathf.Abs(camera.x - trap.x) < 35) panel.Spikes(trap.x, Phase(trap), trap.y);
        }

        public void Dispose() => scenery.Dispose();
    }
}
