using System.Collections.Generic;
using UnityEngine;

namespace Ashfall
{
    internal enum SetMode { Trial, Vault, Balconies }

    // Reuse each texture once per scene. The original sprite slicing stays untouched.
    internal sealed partial class StageSet
    {
        private readonly Dictionary<Texture2D, Sprite> sprites = new Dictionary<Texture2D, Sprite>();
        private readonly List<(Transform root, float factor)> layers = new List<(Transform, float)>();
        private readonly Transform root;
        private readonly ChapterAssets kit;
        private readonly ExpeditionArt art;
        private readonly Tale tale;
        private readonly Camera camera;
        private readonly float centre;
        private float follow;
        private readonly List<Sprite> flames = new List<Sprite>();
        private readonly List<SpriteRenderer> embers = new List<SpriteRenderer>();
        public const float ExitInset = 2.5f;
        public float Exit => tale.Width - ExitInset;
        public BoxCollider2D Arena { get; private set; }
        public static readonly Color Gold = new Color32(255, 199, 89, 255), Blue = new Color32(91, 249, 246, 255);
        private static readonly Color[] Sky = { new Color32(201,177,170,255), new Color32(157,195,255,255),
            new Color32(138,219,226,255), new Color32(255,116,79,255), new Color32(187,164,255,255) };

        public StageSet(Transform parent, Tale level, ChapterAssets assets, ExpeditionArt backdrop, SetMode mode = SetMode.Trial)
        {
            root = parent;
            kit = assets;
            tale = level;
            art = backdrop;
            centre = tale.Width * .5f;
            camera = Camera.main;
            if (mode == SetMode.Balconies) return;
            foreach (var behaviour in camera.GetComponents<Behaviour>())
                if (behaviour.GetType().Name == "CinemachineBrain") behaviour.enabled = false;
            camera.orthographic = true;
            camera.orthographicSize = 7.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(16, 19, 40, 255);
            SkyLayers();
            if (mode == SetMode.Vault) return;
            Scenery();
            Plant(0, tale.Width);
            east = tale.Width;
            Ground(centre, 0, tale.Width, true);
            Collider(-.65f, 7, 1.3f, 32);
            Collider(tale.Width + .65f, 7, 1.3f, 32);
            Arena = Collider(centre, 4, tale.Width, 8);
            Arena.gameObject.layer = 2;
            Arena.isTrigger = true;
            Draw(art.door, Exit, 0, 2.45f, 4, "Decoration Back", 9);
            int chapter = tale.Chapter;
            if (chapter == 0) Draw(kit.scenery[0], 2.8f, 0, 6, 4.8f, "Decoration Back", 2);
            else Draw(chapter == 3 ? art.redFlag : art.flag, 2.5f, 3.6f, 2.1f, 3.7f, "Decoration Back", 4);
            Follow(3, 0, 1);
        }

        public void Follow(float x, float y, float dt)
        {
            float half = camera.orthographicSize * camera.aspect;
            float target = half * 2 >= east - west ? (east + west) / 2 : Mathf.Clamp(x + 2, west + half, east - half);
            follow = Mathf.Lerp(follow, target, 1 - Mathf.Exp(-10 * dt));
            Breeze();
            float cy = cameraY = Mathf.Lerp(cameraY, 4.65f + Mathf.Clamp((y - 4) * .8f, 0, 4.5f), 1 - Mathf.Exp(-9 * dt));
            camera.transform.position = new Vector3(follow, cy, -10);
            foreach (var layer in layers)
                layer.root.position = new Vector3(follow - Mathf.Repeat(follow * (1 - layer.factor) + 16, 32) + 16, cy - 8, 0);
        }

        private void SkyLayers()
        {
            bool grove = tale.Chapter == 0 || tale.Chapter == 2;
            var sky = grove ? art.grove : art.castle;
            for (int layer = 0; layer < (grove ? 3 : 2); layer++)
            {
                var group = new GameObject("Parallax " + layer).transform;
                group.SetParent(root);
                layers.Add((group, 1 - layer * .18f));
                for (int i = -1; i <= 2; i++)
                {
                    var r = Draw(sky[layer], i * 32, 0, 32, !grove && layer == 1 ? 13.1f : 18, "Background", layer);
                    r.color = Sky[tale.Chapter];
                    r.transform.SetParent(group, true);
                }
            }
        }

        private void Scenery()
        {
            for (int i = 0; i < tale.Width; i += 4)
            {
                int key = (i / 4 + tale.Index) % 4;
                bool library = tale.Chapter == 3;
                if (tale.Chapter >= 3 || tale.Index == 3)
                {
                    if (key == 1)
                    {
                        for (int j = 0; j < 6; j++)
                            Draw(kit.scenery[j == 0 ? 14 : 15], i, j * 2, 2, 2, "Background", 4).color = Sky[tale.Chapter];
                        Draw(kit.scenery[library ? 12 : 11], i + 1, 5, 2.3f, 5, "Decoration Back", 0);
                    }
                    if (key == 2) Draw(kit.scenery[13], i, 4, 2, 3.5f, "Background", 3);
                }
                if (i == 0 || i > tale.Width - 5) continue;
                int prop = library ? 7 + key : tale.Chapter % 2 == 0 && tale.Chapter != 4 ? 1 + key : 5 + key % 2;
                Draw(kit.scenery[prop], i, 0, library ? 3 : 1.9f, library ? 3 : 1.45f, "Decoration Back", 1).color = Sky[tale.Chapter];
                if (key == 2 && tale.Index != 0)
                {
                    var torch = Object.Instantiate(kit.props[library ? 0 : 1], new Vector3(i + 2, 2.7f), Quaternion.identity, root);
                    torch.transform.localScale = Vector3.one;
                }
            }
        }

        public void Ground(float x, float top, float width, bool baseFloor = false)
        {
            float depth = baseFloor ? 5 : .55f;
            var collider = Collider(x, top - depth / 2, width, depth);
            if (!baseFloor)
            {
                var effector = collider.gameObject.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true;
                collider.usedByEffector = true;
            }
            int columns = Mathf.CeilToInt(width / 2);
            float w = width / columns;
            for (int i = 0; i < columns; i++)
            {
                int tile = (baseFloor ? tale.Chapter : 3) * 4 + (i + tale.Index) % 4;
                float left = x - width / 2 + (i + .5f) * w;
                float h = baseFloor ? 2 : .64f;
                Draw(kit.tiles[tile], left, top - h, w + .015f, h, "Ground", 1);
                if (baseFloor)
                    for (int j = 2; j <= 3; j++)
                        Draw(art.brick, left, top - 2 * j, w + .015f, 2, "Ground", 0).color = Sky[tale.Chapter];
            }
        }

        private BoxCollider2D Collider(float x, float y, float w, float h)
        {
            var go = new GameObject("Stage boundary") { layer = LayerMask.NameToLayer("Ground") };
            go.transform.SetParent(root);
            go.transform.position = new Vector3(x, y, 0);
            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(w, h);
            return box;
        }

        public SpriteRenderer Draw(Texture2D t, float x, float bottom, float w, float h, string layer, int order)
        {
            if (!sprites.TryGetValue(t, out Sprite sprite))
            {
                sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0), 16, 0, SpriteMeshType.FullRect);
                sprites.Add(t, sprite);
            }
            var r = new GameObject(t.name).AddComponent<SpriteRenderer>();
            r.transform.SetParent(root);
            r.sprite = sprite;
            r.sortingLayerName = layer;
            r.sortingOrder = order;
            r.transform.position = new Vector3(x, bottom, 0);
            r.transform.localScale = new Vector3(w / sprite.bounds.size.x, h / sprite.bounds.size.y, 1);
            return r;
        }

        public SpriteRenderer Flames()
        {
            var tex = kit.burn;
            float h = tex.height / 10f;
            for (int i = 0; i < 6; i++)
                flames.Add(Sprite.Create(tex, new Rect(0, h * (8 - i), tex.width, h), new Vector2(.5f,0), 16));
            var front = new GameObject("The burning hour").AddComponent<SpriteRenderer>();
            front.transform.SetParent(root);
            for (int i = 0; i < 24; i++)
            {
                var r = new GameObject("Flame").AddComponent<SpriteRenderer>();
                r.transform.SetParent(front.transform);
                r.transform.localPosition = new Vector3(-i % 6 * 1.4f, i / 6 * 2.7f - 1);
                r.transform.localScale = Vector3.one * .62f;
                r.sortingLayerName = "FX";
                embers.Add(r);
            }
            return front;
        }

        public void AnimateFire(float time)
        {
            for (int i = 0; i < embers.Count; i++)
                embers[i].sprite = flames[((int)(time * 11) + i * 5 + i / 6) % flames.Count];
        }

        public void Dispose()
        {
            foreach (var sprite in sprites.Values) Object.Destroy(sprite);
            foreach (var sprite in steps) if (sprite) Object.Destroy(sprite);
            foreach (var sprite in flames) Object.Destroy(sprite);
        }
    }
}
