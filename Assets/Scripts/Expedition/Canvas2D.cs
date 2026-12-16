using UnityEngine;
using static UnityEngine.Mathf;

namespace Ashfall
{
    // Draw in a 640 x 360 frame, with text rasterized at the actual display resolution.
    internal class Canvas2D
    {
        protected readonly ExpeditionArt art;
        protected static readonly Color Ink = C(0x0a1020), Gold = C(0xffcb77), Paper = C(0xfff2d6),
            Mint = C(0x71f3da), Red = C(0xff635e), Soft = C(0xb0bfd2), White = Color.white;
        private float scale, left, top;
        private GUIStyle text;
        private readonly Texture2D halo, fade;

        protected Canvas2D(ExpeditionArt assets)
        {
            art = assets;
            halo = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            fade = new Texture2D(64, 1, TextureFormat.RGBA32, false);
            halo.wrapMode = fade.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < 64; x++)
            {
                fade.SetPixel(x, 0, Alpha(White, 1 - SmoothStep(0, 1, x / 63f)));
                for (int y = 0; y < 64; y++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 32;
                    halo.SetPixel(x, y, Alpha(White, Pow(Clamp01(1 - d), 2)));
                }
            }
            fade.Apply();
            halo.Apply();
        }

        public void Dispose() { Object.Destroy(halo); Object.Destroy(fade); }

        protected static Color C(int hex) => new Color32((byte)(hex >> 16), (byte)(hex >> 8), (byte)hex, 255);
        protected static Color Alpha(Color c, float a) { c.a = a; return c; }
        public Vector2 Pointer(Vector3 point)
        {
            Fit();
            return new Vector2((point.x - left) / scale, (Screen.height - point.y - top) / scale);
        }

        private void Fit()
        {
            scale = Min(Screen.width / 640f, Screen.height / 360f);
            left = Round((Screen.width - 640 * scale) / 2);
            top = Round((Screen.height - 360 * scale) / 2);
        }

        protected void BeginFrame(bool overlay = false)
        {
            Fit();
            GUI.color = Ink;
            if (!overlay) GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = White;
            GUI.BeginGroup(new Rect(left, top, Round(scale * 640), Round(scale * 360)));
            if (text == null) text = new GUIStyle { font = art.type, clipping = TextClipping.Clip };
        }

        protected static void EndFrame() { GUI.color = White; GUI.EndGroup(); }

        private Rect Pixels(float x, float y, float w, float h) =>
            Rect.MinMaxRect(Round(x * scale), Round(y * scale), Round((x + w) * scale), Round((y + h) * scale));

        protected void Label(string message, float x, float y, float w, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleLeft, bool bold = false)
        {
            text.fontSize = RoundToInt(size * scale);
            text.alignment = anchor;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.normal.textColor = color;
            GUI.color = White;
            GUI.Label(Pixels(x, y - size, w, size * 2), message, text);
        }

        protected void Image(Texture2D t, float x, float y, float w, float h, Color tint,
            int frame = 0, int cols = 1, int rows = 1, bool flip = false)
        {
            if (x >= 640 || x + w <= 0 || y >= 360 || y + h <= 0 || w <= 0 || h <= 0) return;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(Pixels(x, y, w, h), t, new Rect(
                (frame % cols + (flip ? 1 : 0)) / (float)cols, 1 - (frame / cols + 1f) / rows,
                (flip ? -1f : 1f) / cols, 1f / rows));
        }

        protected void Icon(int col, int row, float x, float y, float size)
        {
            GUI.color = White;
            GUI.DrawTextureWithTexCoords(Pixels(x, y, size, size), art.icons,
                new Rect(col / 16f, 1 - (row + 1) * 32f / 867, 1 / 16f, 32f / 867));
        }

        protected void Box(float x, float y, float w, float h, Color color) =>
            Image(Texture2D.whiteTexture, x, y, w, h, color);
        protected void Glow(float x, float y, float size, Color color) =>
            Image(halo, x - size / 2, y - size / 2, size, size, color);
        protected void Shade(float width, Color color) => Image(fade, 0, 0, width, 360, color);
        protected void Gem(float x, float y, int r, Color color)
        {
            for (int i = -r + 1; i < r; i++)
                Box(x - r + Abs(i), y + i, 2 * (r - Abs(i)), 1, color);
        }
    }
}
