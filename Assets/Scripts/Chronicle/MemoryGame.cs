using UnityEngine;
using static UnityEngine.TextAnchor;

namespace Ashfall
{
    internal sealed class MemoryGame : Canvas2D
    {
        private readonly MemoryCollection collection;
        private readonly AudioSource audio;
        private readonly int stage;
        private MemoryBoard board;
        private float hideAt, silenceAt;
        private int focus;
        private Vector2 last;
        private int Pages => collection.pictures.Length / MemoryBoard.Pairs;
        private static readonly Rect Back = new Rect(28, 17, 76, 24);
        private static readonly Rect Next = new Rect(475, 315, 130, 26);
        private static readonly Rect Prev = new Rect(35, 315, 130, 26);
        private static string Reward(int index) => "Ashfall.Fragment." + index;
        public static bool Restored(int index) => PlayerPrefs.GetInt(Reward(index)) != 0;

        public MemoryGame(ExpeditionArt art, AudioSource sound, int index) : base(art)
        {
            stage = index;
            collection = Resources.Load<MemoryCollection>("Memories");
            audio = sound;
            Deal(index);
        }

        private void Deal(int page)
        {
            board = new MemoryBoard((page + Pages) % Pages, collection.pictures.Length);
            focus = 0;
            last = Pointer(Input.mousePosition);
        }

        private static Rect Cell(int i) => new Rect(72 + i % 4 * 126, 75 + i / 4 * 76, 116, 68);

        public bool Tick()
        {
            bool Key(KeyCode k) => Input.GetKeyDown(k);
            var pos = Pointer(Input.mousePosition);
            bool click = Input.GetMouseButtonDown(0);
            if (Key(KeyCode.Escape) || Key(KeyCode.Tab) || click && Back.Contains(pos))
            {
                audio.Stop();
                return false;
            }
            if (Time.unscaledTime >= silenceAt) audio.Stop();
            if (Key(KeyCode.D) || click && Next.Contains(pos)) Deal(board.Page + 1);
            if (Key(KeyCode.A) || click && Prev.Contains(pos)) Deal(board.Page - 1);
            if (board.Second >= 0 && Time.unscaledTime >= hideAt) board.Hide();
            if (Key(KeyCode.LeftArrow)) focus = (focus + 11) % 12;
            if (Key(KeyCode.RightArrow)) focus = (focus + 1) % 12;
            if (Key(KeyCode.UpArrow)) focus = (focus + 8) % 12;
            if (Key(KeyCode.DownArrow)) focus = (focus + 4) % 12;
            bool pick = Key(KeyCode.Return) || Key(KeyCode.Space);
            if (pos != last || click)
                for (int i = 0; i < 12; i++)
                    if (Cell(i).Contains(pos)) { focus = i; pick |= click; }
            last = pos;
            if (pick && board.Choose(focus))
            {
                hideAt = Time.unscaledTime + .84f;
                audio.clip = collection.sounds[board.Cards[focus] % collection.sounds.Length];
                audio.volume = .21f;
                audio.Play();
                silenceAt = Time.unscaledTime + .65f;
                if (board.Complete)
                {
                    PlayerPrefs.SetInt(Reward(stage), 1);
                    PlayerPrefs.Save();
                }
            }
            return true;
        }

        public void Draw()
        {
            BeginFrame();
            Center("The keeper's memory", 30, 21, Paper);
            Center(board.Complete ? $"Memory restored!  +30 HP in {Chronicle.Levels[stage].Title}" :
                $"Match six pairs for +30 HP in {Chronicle.Levels[stage].Title}", 56, 11, Mint);
            for (int i = 0; i < 12; i++)
            {
                var r = Cell(i);
                var border = i == focus ? Gold : board.Matched[i] ? Mint : C(0x3a4862);
                Box(r.x, r.y, r.width, r.height, border);
                Box(r.x + 2, r.y + 2, r.width - 4, r.height - 4, C(0x192944));
                var c = r.center;
                if (board.Matched[i] || board.First == i || board.Second == i)
                {
                    int number = board.Cards[i];
                    var tex = collection.pictures[number];
                    float scale = Mathf.Min(94f / tex.width, 43f / tex.height);
                    float w = tex.width * scale, h = tex.height * scale;
                    Image(tex, c.x - w / 2, c.y - h / 2 - 6, w, h, White);
                    Label($"{number + 1:D3}", r.x, c.y + 24, r.width, 9, Soft, MiddleCenter);
                }
                else
                {
                    Glow(c.x, c.y, 65, Alpha(border, .35f));
                    Gem(c.x, c.y, 12, border);
                    Gem(c.x, c.y, 8, Ink);
                    Gem(c.x, c.y, 4, border);
                }
            }
            Button(Back, "Esc  Back");
            Button(Next, "Next  [D]");
            Button(Prev, "[A]  Previous");
            Center($"Set {board.Page + 1}/{Pages}   /   {board.Found} pairs   /   {board.Turns} turns", 327, 11, Gold);
            EndFrame();
        }

        private void Center(string s, int y, int size, Color color) => Label(s, 0, y, 640, size, color, MiddleCenter);
        private void Button(Rect r, string s)
        {
            Box(r.x, r.y, r.width, r.height, r.Contains(last) ? C(0x354a65) : C(0x1e3048));
            Label(s, r.x, r.center.y, r.width, 11, Paper, MiddleCenter);
        }
    }
}
