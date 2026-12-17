using System.Collections.Generic;
using UnityEngine;

namespace Ashfall
{
    internal sealed partial class StageSet
    {
        private float west, east, cameraY;
        private readonly List<(Transform stem, float phase)> foliage = new List<(Transform, float)>();
        private readonly List<(SpriteRenderer visitor, float x)> residents = new List<(SpriteRenderer, float)>();
        private readonly Sprite[] steps = new Sprite[4];

        public void Hall(float start, int width, int number)
        {
            float mid = start + width * .5f;
            Ground(mid, 0, width, true);
            Collider(start - .6f, 8, 1.2f, 32);
            Collider(start + width + .6f, 8, 1.2f, 32);
            if (number == 0)
            {
                Draw(kit.scenery[0], start + 3, 0, 6.8f, 5.5f, "Decoration Back", 1).color = Sky[tale.Chapter];
                AddResident(start + 5);
            }
            for (int i = 0; i < width - 4; i += 5)
            {
                int n = (i / 5 + tale.Index + number) % 4;
                float x = start + i + 1;
                if (tale.Chapter == 1 || tale.Chapter >= 3)
                {
                    if (n % 2 == 1)
                    {
                        for (int k = 0; k < 7; k++)
                            Draw(kit.scenery[k == 0 ? 14 : 15], x, k * 2, 2, 2, "Background", 4).color = Sky[tale.Chapter] * .75f;
                        Draw(tale.Chapter == 3 ? art.redFlag : art.flag, x, 5.3f, 2, 3.7f, "Decoration Back", 2);
                    }
                    Draw(kit.scenery[tale.Chapter == 3 ? 7 + n : 5 + n % 2], x + 1, 0, 2.4f, 2, "Decoration Back", 3).color = Sky[tale.Chapter];
                }
                else if (i > 0)
                    Draw(kit.scenery[n + 1], x, 0, 2, 1.6f, "Decoration Back", 3).color = Sky[tale.Chapter];
                if (n == 2 || i == 0)
                {
                    Draw(art.lamp, x, 0, 1.35f, 3.6f, "Decoration Back", 4);
                    Object.Instantiate(kit.props[1], new Vector3(x, 3.25f), Quaternion.identity, root);
                }
            }
            Plant(start, width);
        }

        private void AddResident(float x)
        {
            var tex = kit.portraits[0];
            int w = tex.width / 12, h = tex.height / 11;
            if (!steps[0])
                for (int i = 0; i < steps.Length; i++)
                    steps[i] = Sprite.Create(tex, new Rect(i * w, tex.height - 4 * h, w, h), new Vector2(.5f, .28f), 16, 0, SpriteMeshType.FullRect);
            var resident = Draw(tex, x, 0, 1, 1, "Decoration Back", 6);
            resident.sprite = steps[0];
            resident.transform.localScale = Vector3.one * (7.6f / steps[0].bounds.size.y);
            residents.Add((resident, x));
        }

        private void Plant(float start, int width)
        {
            for (int i = 0; i < width; i += 3)
            {
                float x = start + i + .4f * (i % 5);
                var tuft = Draw(art.grass, x, -.1f, 1.1f, .38f + .09f * (i % 4), "Decoration Back", 5);
                tuft.color = Sky[tale.Chapter];
                foliage.Add((tuft.transform, x));
            }
        }

        private void Breeze()
        {
            float t = Time.time;
            foreach (var leaf in foliage)
                if (Mathf.Abs(leaf.phase - follow) < 24)
                    leaf.stem.localRotation = Quaternion.Euler(0, 0, 8 * Mathf.Sin(t * 2 + leaf.phase));
            foreach (var entry in residents)
            {
                entry.visitor.sprite = steps[(int)(t * 6) % steps.Length];
                entry.visitor.flipX = Mathf.Cos(t * .8f) < 0;
                entry.visitor.transform.position = new Vector3(entry.x + Mathf.Sin(t * .8f) * .5f, -.24f, 0);
            }
        }

        public void Frame(Passage passage)
        {
            west = passage?.Start ?? 0;
            east = passage == null ? tale.Width : passage.Exit + 3;
            Follow(west + 3, 1, 1);
        }

        public void Warp(Player hero, Vector2 destination)
        {
            if (hero.sword) Object.Destroy(hero.sword);
            hero.skillManager.crystal.DiscardAnchor();
            hero.stateMachine.ChangeState(hero.idleState);
            hero.rb.linearVelocity = Vector2.zero;
            hero.rb.position = destination;
            hero.transform.position = destination;
            Follow(destination.x, destination.y, 1);
            AudioManager.instance.PlaySFX(7, null);
        }
    }
}
